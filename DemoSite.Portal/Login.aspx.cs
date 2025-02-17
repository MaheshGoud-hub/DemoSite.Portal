using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using KLTS.Data;
using DemoSite.Portal.DAL;
using System.Web.Services;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace DemoSite.Portal
{
    public partial class Login : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        MenuBAL BalObj = new MenuBAL();
        string ipaddress;
        protected void Page_Load(object sender, EventArgs e)
        {
            lblerror.Text = "";
            if (!IsPostBack)
            {

                Session["UserId"] = string.Empty;
                Session["AccessLevel"] = string.Empty;
                Session["EmpIDPrefix"] = string.Empty;
                Session["CmpIDPrefix"] = string.Empty;
                Session["BillnoWithoutST"] = string.Empty;
                Session["BillnoWithST"] = string.Empty;
                Session["IP"] = string.Empty;
                Session["BillprefixWithST"] = string.Empty;
                Session["BillprefixWithoutST"] = string.Empty;
                Session["Emp_Id"] = string.Empty;
                Session["BranchID"] = string.Empty;
            }
        }

        protected void btn_Submit_Click(object sender, EventArgs e)
        {
            try
            {
                var UserName = txtUserName.Text.Trim();
                var password = txtPassword.Text.Trim();
                string IPAddress = "";

                string qry = "select ip from logindetails where username='" + UserName + "'";
                DataTable dtqry = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

                if (dtqry.Rows.Count > 0)
                {
                    IPAddress = dtqry.Rows[0]["ip"].ToString();
                }

                if (IPAddress == ipaddress || IPAddress == "")
                {

                    LoginFunction(UserName, password);
                }
                else
                {
                    Response.Redirect("Error.aspx");
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Invalid UserName/Password.Your session expiered');", true);
            }



        }

        protected void LoginFunction(string UserName, string password)
        {
            Session["uname"] = UserName;
            Session["pwd"] = password;
            int chksession = BalObj.ChecKSession(UserName, Session["SessionId"].ToString(), "C");

            if (chksession == 1)
            {
                #region Begin Code For  Variable Decalration as on  [01-10-2013]

                var SPName = string.Empty;
                SPName = "CheckCredentials";
                Hashtable HTSpParameters = new Hashtable();
                HTSpParameters.Add("@UserName", UserName);
                HTSpParameters.Add("@password", password);
                DataTable DtCheckCredentials = config.ExecuteAdaptorAsyncWithParams(SPName, HTSpParameters).Result;

                #endregion  End  Code For SP PArameters / Calling Stored Procedure as on [01-10-2013]

                if (DtCheckCredentials.Rows.Count > 0)
                {
                    Session["UserId"] = DtCheckCredentials.Rows[0]["username"].ToString();
                    Session["AccessLevel"] = DtCheckCredentials.Rows[0]["previligeid"].ToString();
                    Session["IP"] = DtCheckCredentials.Rows[0]["IP"].ToString();
                    Session["homepage"] = DtCheckCredentials.Rows[0]["PATH"].ToString();
                    Session["Emp_Id"] = DtCheckCredentials.Rows[0]["Emp_Id"].ToString();
                    Session["BranchID"] = DtCheckCredentials.Rows[0]["BranchID"].ToString();

                  

                    #region for Payment Alert

                    string UpdateLogin = "update logindetails set LastLoggedIn='" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "' where username='"+ DtCheckCredentials.Rows[0]["username"].ToString() + "' ";
                    int UpdateStatus = config.ExecuteNonQueryWithQueryAsync(UpdateLogin).Result;

                    string qryss = "select Loginstatus,LoginStatusRemarks,LoginTypeRemarks,LoginType from logindetails where username='"+ DtCheckCredentials.Rows[0]["username"].ToString() + "'";
                    DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qryss).Result;


                    string LoginStatusRemarks = "";
                    string Loginstatus = "";
                    string LoginTypeRemarks = "";
                    bool LoginType = false;

                    if (dt.Rows.Count > 0)
                    {
                        Loginstatus = dt.Rows[0]["Loginstatus"].ToString().ToUpper();
                        LoginStatusRemarks = dt.Rows[0]["LoginStatusRemarks"].ToString();
                        LoginTypeRemarks = dt.Rows[0]["LoginTypeRemarks"].ToString();
                        LoginType = bool.Parse(dt.Rows[0]["LoginType"].ToString());
                    }

                    if (Loginstatus == "INACTIVE")
                    {

                        string title = "Alert!";
                        hfv.Value = Loginstatus;
                        string body = LoginStatusRemarks;
                        string BtnText = "Ok";
                        string Width = "50";
                        ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "','" + BtnText + "','" + Width + "');", true);
                    }
                    else
                    {
                        if (LoginType == true)
                        {
                            string title = "Immediate Action Required!";
                            hfv.Value = Loginstatus;
                            string body = LoginTypeRemarks;
                            string BtnText = "Ok, Proceed";
                            string Width = "120";
                            ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "','" + BtnText + "','" + Width + "');", true);
                        }
                        else
                        {

                            Response.Redirect(Session["homepage"].ToString());
                        }
                    }
                    #endregion


                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "open", "Popupalert();", true);

                }

            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "open", "show();", true);

            }
        }

        protected void ButtonYes_Click(object sender, EventArgs e)
        {
            Response.Write(Session["SessionId"]);
            int c = BalObj.ChecKSession(Session["uname"].ToString(), Session["SessionId"].ToString(), "I");
            LoginFunction(Session["uname"].ToString(), Session["pwd"].ToString());
        }

        protected void ButtonNo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/login.aspx");
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/login.aspx");
        }




      
        protected void btnTemp_Click(object sender, EventArgs e)
        {

            string uname = txtUserName.Text;
            string newpassword = hfvnewpassword.Value;

            if (uname.Length > 0 && newpassword.Length > 0)
            {
                string qry = "update logindetails set password='"+ newpassword + "',PasswordUpdatedOn=getdate() where username='"+ uname + "' ";
                int status = config.ExecuteNonQueryWithQueryAsync(qry).Result;

                if(status>0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowalertPopup();", true);
                    return;
                }
            }

        }
    }
}

public class PwdUpdatedOnData
{
    public int Dayscount { get; set; }

    public string Password { get; set; }
}

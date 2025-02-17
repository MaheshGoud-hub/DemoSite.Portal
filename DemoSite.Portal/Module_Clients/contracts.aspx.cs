using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using KLTS.Data;
using System.Web.UI.HtmlControls;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal
{
    public partial class contracts : System.Web.UI.Page
    {
        //DataTable dt;
        AppConfiguration config = new AppConfiguration();
        string CmpIDPrefix = "";
        string BranchID = "";
        // code changes done by dhanalakshmi on 25-8-2022 
        protected void Page_Load(object sender, EventArgs e)
        {

            int i = 0;

            try
            {
                GetWebConfigdata();
                if (!IsPostBack)
                {
                    Session["ContractsAIndex"] = 0;
                    Session["ContractsAIndexsw"] = 0;
                    if (Session["UserId"] != null && Session["AccessLevel"] != null)
                    {
                        
                    }
                    else
                    {
                        Response.Redirect("login.aspx");
                    }

                    if (this.Master != null)
                    {
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("c1");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }

                    DisplayData();

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }
        }


        public void DisplayData()
        {

            string sqlQry = "Select top(10) c.Clientid,CL.UnitCode as UnitCode,CL.Clientname,c.ContractId, convert(varchar(20),c.ContractStartDate,101) as ContractStartDate," +
            " convert(varchar(20),c.ContractEndDate,101) as ContractEndDate, case  when c.Modified_On  is null then FORMAT(c.Created_On ,'dd/MM/yyyy hh:mm tt') else FORMAT(c.Modified_On,'dd/MM/yyyy hh:mm tt') end as ModifiedOn from Contracts as c inner join Clients CL on CL.Clientid=c.ClientId   where CL.BranchID in (" + BranchID + ") and  C.Clientid like '" + CmpIDPrefix + "%'   order by case  when c.Modified_On  is null then c.Created_On else c.Modified_On end desc,Clientid asc";
            DataTable data = config.ExecuteAdaptorAsyncWithQueryParams(sqlQry).Result;

            if (data.Rows.Count > 0)
            {
                gvcontract.DataSource = data;
                gvcontract.DataBind();
            }
            else
            {
                lblMsg.Text = "The Contract Details Are Not Avaialable";
                //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('The Contract Details Are Not Avaialable');", true);
            }


        }



        protected void GetWebConfigdata()
        {
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            #region Begin Code For Check Validation/Become Zero Data  as on  [20-09-2013]
            gvcontract.DataSource = null;
            gvcontract.DataBind();

            if (txtsearch.Text.Trim().Length == 0)
            {
                lblMsg.Text = "Please Enter Either Client ID Nor Client Name";
                //ScriptManager.RegisterStartupScript(this, GetType(), "Show Alert", "alert('Please Enter Either Client ID Nor Client Name');", true);
                return;
            }

            #endregion End Code For Check Validation/Become Zero Data  as on  [20-09-2013]

            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);


            #region Begin Code For Declaration/Assign Values as on [20-09-2013]
            Hashtable HTSpParameters = new Hashtable();
            var SPName = "ContractDetailsSearchBase";
            var SearchedValue = txtsearch.Text;
            HTSpParameters.Add("@ClientidorName", SearchedValue);
            //contract id search
            HTSpParameters.Add("@contractid", SearchedValue);
            HTSpParameters.Add("@Branch", dtBranch);

            #endregion End  Code For Declaration/Assign Values as on [20-09-2013]

            #region Begin code For Calling Stored Procedure And Retrived Data/Bind To The Gridview  What user Searched    as on [20-09-2013]
            DataTable DtIndClientInfo = config.ExecuteAdaptorAsyncWithParams(SPName, HTSpParameters).Result;
            if (DtIndClientInfo.Rows.Count > 0)
            {
                gvcontract.DataSource = DtIndClientInfo;
                gvcontract.DataBind();
            }
            else
            {
                lblMsg.Text = "There Is No Clients/ContractID What you are Entered";
                //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('There Is No Clients.What you are Entered');", true);
            }
            #endregion  End   code For Calling Stored Procedure And Retrived Data/Bind To The Gridview  What user Searched    as on [20-09-2013]
        }

        protected void lbtn_Select_Click(object sender, EventArgs e)
        {
            try
            {

                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblclientid");
                Response.Redirect("ViewContracts.aspx?Clientid=" + lblid.Text, false);

            }
            catch (Exception ex)
            {
            }

        }

        protected void lbtn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblclientid");
                Label lblcontractid = (Label)thisGridViewRow.FindControl("lblcontractid");
                Response.Redirect("AddContract.aspx?Clientid=" + lblid.Text + "&ContractID=" + lblcontractid.Text, false);

            }
            catch (Exception ex)
            {

            }

        }

    }
}
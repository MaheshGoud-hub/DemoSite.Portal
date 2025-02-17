using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Globalization;
using System.Collections;
using DemoSite.Portal.DAL;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace DemoSite.Portal
{
    public partial class ClientWiseEmployeeNetpayReports : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
     
        string CmpIDPrefix = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                GetWebConfigdata();
                if (!IsPostBack)
                {
                    if (Session["UserId"] != null && Session["AccessLevel"] != null)
                    {

                    }
                    else
                    {
                        Response.Redirect("login.aspx");
                    }
                    if (this.Master != null)
                    {
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli2");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }
        }
        protected void GetWebConfigdata()
        {
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {

                GVClientsData.DataSource = null;
                GVClientsData.DataBind();

                var SPName = "";
                int options = 0;
                Hashtable HTPaysheet = new Hashtable();

                if (ddloptions.SelectedIndex == 0)
                {
                    if (txtmonth.Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                        return;
                    }

                    else
                    {
                        string date = string.Empty;
                        string monthnew = string.Empty;


                        if (txtmonth.Text.Trim().Length > 0)
                        {
                            date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();

                            string month = DateTime.Parse(date).Month.ToString();
                            string Year = DateTime.Parse(date).Year.ToString();

                            monthnew = month + Year.Substring(2, 2);

                        }

                        if (ddloptions.SelectedIndex == 0)
                        {
                            SPName = "GetClientList";
                            options = ddloptions.SelectedIndex;
                            HTPaysheet.Add("@month", monthnew);
                            HTPaysheet.Add("@Options", options);
                            HTPaysheet.Add("@CmpIDPrefix", CmpIDPrefix);
                        }

                    }
                }

                else
                {
                    if (txtfrom.Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select From Month');", true);

                        return;
                    }

                    if (txtto.Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select To Month');", true);

                        return;
                    }

                    else
                    {

                        DateTime Fromdate =DateTime.Now;
                        string FrmMonth = string.Empty;

                        DateTime Todate = DateTime.Now;
                        string Tomonth = string.Empty;


                        if (txtfrom.Text.Trim().Length > 0)
                        {
                            Fromdate = DateTime.ParseExact(txtfrom.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            FrmMonth = Fromdate.ToString("yy") + Fromdate.ToString("MM");

                        }

                        if (txtto.Text.Trim().Length > 0)
                        {

                            Todate = DateTime.ParseExact(txtto.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            Tomonth = Todate.ToString("yy") + Todate.ToString("MM");

                        }


                        SPName = "GetClientList";
                        options = ddloptions.SelectedIndex;
                        HTPaysheet.Add("@FromMonth", FrmMonth);
                        HTPaysheet.Add("@TOMonth", Tomonth);
                        HTPaysheet.Add("@Options", options);
                        HTPaysheet.Add("@CmpIDPrefix", CmpIDPrefix);
                    }
                }

                DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;

                if(dt.Rows.Count>0)
                {
                    GVClientsData.DataSource = dt;
                    GVClientsData.DataBind();
                    lbtn_Export.Visible = true;

                }


            }
            catch (Exception Ex)
            {

            }
        }

       

        protected void ClearData()
        {
            GVListEmployees.DataSource = null;
            GVListEmployees.DataBind();
        }

        protected void lbtn_Export_Click(object sender, EventArgs e)
        {
            var SPName = "";
            int options = 0;
            Hashtable HTPaysheet = new Hashtable();


            var list = new List<string>();

            if (GVClientsData.Rows.Count > 0)
            {
                for (int i = 0; i < GVClientsData.Rows.Count; i++)
                {
                    CheckBox chkclientid = GVClientsData.Rows[i].FindControl("chkindividual") as CheckBox;
                    Label lblclientid = GVClientsData.Rows[i].FindControl("lblclientid") as Label;

                    if (chkclientid.Checked == true)
                    {
                        list.Add(lblclientid.Text);
                    }

                }
            }
            DataTable dtClientList = new DataTable();
            dtClientList.Columns.Add("Clientid");

            if (list.Count != 0)
            {
                foreach (var clientid in list)
                {
                    DataRow row = dtClientList.NewRow();
                    row["Clientid"] = clientid;
                    dtClientList.Rows.Add(row["Clientid"]);
                }
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please select Client IDs');", true);
            }


            if (ddloptions.SelectedIndex == 0)
            {
                if (txtmonth.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                    return;
                }

                else
                {
                    string date = string.Empty;
                    string monthnew = string.Empty;


                    if (txtmonth.Text.Trim().Length > 0)
                    {
                        date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();

                        string month = DateTime.Parse(date).Month.ToString();
                        string Year = DateTime.Parse(date).Year.ToString();

                        monthnew = month + Year.Substring(2, 2);

                    }

                    if (ddloptions.SelectedIndex == 0)
                    {
                        SPName = "USP_NETPayReport";
                        options = ddloptions.SelectedIndex;
                        HTPaysheet.Add("@month", monthnew);
                        HTPaysheet.Add("@Options", options);
                        HTPaysheet.Add("@CmpIDPrefix", CmpIDPrefix);
                        HTPaysheet.Add("@ClientIDList", dtClientList);
                    }

                }
            }

            else
            {
                if (txtfrom.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select From Month');", true);

                    return;
                }

                if (txtto.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select To Month');", true);

                    return;
                }

                else
                {

                    DateTime Fromdate = DateTime.Now;
                    string FrmMonth = string.Empty;

                    DateTime Todate = DateTime.Now;
                    string Tomonth = string.Empty;


                    if (txtfrom.Text.Trim().Length > 0)
                    {
                        Fromdate = DateTime.ParseExact(txtfrom.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        FrmMonth = Fromdate.ToString("yy") + Fromdate.ToString("MM");

                    }

                    if (txtto.Text.Trim().Length > 0)
                    {

                        Todate = DateTime.ParseExact(txtto.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        Tomonth = Todate.ToString("yy") + Todate.ToString("MM");

                    }


                    SPName = "USP_NETPayReport";
                    options = ddloptions.SelectedIndex;
                    HTPaysheet.Add("@FromMonth", FrmMonth);
                    HTPaysheet.Add("@TOMonth", Tomonth);
                    HTPaysheet.Add("@Options", options);
                    HTPaysheet.Add("@CmpIDPrefix", CmpIDPrefix);
                    HTPaysheet.Add("@ClientIDList", dtClientList);

                }
            }

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;

            if (dt.Rows.Count > 0)
            {
                string filename = "";

                if(options==0)
                {
                    filename = txtmonth.Text + " NetPay.xlsx";
                }
                else
                {
                    filename = txtfrom.Text+" - "+ txtto.Text + " NetPay.xlsx";

                }

                gve.NewExportExcel(filename, dt);

            }
        }
    }
}

using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Globalization;
using KLTS.Data;
using System.Text;
using System.Collections.Generic;
using DemoSite.Portal.DAL;
using System.Web.UI.WebControls;

namespace DemoSite.Portal.Module_Reports
{
    public partial class PFDetailsReportNew : System.Web.UI.Page
    {
       
       
        string BranchID = "";

        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();



        protected void Page_Load(object sender, EventArgs e)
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
                LoadPFBranches();
            }
        }

        protected void GetWebConfigdata()
        {
            BranchID = Session["BranchID"].ToString();
        }

        protected void LoadPFBranches()
        {
            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            DataTable DtPFBranches = GlobalData.Instance.LoadPFbranches();
            if (DtPFBranches.Rows.Count > 0)
            {
                ddlPFBranch.DataValueField = "PFBranchid";
                ddlPFBranch.DataTextField = "PFBranchNo";
                ddlPFBranch.DataSource = DtPFBranches;
                ddlPFBranch.DataBind();
            }
            ddlPFBranch.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-All-", "0"));
        }

        protected void ClearGridData()
        {
            GVPFDetails.DataSource = null;
            GVPFDetails.DataBind();
        }

        
       
        public string GetMonth()
        {
            string month = "";
            string year = "";
            string DateVal = "";
            DateTime date;


            if (txtmonth.Text != "")
            {
                date = DateTime.ParseExact(txtmonth.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                month = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-GB")).Month.ToString();
                year = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-GB")).Year.ToString();

            }

            DateVal = month + year.Substring(2, 2);
            return DateVal;

        }

        protected void ddlPFBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtmonth.Text = "";
            GVListClients.DataSource = null;
            GVListClients.DataBind();

            GVPFDetails.DataSource = null;
            GVPFDetails.DataBind();
        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {
            GVPFDetails.DataSource = null;
            GVPFDetails.DataBind();

            string date = string.Empty;

            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select The Month');", true);
                return;
            }

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string PFBranch = "%";
            if (ddlPFBranch.SelectedIndex > 0)
            {
                PFBranch = ddlPFBranch.SelectedValue;
            }

            string month = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).Month.ToString();
            string Year = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).Year.ToString();

            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            string Type = "PFClients";

            string SPName = "PFESIDetailsReport";
            Hashtable ht = new Hashtable();
            ht.Add("@month", month + Year.Substring(2, 2));
            ht.Add("@Type", Type);
            ht.Add("@Branch", dtBranch);
            ht.Add("@PFbranch", PFBranch);


            DataTable dtone = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dtone.Rows.Count > 0)
            {
                GVListClients.DataSource = dtone;
                GVListClients.DataBind();
                lbtnExportEmpwise.Visible = true;
                lbtnExportClientwise.Visible = true;
                lbtn_Export_Text.Visible = true;
            }
            else
            {
                GVListClients.DataSource = null;
                GVListClients.DataBind();
            }
        }

        protected void lbtnExportEmpwise_Click(object sender, EventArgs e)
        {
            GVPFDetails.DataSource = null;
            GVPFDetails.DataBind();



            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            string SelectDate = string.Empty;
            if (txtmonth.Text.Trim().Length > 0)
            {
                SelectDate = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(SelectDate).Month.ToString();
            string Year = DateTime.Parse(SelectDate).Year.ToString();

            DateTime date = DateTime.Now;


            DateTime firstday = DateTime.Now;
            firstday = GlobalData.Instance.GetFirstDayMonth(int.Parse(Year), int.Parse(month));
            string fday = firstday.ToShortDateString();


            var list = new List<string>();
            
            string Date = "";
            if (month.Length == 1)
            {
                Date = "01/" + "0" + month + "/" + Year;
            }
            else
            {
                Date = "01/" + month + "/" + Year;
            }

            string PFBranch = "%";
            if (ddlPFBranch.SelectedIndex > 0)
            {
                PFBranch = ddlPFBranch.SelectedValue;
            }

            int monthdays = System.DateTime.DaysInMonth(int.Parse(Year), int.Parse(month));
            var datecheck = Timings.Instance.CheckDateFormat(Date);

            string Type = "PF";

            string SPName = "PFESIDetailsReport";
            Hashtable ht = new Hashtable();
            ht.Add("@month", month + Year.Substring(2, 2));
            //ht.Add("@ClientIDList", dtClientList);
            ht.Add("@MonthDays", monthdays);
            ht.Add("@Type", Type);
            ht.Add("@Date", datecheck);
            ht.Add("@PFbranch", PFBranch);

            DataTable dtone = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dtone.Rows.Count > 0)
            {
                GVPFDetails.DataSource = dtone;
                GVPFDetails.DataBind();
                gve.Export("PFDetailsReport.xls", this.GVPFDetails);

            }
            else
            {
                GVPFDetails.DataSource = null;
                GVPFDetails.DataBind();
            }


        }

        protected void lbtnExportClientwise_Click(object sender, EventArgs e)
        {
            GVPFDetails.DataSource = null;
            GVPFDetails.DataBind();


            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            string SelectDate = string.Empty;
            if (txtmonth.Text.Trim().Length > 0)
            {
                SelectDate = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }



            string month = DateTime.Parse(SelectDate).Month.ToString();
            string Year = DateTime.Parse(SelectDate).Year.ToString();

            DateTime date = DateTime.Now;


            DateTime firstday = DateTime.Now;
            firstday = GlobalData.Instance.GetFirstDayMonth(int.Parse(Year), int.Parse(month));
            string fday = firstday.ToShortDateString();



            string Date = "";
            if (month.Length == 1)
            {
                Date = "01/" + "0" + month + "/" + Year;
            }
            else
            {
                Date = "01/" + month + "/" + Year;
            }

            string PFBranch = "%";
            if (ddlPFBranch.SelectedIndex > 0)
            {
                PFBranch = ddlPFBranch.SelectedValue;
            }

            int monthdays = System.DateTime.DaysInMonth(int.Parse(Year), int.Parse(month));
            var datecheck = Timings.Instance.CheckDateFormat(Date);

            string Type = "PFClientwise";

            var list = new List<string>();

            if (GVListClients.Rows.Count > 0)
            {
                for (int i = 0; i < GVListClients.Rows.Count; i++)
                {
                    CheckBox chkclientid = GVListClients.Rows[i].FindControl("chkindividual") as CheckBox;
                    Label lblclientid = GVListClients.Rows[i].FindControl("lblclientid") as Label;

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


            string SPName = "PFESIDetailsReport";
            Hashtable ht = new Hashtable();
            ht.Add("@month", month + Year.Substring(2, 2));
            ht.Add("@MonthDays", monthdays);
            ht.Add("@Type", Type);
            ht.Add("@Date", datecheck);
            ht.Add("@PFbranch", PFBranch);
            ht.Add("@ClientIDList", dtClientList);


            DataTable dtone = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dtone.Rows.Count > 0)
            {
               gve.NewExportExcel("PFDetailsReport.xlsx", dtone);

            }




        }

        protected void lbtn_Export_Text_Click(object sender, EventArgs e)
        {
            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            string SelectDate = string.Empty;
            if (txtmonth.Text.Trim().Length > 0)
            {
                SelectDate = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(SelectDate).Month.ToString();
            string Year = DateTime.Parse(SelectDate).Year.ToString();
            
            DateTime date = DateTime.Now;


            DateTime firstday = DateTime.Now;
            firstday = GlobalData.Instance.GetFirstDayMonth(int.Parse(Year), int.Parse(month));
            string fday = firstday.ToShortDateString();


            

            string Date = "";
            if (month.Length == 1)
            {
                Date = "01/" + "0" + month + "/" + Year;
            }
            else
            {
                Date = "01/" + month + "/" + Year;
            }

            int monthdays = System.DateTime.DaysInMonth(int.Parse(Year), int.Parse(month));
            var datecheck = Timings.Instance.CheckDateFormat(Date);

            string PFBranch = "%";
            if (ddlPFBranch.SelectedIndex > 0)
            {
                PFBranch = ddlPFBranch.SelectedValue;
            }

            string Type = "PF";

            string SPName = "PFESIDetailsReport";
            Hashtable ht = new Hashtable();
            ht.Add("@month", month + Year.Substring(2, 2));
            //ht.Add("@ClientIDList", dtClientList);
            ht.Add("@MonthDays", monthdays);
            ht.Add("@Type", Type);
            ht.Add("@Date", datecheck);
            ht.Add("@PFbranch", PFBranch);

            DataTable dtone = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dtone.Rows.Count > 0)
            {
                GVExportText.DataSource = dtone;
                GVExportText.DataBind();
            }
            else
            {
                GVExportText.DataSource = null;
                GVExportText.DataBind();
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=PFdetailsreporttocsv.txt");
            Response.Charset = "";
            Response.ContentType = "application/text";
            StringBuilder sBuilder = new System.Text.StringBuilder();

            for (int i = 0; i < GVExportText.Rows.Count; i++)
            {
                for (int k = 0; k < GVExportText.HeaderRow.Cells.Count; k++)
                {
                    sBuilder.Append(GVExportText.Rows[i].Cells[k].Text.TrimEnd().Replace(",", "#~#") + "#~#");
                }
                sBuilder.Remove(sBuilder.Length - 1, 1);
                sBuilder.Remove(sBuilder.Length - 1, 1);
                sBuilder.Remove(sBuilder.Length - 1, 1);
                sBuilder.Append("\r\n");
            }
            Response.Output.Write(sBuilder.ToString());
            Response.Flush();
            Response.End();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            GVListClients.DataSource = null;
            GVListClients.DataBind();

            lbtnExportEmpwise.Visible = false;
            lbtnExportClientwise.Visible = false;
            lbtn_Export_Text.Visible = false;

            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();

            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            else
            {

                string monthnew = GetMonth();

                DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

                string PFBranch = "%";
                if (ddlPFBranch.SelectedIndex > 0)
                {
                    PFBranch = ddlPFBranch.SelectedValue;
                }

                SPName = "PFESIDetailsReport";
                var Type = "PFClients";

                HTPaysheet.Add("@month", monthnew);
                HTPaysheet.Add("@PFbranch", PFBranch);
                HTPaysheet.Add("@Branch", dtBranch);
                HTPaysheet.Add("@Type", Type);


            }

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;

            if (dt.Rows.Count > 0)
            {
                GVListClients.DataSource = dt;
                GVListClients.DataBind();

                lbtnExportEmpwise.Visible = true;
                lbtnExportClientwise.Visible = true;
                lbtn_Export_Text.Visible = true;


            }

        }

        protected void GVPFDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType==DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Attributes.Add("class", "text");
            }
        }
        
    }
}
using System;
using System.Collections;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using KLTS.Data;
using System.Collections.Generic;
using ClosedXML.Excel;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Clients
{
    public partial class SalaryRelease : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string UserId = "";
        string Emp_Id = "";
        string BranchID = "";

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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("s4");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }
                    GetMaxTrID();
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

            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
            UserId = Session["UserId"].ToString();
            Emp_Id = Session["Emp_Id"].ToString();

        }

        public void GetMaxTrID()
        {
            int MaxID = 0;

            string Qry = "select isnull(max(TrasntionID),0) TrasntionID from SalaryRelease";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
            if (dt.Rows.Count > 0)
            {
                MaxID = int.Parse(dt.Rows[0]["TrasntionID"].ToString());
            }

            Trid.Text = (MaxID + 1).ToString();
        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {

            GVSalaryRelease.DataSource = null;
            GVSalaryRelease.DataBind();
            ddlSectorID.Items.Clear();
            ddlSectorname.Items.Clear();
            ddlreleaseType.SelectedIndex = 0;
            ddlpaymentMode.SelectedIndex = 0;
            txtmaxsalary.Text = "0";
            GetMaxTrID();

            string date = string.Empty;
            string MonthYear = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();
            MonthYear = month + Year.Substring(2, 2);

            LoadSectorNames(MonthYear);
        }

        protected void LoadSectorNames(string month)
        {
            string qry = "";
            DataTable dt = new DataTable();

            if (ddloption.SelectedIndex == 0)
            {
                qry = "select distinct ea.ClientID Secid,ClientName secname,C.ClientID OldID from Emppaysheet ea inner join clients c on c.clientid=ea.clientid  where month='" + month + "'  ";
                dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;
            }

            if (ddloption.SelectedIndex == 1)
            {
                qry = "select distinct ea.empid Secid,empfname secname,C.empid OldID from Emppaysheet ea inner join empdetails c on c.empid=ea.empid where month='" + month + "'  ";
                dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;
            }

            if (dt.Rows.Count > 0)
            {

                ddlSectorID.DataValueField = "Secid";
                ddlSectorID.DataTextField = "OldID";
                ddlSectorID.DataSource = dt;
                ddlSectorID.DataBind();

                ddlSectorname.DataValueField = "Secid";
                ddlSectorname.DataTextField = "secname";
                ddlSectorname.DataSource = dt;
                ddlSectorname.DataBind();
            }

            ddlSectorID.Items.Insert(0, "-Select-");
            ddlSectorID.Items.Insert(1, "All");
            ddlSectorname.Items.Insert(0, "-Select-");
            ddlSectorname.Items.Insert(1, "All");


        }

        protected void ddlSectorID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSectorID.SelectedIndex > 0)
            {
                ddlSectorname.SelectedValue = ddlSectorID.SelectedValue;
                GetSalaryData();
            }
        }

        protected void ddlSectorname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSectorname.SelectedIndex > 0)
            {
                ddlSectorID.SelectedValue = ddlSectorname.SelectedValue;
                GetSalaryData();
            }
        }

        protected void ddlreleaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlreleaseType.SelectedIndex == 0)
            {
                txtmaxsalary.Enabled = false;
                txtmaxsalary.Text = "0";
            }
            else
            {
                txtmaxsalary.Enabled = true;
                txtmaxsalary.Text = "0";
            }

            GetSalaryData();
        }

        public void GetSalaryData()
        {
            GVSalaryRelease.DataSource = null;
            GVSalaryRelease.DataBind();

            string date = string.Empty;
            string MonthYear = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();
            MonthYear = month + Year.Substring(2, 2);
            string SectorID = "";
            if (ddlSectorID.SelectedIndex == 1)
            {
                SectorID = "%";
            }
            else
            {
                SectorID = ddlSectorID.SelectedValue;
            }

            int PaymentMode = ddlpaymentMode.SelectedIndex;

            string SPName = "";
            Hashtable Ht = new Hashtable();

            SPName = "GetSalaryIssueData";
            string Type = "GetSalaries";

            Ht.Add("@Month", MonthYear);
            Ht.Add("@SectorID", SectorID);
            Ht.Add("@Type", Type);
            Ht.Add("@PaymentMode", PaymentMode);
            Ht.Add("@Option", ddloption.SelectedIndex);

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, Ht).Result;
            if (dt.Rows.Count > 0)
            {
                GVSalaryRelease.DataSource = dt;
                GVSalaryRelease.DataBind();
            }
            else
            {
                GVSalaryRelease.DataSource = null;
                GVSalaryRelease.DataBind();
            }


        }

        protected void ddlpaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetSalaryData();
        }

        protected void btnRelease_Click(object sender, EventArgs e)
        {

            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            if (ddlSectorID.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select ID/Name');", true);
                return;
            }

            if (ddlreleaseType.SelectedIndex == 1)
            {
                if (txtmaxsalary.Text.Trim().Length == 0 || txtmaxsalary.Text.Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please fill Max Salary');", true);
                    return;
                }
            }


            btnRelease.Enabled = false;
            string date = string.Empty;
            string MonthYear = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();
            MonthYear = month + Year.Substring(2, 2);

            string SectorID = "";
            if (ddlSectorID.SelectedIndex == 1)
            {
                SectorID = "%";
            }
            else
            {
                SectorID = ddlSectorID.SelectedValue;
            }

            string PaymentMode = ddlpaymentMode.SelectedValue;





            decimal MaxSalary = 0;
            MaxSalary = Convert.ToDecimal(txtmaxsalary.Text);
            GetMaxTrID();
            for (int k = 0; k < GVSalaryRelease.Rows.Count; k++)
            {
                decimal ReleasedAmount = 0;
                decimal NOD = 0;
                decimal PerDaySalary = 0;
                decimal OtherDed = 0;


                CheckBox chkindividual = GVSalaryRelease.Rows[k].FindControl("chkindividual") as CheckBox;
                Label lblEmpid = GVSalaryRelease.Rows[k].FindControl("lblEmpid") as Label;
                Label lblDuties = GVSalaryRelease.Rows[k].FindControl("lblDuties") as Label;
                Label lblactualAmount = GVSalaryRelease.Rows[k].FindControl("lblactualAmount") as Label;
                Label lblPendingAmt = GVSalaryRelease.Rows[k].FindControl("lblPendingAmt") as Label;
                Label lblReleaseCount = GVSalaryRelease.Rows[k].FindControl("lblReleaseCount") as Label;
                TextBox txtOtherDed = GVSalaryRelease.Rows[k].FindControl("txtOtherDed") as TextBox;
                Label lblClientID = GVSalaryRelease.Rows[k].FindControl("lblClientID") as Label;
                Label lblDesignationID = GVSalaryRelease.Rows[k].FindControl("lblDesignationID") as Label;

                if (chkindividual.Checked == true && lblPendingAmt.Text != "0")
                {

                    if (txtOtherDed.Text.Trim() == "")
                    {
                        txtOtherDed.Text = "0";
                    }

                    if (Convert.ToDecimal(txtOtherDed.Text) > 0)//500
                    {
                        if (Convert.ToDecimal(txtOtherDed.Text) > Convert.ToDecimal(lblPendingAmt.Text))//500>400
                        {
                            OtherDed = Convert.ToDecimal(lblPendingAmt.Text);
                        }
                        else
                        {
                            OtherDed = Convert.ToDecimal(txtOtherDed.Text);
                        }
                    }


                    if (ddlreleaseType.SelectedIndex == 0)
                    {
                        NOD = Convert.ToDecimal(lblDuties.Text.Trim());

                        if (lblPendingAmt.Text.Trim() == "")
                        {
                            lblPendingAmt.Text = "0";
                        }
                        ReleasedAmount = Convert.ToDecimal(lblPendingAmt.Text);
                    }


                    if (ddlreleaseType.SelectedIndex == 1)
                    {
                        NOD = Convert.ToDecimal(lblDuties.Text.Trim());

                        if (lblPendingAmt.Text.Trim() == "")
                        {
                            lblPendingAmt.Text = "0";
                        }

                        if (MaxSalary > Convert.ToDecimal(lblPendingAmt.Text))
                        {
                            ReleasedAmount = Convert.ToDecimal(lblPendingAmt.Text);
                        }
                        else
                        {
                            ReleasedAmount = MaxSalary;
                        }
                    }


                    string SalaryReleaseType = "FR";

                    if (lblReleaseCount.Text == "0")
                    {
                        SalaryReleaseType = "FR";
                    }
                    else if (lblReleaseCount.Text == "1")
                    {
                        SalaryReleaseType = "SR";
                    }
                    else
                    {
                        SalaryReleaseType = "TR";
                    }

                    if (SalaryReleaseType == "TR")
                    {
                        ReleasedAmount = Convert.ToDecimal(lblPendingAmt.Text);
                    }

                    string SPName = "";
                    Hashtable Ht = new Hashtable();

                    SPName = "GetSalaryIssueData";
                    string Type = "InsertReleasedSalaries";

                    if (ReleasedAmount > 0)
                    {
                        Ht.Add("@Type", Type);
                        Ht.Add("@TrasntionID", Trid.Text);
                        Ht.Add("@EmpID", lblEmpid.Text);
                        Ht.Add("@ReleaseType", ddlreleaseType.SelectedValue);
                        Ht.Add("@MaxSalary", MaxSalary);
                        Ht.Add("@ModeofPayment", ddlpaymentMode.SelectedValue);
                        Ht.Add("@NetPay", lblactualAmount.Text);
                        Ht.Add("@ReleasedAmount", ReleasedAmount);
                        Ht.Add("@Released_by", UserId);
                        Ht.Add("@Month", MonthYear);
                        Ht.Add("@IssueMode", ddloption.SelectedValue);
                        Ht.Add("@NoOfDays", NOD);
                        Ht.Add("@SalaryReleaseType", SalaryReleaseType);
                        Ht.Add("@OtherDed", OtherDed);
                        Ht.Add("@ClientID", lblClientID.Text);
                        Ht.Add("@DesignationID", lblDesignationID.Text);

                        int Status = config.ExecuteNonQueryParamsAsync(SPName, Ht).Result;
                    }
                }
            }
            btnRelease.Enabled = true;
            GetSalaryData();
            GetMaxTrID();
        }

        protected void GVSalaryRelease_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

            string date = string.Empty;
            string MonthYear = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();
            MonthYear = month + Year.Substring(2, 2);

            if (e.CommandName == "View")
            {
                Label lblEmpid = row.FindControl("lblEmpid") as Label;
                ModalPopupExtender1.Show();

                string Qry = "select * from SalaryRelease where Month='" + MonthYear + "' and EmpID='" + lblEmpid.Text + "'";
                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
                if (dt.Rows.Count > 0)
                {
                    GvSalaryreleasePOPUP.DataSource = dt;
                    GvSalaryreleasePOPUP.DataBind();
                }
                else
                {
                    GvSalaryreleasePOPUP.DataSource = null;
                    GvSalaryreleasePOPUP.DataBind();
                }
            }
        }

        protected void ddloption_SelectedIndexChanged(object sender, EventArgs e)
        {
            GVSalaryRelease.DataSource = null;
            GVSalaryRelease.DataBind();
            ddlSectorID.Items.Clear();
            ddlSectorname.Items.Clear();
            ddlreleaseType.SelectedIndex = 0;
            ddlpaymentMode.SelectedIndex = 0;
            txtmaxsalary.Text = "0";
            GetMaxTrID();

            string date = string.Empty;
            string MonthYear = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }

            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();
            MonthYear = month + Year.Substring(2, 2);

            LoadSectorNames(MonthYear);
        }

        protected void ddlPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetSalaryData();
        }

        protected void ddlComponentsType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetSalaryData();
        }
    }
}
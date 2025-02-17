using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using KLTS.Data;
using DemoSite.Portal.DAL;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Collections;

namespace DemoSite.Portal.Module_Reports
{
    public partial class ZeroAttendanceReport : System.Web.UI.Page
    {
        AppConfiguration Config = new AppConfiguration();
        GridViewExportUtil GVUtill = new GridViewExportUtil();
        DataTable dt;

        string GRVPrefix = "";
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string Elength = "";
        string Clength = "";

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
                    HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli1");
                    if (emplink != null)
                    {
                        emplink.Attributes["class"] = "current";
                    }
                }


            }

        }

        protected void GetWebConfigdata()
        {
            if (Session.Keys.Count > 0)
            {
                EmpIDPrefix = Session["EmpIDPrefix"].ToString();
                CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        public string GetMonthName()
        {
            string monthname = string.Empty;
            int payMonth = 0;
            DateTimeFormatInfo mfi = new DateTimeFormatInfo();

            DateTime date = Convert.ToDateTime(txtmonth.Text, CultureInfo.GetCultureInfo("en-gb"));
            monthname = mfi.GetMonthName(date.Month).ToString();
            //payMonth = GetMonth(monthname);

            return monthname;
        }

        public string GetMonthOfYear()
        {
            string MonthYear = "";

            int month = GetMonthBasedOnSelectionDateorMonth();
            if (month.ToString().Length == 4)
            {
                MonthYear = "20" + month.ToString().Substring(2, 2);
            }
            if (month.ToString().Length == 3)
            {
                MonthYear = "20" + month.ToString().Substring(1, 2);

            }
            return MonthYear;
        }

        public int GetMonthBasedOnSelectionDateorMonth()
        {

            var testDate = 0;
            string EnteredDate = "";

            #region Validation

            if (txtmonth.Text.Trim().Length > 0)
            {

                try
                {

                    testDate = GlobalData.Instance.CheckEnteredDate(txtmonth.Text);
                    if (testDate > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('You Are Entered Invalid  DATE.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return 0;
                    }
                    EnteredDate = DateTime.Parse(txtmonth.Text, CultureInfo.GetCultureInfo("en-gb")).ToString();
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('You Are Entered Invalid  DATE.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                    return 0;
                }
            }
            #endregion


            #region  Month Get Based on the Control Selection
            int month = 0;

            DateTime date = DateTime.Parse(txtmonth.Text, CultureInfo.GetCultureInfo("en-gb"));
            month = Timings.Instance.GetIdForEnteredMOnth(date);
            return month;



            #endregion
        }

        public string GetMonth()
        {
            string month = "";
            string year = "";
            string DateVal = "";
            DateTime date;


            if (txtmonth.Text != "")
            {

                month = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-GB")).Month.ToString();
                year = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-GB")).Year.ToString();

            }

            DateVal = month + year.Substring(2, 2);
            return DateVal;

        }

        protected void btn_Submit_Click(object sender, EventArgs e)
        {
            int status = 0;
            int testDate = 0;
            string DateOFLeaving = "01/01/1900";
            for (int i = 0; i < GVListEmployees.Rows.Count; i++)
            {
                CheckBox chkempid = GVListEmployees.Rows[i].FindControl("chkindividual") as CheckBox;
                if (chkempid.Checked == true)
                {
                    Label lblEmpId = GVListEmployees.Rows[i].FindControl("lblEmpId") as Label;
                    TextBox txtDOL = GVListEmployees.Rows[i].FindControl("txtDOL") as TextBox;

                    if (txtDOL.Text.Length > 0)
                    {
                        if (txtDOL.Text == "0")
                        {
                            lblMsg.Text = "You Are Entered Invalid Date Of Leaving for Empid='" + lblEmpId.Text + "'.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990";
                            return;
                        }

                        if (txtDOL.Text.Trim().Length > 0)
                        {
                            testDate = GlobalData.Instance.CheckEnteredDate(txtDOL.Text);
                            if (testDate > 0)
                            {
                                lblMsg.Text = "You Are Entered Invalid Date Of Leaving for Empid='" + lblEmpId.Text + "'.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990";
                                return;
                            }
                        }
                        DateOFLeaving = Timings.Instance.CheckDateFormat(txtDOL.Text);
                    }
                    else
                    {
                        if (txtDofleaving.Text.Length > 0)
                        {
                            if (txtDofleaving.Text == "0")
                            {
                                lblMsg.Text = "You Are Entered Invalid Nominee Date of Leaving for Empid='" + lblEmpId.Text + "'.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990";
                                return;
                            }

                            if (txtDofleaving.Text.Trim().Length > 0)
                            {
                                testDate = GlobalData.Instance.CheckEnteredDate(txtDofleaving.Text);
                                if (testDate > 0)
                                {
                                    lblMsg.Text = "You Are Entered Invalid Date Of Leaving for Empid='" + lblEmpId.Text + "'.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990";
                                    return;
                                }
                            }
                            DateOFLeaving = Timings.Instance.CheckDateFormat(txtDofleaving.Text);
                        }
                    }


                    string UpQry = "Update empdetails set Empstatus=0,EmpDtofLeaving='" + DateOFLeaving + "'  where EmpID='" + lblEmpId.Text + "'";
                    status = Config.ExecuteNonQueryWithQueryAsync(UpQry).Result;
                }
            }
            lblMsg.Text = "Employee Details Modified Sucessfully";
            txtDofleaving.Text = "";
            GetData();
        }

        protected void GVListOfClients_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
            }
        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            txtDofleaving.Text = "";
            GetData();
        }

        public void GetData()
        {
            string date = string.Empty;
            string ClientID = "";

            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select The Month');", true);
                return;
            }

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
            }
            string month = DateTime.Parse(date).Month.ToString();
            string Year = DateTime.Parse(date).Year.ToString();

            int B4Year = 0;
            int B4Month = 0;
            string B4Date = "";

            if (month == "01" || month == "1")
            {
                B4Month = 12;
                B4Year = Convert.ToInt16(Year.Substring(2, 2)) - 1;
            }
            else
            {
                B4Month = Convert.ToInt16(month) - 1;
                B4Year = Convert.ToInt16(Year.Substring(2, 2));
            }
            B4Date = B4Month.ToString() + B4Year.ToString();

            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();
            SPName = "BulkLeftEmployeeDetails";


            HTPaysheet.Add("@month", month + Year.Substring(2, 2));
            HTPaysheet.Add("@B4Month", B4Date);

            DataTable dt = Config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;
            if (dt.Rows.Count > 0)
            {
                GVListEmployees.DataSource = dt;
                GVListEmployees.DataBind();
                btn_Submit.Visible = true;
                txtDofleaving.Visible = true;
                lbldol.Visible = true;
            }
            else
            {
                GVListEmployees.DataSource = null;
                GVListEmployees.DataBind();
                btn_Submit.Visible = false;
                txtDofleaving.Visible = false;
                lbldol.Visible = false;
            }
        }

    }
}
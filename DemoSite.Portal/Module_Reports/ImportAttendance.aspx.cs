using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;
using System.Data.OleDb;
using KLTS.Data;
using DemoSite.Portal.DAL;
using ClosedXML.Excel;
using System.Linq;
using System.Web.Services;
using System.Collections.Generic;

namespace DemoSite.Portal
{
    public partial class ImportAttendance : System.Web.UI.Page
    {
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";
        string HomeBranch = "";

        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil util = new GridViewExportUtil();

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

                
            }
        }

        


        protected void GetWebConfigdata()
        {
            if (Session.Keys.Count > 0)
            {
                EmpIDPrefix = Session["EmpIDPrefix"].ToString();
                CmpIDPrefix = Session["CmpIDPrefix"].ToString();
                BranchID = Session["BranchID"].ToString();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        public void GoToLoginPage()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Your Session Expired.Please Login');", true);
            Response.Redirect("~/login.aspx");
        }

        protected void Fillcname()
        {
            if (ddlClientID.SelectedIndex > 0)
            {
                ddlCName.SelectedValue = ddlClientID.SelectedValue;
            }
            else
            {
                ddlCName.SelectedIndex = 0;
            }
        }

        protected void FillClientid()
        {
            if (ddlCName.SelectedIndex > 0)
            {
                ddlClientID.SelectedValue = ddlCName.SelectedValue;
            }
            else
            {
                ddlClientID.SelectedIndex = 0;
            }
        }

        protected void LoadClientNames()
        {
            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            DataTable DtClientids = GlobalData.Instance.LoadCNames(CmpIDPrefix, dtBranch);
            if (DtClientids.Rows.Count > 0)
            {
                ddlCName.DataValueField = "Clientid";
                ddlCName.DataTextField = "clientname";
                ddlCName.DataSource = DtClientids;
                ddlCName.DataBind();
            }
            ddlCName.Items.Insert(0, "-Select-");

        }

        protected void LoadClientList()
        {
            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            DataTable DtClientNames = GlobalData.Instance.LoadCIds(CmpIDPrefix, dtBranch);
            if (DtClientNames.Rows.Count > 0)
            {
                ddlClientID.DataValueField = "Clientid";
                ddlClientID.DataTextField = "Clientid";
                ddlClientID.DataSource = DtClientNames;
                ddlClientID.DataBind();
            }
            ddlClientID.Items.Insert(0, "-Select-");
        }

     

       

        protected void ddlClientID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
               
                
               
                if (ddlClientID.SelectedIndex > 0)
                {

                    ddlCName.SelectedValue = ddlClientID.SelectedValue;
                   
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
            }
        }

        protected void ddlCName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
               
                txtmonth.Text = "";
                if (ddlCName.SelectedIndex > 0)
                {
                    ddlClientID.SelectedValue = ddlCName.SelectedValue;
                }
                else
                {
                }
            }
            catch (Exception ex)
            {

            }
        }

     

        protected void btnExport_Click(object sender, EventArgs e)
        {
           

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            if (ddloption.SelectedIndex == 1)
            {
                string date = string.Empty;

                if (txtmonth.Text.Trim().Length > 0)
                {
                    date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                }

                string month = DateTime.Parse(date).Month.ToString();
                string Year = DateTime.Parse(date).Year.ToString();

                string Month = month + Year.Substring(2, 2);

                if (ddlClientID.SelectedIndex > 0 && txtmonth.Text.Trim().Length != 0)
                {

                    string sqldeleteempattendance = "delete empattendance where clientid='" + ddlClientID.SelectedValue + "' and month='" + Month + "'";
                    int status = config.ExecuteNonQueryWithQueryAsync(sqldeleteempattendance).Result;

                    sqldeleteempattendance = "delete EmpAtt_FieldsData where clientid='" + ddlClientID.SelectedValue + "' and month='" + Month + "'";
                    status = config.ExecuteNonQueryWithQueryAsync(sqldeleteempattendance).Result;

                    if (status > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "getSummaryData('');", true);

                    }

                }
            }
        }


        protected void ddloption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddloption.SelectedIndex == 1)
            {
                LoadClientList();
                LoadClientNames();
                lblclientid.Visible = true;
                lblclientname.Visible = true;
                ddlClientID.Visible = true;
                ddlCName.Visible = true;
                btnClear.Visible = true;
            }
            else
            {
                lblclientid.Visible = false;
                lblclientname.Visible = false;
                ddlClientID.Visible = false;
                ddlCName.Visible = false;
                btnClear.Visible = false;
            }
        }

        protected void lnkempnameImportfromexcel_Click(object sender, EventArgs e)
        {
            //Code Commented By Komali on 11/11/2021

            //Added By Komali on 11/11/2021
            string FieldsQuery = "select FieldName,ColumnName from EmpAttandance_Fields order by CalculationType desc";
            DataTable DT = config.ExecuteAdaptorAsyncWithQueryParams(FieldsQuery).Result;

            DataTable DTFields = new DataTable();
            DTFields.Columns.Add("Client ID");
            DTFields.Columns.Add("Emp ID");
            DTFields.Columns.Add("Emp Name");
            DTFields.Columns.Add("Designation ID");
            DTFields.Columns.Add("Stop Payment");
            if (DT.Rows.Count > 0)
            {
                for (var i = 0; i < DT.Rows.Count; i++)
                {
                    var ColumnName = DT.Rows[i]["FieldName"].ToString();
                    DTFields.Columns.Add(ColumnName);
                }
            }
            //if (DTFields.Rows.Count > 0)
            //{
            DataTable ReportDt = new DataTable("ReportData");
            DataSet ds = new DataSet();
            ReportDt = DTFields;
            ds.Tables.Add(ReportDt);
            using (XLWorkbook wb = new XLWorkbook())
            {
                DataTable dtk = ds.Tables[0];
                var ws = wb.Worksheets.Add(dtk);
                ws.Name = "Report";
                ws.Tables.FirstOrDefault().ShowAutoFilter = false;
                ws.Table(0).Theme = XLTableTheme.None; // Remove Theme.
                ws.Table(0).Style.Border.OutsideBorder = XLBorderStyleValues.None;
                ws.Table(0).Style.Border.TopBorder = XLBorderStyleValues.None;
                ws.Table(0).Style.Border.RightBorder = XLBorderStyleValues.None;
                ws.Table(0).Style.Border.LeftBorder = XLBorderStyleValues.None;
                ws.Columns().AdjustToContents();
                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename= Employee Attendance.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
            //}
        }

    }
}
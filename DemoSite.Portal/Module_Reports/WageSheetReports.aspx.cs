

using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using KLTS.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Collections;
using DemoSite.Portal.DAL;
using System.IO;
using OfficeOpenXml;
using System.Linq;
using ClosedXML.Excel;

namespace DemoSite.Portal.Module_Reports
{
    public partial class Wagesheetreport : System.Web.UI.Page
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

        public string GetMonth()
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

            return monthnew;
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {

            GVClientsData.DataSource = null;
            GVClientsData.DataBind();

            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();

            if (txtmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                return;
            }

            else
            {

                string monthnew = GetMonth() ;

                SPName = "GetClientList";
                HTPaysheet.Add("@month", monthnew);
                HTPaysheet.Add("@CmpIDPrefix", CmpIDPrefix);


            }

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;
            if (dt.Rows.Count > 0)
            {
                GVClientsData.DataSource = dt;
                GVClientsData.DataBind();

                lbtn_Export.Visible = true;
            }

        }

        protected void ClearData()
        {
            GVGridDetails.DataSource = null;
            GVGridDetails.DataBind();
            GVClientsData.DataSource = null;
            GVClientsData.DataBind();
        }

        protected void lbtn_ExportNew_Click(object sender, EventArgs e)
        {
            try
            {

                string date = string.Empty;

                if (txtmonth.Text.Trim().Length > 0)
                {
                    date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                }
                string monthnew = string.Empty;

                string month = DateTime.Parse(date).Month.ToString();
                string Year = DateTime.Parse(date).Year.ToString();
                var SPName = "";
                Hashtable HTPaysheet = new Hashtable();

                monthnew = month + Year.Substring(2, 2);
                SPName = "WageSheetALL";
                HTPaysheet.Add("@month", monthnew);
                DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;
                if (dt.Rows.Count > 0)
                {
                    string filename = "WageSheetALL.xls";

                    var products = dt;
                    ExcelPackage excel = new ExcelPackage();
                    var workSheet = excel.Workbook.Worksheets.Add("WageSheetALL");
                    var totalCols = products.Columns.Count;
                    var totalRows = products.Rows.Count;

                    for (var col = 1; col <= totalCols; col++)
                    {
                        workSheet.Cells[1, col].Value = products.Columns[col - 1].ColumnName;
                        workSheet.Cells[workSheet.Dimension.Address].AutoFitColumns();
                    }
                    for (var row = 1; row <= totalRows; row++)
                    {
                        for (var col = 0; col < totalCols; col++)
                        {
                            workSheet.Cells[row + 1, col + 1].Value = products.Rows[row - 1][col];
                        }

                    }
                    using (var memoryStream = new MemoryStream())
                    {
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment ;filename=\"" + filename + "\"");
                        excel.SaveAs(memoryStream);
                        memoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('The details Are Not Available What you are searching...');", true);
                }
            }
            catch (Exception ex)
            {

            }
        }
       
        protected void GVGridDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[0].Text.Contains("Total"))
                {
                    e.Row.Font.Bold = true; // This will make row bold
                }
            }
        }

        protected void lbtn_Export_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtmonth.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please Select The Month')", true);
                    return;
                }

                string month = GetMonth();

                var list = new List<string>();

                if (GVClientsData.Rows.Count > 0)
                {
                    for (int i = 0; i < GVClientsData.Rows.Count; i++)
                    {
                        CheckBox chkclientid = GVClientsData.Rows[i].FindControl("chkindividual") as CheckBox;
                        Label lblclientid = GVClientsData.Rows[i].FindControl("lblclientid") as Label;
                        Label lblmonth = GVClientsData.Rows[i].FindControl("lblmonth") as Label;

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


                DataTable dt = null;

                string SPName = "USP_EMPWAGESHEETREPORTFromTo";
                Hashtable ht = new Hashtable();
                ht.Add("@ClientIDList", dtClientList);
                ht.Add("@Month", month);

                dt = config.ExecuteAdaptorWithParams(SPName, ht).Result;

                if (dt.Rows.Count > 0)
                {
                    foreach (var column in dt.Columns.Cast<DataColumn>().ToArray())
                    {
                        if (dt.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                            dt.Columns.Remove(column);
                    }

                    DataTable ReportDt = new DataTable("ReportData");
                    DataSet ds = new DataSet();
                    ReportDt = dt;
                    ds.Tables.Add(ReportDt);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        DataTable dtk = ds.Tables[0];
                        var ws = wb.Worksheets.Add(dtk);
                        ws.Name = "Report";
                        ws.Tables.FirstOrDefault().ShowAutoFilter = false;
                        ws.Table(0).Theme = XLTableTheme.None; // Remove Theme.
                        ws.Table(0).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        ws.Columns().AdjustToContents();
                        ws.Row(1).Style.Font.Bold = true;
                        ws.Row(dt.Rows.Count + 1).Style.Font.Bold = true;
                        ws.Row(1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        //New code changes done by mahesh goud on 2023-07-11 ticketno 013639
                        Response.AddHeader("content-disposition", "attachment;filename="+ dt.Rows[0]["Client Name"] + " Wages for the Month of "+txtmonth.Text+" Report.xlsx");
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }


    }
}


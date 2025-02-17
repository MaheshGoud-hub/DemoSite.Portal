using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Collections;
using DemoSite.Portal.DAL;
using System.IO;
using ClosedXML.Excel;
using System.Linq;

namespace DemoSite.Portal
{
    public partial class EmpSummary : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string EmpIDPrefix = "";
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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli1");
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
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
        }



        protected void ClearData()
        {
            LblResult.Text = "";
            GVListEmployees.DataSource = null;
            GVListEmployees.DataBind();
        }


        protected void btn_Submit_Click(object sender, EventArgs e)
        {
            LblResult.Visible = true;

            if (txtEmpid.Text.Trim() == "")
            {
                LblResult.Text = "Please Select Employee Id/Employee Name";
                return;
            }
            else
            {

                DisplayData();

            }


        }

        protected void GetEmpid()
        {

            #region  Old Code
            string Sqlqry = "select empid+' - '+Oldempid Empid from empdetails where Branch in (" + BranchID + ") and  (empfname+' '+empmname+' '+emplname)  like '" + txtName.Text + "'  and empid like '%" + EmpIDPrefix + "%'";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Sqlqry).Result;
            if (dt.Rows.Count > 0)
            {
                try
                {
                    txtEmpid.Text = dt.Rows[0]["Empid"].ToString();

                }
                catch (Exception ex)
                {
                    // MessageLabel.Text = ex.Message;
                }
            }
            else
            {
                txtEmpid.Text = "";
                txtName.Text = "";
            }
            #endregion // End Old Code

        }

        protected void txtName_TextChanged(object sender, EventArgs e)
        {
            GetEmpid();
        }

        protected void txtEmpid_TextChanged(object sender, EventArgs e)
        {
            GetEmpName();
        }


        protected void GetEmpName()
        {
            if (txtEmpid.Text.Length > 0)
            {
                string Sqlqry = "select (empfname+' '+empmname+' '+emplname) as empname,EmpDesgn from empdetails where Branch in (" + BranchID + ") and  empid='" + txtEmpid.Text + "' ";
                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Sqlqry).Result;
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        txtName.Text = dt.Rows[0]["empname"].ToString();

                    }
                    catch (Exception ex)
                    {
                        // MessageLabel.Text = ex.Message;
                    }
                }
                else
                {
                    txtEmpid.Text = "";
                    txtName.Text = "";
                }
            }

        }



        //Code Modified By Komali on 13/11/2021
        protected void DisplayData()
        {
            string monthnew = string.Empty;
            string sqlqry = string.Empty;
            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();
            SPName = "USP_EmpSummaryReport";
            HTPaysheet.Add("@EmpID", txtEmpid.Text);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;

            if (dt.Rows.Count > 0)
            {
                lbtn_Export.Visible = true;
                foreach (var column in dt.Columns.Cast<DataColumn>().ToArray())
                {
                    if (dt.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                        dt.Columns.Remove(column);
                }
                GVListEmployees.DataSource = dt;
                GVListEmployees.DataBind();
            }
            else
            {
                lbtn_Export.Visible = false;
                GVListEmployees.DataSource = null;
                GVListEmployees.DataBind();
            }
        }

        protected void lbtn_Export_Click(object sender, EventArgs e)
        {
            //Code Updated by Komali on 13/11/2021

            string monthnew = string.Empty;
            string sqlqry = string.Empty;
            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();
            SPName = "USP_EmpSummaryReport";
            HTPaysheet.Add("@EmpID", txtEmpid.Text);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;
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
                    Response.AddHeader("content-disposition", "attachment;filename= EmployeeSummary.xlsx");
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

    }
}
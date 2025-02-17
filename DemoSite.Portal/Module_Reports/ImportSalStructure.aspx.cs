using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DemoSite.Portal.DAL;
using ClosedXML.Excel;
using ExcelDataReader;
using KLTS.Data;

namespace DemoSite.Portal.Module_Reports
{
    public partial class ImportSalStructure : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();

        string Emp_id = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            Emp_id = Session["Emp_Id"].ToString();
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please enter From Date');", true);
                return;
            }

            var FromDate = "01/01/1900";

            if (txtFromDate.Text.Trim().Length != 0)
            {
                FromDate = Timings.Instance.CheckDateFormat(txtFromDate.Text);

                if (txtFromDate.Text.Trim().Substring(0, 2) != "01")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('From date should be 1st date of the month');", true);
                    return;
                }
            }




            var ToDate = "01/01/1900";

            if (txtToDate.Text.Trim().Length != 0)
            {
                ToDate = Timings.Instance.CheckDateFormat(txtToDate.Text);
            }



            string Sheetname = string.Empty;
            Sheetname = FlUpload.PostedFile.FileName;

            string qrychk = "select top(1) * from EMPSalaryStrucure_data where isnull(SheetName,'')='" + Sheetname + "'";
            DataTable dtchk = config.ExecuteAdaptorAsyncWithQueryParams(qrychk).Result;
            if (dtchk.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Attached excel Sheet is already uploaded');", true);
                return;
            }


            string filePath = Server.MapPath("~/ImportDocuments/") + Path.GetFileName(FlUpload.PostedFile.FileName);
            FlUpload.PostedFile.SaveAs(filePath);

            string extn = Path.GetExtension(FlUpload.PostedFile.FileName);
            string filename = Sheetname;
            FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            IExcelDataReader reader = null;
            var totalrecords = 0;

            if (extn.EndsWith(".xls") || extn.EndsWith(".xlsx"))
            {
                if (extn.EndsWith(".xls"))
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                }
                else
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }

                var finalRecords = new DataTable();

                var IRecordStatus = 0;

                if (reader != null)
                {
                    DataSet excelRecords = reader.AsDataSet();
                    reader.Close();
                    totalrecords = excelRecords.Tables[0].Rows.Count;
                    finalRecords = excelRecords.Tables[0];


                    DataTable dtsal = new DataTable();
                    dtsal.Columns.Add("Emp ID");


                    string FieldsQueryN = "select FieldID,FieldName,ColumnName from customfield where ColumnName not like 'SWDesignation' order by FieldID asc";
                    DataTable DTN = config.ExecuteAdaptorAsyncWithQueryParams(FieldsQueryN).Result;

                    if (DTN.Rows.Count > 0)
                    {
                        for (int i = 0; i < DTN.Rows.Count; i++)
                        {
                            dtsal.Columns.Add(DTN.Rows[i]["FieldName"].ToString());
                        }
                    }

                    for (var i = 1; i < finalRecords.Rows.Count; i++)
                    {
                        DataRow dr = finalRecords.Rows[i];
                        dtsal.Rows.Add(dr.ItemArray);
                    }

                    var DTRowsCnt = dtsal.Rows.Count;

                    DataTable EmpSSDT = new DataTable();
                    EmpSSDT.Columns.Add("FieldID");
                    EmpSSDT.Columns.Add("FieldValue");
                    EmpSSDT.Columns.Add("ID");
                    EmpSSDT.Columns.Add("FromDate");
                    EmpSSDT.Columns.Add("ToDate");
                    EmpSSDT.Columns.Add("EmpID");
                    EmpSSDT.Columns.Add("EmpRemarks");
                    EmpSSDT.Columns.Add("RowNo");

                    for (var i = 0; i < DTRowsCnt; i++)
                    {
                        EmpSSDT.Rows.Clear();

                        var EmpID = dtsal.Rows[i]["Emp ID"].ToString().Trim();

                        string maxENqry = "select isnull(max(Excel_No),0) as ExcelNo from EMPSalaryStrucure_data";
                        DataTable dtENqry = config.ExecuteAdaptorAsyncWithQueryParams(maxENqry).Result;

                        int ExcelNo = 1;

                        if (dtENqry.Rows.Count > 0)
                        {
                            ExcelNo = int.Parse(dtENqry.Rows[0]["ExcelNo"].ToString()) + 1;
                        }


                        for (var j = 0; j < dtsal.Columns.Count; j++)
                        {
                            var ColumnName = dtsal.Columns[j].ColumnName.ToString();
                            var FieldID = "0";

                            for (var id = 0; id < DTN.Rows.Count; id++)
                            {
                                var FieldName = DTN.Rows[id]["FieldName"].ToString();

                                if (FieldName == ColumnName)
                                {
                                    FieldID = DTN.Rows[id]["FieldID"].ToString();
                                }
                            }

                            string qrychkn = "select empid from empdetails where empid='" + EmpID + "' or oldempid='" + EmpID + "'";
                            DataTable dtchkn = config.ExecuteAdaptorAsyncWithQueryParams(qrychkn).Result;

                            var empstatus = 0;
                            var EmpRemarks = "";

                            if (dtchkn.Rows.Count > 0)
                            {
                                EmpID = dtchkn.Rows[0]["empid"].ToString();
                                empstatus = 1;
                            }
                            else
                            {
                                empstatus = 0;
                                EmpRemarks = "Emp ID is not available";
                            }

                            string maxIDqry = "select isnull(max(ID),0) as ID from EMPSalaryStrucure_data where empid='" + EmpID + "' ";
                            DataTable dtIDqry = config.ExecuteAdaptorAsyncWithQueryParams(maxIDqry).Result;

                            int ID = 1;

                            if (dtIDqry.Rows.Count > 0)
                            {
                                ID = int.Parse(dtIDqry.Rows[0]["ID"].ToString()) + 1;
                            }



                            if (ColumnName != "Emp ID")
                            {

                                var Value = dtsal.Rows[i][j].ToString();

                                string qrychkCF = "select FieldType,DropDownType from customfield where fieldid='" + FieldID + "'";
                                DataTable dtCF = config.ExecuteAdaptorAsyncWithQueryParams(qrychkCF).Result;

                                var FieldType = "";
                                var DropDownType = "";

                                if (dtCF.Rows.Count > 0)
                                {
                                    FieldType = dtCF.Rows[0]["FieldType"].ToString();
                                    DropDownType = dtCF.Rows[0]["DropDownType"].ToString();
                                }

                                if (FieldType == "DropDown")
                                {
                                    if (DropDownType == "Days")
                                    {
                                        if (Value == "")
                                        {
                                            Value = "Gen";
                                        }
                                    }
                                }

                                if (FieldType == "CheckBox")
                                {
                                    if (Value == "" || Value == "0")
                                    {
                                        Value = "False";
                                    }

                                    else
                                    {
                                        Value = "True";
                                    }
                                }

                                DataRow dr = EmpSSDT.NewRow();
                                dr["FieldID"] = FieldID;
                                dr["FieldValue"] = !string.IsNullOrEmpty(Value) ? Value : "0";
                                dr["ID"] = ID;
                                dr["FromDate"] = FromDate;
                                dr["ToDate"] = ToDate;
                                dr["EmpID"] = EmpID;
                                dr["EmpRemarks"] = EmpRemarks;
                                dr["RowNo"] = i + 2;

                                EmpSSDT.Rows.Add(dr);


                            }
                        }

                        if (EmpSSDT.Rows.Count > 0)
                        {



                            string SPName = "USP_InsUpd_SalStrEmpAtt_Data";
                            Hashtable HtAddcustomFields = new Hashtable();
                            HtAddcustomFields.Add("@DynSalStrAtt_TableType", EmpSSDT);
                            HtAddcustomFields.Add("@EmpID", EmpID);
                            HtAddcustomFields.Add("@Excel_No", ExcelNo);
                            HtAddcustomFields.Add("@Sheetname", Sheetname);
                            HtAddcustomFields.Add("@ExcelUploadedBy", Emp_id);
                            
                            IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;

                            
                        }

                    }

                    if(IRecordStatus>0)
                    {

                    }


                }
            }
        }

        protected void lbtnSampleExport_Click(object sender, EventArgs e)
        {
            DataTable DTFields = new DataTable();
            DTFields.Columns.Add("Emp ID");


            string FieldsQuery = "select FieldName,ColumnName from customfield where ColumnName not like 'SWDesignation' order by FieldID asc";
            DataTable DT = config.ExecuteAdaptorAsyncWithQueryParams(FieldsQuery).Result;

            if (DT.Rows.Count > 0)
            {
                for (var i = 0; i < DT.Rows.Count; i++)
                {
                    var ColumnName = DT.Rows[i]["FieldName"].ToString();
                    DTFields.Columns.Add(ColumnName);
                }
            }




            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("SalStructure");
                ws.Name = "Report";
                ws.Cell(1, 1).InsertTable(DTFields);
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
                Response.AddHeader("content-disposition", "attachment;filename=Sal Structure.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        protected void txtFromDate_TextChanged(object sender, EventArgs e)
        {
            var FromDate = "01/01/1900";

            if (txtFromDate.Text.Trim().Length != 0)
            {
                FromDate = Timings.Instance.CheckDateFormat(txtFromDate.Text);

                string qrytodate = "select convert(nvarchar(10),DATEADD(year, 1, '" + FromDate + "'),103)  as Todate  ";
                DataTable dttodate = config.ExecuteAdaptorAsyncWithQueryParams(qrytodate).Result;

                if (dttodate.Rows.Count > 0)
                {
                    txtToDate.Text = dttodate.Rows[0]["Todate"].ToString();
                }
            }
        }
    }
}
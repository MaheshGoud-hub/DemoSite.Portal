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
using DemoSite.Portal.DAL;
using ClosedXML.Excel;
using System.Linq;

namespace DemoSite.Portal
{
    public partial class EmployeePayments : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";
        string EmpID = "";

        #region Page Load
        // code changes done by dhanalakshmi on 25-8-2022 
        protected void Page_Load(object sender, EventArgs e)
        {
            GetWebConfigdata();
            if (!IsPostBack)
            {
                LoadClientNames();
                LoadClientList();
                LoadMonths();
            }

        }

        #endregion Page Load

        #region On change functions

        protected void ddlClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            if (ddlClients.SelectedIndex > 0)
            {
                Fillcname();
                DisplayData();
            }
        }

        protected void ddlcname_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            if (ddlcname.SelectedIndex > 0)
            {
                FillClientid();
                DisplayData();
            }
        }

        protected void hdnResultSet_TextChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            if (hdnResultSet.Text.Length > 0)
            {
                DisplayData();
            }
        }

        protected void Txt_Month_TextChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            DisplayData();
        }

        protected void ddlmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            DisplayData();
        }

        protected void chckdisplayzero_CheckedChanged(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            DisplayData();
        }

        protected void Chk_Month_CheckedChanged(object sender, EventArgs e)
        {
            if (Chk_Month.Checked == true)
            {
                Txt_Month.Visible = true;
                ddlmonth.SelectedIndex = 0;
                ddlmonth.Visible = false;
            }
            else
            {
                Txt_Month.Visible = false;
                ddlmonth.SelectedIndex = 0;
                ddlmonth.Visible = true;
            }
        }

        #endregion On change functions

        #region Click Events

        protected void LoadGrid_Click(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            GVPaySheetGrid.DataSource = null;
            GVPaySheetGrid.DataBind();
            if (hdnResultSet.Text.Length > 0)
            {
                DisplayData();
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            lblNoRecords.Visible = false;
            string exportType = ddlExportType.SelectedValue;
            string PaymentOptions = ddlpaymenttype.SelectedValue;
            int payMonth = 0;
            if (ddlmonth.SelectedIndex >= 0)
                payMonth = GetMonth(ddlmonth.SelectedValue);
            else
                return;

            int month = GetMonthBasedOnSelectionDateorMonth();
            var ClientID = ddlClients.SelectedValue;
            var ResultSet = hdnResultSet.Text;
            var clientName = ddlcname.SelectedValue;

            string ProcedureName = "USP_GetEMployeePaySheet";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@columns", ResultSet);
            Htclientids.Add("@clientID", ClientID);
            Htclientids.Add("@Month", month);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

            var IncludeZero = chckdisplayzero.Checked;
            if (IncludeZero == false)
            {
                foreach (var column in DT.Columns.Cast<DataColumn>().ToArray())
                {
                    if (DT.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                        DT.Columns.Remove(column);
                }
            }

            DataTable dtEmp = new DataTable("PaySheet");
            dtEmp = DT;
            DataSet ds = new DataSet();
            ds.Tables.Add(dtEmp);

            if (DT.Rows.Count > 0)
            {
                if (exportType == "excel")
                {
                    var ColCount = ds.Tables[0].Columns.Count;
                    var Rowscount = ds.Tables[0].Rows.Count;
                    var FileName = "Paysheet.xls";

                    string strQry = "Select * from CompanyInfo  where   ClientidPrefix='" + CmpIDPrefix + "'";
                    DataTable compInfo = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                    string companyName = "Your Company Name";
                    string companyAddress = "Your Company Address";


                    if (compInfo.Rows.Count > 0)
                    {
                        companyName = compInfo.Rows[0]["CompanyName"].ToString();
                        companyAddress = compInfo.Rows[0]["Address"].ToString().Replace("\r\n", string.Empty);
                    }
                    #region by rajesh for excrel header on 07-06-2023 ticket no :013178
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        DataTable dtk = ds.Tables[0];
                        var ws = wb.Worksheets.Add("Wage Register");
                        ws.Name = "Report";

                        ws.Cell(1, 1).Value = ddlcname.SelectedItem.Text.ToUpper();
                        var title1 = ws.Range(ws.Cell(1, 1), ws.Cell(1, ColCount)).Merge();
                        title1.Merge().Style.Font.SetBold().Font.SetItalic().Font.FontSize = 12;
                        title1.Merge().Style.Font.FontName = "Times New Roman";
                        title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                        ws.Cell(2, 1).Value = "Salary Sheet for the month of " + GetMonthName() + " - " + GetMonthOfYear();

                        title1 = ws.Range(ws.Cell(2, 1), ws.Cell(2, ColCount)).Merge();
                        title1.Merge().Style.Font.SetBold().Font.FontSize = 12;
                        title1.Merge().Style.Font.FontName = "Times New Roman";
                        title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                      var  SPName = "USP_EMPWAGESHEETREPORTFromToHeadings";
                        Hashtable HTPaysheet = new Hashtable();
                        HTPaysheet.Add("@ClientIDs", ClientID);
                        HTPaysheet.Add("@Month", month);
                        HTPaysheet.Add("@Type", "Attendance");
                        DataTable dtAtt = config.ExecuteAdaptorWithParams(SPName, HTPaysheet).Result;

                        int Attcount = 0;

                        int DisAttcount = 0;

                        if (dtAtt.Rows.Count > 0)
                        {
                            foreach (var column in dtAtt.Columns.Cast<DataColumn>().ToArray())
                            {
                                if (dtAtt.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                                    dtAtt.Columns.Remove(column);
                            }

                            Attcount = dtAtt.Columns.Count - 1;

                        }

                        DisAttcount = 6 + Attcount;

                        ws.Cell(3, 1).Value = "";
                        title1 = ws.Range(ws.Cell(3, 1), ws.Cell(3, DisAttcount)).Merge();
                        title1.Merge().Style.Font.SetBold().Font.FontSize = 12;
                        title1.Merge().Style.Font.FontName = "Times New Roman";
                        title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        SPName = "USP_EMPWAGESHEETREPORTFromToHeadings";
                        HTPaysheet = new Hashtable();
                        HTPaysheet.Add("@ClientIDs", ClientID);
                        HTPaysheet.Add("@Month", month);
                        HTPaysheet.Add("@Type", "Earnings");
                        DataTable dtEar = config.ExecuteAdaptorWithParams(SPName, HTPaysheet).Result;

                        int Earcount = 0;


                        if (dtEar.Rows.Count > 0)
                        {
                            foreach (var column in dtEar.Columns.Cast<DataColumn>().ToArray())
                            {
                                if (dtEar.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                                    dtEar.Columns.Remove(column);
                            }

                            Earcount = dtEar.Columns.Count - 1;

                        }



                        ws.Cell(3, DisAttcount + 2).Value = "Earnings";
                        title1 = ws.Range(ws.Cell(3, DisAttcount + 2), ws.Cell(3, DisAttcount + Earcount)).Merge();
                        title1.Merge().Style.Font.SetBold().Font.FontSize = 10;
                        //title1.Merge().Style.Font.FontName = "Century Gothic";
                        title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(3, DisAttcount + 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        SPName = "USP_EMPWAGESHEETREPORTFromToHeadings";
                        HTPaysheet = new Hashtable();
                        HTPaysheet.Add("@ClientIDs", ClientID);
                        HTPaysheet.Add("@Month", month);
                        HTPaysheet.Add("@Type", "Deductions");
                        DataTable dtDed = config.ExecuteAdaptorWithParams(SPName, HTPaysheet).Result;

                        int Dedcount = 0;


                        if (dtDed.Rows.Count > 0)
                        {
                            foreach (var column in dtDed.Columns.Cast<DataColumn>().ToArray())
                            {
                                if (dtDed.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                                    dtDed.Columns.Remove(column);
                            }

                            Dedcount = dtDed.Columns.Count - 1;

                        }

                        string Dedtext = "";

                        if (Dedcount > 0)
                        {
                            Dedtext = "Deductions";


                            ws.Cell(3, DisAttcount + 2 + Earcount).Value = Dedtext;
                            title1 = ws.Range(ws.Cell(3, DisAttcount + 2 + Earcount), ws.Cell(3, DT.Columns.Count - 2)).Merge();
                            title1.Merge().Style.Font.SetBold().Font.FontSize = 10;
                            title1.Merge().Style.Font.FontName = "Times New Roman";
                            title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            ws.Cell(3, DisAttcount + 2 + Earcount).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }


                        ws.Cell(3, DT.Columns.Count - 1).Value = "";
                        title1 = ws.Range(ws.Cell(3, DT.Columns.Count - 1), ws.Cell(3, DT.Columns.Count)).Merge();
                        title1.Merge().Style.Font.SetBold().Font.FontSize = 10;
                        title1.Merge().Style.Font.FontName = "Times New Roman";
                        title1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(3, DT.Columns.Count - 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;




                        ws.Cell(4, 1).InsertTable(dtk);
                        ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Tables.FirstOrDefault().ShowAutoFilter = false;
                        ws.Table(0).Theme = XLTableTheme.None; // Remove Theme.
                        ws.Table(0).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        ws.Table(0).Style.Alignment.WrapText = true;
                        ws.Table(0).Style.Font.FontSize = 8;
                        ws.Table(0).Style.Font.FontName = "Times New Roman";
                        //ws.Columns().AdjustToContents();
                        ws.Row(4).Style.Font.Bold = true;



                        ws.Row(1).Height = 20;
                        ws.Row(2).Height = 20;

                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment ;filename=\"" + FileName + "\"");
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                        #endregion
                    }
                    //using (XLWorkbook wb = new XLWorkbook())
                    //{
                    //    var ws = wb.Worksheets.Add(ds.Tables[0]);
                    //    ws.Name = FileName;
                    //    ws.Tables.FirstOrDefault().ShowAutoFilter = false;
                    //    ws.Table(0).Theme = XLTableTheme.None; // Remove Theme.
                    //    ws.Table(0).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //    ws.Table(0).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    //    ws.Table(0).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    //    ws.Table(0).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    //    ws.Columns().AdjustToContents();
                    //    ws.Row(1).Style.Font.Bold = true;
                    //    ws.Row(1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    //    Response.Clear();
                    //    Response.Buffer = true;
                    //    Response.Charset = "";
                    //    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //    Response.AddHeader("content-disposition", "attachment;filename= CMSPaysheet.xlsx");
                    //    using (var memoryStream = new MemoryStream())
                    //    {
                    //        wb.SaveAs(memoryStream);
                    //        memoryStream.WriteTo(Response.OutputStream);
                    //        Response.Flush();
                    //        Response.End();
                    //    }
                    //}

                }
                if (exportType == "pdf")
                {
                    string PDFProcedureName = "USP_ExportPaySheet_PDF";
                    Hashtable HtPDFclientids = new Hashtable();
                    HtPDFclientids.Add("@clientID", ClientID);
                    HtPDFclientids.Add("@Month", month);
                    System.Data.DataTable PDFDT = config.ExecuteAdaptorAsyncWithParams(PDFProcedureName, HtPDFclientids).Result;
                    GeneratePDF(PDFDT);
                }
            }
            else
            {
                lblNoRecords.Visible = true;
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            var clientID = ddlClients.SelectedValue;
            var month = GetMonthBasedOnSelectionDateorMonth();
            string ProcedureName = "USP_PaySheetCalculation";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@clientID", clientID);
            Htclientids.Add("@Month", month);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            if (DT.Rows.Count > 0)
            {
                DisplayData();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert(' Attendance Not  avaialable For This client');", true);
                return;
            }
        }

        protected void GeneratePDF(DataTable dtqry)
        {
            int Fontsize = Convert.ToInt16(ddlfontSize.SelectedValue);
            string FontStyle = "calibri";

            string strQry = "Select * from CompanyInfo  where   ClientidPrefix='" + CmpIDPrefix + "'";
            DataTable compInfo = SqlHelper.Instance.GetTableByQuery(strQry);
            string companyName = "Your Company Name";
            string companyAddress = "Your Company Address";

            if (compInfo.Rows.Count > 0)
            {
                companyName = compInfo.Rows[0]["CompanyName"].ToString();
                companyAddress = compInfo.Rows[0]["Address"].ToString();
            }

            if (dtqry.Rows.Count > 0)
            {
                foreach (var column in dtqry.Columns.Cast<DataColumn>().ToArray())
                {
                    if (dtqry.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                        dtqry.Columns.Remove(column);
                }

                string tempDescription = dtqry.Rows[0]["Description"].ToString();
                string ClientName = dtqry.Rows[0]["Client Name"].ToString();
                string ClientAddress = dtqry.Rows[0]["ClientAddress"].ToString();

                MemoryStream ms = new MemoryStream();
                Document document = new Document(PageSize.LEGAL.Rotate());
                // var output = new FileStream(fileheader2, FileMode., FileAccess.Write, FileShare.None);
                var writer = PdfWriter.GetInstance(document, ms);
                document.Open();
                BaseFont bf = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                string imagepath1 = Server.MapPath("images");

                #region PDF Headers
                PdfPTable tables = new PdfPTable(19);
                tables.TotalWidth = 999f;
                tables.LockedWidth = true;
                float[] widths = new float[] { 1f, 2.5f, 3f, 3f, 1.5f, 1.5f, 2f, 2f, 2f, 2f, 1.5f, 2f, 1.5f, 1.5f, 1.5f, 2f, 2f, 2f, 2f };
                tables.SetWidths(widths);

                PdfPCell cellspace = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellspace.HorizontalAlignment = 1;
                cellspace.Colspan = 19;
                cellspace.Border = 0;
                tables.AddCell(cellspace);

                PdfPCell cellform = new PdfPCell(new Phrase("FORM XVII REGISTER OF WAGES", FontFactory.GetFont(FontStyle, Fontsize + 2, Font.BOLD | Font.UNDERLINE, BaseColor.BLACK)));
                cellform.HorizontalAlignment = 1;
                cellform.Colspan = 19;
                cellform.Border = 0;
                tables.AddCell(cellform);
                tables.AddCell(cellspace);
                tables.AddCell(cellspace);

                PdfPCell cellrule = new PdfPCell(new Phrase("[Vide Rule 78 (1) (a) (i) of Contract Labour (Reg. & Abolition) Central & T.S.Rules]", FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellrule.HorizontalAlignment = 1;
                cellrule.Colspan = 19;
                cellrule.Border = 0;
                tables.AddCell(cellrule);


                tables.AddCell(cellspace);
                tables.AddCell(cellspace);

                PdfPCell cellwage = new PdfPCell(new Phrase("Name and Address of Contractor :", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellwage.HorizontalAlignment = 0;
                cellwage.Colspan = 4;
                cellwage.Border = 0;
                tables.AddCell(cellwage);
                PdfPCell cellyearem = new PdfPCell(new Phrase(companyName + "\n" + companyAddress, FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellyearem.HorizontalAlignment = 0;
                cellyearem.Colspan = 4;
                cellyearem.Border = 0;
                tables.AddCell(cellyearem);


                PdfPCell cellweek = new PdfPCell(new Phrase(" Name and Address of Establishment in /\n under which contract is carried on : ", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellweek.HorizontalAlignment = 0;
                cellweek.Colspan = 6;
                cellweek.Border = 0;
                tables.AddCell(cellweek);
                PdfPCell cellweek1 = new PdfPCell(new Phrase(tempDescription, FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellweek1.HorizontalAlignment = 0;
                cellweek1.Colspan = 5;
                cellweek1.Border = 0;
                tables.AddCell(cellweek1);

                tables.AddCell(cellspace);


                PdfPCell cellyeare = new PdfPCell(new Phrase("Wage Period : ", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellyeare.HorizontalAlignment = 0;
                cellyeare.Colspan = 4;
                cellyeare.Border = 0;
                tables.AddCell(cellyeare);
                PdfPCell cellyeare1 = new PdfPCell(new Phrase(GetMonthName() + " ' " + GetMonthOfYear(), FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellyeare1.HorizontalAlignment = 0;
                cellyeare1.Colspan = 4;
                cellyeare1.Border = 0;
                tables.AddCell(cellyeare1);
                tables.AddCell(cellspace);

                PdfPCell cellname = new PdfPCell(new Phrase("Name and location Work :", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellname.HorizontalAlignment = 0;
                cellname.Colspan = 4;
                cellname.Border = 0;
                tables.AddCell(cellname);
                PdfPCell cellname1 = new PdfPCell(new Phrase("maintenance & Electrical Services", FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellname1.HorizontalAlignment = 0;
                cellname1.Colspan = 4;
                cellname1.Border = 0;
                tables.AddCell(cellname1);

                PdfPCell cellnameofemp = new PdfPCell(new Phrase(" Name and address of principal employer :", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                cellnameofemp.HorizontalAlignment = 0;
                cellnameofemp.Colspan = 6;
                cellnameofemp.Border = 0;
                tables.AddCell(cellnameofemp);
                //ClientName + "\n" +
                PdfPCell cellnameofemp1 = new PdfPCell(new Phrase(ClientAddress, FontFactory.GetFont(FontStyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                cellnameofemp1.HorizontalAlignment = 0;
                cellnameofemp1.Colspan = 5;
                cellnameofemp1.Border = 0;
                tables.AddCell(cellnameofemp1);
                tables.AddCell(cellspace);
                tables.AddCell(cellspace);
                tables.AddCell(cellspace);
                tables.AddCell(cellspace);
                document.Add(tables);
                #endregion PDFHeaders

                #region Grid

                PdfPTable table = new PdfPTable(dtqry.Columns.Count - 4);
                table.TotalWidth = 999f;
                table.LockedWidth = true;
                float[] width = new float[dtqry.Columns.Count - 4];
                for (var i = 0; i < (dtqry.Columns.Count - 4); i++)
                {
                    if (i == 0)
                    {
                        width[i] = 1.2f;
                    }
                    else if (i == 1)
                    {
                        width[i] = 3f;
                    }
                    else
                    {
                        width[i] = 2f;
                    }

                }
                table.SetWidths(width);

                PdfPCell TableHeadCell;
                foreach (DataColumn dcol in dtqry.Columns)
                {
                    if (dcol.ColumnName != "Client ID" && dcol.ColumnName != "Client Name" && dcol.ColumnName != "Description" && dcol.ColumnName != "ClientAddress")
                    {
                        TableHeadCell = new PdfPCell(new Phrase(dcol.ColumnName, FontFactory.GetFont(FontStyle, Fontsize, iTextSharp.text.Font.BOLD, BaseColor.BLACK)));
                        TableHeadCell.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        TableHeadCell.Colspan = 1;
                        TableHeadCell.BorderWidthLeft = 0.2f;
                        TableHeadCell.BorderWidthRight = 0.2f;
                        TableHeadCell.BorderWidthTop = 0.2f;
                        TableHeadCell.BorderWidthBottom = 0.2f;
                        table.AddCell(TableHeadCell);
                    }

                }

                #region RowData
                PdfPCell RowDataCell;

                for (var i = 0; i < dtqry.Rows.Count; i++)
                {
                    foreach (DataColumn dcol in dtqry.Columns)
                    {
                        if (dcol.ColumnName != "Client ID" && dcol.ColumnName != "Client Name" && dcol.ColumnName != "Description" && dcol.ColumnName != "ClientAddress")
                        {
                            var ColumnName = dcol.ColumnName;
                            string Value = dtqry.Rows[i][ColumnName].ToString();
                            RowDataCell = new PdfPCell(new Phrase(Value, FontFactory.GetFont(FontStyle, Fontsize, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                            RowDataCell.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            RowDataCell.Colspan = 1;
                            RowDataCell.PaddingBottom = 5;
                            RowDataCell.BorderWidthLeft = 0.2f;
                            RowDataCell.BorderWidthRight = 0.2f;
                            RowDataCell.BorderWidthTop = 0.2f;
                            RowDataCell.BorderWidthBottom = 0.2f;
                            table.AddCell(RowDataCell);
                        }

                    }
                }

                #endregion RowData


                document.Add(table);

                #endregion Grid

                string filename = ddlcname.SelectedItem.Text + "FormXVII.pdf";

                document.Close();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=\"" + filename + "\"");
                Response.Buffer = true;
                Response.Clear();
                Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
                Response.OutputStream.Flush();
                Response.End();
            }
        }

        protected void btnWageSlip_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlClients.SelectedIndex <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Showalert()", "alert('Please Select Client ID/Name')", true);
                    return;
                }
                var ClientID = ddlClients.SelectedValue;
                var month = GetMonthBasedOnSelectionDateorMonth();
                var ContractID = GetContractID();

                string Empids = "";
                var list = new List<string>();
                if (GVPaySheetGrid.Rows.Count > 0)
                {
                    for (int i = 0; i < GVPaySheetGrid.Rows.Count; i++)
                    {
                        CheckBox chkEmpid = GVPaySheetGrid.Rows[i].FindControl("chkindividual") as CheckBox;
                        Label lblempid = GVPaySheetGrid.Rows[i].FindControl("lblempid") as Label;
                        var EmpID = GVPaySheetGrid.Rows[i].Cells[3].Text;
                        if (chkEmpid.Checked == true)
                        {
                            list.Add(EmpID);
                        }
                    }
                }
                Empids = string.Join(",", list.ToArray());

                if (list.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Empids');", true);
                    return;
                }

                Hashtable HtPaySlip = new Hashtable();
                var PaySlipSPName = "USP_GetEmployeePaySlip";
                HtPaySlip.Add("@ClientID", ddlClients.SelectedValue);
                HtPaySlip.Add("@ContractID", ContractID);
                HtPaySlip.Add("@month", month);
                HtPaySlip.Add("@EmpID", Empids);
                DataTable DTPaySlip = config.ExecuteAdaptorAsyncWithParams(PaySlipSPName, HtPaySlip).Result;

                int Fontsize = int.Parse(ddlfontSize.SelectedValue);
                string fontsyle = "verdana";

                string selectclientaddress = "select * from clients where clientid= '" + ddlClients.SelectedValue + "'";
                DataTable dtclientaddress = config.ExecuteAdaptorAsyncWithQueryParams(selectclientaddress).Result;
                string AddrHno = ""; string AddrColony = ""; string AddrArea = ""; string AddrStreet = ""; string Addrcity = ""; string Addrstate = ""; string Addrpin = "";
                if (dtclientaddress.Rows.Count > 0)
                {

                    AddrHno = dtclientaddress.Rows[0]["ClientAddrHno"].ToString();
                    AddrStreet = dtclientaddress.Rows[0]["ClientAddrStreet"].ToString();
                    AddrArea = dtclientaddress.Rows[0]["ClientAddrArea"].ToString();
                    AddrColony = dtclientaddress.Rows[0]["ClientAddrColony"].ToString();
                    Addrcity = dtclientaddress.Rows[0]["ClientAddrcity"].ToString();
                    Addrstate = dtclientaddress.Rows[0]["ClientAddrstate"].ToString();
                    Addrpin = dtclientaddress.Rows[0]["ClientAddrpin"].ToString();
                }

                string[] ClientAdress = new string[7];
                ClientAdress[0] = !string.IsNullOrEmpty(AddrHno) ? AddrHno : "";
                ClientAdress[1] = !string.IsNullOrEmpty(AddrStreet) ? AddrStreet : "";
                ClientAdress[2] = !string.IsNullOrEmpty(AddrArea) ? AddrArea : "";
                ClientAdress[3] = !string.IsNullOrEmpty(AddrColony) ? AddrColony : "";
                ClientAdress[4] = !string.IsNullOrEmpty(Addrcity) ? Addrcity : "";
                ClientAdress[5] = !string.IsNullOrEmpty(Addrstate) ? Addrstate : "";
                ClientAdress[6] = !string.IsNullOrEmpty(Addrpin) ? Addrpin : "";

                string Address1 = string.Empty;
                for (int i = 0; i < 7; i++)
                {
                    Address1 += "  " + ClientAdress[i];
                }

                MemoryStream ms = new MemoryStream();

                int slipsCount = 0;
                if (DTPaySlip.Rows.Count > 0)
                {
                    Document document = new Document(PageSize.LEGAL);
                    var writer = PdfWriter.GetInstance(document, ms);
                    document.Open();
                    BaseFont bf = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    string imagepath1 = Server.MapPath("images");

                    string strQry = "Select * from CompanyInfo  ";
                    DataTable compInfo = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                    string companyName = "Your Company Name";
                    string companyAddress = "Your Company Address";
                    string PFNOForms = "";
                    string TotalPFNOForms = "";


                    int nextpagerecordscount = 0;
                    int targetpagerecors = 4;
                    int secondpagerecords = targetpagerecors + 2;

                    if (compInfo.Rows.Count > 0)
                    {
                        companyName = compInfo.Rows[0]["CompanyName"].ToString();
                        companyAddress = compInfo.Rows[0]["Address"].ToString();
                        //PFNOForms = compInfo.Rows[0]["PFNoForms"].ToString();
                    }
                    for (int i = 0; i < DTPaySlip.Rows.Count; i++)
                    {
                        var TotalAttDays = Convert.ToSingle(DTPaySlip.Rows[i]["TotalAttDays"].ToString());
                        var EmpID = DTPaySlip.Rows[i]["EmpID"].ToString();
                        if (TotalAttDays > 0)
                        {
                            strQry = "Select p.EmpEpfNo,e.EmpESINo from EMPESICodes AS e INNER JOIN EMPEPFCodes as p ON e.Empid = p.Empid AND e.Empid='" + EmpID + "'";
                            string pfNo = "";
                            string esiNo = "";
                            DataTable PfTable = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                            if (PfTable.Rows.Count > 0)
                            {
                                pfNo = PfTable.Rows[0]["EmpEpfNo"].ToString();
                                esiNo = PfTable.Rows[0]["EmpESINo"].ToString();
                            }

                            string imagepath = Server.MapPath("~/assets/" + CmpIDPrefix + "BillLogo.png");

                            #region Company Info

                            PdfPTable tblCompanyInfo = new PdfPTable(5);
                            tblCompanyInfo.TotalWidth = 550f;
                            tblCompanyInfo.LockedWidth = true;
                            float[] width = new float[] { 2f, 2f, 2f, 2f, 2f };
                            tblCompanyInfo.SetWidths(width);

                            PdfPCell cellspace = new PdfPCell(new Phrase("  ", FontFactory.GetFont(fontsyle, Fontsize - 2, Font.NORMAL, BaseColor.BLACK)));
                            cellspace.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                            cellspace.Colspan = 5;
                            cellspace.Border = 0;
                            tblCompanyInfo.AddCell(cellspace);

                            if (File.Exists(imagepath))
                            {
                                iTextSharp.text.Image paysheetlogo = iTextSharp.text.Image.GetInstance(imagepath);
                                paysheetlogo.ScaleAbsolute(80f, 60f);
                                PdfPCell companylogo = new PdfPCell();
                                Paragraph cmplogo = new Paragraph();
                                //cmplogo.Add(new Chunk(paysheetlogo, -7, 10));
                                cmplogo.Add(new Chunk(paysheetlogo, -5, -5));
                                companylogo.AddElement(cmplogo);
                                companylogo.HorizontalAlignment = 0;
                                companylogo.Colspan = 1;
                                // companylogo.PaddingTop = 16;
                                companylogo.Border = 0;
                                tblCompanyInfo.AddCell(companylogo);
                            }
                            nextpagerecordscount++;

                            PdfPCell cellHead1 = new PdfPCell(new Phrase("Pay Slip  ", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            cellHead1.HorizontalAlignment = 0;
                            cellHead1.Colspan = 4;
                            cellHead1.Border = 0;
                            cellHead1.PaddingLeft = 140;
                            //cellHead1.PaddingTop = -55;
                            // tblCompanyInfo.AddCell(cellHead1);

                            PdfPCell cellHead2 = new PdfPCell(new Phrase("M/s " + companyName, FontFactory.GetFont(fontsyle, 13, Font.NORMAL, BaseColor.BLACK)));
                            cellHead2.HorizontalAlignment = 1;
                            cellHead2.Colspan = 5;
                            cellHead2.Border = 0;
                            // cellHead2.PaddingTop = -45;
                            tblCompanyInfo.AddCell(cellHead2);

                            PdfPCell cellHead31 = new PdfPCell(new Phrase(companyAddress, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            cellHead31.HorizontalAlignment = 1;
                            cellHead31.Colspan = 5;
                            cellHead31.Border = 0;
                            // cellHead31.PaddingTop = -30;
                            cellHead31.SetLeading(0, 1.2f);
                            tblCompanyInfo.AddCell(cellHead31);

                            PdfPCell cellHead4 = new PdfPCell(new Phrase("Pay Slip for month of " + GetMonthName() + " " + GetMonthOfYear(), FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            cellHead4.HorizontalAlignment = 1;
                            cellHead4.Colspan = 5;
                            cellHead4.Border = 0;
                            //cellHead4.PaddingTop = -5;
                            cellHead4.PaddingBottom = 5;
                            tblCompanyInfo.AddCell(cellHead4);

                            document.Add(tblCompanyInfo);

                            #endregion Company Info

                            #region EmpDet

                            var EmpName = DTPaySlip.Rows[i]["EmpName"].ToString();
                            var EmpFatherName = DTPaySlip.Rows[i]["EmpFatherName"].ToString();
                            var Designation = DTPaySlip.Rows[i]["Designation"].ToString();
                            var OldEmpID = DTPaySlip.Rows[i]["OldEmpId"].ToString();
                            var TEmpID = DTPaySlip.Rows[i]["EmpID"].ToString();
                            var UANNumber = DTPaySlip.Rows[i]["EmpUANNumber"].ToString();
                            var BankAccNum = DTPaySlip.Rows[i]["EmpBankAcNo"].ToString();
                            var IFSCCode = DTPaySlip.Rows[i]["EmpIFSCcode"].ToString();
                            var WorkLocation = ddlcname.SelectedItem;

                            PdfPTable tblEmpDet = new PdfPTable(5);
                            tblEmpDet.TotalWidth = 550f;
                            tblEmpDet.LockedWidth = true;
                            float[] widthEmpDet = new float[] { 2f, 2f, 2f, 2f, 2f };
                            tblEmpDet.SetWidths(widthEmpDet);

                            PdfPCell EmpDetCell;

                            EmpDetCell = new PdfPCell(new Phrase("NAME : " + EmpName + "            S/o : " + EmpFatherName, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 3;
                            EmpDetCell.PaddingTop = 5;
                            // cellHead5.MinimumHeight = 20;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("Designation - " + Designation, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 2;
                            //cellHead711.MinimumHeight = 20;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("Old Emp ID -  " + OldEmpID, FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 1;
                            EmpDetCell.SetLeading(0, 1.2f);
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("Employee ID -  " + TEmpID, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 2;
                            EmpDetCell.SetLeading(0, 1.2f);
                            tblEmpDet.AddCell(EmpDetCell);


                            EmpDetCell = new PdfPCell(new Phrase("EPF No - " + pfNo, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 2;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("Bank A/c No - " + BankAccNum + " & IFSC - " + IFSCCode, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 3;
                            //cellHead71.MinimumHeight = 20;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("ESI No - " + esiNo, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 2;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("Work Location : " + ddlcname.SelectedItem, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 3;
                            tblEmpDet.AddCell(EmpDetCell);

                            EmpDetCell = new PdfPCell(new Phrase("UAN No - " + UANNumber, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 2;
                            //cellHead71.MinimumHeight = 20;
                            tblEmpDet.AddCell(EmpDetCell);

                            Hashtable HTheaders = new Hashtable();
                            var SP = "USP_GetPaySlipHeaders";
                            HTheaders.Add("@Type", "AttDays");
                            HTheaders.Add("@ClientID", "");
                            HTheaders.Add("@ContractID", "");
                            HTheaders.Add("@EmpID", "");
                            DataTable DTHeaders = config.ExecuteAdaptorAsyncWithParams(SP, HTheaders).Result;
                            var HeaderColSpan = 1;
                            if (DTHeaders.Rows.Count > 0)
                            {
                                for (var j = 0; j < DTHeaders.Rows.Count; j++)
                                {
                                    var Heading = DTHeaders.Rows[j]["FieldName"].ToString();
                                    var FieldValue = DTPaySlip.Rows[i][Heading].ToString();
                                    HeaderColSpan = (HeaderColSpan % 5 == 1 && HeaderColSpan != 1) ? 0 : HeaderColSpan;
                                    if (Convert.ToDecimal(FieldValue) > 0)
                                    {
                                        EmpDetCell = new PdfPCell(new Phrase(Heading + " - " + FieldValue, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        EmpDetCell.HorizontalAlignment = 0;
                                        EmpDetCell.Colspan = 1;
                                        //cellHead71.MinimumHeight = 20;
                                        tblEmpDet.AddCell(EmpDetCell);
                                        HeaderColSpan++;
                                    }
                                    else
                                    {
                                        EmpDetCell = new PdfPCell(new Phrase(Heading + " - " + "0", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        EmpDetCell.HorizontalAlignment = 0;
                                        EmpDetCell.Colspan = 1;
                                        //cellHead71.MinimumHeight = 20;
                                        tblEmpDet.AddCell(EmpDetCell);
                                        HeaderColSpan++;
                                    }
                                }
                            }

                            EmpDetCell = new PdfPCell(new Phrase("   ", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            EmpDetCell.HorizontalAlignment = 0;
                            EmpDetCell.Colspan = 6 - HeaderColSpan;
                            //cellHead71.MinimumHeight = 20;
                            tblEmpDet.AddCell(EmpDetCell);
                            HeaderColSpan++;

                            document.Add(tblEmpDet);

                            #endregion EmpDet

                            #region Wage Components

                            BaseColor color = new BaseColor(221, 226, 222);

                            PdfPTable tblWC = new PdfPTable(5);
                            tblWC.TotalWidth = 550f;
                            tblWC.LockedWidth = true;
                            float[] WidthWC = new float[] { 2f, 2f, 2f, 2f, 2f };
                            tblWC.SetWidths(WidthWC);

                            PdfPCell WCCell;

                            WCCell = new PdfPCell(new Phrase("Description", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.MinimumHeight = 20;
                            WCCell.BackgroundColor = color;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("Standard Amount", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.BackgroundColor = color;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("Earnings Amount", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.BackgroundColor = color;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("Deductions", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.MinimumHeight = 20;
                            WCCell.BackgroundColor = color;
                            tblWC.AddCell(WCCell);


                            WCCell = new PdfPCell(new Phrase("Amount", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.BackgroundColor = color;
                            tblWC.AddCell(WCCell);

                            #region Earnings

                            PdfPTable tblEarnings = new PdfPTable(3);
                            tblEarnings.TotalWidth = 330f;
                            tblEarnings.LockedWidth = true;
                            float[] WidthEarnings = new float[] { 2f, 2f, 2f };
                            tblEarnings.SetWidths(WidthEarnings);

                            Hashtable HTEarnHeader = new Hashtable();
                            var EarnSP = "USP_GetPaySlipHeaders";
                            HTEarnHeader.Add("@Type", "earnings");
                            HTEarnHeader.Add("@ClientID", ClientID);
                            HTEarnHeader.Add("@ContractID", ContractID);
                            HTEarnHeader.Add("@EmpID", "");
                            DataTable DTEarnHeaders = config.ExecuteAdaptorAsyncWithParams(EarnSP, HTEarnHeader).Result;

                            PdfPCell EarningsCell;
                            decimal TotalActualAmount = 0;
                            if (DTEarnHeaders.Rows.Count > 0)
                            {
                                for (var k = 0; k < DTEarnHeaders.Rows.Count; k++)
                                {
                                    var Heading = DTEarnHeaders.Rows[k]["FieldName"].ToString();
                                    var CalculationType = DTEarnHeaders.Rows[k]["CalculationType"].ToString();
                                    var ActualAmount = (CalculationType != "Compliance OT" && CalculationType != "Attendance Addition") ? DTPaySlip.Rows[i]["Fixed " + Heading].ToString() : "0";
                                    var EarnedAmount = DTPaySlip.Rows[i][Heading].ToString();

                                    TotalActualAmount = TotalActualAmount + Convert.ToDecimal(ActualAmount);
                                    if (EarnedAmount != "0")
                                    {
                                        EarningsCell = new PdfPCell(new Phrase(Heading, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        EarningsCell.HorizontalAlignment = 0;
                                        EarningsCell.Colspan = 1;
                                        tblEarnings.AddCell(EarningsCell);

                                        EarningsCell = new PdfPCell(new Phrase(ActualAmount, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        EarningsCell.HorizontalAlignment = 2;
                                        EarningsCell.Colspan = 1;
                                        tblEarnings.AddCell(EarningsCell);

                                        EarningsCell = new PdfPCell(new Phrase(EarnedAmount, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        EarningsCell.HorizontalAlignment = 2;
                                        EarningsCell.Colspan = 1;
                                        tblEarnings.AddCell(EarningsCell);
                                    }
                                }
                            }

                            var TotalEarnedAmount = DTPaySlip.Rows[i]["TotalEarnings"].ToString();

                            EarningsCell = new PdfPCell(new Phrase("Total", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            EarningsCell.HorizontalAlignment = 0;
                            EarningsCell.Colspan = 1;
                            tblEarnings.AddCell(EarningsCell);

                            EarningsCell = new PdfPCell(new Phrase(Math.Round(TotalActualAmount, 0).ToString(), FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            EarningsCell.HorizontalAlignment = 2;
                            EarningsCell.Colspan = 1;
                            tblEarnings.AddCell(EarningsCell);

                            EarningsCell = new PdfPCell(new Phrase(Math.Round(Convert.ToDecimal(TotalEarnedAmount), 0).ToString(), FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            EarningsCell.HorizontalAlignment = 2;
                            EarningsCell.Colspan = 1;
                            tblEarnings.AddCell(EarningsCell);

                            PdfPCell EarningsChildTable = new PdfPCell(tblEarnings);
                            EarningsChildTable.Colspan = 3;
                            EarningsChildTable.BorderWidth = 0;
                            tblWC.AddCell(EarningsChildTable);

                            #endregion Earnings

                            #region Deductions
                            PdfPTable tblDeductions = new PdfPTable(2);
                            tblDeductions.TotalWidth = 220f;
                            tblDeductions.LockedWidth = true;
                            float[] WidthDeductions = new float[] { 2f, 2f };
                            tblDeductions.SetWidths(WidthDeductions);

                            PdfPCell DeductionsCell;



                            Hashtable HTdedHeader = new Hashtable();
                            var dedSP = "USP_GetPaySlipHeaders";
                            HTdedHeader.Add("@Type", "deductions");
                            HTdedHeader.Add("@ClientID", ClientID);
                            HTdedHeader.Add("@ContractID", ContractID);
                            HTdedHeader.Add("@EmpID", "");
                            DataTable DTdedHeaders = config.ExecuteAdaptorAsyncWithParams(dedSP, HTdedHeader).Result;


                            if (DTdedHeaders.Rows.Count > 0)
                            {
                                for (var n = 0; n < DTdedHeaders.Rows.Count; n++)
                                {
                                    var Heading = DTdedHeaders.Rows[n]["FieldName"].ToString();
                                    var DedAmount = DTPaySlip.Rows[i][Heading].ToString();
                                    if (DedAmount != "0")
                                    {

                                        DeductionsCell = new PdfPCell(new Phrase(Heading, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        DeductionsCell.HorizontalAlignment = 0;
                                        DeductionsCell.Colspan = 1;
                                        tblDeductions.AddCell(DeductionsCell);


                                        DeductionsCell = new PdfPCell(new Phrase(DedAmount, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                                        DeductionsCell.HorizontalAlignment = 2;
                                        DeductionsCell.Colspan = 1;
                                        tblDeductions.AddCell(DeductionsCell);
                                    }
                                }
                            }



                            var TotalDedAmount = DTPaySlip.Rows[i]["TotalDeductions"].ToString();

                            DeductionsCell = new PdfPCell(new Phrase("Total Deductions", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            DeductionsCell.HorizontalAlignment = Element.ALIGN_BOTTOM;
                            DeductionsCell.Colspan = 1;
                            tblDeductions.AddCell(DeductionsCell);

                            DeductionsCell = new PdfPCell(new Phrase(Math.Round(Convert.ToDecimal(TotalDedAmount), 0).ToString(), FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            DeductionsCell.HorizontalAlignment = 2;
                            DeductionsCell.Colspan = 1;
                            tblDeductions.AddCell(DeductionsCell);

                            PdfPCell DeductionsChildTable = new PdfPCell(tblDeductions);
                            DeductionsChildTable.Colspan = 2;
                            DeductionsChildTable.BorderWidth = 0;
                            tblWC.AddCell(DeductionsChildTable);

                            #endregion Earnings

                            var NetPay = Convert.ToDecimal(TotalEarnedAmount) - Convert.ToDecimal(TotalDedAmount);

                            WCCell = new PdfPCell(new Phrase("Net Pay", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 0;
                            WCCell.Colspan = 1;
                            WCCell.MinimumHeight = 20;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 1;
                            WCCell.MinimumHeight = 20;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("Rs. " + Math.Round(NetPay, 0).ToString(), FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 2;
                            WCCell.Colspan = 1;
                            WCCell.MinimumHeight = 20;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("  ", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 1;
                            WCCell.Colspan = 2;
                            WCCell.MinimumHeight = 20;
                            tblWC.AddCell(WCCell);

                            string gtotal = NumberToEnglish.Instance.changeNumericToWords(NetPay.ToString("#"));

                            WCCell = new PdfPCell(new Phrase("Rupees " + gtotal.Trim() + " Only", FontFactory.GetFont(fontsyle, Fontsize, Font.ITALIC, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 0;
                            WCCell.Colspan = 5;
                            WCCell.Border = 0;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 0;
                            WCCell.Colspan = 5;
                            WCCell.BorderWidthLeft = 0;
                            WCCell.BorderWidthRight = 0;
                            WCCell.BorderWidthTop = 0;
                            WCCell.BorderWidthBottom = .5f;
                            tblWC.AddCell(WCCell);

                            WCCell = new PdfPCell(new Phrase("''This is computer generated wage slip, requires no signature''", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLDITALIC, BaseColor.BLACK)));
                            WCCell.HorizontalAlignment = 2;
                            WCCell.Colspan = 5;
                            WCCell.Border = 0;
                            WCCell.PaddingBottom = 30;
                            tblWC.AddCell(WCCell);

                            document.Add(tblWC);

                            #endregion Wage Components

                            if (ChkPerOne.Checked == true)
                            {
                                slipsCount++;
                                if (slipsCount == 2)
                                {
                                    slipsCount = 0;
                                    document.NewPage();
                                }
                            }
                            else
                            {
                                slipsCount++;
                                if (slipsCount == 1)
                                {
                                    slipsCount = 0;
                                    document.NewPage();
                                }
                            }


                        }
                    }
                    string filename = ddlcname.SelectedItem.Text + "/WageSlips for-" + GetMonthName() + " -" + GetMonthOfYear() + ".pdf";

                    document.Close();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=\"" + filename + "\"");
                    Response.Buffer = true;
                    Response.Clear();
                    Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
                    Response.OutputStream.Flush();
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion Click Events

        #region Display Data

        protected void DisplayData()
        {
            if (ddlClients.SelectedIndex > 0 && ddlmonth.SelectedIndex >= 0)
            {
                int payMonth = 0;
                if (ddlmonth.SelectedIndex >= 0)
                    payMonth = GetMonth(ddlmonth.SelectedValue);
                else
                    return;

                int month = GetMonthBasedOnSelectionDateorMonth();
                var ClientID = ddlClients.SelectedValue;
                var ResultSet = hdnResultSet.Text;

                string ProcedureName = "USP_GetEMployeePaySheet";
                Hashtable Htclientids = new Hashtable();
                Htclientids.Add("@columns", ResultSet);
                Htclientids.Add("@clientID", ClientID);
                Htclientids.Add("@Month", month);
                System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
                if (DT.Rows.Count > 0)
                {
                    GVPaySheetGrid.Visible = true;
                    lblNoRecords.Visible = false;
                    var IncludeZero = chckdisplayzero.Checked;
                    if (IncludeZero == false)
                    {
                        foreach (var column in DT.Columns.Cast<DataColumn>().ToArray())
                        {
                            if (DT.AsEnumerable().All(dr => dr.IsNull(column) || dr[column.ColumnName].ToString() == "0" || dr[column.ColumnName].ToString() == "0.00"))
                                DT.Columns.Remove(column);
                        }
                    }
                    ViewState["GridData"] = DT;
                    GVPaySheetGrid.DataSource = DT;
                    GVPaySheetGrid.DataBind();
                }
                else
                {
                    GVPaySheetGrid.DataSource = null;
                    GVPaySheetGrid.DataBind();
                    GVPaySheetGrid.Visible = false;
                    lblNoRecords.Visible = true;
                    lblNoRecords.Text = "No Records Found";
                }
            }
            else
            {
                return;
            }
        }

        #endregion Display Data

        protected void GetWebConfigdata()
        {
            try
            {
                EmpIDPrefix = Session["EmpIDPrefix"].ToString();
                CmpIDPrefix = Session["CmpIDPrefix"].ToString();
                BranchID = Session["BranchID"].ToString();
                EmpID = Session["Emp_Id"].ToString();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }

        }

        protected void LoadMonths()
        {
            var formatInfoinfo = new DateTimeFormatInfo();
            string[] monthName = formatInfoinfo.MonthNames;
            string month = monthName[DateTime.Now.Month - 1];

            ddlmonth.Items.Add(month);
            try
            {
                month = monthName[DateTime.Now.Month - 2];
            }
            catch (IndexOutOfRangeException ex)
            {
                month = monthName[12 - (2 - DateTime.Now.Month)];
            }
            ddlmonth.Items.Add(month);
            try
            {
                month = monthName[DateTime.Now.Month - 3];
            }
            catch (IndexOutOfRangeException ex)
            {
                month = monthName[12 - (3 - DateTime.Now.Month)];
            }
            ddlmonth.Items.Add(month);

            ddlmonth.Items.Insert(0, "-Select-");
        }

        protected void LoadClientNames()
        {
            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);
            DataTable DtClientids = GlobalData.Instance.LoadCNames(CmpIDPrefix, dtBranch);
            if (DtClientids.Rows.Count > 0)
            {
                ddlcname.DataValueField = "Clientid";
                ddlcname.DataTextField = "clientname";
                ddlcname.DataSource = DtClientids;
                ddlcname.DataBind();
            }
            ddlcname.Items.Insert(0, "-Select-");
        }

        protected void LoadClientList()
        {
            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            DataTable DtClientNames = GlobalData.Instance.LoadCIds(CmpIDPrefix, dtBranch);
            if (DtClientNames.Rows.Count > 0)
            {
                ddlClients.DataValueField = "Clientid";
                ddlClients.DataTextField = "clientdisplay";
                ddlClients.DataSource = DtClientNames;
                ddlClients.DataBind();
            }
            ddlClients.Items.Insert(0, "-Select-");
        }

        protected void FillClientid()
        {
            if (ddlcname.SelectedIndex > 0)
            {
                ddlClients.SelectedValue = ddlcname.SelectedValue;
            }
            else
            {
                ddlClients.SelectedIndex = 0;
            }
        }

        protected void Fillcname()
        {
            if (ddlClients.SelectedIndex > 0)
            {
                ddlcname.SelectedValue = ddlClients.SelectedValue;
            }
            else
            {
                ddlcname.SelectedIndex = 0;
            }
        }

        protected int GetMonth(string NameOfmonth)
        {
            int month = -1;
            var formatInfoinfo = new DateTimeFormatInfo();
            string[] monthName = formatInfoinfo.MonthNames;
            for (int i = 0; i < monthName.Length; i++)
            {
                if (monthName[i].CompareTo(NameOfmonth) == 0)
                {
                    month = i + 1;
                    break;
                }
            }
            return month;
        }

        public int GetMonthBasedOnSelectionDateorMonth()
        {

            var testDate = 0;
            string EnteredDate = "";

            #region Validation

            if (Txt_Month.Text.Trim().Length > 0)
            {

                try
                {

                    testDate = GlobalData.Instance.CheckEnteredDate(Txt_Month.Text);
                    if (testDate > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('You Are Entered Invalid  DATE.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return 0;
                    }
                    EnteredDate = DateTime.Parse(Txt_Month.Text, CultureInfo.GetCultureInfo("en-gb")).ToString();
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
            if (Chk_Month.Checked == false)
            {
                month = Timings.Instance.GetIdForSelectedMonth(ddlmonth.SelectedIndex);
                //return month;
            }
            if (Chk_Month.Checked == true)
            {
                DateTime date = DateTime.Parse(Txt_Month.Text, CultureInfo.GetCultureInfo("en-gb"));
                month = Timings.Instance.GetIdForEnteredMOnth(date);
                return month;
            }
            return month;

            #endregion
        }



        protected string GetContractID()
        {
            string ContractID = "";
            DateTime LastDay = DateTime.Now;
            if (Chk_Month.Checked == false)
            {
                LastDay = Timings.Instance.GetLastDayForSelectedMonth(ddlmonth.SelectedIndex);
            }
            if (Chk_Month.Checked == true)
            {
                LastDay = DateTime.Parse(Txt_Month.Text, CultureInfo.GetCultureInfo("en-gb"));
            }

            Hashtable HtGetContractID = new Hashtable();
            var SPNameForGetContractID = "GetContractIDBasedOnthMonth";
            HtGetContractID.Add("@clientid", ddlClients.SelectedValue);
            HtGetContractID.Add("@LastDay", LastDay);
            DataTable DTContractID = config.ExecuteAdaptorAsyncWithParams(SPNameForGetContractID, HtGetContractID).Result;
            if (DTContractID.Rows.Count > 0)
            {
                ContractID = DTContractID.Rows[0]["contractid"].ToString();
            }
            return ContractID;
        }

        public string GetMonthName()
        {
            string monthname = string.Empty;
            int payMonth = 0;
            DateTimeFormatInfo mfi = new DateTimeFormatInfo();

            if (Chk_Month.Checked == false)
            {
                payMonth = GetMonth(ddlmonth.SelectedValue);
                monthname = mfi.GetMonthName(payMonth).ToString();
            }
            if (Chk_Month.Checked == true)
            {

                DateTime date = Convert.ToDateTime(Txt_Month.Text, CultureInfo.GetCultureInfo("en-gb"));
                monthname = mfi.GetMonthName(date.Month).ToString();
                //payMonth = GetMonth(monthname);
            }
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

        protected void GVPaySheetGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (e.Row.Cells[6].Text.Contains("Total"))
                {


                   

                    CheckBox chk = (CheckBox)e.Row.FindControl("chkindividual");
                    chk.Visible = false;

                    e.Row.Font.Bold = true;
                }
            }
        }
    }
}
using System;
using System.Collections;
using System.Data;
using System.Globalization;
using KLTS.Data;
using System.Collections.Generic;
using DemoSite.Portal.DAL;
using System.Web.UI.WebControls;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace DemoSite.Portal
{
    public partial class SalaryIssuedReport : System.Web.UI.Page
    {
        AppConfiguration Config = new AppConfiguration();
        GridViewExportUtil GVUtill = new GridViewExportUtil();
        DataTable dt;

        string CmpIDPrefix = "";
        string EmpIDPrefix = "";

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

                Banknames();


            }

        }

        protected void GetWebConfigdata()
        {
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
        }

        protected void Cleardata()
        {
            GvSpStatus.DataSource = null;
            GvSpStatus.DataBind();


        }

        public void GetTransactionID()
        {
            ddlTrasactionID.Items.Clear();
            string date = string.Empty;
            string month = "";
            string Year = "";
            string Day = "";


            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                month = DateTime.Parse(date).Month.ToString();
                Year = DateTime.Parse(date).Year.ToString().Substring(2, 2);
                Day = DateTime.Parse(date).Day.ToString();
            }

            string query = "Select distinct convert(varchar, Released_On, 111) as Released_On   from SalaryRelease where Month='" + month + Year + "' order by Released_On desc ";
            DataTable dt = Config.ExecuteReaderWithQueryAsync(query).Result;

            if (dt.Rows.Count > 0)
            {
                ddlTrasactionID.DataTextField = "Released_On";
                ddlTrasactionID.DataValueField = "Released_On";
                ddlTrasactionID.DataSource = dt;
                ddlTrasactionID.DataBind();
            }
            else
            {
                ddlTrasactionID.DataSource = null;
                ddlTrasactionID.DataBind();
            }

        }

        protected void lnkSample_Click(object sender, EventArgs e)
        {
            GVUtill.Export("SalaryIssuedStatus.xls", this.GvSpStatus);
        }

        public void Banknames()
        {
            DataTable dtBanknames = GlobalData.Instance.LoadBankNames();
            if (dtBanknames.Rows.Count > 0)
            {
                ddlBanknames.DataValueField = "BankId";
                ddlBanknames.DataTextField = "BankName";
                ddlBanknames.DataSource = dtBanknames;
                ddlBanknames.DataBind();
            }
            ddlBanknames.Items.Insert(0, "All");

        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {
            GetTransactionID();
        }

        protected void BtnSubmit_Click(object sender, EventArgs e)
        {
            string month = "";
            string Year = "";

            GvSpStatus.DataSource = null;
            GvSpStatus.DataBind();

            var TrasactionIDlist = new List<string>();

            foreach (System.Web.UI.WebControls.ListItem item in ddlTrasactionID.Items)
            {
                if (item.Selected)
                {
                    TrasactionIDlist.Add(item.Value);
                }
            }

            DataTable dtTransactionID = new DataTable();
            dtTransactionID.Columns.Add("TrasntionID");
            if (TrasactionIDlist.Count != 0)
            {
                foreach (string s in TrasactionIDlist)
                {
                    DataRow row = dtTransactionID.NewRow();
                    row["TrasntionID"] = s;
                    dtTransactionID.Rows.Add(row);
                }
            }

            string Empbankname = ddlBanknames.SelectedValue;

            if (ddlBanknames.SelectedIndex == 0)
            {
                Empbankname = "%";
            }



            string Type = "BankUploadFormat";
            string SPName = "GetSalaryIssueData";
            Hashtable ht = new Hashtable();
            ht.Add("@Type", Type);
            ht.Add("@TrasactionIDlist", dtTransactionID);
            ht.Add("@Empbankname", Empbankname);

            DataTable dt = Config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;


            if (dt.Rows.Count > 0)
            {
                GvSpStatus.DataSource = dt;
                GvSpStatus.DataBind();
            }
            else
            {
                GvSpStatus.DataSource = null;
                GvSpStatus.DataBind();
            }
        }

        protected void lbtn_Bank_Export_Click(object sender, EventArgs e)
        {
            #region for Bank Formats by AnilReddy on 18-08-2017
            if (ddlBanknames.SelectedIndex == 0)
            {
                GVUtill.Export("BankUploadFormat.xls", GvSpStatus);
            }
            else
            {
                GVUtill.ExportindividualBankFormat(hidGridView, GvSpStatus.Columns.Count, ddlBanknames.SelectedItem.ToString(), DateTime.Now.ToString("dd/MM/yyyy"), "PAYROLL M/O " + txtmonth.Text);
            }

            #endregion
        }

        protected void GvSpStatus_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[8].Attributes.Add("class", "text");
            }
            if (ddlBanknames.SelectedIndex == 0)
            {
                if (e.Row.Cells[0].Text == "0")
                {
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[1].Font.Bold = true;
                    e.Row.Cells[2].Font.Bold = true;
                    e.Row.Cells[7].Text = DateTime.Now.ToString("dd/MM/yyyy");
                    e.Row.Cells[7].Font.Bold = true;
                    e.Row.Cells[8].Text = "";
                }
            }
            else
            {
                if (e.Row.Cells[0].Text == "0")
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[1].Visible = false;
                    e.Row.Cells[2].Visible = false;
                    e.Row.Cells[3].Visible = false;
                    e.Row.Cells[4].Visible = false;
                    e.Row.Cells[5].Visible = false;
                    e.Row.Cells[6].Visible = false;
                    e.Row.Cells[7].Visible = false;
                    e.Row.Cells[8].Visible = false;
                    e.Row.Cells[9].Visible = false;
                    e.Row.Cells[10].Visible = false;
                }
            }

            if (e.Row.Cells[0].Text == "99999999")
            {
                e.Row.Cells[0].Text = "";
                e.Row.Cells[2].Font.Bold = true;
                e.Row.Cells[7].Font.Bold = true;
            }
        }

        protected void lnkpdf_Click(object sender, EventArgs e)
        {
            int Fontsize = 10;
            string FontStyle = "verdana";

            MemoryStream ms = new MemoryStream();
            Document document = new Document(PageSize.A4.Rotate());
            var writer = PdfWriter.GetInstance(document, ms);
            document.Open();

            #region for CompanyInfo

            string strQry = "select * from companyinfo where BranchID='" + Session["Branch"].ToString() + "' ";
            DataTable compInfo = Config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
            string companyName = "Your Company Name";

            if (compInfo.Rows.Count > 0)
            {
                companyName = compInfo.Rows[0]["CompanyName"].ToString();
            }

            document.AddTitle(companyName);
            document.AddAuthor("DIYOS");
            document.AddSubject("Invoice");
            document.AddKeywords("Keyword1, keyword2, …");

            #endregion

            var TrasactionIDlist = new List<string>();

            foreach (System.Web.UI.WebControls.ListItem item in ddlTrasactionID.Items)
            {
                if (item.Selected)
                {
                    TrasactionIDlist.Add(item.Value);
                }
            }

            DataTable dtTransactionID = new DataTable();
            dtTransactionID.Columns.Add("TrasntionID");
            if (TrasactionIDlist.Count != 0)
            {
                foreach (string s in TrasactionIDlist)
                {
                    DataRow row = dtTransactionID.NewRow();
                    row["TrasntionID"] = s;
                    dtTransactionID.Rows.Add(row);
                }
            }

            string Empbankname = ddlBanknames.SelectedValue;

            if (ddlBanknames.SelectedIndex == 0)
            {
                Empbankname = "%";
            }




            string Type = "BankUploadFormatPdf";
            string SPName = "GetSalaryIssueData";
            Hashtable ht = new Hashtable();
            ht.Add("@Type", Type);
            ht.Add("@TrasactionIDlist", dtTransactionID);
            ht.Add("@Empbankname", Empbankname);

            DataTable dt = Config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;


            if (dt.Rows.Count > 0)
            {

                PdfPTable MainTable = new PdfPTable(11);
                MainTable.TotalWidth = 820f;
                MainTable.LockedWidth = true;
                //MainTable.HeaderRows = 1;
                float[] MainLogo = new float[] { 1.4f, 2.8f, 3.9f, 2.4f, 4f, 2.9f, 2.5f };
                MainTable.SetWidths(MainLogo);
                PdfPCell Cell1;


                DataTable DtGroup = dt.DefaultView.ToTable(true, "Bankname", "Month");

                for (int M = 0; M < DtGroup.Rows.Count; M++)
                {
                    document.NewPage();
                    string Bankname = DtGroup.Rows[M]["Bankname"].ToString();

                    Cell1 = new PdfPCell(new Paragraph("Bank Name : " + Bankname.ToUpper(), FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 0;
                    Cell1.Colspan = 11;
                    Cell1.Border = 0;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph(DtGroup.Rows[M]["Month"].ToString(), FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 0;
                    Cell1.Colspan = 4;
                    Cell1.Border = 0;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"), FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 2;
                    Cell1.Colspan = 3;
                    Cell1.Border = 0;
                    MainTable.AddCell(Cell1);


                    Cell1 = new PdfPCell(new Paragraph("S NO", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("OLD CODE", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("NAME", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("AMOUNT", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("A/C NO", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("BANK_NAME", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("IFSE CODE", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);

                    int SNo = 1;
                    Font FontStyles = FontFactory.GetFont(FontStyle, 11, Font.NORMAL, BaseColor.BLACK);
                    float TotalAmount = 0;
                    for (int K = 0; K < dt.Rows.Count; K++)
                    {
                        FontStyles = FontFactory.GetFont(FontStyle, 11, Font.NORMAL, BaseColor.BLACK);
                        if (DtGroup.Rows[M]["Bankname"].ToString() == dt.Rows[K]["Bankname"].ToString())
                        {
                            float Amount = 0;
                            Amount = float.Parse(dt.Rows[K]["ReleasedAmount"].ToString());

                            Cell1 = new PdfPCell(new Paragraph(SNo++.ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            Cell1 = new PdfPCell(new Paragraph(dt.Rows[K]["oldEmpId"].ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            Cell1 = new PdfPCell(new Paragraph(dt.Rows[K]["EmpFName"].ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            Cell1 = new PdfPCell(new Paragraph(Amount.ToString("0.00"), FontStyles));
                            Cell1.HorizontalAlignment = 2;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            TotalAmount += Amount;
                            Cell1 = new PdfPCell(new Paragraph(dt.Rows[K]["EmpBankAcNo"].ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            Cell1 = new PdfPCell(new Paragraph(dt.Rows[K]["Bankname"].ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                            Cell1 = new PdfPCell(new Paragraph(dt.Rows[K]["EmpIFSCcode"].ToString(), FontStyles));
                            Cell1.HorizontalAlignment = 1;
                            Cell1.Colspan = 1;
                            MainTable.AddCell(Cell1);
                        }

                    }

                    FontStyles = FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK);
                    Cell1 = new PdfPCell(new Paragraph("", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("Total", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph(TotalAmount.ToString("0.00"), FontStyles));
                    Cell1.HorizontalAlignment = 2;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                    Cell1 = new PdfPCell(new Paragraph("", FontStyles));
                    Cell1.HorizontalAlignment = 1;
                    Cell1.Colspan = 1;
                    MainTable.AddCell(Cell1);
                }
                document.Add(MainTable);
            }


            string filename = "BankUploadFormat.pdf";

            document.Close();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);
            Response.Buffer = true;
            Response.Clear();
            Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
            Response.OutputStream.Flush();
            Response.End();

        }
    }
}
using iTextSharp.text;
using iTextSharp.text.pdf;
using DemoSite.Portal.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace DemoSite.Portal.Module_Reports
{
    public partial class BonusReportNew : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                GetWebConfigdata();
                if (!IsPostBack)
                {
                    BindComponents();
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

            }

        }

        protected void GetWebConfigdata()
        {

            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
        }

        protected void BindComponents()
        {
            Hashtable ht = new Hashtable();
            string SPName = "USP_GetFieldsByCalType";
            ht.Add("@Type", "Bonus");

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dt.Rows.Count > 0)
            {
                ddlComponent.DataValueField = "ColumnName";
                ddlComponent.DataTextField = "FieldName";
                ddlComponent.DataSource = dt;
                ddlComponent.DataBind();
            }
            ddlComponent.Items.Insert(0, "-- Select --");
        }

        protected void lbtn_Export_Click(object sender, EventArgs e)
        {
            string filename = "Quarterly&YearlyReport.xls";
            gve.Export(filename, GVListEmployees);
        }

        protected void btn_Submit_Click(object sender, EventArgs e)
        {

            if (ddlType.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Type');", true);
                return;
            }

            if (ddlComponent.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Component');", true);
                return;
            }

            if (txtfmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Month');", true);
                return;
            }

            if (txtTmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Month');", true);
                return;
            }

            DateTime frmdate;
            string FromDate = "";
            string Frmonth = "";
            string FrYear = "";

            if (txtfmonth.Text.Trim().Length > 0)
            {
                frmdate = DateTime.ParseExact(txtfmonth.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Frmonth = frmdate.ToString("MM");
                FrYear = frmdate.ToString("yy");
            }

            FromDate = FrYear + Frmonth;

            DateTime tdate;
            string ToDate = "";
            string Tomonth = "";
            string ToYear = "";

            if (txtTmonth.Text.Trim().Length > 0)
            {
                tdate = DateTime.ParseExact(txtTmonth.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Tomonth = tdate.ToString("MM");
                ToYear = tdate.ToString("yy");

            }

            ToDate = ToYear + Tomonth;

            Hashtable ht = new Hashtable();
            // ------------CODE COMMENTED BY KOMALI ON 07/11/2021----------
            //string SPName = "BonusDetailsReport"; 
            // ------------CODE ADDED BY KOMALI ON 07/11/2021----------
            string SPName = "USP_BonusReportNew";
            ht.Add("@fromdate", FromDate);
            ht.Add("@todate", ToDate);
            ht.Add("@Component", ddlComponent.SelectedValue);
            ht.Add("@Type", ddlType.SelectedValue);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            int columnscount = dt.Columns.Count;
            if (dt.Rows.Count > 0)
            {
                GVListEmployees.DataSource = dt;
                GVListEmployees.DataBind();
            }
            else
            {
                GVListEmployees.DataSource = null;
                GVListEmployees.DataBind();
            }

        }

        protected void GVListEmployees_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Controls.Count; i++)
                {
                    var headerCell = e.Row.Controls[i] as DataControlFieldHeaderCell;
                    if (headerCell != null)
                    {
                        //Amount heading
                        if (headerCell.Text.Substring(2, 4) == "01_A")
                        {
                            headerCell.Text = "Jan -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "02_A")
                        {
                            headerCell.Text = "Feb -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "03_A")
                        {
                            headerCell.Text = "Mar -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "04_A")
                        {
                            headerCell.Text = "Apr -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "05_A")
                        {
                            headerCell.Text = "May -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "06_A")
                        {
                            headerCell.Text = "Jun -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "07_A")
                        {
                            headerCell.Text = "Jul -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "08_A")
                        {
                            headerCell.Text = "Aug -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "09_A")
                        {
                            headerCell.Text = "Sep -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "10_A")
                        {
                            headerCell.Text = "Oct -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "11_A")
                        {
                            headerCell.Text = "Nov -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }
                        if (headerCell.Text.Substring(2, 4) == "12_A")
                        {
                            headerCell.Text = "Dec -" + headerCell.Text.Substring(0, 2) + "_Amount";
                        }

                        //Duties heading
                        if (headerCell.Text.Substring(2, 4) == "01_D")
                        {
                            headerCell.Text = "Jan -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "02_D")
                        {
                            headerCell.Text = "Feb -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "03_D")
                        {
                            headerCell.Text = "Mar -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "04_D")
                        {
                            headerCell.Text = "Apr -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "05_D")
                        {
                            headerCell.Text = "May -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "06_D")
                        {
                            headerCell.Text = "Jun -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "07_D")
                        {
                            headerCell.Text = "Jul -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "08_D")
                        {
                            headerCell.Text = "Aug -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "09_D")
                        {
                            headerCell.Text = "Sep -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "10_D")
                        {
                            headerCell.Text = "Oct -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "11_D")
                        {
                            headerCell.Text = "Nov -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }
                        if (headerCell.Text.Substring(2, 4) == "12_D")
                        {
                            headerCell.Text = "Dec -" + headerCell.Text.Substring(0, 2) + "_Duties";
                        }

                    }
                }
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[5].Attributes.Add("class", "text");
            }
        }
        //Added By Komali on 08/11/2021
        protected void lnkbtn_PdfExport_Click(object sender, EventArgs e)
        {
            if (ddlType.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Type');", true);
                return;
            }

            if (ddlComponent.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Component');", true);
                return;
            }

            if (txtfmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Month');", true);
                return;
            }

            if (txtTmonth.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select Month');", true);
                return;
            }

            DateTime frmdate;
            string FromDate = "";
            string Frmonth = "";
            string FrYear = "";

            if (txtfmonth.Text.Trim().Length > 0)
            {
                frmdate = DateTime.ParseExact(txtfmonth.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Frmonth = frmdate.ToString("MM");
                FrYear = frmdate.ToString("yy");
            }

            FromDate = FrYear + Frmonth;

            DateTime tdate;
            string ToDate = "";
            string Tomonth = "";
            string ToYear = "";

            if (txtTmonth.Text.Trim().Length > 0)
            {
                tdate = DateTime.ParseExact(txtTmonth.Text.Trim(), "MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Tomonth = tdate.ToString("MM");
                ToYear = tdate.ToString("yy");

            }

            ToDate = ToYear + Tomonth;

            Hashtable ht = new Hashtable();
            string SPName = "USP_BonusReportNew";
            ht.Add("@fromdate", FromDate);
            ht.Add("@todate", ToDate);
            ht.Add("@Component", ddlComponent.SelectedValue);
            ht.Add("@Type", ddlType.SelectedValue);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dt.Rows.Count > 0)
            {
                DataTable dtEmp = new DataTable("BonusReport");
                dtEmp = dt;
                DataSet ds = new DataSet();
                ds.Tables.Add(dtEmp);

                string fontsyle = "Courier New";
                int totalfonts = FontFactory.RegisterDirectory("c:\\WINDOWS\\fonts");
                StringBuilder sa = new StringBuilder();
                foreach (string fontname in FontFactory.RegisteredFonts)
                {
                    sa.Append(fontname + "\n");
                }
                int Fontsize = 12;

                string filename = "BonusReport.pdf";
                MemoryStream ms = new MemoryStream();
                Document document = new Document(PageSize.A4.Rotate());
                PdfWriter writer = PdfWriter.GetInstance(document, ms);
                document.Open();

                PdfPTable table = new PdfPTable(ds.Tables[0].Columns.Count);
                table.TotalWidth = 800f;
                table.LockedWidth = true;

                PdfPCell Headercell = new PdfPCell();
                Headercell.Phrase = new Phrase(ddlComponent.SelectedItem.ToString().ToUpper()+ " " + ddlType.SelectedItem.ToString().ToUpper() + " REPORT " , FontFactory.GetFont(fontsyle, Fontsize + 1, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
                Headercell.HorizontalAlignment = Element.ALIGN_CENTER;
                Headercell.Colspan = ds.Tables[0].Columns.Count;
                Headercell.PaddingBottom = 5;
                Headercell.BorderWidthBottom = 0f;
                Headercell.BorderWidthLeft = 0f;
                Headercell.BorderWidthRight = 0f;
                Headercell.BorderWidthTop = 0f;
                table.AddCell(Headercell);

                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                {
                    string cellText = Server.HtmlDecode(ds.Tables[0].Columns[i].ColumnName);
                    PdfPCell cell = new PdfPCell();
                    cell.Phrase = new Phrase(cellText, FontFactory.GetFont(fontsyle, Fontsize, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.PaddingBottom = 10;
                    cell.BorderWidthBottom = 1.2f;
                    cell.BorderWidthLeft = 0f;
                    cell.BorderWidthRight = 0f;
                    cell.BorderWidthTop = 1.2f;
                    table.AddCell(cell);
                }

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPCell cell = new PdfPCell();
                    for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                    {
                        if (j == 0 || j > 5)
                        {
                            cell.Phrase = new Phrase(ds.Tables[0].Rows[i][j].ToString(), FontFactory.GetFont(fontsyle, Fontsize - 1, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.MinimumHeight = 25;
                            cell.PaddingBottom = 5;
                            cell.BorderWidthBottom = 1.2f;
                            cell.BorderWidthLeft = 0f;
                            cell.BorderWidthRight = 0f;
                            cell.BorderWidthTop = 0f;
                            table.AddCell(cell);
                        }
                        else
                        {
                            cell.Phrase = new Phrase(ds.Tables[0].Rows[i][j].ToString(), FontFactory.GetFont(fontsyle, Fontsize - 1, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.MinimumHeight = 25;
                            cell.PaddingBottom = 5;
                            cell.BorderWidthBottom = 1.2f;
                            cell.BorderWidthLeft = 0f;
                            cell.BorderWidthRight = 0f;
                            cell.BorderWidthTop = 0f;
                            table.AddCell(cell);
                        }

                    }
                }

                document.Add(table);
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
    }
}
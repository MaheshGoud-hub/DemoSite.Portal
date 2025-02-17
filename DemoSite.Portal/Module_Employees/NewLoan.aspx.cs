using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KLTS.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal
{
    public partial class NewLoan : System.Web.UI.Page
    {
        DataTable dt;
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";
        string Created_By = "";
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();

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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("s3");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }

                    loanidauto();
                    txtloanissuedate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
                    LoanDropdwn();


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
            Created_By = Session["UserID"].ToString();
        }

        public void LoanDropdwn()
        {
            DataTable DtloanTypes = GlobalData.Instance.LoadLoanTypes();
            if (DtloanTypes.Rows.Count > 0)
            {
                ddlLoanType.DataValueField = "Id";
                ddlLoanType.DataTextField = "Loantype";
                ddlLoanType.DataSource = DtloanTypes;
                ddlLoanType.DataBind();

            }
            ddlLoanType.Items.Insert(0, "-Select-");
        }

        public string GetFameEmpid()
        {
            string empid = txtEmpid.Text.Substring(0, txtEmpid.Text.IndexOf("-")).Trim();
            return empid;
        }

        protected void txtEmpid_TextChanged(object sender, EventArgs e)
        {


            if (txtEmpid.Text.Trim().Length > 0)
            {
                GetEmpNameByEmpId(GetFameEmpid());
                GetEmployeeLoanDetails();
            }
            else
            {
                ClearData();
            }

        }

        protected void GetEmpNameByEmpId(string empid)
        {
            string Sqlqry = "select (empfname+' '+empmname+' '+emplname) as empname,EmpDesgn from empdetails where Branch in (" + BranchID + ") and empid='" + empid + "' and empid like '%" + EmpIDPrefix + "%'  ";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Sqlqry).Result;
            if (dt.Rows.Count > 0)
            {
                try
                {
                    txtName.Text = dt.Rows[0]["empname"].ToString();
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                txtEmpid.Text = "";
                txtName.Text = "";
            }
        }

        protected void GetEmpidByEmpName(string empname)
        {
            #region  Old Code
            string Sqlqry = "select empid+' - '+oldempid  Empid from empdetails where Branch in (" + BranchID + ") and (empfname like '" + empname + "' or  empmname like '" + empname + "' or emplname like '" + empname + "') and  empid like '%" + EmpIDPrefix + "%'  ";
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


            if (txtName.Text.Trim().Length > 0)
            {
                GetEmpidByEmpName(txtName.Text.Trim());
                GetEmployeeLoanDetails();
            }
            else
            {
                ClearData();
            }

        }

        private void GetLoanData()
        {
            string selectquery = "select LoanNo as LoanId,LoanAmount,lt.loantype as TypeOfLoan,case elm.LoanType when '' then '' else 'Remarks : '+ elm.LoanType end as remarks, " +
                " NoInstalments,LoanDt,LoanStatus from EmpLoanMaster elm inner join loantypes lt on lt.id=elm.typeofloan where EmpId='" +
               GetFameEmpid() + "' ORDER BY LoanDt DESC";

            dt = config.ExecuteAdaptorAsyncWithQueryParams(selectquery).Result;
            if (dt.Rows.Count > 0)
            {
                gvNewLoan.DataSource = dt;
                gvNewLoan.DataBind();

                foreach (GridViewRow gvrow in gvNewLoan.Rows)
                {
                    string LoanID = ((Label)gvrow.FindControl("lblLoanid")).Text;
                    string LoanAmount = ((Label)gvrow.FindControl("lblLoanAmount")).Text;
                    Label DueAmount = (Label)gvrow.FindControl("lblDueAmount");
                    Label TypeOfLoan = (Label)gvrow.FindControl("TypeOfLoan");

                    string SqlqRyDueAmount = "Select Sum(isnull(RecAmt,0)) as Paid  From emploandetails Where Loanno='" + LoanID + "'";
                    DataTable dtDueAmount = config.ExecuteAdaptorAsyncWithQueryParams(SqlqRyDueAmount).Result;

                    if (dtDueAmount.Rows.Count > 0)
                    {
                        if (String.IsNullOrEmpty(dtDueAmount.Rows[0]["Paid"].ToString()) == false)

                            DueAmount.Text = (double.Parse(LoanAmount) - double.Parse(dtDueAmount.Rows[0]["Paid"].ToString())).ToString();
                        else
                            DueAmount.Text = LoanAmount;
                    }
                    else
                    {
                        DueAmount.Text = LoanAmount;
                    }
                }
            }
            else
            {
                gvNewLoan.DataSource = null;
                gvNewLoan.DataBind();
            }
        }

        protected void ClearData()
        {
            txtnoofinstall.Text = "";
            txtDescripition.Text = "";
            txtNewLoan.Text = "";
            ddlLoanType.SelectedIndex = 0;
            gvNewLoan.DataSource = null;
            gvNewLoan.DataBind();
            txtLoanDate.Text = "";// DateTime.Parse("01/01/0001");
            txtloanissuedate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");

        }

        private void loanidauto()
        {
            //getloandata();
            int loanid;
            string selectqueryclientid = "select max(cast(LoanNo as int )) as Loanno from EmpLoanMaster ";
            dt = config.ExecuteAdaptorAsyncWithQueryParams(selectqueryclientid).Result;

            if (dt.Rows.Count > 0)
            {
                //  DtEmpId = dtempid.Rows[dtempid.Rows.Count - 1][0].ToString();
                if (String.IsNullOrEmpty(dt.Rows[0]["LoanNo"].ToString()) == false)
                {
                    loanid = Convert.ToInt32(dt.Rows[0]["LoanNo"].ToString()) + 1;
                    txtloanid.Text = loanid.ToString();
                }
                else
                {
                    loanid = int.Parse("1");
                    txtloanid.Text = loanid.ToString();
                }
            }
        }

        protected void GetEmployeeLoanDetails()
        {
            loanidauto();
            GetLoanData();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                int loanStatus = 0;
                string loantype = txtDescripition.Text;
                var loandate = "01/01/1900";
                var loanissuedate = "01/01/1900";

                if (txtEmpid.Text.Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Select Employee ID');", true);
                    return;
                }
                string empid = GetFameEmpid();

                string loanamount = txtNewLoan.Text.Trim();
                if (loanamount.Length <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please fill Loan Amount');", true);
                    return;
                }
                string noofinstallements = txtnoofinstall.Text.Trim();
                if (noofinstallements.Length <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Enter no. of installments');", true);
                    return;
                }



                int testDate = 0;

                if (txtLoanDate.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please fill Loan  cutting month');", true);
                    return;
                }


                if (txtLoanDate.Text.Trim().Length > 0)
                {
                    testDate = GlobalData.Instance.CheckEnteredDate(txtLoanDate.Text);
                    if (testDate > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(),
                            "show alert", "alert('You Are Entered Invalid Loan  Cutting Month.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return;
                    }

                    loandate = Timings.Instance.CheckDateFormat(txtLoanDate.Text);

                }


                if (txtloanissuedate.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please fill Loan  Issue Date');", true);
                    return;
                }


                if (txtloanissuedate.Text.Trim().Length > 0)
                {
                    testDate = GlobalData.Instance.CheckEnteredDate(txtloanissuedate.Text);
                    if (testDate > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(),
                            "show alert", "alert('You Are Entered Invalid Loan  Issue Date.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return;
                    }

                    loanissuedate = Timings.Instance.CheckDateFormat(txtloanissuedate.Text);

                }



                string TypeOfLoan = "0";
                if (ddlLoanType.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Select Loan Type');", true);
                    return;
                }
                else
                {
                    TypeOfLoan = ddlLoanType.SelectedValue;
                }

                string insertquery = " insert into EmpLoanMaster(loandt,empid,loantype,loanamount,NoInstalments,  " +
                    " LoanStatus,TypeOfLoan,LoanIssuedDate,Created_By,Created_On) values( '" + loandate + "','" + empid + "','" + loantype + "','" +
                    loanamount + "','" + noofinstallements + "','" + loanStatus + "','" + TypeOfLoan + "','" + loanissuedate + "','" + Created_By + "', GETDATE())";
                int status = config.ExecuteNonQueryWithQueryAsync(insertquery).Result;
                if (status != 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('New Loan Generated Successfuly');", true);
                    loanidauto();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Loan not Generated');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Invalid Data');", true);
            }
            ClearData();
        }

        protected void ddlLoanType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLoanType.SelectedIndex == 4)
            {
                txtnoofinstall.Text = "1";
                txtnoofinstall.Enabled = false;
            }
            else
            {
                txtnoofinstall.Text = "";
                txtnoofinstall.Enabled = true;
            }
        }


        protected void Btn_Pdf_Click(object sender, EventArgs e)
        {

            if (txtEmpid.Text.Length > 0)
            {

                string qry = "select LoanNo as LoanId, ISNULL(LoanAmount,0) AS LoanAmount, ISNULL(lt.loantype,'') as TypeOfLoan, Case elm.LoanType when '' then '' else 'Remarks : '+ elm.LoanType end as remarks, " +
                                " NoInstalments,Convert(nvarchar(28),LoanDt,103) As LoanDt,Convert(nvarchar(28),LoanIssuedDate,103) As LoanIssuedDate, LoanStatus from EmpLoanMaster elm inner join loantypes lt on lt.id=elm.typeofloan where EmpId='" +
                                txtEmpid.Text.Trim() + "' ORDER BY LoanDt DESC";

                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

                if (dt.Rows.Count > 0)
                {
                    var LoanNo = dt.Rows[0]["LoanId"].ToString();
                    var LoanCuttingDate = dt.Rows[0]["LoanDt"].ToString();
                    var LoanIssuedDate = dt.Rows[0]["LoanIssuedDate"].ToString();
                    decimal LoanAmount = Convert.ToDecimal(dt.Rows[0]["LoanAmount"].ToString());
                    var LoanType= dt.Rows[0]["TypeOfLoan"].ToString();
                    var NoInstalments = dt.Rows[0]["NoInstalments"].ToString();
                    var LoanStatus = dt.Rows[0]["LoanStatus"].ToString();
                    var remarks = dt.Rows[0]["remarks"].ToString();

                    MemoryStream ms = new MemoryStream();

                    Document document = new Document(PageSize.A4);
                    PdfWriter writer = PdfWriter.GetInstance(document, ms);
                    document.Open();
                    document.AddTitle("FaMS");
                    document.AddAuthor("DIYOS");
                    document.AddSubject("Wage Slips");
                    document.AddKeywords("Keyword1, keyword2, …");//
                    string strQry = "Select * from CompanyInfo  where   ClientidPrefix='" + CmpIDPrefix + "'";

                    DataTable compInfo = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                    string companyName = "Your Company Name";
                    string companyAddress = "Your Company Address";

                    if (compInfo.Rows.Count > 0)
                    {
                        companyName = compInfo.Rows[0]["CompanyName"].ToString();
                        companyAddress = compInfo.Rows[0]["Address"].ToString();
                    }

                    int FontSize = 10;
                    string Fontstyle = "verdana";

                    PdfPTable Maintable = new PdfPTable(5);
                    Maintable.TotalWidth = 500f;
                    Maintable.LockedWidth = true;
                    float[] width = new float[] { 2f, 2f, 6f, 2.3f, 1.8f };
                    Maintable.SetWidths(width);

                    #region HEADER

                    string imagepath = Server.MapPath("~/assets/" + CmpIDPrefix + "BillLogo.png");
                    if (File.Exists(imagepath))
                    {
                        iTextSharp.text.Image gif2 = iTextSharp.text.Image.GetInstance(imagepath);

                        gif2.Alignment = (iTextSharp.text.Image.ALIGN_LEFT | iTextSharp.text.Image.UNDERLYING);
                        // gif2.SpacingBefore = 50;
                        gif2.ScalePercent(20f);
                        gif2.SetAbsolutePosition(46f, 750f);
                        document.Add(new Paragraph(" "));
                        document.Add(gif2);
                    }

                    PdfPCell CompanyName = new PdfPCell(new Phrase(companyName, FontFactory.GetFont(Fontstyle, FontSize + 6, Font.BOLD, BaseColor.BLACK)));
                    CompanyName.HorizontalAlignment = 1; 
                    CompanyName.Border = 0;
                    CompanyName.Colspan = 5;
                    Maintable.AddCell(CompanyName);

                    PdfPCell CompanyAddress = new PdfPCell(new Phrase(companyAddress, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    CompanyAddress.HorizontalAlignment = 1; 
                    CompanyAddress.Colspan = 5;
                    CompanyAddress.Border = 0;
                    Maintable.AddCell(CompanyAddress);

                    PdfPCell M_Cell;

                    M_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 5;
                    M_Cell.FixedHeight = 10;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase("CASH PAYMENT VOUCHER", FontFactory.GetFont(Fontstyle, FontSize + 2, Font.BOLD | Font.UNDERLINE, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 1;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 5;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 5;
                    M_Cell.FixedHeight = 5;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase("Voucher No. : ", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 1;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(LoanNo, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 1;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize + 2, Font.BOLD|Font.UNDERLINE, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 1;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 1;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase("Date : ", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 2;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 1;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(LoanIssuedDate.ToString(), FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 1;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 0;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 5;
                    M_Cell.FixedHeight = 5;
                    Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 1;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 4;
                    M_Cell.PaddingBottom = 5;
                   // Maintable.AddCell(M_Cell);

                    M_Cell = new PdfPCell(new Phrase("Amount in Rs.", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    M_Cell.HorizontalAlignment = 2;
                    M_Cell.Border = 0;
                    M_Cell.Colspan = 6;
                    M_Cell.PaddingBottom = 5;
                    M_Cell.PaddingRight = 5;
                   // Maintable.AddCell(M_Cell);

                    document.Add(Maintable);

                    #endregion HEADER

                    #region TABLE DATA

                    PdfPTable DetailsTable = new PdfPTable(3);
                    DetailsTable.TotalWidth = 500f;
                    DetailsTable.LockedWidth = true;
                    float[] DetailsWidth = new float[] { 3f, 7f,2f };
                    DetailsTable.SetWidths(DetailsWidth);

                    PdfPCell DT_Cell;

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Debit", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase("", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase("Amount in Rs.", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0.2f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);


                    //03
                    DT_Cell = new PdfPCell(new Phrase("Paid to", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(txtName.Text, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(LoanAmount.ToString("0.00"), FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Narration", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(LoanType, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase("No. Of Installments", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(NoInstalments, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Loan Issue Date", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(LoanIssuedDate, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Loan Cutting Month", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(LoanCuttingDate, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Description", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(remarks, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    var InWords = NumberToEnglish.Instance.changeNumericToWords(LoanAmount.ToString()) + "Rupees Only.";

                    //03
                    DT_Cell = new PdfPCell(new Phrase("Inwords", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(InWords, FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0f;
                    DT_Cell.BorderWidthBottom = 0f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    //03
                    DT_Cell = new PdfPCell(new Phrase(" ", FontFactory.GetFont(Fontstyle, FontSize, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 0;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0.2f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase("Total  ", FontFactory.GetFont(Fontstyle, FontSize + 1, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 2;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0.2f;
                    DT_Cell.BorderWidthLeft = 0f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    DT_Cell = new PdfPCell(new Phrase(LoanAmount.ToString("0.00"), FontFactory.GetFont(Fontstyle, FontSize + 1, Font.BOLD, BaseColor.BLACK)));
                    DT_Cell.HorizontalAlignment = 1;
                    DT_Cell.Colspan = 1;
                    DT_Cell.BorderWidthTop = 0.2f;
                    DT_Cell.BorderWidthBottom = 0.2f;
                    DT_Cell.BorderWidthLeft = 0.2f;
                    DT_Cell.BorderWidthRight = 0.2f;
                    DT_Cell.MinimumHeight = 20;
                    DetailsTable.AddCell(DT_Cell);

                    document.Add(DetailsTable);

                    #endregion TABLE DATA


                    #region FOOTER DATE

                    PdfPTable DetailsTable1 = new PdfPTable(4);
                    DetailsTable1.TotalWidth = 500f;
                    DetailsTable1.LockedWidth = true;
                    float[] DetailsWidth1 = new float[] { 1f, 1f, 1f, 1f };
                    DetailsTable1.SetWidths(DetailsWidth1);

                    PdfPCell PreparedBy = new PdfPCell(new Phrase("Prepared By", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    PreparedBy.HorizontalAlignment = 0; 
                    PreparedBy.Border = 0;
                    PreparedBy.Colspan = 1;
                    PreparedBy.PaddingTop = 60;
                    DetailsTable1.AddCell(PreparedBy);

                    PreparedBy = new PdfPCell(new Phrase("Approved By", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    PreparedBy.HorizontalAlignment = 0;
                    PreparedBy.Border = 0;
                    PreparedBy.Colspan = 1;
                    PreparedBy.PaddingTop = 60;
                    DetailsTable1.AddCell(PreparedBy);

                    PreparedBy = new PdfPCell(new Phrase("Authorised By", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    PreparedBy.HorizontalAlignment = 0;
                    PreparedBy.Border = 0;
                    PreparedBy.Colspan = 1;
                    PreparedBy.PaddingTop = 60;
                    DetailsTable1.AddCell(PreparedBy);

                    PreparedBy = new PdfPCell(new Phrase("Receiver's Signature", FontFactory.GetFont(Fontstyle, FontSize, Font.NORMAL, BaseColor.BLACK)));
                    PreparedBy.HorizontalAlignment = 2;
                    PreparedBy.Border = 0;
                    PreparedBy.Colspan = 1;
                    PreparedBy.PaddingTop = 60;
                    DetailsTable1.AddCell(PreparedBy);

                    document.Add(DetailsTable1);

                    #endregion FOOTER DATE


                    var FileName = txtEmpid.Text+" - "+txtName.Text+" Cash_Payment_Voucher.pdf";

                    document.Close();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename="+FileName+"");
                    Response.Buffer = true;
                    Response.Clear();
                    Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
                    Response.OutputStream.Flush();
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please select employee to download Uniform Resources statement');", true);

            }
        }


    }
}
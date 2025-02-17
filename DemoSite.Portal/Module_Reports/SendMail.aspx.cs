using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data;
using DemoSite.Portal.DAL;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using KLTS.Data;
using System.Globalization;
using System.Net.Mail;
using System.Net;

namespace DemoSite.Portal.Module_Reports
{
    public partial class SendMail : System.Web.UI.Page
    {


        AppConfiguration config = new AppConfiguration();

        string CmpIDPrefix = "";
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

                    LoadClientList();
                    LoadClientNames();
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
            BranchID = Session["BranchID"].ToString();
        }

        protected void LoadClientNames()
        {
            string qry = "";

            qry = "select Clientid,clientname from clients where clientid like '%" + CmpIDPrefix + "%'  order by clientid ";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                ddlCName.DataValueField = "Clientid";
                ddlCName.DataTextField = "clientname";
                ddlCName.DataSource = dt;
                ddlCName.DataBind();
            }
            ddlCName.Items.Insert(0, "-Select-");

        }

        protected void LoadClientList()
        {

            string qry = "";

            qry = "select Clientid,clientname from clients where clientid like '%" + CmpIDPrefix + "%'  order by clientid ";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                ddlClientID.DataValueField = "Clientid";
                ddlClientID.DataTextField = "Clientid";
                ddlClientID.DataSource = dt;
                ddlClientID.DataBind();
            }
            ddlClientID.Items.Insert(0, "-Select-");
        }

        protected void ddlCName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCName.SelectedIndex > 0)
            {
                txtmonth.Text = "";
                ddlClientID.SelectedValue = ddlCName.SelectedValue;
                GetData();
            }
            else
            {
                ddlClientID.SelectedIndex = 0;
            }
        }

        protected void ddlClientID_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlClientID.SelectedIndex > 0)
            {
                txtmonth.Text = "";
                ddlCName.SelectedValue = ddlClientID.SelectedValue;
                GetData();
            }
            else
            {
                ddlCName.SelectedIndex = 0;
            }
        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        public string GetMonth()
        {
            string date = string.Empty;
            string Month = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                string month = DateTime.Parse(date).Month.ToString();
                string Year = DateTime.Parse(date).Year.ToString();
                Month = month + Year.Substring(2, 2);
            }

            return Month;


        }

        public void GetData()
        {
            GVData.DataSource = null;
            GVData.DataBind();

            string qry="select row_number() over(order by (select 1)) as 'S.No', ep.Empid as 'Emp ID',empfname as Name,d.design as 'Designation',isnull(sum(Actualamount),0) as 'Net Pay',emailid as 'Mail ID',case isnull(MailStatus,0) when 0 then 'No' else 'Yes' end  as 'Mail Status' from emppaysheet ep inner join designations d on d.designid=ep.desgn inner join empdetails ed on ed.empid=ep.empid where ep.clientid='"+ddlClientID.SelectedValue+"' and month='"+ GetMonth() + "' group by ep.Empid,empfname,d.design,emailid,MailStatus";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if(dt.Rows.Count>0)
            {
                GVData.DataSource = dt;
                GVData.DataBind();
            }
        
        }

        protected string GetContractID()
        {
            string ContractID = "";
            DateTime LastDay = DateTime.Now;

            LastDay = DateTime.Parse(txtmonth.Text, CultureInfo.GetCultureInfo("en-gb"));

            Hashtable HtGetContractID = new Hashtable();
            var SPNameForGetContractID = "GetContractIDBasedOnthMonth";
            HtGetContractID.Add("@clientid", ddlClientID.SelectedValue);
            HtGetContractID.Add("@LastDay", LastDay);
            DataTable DTContractID = config.ExecuteAdaptorAsyncWithParams(SPNameForGetContractID, HtGetContractID).Result;
            if (DTContractID.Rows.Count > 0)
            {
                ContractID = DTContractID.Rows[0]["contractid"].ToString();
            }
            return ContractID;
        }


        protected void btnWageSlip_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlClientID.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Client Id/Name');", true);
                    return;
                }


                if (txtmonth.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Select Month');", true);
                    return;
                }
               


                var ClientID = ddlClientID.SelectedValue;
                var ContractID = GetContractID();

                string month = GetMonth();



                Hashtable HtPaySlip = new Hashtable();
                var PaySlipSPName = "USP_GetEmployeePaySlip";
                HtPaySlip.Add("@ClientID", ddlClientID.SelectedValue);
                HtPaySlip.Add("@ContractID", ContractID);
                HtPaySlip.Add("@month", month);
                HtPaySlip.Add("@EmpID", "");
                DataTable DTPaySlip = config.ExecuteAdaptorAsyncWithParams(PaySlipSPName, HtPaySlip).Result;

                int Fontsize = 9;
                string fontsyle = "verdana";

                string selectclientaddress = "select * from clients where clientid= '" + ddlClientID.SelectedValue + "'";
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

                    string strQry = "Select * from CompanyInfo where branchid='" + BranchID + "' ";
                    DataTable compInfo = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                    string companyName = "Your Company Name";
                    string companyAddress = "Your Company Address";



                    if (compInfo.Rows.Count > 0)
                    {
                        companyName = compInfo.Rows[0]["CompanyName"].ToString();
                        companyAddress = compInfo.Rows[0]["Address"].ToString();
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

                            PdfPCell cellHead4 = new PdfPCell(new Phrase("Pay Slip for month of " + txtmonth.Text, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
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
                            var WorkLocation = ddlCName.SelectedItem.Text;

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

                            EmpDetCell = new PdfPCell(new Phrase("Work Location : " + ddlCName.SelectedItem.Text, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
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


                            slipsCount++;
                            if (slipsCount == 1)
                            {
                                slipsCount = 0;
                                document.NewPage();
                            }



                        }


                        #region Begin Email sending as on [03-10-2015]

                        document.Close();

                        byte[] bytes = ms.ToArray();


                        ms.Close();

                        string CmpyMailId = "";
                        string CmpyPassword = "";
                        string Host = "";
                        bool Enablessl = false;

                        string Qry = "select * from MailCredentials where Type='Paysheet'";
                        DataTable dtMail = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
                        if (dtMail.Rows.Count > 0)
                        {
                            CmpyMailId = dtMail.Rows[0]["mailid"].ToString();
                            CmpyPassword = dtMail.Rows[0]["password"].ToString();
                            Host = dtMail.Rows[0]["Host"].ToString();
                            Enablessl = bool.Parse(dtMail.Rows[0]["EnableSsl"].ToString());

                        }


                        if (DTPaySlip.Rows[i]["EmailId"].ToString().Trim().Length > 0 && String.IsNullOrEmpty(DTPaySlip.Rows[i]["EmailId"].ToString()) != true)
                        {

                            MailMessage mm = new MailMessage(CmpyMailId, DTPaySlip.Rows[i]["EmailId"].ToString());


                            mm.Subject = "Salary Slip for the Month " + txtmonth.Text + " ";
                            mm.Body = "Greetings!!!  <br><br> Please find attached your payslip for the month of " + txtmonth.Text + "<br><br>Best Regards,<br><br>Payroll Team ";
                            mm.Attachments.Add(new Attachment(new MemoryStream(bytes), "PaySlip.pdf"));
                            mm.IsBodyHtml = true;
                            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
                            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
                            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.Delay;
                            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.Never;
                            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
                            mm.Headers.Add("Disposition-Notification-To", CmpyMailId);
                            mm.Priority = System.Net.Mail.MailPriority.High;

                            SmtpClient smtp = new SmtpClient();
                            smtp.Port = 587;
                            smtp.UseDefaultCredentials = true;
                            smtp.Host = Host;
                            smtp.EnableSsl = Enablessl;
                            NetworkCredential NetworkCred = new NetworkCredential();
                            NetworkCred.UserName = CmpyMailId;
                            NetworkCred.Password = CmpyPassword;
                            smtp.Credentials = NetworkCred;
                            smtp.Send(mm);


                            string UpdateMailstatus = "";

                            UpdateMailstatus = "update emppaysheet set MailStatus=1 where empid='" + DTPaySlip.Rows[i]["Empid"].ToString() + "' and month='" + month + "' and clientid='" + ClientID + "'";
                            int stat = config.ExecuteNonQueryWithQueryAsync(UpdateMailstatus).Result;


                        }


                        #endregion End Email sending as on [03-10-2015]
                    }
                }

                GetData();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
    }
}
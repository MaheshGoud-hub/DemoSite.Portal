using System;
using System.Web.UI.HtmlControls;
using System.Data;
using KLTS.Data;
using System.Globalization;
using DemoSite.Portal.DAL;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Web.UI;
using System.Text;
using QRCoder;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Bibliography;

namespace DemoSite.Portal
{
    public partial class ReportforBulkClientbillings : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();

        string CmpIDPrefix = "";
        string FontStyle = "Calibri";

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
                    HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli2");
                    if (emplink != null)
                    {
                        emplink.Attributes["class"] = "current";
                    }
                }

                getfont();

            }
        }

        public void getfont()
        {
            int totalfonts = FontFactory.RegisterDirectory("c:\\WINDOWS\\fonts");
            StringBuilder sa = new StringBuilder();
            foreach (string fontname in FontFactory.RegisteredFonts)
            {
                sa.Append(fontname + "\n");
            }

        }

        protected void GetWebConfigdata()
        {
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
        }

        //public string GetMonth()
        //{
        //    string date = string.Empty;
        //    string Month = "";

        //    if (txtmonth.Text.Trim().Length > 0)
        //    {
        //        date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
        //        string month = DateTime.Parse(date).Month.ToString();
        //        string Year = DateTime.Parse(date).Year.ToString();
        //        Month = month + Year.Substring(2, 2);
        //    }

        //    return Month;


        //}

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            //New code changes done by Mahesh Goud on 2024-09-18 ticketno 019497
            string date = string.Empty;
            string Fromdate = string.Empty;
            string Todate = string.Empty;
            if (txtfrom.Text.Trim().Length > 0)
            {
                Fromdate = DateTime.Parse(txtfrom.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString("yyyy/MM/dd");
                string Fmonth = DateTime.Parse(Fromdate).Month.ToString();
                string FYear = DateTime.Parse(Fromdate).Year.ToString();
                if (Fmonth.Length==1)
                {
                    Fmonth = "0" + Fmonth;
                }
                Fromdate = FYear.Substring(2, 2)+ Fmonth;
            }
            if (txtto.Text.Trim().Length > 0)
            {
                Todate = DateTime.Parse(txtto.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString("yyyy/MM/dd");
                string Tmonth = DateTime.Parse(Todate).Month.ToString();
                string TYear = DateTime.Parse(Todate).Year.ToString();
                if (Tmonth.Length == 1)
                {
                    Tmonth = "0" + Tmonth;
                }
                Todate = TYear.Substring(2, 2) + Tmonth;
            }

            string qry = "";

            GVListClients.DataSource = null;
            GVListClients.DataBind();

            if (ddlBillType.SelectedIndex == 0)
            {
                qry = "select 'Normal' as 'Bill Type',unitid as 'Client ID',clientname as 'Client Name',billno,dutiestotalamount as 'Total',cgstamt as 'CGST',sgstamt as 'SGST',igstamt as 'IGST',grandtotal as 'Grand Total' from unitbill ub inner join clients c on c.clientid=ub.unitid where  monthnew between'" + Fromdate + "' and '"+Todate+"'";
            }
            else if (ddlBillType.SelectedIndex == 1)
            {
                qry = "select 'Manual' as 'Bill Type',unitid as 'Client ID',clientname as 'Client Name',billno,dutiestotalamount as 'Total',cgstamt as 'CGST',sgstamt as 'SGST',igstamt as 'IGST',grandtotal as 'Grand Total' from munitbill ub inner join clients c on c.clientid=ub.unitid where monthnew between'" + Fromdate + "' and '" + Todate + "' and Billtype='M'";

            }
            else if (ddlBillType.SelectedIndex == 2)
            {
                qry = "select 'Arrears' as 'Bill Type',unitid as 'Client ID',clientname as 'Client Name',billno,dutiestotalamount as 'Total',cgstamt as 'CGST',sgstamt as 'SGST',igstamt as 'IGST',grandtotal as 'Grand Total' from munitbill ub inner join clients c on c.clientid=ub.unitid where monthnew between'" + Fromdate + "' and '" + Todate + "' and Billtype='A'";

            }
            else if (ddlBillType.SelectedIndex == 3)
            {
                qry = "select 'Material' as 'Bill Type',unitid as 'Client ID',clientname as 'Client Name',billno,dutiestotalamount as 'Total',cgstamt as 'CGST',sgstamt as 'SGST',igstamt as 'IGST',grandtotal as 'Grand Total' from munitbill ub inner join clients c on c.clientid=ub.unitid where monthnew between'" + Fromdate + "' and '" + Todate + "' and Billtype='I'";

            }

            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                GVListClients.DataSource = dt;
                GVListClients.DataBind();
                btnDownload.Visible = true;
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {

            int font = Convert.ToInt32(ddlfont.SelectedValue);
            //string month = GetMonth();
            string date = string.Empty;
            string Fromdate = string.Empty;
            string Todate = string.Empty;
            if (txtfrom.Text.Trim().Length > 0)
            {
                Fromdate = DateTime.Parse(txtfrom.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString("yyyy/MM/dd");
                string Fmonth = DateTime.Parse(Fromdate).Month.ToString();
                string FYear = DateTime.Parse(Fromdate).Year.ToString();
                if (Fmonth.Length == 1)
                {
                    Fmonth = "0" + Fmonth;
                }
                Fromdate = FYear.Substring(2, 2) + Fmonth;
            }
            if (txtto.Text.Trim().Length > 0)
            {
                Todate = DateTime.Parse(txtto.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString("yyyy/MM/dd");
                string Tmonth = DateTime.Parse(Todate).Month.ToString();
                string TYear = DateTime.Parse(Todate).Year.ToString();
                if (Tmonth.Length == 1)
                {
                    Tmonth = "0" + Tmonth;
                }
                Todate = TYear.Substring(2, 2) + Tmonth;
            }

            MemoryStream ms = new MemoryStream();

            var list = new List<string>();

            if (GVListClients.Rows.Count > 0)
            {
                for (int i = 0; i < GVListClients.Rows.Count; i++)
                {
                    CheckBox chkclientid = GVListClients.Rows[i].FindControl("chkindividual") as CheckBox;
                    Label lblBillNo = GVListClients.Rows[i].FindControl("lblBillNo") as Label;

                    if (chkclientid.Checked == true)
                    {
                        list.Add(lblBillNo.Text);
                    }
                }
            }

            if (list.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please select atleast one client');", true);
                return;
            }

            Document document = new Document();
            document = new Document(PageSize.A4, 0, 0, 110, 20);
            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            document.Open();

            try
            {


                if (list.Count != 0)
                {
                    foreach (string billno in list)
                    {
                        document.NewPage();
                        PdfPCell cell;

                        string qryn = "";
                        string BillDate = "";

                        if (ddlBillType.SelectedIndex == 0)
                        {
                            qryn = "select 'N' as BillType,unitid,convert(nvarchar(10),billdt,103) as billdt,clientname from unitbill ub inner join clients c on c.clientid=ub.unitid where billno='" + billno + "'";
                        }
                        else
                        {
                            qryn = "select 'M' as BillType,unitid,convert(nvarchar(10),billdt,103) as billdt,clientname from munitbill ub inner join clients c on c.clientid=ub.unitid where billno='" + billno + "'";

                        }

                        DataTable dtqry = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

                        string clientid = "";
                        string clientname = "";

                        if (dtqry.Rows.Count > 0)
                        {
                            clientid = dtqry.Rows[0]["unitid"].ToString();
                            BillDate = dtqry.Rows[0]["billdt"].ToString();
                            clientname = dtqry.Rows[0]["clientname"].ToString();
                        }

                        #region for PDf


                        #region for CompanyInfo
                        string strQry = "select * from companyinfo where BranchID='" + Session["Branch"].ToString() + "' ";
                        DataTable compInfo = config.ExecuteAdaptorAsyncWithQueryParams(strQry).Result;
                        string companyName = "Your Company Name";
                        string companyAddress = "Your Company Address";
                        string companyaddressline = " ";
                        string emailid = "";
                        string website = "";
                        string phoneno = "";
                        string PANNO = "";
                        string PFNo = "";
                        string Esino = "";
                        string CmpPFNo = "";
                        string CmpEsino = "";
                        string Servicetax = "";
                        string notes = "";
                        string ServiceText = "";
                        string PSARARegNo = "";
                        string Category = "";
                        string HSNNumber = "";
                        string SACCode = "";
                        string BillDesc = "";
                        string BankName = "";
                        string BankAcNumber = "";
                        string IFSCCode = "";
                        string BranchName = "";
                        string CINNo = "";
                        string MSMENo = "";
                        string BillSeq = "";
                        var RecipientNo = "";
                        string GSTNO = "";



                        if (compInfo.Rows.Count > 0)
                        {
                            companyName = compInfo.Rows[0]["CompanyName"].ToString();
                            companyAddress = compInfo.Rows[0]["Address"].ToString();
                            //companyAddress = companyAddress.Replace("\r\n", string.Empty);
                            companyaddressline = compInfo.Rows[0]["Addresslineone"].ToString();
                            //CINNO = compInfo.Rows[0]["CINNO"].ToString();
                            PANNO = compInfo.Rows[0]["Labourrule"].ToString();
                            CmpPFNo = compInfo.Rows[0]["PFNo"].ToString();
                            Category = compInfo.Rows[0]["Category"].ToString();
                            CmpEsino = compInfo.Rows[0]["ESINo"].ToString();
                            Servicetax = compInfo.Rows[0]["BillNotes"].ToString();
                            emailid = compInfo.Rows[0]["Emailid"].ToString();
                            website = compInfo.Rows[0]["Website"].ToString();
                            phoneno = compInfo.Rows[0]["Phoneno"].ToString();
                            notes = compInfo.Rows[0]["notes"].ToString();
                            HSNNumber = compInfo.Rows[0]["HSNNumber"].ToString();
                            SACCode = compInfo.Rows[0]["SACCode"].ToString();
                            BillDesc = compInfo.Rows[0]["BillDesc"].ToString();
                            BankName = compInfo.Rows[0]["Bankname"].ToString();
                            BranchName = compInfo.Rows[0]["BranchName"].ToString();
                            BankAcNumber = compInfo.Rows[0]["bankaccountno"].ToString();
                            IFSCCode = compInfo.Rows[0]["IfscCode"].ToString();
                            CINNo = compInfo.Rows[0]["CINNo"].ToString();
                            MSMENo = compInfo.Rows[0]["MSMENo"].ToString();
                            BillSeq = compInfo.Rows[0]["BillSeq"].ToString();
                            GSTNO = compInfo.Rows[0]["GSTNo"].ToString();
                        }

                        #endregion

                        DateTime DtLastDay = DateTime.Now;

                        string monthn = "0";
                        string Yearn = "0";

                        if (txtfrom.Text.Trim().Length > 0)
                        {
                            date = DateTime.Parse(txtfrom.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                            monthn = DateTime.Parse(date).Month.ToString();
                            Yearn = DateTime.Parse(date).Year.ToString();
                        }

                        DtLastDay = GlobalData.Instance.GetLastDayMonth(int.Parse(Yearn), int.Parse(monthn));

                        var ContractID = "";


                        #region  Begin Get Contract Id Based on The Last Day

                        Hashtable HtGetContractID = new Hashtable();
                        var SPNameForGetContractID = "GetContractIDBasedOnthMonth";
                        HtGetContractID.Add("@clientid", clientid);
                        HtGetContractID.Add("@LastDay", DtLastDay);
                        DataTable DTContractID = config.ExecuteAdaptorAsyncWithParams(SPNameForGetContractID, HtGetContractID).Result;

                        if (DTContractID.Rows.Count > 0)
                        {
                            ContractID = DTContractID.Rows[0]["contractid"].ToString();

                        }
                        #endregion

                        #region
                        string SqlQuryForServiCharge = "select ContractId,servicecharge,PODate, isnull(EBD.ESiNO,'') EsiBranchname,isnull(PBD.PFNo,'') PFBranchname,convert(nvarchar(20), ContractStartDate, 103) as ContractStartDate,ServiceChargeType,IncludeST,ServiceTax75,Pono,typeofwork,'' billnotes,isnull(ServiceChargeDesc,'') as ServiceChargeDesc,GSTLineitem,isnull(RCM,0) as RCM,isnull(RCMText,'') as RCMText, ISNULL(Description,'') AS Description,'' AS IncludeSTText,isnull(C.Pono,'') as Pono  from contracts  C left join EsiBranchDetails EBD on EBD.EsiBranchid=isnull(C.Esibranch,0) left join PFBranchDetails PBD on PBD.PFBranchid=isnull(C.PFbranch,0)   where " +
                            " clientid ='" + clientid + "' and ContractId='" + ContractID + "'";
                        DataTable DtServicecharge = config.ExecuteAdaptorAsyncWithQueryParams(SqlQuryForServiCharge).Result;
                        string Typeofwork = "";
                        string BillNotes = "";
                        string ServiceCharge = "0";
                        string strSCType = "";
                        string strDescription = "We are presenting our bill for the House Keeping Services Provided at your establishment. Kindly release the payment at the earliest";
                        bool bSCType = false;
                        bool GSTLineitem = false;
                        string strIncludeST = "";
                        string ContractStartDate = "";
                        string strST75 = "";
                        bool bIncludeST = false;
                        bool bST75 = false;
                        string POContent = "";
                        string PODate = "";
                        string Location = "";
                        string ServiceChargeDesc = "";
                        bool RCM = true;
                        string RCMText = "";
                        string IncludeSTText = "";
                        string Pono = "";
                        string PoDate = "";


                        if (DtServicecharge.Rows.Count > 0)
                        {
                            PODate = DtServicecharge.Rows[0]["PODate"].ToString();
                            if (String.IsNullOrEmpty(DtServicecharge.Rows[0]["ServiceCharge"].ToString()) == false)
                            {
                                ServiceCharge = DtServicecharge.Rows[0]["ServiceCharge"].ToString();
                            }
                            if (String.IsNullOrEmpty(DtServicecharge.Rows[0]["ServiceChargeType"].ToString()) == false)
                            {
                                strSCType = DtServicecharge.Rows[0]["ServiceChargeType"].ToString();
                            }
                            string tempDescription = DtServicecharge.Rows[0]["Description"].ToString();
                            if (tempDescription.Trim().Length > 0)
                            {
                                strDescription = tempDescription;
                            }
                            if (strSCType.Length > 0)
                            {
                                bSCType = Convert.ToBoolean(strSCType);
                            }
                            GSTLineitem = Convert.ToBoolean(DtServicecharge.Rows[0]["GSTLineitem"].ToString());
                            PFNo = DtServicecharge.Rows[0]["PFBranchname"].ToString().Trim();
                            Esino = DtServicecharge.Rows[0]["EsiBranchname"].ToString().Trim();

                            strIncludeST = DtServicecharge.Rows[0]["IncludeST"].ToString();
                            strST75 = DtServicecharge.Rows[0]["ServiceTax75"].ToString();
                            ContractStartDate = DtServicecharge.Rows[0]["ContractStartDate"].ToString();
                            if (strIncludeST == "True")
                            {
                                bIncludeST = true;
                            }
                            if (strST75 == "True")
                            {
                                bST75 = true;
                            }
                            IncludeSTText = DtServicecharge.Rows[0]["IncludeSTText"].ToString();
                            RCM = Convert.ToBoolean(DtServicecharge.Rows[0]["RCM"].ToString());
                            RCMText = DtServicecharge.Rows[0]["RCMText"].ToString();
                            POContent = DtServicecharge.Rows[0]["pono"].ToString();
                            Typeofwork = DtServicecharge.Rows[0]["typeofwork"].ToString();
                            BillNotes = DtServicecharge.Rows[0]["BillNotes"].ToString();
                            // ServiceTaxCategory = DtServicecharge.Rows[0]["ServiceTaxCategory"].ToString();
                            string tempServiceDesc = DtServicecharge.Rows[0]["ServiceChargeDesc"].ToString();
                            if (tempServiceDesc.Trim().Length > 0)
                            {
                                ServiceChargeDesc = tempServiceDesc;
                            }
                            Pono = DtServicecharge.Rows[0]["Pono"].ToString();
                            PoDate = DtServicecharge.Rows[0]["PODate"].ToString();


                        }

                        #endregion

                        #region

                        string selectclientaddress = "select isnull(sg.segname,'') as segname,c.*, s.state as Statename,s.GSTStateCode,gst.state as cmpState ,gst.stateCode as cmpStatecode ,gst.gstno,gst.GSTAddress,s1.state as ShipState,s1.GSTStateCode as ShipToStateCode1,c.clientid as Clientid,c.clientname as ClientName,c.ShipToLegalName,c.ShipToAddr1,c.ShipToAddr2,c.ShipToLocation,c.ShipToPIN    from clients c left join Segments sg on c.ClientSegment = sg.SegId  left join states s on s.stateid=c.state left join GSTMaster gst on gst.id=c.ourgstin left join states s1 on s1.stateid=c.ShipToState where clientid= '" + clientid + "'";
                        DataTable dtclientaddress = config.ExecuteAdaptorAsyncWithQueryParams(selectclientaddress).Result;
                        string OurGSTIN = "";
                        string GSTIN = "";
                        string StateCode = "0";
                        string State = "";
                        string ShipToGSTIN = "";
                        string ShipToStateCode = "0";
                        string ShipToState = "";
                        string Clientid = "";
                        string ClientName = "";
                        string cmpState = "";
                        string cmpStateCode = "";

                        if (dtclientaddress.Rows.Count > 0)
                        {
                            Clientid = dtclientaddress.Rows[0]["clientid"].ToString();
                            ClientName = dtclientaddress.Rows[0]["clientname"].ToString();
                            OurGSTIN = dtclientaddress.Rows[0]["gstno"].ToString();
                            cmpState = dtclientaddress.Rows[0]["cmpState"].ToString();
                            cmpStateCode = dtclientaddress.Rows[0]["cmpStateCode"].ToString();

                            StateCode = dtclientaddress.Rows[0]["GSTStateCode"].ToString();
                            GSTIN = dtclientaddress.Rows[0]["GSTIN"].ToString();
                            State = dtclientaddress.Rows[0]["Statename"].ToString();
                            Location = dtclientaddress.Rows[0]["Location"].ToString();

                            ShipToStateCode = dtclientaddress.Rows[0]["ShipToStateCode1"].ToString();
                            ShipToGSTIN = dtclientaddress.Rows[0]["ShipToGSTIN"].ToString();
                            ShipToState = dtclientaddress.Rows[0]["ShipState"].ToString();
                        }


                        DateTime dtn = DateTime.ParseExact(BillDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        // for both "1/1/2000" or "25/1/2000" formats
                        string billdt = dtn.ToString("MM/dd/yyyy");

                        string BQry = "select * from TblOptions  where '" + billdt + "' between fromdate and todate";
                        DataTable Bdt = config.ExecuteAdaptorAsyncWithQueryParams(BQry).Result;

                        string CGSTAlias = "";
                        string SGSTAlias = "";
                        string IGSTAlias = "";
                        string Cess1Alias = "";
                        string Cess2Alias = "";
                        string GSTINAlias = "";
                        string OurGSTINAlias = "";

                        string SqlQryForTaxes = @"select ServiceTaxSeparate,Cess,SHECess,SBCess,KKCess,CGST,SGST,IGST,cess1,cess2,CGSTAlias,SGSTAlias,IGSTAlias,cess1Alias,cess2Alias,GSTINAlias,OurGSTINAlias from TblOptions where '" + billdt + "' between fromdate and todate ";
                        DataTable DtTaxes = config.ExecuteAdaptorAsyncWithQueryParams(SqlQryForTaxes).Result;

                        string SCPersent = "";
                        if (DtTaxes.Rows.Count > 0)
                        {
                            SCPersent = DtTaxes.Rows[0]["ServiceTaxSeparate"].ToString();
                            CGSTAlias = DtTaxes.Rows[0]["CGSTAlias"].ToString();
                            SGSTAlias = DtTaxes.Rows[0]["SGSTAlias"].ToString();
                            IGSTAlias = DtTaxes.Rows[0]["IGSTAlias"].ToString();
                            Cess1Alias = DtTaxes.Rows[0]["Cess1Alias"].ToString();
                            Cess2Alias = DtTaxes.Rows[0]["Cess2Alias"].ToString();
                            GSTINAlias = DtTaxes.Rows[0]["GSTINAlias"].ToString();
                            OurGSTINAlias = DtTaxes.Rows[0]["OurGSTINAlias"].ToString();
                        }



                        string SelectBillNo = string.Empty;

                        if (ddlBillType.SelectedIndex == 0)
                        {
                            SelectBillNo = "Select RIGHT(billno,5) as DisplayBillNo,convert(varchar(10),BillDt,103) as Billdate,convert(nvarchar,ackdt,106) as Ackgdt,* from Unitbill where monthnew between'" + Fromdate + "' and '" + Todate + "' and unitid='" + clientid + "' and billno='" + billno + "' ";
                        }
                        else
                        {
                            SelectBillNo = "Select RIGHT(billno,5) as DisplayBillNo,convert(nvarchar,ackdt,106) as Ackgdt,* from mUnitbill where monthnew between'" + Fromdate + "' and '" + Todate + "' and unitid='" + clientid + "' and billno = '" + billno + "'";
                        }
                        DataTable DtBilling = config.ExecuteAdaptorAsyncWithQueryParams(SelectBillNo).Result;
                        string BillNo = "";
                        string DisplayBillNo = "";
                        string ExtraRemarks = "";



                        DateTime DueDate;


                        #region Variables for data Fields as on 11/03/2014 by venkat


                        decimal servicecharge = 0;
                        decimal servicetax = 0;
                        decimal cess = 0;
                        decimal sbcess = 0;
                        decimal kkcess = 0;


                        #region for GST on 17-6-2017 by swathi

                        decimal CGST = 0;
                        decimal SGST = 0;
                        decimal IGST = 0;
                        decimal Cess1 = 0;
                        decimal Cess2 = 0;
                        decimal CGSTPrc = 0;
                        decimal SGSTPrc = 0;
                        decimal IGSTPrc = 0;
                        decimal Cess1Prc = 0;
                        decimal Cess2Prc = 0;


                        decimal RCMCGST = 0;
                        decimal RCMSGST = 0;
                        decimal RCMIGST = 0;
                        decimal RCMCGSTPrc = 0;
                        decimal RCMSGSTPrc = 0;
                        decimal RCMIGSTPrc = 0;


                        #endregion for GST on 17-6-2017 by swathi


                        decimal shecess = 0;
                        decimal totalamount = 0;
                        decimal TotalbeforeTax = 0;
                        decimal Grandtotal = 0;

                        decimal ServiceTax75 = 0;
                        decimal ServiceTax25 = 0;

                        decimal machinarycost = 0;
                        decimal materialcost = 0;
                        decimal maintenancecost = 0;
                        decimal extraonecost = 0;
                        decimal extratwocost = 0;
                        decimal discountone = 0;
                        decimal discounttwo = 0;

                        string machinarycosttitle = "";
                        string materialcosttitle = "";
                        string maintenancecosttitle = "";
                        string extraonecosttitle = "";
                        string extratwocosttitle = "";
                        string discountonetitle = "";
                        string discounttwotitle = "";

                        bool Extradatacheck = false;
                        bool ExtraDataSTcheck = false;

                        bool STMachinary = false;
                        bool STMaterial = false;
                        bool STMaintenance = false;
                        bool STExtraone = false;
                        bool STExtratwo = false;

                        bool SCMachinary = false;
                        bool SCMaterial = false;
                        bool SCMaintenance = false;
                        bool SCExtraone = false;
                        bool SCExtratwo = false;

                        bool STDiscountone = false;
                        bool STDiscounttwo = false;

                        string strExtradatacheck = "";
                        string strExtrastcheck = "";

                        string strSTMachinary = "";
                        string strSTMaterial = "";
                        string strSTMaintenance = "";
                        string strSTExtraone = "";
                        string strSTExtratwo = "";

                        string strSCMachinary = "";
                        string strSCMaterial = "";
                        string strSCMaintenance = "";
                        string strSCExtraone = "";
                        string strSCExtratwo = "";

                        string strSTDiscountone = "";
                        string strSTDiscounttwo = "";

                        decimal staxamtonservicecharge = 0;
                        decimal RelChrgAmt = 0;
                        decimal PFAmt = 0;
                        decimal ESIAmt = 0;
                        decimal BpfPer = 0;
                        decimal BesiPer = 0;
                        string SignedQRCode = "";
                        string IRN = "";
                        string Status = "";
                        decimal Roundoffamt = 0;
                        string AckNo = "";
                        string AckDt = "";
                        string billdate = "";


                        #endregion



                        if (DtBilling.Rows.Count > 0)
                        {
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["IRN"].ToString()) == false)
                            {
                                IRN = DtBilling.Rows[0]["IRN"].ToString();
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["AckNo"].ToString()) == false)
                            {
                                AckNo = DtBilling.Rows[0]["AckNo"].ToString();
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Ackgdt"].ToString()) == false)
                            {
                                AckDt = DtBilling.Rows[0]["Ackgdt"].ToString();
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["QRCode"].ToString()) == false)
                            {
                                SignedQRCode = DtBilling.Rows[0]["QRCode"].ToString();
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Status"].ToString()) == false)
                            {
                                Status = DtBilling.Rows[0]["Status"].ToString();
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RoundOffAmt"].ToString()) == false)
                            {
                                Roundoffamt = decimal.Parse(DtBilling.Rows[0]["RoundOffAmt"].ToString());
                            }

                            ExtraRemarks = DtBilling.Rows[0]["Remarks"].ToString();
                            BillNo = DtBilling.Rows[0]["billno"].ToString();
                            DisplayBillNo = DtBilling.Rows[0]["DisplayBillNo"].ToString();
                            billdate = DtBilling.Rows[0]["Billdate"].ToString();

                            OurGSTIN = DtBilling.Rows[0]["OURGSTNo"].ToString();
                            StateCode = DtBilling.Rows[0]["BillToStateCode"].ToString();
                            GSTIN = DtBilling.Rows[0]["BillToGSTNo"].ToString();
                            State = DtBilling.Rows[0]["BillToState"].ToString();
                            ShipToStateCode = DtBilling.Rows[0]["ShipToStateCode"].ToString();
                            ShipToGSTIN = DtBilling.Rows[0]["ShipToGSTNo"].ToString();
                            ShipToState = DtBilling.Rows[0]["ShipToState"].ToString();

                            if (ddlBillType.SelectedIndex == 0)
                            {
                                DueDate = Convert.ToDateTime(DtBilling.Rows[0]["duedt"].ToString());
                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["ServiceTax75"].ToString()) == false)
                                {
                                    ServiceTax75 = decimal.Parse(DtBilling.Rows[0]["ServiceTax75"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["ServiceTax25"].ToString()) == false)
                                {
                                    ServiceTax25 = decimal.Parse(DtBilling.Rows[0]["ServiceTax25"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["TotalServiceChargeAmt"].ToString()) == false)
                                {
                                    servicecharge = decimal.Parse(DtBilling.Rows[0]["TotalServiceChargeAmt"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["RelChrgAmt"].ToString()) == false)
                                {
                                    RelChrgAmt = decimal.Parse(DtBilling.Rows[0]["RelChrgAmt"].ToString());
                                }

                                if (string.IsNullOrEmpty(DtBilling.Rows[0]["Bpfamt"].ToString()) == false)
                                {
                                    PFAmt = decimal.Parse(DtBilling.Rows[0]["Bpfamt"].ToString());
                                }


                                if (string.IsNullOrEmpty(DtBilling.Rows[0]["Besiamt"].ToString()) == false)
                                {
                                    ESIAmt = decimal.Parse(DtBilling.Rows[0]["Besiamt"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["BpfPer"].ToString()) == false)
                                {
                                    BpfPer = decimal.Parse(DtBilling.Rows[0]["BpfPer"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["BesiPer"].ToString()) == false)
                                {
                                    BesiPer = decimal.Parse(DtBilling.Rows[0]["BesiPer"].ToString());
                                }

                            }

                            else
                            {
                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["ServiceChrg"].ToString()) == false)
                                {
                                    servicecharge = decimal.Parse(DtBilling.Rows[0]["ServiceChrg"].ToString());
                                }

                                if (String.IsNullOrEmpty(DtBilling.Rows[0]["ServiceChrgPer"].ToString()) == false)
                                {
                                    ServiceCharge = DtBilling.Rows[0]["ServiceChrgPer"].ToString();
                                }
                            }



                            #region Begin New code for values taken from database as on 11/03/2014 by venkat

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["dutiestotalamount"].ToString()) == false)
                            {
                                totalamount = decimal.Parse(DtBilling.Rows[0]["dutiestotalamount"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["TotalbeforeTax"].ToString()) == false)
                            {
                                TotalbeforeTax = decimal.Parse(DtBilling.Rows[0]["TotalbeforeTax"].ToString());
                            }




                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["ServiceTax"].ToString()) == false)
                            {
                                servicetax = decimal.Parse(DtBilling.Rows[0]["ServiceTax"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SBCessAmt"].ToString()) == false)
                            {
                                sbcess = decimal.Parse(DtBilling.Rows[0]["SBCessAmt"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["KKCessAmt"].ToString()) == false)
                            {
                                kkcess = decimal.Parse(DtBilling.Rows[0]["KKCessAmt"].ToString());
                            }

                            #region for GST as on 17-6-2017 by swathi

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["CGSTAmt"].ToString()) == false)
                            {
                                CGST = decimal.Parse(DtBilling.Rows[0]["CGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SGSTAmt"].ToString()) == false)
                            {
                                SGST = decimal.Parse(DtBilling.Rows[0]["SGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["IGSTAmt"].ToString()) == false)
                            {
                                IGST = decimal.Parse(DtBilling.Rows[0]["IGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Cess1Amt"].ToString()) == false)
                            {
                                Cess1 = decimal.Parse(DtBilling.Rows[0]["Cess1Amt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Cess2Amt"].ToString()) == false)
                            {
                                Cess2 = decimal.Parse(DtBilling.Rows[0]["Cess2Amt"].ToString());
                            }


                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["CGSTPrc"].ToString()) == false)
                            {
                                CGSTPrc = decimal.Parse(DtBilling.Rows[0]["CGSTPrc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SGSTPrc"].ToString()) == false)
                            {
                                SGSTPrc = decimal.Parse(DtBilling.Rows[0]["SGSTPrc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["IGSTPrc"].ToString()) == false)
                            {
                                IGSTPrc = decimal.Parse(DtBilling.Rows[0]["IGSTPrc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Cess1Prc"].ToString()) == false)
                            {
                                Cess1Prc = decimal.Parse(DtBilling.Rows[0]["Cess1Prc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Cess2Prc"].ToString()) == false)
                            {
                                Cess2Prc = decimal.Parse(DtBilling.Rows[0]["Cess2Prc"].ToString());
                            }


                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMCGSTAmt"].ToString()) == false)
                            {
                                RCMCGST = decimal.Parse(DtBilling.Rows[0]["RCMCGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMSGSTAmt"].ToString()) == false)
                            {
                                RCMSGST = decimal.Parse(DtBilling.Rows[0]["RCMSGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMIGSTAmt"].ToString()) == false)
                            {
                                RCMIGST = decimal.Parse(DtBilling.Rows[0]["RCMIGSTAmt"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMCGSTPrc"].ToString()) == false)
                            {
                                RCMCGSTPrc = decimal.Parse(DtBilling.Rows[0]["RCMCGSTPrc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMSGSTPrc"].ToString()) == false)
                            {
                                RCMSGSTPrc = decimal.Parse(DtBilling.Rows[0]["RCMSGSTPrc"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["RCMIGSTPrc"].ToString()) == false)
                            {
                                RCMIGSTPrc = decimal.Parse(DtBilling.Rows[0]["RCMIGSTPrc"].ToString());
                            }


                            #endregion for GST as on 17-6-2017 by swathi

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["CESS"].ToString()) == false)
                            {
                                cess = decimal.Parse(DtBilling.Rows[0]["CESS"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SHECess"].ToString()) == false)
                            {
                                shecess = decimal.Parse(DtBilling.Rows[0]["SHECess"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["GrandTotal"].ToString()) == false)
                            {
                                Grandtotal = decimal.Parse(DtBilling.Rows[0]["GrandTotal"].ToString());
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["MachinaryCost"].ToString()) == false)
                            {
                                machinarycost = decimal.Parse(DtBilling.Rows[0]["MachinaryCost"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["MaterialCost"].ToString()) == false)
                            {
                                materialcost = decimal.Parse(DtBilling.Rows[0]["MaterialCost"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["ElectricalChrg"].ToString()) == false)
                            {
                                maintenancecost = decimal.Parse(DtBilling.Rows[0]["ElectricalChrg"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["ExtraAmtone"].ToString()) == false)
                            {
                                extraonecost = decimal.Parse(DtBilling.Rows[0]["ExtraAmtone"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["ExtraAmtTwo"].ToString()) == false)
                            {
                                extratwocost = decimal.Parse(DtBilling.Rows[0]["ExtraAmtTwo"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Discount"].ToString()) == false)
                            {
                                discountone = decimal.Parse(DtBilling.Rows[0]["Discount"].ToString());
                            }
                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Discounttwo"].ToString()) == false)
                            {
                                discounttwo = decimal.Parse(DtBilling.Rows[0]["Discounttwo"].ToString());
                            }

                            machinarycosttitle = DtBilling.Rows[0]["Machinarycosttitle"].ToString();
                            materialcosttitle = DtBilling.Rows[0]["Materialcosttitle"].ToString();
                            maintenancecosttitle = DtBilling.Rows[0]["Maintanancecosttitle"].ToString();
                            extraonecosttitle = DtBilling.Rows[0]["Extraonetitle"].ToString();
                            extratwocosttitle = DtBilling.Rows[0]["Extratwotitle"].ToString();
                            discountonetitle = DtBilling.Rows[0]["Discountonetitle"].ToString();
                            discounttwotitle = DtBilling.Rows[0]["Discounttwotitle"].ToString();

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Extradatacheck"].ToString()) == false)
                            {
                                strExtradatacheck = DtBilling.Rows[0]["Extradatacheck"].ToString();
                                if (strExtradatacheck == "True")
                                {
                                    Extradatacheck = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["ExtraDataSTcheck"].ToString()) == false)
                            {
                                strExtrastcheck = DtBilling.Rows[0]["ExtraDataSTcheck"].ToString();
                                if (strExtrastcheck == "True")
                                {
                                    ExtraDataSTcheck = true;
                                }
                            }



                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STMachinary"].ToString()) == false)
                            {
                                strSTMachinary = DtBilling.Rows[0]["STMachinary"].ToString();
                                if (strSTMachinary == "True")
                                {
                                    STMachinary = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STMaterial"].ToString()) == false)
                            {
                                strSTMaterial = DtBilling.Rows[0]["STMaterial"].ToString();
                                if (strSTMaterial == "True")
                                {
                                    STMaterial = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STMaintenance"].ToString()) == false)
                            {
                                strSTMaintenance = DtBilling.Rows[0]["STMaintenance"].ToString();
                                if (strSTMaintenance == "True")
                                {
                                    STMaintenance = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STExtraone"].ToString()) == false)
                            {
                                strSTExtraone = DtBilling.Rows[0]["STExtraone"].ToString();
                                if (strSTExtraone == "True")
                                {
                                    STExtraone = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STExtratwo"].ToString()) == false)
                            {
                                strSTExtratwo = DtBilling.Rows[0]["STExtratwo"].ToString();
                                if (strSTExtratwo == "True")
                                {
                                    STExtratwo = true;
                                }
                            }


                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SCMachinary"].ToString()) == false)
                            {
                                strSCMachinary = DtBilling.Rows[0]["SCMachinary"].ToString();
                                if (strSCMachinary == "True")
                                {
                                    SCMachinary = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SCMaterial"].ToString()) == false)
                            {
                                strSCMaterial = DtBilling.Rows[0]["SCMaterial"].ToString();
                                if (strSCMaterial == "True")
                                {
                                    SCMaterial = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SCMaintenance"].ToString()) == false)
                            {
                                strSCMaintenance = DtBilling.Rows[0]["SCMaintenance"].ToString();
                                if (strSCMaintenance == "True")
                                {
                                    SCMaintenance = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SCExtraone"].ToString()) == false)
                            {
                                strSCExtraone = DtBilling.Rows[0]["SCExtraone"].ToString();
                                if (strSCExtraone == "True")
                                {
                                    SCExtraone = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["SCExtratwo"].ToString()) == false)
                            {
                                strSCExtratwo = DtBilling.Rows[0]["SCExtratwo"].ToString();
                                if (strSCExtratwo == "True")
                                {
                                    SCExtratwo = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STDiscountone"].ToString()) == false)
                            {
                                strSTDiscountone = DtBilling.Rows[0]["STDiscountone"].ToString();
                                if (strSTDiscountone == "True")
                                {
                                    STDiscountone = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STDiscounttwo"].ToString()) == false)
                            {
                                strSTDiscounttwo = DtBilling.Rows[0]["STDiscounttwo"].ToString();
                                if (strSTDiscounttwo == "True")
                                {
                                    STDiscounttwo = true;
                                }
                            }


                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STDiscountone"].ToString()) == false)
                            {
                                strSTDiscountone = DtBilling.Rows[0]["STDiscountone"].ToString();
                                if (strSTDiscountone == "True")
                                {
                                    STDiscountone = true;
                                }
                            }

                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["STDiscounttwo"].ToString()) == false)
                            {
                                strSTDiscounttwo = DtBilling.Rows[0]["STDiscounttwo"].ToString();
                                if (strSTDiscounttwo == "True")
                                {
                                    STDiscounttwo = true;
                                }
                            }




                            if (String.IsNullOrEmpty(DtBilling.Rows[0]["Staxonservicecharge"].ToString()) == false)
                            {
                                staxamtonservicecharge = decimal.Parse(DtBilling.Rows[0]["Staxonservicecharge"].ToString());
                            }

                            #endregion
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Generate The Bill Once Again');", true);
                            return;
                        }
                        string Year = DateTime.Now.Year.ToString();
                        #endregion

                        document.AddTitle(companyName);
                        document.AddAuthor("DIYOS");
                        document.AddSubject("Invoice");
                        document.AddKeywords("Keyword1, keyword2, …");
                        string imagepath = Server.MapPath("~/assets/" + CmpIDPrefix + "Cmplogo.png");
                        string Signimagepath = Server.MapPath("~/assets/" + CmpIDPrefix + "Sign.png");
                        string HeaderImagePath = Server.MapPath("~/assets/Headerlogo.png");
                        string FooterImagePath = Server.MapPath("~/assets/Footerlogo.png");

                        PdfPTable tablelogo = new PdfPTable(2);
                        tablelogo.TotalWidth = 500f;
                        tablelogo.LockedWidth = true;
                        float[] widtlogo = new float[] { 0.4f, 2f };
                        tablelogo.SetWidths(widtlogo);

                        bool letterhead = false;

                        if (letterhead == true)
                        {
                            PdfPCell CCompName = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 18, Font.BOLD, BaseColor.BLACK)));
                            CCompName.HorizontalAlignment = 1;
                            CCompName.Border = 0;
                            CCompName.Colspan = 2;
                            // CCompName.PaddingTop =50;
                            tablelogo.AddCell(CCompName);

                            PdfPCell CCompAddress = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 11, Font.BOLD, BaseColor.BLACK)));
                            CCompAddress.HorizontalAlignment = 1;
                            CCompAddress.Border = 0;
                            CCompAddress.Colspan = 2;
                            // space between lines
                            CCompAddress.SetLeading(0f, 1.3f);
                            tablelogo.AddCell(CCompAddress);

                            PdfPCell cellline = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 12, Font.NORMAL, BaseColor.BLACK)));
                            cellline.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            cellline.Border = 0;
                            cellline.Colspan = 2;
                            tablelogo.AddCell(cellline);
                            //For Space


                        }
                        else
                        {
                            if (File.Exists(imagepath))
                            {
                                iTextSharp.text.Image gif2 = iTextSharp.text.Image.GetInstance(imagepath);
                                gif2.Alignment = (iTextSharp.text.Image.ALIGN_LEFT | iTextSharp.text.Image.UNDERLYING);
                                gif2.ScalePercent(40f);//55
                                gif2.SetAbsolutePosition(50f, 765f); //745
                                document.Add(gif2);
                            }

                            //tablelogo.AddCell(celll);


                            var FontColour = new BaseColor(178, 34, 34);
                            Font FontStyle1 = FontFactory.GetFont("Belwe-Bold", BaseFont.CP1252, BaseFont.EMBEDDED, 30, Font.NORMAL, FontColour);

                            //if (CmpIDPrefix == "STD")
                            {
                                PdfPCell CCompName1 = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 20, Font.BOLD, BaseColor.BLACK)));
                                CCompName1.HorizontalAlignment = 0;
                                CCompName1.Colspan = 2;
                                CCompName1.PaddingLeft = 120f;
                                CCompName1.PaddingTop = 30f;
                                CCompName1.Border = 0;
                                tablelogo.AddCell(CCompName1);

                                PdfPCell CCompName = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 10, Font.NORMAL, BaseColor.BLACK)));
                                CCompName.HorizontalAlignment = 0;
                                CCompName.Colspan = 2;
                                CCompName.Border = 0;
                                //CCompName.PaddingTop = 5f;
                                CCompName.PaddingLeft = 120;
                                CCompName.SetLeading(0, 1.2f);
                                tablelogo.AddCell(CCompName);
                            }

                            if (emailid.Length > 0)
                            {
                                PdfPCell CCompName2 = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 10, Font.NORMAL, BaseColor.BLACK)));
                                CCompName2.HorizontalAlignment = 0;
                                CCompName2.Colspan = 2;
                                CCompName2.Border = 0;
                                //CCompName2.PaddingTop = 4f;
                                CCompName2.PaddingLeft = 120;
                                tablelogo.AddCell(CCompName2);
                            }
                            if (phoneno.Length > 0)
                            {
                                PdfPCell CCompName2 = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, 10, Font.NORMAL, BaseColor.BLACK)));
                                CCompName2.HorizontalAlignment = 0;
                                CCompName2.Colspan = 2;
                                CCompName2.Border = 0;
                                CCompName2.PaddingBottom = 5;
                                CCompName2.PaddingLeft = 120;
                                tablelogo.AddCell(CCompName2);
                            }

                            string CopyName = "";

                            var CelGSTaddr = new Paragraph();
                            CelGSTaddr.Add(new Chunk(CopyName, FontFactory.GetFont(FontStyle, 11 - 1, Font.BOLD, BaseColor.BLACK)));
                            CelGSTaddr.SetLeading(0, 1f);
                            PdfPCell CellGstaddress = new PdfPCell();
                            CellGstaddress.AddElement(CelGSTaddr);
                            CellGstaddress.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellGstaddress.Colspan = 2;
                            CellGstaddress.BorderWidthTop = 0;
                            CellGstaddress.BorderWidthBottom = 0;
                            CellGstaddress.BorderWidthLeft = 0;
                            CellGstaddress.BorderWidthRight = 0;
                            CellGstaddress.PaddingLeft = 430;
                            tablelogo.AddCell(CellGstaddress);

                            document.Add(tablelogo);
                        }

                        PdfPTable address = new PdfPTable(8);
                        address.TotalWidth = 500f;
                        address.LockedWidth = true;
                        float[] addreslogo = new float[] { 2f, 2f, 2f, 2f, 2f, 2f, 2f, 2f };
                        address.SetWidths(addreslogo);




                        if (letterhead == true)
                        {
                            string imagepath11 = "";
                            imagepath11 = Server.MapPath("~/assets/Watermarklogo.png");
                            if (File.Exists(imagepath11))
                                if (File.Exists(imagepath11))
                                {
                                    iTextSharp.text.Image gif21 = iTextSharp.text.Image.GetInstance(imagepath11);
                                    gif21.Alignment = (iTextSharp.text.Image.ALIGN_MIDDLE | iTextSharp.text.Image.UNDERLYING);
                                    gif21.ScalePercent(20f);
                                    gif21.SetAbsolutePosition(225f, 420f);
                                    document.Add(gif21);
                                }
                        }


                        if (SignedQRCode.Length > 0)
                        {
                            QRCodeGenerator qrGenerator = new QRCodeGenerator();
                            QRCodeData qrCodeData = qrGenerator.CreateQrCode(SignedQRCode, QRCodeGenerator.ECCLevel.Q);
                            QRCode qrCode = new QRCode(qrCodeData);
                            System.Drawing.Bitmap qrCodeImage = qrCode.GetGraphic(20);

                            iTextSharp.text.Image qrcodeimg = iTextSharp.text.Image.GetInstance(qrCodeImage, System.Drawing.Imaging.ImageFormat.Bmp);
                            qrcodeimg.ScalePercent(2.5f);
                            qrcodeimg.SetAbsolutePosition(460f, 660f);
                            document.Add(qrcodeimg);
                        }

                        int Fontsize = 22;

                        PdfPCell Celemail = new PdfPCell(new Paragraph("TAX INVOICE", FontFactory.GetFont(FontStyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
                        Celemail.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                        Celemail.Colspan = 8;
                        Celemail.PaddingBottom = 10;
                        Celemail.Border = 0;
                        //Celemail.BorderColor = BaseColor.BLACK;
                        address.AddCell(Celemail);

                        if (IRN.Length > 0)
                        {

                            PdfPCell companyn = new PdfPCell(new Paragraph("IRN ", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 1;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph(" : " + IRN, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 7;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph("Ack No ", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 1;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph(" : " + AckNo, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 7;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph("Ack Date ", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 1;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph(" : " + AckDt, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 7;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            address.AddCell(companyn);

                            companyn = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 8;                                 //clientaddrhno.Colspan = 0;
                            companyn.Border = 0;
                            companyn.MinimumHeight = 20;
                            address.AddCell(companyn);

                        }



                        PdfPTable tempTable1 = new PdfPTable(4);
                        tempTable1.TotalWidth = 250f;
                        tempTable1.LockedWidth = true;
                        float[] tempWidth1 = new float[] { 2f, 2f, 2f, 2f };
                        tempTable1.SetWidths(tempWidth1);




                        string addressData = "";

                        addressData = dtclientaddress.Rows[0]["ClientAddrHno"].ToString();



                        PdfPCell clientaddrhno1 = new PdfPCell(new Paragraph("Client Name & Address", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        clientaddrhno1.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        clientaddrhno1.Colspan = 4;                                 //clientaddrhno.Colspan = 0;
                        clientaddrhno1.BorderWidthBottom = 0;
                        clientaddrhno1.BorderWidthTop = .2f;
                        clientaddrhno1.BorderWidthLeft = .2f;
                        clientaddrhno1.BorderWidthRight = 0.2f;
                        clientaddrhno1.BorderColor = BaseColor.BLACK;

                        if (addressData.Trim().Length > 0)
                        {

                            PdfPCell clientaddrhno = new PdfPCell(new Paragraph(addressData, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            clientaddrhno.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clientaddrhno.Colspan = 4;                                 //clientaddrhno.Colspan = 0;
                            clientaddrhno.BorderWidthBottom = 0;
                            clientaddrhno.BorderWidthTop = .2f;
                            clientaddrhno.BorderWidthLeft = .2f;
                            clientaddrhno.BorderWidthRight = 0.2f;
                            clientaddrhno.BorderColor = BaseColor.BLACK;
                            tempTable1.AddCell(clientaddrhno);
                        }
                        addressData = dtclientaddress.Rows[0]["ClientAddrStreet"].ToString();
                        if (addressData.Trim().Length > 0)
                        {
                            PdfPCell clientstreet = new PdfPCell(new Paragraph(addressData, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            clientstreet.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clientstreet.BorderWidthBottom = 0;
                            clientstreet.BorderWidthTop = 0;
                            clientstreet.Colspan = 4;
                            clientstreet.BorderWidthLeft = .2f;
                            clientstreet.BorderWidthRight = 0.2f;
                            clientstreet.BorderColor = BaseColor.BLACK;
                            //clientstreet.PaddingLeft = 20;
                            tempTable1.AddCell(clientstreet);
                        }


                        addressData = dtclientaddress.Rows[0]["ClientAddrArea"].ToString();
                        if (addressData.Trim().Length > 0)
                        {
                            PdfPCell clientstreet = new PdfPCell(new Paragraph(addressData, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            clientstreet.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clientstreet.BorderWidthBottom = 0;
                            clientstreet.BorderWidthTop = 0;
                            clientstreet.Colspan = 4;
                            clientstreet.BorderColor = BaseColor.BLACK;
                            clientstreet.BorderWidthLeft = .2f;
                            clientstreet.BorderWidthRight = 0.2f;
                            // clientstreet.PaddingLeft = 20;
                            tempTable1.AddCell(clientstreet);
                        }




                        var ClientAddrColony = dtclientaddress.Rows[0]["ClientAddrColony"].ToString();
                        var ClientAddrcity = dtclientaddress.Rows[0]["ClientAddrcity"].ToString();
                        var ClientAddrstate = dtclientaddress.Rows[0]["ClientAddrstate"].ToString();
                        var ClientAddrpin = dtclientaddress.Rows[0]["ClientAddrpin"].ToString();
                        addressData = (ClientAddrColony + " " + ClientAddrcity + " " + ClientAddrstate + " " + ClientAddrpin);
                        if (addressData.Trim().Length > 0)
                        {
                            PdfPCell clietnpina = new PdfPCell(new Paragraph(addressData, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            clietnpina.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clietnpina.Colspan = 4;
                            clietnpina.BorderWidthBottom = 0;
                            clietnpina.BorderWidthTop = 0;
                            clietnpina.BorderWidthLeft = .2f;
                            clietnpina.BorderWidthRight = 0.2f;
                            clietnpina.BorderColor = BaseColor.BLACK;
                            //  clietnpin.PaddingLeft = 20;
                            tempTable1.AddCell(clietnpina);
                        }

                        if (Bdt.Rows.Count > 0)
                        {
                            if (StateCode == "1" || StateCode == "2" || StateCode == "3" || StateCode == "4" || StateCode == "5" || StateCode == "6" || StateCode == "7" || StateCode == "8" || StateCode == "7")
                            {
                                StateCode = "0" + StateCode;
                            }
                            if (State.Length > 0)
                            {
                                PdfPCell clietnpinq = new PdfPCell(new Paragraph("State", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                clietnpinq.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinq.Colspan = 1;
                                clietnpinq.BorderWidthBottom = 0;
                                clietnpinq.BorderWidthTop = 0;
                                clietnpinq.BorderWidthLeft = .2f;
                                clietnpinq.BorderWidthRight = 0;
                                clietnpinq.BorderColor = BaseColor.BLACK;
                                //  clietnpin.PaddingLeft = 20;
                                tempTable1.AddCell(clietnpinq);

                                clietnpinq = new PdfPCell(new Paragraph(" : " + State, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                clietnpinq.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinq.Colspan = 1;
                                clietnpinq.BorderWidthBottom = 0;
                                clietnpinq.BorderWidthTop = 0;
                                clietnpinq.BorderWidthLeft = 0;
                                clietnpinq.BorderWidthRight = 0;
                                clietnpinq.BorderColor = BaseColor.BLACK;
                                //  clietnpin.PaddingLeft = 20;
                                tempTable1.AddCell(clietnpinq);
                            }
                            if (StateCode.Length > 0)
                            {
                                PdfPCell clietnpinzc = new PdfPCell(new Paragraph("State Code : " + StateCode, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                clietnpinzc.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinzc.Colspan = 2;
                                clietnpinzc.BorderWidthBottom = 0;
                                clietnpinzc.BorderWidthTop = 0;
                                clietnpinzc.BorderWidthLeft = 0;
                                clietnpinzc.BorderWidthRight = 0.2f;
                                clietnpinzc.BorderColor = BaseColor.BLACK;
                                //  clietnpinzc.PaddingLeft = 20;
                                tempTable1.AddCell(clietnpinzc);
                            }


                        }

                        PdfPCell clietnpinz = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        clietnpinz.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        clietnpinz.Colspan = 4;
                        clietnpinz.BorderWidthBottom = 0;
                        clietnpinz.BorderWidthTop = 0;
                        clietnpinz.BorderWidthLeft = 0.2f;
                        clietnpinz.BorderWidthRight = 0.2f;
                        clietnpinz.BorderColor = BaseColor.BLACK;
                        clietnpinz.FixedHeight = 20;
                        tempTable1.AddCell(clietnpinz);

                        if (GSTIN.Length > 0)
                        {
                            PdfPCell clietnpinw = new PdfPCell(new Paragraph("GSTIN ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            clietnpinw.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clietnpinw.Colspan = 1;
                            clietnpinw.Border = 0;
                            clietnpinw.PaddingTop = 4f;
                            clietnpinw.BorderWidthBottom = 0;
                            clietnpinw.BorderWidthTop = 0;
                            clietnpinw.BorderWidthLeft = .2f;
                            clietnpinw.BorderWidthRight = 0;
                            //clietnpin.BorderColor = BaseColor.BLACK;
                            // clietnpin.PaddingLeft = 120;
                            tempTable1.AddCell(clietnpinw);

                            clietnpinw = new PdfPCell(new Paragraph(" : " + GSTIN, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            clietnpinw.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clietnpinw.Colspan = 3;
                            clietnpinw.BorderWidthBottom = 0;
                            clietnpinw.BorderWidthTop = 0;
                            clietnpinw.BorderWidthLeft = 0;
                            clietnpinw.BorderWidthRight = 0.2f;
                            clietnpinw.BorderColor = BaseColor.BLACK;
                            //  clietnpin.PaddingLeft = 20;
                            tempTable1.AddCell(clietnpinw);

                        }


                        PdfPCell clietnpin = new PdfPCell(new Paragraph("Bill No ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        clietnpin.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        clietnpin.Colspan = 1;
                        clietnpin.Border = 0;
                        clietnpin.PaddingTop = 4f;
                        clietnpin.BorderWidthBottom = 0;
                        clietnpin.BorderWidthTop = .2f;
                        clietnpin.BorderWidthLeft = .2f;
                        clietnpin.BorderWidthRight = 0;
                        //clietnpin.BorderColor = BaseColor.BLACK;
                        // clietnpin.PaddingLeft = 120;
                        tempTable1.AddCell(clietnpin);

                        clietnpin = new PdfPCell(new Paragraph(" : " + BillNo, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        clietnpin.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        clietnpin.Colspan = 3;
                        clietnpin.BorderWidthBottom = 0;
                        clietnpin.BorderWidthTop = .2f;
                        clietnpin.BorderWidthLeft = 0;
                        clietnpin.BorderWidthRight = 0.2f;
                        clietnpin.BorderColor = BaseColor.BLACK;
                        //  clietnpin.PaddingLeft = 20;
                        tempTable1.AddCell(clietnpin);





                        #region copy
                        PdfPCell childTable1 = new PdfPCell(tempTable1);
                        childTable1.Border = 0;
                        childTable1.Colspan = 4;
                        // childTable1.FixedHeight = 100;
                        childTable1.HorizontalAlignment = 0;

                        address.AddCell(childTable1);

                        PdfPTable tempTable2 = new PdfPTable(4);
                        tempTable2.TotalWidth = 250f;
                        tempTable2.LockedWidth = true;
                        float[] tempWidth2 = new float[] { 2f, 2f, 2f, 2f };
                        tempTable2.SetWidths(tempWidth2);

                        if (IRN.Length > 0)
                        {
                            PdfPCell companyn = new PdfPCell(new Paragraph("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            companyn.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            companyn.Colspan = 4;                                 //clientaddrhno.Colspan = 0;
                            companyn.BorderWidthBottom = 0;
                            companyn.BorderWidthTop = 0;
                            companyn.BorderWidthLeft = 0f;
                            companyn.BorderWidthRight = 0.2f;
                            companyn.MinimumHeight = 100;
                            tempTable1.AddCell(companyn);
                        }


                        PdfPCell custDet1 = new PdfPCell();
                        Paragraph p1 = new Paragraph();
                        p1.Add(new Phrase("WO No :   " + Pono, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        p1.Add(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        custDet1.AddElement(p1);
                        custDet1.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        custDet1.BorderWidthBottom = .2f;
                        custDet1.BorderWidthTop = 0.2f;
                        //cell13.FixedHeight = 35;
                        custDet1.Colspan = 4;
                        custDet1.BorderWidthLeft = 0f;
                        custDet1.BorderWidthRight = .2f;
                        custDet1.PaddingTop = -5;
                        custDet1.BorderColor = BaseColor.BLACK;
                        tempTable2.AddCell(custDet1);


                        PdfPCell custDet2 = new PdfPCell();
                        Paragraph p2 = new Paragraph();
                        p2.Add(new Phrase("Dated  :  " + PoDate, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        custDet2.AddElement(p2);
                        custDet2.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        custDet2.BorderWidthBottom = .2f;
                        custDet2.BorderWidthTop = 0.2f;
                        //cell13.FixedHeight = 35;
                        custDet2.Colspan = 4;
                        custDet2.BorderWidthLeft = 0f;
                        custDet2.BorderWidthRight = .2f;
                        custDet2.PaddingTop = -5;
                        custDet2.BorderColor = BaseColor.BLACK;
                        tempTable2.AddCell(custDet2);


                        string ToaddressData = "";

                        ToaddressData = dtclientaddress.Rows[0]["ShipToLegalName"].ToString();
                        string ToaddressData0 = dtclientaddress.Rows[0]["ShipToAddr1"].ToString();

                        string ToaddressData1 = dtclientaddress.Rows[0]["ShipToAddr2"].ToString();
                        string ToaddressData2 = dtclientaddress.Rows[0]["ShipToLocation"].ToString();
                        string ToaddressData3 = dtclientaddress.Rows[0]["ShipToPIN"].ToString();




                        PdfPCell custDet3 = new PdfPCell();
                        Paragraph p3 = new Paragraph();
                        p3.Add(new Phrase("Project " + " " + ToaddressData + "\n", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        p3.Add(new Phrase(ToaddressData0 + "\n" + ToaddressData1 + "\n" + ToaddressData2 + "" + ToaddressData3, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        custDet3.AddElement(p3);
                        custDet3.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        custDet3.BorderWidthBottom = 0;
                        custDet3.BorderWidthTop = 0;
                        //cell13.FixedHeight = 35;
                        custDet3.Colspan = 4;
                        custDet3.BorderWidthLeft = 0f;
                        custDet3.BorderWidthRight = .2f;
                        custDet3.PaddingTop = -5;
                        custDet3.MinimumHeight = 20;
                        custDet3.BorderColor = BaseColor.BLACK;
                        tempTable2.AddCell(custDet3);

                        if (Bdt.Rows.Count > 0)
                        {
                            if (StateCode == "1" || StateCode == "2" || StateCode == "3" || StateCode == "4" || StateCode == "5" || StateCode == "6" || StateCode == "7" || StateCode == "8" || StateCode == "7")
                            {
                                StateCode = "0" + StateCode;
                            }
                            if (State.Length > 0)
                            {
                                PdfPCell clietnpinq = new PdfPCell(new Paragraph("State", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                clietnpinq.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinq.Colspan = 1;
                                clietnpinq.BorderWidthBottom = 0;
                                clietnpinq.BorderWidthTop = 0;
                                clietnpinq.BorderWidthLeft = .2f;
                                clietnpinq.BorderWidthRight = 0;
                                clietnpinq.BorderColor = BaseColor.BLACK;
                                //  clietnpin.PaddingLeft = 20;
                                tempTable2.AddCell(clietnpinq);

                                clietnpinq = new PdfPCell(new Paragraph(" : " + State, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                clietnpinq.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinq.Colspan = 1;
                                clietnpinq.BorderWidthBottom = 0;
                                clietnpinq.BorderWidthTop = 0;
                                clietnpinq.BorderWidthLeft = 0;
                                clietnpinq.BorderWidthRight = 0;
                                clietnpinq.BorderColor = BaseColor.BLACK;
                                //  clietnpin.PaddingLeft = 20;
                                tempTable2.AddCell(clietnpinq);
                            }
                            if (StateCode.Length > 0)
                            {
                                PdfPCell clietnpinzr = new PdfPCell(new Paragraph("State Code : " + StateCode, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                clietnpinzr.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                clietnpinzr.Colspan = 2;
                                clietnpinzr.BorderWidthBottom = 0;
                                clietnpinzr.BorderWidthTop = 0;
                                clietnpinzr.BorderWidthLeft = 0;
                                clietnpinzr.BorderWidthRight = 0.2f;
                                clietnpinzr.BorderColor = BaseColor.BLACK;
                                //  clietnpinzr.PaddingLeft = 20;
                                tempTable2.AddCell(clietnpinzr);
                            }


                        }

                        if (GSTIN.Length > 0)
                        {
                            PdfPCell clietnpinw = new PdfPCell(new Paragraph("GSTIN ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            clietnpinw.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clietnpinw.Colspan = 1;
                            clietnpinw.Border = 0;
                            clietnpinw.PaddingTop = 4f;
                            clietnpinw.BorderWidthBottom = 0;
                            clietnpinw.BorderWidthTop = 0;
                            clietnpinw.BorderWidthLeft = .2f;
                            clietnpinw.BorderWidthRight = 0;
                            //clietnpin.BorderColor = BaseColor.BLACK;
                            // clietnpin.PaddingLeft = 120;
                            tempTable2.AddCell(clietnpinw);

                            clietnpinw = new PdfPCell(new Paragraph(" : " + ShipToGSTIN, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            clietnpinw.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            clietnpinw.Colspan = 3;
                            clietnpinw.BorderWidthBottom = 0;
                            clietnpinw.BorderWidthTop = 0;
                            clietnpinw.BorderWidthLeft = 0;
                            clietnpinw.BorderWidthRight = 0.2f;
                            clietnpinw.BorderColor = BaseColor.BLACK;
                            //  clietnpin.PaddingLeft = 20;
                            tempTable2.AddCell(clietnpinw);

                        }


                        PdfPCell custDet5 = new PdfPCell();
                        Paragraph p5 = new Paragraph();
                        p5.Add(new Phrase("Date :   " + billdate, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        //p5.Add(new Phrase(POContent, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        custDet5.AddElement(p5);
                        custDet5.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        custDet5.BorderWidthBottom = .2f;
                        custDet5.BorderWidthTop = .2f;
                        //cell13.FixedHeight = 35;
                        custDet5.Colspan = 4;
                        custDet5.BorderWidthLeft = 0f;
                        custDet5.BorderWidthRight = .2f;
                        custDet5.PaddingTop = -5;
                        custDet5.BorderColor = BaseColor.BLACK;
                        tempTable2.AddCell(custDet5);


                        PdfPCell childTable2 = new PdfPCell(tempTable2);
                        childTable2.Border = 0;
                        childTable2.Colspan = 4;
                        childTable2.HorizontalAlignment = 0;
                        address.AddCell(childTable2);

                        document.Add(address);





                        #endregion




                        string BillQry = "";
                        DataTable dtbillQry;

                        if (ddlBillType.SelectedIndex == 0)
                        {
                            BillQry = "select ub.Designation as designid, d.design as designation ,PayRate,noofemps,basicda,ub.DutyHours from unitbillbreakup ub inner join designations d on d.DesignId = ub.Designation where monthnew between '" + Fromdate + "' and '"+Todate+"' and unitid='" + clientid + "'  and isnull(CalnType,'Add')='Add'";
                            dtbillQry = config.ExecuteAdaptorAsyncWithQueryParams(BillQry).Result;
                        }
                        else
                        {
                            BillQry = "select 0 as designid,designation,PayRate,noofemps,basicda,ub.DutyHours from Munitbillbreakup where MunitidBillno='" + BillNo + "' and isnull(CalnType,'Add')='Add'";
                            dtbillQry = config.ExecuteAdaptorAsyncWithQueryParams(BillQry).Result;
                        }



                        #region

                        int countGrid = dtbillQry.Rows.Count;

                        DataTable dtheadings = null;
                        var SPNameD = "GetInvHeadings";
                        Hashtable htheadings = new Hashtable();
                        htheadings.Add("@clientid", clientid);
                        // htheadings.Add("@LastDay", DtLastDay);
                        dtheadings = config.ExecuteAdaptorAsyncWithParams(SPNameD, htheadings).Result;

                        string InvDescription = "";
                        string InvNoOfEmps = "";
                        string InvNoofDuties = "";
                        string InvPayrate = "";
                        string InvAmount = "";
                        string InvSACCode = "";
                        string InvMonthDays = "";
                        string InvDescriptionVisible = "N";
                        string InvNoOfEmpsVisible = "N";
                        string InvNoofDutiesVisible = "N";
                        string InvPayrateVisible = "N";
                        string InvAmountVisible = "N";
                        string InvSACCodeVisible = "N";
                        string InvMonthDaysVisible = "N";
                        string HSNNo = "";

                        if (dtheadings.Rows.Count > 0)
                        {
                            InvDescription = dtheadings.Rows[0]["InvDescription"].ToString();
                            InvNoOfEmps = dtheadings.Rows[0]["InvNoOfEmps"].ToString();
                            InvNoofDuties = dtheadings.Rows[0]["InvNoofDuties"].ToString();
                            InvPayrate = dtheadings.Rows[0]["InvPayrate"].ToString();
                            InvAmount = dtheadings.Rows[0]["InvAmount"].ToString();
                            InvMonthDays = dtheadings.Rows[0]["InvMonthDays"].ToString();
                            InvSACCode = dtheadings.Rows[0]["InvSACCode"].ToString();
                            InvDescriptionVisible = dtheadings.Rows[0]["InvDescriptionVisible"].ToString();
                            InvNoOfEmpsVisible = dtheadings.Rows[0]["InvNoOfEmpsVisible"].ToString();
                            InvNoofDutiesVisible = dtheadings.Rows[0]["InvNoofDutiesVisible"].ToString();
                            InvPayrateVisible = dtheadings.Rows[0]["InvPayrateVisible"].ToString();
                            InvAmountVisible = dtheadings.Rows[0]["InvAmountVisible"].ToString();
                            InvSACCodeVisible = dtheadings.Rows[0]["InvSACCodeVisible"].ToString();
                            InvMonthDaysVisible = dtheadings.Rows[0]["InvMonthDaysVisible"].ToString();
                        }




                        int colCount = 1;

                        if (InvDescriptionVisible == "Y")
                        {
                            colCount += 1;
                        }

                        if (InvNoOfEmpsVisible == "Y")
                        {
                            colCount += 1;
                        }

                        if (InvNoofDutiesVisible == "Y")
                        {
                            colCount += 1;
                        }

                        if (InvPayrateVisible == "Y")
                        {
                            colCount += 1;
                        }

                        if (InvAmountVisible == "Y")
                        {
                            colCount += 1;
                        }





                        PdfPTable table = new PdfPTable(colCount);
                        table.TotalWidth = 500f;
                        if (dtbillQry.Rows.Count > 20)
                        {
                            table.HeaderRows = 1;
                        }
                        table.LockedWidth = true;
                        table.HorizontalAlignment = 1;




                        float[] colWidths = new float[] { };
                        if (colCount == 8)
                        {
                            colWidths = new float[] { 1f, 6f, 2f, 2f, 2f, 2.2f, 2f, 2.7f };
                        }
                        if (colCount == 7)
                        {
                            colWidths = new float[] { 1f, 6f, 2f, 2f, 2.2f, 2f, 2.7f };
                        }
                        if (colCount == 6)
                        {
                            colWidths = new float[] { 1f, 6f, 2f, 2.2f, 2f, 2.7f };
                        }

                        if (colCount == 5)
                        {
                            colWidths = new float[] { 1f, 6f, 2f, 2.2f, 2.7f };
                        }

                        if (colCount == 4)
                        {
                            colWidths = new float[] { 1f, 6f, 2.2f, 2.7f };
                        }

                        if (colCount == 3)
                        {
                            colWidths = new float[] { 1f, 6f, 2.7f };
                        }


                        table.SetWidths(colWidths);


                        cell = new PdfPCell(new Phrase("Description: Providing of security services at " + clientname + " for the Month of ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 1;
                        cell.BorderWidthBottom = 0f;
                        cell.BorderWidthLeft = .2f;
                        cell.BorderWidthTop = 0.2f;
                        cell.BorderWidthRight = .2f;
                        cell.Colspan = colCount;
                        cell.BorderColor = BaseColor.BLACK;
                        table.AddCell(cell);




                        string cellText;


                        cell = new PdfPCell(new Phrase("SL.No", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 1;
                        cell.BorderWidthBottom = 0.2f;
                        cell.BorderWidthLeft = .2f;
                        cell.BorderWidthTop = 0.2f;
                        cell.BorderWidthRight = 0f;
                        cell.Colspan = 1;
                        cell.BorderColor = BaseColor.BLACK;
                        table.AddCell(cell);

                        if (InvDescriptionVisible == "Y")
                        {
                            cell = new PdfPCell(new Phrase("Particulars", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.BorderWidthBottom = 0.2f;
                            cell.BorderWidthLeft = 0.2f;
                            cell.BorderWidthTop = 0.2f;
                            cell.BorderWidthRight = 0f;
                            //cell.Colspan = 1;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);
                        }


                        if (InvPayrateVisible == "Y")
                        {
                            cell = new PdfPCell(new Phrase("Rate ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.BorderWidthBottom = 0.2f;
                            cell.BorderWidthLeft = 0.2f;
                            cell.BorderWidthTop = 0.2f;
                            cell.BorderWidthRight = 0f;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);
                        }


                        if (InvNoofDutiesVisible == "Y")
                        {
                            cell = new PdfPCell(new Phrase("No of Duties", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.BorderWidthBottom = 0.2f;
                            cell.BorderWidthLeft = 0.2f;
                            cell.BorderWidthTop = 0.2f;
                            cell.BorderWidthRight = 0f;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);
                        }


                        if (InvNoOfEmpsVisible == "Y")
                        {
                            cell = new PdfPCell(new Phrase("Nos of Person", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.BorderWidthBottom = 0.2f;
                            cell.BorderWidthLeft = 0.2f;
                            cell.BorderWidthTop = 0.2f;
                            cell.BorderWidthRight = 0f;
                            //cell.Colspan = 1;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);
                        }



                        if (InvAmountVisible == "Y")
                        {
                            cell = new PdfPCell(new Phrase(InvAmount, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.BorderWidthBottom = 0.2f;
                            cell.BorderWidthLeft = 0.2f;
                            cell.BorderWidthTop = 0.2f;
                            cell.BorderWidthRight = .2f;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);
                        }

                        ////export rows from GridView to table
                        int GridLine = 1;

                        int sno = 1;

                        for (int j = 0; j < dtbillQry.Rows.Count; j++)
                        {

                            string designation = dtbillQry.Rows[j]["designation"].ToString();
                            string designid = dtbillQry.Rows[j]["designid"].ToString();
                            string qty = dtbillQry.Rows[j]["noofemps"].ToString();
                            decimal payrate = decimal.Parse(dtbillQry.Rows[j]["PayRate"].ToString());
                            decimal Amount = decimal.Parse(dtbillQry.Rows[j]["basicda"].ToString());
                            decimal dutyhours = decimal.Parse(dtbillQry.Rows[j]["DutyHours"].ToString());


                            cell = new PdfPCell(new Phrase(sno.ToString(), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.Colspan = 1;
                            cell.BorderWidthRight = 0f;
                            cell.BorderWidthLeft = .2f;
                            if (GridLine == countGrid)
                            {
                                cell.BorderWidthBottom = 0;
                            }
                            else
                            {
                                cell.BorderWidthBottom = 0f;
                            }
                            cell.BorderWidthTop = 0;

                            if (dtbillQry.Rows.Count >= 14)
                            {
                                cell.MinimumHeight = 18;
                            }
                            else
                            {
                                cell.MinimumHeight = 20;
                            }
                            cell.HorizontalAlignment = 1;
                            cell.BorderColor = BaseColor.BLACK;
                            table.AddCell(cell);


                            if (InvDescriptionVisible == "Y")
                            {



                                //create a new cell with column value
                                cell = new PdfPCell(new Phrase(designation, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                //cell.Border = 0;
                                if (GridLine == countGrid)
                                {
                                    cell.BorderWidthBottom = 0;
                                }
                                else
                                {
                                    cell.BorderWidthBottom = 0f;
                                }
                                cell.BorderWidthLeft = 0.2f;
                                cell.BorderWidthTop = 0;
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthRight = 0f;
                                cell.BorderColor = BaseColor.BLACK;
                                cell.Colspan = 1;
                                table.AddCell(cell);


                            }


                            if (InvPayrateVisible == "Y")
                            {
                                //create a new cell with column value
                                if (payrate == 0)
                                {
                                    cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    cell.HorizontalAlignment = 1;
                                    if (GridLine == countGrid)
                                    {
                                        cell.BorderWidthBottom = 0;
                                    }
                                    else
                                    {
                                        cell.BorderWidthBottom = 0f;
                                    }
                                    cell.BorderWidthLeft = .2f;
                                    cell.BorderWidthTop = 0;
                                    cell.BorderWidthRight = 0f;
                                    cell.HorizontalAlignment = 1;
                                    cell.BorderColor = BaseColor.BLACK;
                                    table.AddCell(cell);
                                }
                                else
                                {
                                    cell = new PdfPCell(new Phrase(payrate.ToString(), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    cell.HorizontalAlignment = 1;
                                    if (GridLine == countGrid)
                                    {
                                        cell.BorderWidthBottom = 0;
                                    }
                                    else
                                    {
                                        cell.BorderWidthBottom = 0f;
                                    }
                                    cell.BorderWidthLeft = .2f;
                                    cell.BorderWidthTop = 0;
                                    cell.HorizontalAlignment = 1;
                                    cell.BorderWidthRight = 0f;
                                    cell.BorderColor = BaseColor.BLACK;
                                    table.AddCell(cell);
                                }
                            }

                            if (InvNoofDutiesVisible == "Y")
                            {



                                cell = new PdfPCell(new Phrase(dutyhours.ToString(), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                if (GridLine == countGrid)
                                {
                                    cell.BorderWidthBottom = 0;
                                }
                                else
                                {
                                    cell.BorderWidthBottom = 0f;
                                }
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthRight = 0f;
                                cell.BorderColor = BaseColor.BLACK;
                                table.AddCell(cell);

                            }

                            if (InvNoOfEmpsVisible == "Y")
                            {

                                cell = new PdfPCell(new Phrase(qty, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                if (GridLine == countGrid)
                                {
                                    cell.BorderWidthBottom = 0;
                                }
                                else
                                {
                                    cell.BorderWidthBottom = 0f;
                                }
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0f;
                                cell.HorizontalAlignment = 1;
                                cell.BorderColor = BaseColor.BLACK;
                                table.AddCell(cell);

                            }

                            if (InvAmountVisible == "Y")
                            {

                                if (Amount == 0)
                                {
                                    cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    cell.HorizontalAlignment = 2;
                                    //cell.Border = 0;
                                    if (GridLine == countGrid)
                                    {
                                        cell.BorderWidthBottom = 0;
                                    }
                                    else
                                    {
                                        cell.BorderWidthBottom = 0f;
                                    }
                                    cell.BorderWidthLeft = .2f;
                                    cell.BorderWidthTop = 0;
                                    cell.BorderWidthRight = .2f;
                                    cell.BorderColor = BaseColor.BLACK;
                                    table.AddCell(cell);
                                }
                                else
                                {
                                    cell = new PdfPCell(new Phrase(Amount.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    cell.HorizontalAlignment = 2;
                                    //cell.Border = 0;
                                    if (GridLine == countGrid)
                                    {
                                        cell.BorderWidthBottom = 0;
                                    }
                                    else
                                    {
                                        cell.BorderWidthBottom = 0f;
                                    }
                                    cell.BorderWidthLeft = .2f;
                                    cell.BorderWidthTop = 0;
                                    cell.BorderWidthRight = .2f;
                                    cell.BorderColor = BaseColor.BLACK;
                                    table.AddCell(cell);
                                }

                            }

                            sno++;
                        }



                        #region for space

                        PdfPCell Cellempty = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty.HorizontalAlignment = 2;
                        Cellempty.Colspan = 1;
                        Cellempty.BorderWidthTop = 0;
                        Cellempty.BorderWidthRight = 0f;
                        Cellempty.BorderWidthLeft = .2f;
                        Cellempty.BorderWidthBottom = 0;
                        Cellempty.MinimumHeight = 2;
                        Cellempty.BorderColor = BaseColor.BLACK;


                        PdfPCell Cellempty1 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty1.HorizontalAlignment = 2;
                        Cellempty1.Colspan = 1;
                        Cellempty1.BorderWidthTop = 0;
                        Cellempty1.BorderWidthRight = 0f;
                        Cellempty1.BorderWidthLeft = 0.2f;
                        Cellempty1.BorderWidthBottom = 0;
                        Cellempty1.BorderColor = BaseColor.BLACK;

                        PdfPCell Cellempty2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty2.HorizontalAlignment = 2;
                        Cellempty2.Colspan = 1;
                        Cellempty2.BorderWidthTop = 0;
                        Cellempty2.BorderWidthRight = 0f;
                        Cellempty2.BorderWidthLeft = 0.2f;
                        Cellempty2.BorderWidthBottom = 0;
                        Cellempty2.BorderColor = BaseColor.BLACK;

                        PdfPCell Cellempty3 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty3.HorizontalAlignment = 2;
                        Cellempty3.Colspan = 1;
                        Cellempty3.BorderWidthTop = 0;
                        Cellempty3.BorderWidthRight = 0f;
                        Cellempty3.BorderWidthLeft = 0.2f;
                        Cellempty3.BorderWidthBottom = 0;
                        Cellempty3.BorderColor = BaseColor.BLACK;

                        PdfPCell Cellempty4 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty4.HorizontalAlignment = 2;
                        Cellempty4.Colspan = 1;
                        Cellempty4.BorderWidthTop = 0;
                        Cellempty4.BorderWidthRight = 0f;
                        Cellempty4.BorderWidthLeft = 0.2f;
                        Cellempty4.BorderWidthBottom = 0;
                        Cellempty4.BorderColor = BaseColor.BLACK;


                        PdfPCell Cellempty5 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellempty5.HorizontalAlignment = 2;
                        Cellempty5.Colspan = 1;
                        Cellempty5.BorderWidthTop = 0;
                        Cellempty5.BorderWidthRight = 0.2f;
                        Cellempty5.BorderWidthLeft = 0.2f;
                        Cellempty5.BorderWidthBottom = 0;
                        Cellempty5.FixedHeight = 10;
                        Cellempty5.BorderColor = BaseColor.BLACK;




                        if (dtbillQry.Rows.Count == 1)
                        {
                            #region For cell count

                            if (!bIncludeST)
                            {
                                for (int i = 0; i < 5; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                    //table.AddCell(Cellempty4);
                                    //table.AddCell(Cellempty5);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < 6; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                }
                            }



                            #endregion
                        }
                        if (dtbillQry.Rows.Count == 2)
                        {
                            #region For cell count

                            if (!bIncludeST)
                            {
                                for (int i = 0; i < 4; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                }
                            }
                            else
                            {

                                for (int i = 0; i < 3; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                }
                            }



                            #endregion
                        }
                        if (dtbillQry.Rows.Count == 3)
                        {
                            #region For cell count

                            if (!bIncludeST)
                            {
                                for (int i = 0; i < 3; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                }
                            }
                            else
                            {

                                for (int i = 0; i < 2; i++)
                                {
                                    //1
                                    table.AddCell(Cellempty);
                                    if (InvDescriptionVisible == "Y")
                                    {
                                        table.AddCell(Cellempty1);
                                    }
                                    //if (InvSACCodeVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty6);
                                    //}
                                    //if (InvMonthDaysVisible == "Y")
                                    //{
                                    //    table.AddCell(Cellempty7);
                                    //}
                                    if (InvNoOfEmpsVisible == "Y")
                                    {
                                        table.AddCell(Cellempty2);
                                    }
                                    if (InvNoofDutiesVisible == "Y")
                                    {
                                        table.AddCell(Cellempty3);
                                    }
                                    if (InvPayrateVisible == "Y")
                                    {
                                        table.AddCell(Cellempty4);
                                    }
                                    if (InvAmountVisible == "Y")
                                    {
                                        table.AddCell(Cellempty5);
                                    }

                                }
                            }

                            #endregion
                        }





                        #endregion

                        document.Add(table);



                        PdfPTable tempTable22 = new PdfPTable(colCount);
                        tempTable22.TotalWidth = 500f;
                        tempTable22.LockedWidth = true;
                        float[] tempWidth22 = new float[] { };
                        if (colCount == 8)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2f, 2f, 2f, 2.2f, 2f, 2.7f };
                        }

                        if (colCount == 7)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2f, 2f, 2.2f, 2f, 2.7f };
                        }

                        if (colCount == 6)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2f, 2.2f, 2f, 2.7f };
                        }

                        if (colCount == 5)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2f, 2.2f, 2.7f };
                        }

                        if (colCount == 4)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2.2f, 2.7f };
                        }

                        if (colCount == 3)
                        {
                            tempWidth22 = new float[] { 1f, 6f, 2.7f };
                        }
                        tempTable22.SetWidths(tempWidth22);

                        #region




                        if (RelChrgAmt > 0)
                        {

                            PdfPCell celldz5 = new PdfPCell(new Phrase("1/6 Reliever Charges", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            celldz5.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                            celldz5.Colspan = colCount - 1;
                            celldz5.BorderWidthBottom = 0;
                            celldz5.BorderWidthLeft = .2f;
                            celldz5.BorderWidthTop = 0;
                            celldz5.BorderWidthRight = .2f;
                            celldz5.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(celldz5);

                            PdfPCell celldz6 = new PdfPCell(new Phrase(" " + RelChrgAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            celldz6.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            celldz6.BorderWidthBottom = 0;
                            celldz6.BorderWidthLeft = .2f;
                            celldz6.BorderWidthTop = 0;
                            celldz6.BorderWidthRight = .2f;
                            celldz6.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(celldz6);
                        }

                        int Noofcolumns = 4;
                        int Noofcolumnsheading = 3;
                        if (colCount == 4)
                        {
                            Noofcolumns = 2;
                            Noofcolumnsheading = 1;
                        }

                        PdfPCell celldz1 = new PdfPCell(new Phrase(BillDesc, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        celldz1.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        celldz1.Colspan = colCount - Noofcolumns;
                        celldz1.BorderWidthBottom = 0;
                        celldz1.BorderWidthLeft = .2f;
                        celldz1.BorderWidthTop = 0.2f;
                        celldz1.BorderWidthRight = 0.2f;
                        celldz1.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(celldz1);

                        celldz1 = new PdfPCell(new Phrase("Total", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        celldz1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                        celldz1.Colspan = Noofcolumnsheading;
                        celldz1.BorderWidthBottom = 0;
                        celldz1.BorderWidthLeft = .2f;
                        celldz1.BorderWidthTop = .2f;
                        celldz1.BorderWidthRight = 0;
                        celldz1.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(celldz1);

                        PdfPCell celldz4 = new PdfPCell(new Phrase(" " + (totalamount - (PFAmt + ESIAmt)).ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        celldz4.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                        celldz4.BorderWidthBottom = 0;
                        celldz4.BorderWidthLeft = 0.2f;
                        celldz4.BorderWidthTop = .2f;
                        celldz4.BorderWidthRight = .2f;
                        celldz4.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(celldz4);



                        if (PFAmt > 0)
                        {

                            PdfPCell CellCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGST.Colspan = colCount - Noofcolumns;
                            CellCGST.BorderWidthBottom = 0;
                            CellCGST.BorderWidthLeft = .2f;
                            CellCGST.BorderWidthTop = 0f;
                            CellCGST.BorderWidthRight = 0.2f;
                            // CellCGST.PaddingBottom = 5;
                            // CellCGST.PaddingTop = 5;
                            CellCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellCGST);

                            CellCGST = new PdfPCell(new Phrase("EPF Employer Share @ " + BpfPer + "%", FontFactory.GetFont(FontStyle, font - 1, Font.NORMAL, BaseColor.BLACK)));
                            CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGST.Colspan = Noofcolumnsheading;
                            CellCGST.BorderWidthBottom = 0;
                            CellCGST.BorderWidthLeft = .2f;
                            CellCGST.BorderWidthTop = 0.2f;
                            CellCGST.BorderWidthRight = 0f;
                            // CellCGST.PaddingBottom = 5;
                            // CellCGST.PaddingTop = 5;
                            CellCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellCGST);

                            PdfPCell CellCGSTAmt = new PdfPCell(new Phrase(PFAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            CellCGSTAmt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGSTAmt.BorderWidthBottom = 0;
                            CellCGSTAmt.BorderWidthLeft = 0.2f;
                            CellCGSTAmt.BorderWidthTop = 0.2f;
                            CellCGSTAmt.BorderWidthRight = .2f;
                            CellCGSTAmt.BorderColor = BaseColor.BLACK;
                            //CellCGSTAmt.PaddingBottom = 5;
                            //CellCGSTAmt.PaddingTop = 5;
                            tempTable22.AddCell(CellCGSTAmt);

                        }


                        if (ESIAmt > 0)
                        {

                            PdfPCell CellCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGST.Colspan = colCount - Noofcolumns;
                            CellCGST.BorderWidthBottom = 0;
                            CellCGST.BorderWidthLeft = .2f;
                            CellCGST.BorderWidthTop = 0f;
                            CellCGST.BorderWidthRight = 0.2f;
                            // CellCGST.PaddingBottom = 5;
                            // CellCGST.PaddingTop = 5;
                            CellCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellCGST);

                            CellCGST = new PdfPCell(new Phrase("ESI Employer Share @ " + BesiPer + "%", FontFactory.GetFont(FontStyle, font - 1, Font.NORMAL, BaseColor.BLACK)));
                            CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGST.Colspan = Noofcolumnsheading;
                            CellCGST.BorderWidthBottom = 0;
                            CellCGST.BorderWidthLeft = .2f;
                            CellCGST.BorderWidthTop = 0.2f;
                            CellCGST.BorderWidthRight = 0f;
                            // CellCGST.PaddingBottom = 5;
                            // CellCGST.PaddingTop = 5;
                            CellCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellCGST);

                            PdfPCell CellCGSTAmt = new PdfPCell(new Phrase(ESIAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            CellCGSTAmt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellCGSTAmt.BorderWidthBottom = 0;
                            CellCGSTAmt.BorderWidthLeft = 0.2f;
                            CellCGSTAmt.BorderWidthTop = 0.2f;
                            CellCGSTAmt.BorderWidthRight = .2f;
                            CellCGSTAmt.BorderColor = BaseColor.BLACK;
                            //CellCGSTAmt.PaddingBottom = 5;
                            //CellCGSTAmt.PaddingTop = 5;
                            tempTable22.AddCell(CellCGSTAmt);
                        }

                        #region When Extradata check is false and STcheck is false

                        if (Extradatacheck == true)
                        {
                            if (machinarycost > 0)
                            {
                                if (STMachinary == true)
                                {
                                    if (SCMachinary == true)
                                    {
                                        PdfPCell celldzz = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        celldzz.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldzz.Colspan = colCount - Noofcolumns;
                                        celldzz.BorderWidthBottom = 0;
                                        celldzz.BorderWidthLeft = .2f;
                                        celldzz.BorderWidthTop = 0;
                                        celldzz.BorderWidthRight = 0.2f;
                                        celldzz.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldzz);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(machinarycosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0;
                                        celldcst1.BorderWidthRight = .2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);


                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(machinarycost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = .2f;
                                        celldcst2.BorderWidthTop = 0;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (materialcost > 0)
                            {
                                if (STMaterial == true)
                                {
                                    if (SCMaterial == true)
                                    {
                                        PdfPCell celldzz = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        celldzz.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldzz.Colspan = colCount - Noofcolumns;
                                        celldzz.BorderWidthBottom = 0;
                                        celldzz.BorderWidthLeft = .2f;
                                        celldzz.BorderWidthTop = 0;
                                        celldzz.BorderWidthRight = 0.2f;
                                        celldzz.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldzz);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(materialcosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0;
                                        celldcst1.BorderWidthRight = .2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(materialcost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = .2f;
                                        celldcst2.BorderWidthTop = 0;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }


                            if (maintenancecost > 0)
                            {
                                if (STMaintenance == true)
                                {
                                    if (SCMaintenance == true)
                                    {
                                        PdfPCell celldzz = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        celldzz.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldzz.Colspan = colCount - Noofcolumns;
                                        celldzz.BorderWidthBottom = 0;
                                        celldzz.BorderWidthLeft = .2f;
                                        celldzz.BorderWidthTop = 0;
                                        celldzz.BorderWidthRight = 0.2f;
                                        celldzz.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldzz);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(maintenancecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0;
                                        celldcst1.BorderWidthRight = .2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(maintenancecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = .2f;
                                        celldcst2.BorderWidthTop = 0;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                            if (extraonecost > 0)
                            {
                                if (STExtraone == true)
                                {
                                    if (SCExtraone == true)
                                    {
                                        PdfPCell celldzz = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        celldzz.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldzz.Colspan = colCount - Noofcolumns;
                                        celldzz.BorderWidthBottom = 0;
                                        celldzz.BorderWidthLeft = .2f;
                                        celldzz.BorderWidthTop = 0;
                                        celldzz.BorderWidthRight = 0.2f;
                                        celldzz.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldzz);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extraonecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0;
                                        celldcst1.BorderWidthRight = .2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extraonecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = .2f;
                                        celldcst2.BorderWidthTop = 0;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (extratwocost > 0)
                            {
                                if (STExtratwo == true)
                                {
                                    if (SCExtratwo == true)
                                    {
                                        PdfPCell celldzz = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        celldzz.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldzz.Colspan = colCount - Noofcolumns;
                                        celldzz.BorderWidthBottom = 0;
                                        celldzz.BorderWidthLeft = .2f;
                                        celldzz.BorderWidthTop = 0;
                                        celldzz.BorderWidthRight = 0.2f;
                                        celldzz.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldzz);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extratwocosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0;
                                        celldcst1.BorderWidthRight = .2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extratwocost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = .2f;
                                        celldcst2.BorderWidthTop = 0;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                        }

                        if (servicecharge > 0)//bSCType == true)
                        {
                            decimal scharge = servicecharge;
                            if (scharge > 0)
                            {
                                string SCharge = "";
                                if (bSCType == false)
                                {
                                    SCharge = ServiceCharge + "%";
                                }
                                else
                                {
                                    SCharge = ServiceCharge;
                                }


                                PdfPCell Cellservice = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                Cellservice.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                Cellservice.Colspan = colCount - Noofcolumns;
                                Cellservice.BorderWidthBottom = 0;
                                Cellservice.BorderWidthLeft = .2f;
                                Cellservice.BorderWidthTop = 0f;
                                Cellservice.BorderWidthRight = 0.2f;
                                Cellservice.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(Cellservice);

                                Cellservice = new PdfPCell(new Phrase("Service Charges @ " + SCharge, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                Cellservice.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                Cellservice.Colspan = Noofcolumnsheading;
                                Cellservice.BorderWidthBottom = 0;
                                Cellservice.BorderWidthLeft = .2f;
                                Cellservice.BorderWidthTop = 0;
                                Cellservice.BorderWidthRight = 0f;
                                Cellservice.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(Cellservice);

                                Cellservice = new PdfPCell(new Phrase(servicecharge.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                Cellservice.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                Cellservice.BorderWidthBottom = 0;
                                Cellservice.BorderWidthLeft = 0.2f;
                                Cellservice.BorderWidthTop = 0;
                                Cellservice.BorderWidthRight = .2f;
                                Cellservice.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(Cellservice);
                            }
                        }
                        #endregion

                        #region When Extra data is checked and STcheck is true and SCcheck is false

                        if (machinarycost > 0)
                        {
                            if (STMachinary == true)
                            {
                                if (SCMachinary == false)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell celldcst1 = new PdfPCell(new Phrase(machinarycosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst1.Colspan = Noofcolumnsheading;
                                    celldcst1.BorderWidthBottom = 0;
                                    celldcst1.BorderWidthLeft = .2f;
                                    celldcst1.BorderWidthTop = 0;
                                    celldcst1.BorderWidthRight = 0.2f;
                                    celldcst1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst1);

                                    PdfPCell celldcst2 = new PdfPCell(new Phrase(machinarycost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst2.BorderWidthBottom = 0;
                                    celldcst2.BorderWidthLeft = 0f;
                                    celldcst2.BorderWidthTop = 0;
                                    celldcst2.BorderWidthRight = .2f;
                                    celldcst2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst2);
                                }
                            }

                            // bool SCMachinary = false;
                            //bool SCMaterial = false;
                            // bool SCMaintenance = false;
                            //bool SCExtraone = false;
                            //bool SCExtratwo = false;


                        }
                        if (materialcost > 0)
                        {
                            if (STMaterial == true)
                            {
                                if (SCMaterial == false)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell celldcst1 = new PdfPCell(new Phrase(materialcosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst1.Colspan = Noofcolumnsheading;
                                    celldcst1.BorderWidthBottom = 0;
                                    celldcst1.BorderWidthLeft = .2f;
                                    celldcst1.BorderWidthTop = 0;
                                    celldcst1.BorderWidthRight = 0.2f;
                                    celldcst1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst1);

                                    PdfPCell celldcst2 = new PdfPCell(new Phrase(materialcost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst2.BorderWidthBottom = 0;
                                    celldcst2.BorderWidthLeft = 0f;
                                    celldcst2.BorderWidthTop = 0;
                                    celldcst2.BorderWidthRight = .2f;
                                    celldcst2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst2);
                                }
                            }
                        }
                        if (maintenancecost > 0)
                        {
                            if (STMaintenance == true)
                            {
                                if (SCMaintenance == false)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell celldcst1 = new PdfPCell(new Phrase(maintenancecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst1.Colspan = Noofcolumnsheading;
                                    celldcst1.BorderWidthBottom = 0;
                                    celldcst1.BorderWidthLeft = .2f;
                                    celldcst1.BorderWidthTop = 0;
                                    celldcst1.BorderWidthRight = 0.2f;
                                    celldcst1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst1);

                                    PdfPCell celldcst2 = new PdfPCell(new Phrase(maintenancecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst2.BorderWidthBottom = 0;
                                    celldcst2.BorderWidthLeft = 0f;
                                    celldcst2.BorderWidthTop = 0;
                                    celldcst2.BorderWidthRight = .2f;
                                    celldcst2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst2);
                                }
                            }
                        }

                        if (extraonecost > 0)
                        {
                            if (STExtraone == true)
                            {
                                if (SCExtraone == false)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell celldcst1 = new PdfPCell(new Phrase(extraonecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst1.Colspan = Noofcolumnsheading;
                                    celldcst1.BorderWidthBottom = 0;
                                    celldcst1.BorderWidthLeft = .2f;
                                    celldcst1.BorderWidthTop = 0;
                                    celldcst1.BorderWidthRight = 0.2f;
                                    celldcst1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst1);

                                    PdfPCell celldcst2 = new PdfPCell(new Phrase(extraonecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst2.BorderWidthBottom = 0;
                                    celldcst2.BorderWidthLeft = 0f;
                                    celldcst2.BorderWidthTop = 0;
                                    celldcst2.BorderWidthRight = .2f;
                                    celldcst2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst2);
                                }
                            }
                        }
                        if (extratwocost > 0)
                        {
                            if (STExtratwo == true)
                            {
                                if (SCExtratwo == false)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell celldcst1 = new PdfPCell(new Phrase(extratwocosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst1.Colspan = Noofcolumnsheading;
                                    celldcst1.BorderWidthBottom = 0;
                                    celldcst1.BorderWidthLeft = .2f;
                                    celldcst1.BorderWidthTop = 0;
                                    celldcst1.BorderWidthRight = 0.2f;
                                    celldcst1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst1);

                                    PdfPCell celldcst2 = new PdfPCell(new Phrase(extratwocost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    celldcst2.BorderWidthBottom = 0;
                                    celldcst2.BorderWidthLeft = 0f;
                                    celldcst2.BorderWidthTop = 0;
                                    celldcst2.BorderWidthRight = .2f;
                                    celldcst2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(celldcst2);
                                }
                            }
                        }

                        #endregion

                        #endregion



                        decimal GSTDiscounts = 0;

                        if (STDiscountone == true)
                        {
                            if (discountone > 0)
                            {

                                PdfPCell CellbbCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.Colspan = colCount - Noofcolumns;
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = .2f;
                                CellbbCGST.BorderWidthTop = 0f;
                                CellbbCGST.BorderWidthRight = 0.2f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);

                                CellbbCGST = new PdfPCell(new Phrase(discountonetitle, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.Colspan = Noofcolumnsheading;
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = .2f;
                                CellbbCGST.BorderWidthTop = 0.2f;
                                CellbbCGST.BorderWidthRight = 0f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);

                                CellbbCGST = new PdfPCell(new Phrase(discountone.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = 0.2f;
                                CellbbCGST.BorderWidthTop = 0.2f;
                                CellbbCGST.BorderWidthRight = .2f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);
                                GSTDiscounts += discountone;



                            }
                        }

                        if (STDiscounttwo == true)
                        {
                            if (discounttwo > 0)
                            {
                                PdfPCell CellbbCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.Colspan = colCount - Noofcolumns;
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = .2f;
                                CellbbCGST.BorderWidthTop = 0f;
                                CellbbCGST.BorderWidthRight = 0.2f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);

                                CellbbCGST = new PdfPCell(new Phrase(discounttwotitle, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.Colspan = Noofcolumnsheading;
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = .2f;
                                CellbbCGST.BorderWidthTop = 0.2f;
                                CellbbCGST.BorderWidthRight = 0f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);

                                CellbbCGST = new PdfPCell(new Phrase(discounttwo.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellbbCGST.BorderWidthBottom = 0;
                                CellbbCGST.BorderWidthLeft = 0.2f;
                                CellbbCGST.BorderWidthTop = 0.2f;
                                CellbbCGST.BorderWidthRight = .2f;
                                CellbbCGST.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellbbCGST);
                                GSTDiscounts += discounttwo;
                            }
                        }



                        if (strIncludeST == "True")
                        {
                            PdfPCell CellbbCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.Colspan = colCount - Noofcolumns;
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.BorderWidthLeft = 0.2f;
                            CellbbCGST.BorderWidthTop = 0f;
                            CellbbCGST.BorderWidthRight = 0f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);


                            CellbbCGST = new PdfPCell(new Phrase(IncludeSTText, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = Element.ALIGN_JUSTIFIED; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.Colspan = Noofcolumns;
                            CellbbCGST.BorderWidthLeft = 0.2f;
                            CellbbCGST.BorderWidthTop = 0.2f;
                            CellbbCGST.BorderWidthRight = 0.2f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);
                        }

                        if (RCMText.Length > 0)
                        {

                            PdfPCell CellbbCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.Colspan = colCount - Noofcolumns;
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.BorderWidthLeft = 0.2f;
                            CellbbCGST.BorderWidthTop = 0f;
                            CellbbCGST.BorderWidthRight = 0.2f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);

                            CellbbCGST = new PdfPCell(new Phrase(RCMText, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = Element.ALIGN_JUSTIFIED; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.Colspan = Noofcolumns;
                            CellbbCGST.BorderWidthLeft = 0.2f;
                            CellbbCGST.BorderWidthTop = 0.2f;
                            CellbbCGST.BorderWidthRight = 0.2f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);
                        }

                        decimal subtotal = totalamount + servicecharge + machinarycost + materialcost + maintenancecost + extraonecost + extratwocost - discountone - discounttwo;
                        if ((subtotal - totalamount) > 0)//bSCType == true)
                        {

                            PdfPCell CellbbCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.Colspan = colCount - Noofcolumns;
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.BorderWidthLeft = .2f;
                            CellbbCGST.BorderWidthTop = 0f;
                            CellbbCGST.BorderWidthRight = 0.2f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);

                            CellbbCGST = new PdfPCell(new Phrase("Sub Total", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.Colspan = Noofcolumnsheading;
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.BorderWidthLeft = .2f;
                            CellbbCGST.BorderWidthTop = 0.2f;
                            CellbbCGST.BorderWidthRight = 0f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);

                            CellbbCGST = new PdfPCell(new Phrase(subtotal.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            CellbbCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                            CellbbCGST.BorderWidthBottom = 0;
                            CellbbCGST.BorderWidthLeft = 0.2f;
                            CellbbCGST.BorderWidthTop = 0.2f;
                            CellbbCGST.BorderWidthRight = .2f;
                            CellbbCGST.BorderColor = BaseColor.BLACK;
                            tempTable22.AddCell(CellbbCGST);
                        }

                        #region for taxes

                        if (!bIncludeST)
                        {

                            string scpercent = "";
                            if (bST75 == true)
                            {
                                scpercent = "3";
                            }
                            else
                            {
                                scpercent = SCPersent;
                            }

                            if (servicetax > 0)
                            {
                                PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellIGST2.Colspan = colCount - Noofcolumns;
                                CellIGST2.BorderWidthBottom = 0;
                                CellIGST2.BorderWidthLeft = .2f;
                                CellIGST2.BorderWidthTop = 0f;
                                CellIGST2.BorderWidthRight = 0.2f;
                                // CellCGST.PaddingBottom = 5;
                                // CellCGST.PaddingTop = 5;
                                CellIGST2.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellIGST2);

                                PdfPCell celldd2 = new PdfPCell(new Phrase("Service Tax @ " + scpercent + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd2.Colspan = Noofcolumnsheading;
                                celldd2.BorderWidthBottom = 0;
                                celldd2.BorderWidthLeft = .2f;
                                celldd2.BorderWidthTop = 0.2f;
                                celldd2.BorderWidthRight = 0f;
                                //celldd2.PaddingBottom = 5;
                                //celldd2.PaddingTop = 5;
                                celldd2.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(celldd2);


                                PdfPCell celldd4 = new PdfPCell(new Phrase(servicetax.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd4.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd4.BorderWidthBottom = 0;
                                celldd4.BorderWidthLeft = 0.2f;
                                celldd4.BorderWidthTop = 0.2f;
                                celldd4.BorderWidthRight = .2f;
                                celldd4.BorderColor = BaseColor.BLACK;
                                //celldd4.PaddingBottom = 5;
                                //celldd4.PaddingTop = 5;
                                tempTable22.AddCell(celldd4);

                            }

                            if (sbcess > 0)
                            {
                                PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellIGST2.Colspan = colCount - Noofcolumns;
                                CellIGST2.BorderWidthBottom = 0;
                                CellIGST2.BorderWidthLeft = .2f;
                                CellIGST2.BorderWidthTop = 0f;
                                CellIGST2.BorderWidthRight = 0.2f;
                                // CellCGST.PaddingBottom = 5;
                                // CellCGST.PaddingTop = 5;
                                CellIGST2.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellIGST2);

                                string SBCESSPresent = DtTaxes.Rows[0]["SBCess"].ToString();
                                PdfPCell celldd2 = new PdfPCell(new Phrase("Swachh Bharat Cess @ " + SBCESSPresent + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd2.Colspan = Noofcolumnsheading;
                                celldd2.BorderWidthBottom = 0;
                                celldd2.BorderWidthLeft = .2f;
                                celldd2.BorderWidthTop = 0.2f;
                                celldd2.BorderWidthRight = 0f;
                                celldd2.BorderColor = BaseColor.BLACK;
                                // celldd2.PaddingBottom = 5;
                                // celldd2.PaddingTop = 5;
                                tempTable22.AddCell(celldd2);


                                PdfPCell celldd4 = new PdfPCell(new Phrase(sbcess.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd4.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd4.BorderWidthBottom = 0;
                                celldd4.BorderWidthLeft = 0.2f;
                                celldd4.BorderWidthTop = 0.2f;
                                celldd4.BorderWidthRight = .2f;
                                celldd4.BorderColor = BaseColor.BLACK;
                                //celldd4.PaddingBottom = 5;
                                //celldd4.PaddingTop = 5;
                                tempTable22.AddCell(celldd4);

                            }


                            if (kkcess > 0)
                            {

                                PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                CellIGST2.Colspan = colCount - Noofcolumns;
                                CellIGST2.BorderWidthBottom = 0;
                                CellIGST2.BorderWidthLeft = .2f;
                                CellIGST2.BorderWidthTop = 0f;
                                CellIGST2.BorderWidthRight = 0.2f;
                                // CellCGST.PaddingBottom = 5;
                                // CellCGST.PaddingTop = 5;
                                CellIGST2.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(CellIGST2);

                                string KKCESSPresent = DtTaxes.Rows[0]["KKCess"].ToString();
                                PdfPCell Cellmtcesskk1 = new PdfPCell(new Phrase("Krishi Kalyan Cess @ " + KKCESSPresent + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                Cellmtcesskk1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                Cellmtcesskk1.Colspan = Noofcolumnsheading;
                                Cellmtcesskk1.BorderWidthBottom = 0;
                                Cellmtcesskk1.BorderWidthLeft = .2f;
                                Cellmtcesskk1.BorderWidthTop = 0.2f;
                                Cellmtcesskk1.BorderWidthRight = 0f;
                                // celldd2.PaddingBottom = 5;
                                // celldd2.PaddingTop = 5;
                                Cellmtcesskk1.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(Cellmtcesskk1);

                                PdfPCell Cellmtcesskk2 = new PdfPCell(new Phrase(kkcess.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                Cellmtcesskk2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                Cellmtcesskk2.BorderWidthBottom = 0;
                                Cellmtcesskk2.BorderWidthLeft = 0.2f;
                                Cellmtcesskk2.BorderWidthTop = 0.2f;
                                Cellmtcesskk2.BorderWidthRight = .2f;
                                Cellmtcesskk2.BorderColor = BaseColor.BLACK;
                                //celldd4.PaddingBottom = 5;
                                //celldd4.PaddingTop = 5;
                                tempTable22.AddCell(Cellmtcesskk2);

                            }

                            if (RCM == false)
                            {

                                #region for GST as on 17-6-2017

                                if (CGST > 0)
                                {
                                    PdfPCell CellCGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCGST.Colspan = colCount - Noofcolumns;
                                    CellCGST.BorderWidthBottom = 0;
                                    CellCGST.BorderWidthLeft = .2f;
                                    CellCGST.BorderWidthTop = 0f;
                                    CellCGST.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellCGST.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellCGST);

                                    CellCGST = new PdfPCell(new Phrase(CGSTAlias + " @ " + CGSTPrc + "%", FontFactory.GetFont(FontStyle, font - 1, Font.NORMAL, BaseColor.BLACK)));
                                    CellCGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCGST.Colspan = Noofcolumnsheading;
                                    CellCGST.BorderWidthBottom = 0;
                                    CellCGST.BorderWidthLeft = .2f;
                                    CellCGST.BorderWidthTop = 0.2f;
                                    CellCGST.BorderWidthRight = 0f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellCGST.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellCGST);

                                    PdfPCell CellCGSTAmt = new PdfPCell(new Phrase(CGST.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCGSTAmt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCGSTAmt.BorderWidthBottom = 0;
                                    CellCGSTAmt.BorderWidthLeft = 0.2f;
                                    CellCGSTAmt.BorderWidthTop = 0.2f;
                                    CellCGSTAmt.BorderWidthRight = .2f;
                                    CellCGSTAmt.BorderColor = BaseColor.BLACK;
                                    //CellCGSTAmt.PaddingBottom = 5;
                                    //CellCGSTAmt.PaddingTop = 5;
                                    tempTable22.AddCell(CellCGSTAmt);

                                }


                                if (SGST > 0)
                                {
                                    PdfPCell CellSGST = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellSGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellSGST.Colspan = colCount - Noofcolumns;
                                    CellSGST.BorderWidthBottom = 0;
                                    CellSGST.BorderWidthLeft = .2f;
                                    CellSGST.BorderWidthTop = 0f;
                                    CellSGST.BorderWidthRight = 0.2f;
                                    // CellSGST.PaddingBottom = 5;
                                    // CellSGST.PaddingTop = 5;
                                    CellSGST.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellSGST);

                                    CellSGST = new PdfPCell(new Phrase(SGSTAlias + " @ " + SGSTPrc + "%", FontFactory.GetFont(FontStyle, font - 1, Font.NORMAL, BaseColor.BLACK)));
                                    CellSGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellSGST.Colspan = Noofcolumnsheading;
                                    CellSGST.BorderWidthBottom = 0;
                                    CellSGST.BorderWidthLeft = .2f;
                                    CellSGST.BorderWidthTop = 0.2f;
                                    CellSGST.BorderWidthRight = 0f;
                                    // CellSGST.PaddingBottom = 5;
                                    // CellSGST.PaddingTop = 5;
                                    CellSGST.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellSGST);

                                    PdfPCell CellSGSTAmt = new PdfPCell(new Phrase(SGST.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellSGSTAmt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellSGSTAmt.BorderWidthBottom = 0;
                                    CellSGSTAmt.BorderWidthLeft = 0.2f;
                                    CellSGSTAmt.BorderWidthTop = 0.2f;
                                    CellSGSTAmt.BorderWidthRight = .2f;
                                    CellSGSTAmt.BorderColor = BaseColor.BLACK;
                                    //CellSGSTAmt.PaddingBottom = 5;
                                    //CellSGSTAmt.PaddingTop = 5;
                                    tempTable22.AddCell(CellSGSTAmt);


                                }

                                if (IGST > 0)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell CellIGST = new PdfPCell(new Phrase(IGSTAlias + " @ " + IGSTPrc + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST.Colspan = Noofcolumnsheading;
                                    CellIGST.BorderWidthBottom = 0;
                                    CellIGST.BorderWidthLeft = .2f;
                                    CellIGST.BorderWidthTop = 0.2f;
                                    CellIGST.BorderWidthRight = 0f;
                                    // CellIGST.PaddingBottom = 5;
                                    // CellIGST.PaddingTop = 5;
                                    CellIGST.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST);

                                    PdfPCell CellIGSTAmt = new PdfPCell(new Phrase(IGST.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGSTAmt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGSTAmt.BorderWidthBottom = 0;
                                    CellIGSTAmt.BorderWidthLeft = 0.2f;
                                    CellIGSTAmt.BorderWidthTop = 0.2f;
                                    CellIGSTAmt.BorderWidthRight = .2f;
                                    CellIGSTAmt.BorderColor = BaseColor.BLACK;
                                    //CellIGSTAmt.PaddingBottom = 5;
                                    //CellIGSTAmt.PaddingTop = 5;
                                    tempTable22.AddCell(CellIGSTAmt);


                                }

                                if (Cess1 > 0)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell CellCess1 = new PdfPCell(new Phrase(Cess1Alias + " @ " + Cess1Prc + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCess1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCess1.Colspan = Noofcolumnsheading;
                                    CellCess1.BorderWidthBottom = 0;
                                    CellCess1.BorderWidthLeft = .2f;
                                    CellCess1.BorderWidthTop = 0.2f;
                                    CellCess1.BorderWidthRight = 0f;
                                    // CellCess1.PaddingBottom = 5;
                                    // CellCess1.PaddingTop = 5;
                                    CellCess1.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellCess1);

                                    PdfPCell CellCess1Amt = new PdfPCell(new Phrase(Cess1.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCess1Amt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCess1Amt.BorderWidthBottom = 0;
                                    CellCess1Amt.BorderWidthLeft = 0.2f;
                                    CellCess1Amt.BorderWidthTop = 0.2f;
                                    CellCess1Amt.BorderWidthRight = .2f;
                                    CellCess1Amt.BorderColor = BaseColor.BLACK;
                                    //CellCess1Amt.PaddingBottom = 5;
                                    //CellCess1Amt.PaddingTop = 5;
                                    tempTable22.AddCell(CellCess1Amt);

                                }


                                if (Cess2 > 0)
                                {
                                    PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellIGST2.Colspan = colCount - Noofcolumns;
                                    CellIGST2.BorderWidthBottom = 0;
                                    CellIGST2.BorderWidthLeft = .2f;
                                    CellIGST2.BorderWidthTop = 0f;
                                    CellIGST2.BorderWidthRight = 0.2f;
                                    // CellCGST.PaddingBottom = 5;
                                    // CellCGST.PaddingTop = 5;
                                    CellIGST2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellIGST2);

                                    PdfPCell CellCess2 = new PdfPCell(new Phrase(Cess2Alias + " @ " + Cess2Prc + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCess2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCess2.Colspan = Noofcolumnsheading;
                                    CellCess2.BorderWidthBottom = 0;
                                    CellCess2.BorderWidthLeft = .2f;
                                    CellCess2.BorderWidthTop = 0.2f;
                                    CellCess2.BorderWidthRight = 0f;
                                    // CellCess2.PaddingBottom = 5;
                                    // CellCess2.PaddingTop = 5;
                                    CellCess2.BorderColor = BaseColor.BLACK;
                                    tempTable22.AddCell(CellCess2);

                                    PdfPCell CellCess2Amt = new PdfPCell(new Phrase(Cess2.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                    CellCess2Amt.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                    CellCess2Amt.BorderWidthBottom = 0;
                                    CellCess2Amt.BorderWidthLeft = 0.2f;
                                    CellCess2Amt.BorderWidthTop = 0.2f;
                                    CellCess2Amt.BorderWidthRight = .2f;
                                    CellCess2Amt.BorderColor = BaseColor.BLACK;
                                    //CellCess2Amt.PaddingBottom = 5;
                                    //CellCess2Amt.PaddingTop = 5;
                                    tempTable22.AddCell(CellCess2Amt);

                                }

                                #endregion for GST

                            }
                            if (cess > 0)
                            {

                                string CESSPresent = DtTaxes.Rows[0]["Cess"].ToString();
                                PdfPCell celldd2 = new PdfPCell(new Phrase("CESS @ " + CESSPresent + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd2.Colspan = colCount - 1;
                                celldd2.BorderWidthBottom = 0;
                                celldd2.BorderWidthLeft = .2f;
                                celldd2.BorderWidthTop = 0.2f;
                                celldd2.BorderWidthRight = 0f;
                                celldd2.BorderColor = BaseColor.BLACK;
                                //celldd2.PaddingBottom = 5;
                                //celldd2.PaddingTop = 5;
                                tempTable22.AddCell(celldd2);


                                PdfPCell celldd4 = new PdfPCell(new Phrase(cess.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldd4.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldd4.BorderWidthBottom = 0;
                                celldd4.BorderWidthLeft = 0.2f;
                                celldd4.BorderWidthTop = 0.2f;
                                celldd4.BorderWidthRight = .2f;
                                celldd4.BorderColor = BaseColor.BLACK;
                                //celldd4.PaddingBottom = 5;
                                //celldd4.PaddingTop = 5;
                                tempTable22.AddCell(celldd4);

                            }

                            if (shecess > 0)
                            {


                                string SHECESSPresent = DtTaxes.Rows[0]["shecess"].ToString();
                                PdfPCell celldf2 = new PdfPCell(new Phrase("S&H Ed.CESS @ " + SHECESSPresent + "%", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldf2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldf2.Colspan = colCount - 1;
                                celldf2.BorderWidthBottom = 0;
                                celldf2.BorderWidthLeft = .2f;
                                celldf2.BorderWidthTop = 0.2f;
                                celldf2.BorderWidthRight = 0f;
                                celldf2.BorderColor = BaseColor.BLACK;
                                //celldf2.PaddingBottom = 5;
                                //celldf2.PaddingTop = 5;
                                tempTable22.AddCell(celldf2);


                                PdfPCell celldf4 = new PdfPCell(new Phrase(shecess.ToString("0.00"),
                                    FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                celldf4.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldf4.BorderWidthBottom = 0;
                                celldf4.BorderWidthLeft = 0.2f;
                                celldf4.BorderWidthTop = 0.2f;
                                celldf4.BorderWidthRight = .2f;
                                celldf4.BorderColor = BaseColor.BLACK;
                                ////celldf4.PaddingBottom = 5;
                                //celldf4.PaddingTop = 5;
                                //celldf4.BorderColor = BaseColor.BLACK;
                                tempTable22.AddCell(celldf4);
                            }
                            #region When Extra data is checked and STcheck is false and SCcheck is true

                            if (machinarycost > 0)
                            {
                                if (STMachinary == false)
                                {
                                    if (SCMachinary == true)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(machinarycosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(machinarycost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }

                                // bool SCMachinary = false;
                                //bool SCMaterial = false;
                                // bool SCMaintenance = false;
                                //bool SCExtraone = false;
                                //bool SCExtratwo = false;


                            }
                            if (materialcost > 0)
                            {
                                if (STMaterial == false)
                                {
                                    if (SCMaterial == true)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(materialcosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(materialcost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (maintenancecost > 0)
                            {
                                if (STMaintenance == false)
                                {
                                    if (SCMaintenance == true)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(maintenancecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(maintenancecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                            if (extraonecost > 0)
                            {
                                if (STExtraone == false)
                                {
                                    if (SCExtraone == true)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extraonecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extraonecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (extratwocost > 0)
                            {
                                if (STExtratwo == false)
                                {
                                    if (SCExtratwo == true)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extratwocosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extratwocost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                            #endregion



                            #region When Extra data is checked and STcheck is false and SCcheck is true

                            if (machinarycost > 0)
                            {
                                if (STMachinary == false)
                                {
                                    if (SCMachinary == false)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(machinarycosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(machinarycost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }

                                // bool SCMachinary = false;
                                //bool SCMaterial = false;
                                // bool SCMaintenance = false;
                                //bool SCExtraone = false;
                                //bool SCExtratwo = false;


                            }
                            if (materialcost > 0)
                            {
                                if (STMaterial == false)
                                {
                                    if (SCMaterial == false)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(materialcosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(materialcost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (maintenancecost > 0)
                            {
                                if (STMaintenance == false)
                                {
                                    if (SCMaintenance == false)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(maintenancecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(maintenancecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                            if (extraonecost > 0)
                            {
                                if (STExtraone == false)
                                {
                                    if (SCExtraone == false)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extraonecosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extraonecost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }
                            if (extratwocost > 0)
                            {
                                if (STExtratwo == false)
                                {
                                    if (SCExtratwo == false)
                                    {
                                        PdfPCell CellIGST2 = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        CellIGST2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        CellIGST2.Colspan = colCount - Noofcolumns;
                                        CellIGST2.BorderWidthBottom = 0;
                                        CellIGST2.BorderWidthLeft = .2f;
                                        CellIGST2.BorderWidthTop = 0f;
                                        CellIGST2.BorderWidthRight = 0.2f;
                                        // CellCGST.PaddingBottom = 5;
                                        // CellCGST.PaddingTop = 5;
                                        CellIGST2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(CellIGST2);

                                        PdfPCell celldcst1 = new PdfPCell(new Phrase(extratwocosttitle, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst1.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst1.Colspan = Noofcolumnsheading;
                                        celldcst1.BorderWidthBottom = 0;
                                        celldcst1.BorderWidthLeft = .2f;
                                        celldcst1.BorderWidthTop = 0.2f;
                                        celldcst1.BorderWidthRight = 0.2f;
                                        celldcst1.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst1);

                                        PdfPCell celldcst2 = new PdfPCell(new Phrase(extratwocost.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        celldcst2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                        celldcst2.BorderWidthBottom = 0;
                                        celldcst2.BorderWidthLeft = 0f;
                                        celldcst2.BorderWidthTop = 0.2f;
                                        celldcst2.BorderWidthRight = .2f;
                                        celldcst2.BorderColor = BaseColor.BLACK;
                                        tempTable22.AddCell(celldcst2);
                                    }
                                }
                            }

                            #endregion

                            decimal totaltaxamt = 0;
                            totaltaxamt = CGST + SGST + IGST;
                            if (totaltaxamt > 0)
                            {
                                PdfPCell celldfTax2 = new PdfPCell(new Phrase("Total Tax Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                celldfTax2.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldfTax2.Colspan = colCount - 1;
                                celldfTax2.BorderWidthBottom = 0;
                                celldfTax2.BorderWidthLeft = .2f;
                                celldfTax2.BorderWidthTop = 0;
                                celldfTax2.BorderWidthRight = 0f;
                                celldfTax2.BorderColor = BaseColor.BLACK;
                                //celldfTax2.PaddingBottom = 5;
                                //celldfTax2.PaddingTop = 5;
                                //tempTable22.AddCell(celldfTax2);

                                PdfPCell celldf4tax = new PdfPCell(new Phrase(totaltaxamt.ToString("#,##0.00"),
                                    FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                celldf4tax.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                                celldf4tax.BorderWidthBottom = 0;
                                celldf4tax.BorderWidthLeft = 0.2f;
                                celldf4tax.BorderWidthTop = 0;
                                celldf4tax.BorderWidthRight = .2f;
                                celldf4tax.BorderColor = BaseColor.BLACK;
                                ////celldf4tax.PaddingBottom = 5;
                                //celldf4tax.PaddingTop = 5;
                                //celldf4tax.BorderColor = BaseColor.BLACK;
                                //tempTable22.AddCell(celldf4tax);
                            }
                        }






                        #endregion for taxes

                        decimal GrandTotalVal = Grandtotal;

                        decimal GrandtotalRoundOff = Math.Round(GrandTotalVal, 0);
                        decimal RoundOff = (GrandtotalRoundOff - GrandTotalVal);
                        decimal GrandtotalValue = (GrandTotalVal + RoundOff);



                        PdfPCell cellgrandto = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        cellgrandto.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                        cellgrandto.Colspan = colCount - Noofcolumns;
                        cellgrandto.BorderWidthBottom = 0;
                        cellgrandto.BorderWidthLeft = .2f;
                        cellgrandto.BorderWidthTop = 0f;
                        cellgrandto.BorderWidthRight = 0.2f;
                        cellgrandto.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(cellgrandto);

                        cellgrandto = new PdfPCell(new Phrase("Grand Total", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cellgrandto.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                        cellgrandto.Colspan = Noofcolumnsheading;
                        cellgrandto.BorderWidthBottom = 0;
                        cellgrandto.BorderWidthLeft = .2f;
                        cellgrandto.BorderWidthTop = 0.2f;
                        cellgrandto.BorderWidthRight = 0f;
                        cellgrandto.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(cellgrandto);

                        cellgrandto = new PdfPCell(new Phrase(GrandtotalValue.ToString("N2"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cellgrandto.HorizontalAlignment = 2; //0=Left, 1=Centre, 2=Right
                        cellgrandto.BorderWidthBottom = 0;
                        cellgrandto.BorderWidthLeft = 0.2f;
                        cellgrandto.BorderWidthTop = 0.2f;
                        cellgrandto.BorderWidthRight = .2f;
                        cellgrandto.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(cellgrandto);



                        PdfPCell Cellnoofamout = new PdfPCell(new Phrase("Amount(in Words)", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        Cellnoofamout.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        Cellnoofamout.Colspan = colCount;
                        Cellnoofamout.BorderWidthBottom = 0;
                        Cellnoofamout.BorderWidthLeft = .2f;
                        Cellnoofamout.BorderWidthTop = .2f;
                        Cellnoofamout.BorderWidthRight = 0.2f;
                        Cellnoofamout.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(Cellnoofamout);

                        Cellnoofamout = new PdfPCell(new Phrase(AmountInWords(GrandtotalValue), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        Cellnoofamout.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        Cellnoofamout.Colspan = colCount;
                        Cellnoofamout.BorderWidthBottom = .2f;
                        Cellnoofamout.BorderWidthLeft = .2f;
                        Cellnoofamout.BorderWidthTop = 0;
                        Cellnoofamout.BorderWidthRight = 0.2f;
                        Cellnoofamout.BorderColor = BaseColor.BLACK;
                        tempTable22.AddCell(Cellnoofamout);


                        document.Add(tempTable22);

                        if (GSTLineitem == true)
                        {
                            #region FooterTable
                            PdfPTable tablev = new PdfPTable(7);
                            tablev.TotalWidth = 500f;
                            tablev.LockedWidth = true;
                            float[] widthss = new float[] { 1.5f, 2.5f, 2f, 2f, 2f, 2f, 3f };
                            tablev.SetWidths(widthss);

                            if ((CGST + SGST) > 0)
                            {
                                cell = new PdfPCell(new Phrase("HSN Code", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0;
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Taxable Value", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Central Tax", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 2;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("State Tax", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 2;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);
                            }
                            else
                            {

                                cell = new PdfPCell(new Phrase("HSN Code", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0;
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Taxable Value", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 2;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Integrated Tax", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 1.5f;
                                cell.Colspan = 2;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 1.5f;
                                cell.Colspan = 2;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);
                            }





                            //2ndrow
                            if ((CGST + SGST) > 0)
                            {

                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 0;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 0;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Rate", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);


                                cell = new PdfPCell(new Phrase("Rate", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Total Tax Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);
                            }
                            else
                            {
                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 0;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 0;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 2;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Rate", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 0.5f;
                                cell.Colspan = 1;
                                cell.PaddingBottom = 3;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 1.5f;
                                cell.PaddingBottom = 3;
                                cell.Colspan = 1;
                                tablev.AddCell(cell);

                                cell = new PdfPCell(new Phrase("Total Tax Amount", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = 1.5f;
                                cell.PaddingBottom = 3;
                                cell.Colspan = 2;
                                tablev.AddCell(cell);
                            }


                            DataTable DtDesgnWise = null;
                            var SPDesgnWise = "DesginWiseGSTAmounts";
                            Hashtable htDesgnWise = new Hashtable();
                            htDesgnWise.Add("@ClientID", clientid);
                            htDesgnWise.Add("@FromDate", Fromdate);
                            htDesgnWise.Add("@ToDate", Todate);
                            htDesgnWise.Add("@BillType", ddlBillType.SelectedIndex);
                            htDesgnWise.Add("@BillNo", billno);

                            DtDesgnWise = config.ExecuteAdaptorAsyncWithParams(SPDesgnWise, htDesgnWise).Result;


                            decimal TotalTaxableval = 0;
                            decimal CGSTAmt = 0;
                            decimal SGSTAmt = 0;
                            decimal IGSTAmt = 0;
                            decimal GrandTotalTaxableval = 0;
                            decimal GrandCGSTAmt = 0;
                            decimal GrandSGSTAmt = 0;
                            decimal GrandIGSTAmt = 0;
                            decimal CGSTRate = 0;
                            decimal SGSTRate = 0;
                            decimal IGSTRate = 0;
                            string HSNCode = "";

                            if (DtDesgnWise.Rows.Count > 0)
                            {
                                for (int k = 0; k < DtDesgnWise.Rows.Count; k++)
                                {
                                    TotalTaxableval = decimal.Parse(DtDesgnWise.Rows[k]["TotalTaxableval"].ToString());
                                    CGSTAmt = decimal.Parse(DtDesgnWise.Rows[k]["CGSTAmt"].ToString());
                                    SGSTAmt = decimal.Parse(DtDesgnWise.Rows[k]["SGSTAmt"].ToString());
                                    IGSTAmt = decimal.Parse(DtDesgnWise.Rows[k]["IGSTAmt"].ToString());
                                    CGSTRate = decimal.Parse(DtDesgnWise.Rows[k]["CGSTPrc"].ToString());
                                    SGSTRate = decimal.Parse(DtDesgnWise.Rows[k]["SGSTPrc"].ToString());
                                    IGSTRate = decimal.Parse(DtDesgnWise.Rows[k]["IGSTPrc"].ToString());
                                    HSNCode = DtDesgnWise.Rows[k]["HSNCode"].ToString();

                                    if ((CGST + SGST) > 0)
                                    {
                                        cell = new PdfPCell(new Phrase(HSNCode, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 0;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = .2f;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        tablev.AddCell(cell);

                                        cell = new PdfPCell(new Phrase(TotalTaxableval.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        tablev.AddCell(cell);
                                        GrandTotalTaxableval += (TotalTaxableval);

                                        cell = new PdfPCell(new Phrase(CGSTRate.ToString() + "%", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);

                                        cell = new PdfPCell(new Phrase(CGSTAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);
                                        GrandCGSTAmt += CGSTAmt;


                                        cell = new PdfPCell(new Phrase(SGSTRate.ToString() + "%", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);

                                        cell = new PdfPCell(new Phrase(SGSTAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);
                                        GrandSGSTAmt += SGSTAmt;

                                        cell = new PdfPCell(new Phrase((CGSTAmt + SGSTAmt + IGSTAmt).ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);
                                    }
                                    else
                                    {
                                        cell = new PdfPCell(new Phrase(HSNCode, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 0;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = .2f;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        tablev.AddCell(cell);

                                        cell = new PdfPCell(new Phrase(TotalTaxableval.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 2;
                                        tablev.AddCell(cell);
                                        GrandTotalTaxableval += (TotalTaxableval);


                                        cell = new PdfPCell(new Phrase(IGSTRate.ToString() + "%", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 0.5f;
                                        cell.Colspan = 1;
                                        cell.PaddingBottom = 3;
                                        tablev.AddCell(cell);

                                        cell = new PdfPCell(new Phrase(IGSTAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 1.5f;
                                        cell.PaddingBottom = 3;
                                        cell.Colspan = 1;
                                        tablev.AddCell(cell);
                                        GrandIGSTAmt += IGSTAmt;

                                        cell = new PdfPCell(new Phrase(GrandIGSTAmt.ToString("#,##0.00"), FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                        cell.HorizontalAlignment = 2;
                                        cell.BorderWidthBottom = 0.5f;
                                        cell.BorderWidthLeft = 0;
                                        cell.BorderWidthTop = 0;
                                        cell.BorderWidthRight = 1.5f;
                                        cell.PaddingBottom = 3;
                                        cell.Colspan = 2;
                                        tablev.AddCell(cell);
                                    }



                                }


                                decimal TotalAmount = GrandCGSTAmt + GrandIGSTAmt + GrandSGSTAmt;

                                string GTotal = TotalAmount.ToString("0.00");
                                string[] arr = GTotal.ToString().Split("."[0]);
                                string inwords = "";
                                string rupee = (arr[0]);
                                string paise = "";
                                if (arr.Length == 2)
                                {
                                    if (arr[1].Length > 0 && arr[1] != "00")
                                    {
                                        paise = (arr[1]);
                                    }
                                }

                                if (paise != "0.00" && paise != "0" && paise != "")
                                {
                                    int I = Int16.Parse(paise);
                                    String p = NumberToEnglish.Instance.NumbersToWords(I, true);
                                    paise = p;
                                    rupee = NumberToEnglish.Instance.NumbersToWords(Convert.ToInt64(arr[0]), false);
                                    inwords = " INR " + rupee + "" + paise + " Paise Only";

                                }
                                else
                                {
                                    rupee = NumberToEnglish.Instance.NumbersToWords(Convert.ToInt64(arr[0]), true);
                                    inwords = " INR " + rupee + " Only";
                                }


                                cell = new PdfPCell(new Phrase("Total Tax Amount (in words) : " + inwords, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                                cell.HorizontalAlignment = 1;
                                cell.BorderWidthBottom = 0.5f;
                                cell.BorderWidthLeft = .2f;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthRight = .2f;
                                cell.PaddingBottom = 3;
                                cell.Colspan = 7;
                                tablev.AddCell(cell);


                            }


                            document.Add(tablev);

                            #endregion
                        }

                        #region footer

                        PdfPTable Addterms = new PdfPTable(6);
                        Addterms.TotalWidth = 500f;
                        Addterms.LockedWidth = true;
                        float[] widthrerms = new float[] { 1.2f, 6.2f, 2f, 2.2f, 2f, 2.7f };
                        Addterms.SetWidths(widthrerms);

                        if (RCM == true)
                        {



                            // by rajesh on 09-02-2023 ticket no:011584

                            cell = new PdfPCell(new Phrase(" GST ON RCM METHOD & GST TO BE REMITTED BY THE RECIEVER OF SERVICE ", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            cell.BorderWidthBottom = .2f;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.FixedHeight = 20;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);


                            cell = new PdfPCell(new Phrase("TOTAL AMOUNT PAYABLE TO THE AGENCY WITHOUT GST :  " + (totalamount - (PFAmt + ESIAmt)).ToString("#,##0.00") + " /-", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 1;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            cell.BorderWidthBottom = .2f;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.FixedHeight = 20;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }



                        if (HSNNo.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("Registration No  ", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            // Addterms.AddCell(cell);
                        }

                        if (CmpEsino.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("ESI No  " + CmpEsino, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }

                        if (CmpPFNo.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("EPF No. " + CmpPFNo, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }

                        if (PANNO.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("PAN NO " + PANNO, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }

                        if (SACCode.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("SAC CODE " + SACCode, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }

                        if (GSTNO.Length > 0)
                        {
                            cell = new PdfPCell(new Phrase("GST " + GSTNO, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }


                        PdfPCell custDet6 = new PdfPCell();
                        Paragraph p6 = new Paragraph();
                        p6.Add(new Phrase("Please Note -", FontFactory.GetFont(FontStyle, font, Font.BOLD | Font.UNDERLINE, BaseColor.BLACK)));
                        p6.Add(new Phrase("1. Payment is to be made within 7 days of presentation of Invoice.", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        custDet6.AddElement(p6);
                        custDet6.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                        custDet6.BorderWidthBottom = 0;
                        custDet6.Colspan = 6;
                        custDet6.BorderWidthLeft = .2f;
                        custDet6.BorderWidthRight = .2f;
                        custDet6.BorderWidthTop = 0;
                        custDet6.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(custDet6);



                        cell = new PdfPCell(new Phrase("2.Payment Through Bank DD or Cheque favouring " + companyName, FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        if (BankAcNumber.Length > 0)
                        {

                            cell = new PdfPCell(new Phrase("BANK ACCOUNT :" + BankName + " ACCOUNT NO :" + BankAcNumber + "  " + "IFSC CODE :" + IFSCCode, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                            cell.HorizontalAlignment = 0;
                            cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                            cell.BorderWidthBottom = 0;
                            cell.BorderWidthTop = 0;
                            cell.BorderWidthRight = .2f;
                            cell.BorderWidthLeft = .2f;
                            cell.Colspan = 6;
                            cell.BorderColor = BaseColor.BLACK;
                            Addterms.AddCell(cell);
                        }

                        cell = new PdfPCell(new Phrase("3.By law you are instructed to furnish the details of any deduction from Amount In Invoice", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("4.Delay payments will attract Intrest @ 18% PA.", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("5.Any  Clarification  Please Contact  (Admin / Accounts)  -  080 -25427394 / 9606073914.", FontFactory.GetFont(FontStyle, font, Font.NORMAL, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = .2f;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);


                        cell = new PdfPCell(new Phrase("For " + companyName, FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_TOP;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.FixedHeight = 80;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = 0;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 6;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("AUTHORIZED SIGNATORY", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = .2f;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = 0;
                        cell.BorderWidthLeft = .2f;
                        cell.Colspan = 3;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        cell = new PdfPCell(new Phrase("BILL RECEIVED BY WITH SEAL & DATE", FontFactory.GetFont(FontStyle, font, Font.BOLD, BaseColor.BLACK)));
                        cell.HorizontalAlignment = 0;
                        cell.VerticalAlignment = Element.ALIGN_BOTTOM;
                        cell.BorderWidthBottom = .2f;
                        cell.BorderWidthTop = 0;
                        cell.BorderWidthRight = .2f;
                        cell.BorderWidthLeft = 0;
                        cell.Colspan = 3;
                        cell.BorderColor = BaseColor.BLACK;
                        Addterms.AddCell(cell);

                        document.Add(Addterms);

                        #endregion


                        #endregion

                        #endregion
                    }
                }
                document.Close();

                string filename = "Invoice.pdf";

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=\"" + filename + "\"");
                Response.Buffer = true;
                Response.Clear();
                Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
                Response.OutputStream.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
            }


        }

        public string AmountInWords(decimal GrandTotal)
        {
            string Inwords = "";

            string GTotal = GrandTotal.ToString("0.00");
            string[] arr = GTotal.ToString().Split("."[0]);
            string inwords = "";
            string rupee = (arr[0]);
            string paise = "";
            if (arr.Length == 2)
            {
                if (arr[1].Length > 0 && arr[1] != "00")
                {
                    paise = (arr[1]);
                }
            }

            if (paise != "0.00" && paise != "0" && paise != "")
            {
                int I = Int16.Parse(paise);
                string p = NumberToEnglish.Instance.NumbersToWordsDecimal(I, true);
                paise = p;
                rupee = NumberToEnglish.Instance.NumbersToWordsDecimal(Convert.ToInt64(arr[0]), false);
                inwords = " Rupees " + rupee + " and " + paise + " Paise Only";

            }
            else
            {
                rupee = NumberToEnglish.Instance.NumbersToWords(Convert.ToInt64(arr[0]), true);
                inwords = " Rupees " + rupee + " Only";
            }

            Inwords = inwords;

            return Inwords;

        }



    }
}
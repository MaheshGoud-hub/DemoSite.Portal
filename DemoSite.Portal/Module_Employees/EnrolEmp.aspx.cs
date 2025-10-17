using System;
using System.Collections;
using System.Data;
using System.Web.UI.WebControls;
using RestSharp;
using Newtonsoft.Json;
using DemoSite.Portal.DAL;
using System.Net;
using System.Web.UI;
using System.Web.Services;
using System.Threading.Tasks;
using System.Text;
using System.Net.Http;
using Org.BouncyCastle.Ocsp;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace DemoSite.Portal.Module_Employees
{
    public partial class EnrolEmp : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        AadharValidation av = new AadharValidation();


        string username = "";
        protected void Page_Init(object sender, EventArgs e)
        {
            this.Wizard1.StepNextButtonText = "Next";
            this.Wizard1.FinishPreviousButtonText = "Back";
            this.Wizard1.StepPreviousButtonText = "Back";
            this.Wizard1.FinishCompleteButtonText = "Proceed";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                username = Session["UserId"].ToString();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }


            Wizard1.PreRender += new EventHandler(Wizard1_PreRender);

            if (!IsPostBack)
            {
                txtID.Text = LoadMaxEmpid();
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
        protected void Wizard1_PreRender(object sender, EventArgs e)
        {
            Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
            SideBarList.DataSource = Wizard1.WizardSteps;
            SideBarList.DataBind();

        }
        public string LoadMaxEmpid()
        {

            string SqlqryForEmpid = "select Max(right(empid,6)) as Empid From KYCVerfDetails where EmpType='New' ";
            System.Data.DataTable dtForEmpid = config.ExecuteAdaptorAsyncWithQueryParams(SqlqryForEmpid).Result;
            int Empid = 1;

            if (dtForEmpid.Rows.Count > 0)
            {
                if (String.IsNullOrEmpty(dtForEmpid.Rows[0]["Empid"].ToString()) == false)
                {
                    Empid = int.Parse(dtForEmpid.Rows[0]["Empid"].ToString()) + 1;
                }
            }


            return "TMP" + (Empid).ToString("000000");
        }
        protected string GetClassForWizardStep(object wizardStep)
        {
            WizardStep step = wizardStep as WizardStep;

            if (step == null)
            {
                return "";
            }
            int stepIndex = Wizard1.WizardSteps.IndexOf(step);

            if (stepIndex < Wizard1.ActiveStepIndex)
            {
                return "prevStep";
            }
            else if (stepIndex > Wizard1.ActiveStepIndex)
            {
                return "nextStep";
            }
            else
            {
                return "currentStep";
            }
        }

        [WebMethod]
        public static string AadhaarValCheck(string AadhaarNo)
        {


            AppConfiguration config = new AppConfiguration();

            string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycaadhaar where AadhaarCardNo='" + AadhaarNo + "'";
            DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

            var Status = "";

            if (dtn.Rows.Count > 0)
            {

                Status = dtn.Rows[0]["Status"].ToString();
            }


            return Status;


        }

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(500);

            Wizard1.Style.Add("display", "block");
            tblempdetails.Style.Add("display", "block");

            dvAadhaarVerifiedalert.Visible = false;
            lblAadhaarVerified.Visible = false;

            if (rdbOld.Checked)
            {
                if (rdbWithAadhaar.Checked)
                {
                    if (txtID.Text.Length == 0)
                    {

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please select employee ID/Name','warning');", true);
                        return;

                    }
                }
            }


            if (txtAadharcardNo.Text.Length == 0)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please enter Aadhaar Card Number','warning');", true);
                return;

            }

            if (txtAadharcardNo.Text.Length < 12)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please fill 12 digit valid Aadhaar Number','warning');", true);
                return;
            }



            bool isValid = av.Validate(txtAadharcardNo.Text);

            if (isValid == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Aadhaar Number entered is not valid','warning');", true);
                return;
            }
            else
            {

                string Empid = "";

                if (rdbNew.Checked == true)
                {
                    txtID.Text = LoadMaxEmpid();
                    Empid = txtID.Text;
                }

                if (rdbOld.Checked == true)
                {
                    // Empid = GetFameEmpid();
                    Empid = txtID.Text;

                }



                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
                var AadhaarNumber = '"' + txtAadharcardNo.Text + '"';

                string SPGetAadhaarUrl = "KYCRespUpdation";
                Hashtable htGetAadhaarUrl = new Hashtable();
                htGetAadhaarUrl.Add("@Type", "GetKYCAPIUrl");
                DataTable dtGetAadhaarUrl = config.ExecuteAdaptorAsyncWithParams(SPGetAadhaarUrl, htGetAadhaarUrl).Result;

                var AadhaarOTPUrl = "";
                var Token = "";


                if (dtGetAadhaarUrl.Rows.Count > 0)
                {
                    AadhaarOTPUrl = dtGetAadhaarUrl.Rows[0]["AadhaarOTPUrl"].ToString();
                    Token = dtGetAadhaarUrl.Rows[0]["BearerToken"].ToString();
                }

                var client = new RestClient(AadhaarOTPUrl);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", Token);
                var body = @"" + "\n" +
                @"    {" + "\n" +
                @"        ""id_number"":" + AadhaarNumber + "" + "\n" +
                @"    }";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                var content = response.Content;
                Console.WriteLine("Response: " + content);

                if (content.Length > 0)
                {

                    AadharOTPResponse resp = JsonConvert.DeserializeObject<AadharOTPResponse>(content);
                    string msg = resp.message;


                    var EmpType = "";

                    if (rdbNew.Checked == true)
                    {
                        EmpType = "New";
                    }

                    if (rdbOld.Checked == true)
                    {
                        EmpType = "Old";
                    }

                    if (msg == "OTP Sent.")
                    {
                        VOTPText.Visible = true;
                        lblOTPSuccessAlert.Visible = true;
                        lblOTPFailureAlert.Visible = false;
                        dvfailuealert.Visible = false;
                        dvsuccessalert.Visible = true;

                        string SPname = "KYCRespUpdation";
                        Hashtable htn = new Hashtable();
                        htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
                        htn.Add("@client_id", resp.data.client_id);
                        htn.Add("@AadharOTPResp", content);
                        htn.Add("@Type", "AadhaarOTPResp");
                        htn.Add("@Empid", Empid);
                        htn.Add("@EmpType", EmpType);

                        int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

                        if (status > 0)
                        {
                            POTPValidate.Visible = true;
                        }

                       // BtnPdfAadhar.Visible = false;

                    }
                    else
                    {

                        if (msg == "None or invalid mobile number.")
                        {
                            msg = "Mobile number is not linked to Aadhaar number.";
                        }

                        VOTPText.Visible = true;
                        lblOTPSuccessAlert.Visible = false;
                        lblOTPFailureAlert.Visible = true;
                        lblOTPFailureAlert.Text = "Alert : " + msg;
                        dvfailuealert.Visible = true;
                        dvsuccessalert.Visible = false;

                    }
                }

            }
        }

        protected void btnValidateOTP_Click(object sender, EventArgs e)
        {

            try
            {


                System.Threading.Thread.Sleep(500);

                if (txtOTP.Text.Length == 0)
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter OTP','warning');", true);
                    return;

                }



                string qry = "select Client_id,empid from KYCAadhaar where AadhaarCardNo='" + txtAadharcardNo.Text + "'";
                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

                if (dt.Rows.Count > 0)
                {
                    string Client_id = '"' + dt.Rows[0]["Client_id"].ToString() + '"';


                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
                    var OTP = '"' + txtOTP.Text + '"';

                    string SPGetAadhaarUrl = "KYCRespUpdation";
                    Hashtable htGetAadhaarUrl = new Hashtable();
                    htGetAadhaarUrl.Add("@Type", "GetKYCAPIUrl");
                    DataTable dtGetAadhaarUrl = config.ExecuteAdaptorAsyncWithParams(SPGetAadhaarUrl, htGetAadhaarUrl).Result;

                    var AadhaarVerifyUrl = "";
                    var Token = "";


                    if (dtGetAadhaarUrl.Rows.Count > 0)
                    {
                        AadhaarVerifyUrl = dtGetAadhaarUrl.Rows[0]["AadhaarVerifyUrl"].ToString();
                        Token = dtGetAadhaarUrl.Rows[0]["BearerToken"].ToString();
                    }

                    var client = new RestClient(AadhaarVerifyUrl);
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", Token);
                    var body = @"{" + "\n" +
                    @"    ""otp"":" + OTP + "," + "\n" +
                    @"    ""client_id"":" + Client_id + "" + "\n" +
                    @"}";
                    request.AddParameter("application/json", body, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);
                    var content = response.Content;
                    Console.WriteLine("Response: " + content);

                    if (content.Length > 0)
                    {

                        AadhaarValidationResp resp2 = JsonConvert.DeserializeObject<AadhaarValidationResp>(content);
                        string msg2 = resp2.message_code;
                        string msg3 = resp2.message;
                        var verificationstatus = "NO";


                        if (msg2 == "success")
                        {
                            VAadharText.Visible = true;
                            lblAadharFailureAlert.Visible = false;
                            dvvfailure.Visible = false;
                            lblAadharFailureAlert.Text = "";
                            verificationstatus = "YES";

                            string SPname = "KYCRespUpdation";
                            Hashtable htn = new Hashtable();
                            htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
                            htn.Add("@AadhaarValidationResp", content);
                            htn.Add("@Type", "AadhaarValidationResp");
                            htn.Add("@Verified_By", username);
                            htn.Add("@VerificationStatus", verificationstatus);
                            int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

                            if (status > 0)
                            {
                                dvAadharDetails.Visible = true;


                                lblFnameV.Text = resp2.data.full_name;
                                lblAadharNoV.Text = resp2.data.aadhaar_number;
                                //lblDOBV.Text = resp2.data.dob;

                                DateTime oDT = DateTime.ParseExact(resp2.data.dob, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                                lblDOBV.Text = oDT.ToString("dd-MM-yyyy");

                                lblGenderV.Text = resp2.data.gender;
                                lblAddressV.Text = resp2.data.address.house + " " + resp2.data.address.loc + " " + resp2.data.address.vtc + " " + resp2.data.address.loc + " " + resp2.data.address.dist + " " + resp2.data.address.state + " " + resp2.data.address.country + " " + resp2.data.zip;
                                lblcareofV.Text = resp2.data.care_of;
                                string imageUrl = resp2.data.profile_image;

                                byte[] bytes = Convert.FromBase64String(imageUrl);
                                string b64img = Convert.ToBase64String(bytes);
                                imgphoto.ImageUrl = "data:image/jpeg;base64," + b64img;

                                if (rdbOld.Checked)
                                {
                                    string qryw = "select (isnull(e.empfname,'')+ ' '+isnull(e.empmname,'') + ' '+ isnull(e.emplname,'')) as Empfname,isnull(epd.AadharCardNo,'') as AadharCardNo,e.EmpDtofBirth,e.EmpFatherName,e.EmpSex,(e.peLmark+'\n'+e.pePostoffice+'\n'+e.pepincode+'\n'+e.pePostoffice+'\n'+e.pepincode) as address from empdetails e  inner join empproofdetails epd on epd.empid=e.empid left join Cities C on C.cityID=e.pecity where e.empid='" + txtID.Text + "' ";
                                    DataTable dtw = config.ExecuteAdaptorAsyncWithQueryParams(qryw).Result;
                                    string Name = "";
                                    string Aadharno = "";
                                    string gender = "";
                                    string Address = "";
                                    string Careof = "";
                                    if (dtw.Rows.Count > 0)
                                    {
                                        Name = dtw.Rows[0]["Empfname"].ToString();
                                        Aadharno = dtw.Rows[0]["AadharCardNo"].ToString();

                                        if (String.IsNullOrEmpty(dtw.Rows[0]["EmpDtofBirth"].ToString()) == false)
                                        {

                                            lblDOBFV.Text = DateTime.Parse(dtw.Rows[0]["EmpDtofBirth"].ToString()).ToString("dd/MM/yyyy");
                                            if (lblDOBFV.Text == "01/01/1900")
                                            {
                                                lblDOBFV.Text = "";
                                            }

                                        }
                                        else
                                        {
                                            lblDOBFV.Text = "";
                                        }
                                        gender = dtw.Rows[0]["EmpSex"].ToString();
                                        Address = dtw.Rows[0]["address"].ToString();
                                        Careof = dtw.Rows[0]["EmpFatherName"].ToString();




                                        lblFameNameH.Visible = true;
                                        lblFameNameV.Visible = true;
                                        lblfameAadharno.Visible = true;
                                        lblfameaadharnoN.Visible = true;
                                        lblfameDodH.Visible = true;
                                        lblDOBFV.Visible = true;
                                        lblGenderFH.Visible = true;
                                        lblGenderFV.Visible = true;
                                        lblAddressFH.Visible = true;
                                        lblAddressFV.Visible = true;
                                        lblCareofFH.Visible = true;
                                        lblcareofFV.Visible = true;


                                        lblFameNameV.Text = Name;
                                        lblfameaadharnoN.Text = Aadharno;
                                        lblGenderFV.Text = gender;
                                        lblAddressFV.Text = Address;
                                        lblcareofFV.Text = Careof;
                                    }

                                    string qryv = "Update empproofdetails set AadharCardNo='" + txtAadharcardNo.Text + "',AadharCardName='" + resp2.data.full_name + "' where empid='" + txtID.Text + "' ";
                                    int statusv = config.ExecuteNonQueryWithQueryAsync(qryv).Result;
                                }

                                POTPValidate.Visible = false;
                                VOTPText.Visible = false;

                                // txtAadhaartoUAN.Text = txtAadharcardNo.Text;

                            }
                           // BtnPdfAadhar.Visible = true;

                        }

                        else
                        {
                            VAadharText.Visible = true;
                            lblAadharFailureAlert.Visible = true;
                            dvvfailure.Visible = true;
                            lblAadharFailureAlert.Text = msg3;
                            dvAadharDetails.Visible = false;

                            string SPname = "KYCRespUpdation";
                            Hashtable htn = new Hashtable();
                            htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
                            htn.Add("@AadhaarValidationResp", content);
                            htn.Add("@Type", "AadhaarValidationResp");
                            htn.Add("@Verified_By", username);
                            htn.Add("@VerificationStatus", verificationstatus);

                            int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {


            }

        }

        //protected void BtnPdfAadhar_Click(object sender, EventArgs e)
        //{
        //    #region
        //    try
        //    {

        //        System.Threading.Thread.Sleep(500);

        //        var AadharNumber = txtAadharcardNo.Text;
        //        // if (Request.QueryString["AadhaarNo"] != null)
        //        {

        //            string qryn = "select AadhaarCardNo,AadhaarValidationResp from KYCVerfDetails where AadhaarCardNo='" + AadharNumber + "'";
        //            DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;


        //            string qryn1 = "select FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycaadhaar where AadhaarCardNo='" + AadharNumber + "'";
        //            DataTable dtn1 = config.ExecuteAdaptorAsyncWithQueryParams(qryn1).Result;

        //            string DateTime1 = "";

        //            if (dtn1.Rows.Count > 0)
        //            {
        //                DateTime1 = dtn1.Rows[0]["VerifiedOn"].ToString();
        //            }


        //            if (dtn.Rows.Count > 0)
        //            {
        //                var avr = dtn.Rows[0]["AadhaarValidationResp"].ToString();


        //                if (avr.Length > 0)
        //                {
        //                    AadhaarValidationResp resp2 = JsonConvert.DeserializeObject<AadhaarValidationResp>(avr);


        //                    DateTime oDT = DateTime.ParseExact(resp2.data.dob, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        //                    //oDT.ToString("dd-MM-yyyy");

        //                    int Fontsize = 12;
        //                    string fontsyle = "Calibri";


        //                    MemoryStream ms = new MemoryStream();
        //                    Document document = new Document(PageSize.A4);
        //                    var writer = PdfWriter.GetInstance(document, ms);
        //                    document.Open();
        //                    BaseFont bf = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

        //                    string imagepath = Server.MapPath("~/assets/KYC/Aadhaar_Logo.png");
        //                    #region

        //                    PdfPTable tablesnewone = new PdfPTable(5);
        //                    tablesnewone.TotalWidth = 500f;
        //                    tablesnewone.LockedWidth = true;
        //                    float[] width = new float[] { 2f, 2f, 2f, 2f, 2f };
        //                    tablesnewone.SetWidths(width);

        //                    if (File.Exists(imagepath))
        //                    {
        //                        iTextSharp.text.Image gif2 = iTextSharp.text.Image.GetInstance(imagepath);
        //                        gif2.Alignment = (iTextSharp.text.Image.ALIGN_LEFT | iTextSharp.text.Image.UNDERLYING);
        //                        gif2.ScalePercent(25f);
        //                        gif2.SetAbsolutePosition(250f, 760f);
        //                        document.Add(gif2);
        //                    }

        //                    PdfPCell cellHead1 = new PdfPCell(new Phrase("", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellHead1.HorizontalAlignment = 1;
        //                    cellHead1.Colspan = 5;
        //                    cellHead1.Border = 0;
        //                    cellHead1.FixedHeight = 50;

        //                    cellHead1.PaddingBottom = 15;
        //                    tablesnewone.AddCell(cellHead1);

        //                    PdfPCell cellHead = new PdfPCell(new Phrase("User Details From Aadhaar Card", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellHead.HorizontalAlignment = 1;
        //                    cellHead.Colspan = 5;
        //                    cellHead.Border = 0;
        //                    tablesnewone.AddCell(cellHead);

        //                    PdfPCell cellmuster = new PdfPCell(new Phrase("Below Aadhaar Details are fetched from UIDAI:", FontFactory.GetFont(fontsyle, 13, Font.BOLD, BaseColor.BLACK)));
        //                    cellmuster.HorizontalAlignment = 1;
        //                    cellmuster.Colspan = 5;
        //                    cellmuster.Border = 0;
        //                    tablesnewone.AddCell(cellmuster);

        //                    PdfPCell cellRule32 = new PdfPCell(new Phrase("(Unique Indentification Authority of India)", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellRule32.HorizontalAlignment = 1;
        //                    cellRule32.Colspan = 5;
        //                    cellRule32.Border = 0;
        //                    tablesnewone.AddCell(cellRule32);


        //                    PdfPCell cellHead2 = new PdfPCell(new Phrase("", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellHead2.HorizontalAlignment = 1;
        //                    cellHead2.Colspan = 5;
        //                    cellHead2.Border = 0;
        //                    cellHead2.PaddingBottom = 15;
        //                    tablesnewone.AddCell(cellHead2);


        //                    PdfPCell nameofmine = new PdfPCell(new Phrase("Full Name ", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    nameofmine.HorizontalAlignment = 0;
        //                    nameofmine.Colspan = 1;
        //                    nameofmine.Border = 0;
        //                    nameofmine.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(nameofmine);

        //                    PdfPCell namemine = new PdfPCell(new Phrase(resp2.data.full_name, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    namemine.HorizontalAlignment = 0;
        //                    namemine.Colspan = 4;
        //                    namemine.Border = 0;
        //                    namemine.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(namemine);

        //                    PdfPCell cell1 = new PdfPCell(new Phrase("Aadhaar Number", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cell1.HorizontalAlignment = 0;
        //                    cell1.Colspan = 1;
        //                    cell1.Border = 0;
        //                    cell1.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cell1);

        //                    PdfPCell cellIDNO = new PdfPCell(new Phrase(resp2.data.aadhaar_number, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellIDNO.HorizontalAlignment = 0;
        //                    cellIDNO.Colspan = 4;
        //                    cellIDNO.Border = 0;
        //                    cellIDNO.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellIDNO);

        //                    string imageUrl = resp2.data.profile_image;

        //                    byte[] imageBytes = null;
        //                    imageBytes = Convert.FromBase64String(imageUrl);


        //                    iTextSharp.text.Image gif22 = iTextSharp.text.Image.GetInstance(imageBytes);
        //                    gif22.Alignment = (iTextSharp.text.Image.ALIGN_LEFT | iTextSharp.text.Image.UNDERLYING);
        //                    gif22.ScalePercent(50f);
        //                    gif22.SetAbsolutePosition(450f, 580f);
        //                    document.Add(gif22);





        //                    PdfPCell cell2 = new PdfPCell(new Phrase("Date of Birth", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cell2.HorizontalAlignment = 0;
        //                    cell2.Colspan = 1;
        //                    cell2.Border = 0;
        //                    cell2.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cell2);

        //                    PdfPCell cellfathername = new PdfPCell(new Phrase(oDT.ToString("dd-MM-yyyy"), FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellfathername.HorizontalAlignment = 0;
        //                    cellfathername.Colspan = 4;
        //                    cellfathername.Border = 0;
        //                    cellfathername.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellfathername);

        //                    PdfPCell cell3 = new PdfPCell(new Phrase("Gender", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cell3.HorizontalAlignment = 0;
        //                    cell3.Colspan = 1;
        //                    cell3.Border = 0;
        //                    cell3.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cell3);

        //                    PdfPCell celldoj = new PdfPCell(new Phrase(resp2.data.gender, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    celldoj.HorizontalAlignment = 0;
        //                    celldoj.Colspan = 4;
        //                    celldoj.Border = 0;
        //                    celldoj.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(celldoj);

        //                    PdfPCell cell4 = new PdfPCell(new Phrase("Address", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cell4.HorizontalAlignment = 0;
        //                    cell4.Colspan = 1;
        //                    cell4.Border = 0;
        //                    cell4.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cell4);

        //                    PdfPCell cellnature = new PdfPCell(new Phrase(resp2.data.address.house + " " + resp2.data.address.loc + " " + resp2.data.address.vtc + " " + resp2.data.address.loc + " " + resp2.data.address.dist + " " + resp2.data.address.state + " " + resp2.data.address.country + " " + resp2.data.zip, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellnature.HorizontalAlignment = 0;
        //                    cellnature.Colspan = 4;
        //                    cellnature.Border = 0;
        //                    cellnature.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellnature);

        //                    PdfPCell cell5 = new PdfPCell(new Phrase("C/O", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cell5.HorizontalAlignment = 0;
        //                    cell5.Colspan = 1;
        //                    cell5.Border = 0;
        //                    cell5.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cell5);

        //                    PdfPCell cellmt = new PdfPCell(new Phrase(resp2.data.care_of, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellmt.HorizontalAlignment = 0;
        //                    cellmt.Colspan = 4;
        //                    cellmt.Border = 0;
        //                    cellmt.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellmt);


        //                    cellmt = new PdfPCell(new Phrase("\n\n", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellmt.HorizontalAlignment = 0;
        //                    cellmt.Colspan = 5;
        //                    cellmt.Border = 0;
        //                    cellmt.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellmt);

        //                    PdfPCell cellmonth = new PdfPCell(new Phrase("Verified By", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellmonth.HorizontalAlignment = 0;
        //                    cellmonth.Colspan = 1;
        //                    cellmonth.Border = 0;
        //                    cellmonth.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellmonth);

        //                    PdfPCell cellnoofdaysemployed = new PdfPCell(new Phrase(username, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellnoofdaysemployed.HorizontalAlignment = 0;
        //                    cellnoofdaysemployed.Border = 0;
        //                    cellnoofdaysemployed.Colspan = 1;
        //                    cellnoofdaysemployed.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellnoofdaysemployed);

        //                    cellnoofdaysemployed = new PdfPCell(new Phrase("", FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellnoofdaysemployed.HorizontalAlignment = 0;
        //                    cellnoofdaysemployed.Border = 0;
        //                    cellnoofdaysemployed.Colspan = 1;
        //                    cellnoofdaysemployed.SetLeading(0f, 2f);
        //                    //tablesnewone.AddCell(cellnoofdaysemployed);

        //                    PdfPCell cellnoodayslaid = new PdfPCell(new Phrase(" Verified On", FontFactory.GetFont(fontsyle, Fontsize, Font.BOLD, BaseColor.BLACK)));
        //                    cellnoodayslaid.HorizontalAlignment = 0;
        //                    cellnoodayslaid.Border = 0;
        //                    cellnoodayslaid.Colspan = 1;
        //                    cellnoodayslaid.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellnoodayslaid);

        //                    PdfPCell cellnoofdaysnotemployed = new PdfPCell(new Phrase(DateTime1, FontFactory.GetFont(fontsyle, Fontsize, Font.NORMAL, BaseColor.BLACK)));
        //                    cellnoofdaysnotemployed.HorizontalAlignment = 0;
        //                    cellnoofdaysnotemployed.Colspan = 2;
        //                    cellnoofdaysnotemployed.Border = 0;
        //                    cellnoofdaysnotemployed.SetLeading(0f, 2f);
        //                    tablesnewone.AddCell(cellnoofdaysnotemployed);


        //                    document.Add(tablesnewone);

        //                    #endregion Basic Information of the Employee



        //                    string filename = resp2.data.full_name + "/Aadhaar Verified.pdf";

        //                    document.Close();
        //                    Response.ContentType = "application/pdf";
        //                    Response.AddHeader("content-disposition", "attachment;filename=" + filename);
        //                    Response.Buffer = true;
        //                    Response.Clear();
        //                    Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
        //                    Response.OutputStream.Flush();
        //                    Response.End();

        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //    #endregion

        //}

        protected void btnVerifyPAN_Click(object sender, EventArgs e)
        {
            //System.Threading.Thread.Sleep(500);

            //dvPANVerifiedalert.Visible = false;
            //lblPANVerified.Visible = false;

            //if (rdbOld.Checked)
            //{
            //    if (rdbWithAadhaar.Checked)
            //    {
            //        if (txtID.Text.Length == 0)
            //        {

            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please select employee ID/Name','warning');", true);
            //            return;

            //        }
            //    }
            //}


            //if (rdbNew.Checked)
            //{
            //    if (txtAadharcardNo.Text.Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter Aadhaar Card Number','warning');", true);
            //        Wizard1.ActiveStepIndex = 0;
            //        txtAadharcardNo.Focus();
            //        return;
            //    }
            //}


            //if (txtPAN.Text.Length == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter PAN Card Number','warning');", true);
            //    return;
            //}


            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            //var PAN = '"' + txtPAN.Text + '"';


            //string SPGetAadhaarUrl = "KYCRespUpdation";
            //Hashtable htGetAadhaarUrl = new Hashtable();
            //htGetAadhaarUrl.Add("@Type", "GetKYCAPIUrl");
            //DataTable dtGetAadhaarUrl = config.ExecuteAdaptorAsyncWithParams(SPGetAadhaarUrl, htGetAadhaarUrl).Result;

            //var PANVerifyUrl = "";
            //var Token = "";

            //if (dtGetAadhaarUrl.Rows.Count > 0)
            //{
            //    PANVerifyUrl = dtGetAadhaarUrl.Rows[0]["PANVerifyUrl"].ToString();
            //    Token = dtGetAadhaarUrl.Rows[0]["BearerToken"].ToString();
            //}

            //var client = new RestClient(PANVerifyUrl);
            //client.Timeout = -1;
            //var request = new RestRequest(Method.POST);

            //request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Authorization", Token);
            //var body = @"" + "\n" +
            //@"    {" + "\n" +
            //@"        ""id_number"":" + PAN + "" + "\n" +
            //@"    }";
            //request.AddParameter("application/json", body, ParameterType.RequestBody);
            //IRestResponse response = client.Execute(request);
            //var content = response.Content;
            //Console.WriteLine("Response: " + content);

            //var verificationstatus = "NO";
            //var EmpType = "";
            //var Empid = "";

            //if (rdbNew.Checked == true)
            //{
            //    EmpType = "New";
            //}

            //if (rdbOld.Checked == true)
            //{
            //    EmpType = "Old";
            //    Empid = GetFameEmpid();
            //}

            //if (content.Length > 0)
            //{

            //    PANResponse resp = JsonConvert.DeserializeObject<PANResponse>(content);
            //    string msg = resp.message_code;
            //    string errormsg = resp.message;

            //    if (msg == "success")
            //    {
            //        verificationstatus = "YES";



            //        string SPname = "KYCRespUpdation";
            //        Hashtable htn = new Hashtable();
            //        htn.Add("@PANNo", txtPAN.Text);
            //        htn.Add("@PANResponse", content);
            //        htn.Add("@Type", "PANResponse");
            //        htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
            //        htn.Add("@Verified_By", username);
            //        htn.Add("@VerificationStatus", verificationstatus);
            //        htn.Add("@EmpType", EmpType);
            //        htn.Add("@Empid", Empid);
            //        int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

            //        if (status > 0)
            //        {
            //            lblPANV.Text = resp.data.pan_number;
            //            lblPANFnameV.Text = resp.data.full_name;
            //            tbpan1.Visible = true;
            //            tbpan2.Visible = true;
            //            imgsuccess.Visible = true;

            //            dvPAN.Visible = false;
            //            lblPanWarning.Visible = false;
            //            lblPanWarning.Text = "";

            //            if (rdbOld.Checked)
            //            {
            //                string qryv = "Update empproofdetails set PanCardNo='" + txtPAN.Text + "',PanCardName='" + resp.data.full_name + "' where empid='" + GetFameEmpid() + "' ";
            //                int statusv = config.ExecuteNonQueryWithQueryAsync(qryv).Result;
            //            }
            //        }
            //        else
            //        {
            //            tbpan1.Visible = false;
            //            tbpan2.Visible = false;
            //            imgsuccess.Visible = false;

            //            dvPAN.Visible = false;
            //            lblPanWarning.Visible = false;
            //            lblPanWarning.Text = "";
            //        }
            //    }
            //    else
            //    {
            //        dvPAN.Visible = true;
            //        lblPanWarning.Visible = true;
            //        lblPanWarning.Text = errormsg;

            //        tbpan1.Visible = false;
            //        tbpan2.Visible = false;
            //        imgsuccess.Visible = false;

            //        string SPname = "KYCRespUpdation";
            //        Hashtable htn = new Hashtable();
            //        htn.Add("@PANNo", txtPAN.Text);
            //        htn.Add("@PANResponse", content);
            //        htn.Add("@Type", "PANResponse");
            //        htn.Add("@Verified_By", username);
            //        htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
            //        htn.Add("@VerificationStatus", verificationstatus);
            //        htn.Add("@EmpType", EmpType);
            //        int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

            //    }
            //}
        }

        protected void btnTemp_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(500);

            if (rdbNew.Checked)
            {
                string qry = "select isnull(AadhaarVerfStatus,'NO') as AadhaarVerfStatus from KYCVerfDetails where AadhaarCardNo='" + txtAadharcardNo.Text + "'";
                DataTable dtqryn = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

                var AadhaarVerfStatus = "NO";

                if (dtqryn.Rows.Count > 0)
                {
                    AadhaarVerfStatus = dtqryn.Rows[0]["AadhaarVerfStatus"].ToString();


                    if (AadhaarVerfStatus == "NO")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Aadhaar Card verification is mandatory','warning');", true);
                        Wizard1.Style.Add("display", "block");
                        tblempdetails.Style.Add("display", "block");
                        txtAadharcardNo.Focus();
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Aadhaar Card verification is mandatory','warning');", true);
                    Wizard1.Style.Add("display", "block");
                    tblempdetails.Style.Add("display", "block");
                    txtAadharcardNo.Focus();
                    return;
                }
            }

            int step = Wizard1.WizardSteps.IndexOf(this.WizardStep1);
            Wizard1.Style.Add("display", "block");


            if (step == 0)
            {
                Wizard1.ActiveStepIndex = 1;
                tblempdetails.Style.Add("display", "block");
            }


            if (step == 1)
            {
                Wizard1.ActiveStepIndex = 2;
                tblempdetails.Style.Add("display", "block");

            }

            if (step == 2)
            {
                Wizard1.ActiveStepIndex = 3;
                tblempdetails.Style.Add("display", "block");

            }
        }


        private async Task VerifyBankAccount()
        {

            var BankACNo = '"' + txtBankacV.Text + '"';
            var IFSC = '"' + txtIFSCV.Text + '"';

            string SPGetBankAuthorizeUrl = "KYCRespUpdation";
            Hashtable htGetBankAuthorizeUrl = new Hashtable();
            htGetBankAuthorizeUrl.Add("@Type", "GetKYCAPIUrl");
            DataTable dtGetBankAuthorizeUrl = config.ExecuteAdaptorAsyncWithParams(SPGetBankAuthorizeUrl, htGetBankAuthorizeUrl).Result;

            var BankVerifyUrl = "";
            var Token = "";

            if (dtGetBankAuthorizeUrl.Rows.Count > 0)
            {
                BankVerifyUrl = dtGetBankAuthorizeUrl.Rows[0]["BankVerifyUrl"].ToString();
                Token = dtGetBankAuthorizeUrl.Rows[0]["BearerToken"].ToString();
            }


            // Replace the API endpoint and authorization token with the correct values
            string apiUrl = BankVerifyUrl;
            string authToken = Token.Substring(7, Token.Length - 7);

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {authToken}");



                var body = @"{" + "\n" +
                @"	""id_number"": " + BankACNo + "," + "\n" +
                @"	""ifsc"": " + IFSC + "," + "\n" +
                @"  ""ifsc_details"":""true""" + "\n" +
                @"}";

                var content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    string contentoutput = responseContent;

                    if (contentoutput.Length > 0)
                    {
                        BankAccountResponse resp = JsonConvert.DeserializeObject<BankAccountResponse>(contentoutput);
                        bool status = resp.data.account_exists;


                        var Verificationstatus = "NO";

                        var EmpType = "";
                        var Empid = "";

                        if (rdbNew.Checked == true)
                        {
                            EmpType = "New";
                        }

                        if (rdbOld.Checked == true)
                        {
                            EmpType = "Old";
                            //Empid = GetFameEmpid();
                            Empid = txtID.Text;
                        }

                        string SPname = "";
                        Hashtable htn = null;

                        if (status == true)
                        {


                            Verificationstatus = "YES";

                            SPname = "KYCRespUpdation";
                            htn = new Hashtable();
                            htn.Add("@BankAccountNo", txtBankacV.Text);
                            htn.Add("@IFSC", txtIFSCV.Text);
                            htn.Add("@Type", "BankResponse");
                            htn.Add("@BankResponse", contentoutput);
                            htn.Add("@Empid", Empid);
                            htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
                            htn.Add("@Verified_By", username);
                            htn.Add("@VerificationStatus", Verificationstatus);
                            htn.Add("@EmpType", EmpType);

                            int stat1 = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

                            if (stat1 > 0)
                            {
                                string nameatBank = resp.data.full_name;
                                string BankName = resp.data.ifsc_details.bank_name;
                                string Branch = resp.data.ifsc_details.branch;
                                string City = resp.data.ifsc_details.city;
                                string Address = resp.data.ifsc_details.address;

                                lblBankV.Text = nameatBank;
                                lblBankNameV.Text = BankName;
                                lblBankBranchV.Text = Branch;
                                lblBankCityV.Text = City;
                                lblBankAddressV.Text = Address;
                                tbbank1.Visible = true;
                                tbbank2.Visible = true;
                                img1.Visible = true;

                                if (rdbOld.Checked)
                                {
                                    string qryv = "Update empdetails set EmpBankAcNo='" + txtBankacV.Text + "',EmpIFSCcode='" + txtIFSCV.Text + "',EmpbankBranchname='" + Branch + "' where empid='" + txtID.Text + "' ";
                                    int statusv = config.ExecuteNonQueryWithQueryAsync(qryv).Result;
                                }

                            }
                            else
                            {

                                dvBankDetails.Visible = false;
                                lblBankWarning.Visible = false;
                                lblBankWarning.Text = resp.data.remarks;

                            }

                        }
                        else
                        {
                            dvBankDetails.Visible = true;
                            lblBankWarning.Visible = true;
                            lblBankWarning.Text = resp.data.remarks;

                            tbbank2.Visible = false;
                            img1.Visible = false;
                            lblBankAuthentication.Visible = false;

                            SPname = "KYCRespUpdation";
                            htn.Add("@BankAccountNo", txtBankacV.Text);
                            htn.Add("@IFSC", txtIFSCV.Text);
                            htn.Add("@Type", "BankResponse");
                            htn.Add("@BankResponse", contentoutput);
                            htn.Add("@Empid", Empid);
                            htn.Add("@AadhaarCardNo", txtAadharcardNo.Text);
                            htn.Add("@Verified_By", username);
                            htn.Add("@VerificationStatus", Verificationstatus);
                            htn.Add("@EmpType", EmpType);
                            int stat1 = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

                        }
                    }
                }
                else
                {
                    string contentoutput = $"Verification failed. Status code: {response.StatusCode}";
                }
            }
        }
        protected void btnVerifyBankDetails_Click(object sender, EventArgs e)
        {

            System.Threading.Thread.Sleep(500);

            dvBankVerifiedalert.Visible = false;
            lblBankVerified.Visible = false;

            try
            {
                if (rdbOld.Checked)
                {
                    if (rdbWithAadhaar.Checked)
                    {
                        if (txtID.Text.Length == 0)
                        {

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please select employee ID/Name','warning');", true);
                            return;

                        }
                    }
                }

                if (rdbNew.Checked)
                {
                    if (txtAadharcardNo.Text.Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter Aadhaar Card Number','warning');", true);
                        Wizard1.ActiveStepIndex = 0;
                        txtAadharcardNo.Focus();
                        return;
                    }
                }

                if (txtBankacV.Text.Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter Bank Account Number','warning');", true);
                    Wizard1.Style.Add("display", "block");
                    return;
                }

                if (txtIFSCV.Text.Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter IFSC','warning');", true);
                    Wizard1.Style.Add("display", "block");
                    return;
                }


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;

                VerifyBankAccount().Wait();


            }
            catch (Exception ex)
            {

            }

        }

        protected void btnAddEmp_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddEmployee.aspx");
        }

        protected void OnFinishButtonClick(object sender, WizardNavigationEventArgs e)
        {

            if (rdbNew.Checked)
            {
                Response.Redirect("AddEmployee.aspx?AadhaarNo=" + txtAadharcardNo.Text, false);
            }
            else
            {
                Response.Redirect("ModifyEmployee.aspx?Empid=" + txtID.Text, false);

            }
        }

        public string GetFameEmpid()
        {
            string empid = "";

            if (txtID.Text.Length > 8)
            {
                empid = txtID.Text.Substring(0, txtID.Text.IndexOf("-")).Trim();
            }
            return empid;
        }

        public void AlreadyVerifiedAadharKYCDetails()
        {
            dvAadhaarVerifiedalert.Visible = false;
            lblAadhaarVerified.Visible = false;


            string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycaadhaar where AadhaarCardNo='" + txtAadharcardNo.Text + "'";
            DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

            if (dtn.Rows.Count > 0)
            {
                txtAadharcardNo.Text = dtn.Rows[0]["AadhaarCardNo"].ToString();

                if (dtn.Rows[0]["Status"].ToString() == "YES")
                {
                    var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                    var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                    dvAadhaarVerifiedalert.Visible = true;
                    lblAadhaarVerified.Text = "Aadhaar Card No: " + txtAadharcardNo.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Aadhaar click on Generate OTP ";
                    lblAadhaarVerified.Visible = true;
                    //BtnPdfAadhar.Visible = true;
                }
                else
                {
                    dvAadhaarVerifiedalert.Visible = false;
                    lblAadhaarVerified.Visible = false;

                }
            }
        }

        public void AlreadyVerifiedPANKYCDetails()
        {
            //dvPANVerifiedalert.Visible = false;
            //lblPANVerified.Visible = false;


            //string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycPAN where PANNo='" + txtPAN.Text + "'";
            //DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

            //if (dtn.Rows.Count > 0)
            //{
            //    txtPAN.Text = dtn.Rows[0]["PANNo"].ToString();

            //    if (dtn.Rows[0]["Status"].ToString() == "YES")
            //    {
            //        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
            //        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

            //        dvPANVerifiedalert.Visible = true;
            //        lblPANVerified.Text = "PAN Card No: " + txtPAN.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of PAN click on Verify PAN ";
            //        lblPANVerified.Visible = true;
            //    }
            //    else
            //    {
            //        dvPANVerifiedalert.Visible = false;
            //        lblPANVerified.Visible = false;

            //    }
            //}
        }

        public void AlreadyVerifiedBankKYCDetails()
        {


            dvBankVerifiedalert.Visible = false;
            lblBankVerified.Visible = false;

            string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycbankac where BankAccountNo='" + txtBankacV.Text + "'";
            DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

            if (dtn.Rows.Count > 0)
            {
                txtBankacV.Text = dtn.Rows[0]["BankAccountNo"].ToString();
                txtIFSCV.Text = dtn.Rows[0]["IFSC"].ToString();


                if (dtn.Rows[0]["Status"].ToString() == "YES")
                {
                    var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                    var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                    dvBankVerifiedalert.Visible = true;
                    lblBankVerified.Text = "Bank Account No: " + txtBankacV.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Bank Details click on Verify Bank Details ";
                    lblBankVerified.Visible = true;
                }
                else
                {
                    dvBankVerifiedalert.Visible = false;
                    lblBankVerified.Visible = false;

                }
            }
        }

        public void AlreadyVerifiedAadhaartoUANKYCDetails()
        {
            //dvPANVerifiedalert.Visible = false;
            //lblPANVerified.Visible = false;


            //string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from KYCAadhaartoUAN where AadhaarCardNo='" + txtAadhaartoUAN.Text + "'";
            //DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

            //if (dtn.Rows.Count > 0)
            //{
            //    txtAadhaartoUAN.Text = dtn.Rows[0]["AadhaarCardNo"].ToString();

            //    if (dtn.Rows[0]["Status"].ToString() == "YES")
            //    {
            //        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
            //        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

            //        dvUANVerifiedalert.Visible = true;
            //        lblUANVerified.Text = "UAN No: " + dtn.Rows[0]["UANNo"].ToString() + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Aadhaar to UAN click on Get UAN Details ";
            //        lblUANVerified.Visible = true;
            //    }
            //    else
            //    {
            //        dvUANVerifiedalert.Visible = false;
            //        lblUANVerified.Visible = false;

            //    }
            //}
        }

        public void AlreadyVerifiedKYCDetails()
        {
            string qry = "select AadharCardNo,Pancardno,empbankacno,empifsccode,empuannumber from empdetails ed inner join empproofdetails epd on epd.empid=ed.empid where ed.empid='" + txtID.Text + "'";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                txtAadharcardNo.Text = dt.Rows[0]["AadharCardNo"].ToString();
                // txtPAN.Text = dt.Rows[0]["Pancardno"].ToString();
                txtBankacV.Text = dt.Rows[0]["empbankacno"].ToString();
                txtIFSCV.Text = dt.Rows[0]["empifsccode"].ToString();
                // txtAadhaartoUAN.Text = dt.Rows[0]["empuannumber"].ToString();

                string qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycaadhaar where AadhaarCardNo='" + dt.Rows[0]["AadharCardNo"].ToString() + "'";
                DataTable dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

                if (dtn.Rows.Count > 0)
                {

                    if (dtn.Rows[0]["Status"].ToString() == "YES")
                    {
                        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                        dvAadhaarVerifiedalert.Visible = true;
                        lblAadhaarVerified.Text = "Aadhaar Card No: " + txtAadharcardNo.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Aadhaar click on Generate OTP ";
                        lblAadhaarVerified.Visible = true;

                        //BtnPdfAadhar.Visible = true;
                    }
                    else
                    {
                        dvAadhaarVerifiedalert.Visible = false;
                        lblAadhaarVerified.Visible = false;

                    }
                }

                #region
                //qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycPAN where PANNo='" + dt.Rows[0]["Pancardno"].ToString() + "'";
                //dtn = new DataTable();
                //dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

                //if (dtn.Rows.Count > 0)
                //{

                //    if (dtn.Rows[0]["Status"].ToString() == "YES")
                //    {
                //        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                //        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                //        //dvPANVerifiedalert.Visible = true;
                //        //lblPANVerified.Text = "PAN Card No: " + txtPAN.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of PAN click on Verify PAN ";
                //        //lblPANVerified.Visible = true;
                //    }
                //    else
                //    {
                //        //dvPANVerifiedalert.Visible = false;
                //        //lblPANVerified.Visible = false;

                //    }
                //}
                #endregion 

                qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from kycbankac where BankAccountNo='" + dt.Rows[0]["empbankacno"].ToString() + "'";
                dtn = new DataTable();
                dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

                if (dtn.Rows.Count > 0)
                {

                    if (dtn.Rows[0]["Status"].ToString() == "YES")
                    {
                        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                        dvBankVerifiedalert.Visible = true;
                        lblBankVerified.Text = "Bank Account No: " + txtBankacV.Text + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Bank Details click on Verify Bank Details ";
                        lblBankVerified.Visible = true;
                    }
                    else
                    {
                        dvBankVerifiedalert.Visible = false;
                        lblBankVerified.Visible = false;

                    }
                }

                #region

                //qryn = "select *,FORMAT(Verified_On,'dd-MM-yyyy  hh:mm tt') as 'VerifiedOn' from KYCAadhaartoUAN where UANNo='" + dt.Rows[0]["empuannumber"].ToString() + "'";
                //dtn = new DataTable();
                //dtn = config.ExecuteAdaptorAsyncWithQueryParams(qryn).Result;

                //if (dtn.Rows.Count > 0)
                //{

                //    if (dtn.Rows[0]["Status"].ToString() == "YES")
                //    {
                //        var Verified_On = dtn.Rows[0]["VerifiedOn"].ToString();
                //        var Verified_By = dtn.Rows[0]["Verified_By"].ToString();

                //        //dvUANVerifiedalert.Visible = true;
                //        //lblUANVerified.Text = "UAN No: " + dt.Rows[0]["empuannumber"].ToString() + " is already verified on <B>" + Verified_On + " </B> by User <B>" + Verified_By + "</B> for re-verification of Aadhaar to UAN Details click on Get UAN Details ";
                //        //lblUANVerified.Visible = true;
                //    }
                //    else
                //    {
                //        //dvUANVerifiedalert.Visible = false;
                //        //lblUANVerified.Visible = false;

                //    }
                //}
                #endregion

            }
        }

        protected void txtID_TextChanged(object sender, EventArgs e)
        {
            dvAadhaarVerifiedalert.Visible = false;
            //dvPANVerifiedalert.Visible = false;
            dvBankVerifiedalert.Visible = false;
            // dvUANVerifiedalert.Visible = false;
            lblAadhaarVerified.Visible = false;
            //lblPANVerified.Visible = false;
            lblBankVerified.Visible = false;
            // lblUANVerified.Visible = false;
            //
            if (rdbWithAadhaar.Checked)
            {
                Wizard1.Style.Add("display", "block");
                tblempdetails.Style.Add("display", "block");
                btnAddEmp.Style.Add("display", "none");
            }

            if (rdbWithoutAadhaar.Checked)
            {
                Wizard1.Style.Add("display", "none");
                tblempdetails.Style.Add("display", "none");
                btnAddEmp.Style.Add("display", "block");
            }

            if (rdbOld.Checked)
            {
                txtID.Enabled = true;
            }

            AlreadyVerifiedKYCDetails();



        }

        protected void btnTemp1_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(500);

            int step = Wizard1.WizardSteps.IndexOf(this.WizardStep1);
            Wizard1.Style.Add("display", "block");


            if (step == 3)
            {
                Wizard1.ActiveStepIndex = 2;
                tblempdetails.Style.Add("display", "block");
            }

            if (step == 2)
            {
                Wizard1.ActiveStepIndex = 1;
                tblempdetails.Style.Add("display", "block");
            }


            if (step == 1)
            {
                Wizard1.ActiveStepIndex = 0;
                tblempdetails.Style.Add("display", "block");

            }
        }

        protected void btnaadhaar_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(500);
            Wizard1.Style.Add("display", "block");
            tblempdetails.Style.Add("display", "block");
            AlreadyVerifiedAadharKYCDetails();
        }

        protected void txtPAN_TextChanged(object sender, EventArgs e)
        {
            Wizard1.Style.Add("display", "block");
            tblempdetails.Style.Add("display", "block");
            AlreadyVerifiedPANKYCDetails();
        }

        protected void txtBankacV_TextChanged(object sender, EventArgs e)
        {
            Wizard1.Style.Add("display", "block");
            tblempdetails.Style.Add("display", "block");
            AlreadyVerifiedBankKYCDetails();
            txtBankacV.Focus();
        }

        protected void txtAadhaartoUAN_TextChanged(object sender, EventArgs e)
        {
            Wizard1.Style.Add("display", "block");
            tblempdetails.Style.Add("display", "block");
            AlreadyVerifiedAadhaartoUANKYCDetails();
        }

        protected void btnGetUAN_Click(object sender, EventArgs e)
        {

            //Wizard1.Style.Add("display", "block");
            //tblempdetails.Style.Add("display", "block");

            //if (rdbOld.Checked)
            //{
            //    if (rdbWithAadhaar.Checked)
            //    {
            //        if (txtID.Text.Length == 0)
            //        {

            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please select employee ID/Name','warning');", true);
            //            return;

            //        }
            //    }
            //}

            //if (rdbNew.Checked)
            //{
            //    if (txtAadharcardNo.Text.Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please enter Aadhaar Card Number','warning');", true);
            //        Wizard1.ActiveStepIndex = 0;
            //        txtAadharcardNo.Focus();
            //        return;
            //    }
            //}


            //if (txtAadhaartoUAN.Text.Length == 0)
            //{

            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('','Please enter Aadhaar Card Number','warning');", true);
            //    return;

            //}

            //if (txtAadhaartoUAN.Text.Length < 12)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Please fill 12 digit valid Aadhaar Number','warning');", true);
            //    return;
            //}



            //bool isValid = av.Validate(txtAadhaartoUAN.Text);

            //if (isValid == false)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('','Aadhaar Number entered is not valid','warning');", true);
            //    return;
            //}
            //else
            //{

            //    string Empid = "";

            //    if (rdbNew.Checked == true)
            //    {
            //        txtID.Text = LoadMaxEmpid();
            //        Empid = txtID.Text;
            //    }

            //    if (rdbOld.Checked == true)
            //    {
            //        Empid = GetFameEmpid();

            //    }



            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            //    var AadhaarNumber = '"' + txtAadhaartoUAN.Text + '"';

            //    string SPGetAadhaartoUANUrl = "KYCRespUpdation";
            //    Hashtable htGetAadhaartoUANUrl = new Hashtable();
            //    htGetAadhaartoUANUrl.Add("@Type", "GetKYCAPIUrl");
            //    DataTable dtGetAadhaartoUANUrl = config.ExecuteAdaptorAsyncWithParams(SPGetAadhaartoUANUrl, htGetAadhaartoUANUrl).Result;

            //    var AadhaartoUANUrl = "";
            //    var Token = "";


            //    if (dtGetAadhaartoUANUrl.Rows.Count > 0)
            //    {
            //        AadhaartoUANUrl = dtGetAadhaartoUANUrl.Rows[0]["AadhaartoUANUrl"].ToString();
            //        Token = dtGetAadhaartoUANUrl.Rows[0]["BearerToken"].ToString();
            //    }

            //    var client = new RestClient(AadhaartoUANUrl);
            //    client.Timeout = -1;
            //    var request = new RestRequest(Method.POST);
            //    request.AddHeader("Content-Type", "application/json");
            //    request.AddHeader("Authorization", Token);
            //    var body = @"" + "\n" +
            //    @"    {" + "\n" +
            //    @"        ""aadhaar_number"":" + AadhaarNumber + "" + "\n" +
            //    @"    }";
            //    request.AddParameter("application/json", body, ParameterType.RequestBody);
            //    IRestResponse response = client.Execute(request);
            //    var content = response.Content;
            //    Console.WriteLine("Response: " + content);

            //    if (content.Length > 0)
            //    {

            //        AadhaarToUANResponse resp = JsonConvert.DeserializeObject<AadhaarToUANResponse>(content);
            //        string msg = resp.message_code;
            //        string errormsg = resp.message;


            //        var EmpType = "";

            //        if (rdbNew.Checked == true)
            //        {
            //            EmpType = "New";
            //        }

            //        if (rdbOld.Checked == true)
            //        {
            //            EmpType = "Old";
            //        }

            //        string verificationstatus = "NO";

            //        if (msg == "success")
            //        {
            //            verificationstatus = "YES";

            //            lblUANNo.Text = resp.data.pf_uan;
            //            tbUAN1.Visible = true;
            //            tbUAN2.Visible = true;
            //            imgAadhaartoUANsuccess.Visible = true;

            //            dvfailureAadhaartoUAN.Visible = false;
            //            lblAadhaartoUANWarning.Visible = false;
            //            lblAadhaartoUANWarning.Text = "";


            //            string SPname = "KYCRespUpdation";
            //            Hashtable htn = new Hashtable();
            //            htn.Add("@AadhaartoUANResponse", content);
            //            htn.Add("@Type", "AadhaartoUANResponse");
            //            htn.Add("@AadhaarCardNo", txtAadhaartoUAN.Text);
            //            htn.Add("@UANNo", resp.data.pf_uan);
            //            htn.Add("@Verified_By", username);
            //            htn.Add("@VerificationStatus", verificationstatus);
            //            htn.Add("@EmpType", EmpType);
            //            htn.Add("@Empid", Empid);
            //            int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

            //            if (status > 0)
            //            {

            //                if (rdbOld.Checked)
            //                {
            //                    string qryv = "Update empdetails set EmpUANNumber='" + resp.data.pf_uan + "' where empid='" + GetFameEmpid() + "' ";
            //                    int statusv = config.ExecuteNonQueryWithQueryAsync(qryv).Result;
            //                }
            //            }
            //            else
            //            {
            //                tbUAN1.Visible = false;
            //                tbUAN2.Visible = false;
            //                imgAadhaartoUANsuccess.Visible = false;

            //                dvfailureAadhaartoUAN.Visible = false;
            //                lblAadhaartoUANWarning.Visible = false;
            //                lblAadhaartoUANWarning.Text = errormsg;
            //            }
            //        }
            //        else
            //        {
            //            dvfailureAadhaartoUAN.Visible = true;
            //            lblAadhaartoUANWarning.Visible = true;
            //            lblAadhaartoUANWarning.Text = errormsg;

            //            tbUAN1.Visible = false;
            //            tbUAN2.Visible = false;
            //            imgAadhaartoUANsuccess.Visible = false;


            //            string SPname = "KYCRespUpdation";
            //            Hashtable htn = new Hashtable();
            //            htn.Add("@AadhaartoUANResponse", content);
            //            htn.Add("@Type", "AadhaartoUANResponse");
            //            htn.Add("@AadhaarCardNo", txtAadhaartoUAN.Text);
            //            htn.Add("@UANNo", "");
            //            htn.Add("@Verified_By", username);
            //            htn.Add("@VerificationStatus", verificationstatus);
            //            htn.Add("@EmpType", EmpType);
            //            htn.Add("@Empid", Empid);
            //            int status = config.ExecuteNonQueryParamsAsync(SPname, htn).Result;

            //        }
            //    }

            //}


        }

    }
}


public class AadharOTPResponse
{
    public AadhaarOTPData data { get; set; }
    public int status_code { get; set; }
    public string message_code { get; set; }
    public string message { get; set; }
    public bool success { get; set; }
}

public class AadhaarOTPData
{
    public string client_id { get; set; }
    public bool otp_sent { get; set; }
    public bool if_number { get; set; }
    public bool valid_aadhaar { get; set; }
    public string status { get; set; }
}

public class Error
{
    public string refId { get; set; }
}

public class AadhaarWrongOTPResp
{
    public string type { get; set; }
    public string code { get; set; }
    public string message { get; set; }
    public Error error { get; set; }
}

public class AadhaarValidationResp
{
    public AadhaarData data { get; set; }
    public int status_code { get; set; }
    public bool success { get; set; }
    public string message { get; set; }
    public string message_code { get; set; }
}

public class AadhaarData
{
    public string client_id { get; set; }
    public string full_name { get; set; }
    public string aadhaar_number { get; set; }
    public string dob { get; set; }
    public string gender { get; set; }
    public SplitAddress address { get; set; }
    public bool face_status { get; set; }
    public int face_score { get; set; }
    public string zip { get; set; }
    public string profile_image { get; set; }
    public bool has_image { get; set; }
    public string email_hash { get; set; }
    public string mobile_hash { get; set; }
    public string raw_xml { get; set; }
    public string zip_data { get; set; }
    public string care_of { get; set; }
    public string share_code { get; set; }
    public bool mobile_verified { get; set; }
    public string reference_id { get; set; }
    public object aadhaar_pdf { get; set; }
    public string status { get; set; }
    public string uniqueness_id { get; set; }
}

public class SplitAddress
{
    public string country { get; set; }
    public string dist { get; set; }
    public string state { get; set; }
    public string po { get; set; }
    public string loc { get; set; }
    public string vtc { get; set; }
    public string subdist { get; set; }
    public string street { get; set; }
    public string house { get; set; }
    public string landmark { get; set; }
}

public class PANResponse
{
    public PanData data { get; set; }
    public int status_code { get; set; }
    public bool success { get; set; }
    public string message { get; set; }
    public string message_code { get; set; }
}

public class PanData
{
    public string client_id { get; set; }
    public string pan_number { get; set; }
    public string full_name { get; set; }
    public string category { get; set; }
}


public class BearerTokenData
{
    public string token { get; set; }
    public int expiry { get; set; }
}



public class BankAccountDetails
{
    public string client_id { get; set; }
    public bool account_exists { get; set; }
    public object upi_id { get; set; }
    public string full_name { get; set; }
    public string remarks { get; set; }
    public IfscDetails ifsc_details { get; set; }
}

public class IfscDetails
{
    public int id { get; set; }
    public string ifsc { get; set; }
    public string micr { get; set; }
    public string iso3166 { get; set; }
    public object swift { get; set; }
    public string bank { get; set; }
    public string bank_code { get; set; }
    public string bank_name { get; set; }
    public string branch { get; set; }
    public string centre { get; set; }
    public string district { get; set; }
    public string state { get; set; }
    public string city { get; set; }
    public string address { get; set; }
    public string contact { get; set; }
    public bool imps { get; set; }
    public bool rtgs { get; set; }
    public bool neft { get; set; }
    public bool upi { get; set; }
    public bool micr_check { get; set; }
}

public class BankAccountResponse
{
    public BankAccountDetails data { get; set; }
    public int status_code { get; set; }
    public bool success { get; set; }
    public object message { get; set; }
    public string message_code { get; set; }
}

public class UANData
{
    public string aadhaar_number { get; set; }
    public string client_id { get; set; }
    public string pf_uan { get; set; }
}

public class AadhaarToUANResponse
{
    public UANData data { get; set; }
    public int status_code { get; set; }
    public bool success { get; set; }
    public string message { get; set; }
    public string message_code { get; set; }
}

using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.IO;
using System.Data.OleDb;
using KLTS.Data;
using DemoSite.Portal.DAL;
using ClosedXML.Excel;

namespace DemoSite.Portal
{
    public partial class ImportEmpDetails : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string CmpIDPrefix = "";
        string EmpIDPrefix = "";
        string UserID = "";
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                GetSampleExport();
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

                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Your Session Expired . Please Login');", true);
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void GetWebConfigdata()
        {
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            UserID = Session["UserId"].ToString();
        }
        public void GetSampleExport()
        {

            string qry = "select top 1 '' as IDNO,'' as 'Employee Name','' as 'Fathers Name','' as 'Mother Name','' as 'Date of Birth','' as Sex,'' as 'Marital Status','' as 'Designation ID',''  as 'Mobile No','' as 'UAN Number','' as 'Aadhar Number','' as 'PAN Number','' as 'Present address','' as 'Permanent Address','' as 'Department ID',''as 'Client ID','' as 'Branch ID','' as Division,'' as 'Bank Account No','' as 'IFSC','' as 'Bank ID', '' as 'Date of Joining', '' as 'Date of leaving','' as 'ESI Applicable','' as 'ESI No', '' as 'PF Applicable', '' as 'PF No','' as 'PT Applicable','' as 'Employee Type','' as 'Old Emp ID'";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                gvlistofemp.DataSource = dt;
                gvlistofemp.DataBind();

            }
            else
            {
                gvlistofemp.DataSource = null;
                gvlistofemp.DataBind();
            }
        }

        protected void lnkImportfromexcel_Click(object sender, EventArgs e)
        {
            gve.NewExport("Sampleempdetails.xlsx", this.gvlistofemp);
        }

        DataTable dt = new DataTable();

        protected void btnsave_Click(object sender, EventArgs e)
        {
            int result = 0;

            string SheetName = "";
            SheetName = FileUploadEmpDetails.PostedFile.FileName;
            string filePath = Server.MapPath("~/ImportDocuments/") + Path.GetFileName(FileUploadEmpDetails.PostedFile.FileName);
            FileUploadEmpDetails.PostedFile.SaveAs(filePath);

            string extn = Path.GetExtension(FileUploadEmpDetails.PostedFile.FileName);

            //Create a new DataTable.
            DataTable ds = new DataTable();

            if (extn.EndsWith(".xlsx"))
            {
                using (XLWorkbook workBook = new XLWorkbook(filePath))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);


                    int lastrow = workSheet.LastRowUsed().RowNumber();
                    var rows = workSheet.Rows(1, lastrow);

                    //Create a new DataTable.

                    //Loop through the Worksheet rows.
                    bool firstRow = true;
                    foreach (IXLRow row in rows)
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                if (!string.IsNullOrEmpty(cell.Value.ToString().Trim()))
                                {
                                    ds.Columns.Add(cell.Value.ToString().Trim());
                                }
                                else
                                {
                                    break;
                                }
                            }
                            firstRow = false;
                        }
                        else
                        {
                            int i = 0;
                            DataRow toInsert = ds.NewRow();
                            foreach (IXLCell cell in row.Cells(1, ds.Columns.Count))
                            {
                                try
                                {
                                    toInsert[i] = cell.Value.ToString().Trim();
                                }
                                catch (Exception ex)
                                {

                                }
                                i++;
                            }
                            ds.Rows.Add(toInsert);
                        }

                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Please save file in Excel WorkBook(.xlsx) format');", true);
                return;
            }

            for (int s = 0; s < ds.Rows.Count; s++)
            {
                string clid = ds.Rows[s][1].ToString().Trim().Trim();

                if (clid.Length == 0)
                {
                    ds.Rows.RemoveAt(s);
                }
            }



            using (SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString))
            {
                sqlcon.Open();

                string IDNO = ""; string EmployeeName = ""; string FathersName = ""; string DateofBirth = ""; string Sex = ""; string MaritalStatus = ""; string DesignationID = "";
                string ClientId = ""; string BranchID = ""; string Division = ""; string BankAccountNo = ""; string BankID = ""; string DateofJoining = ""; string Dateofleaving = ""; string ESIApplicable = ""; string ESINo = ""; string PFApplicable = ""; string PFNo = "";
                var EmpPFDeduct = 0; var EmpESIDeduct = 0; string Gender = ""; string mstatus = ""; string MotherName = ""; string IFSC = "";
                string MobileNo = ""; string UANNumber = ""; string AadharNumber = ""; string PANNumber = ""; string PresentAddress = "";
                string PermanentAddress = ""; string PTApplicable = ""; var EmpPTDeduct = 0; var EmployeeType = "G";
                string Created_By = ""; string Created_On = ""; string Excel_Number = ""; string DepartmentID = ""; string OldEmpID = ""; 
                string Remarks = "";

                #region Begin Getmax Id from DB
                int ExcelNo = 0;
                string selectquery = "select max(cast(Excel_Number as int )) as Id from empdetails ";
                DataTable dtExcelID = config.ExecuteAdaptorAsyncWithQueryParams(selectquery).Result;

                if (dtExcelID.Rows.Count > 0)
                {
                    if (String.IsNullOrEmpty(dtExcelID.Rows[0]["Id"].ToString().Trim()) == false)
                    {
                        ExcelNo = Convert.ToInt32(dtExcelID.Rows[0]["Id"].ToString().Trim()) + 1;
                    }
                    else
                    {
                        ExcelNo = int.Parse("1");
                    }
                }
                #endregion End Getmax Id from DB

                for (int i = 0; i < ds.Rows.Count; i++)
                {



                    Created_On = DateTime.Now.ToString("dd/MM/yyyy");
                    Created_On = Timings.Instance.CheckDateFormat(Created_On);
                    string Error = "";
                    var Empstatus = 1;


                    IDNO = ds.Rows[i]["IDNO"].ToString().Trim();

                    string EmpexistId = "";
                    int empid = 0;

                    if ( IDNO.Trim().Length != 9)
                    {
                        Error = "Please Enter correct Employee ID";
                    }

                    if (IDNO.Trim().Length != 0)
                    {
                        string SelEmpid = "select empid from empdetails where empid='" + IDNO + "'";
                        DataTable dtempid = config.ExecuteReaderWithQueryAsync(SelEmpid).Result;

                        for (int j = 0; j < dtempid.Rows.Count; j++)
                        {
                            if (IDNO == dtempid.Rows[j]["Empid"].ToString())
                            {
                                EmpexistId = dtempid.Rows[j]["Empid"].ToString();
                                empid = 1;
                                break;
                            }
                            else
                            {
                                empid = 0;
                            }
                        }

                    }
                    if (empid == 1)
                    {
                        Error = "Employee details not saved because Employee ID '" + IDNO + "' already exists for Employee '" + EmpexistId + "'";

                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details not saved because Employee ID " + IDNO + " already exists for Employee " + EmpexistId + "');", true);

                        //return;
                    }





                    EmployeeName = ds.Rows[i]["Employee Name"].ToString().Trim();
                    if (EmployeeName.Length == 0)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter EmployeeName');", true);
                        //return;
                        Error = "Please Enter EmployeeName";
                    }
                    FathersName = ds.Rows[i]["Fathers Name"].ToString().Trim();
                    MotherName = ds.Rows[i]["Mother Name"].ToString().Trim();
                    DepartmentID = ds.Rows[i]["Department ID"].ToString().Trim();
                    int Did = 0;
                    if (DepartmentID.Length != 0)
                    {
                        if (int.TryParse(DepartmentID, out Did))
                        {
                            if (Did > 0)
                            {
                                DepartmentID = Did.ToString();
                            }
                        }
                        else
                        {
                            Error = "DepartmentID should be Number";
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('DepartmentID should be Number');", true);
                            //return;
                        }
                    }


                    DateofBirth = ds.Rows[i]["Date of Birth"].ToString().Trim();


                    string DateofBirth1 = "";
                    if (DateofBirth.Length > 0)
                    {
                        string db1 = Convert.ToDateTime(DateofBirth).ToString("dd/MM/yyyy");
                        DateofBirth1 = Timings.Instance.CheckDateFormat(db1);
                    }
                    else
                    {
                        // DateofBirth1 = "01/01/1900";
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please enter Employee DOB');", true);
                        //return;
                        Error = "Please enter Employee DOB";
                    }


                    Sex = ds.Rows[i]["Sex"].ToString().Trim();
                    if (Sex.Length != 0)
                    {


                        if (Sex == "F" || Sex == "f")
                        {
                            Gender = "F";

                        }

                        else if (Sex == "M" || Sex == "m")
                        {
                            Gender = "M";
                        }

                        else if (Sex == "T" || Sex == "t")
                        {
                            Gender = "T";

                        }
                        else
                        {

                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Gender should be M ,F or T');", true);
                            //return;
                            Error = "Employee Gender should be M ,F or T";
                        }
                    }
                    else
                    {

                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter Employee Gender');", true);
                        //return;
                        Error = "Please Enter Employee Gender";
                    }





                    MaritalStatus = ds.Rows[i]["Marital Status"].ToString().Trim();
                    if (MaritalStatus.Length != 0)
                    {
                        if (MaritalStatus == "S" || MaritalStatus == "s")
                        {
                            mstatus = "S";
                        }

                        else if (MaritalStatus == "D" || MaritalStatus == "d")
                        {
                            mstatus = "D";
                        }

                        else if (MaritalStatus == "W" || MaritalStatus == "w")
                        {
                            mstatus = "W";
                        }
                        else if (MaritalStatus == "M" || MaritalStatus == "m")
                        {
                            mstatus = "M";
                        }
                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Maritalstatus should be M,W,S or D');", true);

                            //return;
                            Error = "Employee Maritalstatus should be M,W,S or D";
                        }
                    }
                    else
                    {
                        mstatus = "M";
                    }

                    DesignationID = ds.Rows[i]["Designation ID"].ToString().Trim();
                    int Desid = 0;
                    if (DesignationID.Length > 0)
                    {
                        if (int.TryParse(DesignationID, out Desid))
                        {
                            if (Desid > 0)
                            {
                                DesignationID = Desid.ToString();
                            }
                        }
                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('DesignationID should be Number');", true);
                            //return;
                            Error = "DesignationID should be Number";
                        }
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter Employee Designation');", true);
                        //return;
                        Error = "Please Enter Employee Designation";
                    }

                    MobileNo = ds.Rows[i]["Mobile No"].ToString().Trim();

                    string EmpMobileNoId = "";
                    int phoneno = 0;

                    if (MobileNo.Trim().Length != 0)
                    {
                        string Selphoneno = "select EmpPhone,Empid from EmpDetails  where EmpPhone='" + MobileNo.Trim() + "' and empstatus=1";
                        DataTable dtMbno = config.ExecuteReaderWithQueryAsync(Selphoneno).Result;

                        for (int j = 0; j < dtMbno.Rows.Count; j++)
                        {
                            if (MobileNo == dtMbno.Rows[j]["EmpPhone"].ToString() && IDNO != dtMbno.Rows[j]["Empid"].ToString())
                            {
                                EmpMobileNoId = dtMbno.Rows[j]["Empid"].ToString();
                                phoneno = 1;
                                break;
                            }
                            else
                            {
                                phoneno = 0;
                            }
                        }

                    }
                    if (phoneno == 1)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details not saved because Mobile Number " + MobileNo + " already exists for Employee " + EmpMobileNoId + "');", true);
                        //return;
                        Error = "Employee details not saved because Mobile Number '" + MobileNo + "' already exists for Employee '" + EmpMobileNoId + "'";


                    }


                    UANNumber = ds.Rows[i]["UAN Number"].ToString().Trim();
                    string EmpUANNoEmpid = "";
                    int uanno = 0;

                    if (UANNumber.Trim().Length != 0)
                    {
                        string SelBankacno = "select EmpUANNumber,Empid from EmpDetails  where EmpUANNumber='" + UANNumber.Trim() + "' and empstatus=1";
                        DataTable dtBAcno = config.ExecuteReaderWithQueryAsync(SelBankacno).Result;

                        for (int j = 0; j < dtBAcno.Rows.Count; j++)
                        {
                            if (UANNumber == dtBAcno.Rows[j]["EmpUANNumber"].ToString() && IDNO != dtBAcno.Rows[j]["Empid"].ToString())
                            {
                                EmpUANNoEmpid = dtBAcno.Rows[j]["Empid"].ToString();
                                uanno = 1;
                                break;
                            }
                            else
                            {
                                uanno = 0;
                            }
                        }

                    }
                    if (uanno == 1)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details not saved because UAN Number " + UANNumber + " already exists for Employee " + EmpUANNoEmpid + "');", true);

                        //return;
                        Error = "Employee details not saved because UAN Number '" + UANNumber + "'already exists for Employee '" + EmpUANNoEmpid + "'";
                    }

                    AadharNumber = ds.Rows[i]["Aadhar Number"].ToString().Trim();
                    if (AadharNumber.Length > 0)
                    {
                        string EmpAadhaarnoEmpid = "";
                        int AAdhaarno = 0;

                        if (AadharNumber.Trim().Length != 0)
                        {
                            string Selaadhaarno = "select AadharCardNo,ep.Empid from EmpProofDetails ep inner join EmpDetails ed on ep.Empid=ed.EmpId where AadharCardNo='" + AadharNumber + "' and empstatus=1";
                            DataTable dtAadhaarno = config.ExecuteAdaptorAsyncWithQueryParams(Selaadhaarno).Result;

                            for (int j = 0; j < dtAadhaarno.Rows.Count; j++)
                            {
                                if (AadharNumber == dtAadhaarno.Rows[j]["AadharCardNo"].ToString() && IDNO != dtAadhaarno.Rows[j]["Empid"].ToString())
                                {
                                    EmpAadhaarnoEmpid = dtAadhaarno.Rows[j]["Empid"].ToString();
                                    AAdhaarno = 1;
                                    break;
                                }
                                else
                                {
                                    AAdhaarno = 0;
                                }
                            }

                        }
                        if (AAdhaarno == 1)
                        {

                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because Aadhaar No." + AadharNumber + " already exists for Employee " + EmpAadhaarnoEmpid + "');", true);
                            //return;
                            Error = "Employee details are not saved because Aadhaar No.'" + AadharNumber + "' already exists for Employee '" + EmpAadhaarnoEmpid + "'";

                        }
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter Employee Aadhaar Number');", true);
                        //return;
                        Error = "Please Enter Employee Aadhaar Number";
                    }

                    PANNumber = ds.Rows[i]["PAN Number"].ToString().Trim();

                    string EmpPannoempid = "";
                    int panno = 0;

                    if (PANNumber.Trim().Length != 0)
                    {
                        string Selpanno = "select PanCardNo,ep.Empid from EmpProofDetails ep inner join EmpDetails ed on ep.Empid=ed.EmpId where PanCardNo='" + PANNumber + "' and empstatus=1";
                        DataTable dtpanno = config.ExecuteAdaptorAsyncWithQueryParams(Selpanno).Result;

                        for (int j = 0; j < dtpanno.Rows.Count; j++)
                        {
                            if (PANNumber == dtpanno.Rows[j]["PanCardNo"].ToString() && IDNO != dtpanno.Rows[j]["Empid"].ToString())
                            {
                                EmpPannoempid = dtpanno.Rows[j]["Empid"].ToString();
                                panno = 1;
                                break;
                            }
                            else
                            {
                                panno = 0;
                            }
                        }

                    }
                    if (panno == 1)
                    {

                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because Pancard No." + PANNumber + " already exists for Employee " + EmpPannoempid + "');", true);
                        //return;

                        Error = "Employee details are not saved because Pancard No.'" + PANNumber + "' already exists for Employee '" + EmpPannoempid + "'";

                    }

                    PresentAddress = ds.Rows[i]["Present Address"].ToString().Trim();
                    PermanentAddress = ds.Rows[i]["Permanent Address"].ToString().Trim();
                    ClientId = ds.Rows[i]["Client ID"].ToString().Trim();

                    BranchID = ds.Rows[i]["Branch ID"].ToString().Trim();

                    int Bid = 1;
                    if (BranchID.Length > 0)
                    {
                        if (int.TryParse(BranchID, out Bid))
                        {
                            if (Bid > 0)
                            {
                                BranchID = Bid.ToString();
                            }
                        }

                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Branch should be Number');", true);
                            //return;
                            Error = "Branch should be Number";
                        }
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter BranchID');", true);
                        //return;
                        Error = "Please Enter BranchID";
                    }

                    Division = ds.Rows[i]["Division"].ToString().Trim();

                    BankAccountNo = ds.Rows[i]["Bank Account No"].ToString().Trim();
                    string EmpbankAcNoEmpid = "";
                    int Bankno = 0;
                    if (BankAccountNo.Trim().Length > 0)
                    {
                        string ChkNo = "select Empid,EmpBankAcNo from empdetails where EmpBankAcNo='" + BankAccountNo.Trim() + "' and empstatus=1";
                        DataTable dtBAcno = config.ExecuteAdaptorAsyncWithQueryParams(ChkNo).Result;

                        for (int j = 0; j < dtBAcno.Rows.Count; j++)
                        {
                            if (BankAccountNo == dtBAcno.Rows[j]["EmpBankAcNo"].ToString() && IDNO != dtBAcno.Rows[j]["Empid"].ToString())
                            {
                                EmpbankAcNoEmpid = dtBAcno.Rows[j]["Empid"].ToString();
                                Bankno = 1;
                                break;
                            }
                            else
                            {
                                Bankno = 0;
                            }
                        }


                        if (Bankno == 1)
                        {
                            Error = "Employee details are not saved because Bank A/c Number'" + BankAccountNo + "' already exists for Employee '" + EmpbankAcNoEmpid + "'";
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because Bank A/c Number." + BankAccountNo + " already exists for Employee " + EmpbankAcNoEmpid + "');", true);
                            //return;
                        }

                    }
                    IFSC = ds.Rows[i]["IFSC"].ToString().Trim();
                    BankID = ds.Rows[i]["Bank ID"].ToString().Trim();
                    int Bnkid = 0;
                    if (BankID.Length > 0)
                    {
                        if (int.TryParse(BankID, out Bnkid))
                        {
                            if (Bnkid > 0)
                            {
                                BankID = Bnkid.ToString();
                            }
                        }

                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('BankID should be Number');", true);
                            //return;
                            Error = "BankID should be Number";
                        }
                    }


                    OldEmpID = ds.Rows[i]["Old Emp ID"].ToString().Trim();
                    string Empoldempid = "";
                    int oldid = 0;

                    if (OldEmpID.Trim().Length != 0)
                    {
                        string Seloldempid = "select OldEmpid from empdetails where OldEmpid='" + OldEmpID + "'";
                        DataTable dtoldempid = config.ExecuteAdaptorAsyncWithQueryParams(Seloldempid).Result;

                        for (int j = 0; j < dtoldempid.Rows.Count; j++)
                        {
                            if (dtoldempid.Rows.Count > 1)
                            {
                                Empoldempid = dtoldempid.Rows[j]["Empid"].ToString();
                                oldid = 1;
                                break;
                            }
                            else
                            {
                                oldid = 0;
                            }
                        }

                    }
                    if (oldid == 1)
                    {

                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('" + OldEmpID + " Exist for Multiple Employees.');", true);
                        //return;
                        Error = "Employee details are not saved because Employee Old ID'" + OldEmpID + "' already exists for Employee '" + Empoldempid + "'";
                    }



                    DateofJoining = ds.Rows[i]["Date of Joining"].ToString().Trim();

                    string DateofJoining1 = "";

                    if (DateofJoining.Length > 0)
                    {
                        string dj1 = Convert.ToDateTime(DateofJoining).ToString("dd/MM/yyyy");

                        DateofJoining1 = Timings.Instance.CheckDateFormat(dj1);
                    }
                    else
                    {
                        // DateofJoining1 = "01/01/1900";
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please Enter Employee DOJ');", true);
                        //return;
                        Error = "Please Enter Employee DOJ";
                    }


                    Dateofleaving = ds.Rows[i]["Date of leaving"].ToString().Trim();

                    string Dateofleaving1 = "";
                    if (Dateofleaving.Length > 0)
                    {
                        string dl1 = Convert.ToDateTime(Dateofleaving).ToString("dd/MM/yyyy");

                        Dateofleaving1 = Timings.Instance.CheckDateFormat(dl1);
                        Empstatus = 0;
                    }
                    else
                    {
                        Dateofleaving1 = "01/01/1900";
                    }


                    ESIApplicable = ds.Rows[i]["ESI Applicable"].ToString().Trim();
                    if (ESIApplicable.Length > 0)
                    {

                        if (ESIApplicable == "yes" || ESIApplicable == "YES" || ESIApplicable == "Yes")
                        {
                            EmpESIDeduct = 1;
                        }
                        else if (ESIApplicable == "no" || ESIApplicable == "NO" || ESIApplicable == "No")
                        {
                            EmpESIDeduct = 0;
                        }
                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('ESIApplicable should be YES/NO');", true);
                            //return;
                            Error = "ESIApplicable should be YES/NO";
                        }
                    }
                    else
                    {
                        EmpESIDeduct = 1;
                    }
                    ESINo = ds.Rows[i]["ESI No"].ToString().Trim();
                    string EmpesinoEmpid = "";
                    int esino = 0;
                    if (ESINo.Trim().Length != 0)
                    {
                        string Selesino = "select Empesino,ep.Empid from empesicodes ep inner join EmpDetails ed on ep.Empid=ed.EmpId  where  Empesino='" + ESINo + "' and empstatus=1";
                        DataTable dtesino = config.ExecuteAdaptorAsyncWithQueryParams(Selesino).Result;

                        for (int j = 0; j < dtesino.Rows.Count; j++)
                        {
                            if (ESINo == dtesino.Rows[j]["Empesino"].ToString() && IDNO != dtesino.Rows[j]["Empid"].ToString())
                            {
                                EmpesinoEmpid = dtesino.Rows[j]["Empid"].ToString();
                                esino = 1;
                                break;
                            }
                            else
                            {
                                esino = 0;
                            }
                        }

                    }
                    if (esino == 1)
                    {


                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because ESI No." + ESINo + " already exists for Employee " + EmpesinoEmpid + "');", true);
                        //return;
                        Error = "Employee details are not saved because ESI No.'" + ESINo + "' already exists for Employee '" + EmpesinoEmpid + "'";
                    }
                    PFApplicable = ds.Rows[i]["PF Applicable"].ToString().Trim();
                    if (PFApplicable.Length > 0)
                    {
                        if (PFApplicable == "yes" || PFApplicable == "YES" || PFApplicable == "Yes")
                        {
                            EmpPFDeduct = 1;
                        }
                        else if (PFApplicable == "no" || PFApplicable == "NO" || PFApplicable == "No")
                        {
                            EmpPFDeduct = 0;
                        }
                        else
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('PFApplicable should be YES/NO');", true);
                            //return;
                            Error = "PFApplicable should be YES/NO";
                        }
                    }
                    else
                    {
                        EmpPFDeduct = 1;
                    }

                    PFNo = ds.Rows[i]["PF No"].ToString().Trim();
                    string EmppfnoEmpid = "";
                    int pfno = 0;

                    if (PFNo.Trim().Length != 0)
                    {
                        string Selpfno = "select EmpEpfNo,ep.Empid from empepfcodes ep inner join EmpDetails ed on ep.Empid=ed.EmpId where  Empepfno='" + PFNo + "' and empstatus=1";
                        DataTable dtpfno = config.ExecuteAdaptorAsyncWithQueryParams(Selpfno).Result;

                        for (int j = 0; j < dtpfno.Rows.Count; j++)
                        {
                            if (PFNo == dtpfno.Rows[j]["Empepfno"].ToString() && IDNO != dtpfno.Rows[j]["Empid"].ToString())
                            {
                                EmppfnoEmpid = dtpfno.Rows[j]["Empid"].ToString();
                                pfno = 1;
                                break;
                            }
                            else
                            {
                                pfno = 0;
                            }
                        }

                    }
                    if (pfno == 1)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because PF No." + PFNo + " already exists for Employee " + EmppfnoEmpid + "');", true);
                        //return;
                        Error = "Employee details are not saved because PF No.'" + PFNo + "' already exists for Employee '" + EmppfnoEmpid + "'";
                    }

                    PTApplicable = ds.Rows[i]["PT Applicable"].ToString().Trim().ToUpper();
                    if (ESIApplicable == "yes" || ESIApplicable == "YES" || ESIApplicable == "Yes")
                    {
                        EmpPTDeduct = 1;
                    }
                    else
                    {
                        EmpPTDeduct = 0;
                    }

                    EmployeeType = ds.Rows[i]["Employee Type"].ToString().Trim().ToUpper();
                    if (EmployeeType != "G")
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Type should be  G ');", true);
                        //return;
                        Error = "Employee Type should be  G";
                    }

                    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ToString().Trim());
                    SqlCommand Httable = new SqlCommand();
                    Httable.CommandText = "ADDEmpDetails";
                    Httable.CommandTimeout = 0;
                    Httable.CommandType = CommandType.StoredProcedure;
                    Httable.Connection = conn;

                    Httable.Parameters.Add("@EmpId", IDNO);
                    Httable.Parameters.Add("@empstatus", Empstatus);
                    Httable.Parameters.Add("@EmpFName", EmployeeName);
                    Httable.Parameters.Add("@EmpFatherName", FathersName);
                    Httable.Parameters.Add("@EmpMotherName", MotherName);
                    //Httable.Parameters.Add("@Department", DepartmentID);
                    Httable.Parameters.Add("@Department", Did.ToString());
                    Httable.Parameters.Add("@EmpDtofBirth", DateofBirth1);
                    Httable.Parameters.Add("@EmpSex", Gender);
                    Httable.Parameters.Add("@EmpMaritalStatus", mstatus);
                    // Httable.Parameters.Add("@EmpDesgn", DesignationID);
                    Httable.Parameters.Add("@EmpDesgn", Desid.ToString());
                    Httable.Parameters.Add("@EmpPhone", MobileNo);
                    Httable.Parameters.Add("@empUANnumber", UANNumber);
                    Httable.Parameters.Add("@AadharCardNo", AadharNumber);
                    Httable.Parameters.Add("@PanCardNo", PANNumber);
                    Httable.Parameters.Add("@prLmark", PresentAddress);
                    Httable.Parameters.Add("@pelmark", PermanentAddress);
                    // Httable.Parameters.Add("@Branch", BranchID);
                    Httable.Parameters.Add("@Branch", Bid.ToString());
                    Httable.Parameters.Add("@Division", Division);
                    Httable.Parameters.Add("@empbankacno", BankAccountNo);
                    Httable.Parameters.Add("@empifsccode", IFSC);
                    //Httable.Parameters.Add("@empbankname", BankID);
                    Httable.Parameters.AddWithValue("@empbankname", Bnkid.ToString());
                    Httable.Parameters.Add("@EmpDtofJoining", DateofJoining1);
                    Httable.Parameters.Add("@EmpDtofLeaving", Dateofleaving1);
                    Httable.Parameters.Add("@EmpPFDeduct", EmpPFDeduct);
                    Httable.Parameters.Add("@EmpPTDeduct", EmpPTDeduct);
                    Httable.Parameters.Add("@empesino", ESINo);
                    Httable.Parameters.Add("@EmpESIDeduct", EmpESIDeduct);
                    Httable.Parameters.Add("@empepfno", PFNo);
                    Httable.Parameters.Add("@EmployeeType", EmployeeType);


                    Httable.Parameters.Add("@Preferred_UnitId", ClientId);

                    Httable.Parameters.Add("@OldEmpid", OldEmpID);
                    Httable.Parameters.Add("@Excel_Number", ExcelNo);
                    Httable.Parameters.Add("@Created_By", UserID);
                    Httable.Parameters.Add("@Created_On", Created_On);
                    Httable.Parameters.Add("@ExcelSheetName", SheetName);
                    Httable.Parameters.Add("@Remarks", Remarks);
                    Httable.Parameters.Add("@Error", Error.Trim());

                    SqlParameter parm = new SqlParameter("@ExactEmpid", SqlDbType.NVarChar, 50);
                    parm.Direction = ParameterDirection.Output; // This is important!
                    Httable.Parameters.Add(parm);

                    string ExactEmpid = (string)Httable.Parameters["@ExactEmpid"].Value;


                    conn.Open();
                    int status = Httable.ExecuteNonQuery();
                    conn.Close();

                    if (status > 0)
                    {

                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Details added Successfuly');", true);


                    }
                    GetUnsavedData();

                }
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public void GetUnsavedData()
        {
            string Qry = "select EmpID 'ID',ErrorRemarks,Created_On 'Import On',Created_by 'import by' from UnSavedBulkEmpDetails where excelno in (select max(excelno) from UnSavedBulkEmpDetails)";
            dt = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
            if (dt.Rows.Count > 0)
            {
                btnunsaved.Visible = true;
            }
            else
            {
                btnunsaved.Visible = false;
            }
        }

        protected void btnunsaved_Click(object sender, EventArgs e)
        {
            string Qry = "select EmpID 'ID',ErrorRemarks,case CONVERT(nvarchar(10),Created_On,103) when '01/01/1900' then '' else CONVERT(nvarchar(10),Created_On,103) end  'Import On',Created_by 'import by' from UnSavedBulkEmpDetails where excelno in (select max(excelno) from UnSavedBulkEmpDetails)";
            dt = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
            if (dt.Rows.Count > 0)
            {
                gve.NewExportExcel("UnsavedEmpData.xlsx", dt);
            }
        }


        //protected void btnsave_Click(object sender, EventArgs e)
        //{
        //    int result = 0;

        //    string filePath = Server.MapPath("~/ImportDocuments/") + Path.GetFileName(FileUploadEmpDetails.PostedFile.FileName);
        //    FileUploadEmpDetails.PostedFile.SaveAs(filePath);

        //    string extn = Path.GetExtension(FileUploadEmpDetails.PostedFile.FileName);

        //    //Create a new DataTable.
        //    DataTable ds = new DataTable();

        //    if (extn.EndsWith(".xlsx"))
        //    {
        //        using (XLWorkbook workBook = new XLWorkbook(filePath))
        //        {
        //            IXLWorksheet workSheet = workBook.Worksheet(1);


        //            int lastrow = workSheet.LastRowUsed().RowNumber();
        //            var rows = workSheet.Rows(1, lastrow);

        //            //Create a new DataTable.

        //            //Loop through the Worksheet rows.
        //            bool firstRow = true;
        //            foreach (IXLRow row in rows)
        //            {
        //                //Use the first row to add columns to DataTable.
        //                if (firstRow)
        //                {
        //                    foreach (IXLCell cell in row.Cells())
        //                    {
        //                        if (!string.IsNullOrEmpty(cell.Value.ToString().Trim()))
        //                        {
        //                            ds.Columns.Add(cell.Value.ToString().Trim());
        //                        }
        //                        else
        //                        {
        //                            break;
        //                        }
        //                    }
        //                    firstRow = false;
        //                }
        //                else
        //                {
        //                    int i = 0;
        //                    DataRow toInsert = ds.NewRow();
        //                    foreach (IXLCell cell in row.Cells(1, ds.Columns.Count))
        //                    {
        //                        try
        //                        {
        //                            toInsert[i] = cell.Value.ToString().Trim();
        //                        }
        //                        catch (Exception ex)
        //                        {

        //                        }
        //                        i++;
        //                    }
        //                    ds.Rows.Add(toInsert);
        //                }

        //            }
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Please save file in Excel WorkBook(.xlsx) format');", true);
        //        return;
        //    }

        //    for (int s = 0; s < ds.Rows.Count; s++)
        //    {
        //        string clid = ds.Rows[s][1].ToString().Trim().Trim();

        //        if (clid.Length == 0)
        //        {
        //            ds.Rows.RemoveAt(s);
        //        }
        //    }



        //    using (SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString))
        //    {
        //        sqlcon.Open();

        //        string IDNO = ""; string EmployeeName = ""; string FathersName = ""; string DateofBirth = ""; string Sex = ""; string MaritalStatus = ""; string Designation = "";
        //        string ClientId = ""; string Branch = ""; string Division = ""; string BankAccountNo = ""; string BankName = ""; string DateofJoining = ""; string Dateofleaving = ""; string ESIApplicable = ""; string ESINo = ""; string PFApplicable = ""; string PFNo = "";
        //        var EmpPFDeduct = 0; var EmpESIDeduct = 0; string Gender = ""; string mstatus = ""; string MotherName = ""; string IFSC = "";
        //        string MobileNo = ""; string UANNumber = ""; string AadharNumber = ""; string PANNumber = ""; string PresentAddress = "";
        //        string PermanentAddress = ""; string PTApplicable = ""; var EmpPTDeduct = 0; var EmployeeType = "G";
        //        string Created_By = ""; string Created_On = ""; string Excel_Number = ""; string Department = ""; string OldEmpID = "";

        //        #region Begin Getmax Id from DB
        //        int ExcelNo = 0;
        //        string selectquery = "select max(cast(Excel_Number as int )) as Id from empdetails ";
        //        DataTable dtExcelID = config.ExecuteAdaptorAsyncWithQueryParams(selectquery).Result;

        //        if (dtExcelID.Rows.Count > 0)
        //        {
        //            if (String.IsNullOrEmpty(dtExcelID.Rows[0]["Id"].ToString().Trim()) == false)
        //            {
        //                ExcelNo = Convert.ToInt32(dtExcelID.Rows[0]["Id"].ToString().Trim()) + 1;
        //            }
        //            else
        //            {
        //                ExcelNo = int.Parse("1");
        //            }
        //        }
        //        #endregion End Getmax Id from DB

        //        for (int i = 0; i < ds.Rows.Count; i++)
        //        {



        //            Created_On = DateTime.Now.ToString("dd/MM/yyyy");
        //            Created_On = Timings.Instance.CheckDateFormat(Created_On);


        //            IDNO = ds.Rows[i]["IDNO"].ToString().Trim();
        //            EmployeeName = ds.Rows[i]["Employee Name"].ToString().Trim();
        //            FathersName = ds.Rows[i]["Fathers Name"].ToString().Trim();
        //            MotherName = ds.Rows[i]["Mother Name"].ToString().Trim();
        //            Department = ds.Rows[i]["Department"].ToString().Trim();

        //            DateofBirth = ds.Rows[i]["Date of Birth"].ToString().Trim();

        //            string DateofBirth1 = "";
        //            if (DateofBirth.Length > 0)
        //            {
        //                string db1 = Convert.ToDateTime(DateofBirth).ToString("dd/MM/yyyy");
        //                DateofBirth1 = Timings.Instance.CheckDateFormat(db1);
        //            }
        //            else
        //            {
        //                DateofBirth1 = "01/01/1900";
        //            }


        //            Sex = ds.Rows[i]["Sex"].ToString().Trim();
        //            if (Sex == "F" || Sex == "f")
        //            {
        //                Gender = "F";
        //            }
        //            else
        //            {
        //                Gender = "M";
        //            }


        //            MaritalStatus = ds.Rows[i]["Marital Status"].ToString().Trim();
        //            if (MaritalStatus == "S" || MaritalStatus == "s")
        //            {
        //                mstatus = "S";
        //            }
        //            else if (MaritalStatus == "D" || MaritalStatus == "d")
        //            {
        //                mstatus = "D";
        //            }
        //            else if (MaritalStatus == "W" || MaritalStatus == "w")
        //            {
        //                mstatus = "W";
        //            }
        //            else
        //            {
        //                mstatus = "M";
        //            }
        //            Designation = ds.Rows[i]["Designation"].ToString().Trim();
        //            MobileNo = ds.Rows[i]["Mobile No"].ToString().Trim();
        //            UANNumber = ds.Rows[i]["UAN Number"].ToString().Trim();
        //            AadharNumber = ds.Rows[i]["Aadhar Number"].ToString().Trim();
        //            PANNumber = ds.Rows[i]["PAN Number"].ToString().Trim();
        //            PresentAddress = ds.Rows[i]["Present Address"].ToString().Trim();
        //            PermanentAddress = ds.Rows[i]["Permanent Address"].ToString().Trim();
        //            ClientId = ds.Rows[i]["Client ID"].ToString().Trim();
        //            Branch = ds.Rows[i]["Branch"].ToString().Trim();
        //            Division = ds.Rows[i]["Division"].ToString().Trim();
        //            BankAccountNo = ds.Rows[i]["Bank Account No"].ToString().Trim();
        //            IFSC = ds.Rows[i]["IFSC"].ToString().Trim();
        //            BankName = ds.Rows[i]["Bank Name"].ToString().Trim();
        //            DateofJoining = ds.Rows[i]["Date of Joining"].ToString().Trim();
        //            OldEmpID = ds.Rows[i]["Old Emp ID"].ToString().Trim();
        //            string DateofJoining1 = "";

        //            if (DateofJoining.Length > 0)
        //            {
        //                string dj1 = Convert.ToDateTime(DateofJoining).ToString("dd/MM/yyyy");
        //                DateofJoining1 = Timings.Instance.CheckDateFormat(dj1);
        //            }
        //            else
        //            {
        //                DateofJoining1 = "01/01/1900";
        //            }


        //            Dateofleaving = ds.Rows[i]["Date of leaving"].ToString().Trim();

        //            string Dateofleaving1 = "";
        //            if (Dateofleaving.Length > 0)
        //            {
        //                string dl1 = Convert.ToDateTime(Dateofleaving).ToString("dd/MM/yyyy");
        //                Dateofleaving1 = Timings.Instance.CheckDateFormat(dl1);
        //            }
        //            else
        //            {
        //                Dateofleaving1 = "01/01/1900";
        //            }


        //            ESIApplicable = ds.Rows[i]["ESI Applicable"].ToString().Trim();
        //            if (ESIApplicable == "yes" || ESIApplicable == "YES" || ESIApplicable == "Yes")
        //            {
        //                EmpESIDeduct = 1;
        //            }
        //            else
        //            {
        //                EmpESIDeduct = 0;
        //            }
        //            ESINo = ds.Rows[i]["ESI No"].ToString().Trim();
        //            PFApplicable = ds.Rows[i]["PF Applicable"].ToString().Trim();
        //            PFNo = ds.Rows[i]["PF No"].ToString().Trim();
        //            if (PFApplicable == "yes" || PFApplicable == "YES" || PFApplicable == "Yes")
        //            {
        //                EmpPFDeduct = 1;
        //            }
        //            else
        //            {
        //                EmpPFDeduct = 0;
        //            }

        //            PTApplicable = ds.Rows[i]["PT Applicable"].ToString().Trim().ToUpper();
        //            if (ESIApplicable == "YES")
        //            {
        //                EmpPTDeduct = 1;
        //            }
        //            else
        //            {
        //                EmpPTDeduct = 0;
        //            }

        //            EmployeeType= ds.Rows[i]["Employee Type"].ToString().Trim().ToUpper();

        //            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ToString().Trim());
        //            SqlCommand Httable = new SqlCommand();
        //            Httable.CommandText = "ADDEmpDetails";
        //            Httable.CommandTimeout = 0;
        //            Httable.CommandType = CommandType.StoredProcedure;
        //            Httable.Connection = conn;

        //            Httable.Parameters.Add("@EmpId", IDNO);
        //            Httable.Parameters.Add("@EmpFName", EmployeeName);
        //            Httable.Parameters.Add("@EmpFatherName", FathersName);
        //            Httable.Parameters.Add("@EmpMotherName", MotherName);
        //            Httable.Parameters.Add("@Department", Department);
        //            Httable.Parameters.Add("@EmpDtofBirth", DateofBirth1);
        //            Httable.Parameters.Add("@EmpSex", Gender);
        //            Httable.Parameters.Add("@EmpMaritalStatus", mstatus);
        //            Httable.Parameters.Add("@EmpDesgn", Designation);
        //            Httable.Parameters.Add("@EmpPhone", MobileNo);
        //            Httable.Parameters.Add("@empUANnumber", UANNumber);
        //            Httable.Parameters.Add("@AadharCardNo", AadharNumber);
        //            Httable.Parameters.Add("@PanCardNo", PANNumber);
        //            Httable.Parameters.Add("@prLmark", PresentAddress);
        //            Httable.Parameters.Add("@pelmark", PermanentAddress);
        //            Httable.Parameters.Add("@Branch", Branch);
        //            Httable.Parameters.Add("@Division", Division);
        //            Httable.Parameters.Add("@empbankacno", BankAccountNo);
        //            Httable.Parameters.Add("@empifsccode", IFSC);
        //            Httable.Parameters.Add("@empbankname", BankName);
        //            Httable.Parameters.Add("@EmpDtofJoining", DateofJoining1);
        //            Httable.Parameters.Add("@EmpDtofLeaving", Dateofleaving1);
        //            Httable.Parameters.Add("@EmpPFDeduct", EmpPFDeduct);
        //            Httable.Parameters.Add("@EmpPTDeduct", EmpPTDeduct);
        //            Httable.Parameters.Add("@empesino", ESINo);
        //            Httable.Parameters.Add("@EmpESIDeduct", EmpESIDeduct);
        //            Httable.Parameters.Add("@empepfno", PFNo);
        //            Httable.Parameters.Add("@EmployeeType", EmployeeType);
        //            Httable.Parameters.Add("@Excel_Number", ExcelNo);
        //            Httable.Parameters.Add("@Created_By", UserID);
        //            Httable.Parameters.Add("@Preferred_UnitId", ClientId);
        //            Httable.Parameters.Add("@Created_On", Created_On);
        //            Httable.Parameters.Add("@OldEmpid", OldEmpID);

        //            SqlParameter parm = new SqlParameter("@ExactEmpid", SqlDbType.NVarChar, 50);
        //            parm.Direction = ParameterDirection.Output; // This is important!
        //            Httable.Parameters.Add(parm);

        //            string ExactEmpid = (string)Httable.Parameters["@ExactEmpid"].Value;


        //            conn.Open();
        //            int status = Httable.ExecuteNonQuery();
        //            conn.Close();

        //            if (status > 0)
        //            {

        //                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Details added Successfuly');", true);



        //            }

        //        }
        //    }

        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}

        //protected void btnmodify_Click(object sender, EventArgs e)
        //{
        //    int result = 0;
        //    string ExcelSheetname = "";
        //    string FileName = FileUploadEmpDetails.FileName;
        //    string path = Path.Combine(Server.MapPath("~/ImportDocuments"), Guid.NewGuid().ToString() + Path.GetExtension(FileUploadEmpDetails.PostedFile.FileName));
        //    FileUploadEmpDetails.PostedFile.SaveAs(path);

        //    OleDbConnection con = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=Excel 12.0;");
        //    con.Open();
        //    dt = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        //    ExcelSheetname = dt.Rows[0]["TABLE_NAME"].ToString();

        //    OleDbCommand cmd = new OleDbCommand("Select [IDNO],[Employee Name],[Fathers Name],[Mother Name],[Date of Birth],[Sex],[Marital Status],[Designation],[Mobile No],[Department],[Aadhaar Number],[Present Address],[Permanent Address],[Client ID],[Branch],[Division],[Bank Account No],[Bank Name],[Date of Joining],[Date of leaving],[ESI Applicable],[ESI No],[PF Applicable],[PF No] from [" + ExcelSheetname + "]", con);
        //    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        //    DataTable ds = new DataTable();
        //    da.Fill(ds);


        //    using (SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString))
        //    {
        //        sqlcon.Open();

        //        string IDNO = ""; string EmployeeName = ""; string FathersName = ""; string DateofBirth = ""; string Sex = ""; string MaritalStatus = ""; string Designation = "";
        //        string ClientId = ""; string Branch = ""; string Division = ""; string BankAccountNo = ""; string BankName = ""; string DateofJoining = ""; string Dateofleaving = ""; string ESIApplicable = ""; string ESINo = ""; string PFApplicable = ""; string PFNo = "";
        //        var EmpPFDeduct = 0; var EmpESIDeduct = 0; string Gender = ""; string mstatus = ""; string MotherName = ""; string MobileNo = ""; string AadhaarNumber = ""; string PresentAddress = ""; string PermanentAddress = "";
        //        string Created_By = ""; string Created_On = ""; string Department = "";

        //        #region Begin Getmax Id from DB
        //        int ExcelNo = 0;
        //        string selectquery = "select max(cast(Excel_Number as int )) as Id from empdetails ";
        //        DataTable dtExcelID = config.ExecuteAdaptorAsyncWithQueryParams(selectquery).Result;

        //        if (dtExcelID.Rows.Count > 0)
        //        {
        //            if (String.IsNullOrEmpty(dtExcelID.Rows[0]["Id"].ToString()) == false)
        //            {
        //                ExcelNo = Convert.ToInt32(dtExcelID.Rows[0]["Id"].ToString()) + 1;
        //            }
        //            else
        //            {
        //                ExcelNo = int.Parse("1");
        //            }
        //        }
        //        #endregion End Getmax Id from DB

        //        for (int i = 0; i < ds.Rows.Count; i++)
        //        {



        //            Created_On = DateTime.Now.ToString("dd/MM/yyyy");
        //            Created_On = Timings.Instance.CheckDateFormat(Created_On);


        //            IDNO = ds.Rows[i]["IDNO"].ToString();
        //            EmployeeName = ds.Rows[i]["Employee Name"].ToString();
        //            FathersName = ds.Rows[i]["Fathers Name"].ToString();
        //            MotherName = ds.Rows[i]["Mother Name"].ToString();
        //            Department = ds.Rows[i]["Department"].ToString();

        //            DateofBirth = ds.Rows[i]["Date of Birth"].ToString();

        //            string DateofBirth1 = "";
        //            if (DateofBirth.Length > 0)
        //            {
        //                DateofBirth1 = Timings.Instance.CheckDateFormat(DateofBirth);
        //            }
        //            else
        //            {
        //                DateofBirth1 = "01/01/1900";
        //            }

        //            Sex = ds.Rows[i]["Sex"].ToString();


        //            if (Sex == "M" || Sex == "m")
        //            {
        //                Gender = "1";
        //            }
        //            else
        //            {
        //                Gender = "0";
        //            }
        //            MaritalStatus = ds.Rows[i]["Marital Status"].ToString();

        //            if (MaritalStatus == "M" || MaritalStatus == "m")
        //            {
        //                mstatus = "1";
        //            }
        //            else
        //            {
        //                mstatus = "0";
        //            }
        //            Designation = ds.Rows[i]["Designation"].ToString();
        //            MobileNo = ds.Rows[i]["Mobile No"].ToString();
        //            AadhaarNumber = ds.Rows[i]["Aadhaar Number"].ToString();
        //            PresentAddress = ds.Rows[i]["Present Address"].ToString();
        //            PermanentAddress = ds.Rows[i]["Permanent Address"].ToString();
        //            ClientId = ds.Rows[i]["Client ID"].ToString();
        //            Branch = ds.Rows[i]["Branch"].ToString();
        //            Division = ds.Rows[i]["Division"].ToString();
        //            BankAccountNo = ds.Rows[i]["Bank Account No"].ToString();
        //            BankName = ds.Rows[i]["Bank Name"].ToString();
        //            DateofJoining = ds.Rows[i]["Date of Joining"].ToString();

        //            string DateofJoining1 = "";

        //            if (DateofJoining.Length > 0)
        //            {
        //                DateofJoining1 = Timings.Instance.CheckDateFormat(DateofJoining);
        //            }
        //            else
        //            {
        //                DateofJoining1 = "01/01/1900";
        //            }


        //            Dateofleaving = ds.Rows[i]["Date of leaving"].ToString();

        //            string Dateofleaving1 = "";
        //            if (Dateofleaving.Length > 0)
        //            {
        //                Dateofleaving1 = Timings.Instance.CheckDateFormat(Dateofleaving);
        //            }
        //            else
        //            {
        //                Dateofleaving1 = "01/01/1900";
        //            }


        //            ESIApplicable = ds.Rows[i]["ESI Applicable"].ToString();
        //            if (ESIApplicable == "yes" || ESIApplicable == "YES" || ESIApplicable == "Yes")
        //            {
        //                EmpESIDeduct = 1;
        //            }
        //            else
        //            {
        //                EmpESIDeduct = 0;
        //            }
        //            ESINo = ds.Rows[i]["ESI No"].ToString();
        //            PFApplicable = ds.Rows[i]["PF Applicable"].ToString();
        //            PFNo = ds.Rows[i]["PF No"].ToString();
        //            if (PFApplicable == "yes" || PFApplicable == "YES" || PFApplicable == "Yes")
        //            {
        //                EmpPFDeduct = 1;
        //            }
        //            else
        //            {
        //                EmpPFDeduct = 0;
        //            }



        //            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ToString());
        //            SqlCommand Httable = new SqlCommand();
        //            Httable.CommandText = "modifyempdetails";
        //            Httable.CommandType = CommandType.StoredProcedure;
        //            Httable.Connection = conn;



        //            Httable.Parameters.Add("@EmpId", IDNO);

        //            Httable.Parameters.Add("@EmpFName", EmployeeName);
        //            Httable.Parameters.Add("@EmpFatherName", FathersName);
        //            Httable.Parameters.Add("@EmpMotherName", MotherName);
        //            Httable.Parameters.Add("@Department", Department);
        //            Httable.Parameters.Add("@EmpDtofBirth", DateofBirth1);
        //            Httable.Parameters.Add("@EmpSex", Gender);
        //            Httable.Parameters.Add("@EmpMaritalStatus", mstatus);
        //            Httable.Parameters.Add("@EmpDesgn", Designation);

        //            Httable.Parameters.Add("@EmpPhone", MobileNo);
        //            Httable.Parameters.Add("@aadhaarid", AadhaarNumber);
        //            Httable.Parameters.Add("@prLmark", PresentAddress);
        //            Httable.Parameters.Add("@pelmark", PermanentAddress);



        //            Httable.Parameters.Add("@Branch", Branch);
        //            Httable.Parameters.Add("@Division", Division);
        //            Httable.Parameters.Add("@empbankacno", BankAccountNo);
        //            Httable.Parameters.Add("@empbankname", BankName);


        //            Httable.Parameters.Add("@EmpDtofJoining", DateofJoining1);

        //            Httable.Parameters.Add("@EmpDtofLeaving", Dateofleaving1);


        //            Httable.Parameters.Add("@EmpPFDeduct", EmpPFDeduct);
        //            Httable.Parameters.Add("@empesino", ESINo);
        //            Httable.Parameters.Add("@EmpESIDeduct", EmpESIDeduct);
        //            Httable.Parameters.Add("@empepfno", PFNo);

        //            Httable.Parameters.Add("@Created_By", UserID);
        //            Httable.Parameters.Add("@Created_On", Created_On);
        //            Httable.Parameters.Add("@unitid", ClientId);





        //            //SqlParameter parm = new SqlParameter("@ExactEmpid", SqlDbType.NVarChar, 50);
        //            //parm.Direction = ParameterDirection.Output; // This is important!
        //            //Httable.Parameters.Add(parm);

        //            //string ExactEmpid = (string)Httable.Parameters["@ExactEmpid"].Value;


        //            conn.Open();
        //            int status = Httable.ExecuteNonQuery();
        //            conn.Close();

        //            if (status > 0)
        //            {

        //                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Details Updated Successfuly');", true);



        //            }

        //        }
        //    }
        //}
    }
}
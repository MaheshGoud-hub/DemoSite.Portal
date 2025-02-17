using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.IO;
using System.Data.OleDb;
using KLTS.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using ClosedXML.Excel;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Reports
{
    public partial class Imports : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        DataTable dt;
        string UserName = "";
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string ExcelSheetname = "";
        // code done by dhanalakshmi on 22-06-2023 for ref: 013349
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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("c3");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }
                    GetUnsavedData();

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
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            UserName = Session["UserId"].ToString();
        }

        public string GetExcelSheetNames()
        {

            OleDbConnection con = null;
            DataTable dt = null;
            string filename = Path.Combine(Server.MapPath("~/ImportDocuments"), Guid.NewGuid().ToString() + Path.GetExtension(fileupload1.PostedFile.FileName));
            fileupload1.PostedFile.SaveAs(filename);
            string extn = Path.GetExtension(fileupload1.PostedFile.FileName);
            string conStr = string.Empty;
            if (extn.ToLower() == ".xls")
            {
                conStr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filename + ";Extended properties=\"excel 8.0;HDR=Yes;IMEX=2\"";
            }
            else if (extn.ToLower() == ".xlsx")
            {
                conStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filename + ";Extended properties=\"excel 12.0;HDR=Yes;IMEX=2\"";
            }

            con = new OleDbConnection(conStr);
            con.Open();
            dt = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

            if (dt == null)
            {
                return null;
            }
            ExcelSheetname = dt.Rows[0]["TABLE_NAME"].ToString();

            return ExcelSheetname;
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtremarks.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Please fill Remarks');", true);
                    return;
                }

                string SheetName = "";
                SheetName = fileupload1.PostedFile.FileName;
                string filePath = Server.MapPath("~/ImportDocuments/") + Path.GetFileName(fileupload1.PostedFile.FileName);
                fileupload1.PostedFile.SaveAs(filePath);

                string extn = Path.GetExtension(fileupload1.PostedFile.FileName);

                //Create a new DataTable.
                DataTable dtexcel = new DataTable();

                if (extn.EndsWith(".xlsx"))
                {
                    using (XLWorkbook workBook = new XLWorkbook(filePath))
                    {
                        IXLWorksheet workSheet = workBook.Worksheet(1);

                        //Create a new DataTable.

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
                                    if (!string.IsNullOrEmpty(cell.Value.ToString()))
                                    {
                                        dtexcel.Columns.Add(cell.Value.ToString());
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
                                DataRow toInsert = dtexcel.NewRow();
                                foreach (IXLCell cell in row.Cells(1, dtexcel.Columns.Count))
                                {
                                    try
                                    {
                                        toInsert[i] = cell.Value.ToString();
                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                    i++;
                                }
                                dtexcel.Rows.Add(toInsert);
                            }

                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Please save file in Excel WorkBook(.xlsx) format');", true);
                    return;
                }

                for (int s = 0; s < dtexcel.Rows.Count; s++)
                {
                    string clid = dtexcel.Rows[s][1].ToString().Trim();

                    if (clid.Length == 0)
                    {
                        dtexcel.Rows.RemoveAt(s);
                    }
                }


                DataSet ds = new DataSet();
                ds.Tables.Add(dtexcel);

                string empids = string.Empty;

                string Remarks = txtremarks.Text.Trim();
                int ExcelNo = 0;

                string GetmaxExcelNo = "select isnull(max(isnull(ExcelNo,0)),0)  ExcelNo from BulkImports";
                DataTable DtExcelNo = config.ExecuteAdaptorAsyncWithQueryParams(GetmaxExcelNo).Result;
                if (DtExcelNo.Rows.Count == 0)
                {
                    ExcelNo = 1;
                }
                else
                {
                    ExcelNo = int.Parse(DtExcelNo.Rows[0]["ExcelNo"].ToString()) + 1;
                }
                string CheckSheet = "select top (1) * from BulkImports where ExeclSheetName='" + SheetName + "'";
                DataTable dtsheet = config.ExecuteAdaptorAsyncWithQueryParams(CheckSheet).Result;
                if (dtsheet.Rows.Count == 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string empid = string.Empty;
                        string DOJ = "01/01/1900";
                        string DOB = "01/01/1900";
                        string DOL = "01/01/1900";
                        string IFSCCode = string.Empty;
                        string BANKACNo = string.Empty;
                        string AadharcardNo = string.Empty;
                        string PANNo = string.Empty;
                        string PFNO = string.Empty;
                        string ESINO = string.Empty;
                        string UANNO = string.Empty;

                        string Error = "";

                        string EmpbankAcNoEmpid = "";
                        string EmppfnoEmpid = "";
                        string EmpesinoEmpid = "";
                        string EmpAadhaarnoEmpid = "";
                        string EmpRationCardNoEmpid = "";
                        string VoterIDNoEmpid = "";

                        int rationcardno = 0;
                        int voterno = 0;
                        int Bankno = 0;
                        int pfno = 0;
                        int esino = 0;
                        int AAdhaarno = 0;

                        int status = 0;

                        empid = dr["Emp Id"].ToString();

                        string sqlempid = "select empid from empdetails where empid='" + empid + "'";
                        DataTable dtempid = config.ExecuteAdaptorAsyncWithQueryParams(sqlempid).Result;
                        if (dtempid.Rows.Count == 0)
                        {
                            Error = "Please enter valid empid (" + empid + " )";
                        }

                        if (ddloption.SelectedIndex == 1)
                        {
                            DOJ = dr["Date of Joining (yyyy/MM/dd)"].ToString();

                            DateTime dts;
                            string[] formats = { "yyyy/MM/dd" };
                            if (!DateTime.TryParseExact(DOJ, formats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out dts))
                            {

                                Error = "Please Check DOJ Date Format (" + DOJ + " )";
                            }


                            string db1 = Convert.ToDateTime(DOJ).ToString("dd/MM/yyyy");
                            DOJ = Timings.Instance.CheckDateFormat(db1);
                        }





                        if (ddloption.SelectedIndex == 2)
                        {
                            DOB = dr["Date of Birth (yyyy/MM/dd)"].ToString();

                            DateTime dts;
                            string[] formats = { "yyyy/MM/dd" };
                            if (!DateTime.TryParseExact(DOB, formats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out dts))
                            {

                                Error = "Please Check DOB Date Format ( " + DOB + " )";
                            }
                            string db1 = Convert.ToDateTime(DOB).ToString("dd/MM/yyyy");
                            DOB = Timings.Instance.CheckDateFormat(db1);

                        }

                        if (ddloption.SelectedIndex == 3)
                        {
                            DOL = dr["Date of leaving (yyyy/MM/dd)"].ToString();

                            DateTime dts;
                            string[] formats = { "yyyy/MM/dd" };
                            if (!DateTime.TryParseExact(DOL, formats,
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out dts))
                            {

                                Error = "Please Check DOL Date Format (" + DOL + " )";
                            }
                            string db1 = Convert.ToDateTime(DOL).ToString("dd/MM/yyyy");
                            DOL = Timings.Instance.CheckDateFormat(db1);

                        }

                        if (ddloption.SelectedIndex == 4)
                        {
                            IFSCCode = dr["IFSC Code"].ToString();


                            string newifsc = "";

                            if (IFSCCode.Trim().Length > 0)
                            {
                                if (IFSCCode.Trim().Length > 11 || IFSCCode.Trim().Length < 11)
                                {
                                    Error = "Number of characters for Bank IFSC should be 11 characters. Please check and verify the IFSC. (" + IFSCCode + " )";
                                }
                            }

                            if (IFSCCode.Length > 0)
                            {
                                newifsc = IFSCCode.Trim().Substring(4, 1);

                                if (!Regex.IsMatch(newifsc, "^[0-9]*$"))
                                {
                                    Error = "Please check the 5th character of entered ifsc code (" + IFSCCode + " )";

                                }
                            }

                        }

                        if (ddloption.SelectedIndex == 5)
                        {
                            BANKACNo = dr["Bank A/C No"].ToString();

                            if (BANKACNo.Trim().Length > 0)
                            {
                                string ChkNo = "select Empid,EmpBankAcNo from empdetails where EmpBankAcNo='" + BANKACNo.Trim() + "' and empstatus=1";
                                DataTable dtBAcno = config.ExecuteAdaptorAsyncWithQueryParams(ChkNo).Result;

                                for (int i = 0; i < dtBAcno.Rows.Count; i++)
                                {
                                    if (BANKACNo == dtBAcno.Rows[i]["EmpBankAcNo"].ToString() && empid != dtBAcno.Rows[i]["Empid"].ToString())
                                    {
                                        EmpbankAcNoEmpid = dtBAcno.Rows[i]["Empid"].ToString();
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
                                    Error = "Employee details are not saved because Bank A/c Number'" + BANKACNo + "' already exists for Employee '" + EmpbankAcNoEmpid + "'";
                                }

                            }
                        }

                        if (ddloption.SelectedIndex == 6)
                        {
                            AadharcardNo = dr["Aadhar Card No"].ToString();

                            if (AadharcardNo.Trim().Length != 0)
                            {
                                string Selaadhaarno = "select AadharCardNo,ep.Empid from EmpProofDetails ep inner join EmpDetails ed on ep.Empid=ed.EmpId where AadharCardNo='" + AadharcardNo + "' and empstatus=1";
                                DataTable dtAadhaarno = config.ExecuteAdaptorAsyncWithQueryParams(Selaadhaarno).Result;

                                for (int i = 0; i < dtAadhaarno.Rows.Count; i++)
                                {
                                    if (AadharcardNo == dtAadhaarno.Rows[i]["AadharCardNo"].ToString() && empid != dtAadhaarno.Rows[i]["Empid"].ToString())
                                    {
                                        EmpAadhaarnoEmpid = dtAadhaarno.Rows[i]["Empid"].ToString();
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
                                Error = "Employee details are not saved because Aadhaar No.'" + AadharcardNo + "' already exists for Employee '" + EmpAadhaarnoEmpid + "'";
                            }

                        }

                        if (ddloption.SelectedIndex == 7)
                        {
                            PANNo = dr["PAN No"].ToString();
                        }

                        if (ddloption.SelectedIndex == 8)
                        {
                            PFNO = dr["PF No"].ToString();


                            if (PFNO.Trim().Length != 0)
                            {
                                string Selpfno = "select Empepfno,ep.Empid from empepfcodes ep inner join EmpDetails ed on ep.Empid=ed.EmpId where  Empepfno='" + PFNO + "' and empstatus=1";
                                DataTable dtpfno = config.ExecuteAdaptorAsyncWithQueryParams(Selpfno).Result;

                                for (int i = 0; i < dtpfno.Rows.Count; i++)
                                {
                                    if (PFNO == dtpfno.Rows[i]["Empepfno"].ToString() && empid != dtpfno.Rows[i]["Empid"].ToString())
                                    {
                                        EmppfnoEmpid = dtpfno.Rows[i]["Empid"].ToString();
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
                                Error = "Employee details are not saved because PF No.'" + PFNO + "' already exists for Employee '" + EmppfnoEmpid + "'";
                            }

                        }

                        if (ddloption.SelectedIndex == 9)
                        {
                            ESINO = dr["ESI No"].ToString();

                            if (ESINO.Trim().Length != 0)
                            {
                                string Selesino = "select Empesino,ep.Empid from empesicodes ep inner join EmpDetails ed on ep.Empid=ed.EmpId  where  Empesino='" + ESINO + "' and empstatus=1";
                                DataTable dtesino = config.ExecuteAdaptorAsyncWithQueryParams(Selesino).Result;

                                for (int i = 0; i < dtesino.Rows.Count; i++)
                                {
                                    if (ESINO == dtesino.Rows[i]["Empesino"].ToString() && empid != dtesino.Rows[i]["Empid"].ToString())
                                    {
                                        EmpesinoEmpid = dtesino.Rows[i]["Empid"].ToString();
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
                                Error = "Employee details are not saved because ESI No.'" + ESINO + "' already exists for Employee '" + EmpesinoEmpid + "'";
                            }
                        }

                        if (ddloption.SelectedIndex == 10)
                        {
                            UANNO = dr["UAN No"].ToString();


                            string EmpUANNoEmpid = "";
                            int uanno = 0;

                            if (UANNO.Trim().Length != 0)
                            {
                                string SelBankacno = "select EmpUANNumber,Empid from EmpDetails  where EmpUANNumber='" + UANNO.Trim() + "' and empstatus=1";
                                DataTable dtBAcno = config.ExecuteReaderWithQueryAsync(SelBankacno).Result;

                                for (int i = 0; i < dtBAcno.Rows.Count; i++)
                                {
                                    if (UANNO == dtBAcno.Rows[i]["EmpUANNumber"].ToString() && empid != dtBAcno.Rows[i]["Empid"].ToString())
                                    {
                                        EmpUANNoEmpid = dtBAcno.Rows[i]["Empid"].ToString();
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
                                Error = "Employee details not saved because UAN Number '" + UANNO + "'already exists for Employee '" + EmpUANNoEmpid + "'";

                            }

                        }

                        Hashtable htParams = new Hashtable();
                        DataTable dt = null;

                        string SPName = "SaveBulkimportData";

                        htParams.Add("@option", ddloption.SelectedIndex);
                        htParams.Add("@EmpID", empid);
                        htParams.Add("@DOJ", (DOJ));
                        htParams.Add("@DOB", DOB);
                        htParams.Add("@DOL", DOL);
                        htParams.Add("@IFSCCode", IFSCCode);
                        htParams.Add("@BankACno", BANKACNo);
                        htParams.Add("@AadharCardNo", AadharcardNo);
                        htParams.Add("@PANNo", PANNo);
                        htParams.Add("@PFNo", PFNO);
                        htParams.Add("@ESINO", ESINO);
                        htParams.Add("@UANNo", UANNO);
                        htParams.Add("@Username", UserName);
                        htParams.Add("@ExcelSheetName", SheetName);
                        htParams.Add("@Remarks", Remarks);
                        htParams.Add("@Error", Error.Trim());
                        htParams.Add("@ImportType", ddloption.SelectedItem.ToString());
                        htParams.Add("@ExcelNo", ExcelNo);


                        status = config.ExecuteNonQueryParamsAsync(SPName, htParams).Result;

                        if (status > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee Details Modified Successfuly');", true);
                        }

                        GetUnsavedData();

                    }

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Employee details are not saved because this sheet is already uploaded');", true);
                    return;
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void lnkImportfromexcel_Click(object sender, EventArgs e)
        {
            Hashtable htParams = new Hashtable();
            DataTable dt = null;

            string SPName = "GetBulkimportSampleSheets";
            htParams.Add("@option", ddloption.SelectedIndex);
            dt = config.ExecuteAdaptorAsyncWithParams(SPName, htParams).Result;

            gve.NewExportExcel("SampleSheet.xlsx", dt);
        }

        protected void btnunsaved_Click(object sender, EventArgs e)
        {
            string Qry = "select EmpID 'ID',ImportType 'Import Type',Remarks,case CONVERT(nvarchar(10),Created_On,103) when '01/01/1900' then '' else CONVERT(nvarchar(10),Created_On,103) end  'Import On',Created_by 'import by' from UnsavedBulkImports where excelno in (select max(excelno) from UnsavedBulkImports)";
            dt = config.ExecuteAdaptorAsyncWithQueryParams(Qry).Result;
            if (dt.Rows.Count > 0)
            {
                gve.NewExportExcel("UnsavedData.xlsx", dt);
            }
        }

        public void GetUnsavedData()
        {
            string Qry = "select EmpID 'ID',ImportType 'Import Type',Remarks,Created_On 'Import On',Created_by 'import by' from UnsavedBulkImports where excelno in (select max(excelno) from UnsavedBulkImports)";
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
    }
}
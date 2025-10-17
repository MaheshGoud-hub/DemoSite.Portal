using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using DemoSite.Portal.DAL;
using System.Web.Script.Services;
using KLTS.Data;

/// <summary>
/// Summary description for Autocompletion
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class Autocompletion : System.Web.Services.WebService
{
    AppConfiguration Config = new AppConfiguration();

    public Autocompletion()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    public List<string> getempid(string term)
    {
        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();
        List<string> listempid = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            SqlCommand cmd = new SqlCommand("select empid from empdetails where empid like '%"+ term + "%'  and Branch in (" + BranchID + ")  ", cn);
            cmd.CommandType = CommandType.Text;
            cn.Open();
            SqlDataReader dr=  cmd.ExecuteReader();
            while (dr.Read())
            {
                listempid.Add(dr["empid"].ToString());

            }
            return listempid;
        }
            
    }


    [WebMethod(EnableSession = true)]
    public List<string> GetEmpIDs(string term, string IssueType)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpIds = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {
            if (IssueType == "I" || IssueType == "D")
            {
                cmd = new SqlCommand("Select empid from empdetails where EmpId like '%" + EmpIDPrefix + "%'  and Branch in (" + BranchID + ")  and empid like '%" + term + "%' ", cn);
            }
            else
            {
                cmd = new SqlCommand("Select empid from empdetails where EmpId like '%" + EmpIDPrefix + "%'  and Branch in (" + BranchID + ")  and empid like '%" + term + "%'  and employeetype='S'  ", cn);
            }

            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpIds.Add(dr["empid"].ToString());
            }

            return EmpIds;
        }


    }

    [WebMethod(EnableSession = true)]
    public List<string> GetEmpIDandoldids(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpIds = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            cmd = new SqlCommand("Select  empid+'- '+oldempid as Empid from empdetails where EmpId like '" + EmpIDPrefix + "%' and Branch in ("+ BranchID + ") and (empid like '%" + term + "%') and empid not like 'nya%'   ", cn);


            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpIds.Add(dr["empid"].ToString());
            }

            return EmpIds;
        }


    }


    [WebMethod(EnableSession = true)]
    public List<string> GetFormEmpIDs(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpIds = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            cmd = new SqlCommand("Select empid from empdetails where EmpId like '" + EmpIDPrefix + "%'  and Branch in (" + BranchID + ")  and (empid like '%" + term + "%') and empid not like 'nya%'   ", cn);


            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpIds.Add(dr["empid"].ToString());
            }

            return EmpIds;
        }


    }


    [WebMethod(EnableSession = true)]
    public string GetTempEmpIDs()
    {
        AppConfiguration config = new AppConfiguration();

        string SqlqryForEmpid = "select Max(right(empid,6)) as Empid From KYCVerfDetails where emptype='New' ";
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

    [WebMethod(EnableSession = true)]
    public List<string> GetKYCEmps(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpIds = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            cmd = new SqlCommand("Select  empid+'-'+oldempid+'-'+empfname as Empid from empdetails where  Branch in (" + BranchID + ") and (empid like '%" + term + "%' or oldempid like '%" + term + "%' or empfname like '%" + term + "%') and empid not like 'nya%' and empstatus=1  ", cn);


            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpIds.Add(dr["empid"].ToString());
            }

            return EmpIds;
        }


    }


    [WebMethod(EnableSession = true)]
    public List<string> GetFormEmpNames(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpNames = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;

        using (SqlConnection cn = new SqlConnection(cs))
        {

            SqlCommand cmd = new SqlCommand("Select (empfname+' '+empmname+' '+emplname) as Name from empdetails where EmpId like '" + EmpIDPrefix + "%'  and Branch in (" + BranchID + ")  and empid not like 'nya%' and (empfname+' '+empmname+' '+emplname) like '%" + term + "%' ", cn);
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpNames.Add(dr["Name"].ToString());
            }

            return EmpNames;
        }


    }


    [WebMethod(EnableSession = true)]
    public List<string> GetEmpNames(string term, string IssueType)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpNames = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {
            if (IssueType == "I" || IssueType == "D")
            {

                cmd = new SqlCommand("Select (empfname+' '+empmname+' '+emplname) as Name from empdetails where EmpId like '%" + EmpIDPrefix + "%' and Branch in (" + BranchID + ")   and  (empfname+' '+empmname+' '+emplname) like '%" + term + "%' ", cn);
            }
            else
            {
                cmd = new SqlCommand("Select (empfname+' '+empmname+' '+emplname) as Name from empdetails where EmpId like '%" + EmpIDPrefix + "%' and Branch in (" + BranchID + ")   and employeetype='S' and  (empfname+' '+empmname+' '+emplname) like '%" + term + "%' ", cn);

            }

            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpNames.Add(dr["Name"].ToString());
            }

            return EmpNames;
        }


    }

    [WebMethod(EnableSession = true)]
    public List<string> GetFormBillNos(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> BillNos = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            cmd = new SqlCommand("select BillNo from UnitBill where BillNo like '%" + term + "%' union select billno from MUnitBill where BillNo like '%" + term + "%'", cn);


            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@term", term);
            // cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                BillNos.Add(dr["BillNo"].ToString());
            }

            return BillNos;
        }


    }

    [WebMethod(EnableSession = true)]
    public List<string> GetFormEmpIDNames(string term)
    {
        var EmpIDPrefix = string.Empty;
        EmpIDPrefix = HttpContext.Current.Session["EmpIDPrefix"].ToString();

        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();

        List<string> EmpNames = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;

        using (SqlConnection cn = new SqlConnection(cs))
        {

            SqlCommand cmd = new SqlCommand("Select (empid+' - '+empfname+' '+empmname+' '+emplname) as Name from empdetails where EmpId like '" + EmpIDPrefix + "%'  and Branch in (" + BranchID + ")  and empid not like 'nya%' and (empid like '%" + term + "%' or  (empfname+' '+empmname+' '+emplname) like '%" + term + "%') ", cn);
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@term", term);
            cmd.Parameters.AddWithValue("@EmpIDPrefix", EmpIDPrefix);

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmpNames.Add(dr["Name"].ToString());
            }

            return EmpNames;
        }


    }

    #region Code By Komali
    [WebMethod(EnableSession = true)]
    [ScriptMethod(UseHttpGet = true)]
    public List<EmpPaySheet_ResultSet> GetEmpPaysheetResultSet()
    {
        DataTable _table = new DataTable();
        List<EmpPaySheet_ResultSet> ResultSet = new List<EmpPaySheet_ResultSet>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "GetPaySheetResultSet";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            EmpPaySheet_ResultSet prs = new EmpPaySheet_ResultSet();
            prs.DisplayName = _table.Rows[i]["DisplayName"].ToString();
            prs.ColumnName = _table.Rows[i]["ColumnName"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(UseHttpGet = true)]
    public List<PFESI_Components> GetPFESI_Components()
    {
        DataTable _table = new DataTable();
        List<PFESI_Components> ResultSet = new List<PFESI_Components>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "USP_GetCompnts_PF_ESI";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            PFESI_Components prs = new PFESI_Components();
            prs.FieldName = _table.Rows[i]["FieldName"].ToString();
            prs.ColumnName = _table.Rows[i]["ColumnName"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(UseHttpGet = true)]
    public List<PFESI_Components> GetWageCalculation_Components()
    {
        DataTable _table = new DataTable();
        List<PFESI_Components> ResultSet = new List<PFESI_Components>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "USP_GetWagesCalOnCmpnts";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            PFESI_Components prs = new PFESI_Components();
            prs.FieldName = _table.Rows[i]["FieldName"].ToString();
            prs.ColumnName = _table.Rows[i]["ColumnName"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(UseHttpGet = true)]
    public List<PFESI_Components> GetLoanDeduction_Components()
    {
        DataTable _table = new DataTable();
        List<PFESI_Components> ResultSet = new List<PFESI_Components>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "USP_GetLoanDeductions";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            PFESI_Components prs = new PFESI_Components();
            prs.FieldName = _table.Rows[i]["FieldName"].ToString();
            prs.ColumnName = _table.Rows[i]["ColumnName"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(UseHttpGet = true)]
    public List<wageGridFields> WageGridFields()
    {
        DataTable _table = new DataTable();
        List<wageGridFields> ResultSet = new List<wageGridFields>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "USP_GetCustomFields";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@tableName", "ContractDetailsSW");
        cmd.Parameters.AddWithValue("@FieldName", DBNull.Value.ToString());
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            wageGridFields prs = new wageGridFields();
            prs.FieldID = _table.Rows[i]["FieldID"].ToString();
            prs.FieldName = _table.Rows[i]["FieldName"].ToString();
            prs.FieldType = _table.Rows[i]["FieldType"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    [WebMethod(EnableSession = true)]
    public dynamic InsertsalStr_data(List<InsEmpAtt_data> data, string EmpID, string ID, string Status, string FromDate, string ToDate)
    {
        DataTable EmpAttDT = new DataTable();
        EmpAttDT.Columns.Add("FieldID");
        EmpAttDT.Columns.Add("FieldValue");
        EmpAttDT.Columns.Add("Designation");
        EmpAttDT.Columns.Add("RowNo");

        for (var i = 0; i < data.Count; i++)
        {
            DataRow dr = EmpAttDT.NewRow();

            dr["FieldID"] = data[i].FieldID;
            dr["FieldValue"] = data[i].FieldValue;
            dr["Designation"] = "1";
            dr["RowNo"] = "1";
            EmpAttDT.Rows.Add(dr);
        }
        if (EmpAttDT.Rows.Count > 0)
        {
            var ContractStartDate = "";
            var ContractEndDate = "";
            ContractStartDate = Timings.Instance.CheckDateFormat(FromDate);
            ContractEndDate = Timings.Instance.CheckDateFormat(ToDate);

            var empID = EmpID.Split('-')[0].Trim();

            string SPName = "USP_InsertSalStructure_Data";
            Hashtable HtAddcustomFields = new Hashtable();
            HtAddcustomFields.Add("@CustomFieldData", EmpAttDT);
            HtAddcustomFields.Add("@EmpID", empID);
            HtAddcustomFields.Add("@ID", ID);
            HtAddcustomFields.Add("@FromDate", ContractStartDate);
            HtAddcustomFields.Add("@ToDate", ContractEndDate);
            HtAddcustomFields.Add("@EmpStatus", Status);
            var IRecordStatus = Config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
            if (IRecordStatus > 0)
            {
                return "success";
            }
            else
            {
                return "0";
            }
        }
        else
        {
            return " ";
        }
    }

    [WebMethod(EnableSession = true)]
    public List<GetSalStrData> GetSalStrData(string EMPID, string ID)
    {
        DataTable _table = new DataTable();
        List<GetSalStrData> ResultSet = new List<GetSalStrData>();
        var connectionstring = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        string sp = "USP_GetEMpSalStr_Data";
        SqlConnection con = new SqlConnection(connectionstring);
        SqlCommand cmd = new SqlCommand(sp, con);
        con.Open();
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@EmpID", EMPID.Split('-')[0].Trim());
        cmd.Parameters.AddWithValue("@ID", ID);
        SqlDataAdapter _adapter = new SqlDataAdapter(cmd);
        using (_adapter)
        {
            {
                _adapter.Fill(_table);
                int count = _table.Rows.Count;
            }
        }

        for (var i = 0; i < _table.Rows.Count; i++)
        {
            GetSalStrData prs = new GetSalStrData();
            prs.FieldID = _table.Rows[i]["FieldID"].ToString();
            prs.FieldName = _table.Rows[i]["FieldName"].ToString();
            prs.FieldType = _table.Rows[i]["FieldType"].ToString();
            prs.FieldValue = _table.Rows[i]["FieldValue"].ToString();
            prs.FromDate = _table.Rows[i]["FromDate"].ToString();
            prs.ToDate = _table.Rows[i]["ToDate"].ToString();
            ResultSet.Add(prs);
        }
        return ResultSet;
    }

    #endregion Code By Komali

    [WebMethod]
    public List<string> Bindgrid(string Type)
    {



        List<string> rowvalues = new List<string>();
        rowvalues.Clear();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {
            if (Type == "CRN")
            {
                cmd = new SqlCommand("select '' as CreditNoteRemarks,'' as CreditNoteHSN,'0' as CreditNoteAmt,'0' as CreditNoteCGSTPrc,'0' as CreditNoteCGST,'0' as CreditNoteSGSTPrc,0 as CreditNoteSGST,'0' as CreditNoteIGSTPrc,0 as CreditNoteIGST,0 as CreditNoteTotalTaxAmt ", cn);
            }
            else
            {
                cmd = new SqlCommand("select '' as DebitNoteRemarks,'' as DebitNoteHSN,'0' as DebitNoteAmt,'0' as DebitNoteCGSTPrc,'0' as DebitNoteCGST,'0' as DebitNoteSGSTPrc,0 as DebitNoteSGST,'0' as DebitNoteIGSTPrc,0 as DebitNoteIGST,0 as DebitNoteTotalTaxAmt ", cn);

            }

            cmd.CommandType = CommandType.Text;
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (Type == "CRN")
                {
                    rowvalues.Add(dr["CreditNoteRemarks"].ToString());
                    rowvalues.Add(dr["CreditNoteHSN"].ToString());
                    rowvalues.Add(dr["CreditNoteAmt"].ToString());
                    rowvalues.Add(dr["CreditNoteCGSTPrc"].ToString());
                    rowvalues.Add(dr["CreditNoteCGST"].ToString());
                    rowvalues.Add(dr["CreditNoteSGSTPrc"].ToString());
                    rowvalues.Add(dr["CreditNoteSGST"].ToString());
                    rowvalues.Add(dr["CreditNoteIGSTPrc"].ToString());
                    rowvalues.Add(dr["CreditNoteIGST"].ToString());
                    rowvalues.Add(dr["CreditNoteTotalTaxAmt"].ToString());
                }
                else
                {
                    rowvalues.Add(dr["DebitNoteRemarks"].ToString());
                    rowvalues.Add(dr["DebitNoteHSN"].ToString());
                    rowvalues.Add(dr["DebitNoteAmt"].ToString());
                    rowvalues.Add(dr["DebitNoteCGSTPrc"].ToString());
                    rowvalues.Add(dr["DebitNoteCGST"].ToString());
                    rowvalues.Add(dr["DebitNoteSGSTPrc"].ToString());
                    rowvalues.Add(dr["DebitNoteSGST"].ToString());
                    rowvalues.Add(dr["DebitNoteIGSTPrc"].ToString());
                    rowvalues.Add(dr["DebitNoteIGST"].ToString());
                    rowvalues.Add(dr["DebitNoteTotalTaxAmt"].ToString());
                }

            }

            return rowvalues;
        }


    }

    [WebMethod]
    public string CheckDuplicateFieldNames(string FieldValue)
    {

        string Result = "";

        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        SqlCommand cmd;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            cmd = new SqlCommand("Select Fieldname from customfield  where Fieldname like '%" + FieldValue + "%'" +
                                 " union" +
                                " select fieldname from EmpAttandance_Fields where fieldname like '%" + FieldValue + "%'" +
                                 " union" +
                                " select loantype from LoanTypes where LoanType like '%" + FieldValue + "%' ", cn);
            cmd.CommandType = CommandType.Text;
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Result = "Exists";

            }
            else
            {
                Result = "Not Exists";

            }

            return Result;
        }


    }

    [WebMethod(EnableSession = true)]
    public List<string> GetClientIDs(string term)
    {
        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();
        List<string> listempid = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            SqlCommand cmd = new SqlCommand("select clientid from clients where branchid='" + BranchID + "' and  clientid like '%" + term + "%'", cn);
            cmd.CommandType = CommandType.Text;
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listempid.Add(dr["clientid"].ToString());

            }
            return listempid;
        }
    }

    [WebMethod(EnableSession = true)]
    public List<string> GetClientNames(string term)
    {
        var BranchID = string.Empty;
        BranchID = HttpContext.Current.Session["BranchID"].ToString();
        List<string> listempid = new List<string>();
        string cs = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        using (SqlConnection cn = new SqlConnection(cs))
        {

            SqlCommand cmd = new SqlCommand("select clientname from clients where branchid='" + BranchID + "' and clientname like '%" + term + "%'", cn);
            cmd.CommandType = CommandType.Text;
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listempid.Add(dr["clientname"].ToString());

            }
            return listempid;
        }
    }

    [WebMethod(EnableSession = true)]
    public PwdUpdatedOnData[] CheckPasswordUpdatedDays(string uname)
    {
        AppConfiguration config = new AppConfiguration();

        List<PwdUpdatedOnData> details = new List<PwdUpdatedOnData>();

        DataTable dt = null;

        string constr = ConfigurationManager.ConnectionStrings["KLTSConnectionString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand("select DATEDIFF(DAY,  PasswordUpdatedOn,getdate() ) as Totaldays,password from logindetails where username=@uname"))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.Connection = con;

                    sda.SelectCommand = cmd;
                    cmd.Parameters.AddWithValue("@uname", uname);
                    using (dt = new DataTable())
                    {
                        dt.TableName = "Login";
                        sda.Fill(dt);
                    }
                }
            }
        }



        foreach (DataRow dtrow in dt.Rows)
        {
            PwdUpdatedOnData pdays = new PwdUpdatedOnData();
            pdays.Dayscount = int.Parse(dtrow["Totaldays"].ToString());
            pdays.Password = dtrow["Password"].ToString();
            details.Add(pdays);
        }

        return details.ToArray();

    }


}

public class EmpPaySheet_ResultSet
{
    public string DisplayName { get; set; }
    public string ColumnName { get; set; }
}

public class PFESI_Components
{
    public string FieldName { get; set; }
    public string ColumnName { get; set; }
}

public class wageGridFields
{
    public string FieldID { get; set; }
    public string FieldName { get; set; }
    public string FieldType { get; set; }
}

public class GetSalStrData
{
    public string FieldID { get; set; }
    public string FieldName { get; set; }
    public string FieldType { get; set; }
    public string FieldValue { get; set; }
    public string FromDate { get; set; }
    public string ToDate { get; set; }
}

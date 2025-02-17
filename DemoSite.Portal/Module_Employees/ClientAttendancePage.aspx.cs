using KLTS.Data;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using System.Web;
using DemoSite.Portal.DAL;
using System.Web.UI;


namespace DemoSite.Portal
{
    public partial class ClientAttendancePage : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        private static string EmpIDPrefix = string.Empty;
        private static string CmpIDPrefix = string.Empty;
        private static string BranchID = string.Empty;
        private static DataTable _dtEmployees = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                EmpIDPrefix = Session["EmpIDPrefix"].ToString();
                CmpIDPrefix = Session["CmpIDPrefix"].ToString();
                if (!IsPostBack)
                {
                    FillMonthList();
                    GetClientsData();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }

        }

        protected string GetContractID(string clientId, string Attsno)
        {
            DateTime LastDate = DateTime.Now;

            var qrycontractscount = "select count(distinct contractid) contractcount from contracts where ClientId = '" + clientId + "'";
            var datacontractscount = config.ExecuteReaderWithQueryAsync(qrycontractscount).Result;

            int contractcount = 0;

            if (datacontractscount.Rows.Count > 0)
            {
                contractcount = int.Parse(datacontractscount.Rows[0]["contractcount"].ToString());
            }

            var strquery = "select contractid from contracts where clientid= '" + clientId + "'  and '" + LastDate + "' between contractstartdate and contractenddate";
            var contractdata = config.ExecuteReaderWithQueryAsync(strquery).Result;
            var contractId = string.Empty;
            if (contractdata.Rows.Count > 0)
            {
                if (Attsno == "1")
                {
                    contractId = contractdata.Rows[0]["contractid"].ToString();

                }
                else
                {
                    if (contractcount > 1)
                    {
                        int contractno = int.Parse((contractdata.Rows[0]["contractid"].ToString().Substring((contractdata.Rows[0]["contractid"].ToString()).Length - 1 - 1))) - 1;

                        if (contractno.ToString().Length == 2)
                        {
                            contractId = clientId + "/" + contractno.ToString();
                        }
                        else
                        {
                            contractId = clientId + "/0" + contractno.ToString();
                        }
                    }
                    else
                    {
                        //result = "Attendancefail";
                        //resultobj = "Attendance cannot be added as only one contract is available.";
                    }
                }
            }
            return contractId;
        }

        private void GetClientsData()
        {
            BranchID = HttpContext.Current.Session["BranchID"].ToString();

            var result = "";
            string query = "select (clientid+' - '+isnull(UnitCode,'')) as clientid,clientname,clientphonenumbers,ourcontactpersonid from clients where ClientId like '" + CmpIDPrefix + "%' and ClientStatus=1 and BranchID in (" + BranchID + ") Order By  ClientId";
            var dtAllClients = SqlHelper.Instance.GetTableByQuery(query);
            if (dtAllClients.Rows.Count > 0)
            {
                var obj = (from row in dtAllClients.AsEnumerable()
                           select new
                           {
                               ClientId = row.Field<string>("clientid"),
                               ClientName = row.Field<string>("clientname"),
                               PhoneNumber = row.Field<string>("clientphonenumbers"),
                               ContactPerson = row.Field<string>("ourcontactpersonid")
                           }).ToList();
                result = new JavaScriptSerializer().Serialize(obj);

                hdClientData.Value = result;
            }
        }

        protected void FillMonthList()
        {
            //month
            var formatInfoinfo = new DateTimeFormatInfo();
            string[] monthName = formatInfoinfo.MonthNames;
            string month = monthName[DateTime.Now.Month - 1];
            string LastMonth = "";
            ddlMonth.Items.Add(month);
            try
            {
                month = monthName[DateTime.Now.Month - 2];
            }
            catch (IndexOutOfRangeException ex)
            {
                month = monthName[11];
            }
            try
            {
                LastMonth = monthName[DateTime.Now.Month - 3];
            }
            catch (IndexOutOfRangeException ex)
            {
                LastMonth = monthName[12 - (3 - DateTime.Now.Month)];
            }

            ddlMonth.Items.Add(month);
            ddlMonth.Items.Add(LastMonth);

            ddlMonth.Items.Insert(0, new System.Web.UI.WebControls.ListItem { Value = "0", Text = "--Select--" });

        }
    }

}
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.IO;
using System.Data.OleDb;
using KLTS.Data;
using ClosedXML.Excel;
using DemoSite.Portal.DAL;
using System.Collections;

namespace DemoSite.Portal.Module_Reports
{
    public partial class ImportClientDetails : System.Web.UI.Page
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
            string qry = "select '' as 'Client ID' ,'' 'Client Name' ,'' 'Short Name' ,'' 'Bill To Line 1' ,'' 'Bill To Line 2' ,'' 'Bill To Line 3' ,'' 'Bill To Line 4' ,'' 'Bill To Line 5' ,'' 'Bill To Line 6' ,'' 'Bill To State' ,'' 'Bill To State Code' ,'' 'Bill To GSTIN/Unique ID' ,'' 'Bill To PAN No' ,'' 'Ship To Line 1  ' ,'' 'Ship To Line 2' ,'' 'Ship To Line 3' ,'' 'Ship To Line 4' ,'' 'Ship To Line 5' ,'' 'Ship To Line 6' ,'' 'Ship To State' ,'' 'Ship To State Code' ,'' 'Ship To GSTIN/Unique ID' ,'' 'Ship To PAN No' ,'' 'Segment' ,'' 'Contact Person' ,'' 'Person Designation' ,'' 'Phone No(s)' ,'' 'Email-ID' ,'' 'Email CC' ,'' 'PT State' ,'' 'LWF State' ,'' 'PF Branch' ,'' 'ESI Branch','' 'Our GSTIN','' 'Branch ID'";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

            if (dt.Rows.Count > 0)
            {
                Gvclientlist.DataSource = dt;
                Gvclientlist.DataBind();

            }
            else
            {
                Gvclientlist.DataSource = null;
                Gvclientlist.DataBind();
            }
        }

        protected void lnkImportfromexcel_Click(object sender, EventArgs e)
        {
            gve.NewExport("SampleClientdetails.xlsx", this.Gvclientlist);
        }

        DataTable dt = new DataTable();
        protected void btnaddclint_Click(object sender, EventArgs e)
        {
            try
            {

                string filePath = Server.MapPath("~/ImportDocuments/") + Path.GetFileName(FileUploadClientDetails.PostedFile.FileName);
                FileUploadClientDetails.PostedFile.SaveAs(filePath);

                string extn = Path.GetExtension(FileUploadClientDetails.PostedFile.FileName);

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
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    #region     Begin Declare Variables as on [19-09-2013]
                    #region     Begin Code Client-id to  Contact Person
                    var ClientId = string.Empty;
                    var ClientName = string.Empty;
                    var ClientShortName = string.Empty;
                    var ClientSegment = string.Empty;
                    var ClientContactPerson = string.Empty;
                    #endregion  End Code Client-id to Contact Person

                    #region  Begin Code  Person-Designation To PIN-No
                    var ClientPersonDesgn = string.Empty;
                    var ClientPhonenumbers = string.Empty;
                    var ClientFax = string.Empty;
                    var ClientEmail = string.Empty;
                    var ClientAddrPin = string.Empty;
                    var EmailCC = string.Empty;

                    #endregion  End Code  Person-Designation To PIN-No

                    #region  Begin Code  Line-One To Line-Five
                    var ClientAddrHno = string.Empty;
                    var ClientAddrStreet = string.Empty;
                    var ClientAddrArea = string.Empty;
                    var ClientAddrCity = string.Empty;
                    var ClientAddrColony = string.Empty;
                    var Line7 = "";
                    var Line8 = "";

                    #endregion  End Code Line-One To Line-Five

                    #region Begin Code Line Six To PaySheet
                    var ClientAddrState = string.Empty;
                    var SubUnitStatus = string.Empty;
                    var MainUnitId = "0";
                    var MAinunitStatus = 0;
                    var Invoice = 0;
                    var Paysheet = 0;
                    var ClientDesc = string.Empty;
                    var CRPBillPrefix = 0;
                    var Location = "";
                    var SiteTo = "";
                    var WageAct = "0";
                    var FieldOfficer = "";
                    var GSTNoExemption = 0;
                    #endregion End Code Line Six To PaySheet



                    var Zone = "0";
                    int Category = 0;
                    var State = "0";
                    var StateCode = "0";
                    var GSTIN = "";
                    var OurGSTIN = "";

                    var ShiptoLine1 = "";
                    var ShiptoLine2 = "";
                    var ShiptoLine3 = "";
                    var ShiptoLine4 = "";
                    var ShiptoLine5 = "";
                    var ShiptoLine6 = "";
                    var ShipToState = "0";
                    var ShipToStateCode = "0";
                    var ShipToGSTIN = "";
                    var Locationid = "0";
                    var Fieldofficer = "0";
                    var Areamanager = "0";
                    var ClientType = 0;


                    #region   Begin Extra Varibles for This Event   As on [20-09-2013]
                    var IRecordStatus = 0;
                    #endregion End Extra Varibles for This Event   As on [20-09-2013]

                    #endregion  End Declare Variables as on [19-09-2013]

                    #region    Begin Code For Assign Values Into Declared Variables as on [19-09-2013]
                    #region    Begin Code Client-id to  Contact Person
                    ClientId = ds.Rows[i]["Client ID"].ToString().Trim();
                    ClientName = ds.Rows[i]["Client Name"].ToString().Trim();
                    ClientShortName = ds.Rows[i]["Short Name"].ToString().Trim();

                    ClientSegment = ds.Rows[i]["Segment"].ToString().Trim();



                    ClientContactPerson = ds.Rows[i]["Contact Person"].ToString().Trim();
                    #endregion  End Code Client-id to Contact Person

                    #region  Begin Code  Person-Designation To PIN-No
                    ClientPersonDesgn = ds.Rows[i]["Person Designation"].ToString().Trim();
                    ClientPhonenumbers = ds.Rows[i]["Phone No(s)"].ToString().Trim();
                    ClientFax = "";
                    ClientEmail = ds.Rows[i]["Email-ID"].ToString().Trim();
                    ClientAddrPin = "";
                    EmailCC = ds.Rows[i]["Email CC"].ToString().Trim();

                    #endregion  End Code  Person-Designation To PIN-No

                    #region  Begin Code  Line-One To Line-Five
                    ClientAddrHno = ds.Rows[i]["Bill To Line 1"].ToString().Trim();
                    ClientAddrStreet = ds.Rows[i]["Bill To Line 2"].ToString().Trim();
                    ClientAddrArea = ds.Rows[i]["Bill To Line 3"].ToString().Trim();
                    ClientAddrCity = ds.Rows[i]["Bill To Line 5"].ToString().Trim();
                    ClientAddrColony = ds.Rows[i]["Bill To Line 4"].ToString().Trim();

                    #endregion  End Code Line-One To Line-Five

                    #region Begin Code Line Six To PaySheet
                    ClientAddrState = ds.Rows[i]["Bill To Line 6"].ToString().Trim();



                    MAinunitStatus = 1;

                    Invoice = 1;

                    Paysheet = 1;

                    ClientDesc = "";
                    #endregion End Code Line Six To PaySheet





                    State = ds.Rows[i]["Bill To State"].ToString().Trim();



                    StateCode = ds.Rows[i]["Bill To State Code"].ToString().Trim();



                    GSTIN = ds.Rows[i]["Bill To GSTIN/Unique ID"].ToString().Trim();
                    OurGSTIN = ds.Rows[i]["Our GSTIN"].ToString().Trim();

                    string BuyersOrderNo = "";
                    BuyersOrderNo = "";
                    ClientType = 0;



                    var PTState = "0";


                    PTState = ds.Rows[i]["PT State"].ToString().Trim();


                    var LWFState = "0";


                    LWFState = ds.Rows[i]["LWF State"].ToString().Trim();



                    #endregion End Code Line Six To PaySheet




                    ShiptoLine1 = ds.Rows[i]["Ship To Line 1"].ToString().Trim();




                    ShiptoLine2 = ds.Rows[i]["Ship To Line 2"].ToString().Trim();



                    ShiptoLine3 = ds.Rows[i]["Ship To Line 3"].ToString().Trim();

                    ShiptoLine4 = ds.Rows[i]["Ship To Line 4"].ToString().Trim();

                    ShiptoLine5 = ds.Rows[i]["Ship To Line 5"].ToString().Trim();

                    ShiptoLine6 = ds.Rows[i]["Ship To Line 6"].ToString().Trim();

                    ShipToGSTIN = ds.Rows[i]["Ship To GSTIN/Unique ID"].ToString().Trim();

                    Fieldofficer = "0";

                    //Fieldofficer = ds.Rows[i]["Ship To State Code"].ToString().Trim();

                    Locationid = "";

                    Areamanager = "0";



                    ShipToState = ds.Rows[i]["Ship To State"].ToString().Trim();
                    ShipToStateCode = ds.Rows[i]["Ship To State Code"].ToString().Trim();
                    var Branch = "0";
                    Branch = ds.Rows[i]["Branch ID"].ToString().Trim();

                    var PFBranch = "0";
                    var ESIBranch = "0";

                    PFBranch = ds.Rows[i]["PF Branch"].ToString().Trim();

                    ESIBranch = ds.Rows[i]["ESI Branch"].ToString().Trim();

                    var BillToPanno = "0";
                    BillToPanno = ds.Rows[i]["Bill To PAN No"].ToString().Trim();

                    var SHIPToPanno = "0";
                    SHIPToPanno = ds.Rows[i]["Ship To PAN No"].ToString().Trim();

                    var Created_On = DateTime.Now;
                    var Created_By = UserID;
                    #region    Begin Code For Stored Procedure Parameters as on [20-09-2013]
                    Hashtable AddClientDetails = new Hashtable();
                    string AddClientDetailsPName = "ADDClientDetails";

                    #region     Begin Code Client-id to  Contact Person
                    AddClientDetails.Add("@ClientId", ClientId);
                    AddClientDetails.Add("@ClientName", ClientName);
                    AddClientDetails.Add("@ClientShortName", ClientShortName);
                    AddClientDetails.Add("@UnitCode", "");
                    AddClientDetails.Add("@ClientSegment", ClientSegment);
                    AddClientDetails.Add("@ClientContactPerson", ClientContactPerson);
                    #endregion  End Code Client-id to Contact Person

                    #region  Begin Code  Person-Designation To PIN-No

                    AddClientDetails.Add("@ClientPersonDesgn", ClientPersonDesgn);
                    AddClientDetails.Add("@ClientPhonenumbers", ClientPhonenumbers);
                    AddClientDetails.Add("@ClientFax", ClientFax);
                    AddClientDetails.Add("@ClientEmail", ClientEmail);
                    AddClientDetails.Add("@ClientAddrPin", ClientAddrPin);
                    AddClientDetails.Add("@EmailCC", EmailCC);
                    AddClientDetails.Add("@ClientType", ClientType);

                    #endregion  End Code  Person-Designation To PIN-No

                    #region  Begin Code  Line-One To Line-Five

                    AddClientDetails.Add("@ClientAddrHno", ClientAddrHno);
                    AddClientDetails.Add("@ClientAddrStreet", ClientAddrStreet);
                    AddClientDetails.Add("@ClientAddrArea", ClientAddrArea);
                    AddClientDetails.Add("@ClientAddrCity", ClientAddrCity);
                    AddClientDetails.Add("@ClientAddrColony", ClientAddrColony);
                    AddClientDetails.Add("@Line7", Line7);
                    AddClientDetails.Add("@Line8", Line8);

                    #endregion  End Code Line-One To Line-Five

                    #region Begin Code Line Six To PaySheet

                    AddClientDetails.Add("@ClientAddrState", ClientAddrState);
                    AddClientDetails.Add("@SubUnitStatus", SubUnitStatus);
                    AddClientDetails.Add("@MainUnitId", MainUnitId);
                    AddClientDetails.Add("@MAinunitStatus", MAinunitStatus);
                    AddClientDetails.Add("@Invoice", Invoice);
                    AddClientDetails.Add("@Paysheet", Paysheet);
                    AddClientDetails.Add("@ClientDesc", ClientDesc);
                    AddClientDetails.Add("@ClientPrefix", CmpIDPrefix);

                    #endregion End Code Line Six To PaySheet


                    AddClientDetails.Add("@Zone", Zone);
                    AddClientDetails.Add("@Category", Category);
                    AddClientDetails.Add("@state", State);
                    AddClientDetails.Add("@StateCode", StateCode);
                    AddClientDetails.Add("@GSTIN", GSTIN);
                    AddClientDetails.Add("@OurGSTIN", OurGSTIN);
                    AddClientDetails.Add("@ShiptoLine1", ShiptoLine1);
                    AddClientDetails.Add("@ShiptoLine2", ShiptoLine2);
                    AddClientDetails.Add("@ShiptoLine3", ShiptoLine3);
                    AddClientDetails.Add("@ShiptoLine4", ShiptoLine4);
                    AddClientDetails.Add("@ShiptoLine5", ShiptoLine5);
                    AddClientDetails.Add("@ShiptoLine6", ShiptoLine6);
                    AddClientDetails.Add("@ShipToState", ShipToState);
                    AddClientDetails.Add("@ShipToStateCode", ShipToStateCode);
                    AddClientDetails.Add("@ShipToGSTIN", ShipToGSTIN);
                    AddClientDetails.Add("@PTState", PTState);
                    AddClientDetails.Add("@LWFState", LWFState);
                    AddClientDetails.Add("@BuyersOrderNo", BuyersOrderNo);
                    AddClientDetails.Add("@Locationid", Locationid);
                    AddClientDetails.Add("@Fieldofficer", Fieldofficer);
                    AddClientDetails.Add("@Areamanager", Areamanager);
                    AddClientDetails.Add("@Created_By", Created_By);
                    AddClientDetails.Add("@Created_On", Created_On);
                    AddClientDetails.Add("@BranchID", Branch);
                    AddClientDetails.Add("@PFBranch", PFBranch);
                    AddClientDetails.Add("@ESIBranch", ESIBranch);
                    AddClientDetails.Add("@BillToPanno", BillToPanno);
                    AddClientDetails.Add("@SHIPToPanno", SHIPToPanno);

                    AddClientDetails.Add("@BillToLegalName", "");
                    AddClientDetails.Add("@BillToAddr1", "");
                    AddClientDetails.Add("@BillToAddr2", "");
                    AddClientDetails.Add("@BillToLocation", "");
                    AddClientDetails.Add("@BillToPIN", "");
                    AddClientDetails.Add("@BillToPOS", "");
                    AddClientDetails.Add("@ShipToLegalName", "");
                    AddClientDetails.Add("@ShipToAddr1", "");
                    AddClientDetails.Add("@ShipToAddr2", "");
                    AddClientDetails.Add("@ShipToLocation", "");
                    AddClientDetails.Add("@ShipToPIN", "");
                    AddClientDetails.Add("@SupplyType", "");

                    #endregion End Code For Stored Procedure Parameters as on [20-09-2013]

                    #region     Begin Code For Calling Stored Procedure as on [20-09-2013]
                    IRecordStatus = config.ExecuteNonQueryParamsAsync(AddClientDetailsPName, AddClientDetails).Result;
                    #endregion   End   Code For Calling Stored Procedure as on [20-09-2013]

                    #region     Begin Code For Status/Resulted Message of the Inserted Record as on [20-09-2013]

                    if (IRecordStatus > 0)
                    {

                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Client Details added Successfuly');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('Client Details added UnSuccessfuly');", true);
                    }
                    #endregion  End Code For Status/Resulted Message of the Inserted Record as on [20-09-2013]
                }
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
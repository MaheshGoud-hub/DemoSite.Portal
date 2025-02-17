using System;
using System.Collections;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Web.UI.WebControls;
using KLTS.Data;
using System.Globalization;
using DemoSite.Portal.DAL;
using AjaxControlToolkit;

namespace DemoSite.Portal
{
    public partial class AddContract : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        //DataTable dt;
        DropDownList bind_dropdownlist;
        DropDownList bind_dropdownlistsw;
        DropDownList bind_dropdownlistswc;
        DropDownList bind_dropdownlistHSN;

        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";
        string Emp_Id = "";
        string Usernamev = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            int i = 0;
            try
            {

                GetWebConfigdata();
                Emp_Id = Session["Emp_Id"].ToString();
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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("c1");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }
                   
                    LoadEsibranches();
                    LoadPFbranches();
                    FillddlTakedata();
                    LoadLumpsumHSNos();

                    if (Request.QueryString["clientid"] != null || Request.QueryString["ContractID"] != null)
                    {

                        string username = Request.QueryString["clientid"].ToString();
                        txtClientID.Text = username;
                        ddlclientid_OnSelectedIndexChanged(sender, e);
                        string ContractID = Request.QueryString["ContractID"].ToString();
                        ddlContractids.SelectedValue = ContractID;
                        ddlContractids_OnSelectedIndexChanged(sender, e);


                    }
                    else
                    {
                        SetInitialRowForInvoice();

                    }

                    BindCustomFieldsRowData(txtClientID.Text, ddlContractids.SelectedValue);


                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }
        }

        public void LoadLumpsumHSNos()
        {
            DataTable DtHSNNumber = GlobalData.Instance.LoadHSNNumbers();

            if (DtHSNNumber.Rows.Count > 0)
            {
                ddlLumpsumHSNNo.DataTextField = "Id";
                ddlLumpsumHSNNo.DataValueField = "HSNNo";
                ddlLumpsumHSNNo.DataSource = DtHSNNumber;
                ddlLumpsumHSNNo.DataBind();
            }

            ddlLumpsumHSNNo.Items.Insert(0, new ListItem("Select", "0"));
        }


        //Code By Komali Kakarla [05/09/2021]
        #region Custom Fields Special Wage Grid
        protected void Page_Init(object sender, EventArgs e)
        {
            CustomFieldsGrid();
        }


        protected void CustomFieldsGrid()
        {
            GVCustomFields.Columns.Clear();
            GVCustomFields.DataSource = null;
            GVCustomFields.DataBind();

            DataTable CustomFields = LoadCustomFields();
            DataTable dt = null;
            if (ViewState["CustomFieldData"] != null)
            {
                dt = (DataTable)ViewState["CustomFieldData"];
            }

            TemplateField Sno = new TemplateField();
            Sno.HeaderText = "Sno";
            GVCustomFields.Columns.Add(Sno);

            for (var i = 0; i < CustomFields.Rows.Count; i++)
            {
                TemplateField tf = new TemplateField();
                tf.HeaderText = CustomFields.Rows[i]["FieldName"].ToString();
                GVCustomFields.Columns.Add(tf);
            }

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {

                    GVCustomFields.DataSource = dt;
                    GVCustomFields.DataBind();
                }
                else
                {
                    GVCustomFields.DataSource = CustomFields;
                    GVCustomFields.DataBind();
                }
            }
            else
            {
                GVCustomFields.DataSource = CustomFields;
                GVCustomFields.DataBind();
            }
        }


        int CustomGridRowID = 0;
        protected void GVCustomFields_RowDataBound(object sender, GridViewRowEventArgs e)
        
        {
            try
            {
                string ClientId = "";
                string ContractId = "";

                ClientId = txtClientID.Text;
                ContractId = ddlContractids.SelectedValue;

                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label SNo = new Label();
                    SNo.ID = "lblSno";
                    SNo.Text = (e.Row.RowIndex + 1).ToString();
                    SNo.Attributes.Add("runat", "server");
                    e.Row.Cells[0].Controls.Add(SNo);

                    for (int i = 1; i < e.Row.Cells.Count; i++)
                    {
                        string columnheading = GVCustomFields.HeaderRow.Cells[i].Text;
                        TableCell cell;
                        string ProcedureName = "USP_GetCustomFields";
                        Hashtable Htclientids = new Hashtable();
                        Htclientids.Add("@tableName", "ContractDetailsSW");
                        Htclientids.Add("@FieldName", columnheading);
                        System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

                        for (var field = 0; field < DT.Rows.Count; field++)
                        {
                            DataTable CustomFieldData = null;
                            if (ClientId != "" && ContractId != "")
                            {
                                //CustomFieldData = GetCustomFieldData(ClientId, ContractId, columnheading);
                                CustomFieldData = (DataTable)ViewState["CustomFieldData"];
                            }

                            var FieldName = DT.Rows[field]["FieldName"].ToString();
                            var FieldType = DT.Rows[field]["FieldType"].ToString();
                            var FieldID = DT.Rows[field]["FieldID"].ToString();
                            var DropDownType = DT.Rows[field]["DropDownType"].ToString();

                            var FieldValue = "";
                            if (CustomFieldData != null)
                            {
                                if (CustomFieldData.Rows.Count > 0)
                                {
                                    //FieldValue = CustomFieldData.Rows[CustomGridRowID - 1]["FieldValue"].ToString();
                                    FieldValue = CustomFieldData.Rows[e.Row.RowIndex][columnheading].ToString();
                                }
                            }


                            if (FieldType == "TextBox")
                            {
                                TextBox txtFieldName = new TextBox();
                                txtFieldName.ID = "txt" + FieldName.Replace(" ", string.Empty);
                                if (FieldValue != "")
                                {
                                    txtFieldName.Text = FieldValue;
                                }
                                else
                                {
                                    txtFieldName.Text = "";
                                }
                                txtFieldName.Attributes.Add("runat", "server");
                                e.Row.Cells[i].Controls.Add(txtFieldName);
                                txtFieldName.Width = Unit.Pixel(40);
                                txtFieldName.CssClass = "form-control";

                                HiddenField hf = new HiddenField();
                                hf.ID = "hf" + FieldName.Replace(" ", string.Empty);
                                hf.Value = FieldID;
                                e.Row.Cells[i].Controls.Add(hf);
                            }
                            if (FieldType == "DropDown")
                            {
                                DropDownList ddlFieldName = new DropDownList();
                                //DropDownList ddlFieldName = new DropDownList();
                                ddlFieldName.ID = "ddl" + FieldName.Replace(" ", string.Empty);
                                //ddlFieldName.Text = "";
                                ddlFieldName.Attributes.Add("runat", "server");
                                e.Row.Cells[i].Width = Unit.Pixel(500);
                                e.Row.Cells[i].Controls.Add(ddlFieldName);
                                ddlFieldName.CssClass = "form-control";
                                if (FieldName.Replace(" ", string.Empty) == "Designation")
                                {
                                    ddlFieldName.Width = Unit.Pixel(210);
                                }
                                else
                                {
                                    ddlFieldName.Width = Unit.Pixel(80);
                                }


                                HiddenField hf = new HiddenField();
                                hf.ID = "hf" + FieldName.Replace(" ", string.Empty);
                                hf.Value = FieldID;
                                e.Row.Cells[i].Controls.Add(hf);

                                DataTable DropDownlist = LoadCustomFieldDropDowns(FieldID, DropDownType);
                                if (DropDownlist.Rows.Count > 0)
                                {
                                    ddlFieldName.DataValueField = "DropDown_Id";
                                    ddlFieldName.DataTextField = "DropDown_Value";
                                    ddlFieldName.DataSource = DropDownlist;
                                    ddlFieldName.DataBind();
                                    if (FieldValue != "")
                                    {
                                        ddlFieldName.SelectedValue = FieldValue;
                                    }
                                }
                            }
                            if (FieldType == "CheckBox")
                            {
                                CheckBox chck = new CheckBox();
                                chck.ID = "chk" + FieldName.Replace(" ", string.Empty);
                                //ddlFieldName.Text = "";
                                chck.Attributes.Add("runat", "server");
                                e.Row.Cells[i].Controls.Add(chck);
                                chck.Width = Unit.Pixel(30);

                                if (FieldValue != "")
                                {
                                    if(FieldValue == "0")
                                    {
                                        FieldValue = "False";

                                    }

                                    chck.Checked = bool.Parse(FieldValue);
                                }

                                HiddenField hf = new HiddenField();
                                hf.ID = "hf" + FieldName.Replace(" ", string.Empty);
                                hf.Value = FieldID;
                                e.Row.Cells[i].Controls.Add(hf);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void BindCustomFieldsRowData(string clientid, string contractid)
        {
            DataTable BindData = new DataTable();
            DataTable FieldData = new DataTable();

            DataTable CustomFieldsDt = LoadCustomFields();

            for (int i = 0; i < CustomFieldsDt.Rows.Count; i++)
            {
                BindData.Columns.Add(CustomFieldsDt.Rows[i]["FieldName"].ToString());
            }


            string ClientID = clientid;
            string ContractId = contractid;
            string ProcedureName = "USP_CustomFields_DataRow";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@tableName", "ContractDetailsSW");
            Htclientids.Add("@clientID", ClientID);
            Htclientids.Add("@ContractID", ContractId);
            FieldData = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

            ViewState["CustomFieldData"] = FieldData;

            GVCustomFields.DataSource = FieldData;
            GVCustomFields.DataBind();


        }

        protected DataTable LoadCustomFieldDropDowns(string FieldID, string DropDownType)
        {
            string ProcedureName = "USP_GetCustomField_DropDown";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@FieldId", FieldID);
            Htclientids.Add("@DropDownType", DropDownType);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            return DT;
        }

        protected DataTable LoadCustomFields()
        {
            string ProcedureName = "USP_GetCustomFields";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@tableName", "ContractDetailsSW");
            Htclientids.Add("@FieldName", DBNull.Value.ToString());
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            return DT;
        }

        protected DataTable GetCustomFieldData(string ClientID, string ContractID, string FieldName)
        {
            string ProcedureName = "USP_GetCustomFieldsData";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@tableName", "ContractDetailsSW");
            Htclientids.Add("@FieldName", FieldName);
            Htclientids.Add("@clientID", ClientID);
            Htclientids.Add("@ContractID", ContractID);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            return DT;
        }

        protected void SaveSpecialWageGriData()
        {
            try
            {
                var Cdt = GVCustomFields.DataSource as DataTable;

                if (ViewState["CustomFieldData"] != null)
                {
                    Cdt = (DataTable)ViewState["CustomFieldData"];
                }

                DataTable CustomFieldsDataDT = new DataTable();
                CustomFieldsDataDT.Columns.Add("FieldID");
                CustomFieldsDataDT.Columns.Add("FieldValue");
                CustomFieldsDataDT.Columns.Add("Designation");
                CustomFieldsDataDT.Columns.Add("RowID");

                var designation = "";
                int RowID = 0;
                foreach (GridViewRow row in GVCustomFields.Rows)
                {
                    for (int i = 0; i < GVCustomFields.Columns.Count; i++)
                    {
                        string columnheading = GVCustomFields.Columns[i].HeaderText;
                        string ProcedureName = "USP_GetCustomFields";
                        Hashtable Htclientids = new Hashtable();
                        Htclientids.Add("@tableName", "ContractDetailsSW");
                        Htclientids.Add("@FieldName", columnheading);
                        System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

                        for (var field = 0; field < DT.Rows.Count; field++)
                        {
                            var FieldName = DT.Rows[field]["FieldName"].ToString();
                            var FieldType = DT.Rows[field]["FieldType"].ToString();
                            var FieldID = DT.Rows[field]["FieldID"].ToString();

                            string SnoID = "lblSno";
                            Label lblSno = (Label)row.FindControl(SnoID);
                            var Sno = lblSno.Text;

                            if (FieldType == "TextBox")
                            {
                                string ID = "txt" + FieldName.Replace(" ", string.Empty);
                                TextBox tb = (TextBox)row.FindControl(ID);
                                var tbValue = tb.Text.Trim();

                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                DataRow dr = CustomFieldsDataDT.NewRow();
                                dr["FieldID"] = hfValue;
                                dr["FieldValue"] = !string.IsNullOrEmpty(tbValue) ? tbValue : DBNull.Value.ToString();
                                dr["Designation"] = designation;
                                dr["RowID"] = Sno;
                                if (designation != "0")
                                {
                                    CustomFieldsDataDT.Rows.Add(dr);
                                }

                            }
                            if (FieldType == "DropDown")
                            {

                                string ID = "ddl" + FieldName.Replace(" ", string.Empty);
                                DropDownList ddl = (DropDownList)row.FindControl(ID);
                                var ddlValue = ddl.SelectedValue;

                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                if (FieldName == "Designation")
                                {
                                    designation = ddlValue;
                                }
                                DataRow dr = CustomFieldsDataDT.NewRow();
                                dr["FieldID"] = hfValue;
                                dr["FieldValue"] = !string.IsNullOrEmpty(ddlValue) ? ddlValue : DBNull.Value.ToString();
                                dr["Designation"] = designation;
                                dr["RowID"] = Sno;
                                if (designation != "0")
                                {
                                    CustomFieldsDataDT.Rows.Add(dr);
                                }
                            }

                            if (FieldType == "CheckBox")
                            {
                                string ID = "chk" + FieldName.Replace(" ", string.Empty);
                                CheckBox tb = (CheckBox)row.FindControl(ID);
                                var tbValue = false;
                                if (tb.Checked)
                                {
                                    tbValue = true;
                                }


                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                DataRow dr = CustomFieldsDataDT.NewRow();
                                dr["FieldID"] = hfValue;
                                dr["FieldValue"] = tbValue;
                                dr["Designation"] = designation;
                                dr["RowID"] = Sno;
                                if (designation != "0")
                                {
                                    CustomFieldsDataDT.Rows.Add(dr);
                                }

                            }


                        }
                    }
                    RowID++;
                }

                if (CustomFieldsDataDT.Rows.Count > 0)
                {
                    string SPName = "USP_InsertCustomField_Data";
                    string ClientId = txtClientID.Text;
                    string ContractId = txtcontractid.Text;
                    Hashtable HtAddcustomFields = new Hashtable();
                    HtAddcustomFields.Add("@CustomFieldData", CustomFieldsDataDT);
                    HtAddcustomFields.Add("@ContractID", ContractId);
                    HtAddcustomFields.Add("@ClientID", ClientId);
                    HtAddcustomFields.Add("@CreatedBy", "1");
                    var IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
                    if (IRecordStatus > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "alert",
                        "alert('Contract details saved sucessfully');",
                        true);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAddNewRow_Click(object sender, EventArgs e)
        {
            DataTable Dt = SetCustomPreviousData();
            var NoOfRows = Convert.ToInt16(txtnoofrowssw.Text);
            if (NoOfRows >= 1)
            {
                for (var i = 1; i <= NoOfRows; i++)
                {
                    DataRow drCurrentRow = null;
                    drCurrentRow = Dt.NewRow();
                    Dt.Rows.Add(drCurrentRow);
                }
            }

            ViewState["CustomFieldData"] = Dt;
            CustomGridRowID = 0;
            //CustomFieldsGrid();
            GVCustomFields.DataSource = Dt;
            GVCustomFields.DataBind();
        }

        protected DataTable SetCustomPreviousData()
        {
            DataTable dt = null;
            if (ViewState["CustomFieldData"] != null)
            {
                dt = (DataTable)ViewState["CustomFieldData"];
            }
            else
            {
                dt = GVCustomFields.DataSource as DataTable;
            }
            DataTable dtCustomers = new DataTable("Customers");

            //Add columns to DataTable.
            foreach (TableCell cell in GVCustomFields.HeaderRow.Cells)
            {
                dtCustomers.Columns.Add(cell.Text);
            }
            int RowIndex = 0;
            for (var j = 0; j < dt.Rows.Count; j++)
            {
                dtCustomers.Rows.Add();
                for (int i = 0; i < GVCustomFields.Columns.Count; i++)
                {
                    string columnheading = GVCustomFields.Columns[RowIndex].HeaderText;
                    string ProcedureName = "USP_GetCustomFields";
                    Hashtable Htclientids = new Hashtable();
                    Htclientids.Add("@tableName", "ContractDetailsSW");
                    Htclientids.Add("@FieldName", columnheading);
                    System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
                    for (var field = 0; field < DT.Rows.Count; field++)
                    {
                        var FieldName = DT.Rows[field]["FieldName"].ToString();
                        var FieldType = DT.Rows[field]["FieldType"].ToString();
                        var FieldID = DT.Rows[field]["FieldID"].ToString();

                        if (FieldType == "TextBox")
                        {
                            string ID = "txt" + FieldName.Replace(" ", string.Empty);
                            TextBox tb = (TextBox)GVCustomFields.Rows[RowIndex].FindControl(ID);
                            var tbValue = tb.Text.Trim();
                            // dtCustomers.Rows[RowIndex][i] = tbValue;
                        }
                        if (FieldType == "DropDown")
                        {
                            string ID = "ddl" + FieldName.Replace(" ", string.Empty);
                            DropDownList ddl = (DropDownList)GVCustomFields.Rows[RowIndex].FindControl(ID);
                            var ddlValue = ddl.SelectedValue;
                            //dtCustomers.Rows[RowIndex][i] = ddlValue;
                        }
                    }
                }
                RowIndex++;
            }

            //return dtCustomers;
            return dt;
        }

        #endregion Custom Fields Special Wage Grid

        private void SetInitialRowForInvoice()
        {
            string SPName = "GetContractDetailForInvoice";
            Hashtable ht = new Hashtable();
            ht.Add("@clientid", txtClientID.Text);
            ht.Add("@contractid", ddlContractids.SelectedValue);
            DataTable dtcount = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;
            if (dtcount.Rows.Count > 0)
            {

                gvdesignation.DataSource = dtcount;
                gvdesignation.DataBind();

                displaydataForInvoice();

                ViewState["InvoiceTable"] = dtcount;


            }

            else
            {
                DataTable dt = new DataTable();
                DataRow dr = null;
                dt.Columns.Add(new DataColumn("Sno", typeof(int)));
                dt.Columns.Add(new DataColumn("Designations", typeof(string)));
                dt.Columns.Add(new DataColumn("type", typeof(float)));
                //dt.Columns.Add(new DataColumn("GroupBy", typeof(float)));
                dt.Columns.Add(new DataColumn("DutyHrs", typeof(float)));
                dt.Columns.Add(new DataColumn("Quantity", typeof(float)));
                dt.Columns.Add(new DataColumn("Amount", typeof(float)));
                dt.Columns.Add(new DataColumn("PayType", typeof(float)));
                dt.Columns.Add(new DataColumn("Noofdays", typeof(float)));
                dt.Columns.Add(new DataColumn("Summary", typeof(string)));
                // dt.Columns.Add(new DataColumn("Id", typeof(string)));
                dt.Columns.Add(new DataColumn("HSNNumber", typeof(string)));
                dt.Columns.Add(new DataColumn("cdCGST", typeof(int)));
                dt.Columns.Add(new DataColumn("cdSGST", typeof(float)));
                dt.Columns.Add(new DataColumn("cdIGST", typeof(float)));
                dt.Columns.Add(new DataColumn("cdPF", typeof(float)));
                dt.Columns.Add(new DataColumn("cdESI", typeof(float)));
                dt.Columns.Add(new DataColumn("cdSC", typeof(float)));
                dt.Columns.Add(new DataColumn("ServicechargePer", typeof(float)));
                dt.Columns.Add(new DataColumn("CS", typeof(float)));
                dt.Columns.Add(new DataColumn("cdSCOnPFESI", typeof(float)));
                dt.Columns.Add(new DataColumn("otrate", typeof(float)));
                dt.Columns.Add(new DataColumn("Nots", typeof(float)));
                dt.Columns.Add(new DataColumn("rcapplicable", typeof(int)));
                dt.Columns.Add(new DataColumn("Basic", typeof(float)));
                dt.Columns.Add(new DataColumn("DA", typeof(float)));
                dt.Columns.Add(new DataColumn("HRA", typeof(float)));
                dt.Columns.Add(new DataColumn("Conveyance", typeof(float)));
                dt.Columns.Add(new DataColumn("CCA", typeof(float)));
                dt.Columns.Add(new DataColumn("LeaveAmount", typeof(float)));
                dt.Columns.Add(new DataColumn("Gratuity", typeof(float)));
                dt.Columns.Add(new DataColumn("Bonus", typeof(float)));
                dt.Columns.Add(new DataColumn("AttBonus", typeof(float)));
                dt.Columns.Add(new DataColumn("WashAllowance", typeof(float)));
                dt.Columns.Add(new DataColumn("OtherAllowance", typeof(float)));
                dt.Columns.Add(new DataColumn("NFhs", typeof(float)));
                dt.Columns.Add(new DataColumn("RC", typeof(float)));
                //dt.Columns.Add(new DataColumn("LWF", typeof(float)));

                for (int i = 1; i < 6; i++)
                {

                    dr = dt.NewRow();
                    dr["Sno"] = 1;
                    dr["Designations"] = string.Empty;
                    dr["type"] = 0;
                    //dr["GroupBy"] = 0;
                    dr["DutyHrs"] = 0;
                    dr["Quantity"] = 0;
                    dr["Amount"] = 0;
                    dr["PayType"] = 0;
                    dr["Noofdays"] = 0;
                    dr["Summary"] = string.Empty;
                    //dr["Id"] = string.Empty;
                    dr["HSNNumber"] = string.Empty;
                    dr["cdCGST"] = 0;
                    dr["cdSGST"] = 0;
                    dr["cdIGST"] = 0;
                    dr["cdPF"] = 0;
                    dr["cdESI"] = 0;
                    dr["cdSC"] = 0;
                    dr["ServicechargePer"] = 0;
                    dr["CS"] = 0;
                    dr["cdSCOnPFESI"] = 0;
                    dr["otrate"] = 0;
                    dr["Nots"] = 0;
                    dr["rcapplicable"] = 0;
                    // dr["LWF"] = 0;
                    dr["Basic"] = 0;
                    dr["DA"] = 0;
                    dr["HRA"] = 0;
                    dr["Conveyance"] = 0;
                    dr["CCA"] = 0;
                    dr["LeaveAmount"] = 0;
                    dr["Gratuity"] = 0;
                    dr["Bonus"] = 0;
                    dr["AttBonus"] = 0;
                    dr["WashAllowance"] = 0;
                    dr["OtherAllowance"] = 0;
                    dr["NFhs"] = 0;
                    dr["RC"] = 0;

                    dt.Rows.Add(dr);

                }


                gvdesignation.DataSource = dt;
                gvdesignation.DataBind();

                displaydataForInvoice();


                //Store the DataTable in ViewState
                ViewState["InvoiceTable"] = dt;
            }

        }

        private void displaydataForInvoice()
        {

            DataTable DtDesignation = GlobalData.Instance.LoadDesigns();

            DataTable DtHSNNumber = GlobalData.Instance.LoadHSNNumbers();



            foreach (GridViewRow grdRow in gvdesignation.Rows)
            {
                bind_dropdownlist = (DropDownList)(gvdesignation.Rows[grdRow.RowIndex].Cells[1].FindControl("DdlDesign"));
                bind_dropdownlist.Items.Clear();

                if (DtDesignation.Rows.Count > 0)
                {
                    bind_dropdownlist.DataValueField = "Designid";
                    bind_dropdownlist.DataTextField = "Design";
                    bind_dropdownlist.DataSource = DtDesignation;
                    bind_dropdownlist.DataBind();

                }
                bind_dropdownlist.Items.Insert(0, "--Select--");
                bind_dropdownlist.SelectedIndex = 0;

                bind_dropdownlistHSN = (DropDownList)(gvdesignation.Rows[grdRow.RowIndex].Cells[9].FindControl("ddlHSNNumber"));

                if (DtHSNNumber.Rows.Count > 0)
                {
                    bind_dropdownlistHSN.DataValueField = "Id";
                    bind_dropdownlistHSN.DataTextField = "HSNNo";
                    bind_dropdownlistHSN.DataSource = DtHSNNumber;
                    bind_dropdownlistHSN.DataBind();

                }
            }

        }

        public void addInvoicedetails(string Clientid, string Contractid)
        {

            try
            {

                int clientdesigncount = 0;
                for (int i = 0; i < gvdesignation.Rows.Count; i++)
                {
                    #region for variables declaration
                    string SNo = "1";
                    string Cddldesignationsw = "";
                    string Cddltype = "";
                    string CDutyhrs = "0";
                    string CddlGroupBy = "";
                    string CQty = "0";
                    string CPayRate = "0";
                    string CddlDutytype = "";
                    string NoOfDaysForWages = "0";
                    string CSummary = "";
                    string CddlHSNNumber = "";
                    string CCGST = "0";
                    string CSGST = "0";
                    string CIGST = "0";
                    string NoOfOts = "0";
                    string CRCAppl = "0";
                    string Cbasicsw = "0";
                    string Cdasw = "0";
                    string Chrasw = "0";
                    string CConveyancesw = "0";
                    string Ccasw = "0";
                    string LeaveAmountsw = "0";
                    string Bonussw = "0";
                    string Gratutysw = "0";
                    string AttBonussw = "0";
                    string Cwashallowancesw = "0";
                    string Cawsw = "0";
                    string Nfhssw = "0";
                    string RC = "0";
                    string CS = "0";
                    string CSpersw = "0";
                    string OTRATE = "0";
                    string cdPF = "0";
                    string cdESI = "0";
                    string cdSC = "0";
                    string cdSCOnPFESI = "0";
                    string cdBonus = "0";
                    string PFRate = "0";
                    string ESIRate = "0";
                    string LWF = "0";
                    string CdRCOnSC = "0";
                    string CId = "";
                    #endregion for variables declaration

                    TextBox lblCSlno = gvdesignation.Rows[i].FindControl("lblCSlno") as TextBox;
                    DropDownList DdlDesign = gvdesignation.Rows[i].Cells[0].FindControl("DdlDesign") as DropDownList;
                    DropDownList ddlType = gvdesignation.Rows[i].Cells[1].FindControl("ddlType") as DropDownList;
                    // DropDownList ddlGroupBy = gvdesignation.Rows[i].Cells[2].FindControl("ddlGroupBy") as DropDownList;
                    TextBox txtdutyhrs = gvdesignation.Rows[i].Cells[2].FindControl("txtdutyhrs") as TextBox;
                    TextBox txtquantity = gvdesignation.Rows[i].Cells[3].FindControl("txtquantity") as TextBox;
                    TextBox txtPayRate = gvdesignation.Rows[i].Cells[4].FindControl("txtPayRate") as TextBox;
                    DropDownList ddldutytype = gvdesignation.Rows[i].Cells[5].FindControl("ddldutytype") as DropDownList;
                    DropDownList ddlNoOfDaysBilling = gvdesignation.Rows[i].Cells[6].FindControl("ddlNoOfDaysBilling") as DropDownList;
                    TextBox txtsummary = gvdesignation.Rows[i].Cells[7].FindControl("txtsummary") as TextBox;
                    //TextBox txtId = gvdesignation.Rows[i].Cells[9].FindControl("txtId") as TextBox;
                    DropDownList ddlHSNNumber = gvdesignation.Rows[i].Cells[8].FindControl("ddlHSNNumber") as DropDownList;
                    CheckBox chkcdCGST = gvdesignation.Rows[i].Cells[9].FindControl("chkcdCGST") as CheckBox;
                    CheckBox chkcdSGST = gvdesignation.Rows[i].Cells[10].FindControl("chkcdSGST") as CheckBox;
                    CheckBox chkcdIGST = gvdesignation.Rows[i].Cells[11].FindControl("chkcdIGST") as CheckBox;

                    CheckBox chkcdPF = gvdesignation.Rows[i].Cells[12].FindControl("chkcdPF") as CheckBox;
                    CheckBox chkcdESI = gvdesignation.Rows[i].Cells[13].FindControl("chkcdESI") as CheckBox;
                    CheckBox chkcdSC = gvdesignation.Rows[i].Cells[14].FindControl("chkcdSC") as CheckBox;
                    TextBox TxtScPer = gvdesignation.Rows[i].Cells[15].FindControl("TxtScPer") as TextBox;
                    TextBox TxtCs = gvdesignation.Rows[i].Cells[16].FindControl("TxtCs") as TextBox;
                    CheckBox chkcdSCOnPFESI = gvdesignation.Rows[i].Cells[17].FindControl("chkcdSCOnPFESI") as CheckBox;
                    TextBox TxtOTRate = gvdesignation.Rows[i].Cells[18].FindControl("TxtOTRate") as TextBox;
                    DropDownList ddlNoOfOtsPaysheet = gvdesignation.Rows[i].Cells[19].FindControl("ddlNoOfOtsPaysheet") as DropDownList;
                    CheckBox ChkRCApplicable = gvdesignation.Rows[i].Cells[20].FindControl("ChkRCApplicable") as CheckBox;
                    TextBox TxtBasic = gvdesignation.Rows[i].Cells[21].FindControl("TxtBasic") as TextBox;
                    TextBox txtda = gvdesignation.Rows[i].Cells[22].FindControl("txtda") as TextBox;
                    TextBox txthra = gvdesignation.Rows[i].Cells[23].FindControl("txthra") as TextBox;
                    TextBox txtConveyance = gvdesignation.Rows[i].Cells[24].FindControl("txtConveyance") as TextBox;
                    TextBox txtcca = gvdesignation.Rows[i].Cells[25].FindControl("txtcca") as TextBox;
                    TextBox txtleaveamount = gvdesignation.Rows[i].Cells[26].FindControl("txtleaveamount") as TextBox;
                    TextBox txtgratuty = gvdesignation.Rows[i].Cells[27].FindControl("txtgratuty") as TextBox;
                    TextBox txtbonus = gvdesignation.Rows[i].Cells[28].FindControl("txtbonus") as TextBox;
                    TextBox txtattbonus = gvdesignation.Rows[i].Cells[29].FindControl("txtattbonus") as TextBox;
                    TextBox txtwa = gvdesignation.Rows[i].Cells[30].FindControl("txtwa") as TextBox;
                    TextBox txtoa = gvdesignation.Rows[i].Cells[31].FindControl("txtoa") as TextBox;
                    TextBox txtNfhs1 = gvdesignation.Rows[i].Cells[32].FindControl("txtNfhs") as TextBox;
                    TextBox Txtrc = gvdesignation.Rows[i].Cells[33].FindControl("Txtrc") as TextBox;

                    //CheckBox chkcdBonus = gvdesignation.Rows[i].Cells[16].FindControl("chkcdBonus") as CheckBox;
                    //TextBox txtpfrate = gvdesignation.Rows[i].Cells[21].FindControl("txtpfrate") as TextBox;
                    //TextBox txtesirate = gvdesignation.Rows[i].Cells[22].FindControl("txtesirate") as TextBox;
                    //CheckBox ChkRCOnSC = gvdesignation.Rows[i].Cells[24].FindControl("ChkRCOnSC") as CheckBox;
                    //TextBox Txtlwf = gvdesignation.Rows[i].Cells[25].FindControl("Txtlwf") as TextBox;


                    #region for variables initialisation

                    SNo = lblCSlno.Text;
                    Cddldesignationsw = DdlDesign.SelectedValue;
                    Cddltype = ddlType.SelectedValue;

                    if (ddlNoOfDaysBilling.SelectedIndex == 0)
                    {
                        NoOfDaysForWages = "0";
                    }
                    if (ddlNoOfDaysBilling.SelectedIndex == 1)
                    {
                        NoOfDaysForWages = "1";
                    }
                    if (ddlNoOfDaysBilling.SelectedIndex == 2)
                    {
                        NoOfDaysForWages = "2";
                    }
                    if (ddlNoOfDaysBilling.SelectedIndex == 3)
                    {
                        NoOfDaysForWages = "3";
                    }
                    if (ddlNoOfDaysBilling.SelectedIndex == 4)
                    {
                        NoOfDaysForWages = "4";
                    }
                    if (ddlNoOfDaysBilling.SelectedIndex > 4)
                    {
                        NoOfDaysForWages = ddlNoOfDaysBilling.SelectedValue;
                    }

                    if (ddldutytype.SelectedIndex == 0)
                    {
                        CddlDutytype = "0";
                    }
                    if (ddldutytype.SelectedIndex == 1)
                    {
                        CddlDutytype = "1";
                    }
                    if (ddldutytype.SelectedIndex == 2)
                    {
                        CddlDutytype = "2";
                    }
                    if (ddldutytype.SelectedIndex == 3)
                    {
                        CddlDutytype = "3";
                    }
                    if (ddldutytype.SelectedIndex == 4)
                    {
                        CddlDutytype = "4";
                    }
                    if (ddldutytype.SelectedIndex == 5)
                    {
                        CddlDutytype = "5";
                    }
                    if (ddldutytype.SelectedIndex == 6)
                    {
                        CddlDutytype = "6";
                    }
                    if (ddldutytype.SelectedIndex == 7)
                    {
                        CddlDutytype = "7";
                    }

                    if (ddlNoOfOtsPaysheet.SelectedIndex == 0)
                    {
                        NoOfOts = "0";
                    }
                    if (ddlNoOfOtsPaysheet.SelectedIndex == 1)
                    {
                        NoOfOts = "1";
                    }
                    if (ddlNoOfOtsPaysheet.SelectedIndex == 2)
                    {
                        NoOfOts = "2";
                    }
                    if (ddlNoOfOtsPaysheet.SelectedIndex == 3)
                    {
                        NoOfOts = "3";
                    }
                    if (ddlNoOfOtsPaysheet.SelectedIndex == 4)
                    {
                        NoOfOts = "4";
                    }
                    if (ddlNoOfOtsPaysheet.SelectedIndex > 4)
                    {
                        NoOfOts = ddlNoOfOtsPaysheet.SelectedValue;
                    }

                    CddlHSNNumber = ddlHSNNumber.SelectedValue;

                    if (txtdutyhrs.Text == "")
                    {
                        CDutyhrs = "0";
                    }
                    else
                    {
                        CDutyhrs = txtdutyhrs.Text;
                    }

                    if (txtquantity.Text == "")
                    {
                        CQty = "0";
                    }
                    else
                    {
                        CQty = txtquantity.Text;
                    }

                    if (txtPayRate.Text == "")
                    {
                        CPayRate = "0";
                    }
                    else
                    {
                        CPayRate = txtPayRate.Text;
                    }

                    //if (Txtlwf.Text == "")
                    //{
                    //    LWF = "0";
                    //}
                    //else
                    //{
                    //    LWF = Txtlwf.Text;
                    //}

                    if (txtsummary.Text == "")
                    {
                        CSummary = "";
                    }
                    else
                    {
                        CSummary = txtsummary.Text;
                    }

                    //if (txtId.Text == "")
                    //{
                    //    CId = "0";
                    //}
                    //else
                    //{
                    //    CId = txtId.Text;
                    //}

                    if (chkcdCGST.Checked == true)
                    {
                        CCGST = "1";
                    }
                    else
                    {
                        CCGST = "0";
                    }

                    if (chkcdSGST.Checked == true)
                    {
                        CSGST = "1";
                    }
                    else
                    {
                        CSGST = "0";
                    }

                    if (chkcdIGST.Checked == true)
                    {
                        CIGST = "1";
                    }
                    else
                    {
                        CIGST = "0";
                    }
                    if (chkcdPF.Checked == true)
                    {
                        cdPF = "1";
                    }
                    else
                    {
                        cdPF = "0";
                    }
                    if (chkcdESI.Checked == true)
                    {
                        cdESI = "1";
                    }
                    else
                    {
                        cdESI = "0";
                    }

                    //if (chkcdBonus.Checked == true)
                    //{
                    //    cdBonus = "1";
                    //}
                    //else
                    //{
                    //    cdBonus = "0";
                    //}

                    //if (ChkRCOnSC.Checked == true)
                    //{
                    //    CdRCOnSC = "1";
                    //}
                    //else
                    //{
                    //    CdRCOnSC = "0";
                    //}

                    //if (txtpfrate.Text == "")
                    //{
                    //    PFRate = "0";
                    //}
                    //else
                    //{
                    //    PFRate = txtpfrate.Text;
                    //}

                    //if (txtesirate.Text == "")
                    //{
                    //    ESIRate = "0";
                    //}
                    //else
                    //{
                    //    ESIRate = txtesirate.Text;
                    //}

                    if (chkcdSC.Checked == true)
                    {
                        cdSC = "1";
                    }
                    else
                    {
                        cdSC = "0";
                    }

                    if (chkcdSCOnPFESI.Checked == true)
                    {
                        cdSCOnPFESI = "1";
                    }
                    else
                    {
                        cdSCOnPFESI = "0";
                    }

                    if (ChkRCApplicable.Checked == true)
                    {
                        CRCAppl = "1";
                    }
                    else
                    {
                        CRCAppl = "0";
                    }

                    if (TxtBasic.Text == "")
                    {
                        Cbasicsw = "0";
                    }
                    else
                    {
                        Cbasicsw = TxtBasic.Text;
                    }

                    if (txtda.Text == "")
                    {
                        Cdasw = "0";
                    }
                    else
                    {
                        Cdasw = txtda.Text;
                    }

                    if (txthra.Text == "")
                    {
                        Chrasw = "0";
                    }
                    else
                    {
                        Chrasw = txthra.Text;
                    }

                    if (txtConveyance.Text == "")
                    {
                        CConveyancesw = "0";
                    }
                    else
                    {
                        CConveyancesw = txtConveyance.Text;
                    }

                    if (txtcca.Text == "")
                    {
                        Ccasw = "0";
                    }
                    else
                    {
                        Ccasw = txtcca.Text;
                    }

                    if (txtleaveamount.Text == "")
                    {
                        LeaveAmountsw = "0";
                    }
                    else
                    {
                        LeaveAmountsw = txtleaveamount.Text;
                    }

                    if (txtleaveamount.Text == "")
                    {
                        LeaveAmountsw = "0";
                    }
                    else
                    {
                        LeaveAmountsw = txtleaveamount.Text;
                    }


                    if (txtbonus.Text == "")
                    {
                        Bonussw = "0";
                    }
                    else
                    {
                        Bonussw = txtbonus.Text;
                    }

                    if (txtgratuty.Text == "")
                    {
                        Gratutysw = "0";
                    }
                    else
                    {
                        Gratutysw = txtgratuty.Text;
                    }

                    if (txtattbonus.Text == "")
                    {
                        AttBonussw = "0";
                    }
                    else
                    {
                        AttBonussw = txtattbonus.Text;
                    }

                    if (txtwa.Text == "")
                    {
                        Cwashallowancesw = "0";
                    }
                    else
                    {
                        Cwashallowancesw = txtwa.Text;
                    }

                    if (txtoa.Text == "")
                    {
                        Cawsw = "0";
                    }
                    else
                    {
                        Cawsw = txtoa.Text;
                    }


                    //  NoOfDaysForWages = ddln;

                    if (txtNfhs1.Text == "")
                    {
                        Nfhssw = "0";
                    }
                    else
                    {
                        Nfhssw = txtNfhs1.Text;
                    }

                    if (Txtrc.Text == "")
                    {
                        RC = "0";
                    }
                    else
                    {
                        RC = Txtrc.Text;
                    }
                    if (TxtCs.Text == "")
                    {
                        CS = "0";
                    }
                    else
                    {
                        CS = TxtCs.Text;
                    }

                    if (TxtScPer.Text == "")
                    {
                        CSpersw = "0";
                    }
                    else
                    {
                        CSpersw = TxtScPer.Text;
                    }
                    if (TxtOTRate.Text == "")
                    {
                        OTRATE = "0";
                    }
                    else
                    {
                        OTRATE = TxtOTRate.Text;
                    }

                    #endregion for variables initialisation

                    string SPName = "GetContractDetails";
                    Hashtable HtContracts = new Hashtable();

                    if (DdlDesign.SelectedIndex > 0)
                    {

                        HtContracts.Add("@Sno", SNo);
                        HtContracts.Add("@ClientID", Clientid);
                        HtContracts.Add("@ContractId", Contractid);
                        HtContracts.Add("@Designations", Cddldesignationsw);
                        HtContracts.Add("@type", Cddltype);
                        HtContracts.Add("@DutyHrs", CDutyhrs);
                        //HtContracts.Add("@Groupby", CddlGroupBy);
                        HtContracts.Add("@Quantity", CQty);
                        HtContracts.Add("@Amount", CPayRate);
                        HtContracts.Add("@PayType", CddlDutytype);
                        HtContracts.Add("@NoOfDays", NoOfDaysForWages);
                        HtContracts.Add("@Summary", CSummary);
                        // HtContracts.Add("@Id", CId);
                        HtContracts.Add("@HSNNumber", CddlHSNNumber);
                        HtContracts.Add("@cdCGST", CCGST);
                        HtContracts.Add("@cdSGST", CSGST);
                        HtContracts.Add("@cdIGST", CIGST);
                        HtContracts.Add("@cdPF", cdPF);
                        HtContracts.Add("@cdESI", cdESI);

                        HtContracts.Add("@cdSC", cdSC);
                        HtContracts.Add("@cdSCOnPFESI", cdSCOnPFESI);
                        HtContracts.Add("@Nots", NoOfOts);
                        HtContracts.Add("@RCApplicable", CRCAppl);
                        //HtContracts.Add("@LWF", LWF);
                        HtContracts.Add("@Basic", Cbasicsw);
                        HtContracts.Add("@DA", Cdasw);
                        HtContracts.Add("@HRA", Chrasw);
                        HtContracts.Add("@Conveyance", CConveyancesw);
                        HtContracts.Add("@CCA", Ccasw);
                        HtContracts.Add("@LeaveAmount", LeaveAmountsw);
                        HtContracts.Add("@Bonus", Bonussw);
                        HtContracts.Add("@Gratuity", Gratutysw);
                        HtContracts.Add("@attbonus", AttBonussw);
                        HtContracts.Add("@WashAllownce", Cwashallowancesw);
                        HtContracts.Add("@OtherAllowance", Cawsw);
                        HtContracts.Add("@nfhs", Nfhssw);
                        HtContracts.Add("@Rc", RC);
                        HtContracts.Add("@cs", CS);
                        HtContracts.Add("@servicechargeper", CSpersw);
                        HtContracts.Add("@OTRATE", OTRATE);
                        HtContracts.Add("@testrecord", clientdesigncount);
                        //HtContracts.Add("@PFRate", PFRate);
                        //HtContracts.Add("@ESIRate", ESIRate);
                        //HtContracts.Add("@cdBonus", cdBonus);
                        // HtContracts.Add("@CdRCOnSC", CdRCOnSC);


                        int IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtContracts).Result;

                        if (IRecordStatus != 0)
                        {
                            clientdesigncount++;
                        }
                    }
                }
            }
            catch (Exception cx)
            {
                throw cx;
            }

        }

        protected void btnadddesgn_Click1(object sender, EventArgs e)
        {
            int columns = 1;

            if (txtnoofrows.Text == "")
            {
                columns = 1;
            }
            else
            {
                columns = int.Parse(txtnoofrows.Text);
            }

            for (int i = 0; i < columns; i++)
            {
                AddNewRowToGridForInvoice();
            }

        }

        private void AddNewRowToGridForInvoice()
        {

            int rowIndex = 0;

            if (ViewState["InvoiceTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["InvoiceTable"];
                DataRow drCurrentRow = null;
                //DataRow drCurrentRow1 = null;


                if (dtCurrentTable.Rows.Count > 0)
                {

                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {

                        TextBox lblCSlno = gvdesignation.Rows[rowIndex].FindControl("lblCSlno") as TextBox;
                        DropDownList DdlDesign = gvdesignation.Rows[rowIndex].Cells[0].FindControl("DdlDesign") as DropDownList;
                        DropDownList ddlType = gvdesignation.Rows[rowIndex].Cells[1].FindControl("ddlType") as DropDownList;
                        // DropDownList ddlGroupBy = gvdesignation.Rows[i].Cells[2].FindControl("ddlGroupBy") as DropDownList;
                        TextBox txtdutyhrs = gvdesignation.Rows[rowIndex].Cells[2].FindControl("txtdutyhrs") as TextBox;
                        TextBox txtquantity = gvdesignation.Rows[rowIndex].Cells[3].FindControl("txtquantity") as TextBox;
                        TextBox txtPayRate = gvdesignation.Rows[rowIndex].Cells[4].FindControl("txtPayRate") as TextBox;
                        DropDownList ddldutytype = gvdesignation.Rows[rowIndex].Cells[5].FindControl("ddldutytype") as DropDownList;
                        DropDownList ddlNoOfDaysBilling = gvdesignation.Rows[rowIndex].Cells[6].FindControl("ddlNoOfDaysBilling") as DropDownList;
                        TextBox txtsummary = gvdesignation.Rows[rowIndex].Cells[7].FindControl("txtsummary") as TextBox;
                        //TextBox txtId = gvdesignation.Rows[i].Cells[9].FindControl("txtId") as TextBox;
                        DropDownList ddlHSNNumber = gvdesignation.Rows[rowIndex].Cells[8].FindControl("ddlHSNNumber") as DropDownList;
                        CheckBox chkcdCGST = gvdesignation.Rows[rowIndex].Cells[9].FindControl("chkcdCGST") as CheckBox;
                        CheckBox chkcdSGST = gvdesignation.Rows[rowIndex].Cells[10].FindControl("chkcdSGST") as CheckBox;
                        CheckBox chkcdIGST = gvdesignation.Rows[rowIndex].Cells[11].FindControl("chkcdIGST") as CheckBox;

                        CheckBox chkcdPF = gvdesignation.Rows[rowIndex].Cells[12].FindControl("chkcdPF") as CheckBox;
                        CheckBox chkcdESI = gvdesignation.Rows[rowIndex].Cells[13].FindControl("chkcdESI") as CheckBox;
                        CheckBox chkcdSC = gvdesignation.Rows[rowIndex].Cells[14].FindControl("chkcdSC") as CheckBox;
                        TextBox TxtScPer = gvdesignation.Rows[rowIndex].Cells[15].FindControl("TxtScPer") as TextBox;
                        TextBox TxtCs = gvdesignation.Rows[rowIndex].Cells[16].FindControl("TxtCs") as TextBox;
                        CheckBox chkcdSCOnPFESI = gvdesignation.Rows[rowIndex].Cells[17].FindControl("chkcdSCOnPFESI") as CheckBox;
                        TextBox TxtOTRate = gvdesignation.Rows[rowIndex].Cells[18].FindControl("TxtOTRate") as TextBox;
                        DropDownList ddlNoOfOtsPaysheet = gvdesignation.Rows[rowIndex].Cells[19].FindControl("ddlNoOfOtsPaysheet") as DropDownList;
                        CheckBox ChkRCApplicable = gvdesignation.Rows[rowIndex].Cells[20].FindControl("ChkRCApplicable") as CheckBox;
                        TextBox TxtBasic = gvdesignation.Rows[rowIndex].Cells[21].FindControl("TxtBasic") as TextBox;
                        TextBox txtda = gvdesignation.Rows[rowIndex].Cells[22].FindControl("txtda") as TextBox;
                        TextBox txthra = gvdesignation.Rows[rowIndex].Cells[23].FindControl("txthra") as TextBox;
                        TextBox txtConveyance = gvdesignation.Rows[rowIndex].Cells[24].FindControl("txtConveyance") as TextBox;
                        TextBox txtcca = gvdesignation.Rows[rowIndex].Cells[25].FindControl("txtcca") as TextBox;
                        TextBox txtleaveamount = gvdesignation.Rows[rowIndex].Cells[26].FindControl("txtleaveamount") as TextBox;
                        TextBox txtgratuty = gvdesignation.Rows[rowIndex].Cells[27].FindControl("txtgratuty") as TextBox;
                        TextBox txtbonus = gvdesignation.Rows[rowIndex].Cells[28].FindControl("txtbonus") as TextBox;
                        TextBox txtattbonus = gvdesignation.Rows[rowIndex].Cells[29].FindControl("txtattbonus") as TextBox;
                        TextBox txtwa = gvdesignation.Rows[rowIndex].Cells[30].FindControl("txtwa") as TextBox;
                        TextBox txtoa = gvdesignation.Rows[rowIndex].Cells[31].FindControl("txtoa") as TextBox;
                        TextBox txtNfhs1 = gvdesignation.Rows[rowIndex].Cells[32].FindControl("txtNfhs") as TextBox;
                        TextBox Txtrc = gvdesignation.Rows[rowIndex].Cells[33].FindControl("Txtrc") as TextBox;


                        drCurrentRow = dtCurrentTable.NewRow();


                        dtCurrentTable.Rows[i - 1]["Sno"] = lblCSlno.Text;
                        dtCurrentTable.Rows[i - 1]["Designations"] = DdlDesign.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["type"] = ddlType.SelectedValue;
                        //dtCurrentTable.Rows[i - 1]["Groupby"] = ddlGroupBy.SelectedIndex;
                        dtCurrentTable.Rows[i - 1]["DutyHrs"] = txtdutyhrs.Text.Trim() == "" ? 0 : Convert.ToSingle(txtdutyhrs.Text);
                        dtCurrentTable.Rows[i - 1]["Quantity"] = txtquantity.Text.Trim() == "" ? 0 : Convert.ToSingle(txtquantity.Text);
                        dtCurrentTable.Rows[i - 1]["Amount"] = txtPayRate.Text.Trim() == "" ? 0 : Convert.ToSingle(txtPayRate.Text);
                        dtCurrentTable.Rows[i - 1]["PayType"] = ddldutytype.SelectedIndex;
                        dtCurrentTable.Rows[i - 1]["Noofdays"] = ddlNoOfDaysBilling.SelectedIndex;
                        dtCurrentTable.Rows[i - 1]["Summary"] = txtsummary.Text.Trim() == "" ? "" : txtsummary.Text.ToString();
                        //dtCurrentTable.Rows[i - 1]["Id"] = txtId.Text.Trim() == "" ? 0 : Convert.ToSingle(txtId.Text);
                        dtCurrentTable.Rows[i - 1]["HSNNumber"] = ddlHSNNumber.SelectedIndex;
                        dtCurrentTable.Rows[i - 1]["cdCGST"] = chkcdCGST.Checked.ToString();
                        dtCurrentTable.Rows[i - 1]["cdSGST"] = chkcdSGST.Checked.ToString();
                        dtCurrentTable.Rows[i - 1]["cdIGST"] = chkcdIGST.Checked.ToString();

                        dtCurrentTable.Rows[i - 1]["cdPF"] = chkcdPF.Checked.ToString();
                        dtCurrentTable.Rows[i - 1]["cdESI"] = chkcdESI.Checked.ToString();
                        dtCurrentTable.Rows[i - 1]["cdSC"] = chkcdSC.Checked.ToString();

                        dtCurrentTable.Rows[i - 1]["ServicechargePer"] = TxtScPer.Text.Trim() == "" ? 0 : Convert.ToSingle(TxtScPer.Text);
                        dtCurrentTable.Rows[i - 1]["CS"] = TxtCs.Text.Trim() == "" ? 0 : Convert.ToSingle(TxtCs.Text);

                        dtCurrentTable.Rows[i - 1]["cdSCOnPFESI"] = chkcdSCOnPFESI.Checked.ToString();

                        dtCurrentTable.Rows[i - 1]["otrate"] = TxtOTRate.Text.Trim() == "" ? 0 : Convert.ToSingle(TxtOTRate.Text);
                        dtCurrentTable.Rows[i - 1]["Nots"] = ddlNoOfOtsPaysheet.SelectedIndex;
                        dtCurrentTable.Rows[i - 1]["rcapplicable"] = ChkRCApplicable.Checked.ToString();
                        dtCurrentTable.Rows[i - 1]["Basic"] = TxtBasic.Text.Trim() == "" ? 0 : Convert.ToSingle(TxtBasic.Text);
                        dtCurrentTable.Rows[i - 1]["DA"] = txtda.Text.Trim() == "" ? 0 : Convert.ToSingle(txtda.Text);
                        dtCurrentTable.Rows[i - 1]["HRA"] = txthra.Text.Trim() == "" ? 0 : Convert.ToSingle(txthra.Text);
                        dtCurrentTable.Rows[i - 1]["Conveyance"] = txtConveyance.Text.Trim() == "" ? 0 : Convert.ToSingle(txtConveyance.Text);
                        dtCurrentTable.Rows[i - 1]["CCA"] = txtcca.Text.Trim() == "" ? 0 : Convert.ToSingle(txtcca.Text);
                        dtCurrentTable.Rows[i - 1]["LeaveAmount"] = txtleaveamount.Text.Trim() == "" ? 0 : Convert.ToSingle(txtleaveamount.Text);
                        dtCurrentTable.Rows[i - 1]["Gratuity"] = txtgratuty.Text.Trim() == "" ? 0 : Convert.ToSingle(txtgratuty.Text);
                        dtCurrentTable.Rows[i - 1]["Bonus"] = txtbonus.Text.Trim() == "" ? 0 : Convert.ToSingle(txtbonus.Text);
                        dtCurrentTable.Rows[i - 1]["AttBonus"] = txtattbonus.Text.Trim() == "" ? 0 : Convert.ToSingle(txtattbonus.Text);
                        dtCurrentTable.Rows[i - 1]["washallownce"] = txtwa.Text.Trim() == "" ? 0 : Convert.ToSingle(txtwa.Text);
                        dtCurrentTable.Rows[i - 1]["OtherAllowance"] = txtoa.Text.Trim() == "" ? 0 : Convert.ToSingle(txtoa.Text);
                        dtCurrentTable.Rows[i - 1]["NFhs"] = txtNfhs1.Text.Trim() == "" ? 0 : Convert.ToSingle(txtNfhs1.Text);
                        dtCurrentTable.Rows[i - 1]["RC"] = Txtrc.Text.Trim() == "" ? 0 : Convert.ToSingle(Txtrc.Text);


                        rowIndex++;

                    }


                    dtCurrentTable.Rows.Add(drCurrentRow);


                    gvdesignation.DataSource = dtCurrentTable;
                    gvdesignation.DataBind();

                    displaydataForInvoice();

                    ViewState["InvoiceTable"] = dtCurrentTable;

                }

            }
            else
            {
                Response.Write("ViewState is null");
            }


            //Set Previous Data on Postbacks
            SetPreviousDataForInvoice();
        }

        private void SetPreviousDataForInvoice()
        {
            int rowIndex = 0;
            if (ViewState["InvoiceTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["InvoiceTable"];
                int Rowcount = 0;
                Rowcount = dt.Rows.Count - 1;
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < gvdesignation.Rows.Count; i++)
                    {

                        TextBox lblCSlno = gvdesignation.Rows[rowIndex].FindControl("lblCSlno") as TextBox;
                        DropDownList DdlDesign = gvdesignation.Rows[rowIndex].Cells[0].FindControl("DdlDesign") as DropDownList;
                        DropDownList ddlType = gvdesignation.Rows[rowIndex].Cells[1].FindControl("ddlType") as DropDownList;
                        // DropDownList ddlGroupBy = gvdesignation.Rows[i].Cells[2].FindControl("ddlGroupBy") as DropDownList;
                        TextBox txtdutyhrs = gvdesignation.Rows[rowIndex].Cells[2].FindControl("txtdutyhrs") as TextBox;
                        TextBox txtquantity = gvdesignation.Rows[rowIndex].Cells[3].FindControl("txtquantity") as TextBox;
                        TextBox txtPayRate = gvdesignation.Rows[rowIndex].Cells[4].FindControl("txtPayRate") as TextBox;
                        DropDownList ddldutytype = gvdesignation.Rows[rowIndex].Cells[5].FindControl("ddldutytype") as DropDownList;
                        DropDownList ddlNoOfDaysBilling = gvdesignation.Rows[rowIndex].Cells[6].FindControl("ddlNoOfDaysBilling") as DropDownList;
                        TextBox txtsummary = gvdesignation.Rows[rowIndex].Cells[7].FindControl("txtsummary") as TextBox;
                        //TextBox txtId = gvdesignation.Rows[i].Cells[9].FindControl("txtId") as TextBox;
                        DropDownList ddlHSNNumber = gvdesignation.Rows[rowIndex].Cells[8].FindControl("ddlHSNNumber") as DropDownList;
                        CheckBox chkcdCGST = gvdesignation.Rows[rowIndex].Cells[9].FindControl("chkcdCGST") as CheckBox;
                        CheckBox chkcdSGST = gvdesignation.Rows[rowIndex].Cells[10].FindControl("chkcdSGST") as CheckBox;
                        CheckBox chkcdIGST = gvdesignation.Rows[rowIndex].Cells[11].FindControl("chkcdIGST") as CheckBox;

                        CheckBox chkcdPF = gvdesignation.Rows[rowIndex].Cells[12].FindControl("chkcdPF") as CheckBox;
                        CheckBox chkcdESI = gvdesignation.Rows[rowIndex].Cells[13].FindControl("chkcdESI") as CheckBox;
                        CheckBox chkcdSC = gvdesignation.Rows[rowIndex].Cells[14].FindControl("chkcdSC") as CheckBox;
                        TextBox TxtScPer = gvdesignation.Rows[rowIndex].Cells[15].FindControl("TxtScPer") as TextBox;
                        TextBox TxtCs = gvdesignation.Rows[rowIndex].Cells[16].FindControl("TxtCs") as TextBox;
                        CheckBox chkcdSCOnPFESI = gvdesignation.Rows[rowIndex].Cells[17].FindControl("chkcdSCOnPFESI") as CheckBox;
                        TextBox TxtOTRate = gvdesignation.Rows[rowIndex].Cells[18].FindControl("TxtOTRate") as TextBox;
                        DropDownList ddlNoOfOtsPaysheet = gvdesignation.Rows[rowIndex].Cells[19].FindControl("ddlNoOfOtsPaysheet") as DropDownList;
                        CheckBox ChkRCApplicable = gvdesignation.Rows[rowIndex].Cells[20].FindControl("ChkRCApplicable") as CheckBox;
                        TextBox TxtBasic = gvdesignation.Rows[rowIndex].Cells[21].FindControl("TxtBasic") as TextBox;
                        TextBox txtda = gvdesignation.Rows[rowIndex].Cells[22].FindControl("txtda") as TextBox;
                        TextBox txthra = gvdesignation.Rows[rowIndex].Cells[23].FindControl("txthra") as TextBox;
                        TextBox txtConveyance = gvdesignation.Rows[rowIndex].Cells[24].FindControl("txtConveyance") as TextBox;
                        TextBox txtcca = gvdesignation.Rows[rowIndex].Cells[25].FindControl("txtcca") as TextBox;
                        TextBox txtleaveamount = gvdesignation.Rows[rowIndex].Cells[26].FindControl("txtleaveamount") as TextBox;
                        TextBox txtgratuty = gvdesignation.Rows[rowIndex].Cells[27].FindControl("txtgratuty") as TextBox;
                        TextBox txtbonus = gvdesignation.Rows[rowIndex].Cells[28].FindControl("txtbonus") as TextBox;
                        TextBox txtattbonus = gvdesignation.Rows[rowIndex].Cells[29].FindControl("txtattbonus") as TextBox;
                        TextBox txtwa = gvdesignation.Rows[rowIndex].Cells[30].FindControl("txtwa") as TextBox;
                        TextBox txtoa = gvdesignation.Rows[rowIndex].Cells[31].FindControl("txtoa") as TextBox;
                        TextBox txtNfhs1 = gvdesignation.Rows[rowIndex].Cells[32].FindControl("txtNfhs") as TextBox;
                        TextBox Txtrc = gvdesignation.Rows[rowIndex].Cells[33].FindControl("Txtrc") as TextBox;


                        DropDownList CDesgnsw = gvdesignation.Rows[i].FindControl("DdlDesign") as DropDownList;
                        if (String.IsNullOrEmpty(dt.Rows[i]["Designations"].ToString()) != false || dt.Rows[i]["Designations"].ToString() == "--Select--")
                        {
                            CDesgnsw.SelectedIndex = 0;
                        }
                        else
                        {
                            if (int.Parse(dt.Rows[i]["Designations"].ToString()) != 0)
                            {
                                CDesgnsw.SelectedValue = dt.Rows[i]["Designations"].ToString();
                            }
                            else
                            {
                                CDesgnsw.SelectedIndex = 0;

                            }
                        }

                        DropDownList CddlType = gvdesignation.Rows[i].FindControl("ddlType") as DropDownList;
                        if (String.IsNullOrEmpty(dt.Rows[i]["type"].ToString()) != false || dt.Rows[i]["type"].ToString() == "--Select--")
                        {
                            CddlType.SelectedIndex = 0;
                        }
                        else
                        {
                            if (int.Parse(dt.Rows[i]["type"].ToString()) != 0)
                            {
                                CddlType.SelectedValue = dt.Rows[i]["type"].ToString();
                            }
                            else
                            {
                                CddlType.SelectedIndex = 0;

                            }
                        }

                        //DropDownList CddlGroupBy = gvdesignation.Rows[i].FindControl("ddlGroupBy") as DropDownList;
                        //if (String.IsNullOrEmpty(dt.Rows[i]["Groupby"].ToString()) != false || dt.Rows[i]["Groupby"].ToString() == "--Select--")
                        //{
                        //    CddlGroupBy.SelectedIndex = 0;
                        //}
                        //else
                        //{
                        //    if (int.Parse(dt.Rows[i]["Groupby"].ToString()) != 0)
                        //    {
                        //        CddlGroupBy.SelectedValue = dt.Rows[i]["Groupby"].ToString();
                        //    }
                        //    else
                        //    {
                        //        CddlGroupBy.SelectedIndex = 0;

                        //    }
                        //}


                        txtdutyhrs.Text = dt.Rows[i]["DutyHrs"].ToString();
                        txtquantity.Text = dt.Rows[i]["Quantity"].ToString();
                        txtPayRate.Text = dt.Rows[i]["Amount"].ToString();

                        DropDownList Cddldutytype = gvdesignation.Rows[i].FindControl("ddldutytype") as DropDownList;

                        if (Cddldutytype != null)
                        {

                            if (String.IsNullOrEmpty(dt.Rows[i]["PayType"].ToString()) != false || dt.Rows[i]["PayType"].ToString() == "--Select--")
                            {
                                Cddldutytype.SelectedIndex = 0;
                            }
                            else
                            {
                                if (dt.Rows[i]["PayType"].ToString().Trim().Length > 0)
                                {

                                    int dutytype = int.Parse(dt.Rows[i]["PayType"].ToString());
                                    if (dutytype == 0)
                                        Cddldutytype.SelectedIndex = 0;
                                    else
                                        if (dutytype == 1)
                                        Cddldutytype.SelectedIndex = 1;
                                    else
                                            if (dutytype == 2)
                                        Cddldutytype.SelectedIndex = 2;
                                    else
                                                if (dutytype == 3)
                                        Cddldutytype.SelectedIndex = 3;
                                    else
                                                    if (dutytype == 4)
                                        Cddldutytype.SelectedIndex = 4;
                                    else
                                    if (dutytype == 5)
                                        Cddldutytype.SelectedIndex = 5;
                                    else
                                    if (dutytype == 6)
                                        Cddldutytype.SelectedIndex = 6;
                                    else
                                    if (dutytype == 7)
                                        Cddldutytype.SelectedIndex = 7;
                                    else
                                        Cddldutytype.SelectedValue = dt.Rows[i]["PayType"].ToString();

                                }
                            }
                        }

                        //No Of Days For  wages
                        DropDownList CNoOfDaysFoWages = gvdesignation.Rows[i].FindControl("ddlNoOfDaysBilling") as DropDownList;

                        if (CNoOfDaysFoWages != null)
                        {

                            if (String.IsNullOrEmpty(dt.Rows[i]["NoofDays"].ToString()) != false || dt.Rows[i]["NoofDays"].ToString() == "--Select--")
                            {
                                CNoOfDaysFoWages.SelectedIndex = 0;
                            }
                            else
                            {
                                if (dt.Rows[i]["NoofDays"].ToString().Trim().Length > 0)
                                {

                                    int noofdays = int.Parse(dt.Rows[i]["NoofDays"].ToString());
                                    if (noofdays == 0)
                                        CNoOfDaysFoWages.SelectedIndex = 0;
                                    else
                                        if (noofdays == 1)
                                        CNoOfDaysFoWages.SelectedIndex = 1;
                                    else
                                            if (noofdays == 2)
                                        CNoOfDaysFoWages.SelectedIndex = 2;
                                    else
                                                if (noofdays == 3)
                                        CNoOfDaysFoWages.SelectedIndex = 3;
                                    else
                                                    if (noofdays == 4)
                                        CNoOfDaysFoWages.SelectedIndex = 4;
                                    else
                                        CNoOfDaysFoWages.SelectedValue = dt.Rows[i]["NoofDays"].ToString();

                                }
                            }
                        }

                        txtsummary.Text = dt.Rows[i]["Summary"].ToString();
                        //txtId.Text = dt.Rows[i]["Id"].ToString();

                        DropDownList CddlHSNNumber = gvdesignation.Rows[i].FindControl("ddlHSNNumber") as DropDownList;
                        if (String.IsNullOrEmpty(dt.Rows[i]["HSNNumber"].ToString()) != false || dt.Rows[i]["HSNNumber"].ToString() == "--Select--")
                        {
                            CddlHSNNumber.SelectedIndex = 0;
                        }
                        else
                        {
                            if (int.Parse(dt.Rows[i]["HSNNumber"].ToString()) != 0)
                            {
                                CddlHSNNumber.SelectedValue = dt.Rows[i]["HSNNumber"].ToString();
                            }
                            else
                            {
                                CddlHSNNumber.SelectedIndex = 0;

                            }
                        }
                        if (CDesgnsw.SelectedValue != "--Select--")
                        {
                            chkcdCGST.Checked = Convert.ToBoolean(dt.Rows[i]["cdCGST"].ToString());
                            chkcdSGST.Checked = Convert.ToBoolean(dt.Rows[i]["cdSGST"].ToString());
                            chkcdIGST.Checked = Convert.ToBoolean(dt.Rows[i]["cdIGST"].ToString());

                            chkcdPF.Checked = Convert.ToBoolean(dt.Rows[i]["cdPF"].ToString());
                            chkcdESI.Checked = Convert.ToBoolean(dt.Rows[i]["cdESI"].ToString());
                            chkcdSC.Checked = Convert.ToBoolean(dt.Rows[i]["cdSC"].ToString());

                            chkcdSCOnPFESI.Checked = Convert.ToBoolean(dt.Rows[i]["cdSCOnPFESI"].ToString());

                            ChkRCApplicable.Checked = Convert.ToBoolean(dt.Rows[i]["rcapplicable"].ToString());
                        }
                        else
                        {

                        }

                        TxtScPer.Text = dt.Rows[i]["ServicechargePer"].ToString();
                        TxtCs.Text = dt.Rows[i]["cs"].ToString();

                        TxtOTRate.Text = dt.Rows[i]["OTRate"].ToString();
                        DropDownList CddlNoOfOtsPaysheet = gvdesignation.Rows[i].FindControl("ddlNoOfOtsPaysheet") as DropDownList;

                        if (CddlNoOfOtsPaysheet != null)
                        {

                            if (String.IsNullOrEmpty(dt.Rows[i]["Nots"].ToString()) != false || dt.Rows[i]["Nots"].ToString() == "--Select--")
                            {
                                CddlNoOfOtsPaysheet.SelectedIndex = 0;
                            }
                            else
                            {
                                if (dt.Rows[i]["Nots"].ToString().Trim().Length > 0)
                                {
                                    int noofdays = int.Parse(dt.Rows[i]["Nots"].ToString());
                                    if (noofdays == 0)
                                        ddlNoOfOtsPaysheet.SelectedIndex = 0;
                                    else
                                        if (noofdays == 1)
                                        ddlNoOfOtsPaysheet.SelectedIndex = 1;
                                    else
                                            if (noofdays == 2)
                                        ddlNoOfOtsPaysheet.SelectedIndex = 2;
                                    else
                                                if (noofdays == 3)
                                        ddlNoOfOtsPaysheet.SelectedIndex = 3;
                                    else
                                                    if (noofdays == 4)
                                        ddlNoOfOtsPaysheet.SelectedIndex = 4;
                                    else

                                        ddlNoOfOtsPaysheet.SelectedValue = dt.Rows[i]["Nots"].ToString();
                                }
                            }

                        }

                        TxtBasic.Text = dt.Rows[i]["Basic"].ToString();
                        txtda.Text = dt.Rows[i]["da"].ToString();
                        txthra.Text = dt.Rows[i]["hra"].ToString();
                        txtConveyance.Text = dt.Rows[i]["Conveyance"].ToString();
                        txtcca.Text = dt.Rows[i]["cca"].ToString();
                        txtleaveamount.Text = dt.Rows[i]["LeaveAmount"].ToString();
                        txtgratuty.Text = dt.Rows[i]["Gratuity"].ToString();
                        txtbonus.Text = dt.Rows[i]["Bonus"].ToString();
                        txtattbonus.Text = dt.Rows[i]["attbonus"].ToString();
                        txtwa.Text = dt.Rows[i]["washallownce"].ToString();
                        txtoa.Text = dt.Rows[i]["OtherAllowance"].ToString();
                        txtNfhs1.Text = dt.Rows[i]["NFHs"].ToString();
                        Txtrc.Text = dt.Rows[i]["rc"].ToString();

                        rowIndex++;
                    }
                }
            }
        }

        protected void Fillcname()
        {
            if (txtClientID.Text.Length > 0)
            {
                string selectclientdata = "select clientname from clients Where Clientid='" + txtClientID.Text + "'";
                DataTable dtdata = config.ExecuteAdaptorAsyncWithQueryParams(selectclientdata).Result;

                if (dtdata.Rows.Count > 0)
                {
                    txtClientName.Text = dtdata.Rows[0]["clientname"].ToString();
                }
                else
                {
                    txtClientName.Text = "";
                }
            }
        }

        protected void FillClientid()
        {
            if (txtClientName.Text.Length > 0)
            {

                string selectclientdata = "select  Clientid from clients Where clientname='" + txtClientName.Text + "'";
                DataTable dtdata = config.ExecuteAdaptorAsyncWithQueryParams(selectclientdata).Result;
                if (dtdata.Rows.Count > 0)
                {
                    txtClientID.Text = dtdata.Rows[0]["ClientId"].ToString();
                }
                else
                {
                    txtClientName.Text = "";

                }
            }
        }



        protected void GetWebConfigdata()
        {

            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
            Usernamev = Session["UserId"].ToString();
        }

        protected void DefaultRowData(int row)
        {
            string Cddldesignation = ((DropDownList)gvdesignation.Rows[row].FindControl("DdlDesign")).Text;
            DropDownList ddlindex = gvdesignation.Rows[row].FindControl("DdlDesign") as DropDownList;
            ddlindex.SelectedIndex = 0;

            DropDownList ddlNoofDays = gvdesignation.Rows[row].FindControl("ddlNoOfDaysBilling") as DropDownList;
            ddlNoofDays.SelectedIndex = 0;

            DropDownList ddlddlType = gvdesignation.Rows[row].FindControl("ddlType") as DropDownList;
            ddlddlType.SelectedIndex = 0;


            DropDownList ddlNoOfOtsPaysheet = gvdesignation.Rows[row].FindControl("ddlNoOfOtsPaysheet") as DropDownList;
            ddlNoOfOtsPaysheet.SelectedIndex = 0;

            string Cddldutytype = ((DropDownList)gvdesignation.Rows[row].FindControl("ddldutytype")).Text;
            DropDownList ddldutyindex = gvdesignation.Rows[row].FindControl("ddldutytype") as DropDownList;
            ddldutyindex.SelectedIndex = 0;
            TextBox Cdutyhrs = (TextBox)gvdesignation.Rows[row].FindControl("txtdutyhrs");
            Cdutyhrs.Text = "";
            TextBox Cquantity = (TextBox)gvdesignation.Rows[row].FindControl("txtquantity");
            Cquantity.Text = "";
            TextBox Csummary = (TextBox)gvdesignation.Rows[row].FindControl("txtsummary");
            Csummary.Text = "";
            TextBox Cbasic = (TextBox)gvdesignation.Rows[row].FindControl("TxtBasic");
            Cbasic.Text = "";
            TextBox Cda = (TextBox)gvdesignation.Rows[row].FindControl("txtda");
            Cda.Text = "";
            TextBox Chra = (TextBox)gvdesignation.Rows[row].FindControl("txthra");
            Chra.Text = "";
            TextBox CConveyance = (TextBox)gvdesignation.Rows[row].FindControl("txtConveyance");
            CConveyance.Text = "";

            TextBox Caw = (TextBox)gvdesignation.Rows[row].FindControl("txtoa");
            Caw.Text = "";
            TextBox Cwashallowance = (TextBox)gvdesignation.Rows[row].FindControl("txtwa");
            Cwashallowance.Text = "";
            TextBox Cca = (TextBox)gvdesignation.Rows[row].FindControl("txtcca");
            Cca.Text = "";
            TextBox CLeaveAmount = (TextBox)gvdesignation.Rows[row].FindControl("txtleaveamount");
            CLeaveAmount.Text = "";
            TextBox CGratuty = (TextBox)gvdesignation.Rows[row].FindControl("txtgratuty");
            CGratuty.Text = "";
            TextBox CBonus = (TextBox)gvdesignation.Rows[row].FindControl("txtbonus");
            CBonus.Text = "";
            TextBox CPayRate = (TextBox)gvdesignation.Rows[row].FindControl("txtPayRate");
            CPayRate.Text = "";
            TextBox txtNfhs = (TextBox)gvdesignation.Rows[row].FindControl("txtNfhs");
            txtNfhs.Text = "";

            TextBox Txtrc = (TextBox)gvdesignation.Rows[row].FindControl("Txtrc");
            Txtrc.Text = "";

            TextBox TxtCs = (TextBox)gvdesignation.Rows[row].FindControl("TxtCs");
            TxtCs.Text = "";

            TextBox TxtOTRate = (TextBox)gvdesignation.Rows[row].FindControl("TxtOTRate");
            TxtOTRate.Text = "";

            TextBox CTxtScPer = (TextBox)gvdesignation.Rows[row].FindControl("TxtScPer");
            CTxtScPer.Text = "";
            TextBox Ctxtattbonus = (TextBox)gvdesignation.Rows[row].FindControl("txtattbonus");
            CTxtScPer.Text = "";

            CheckBox ChkRCApplicable = (CheckBox)gvdesignation.Rows[row].FindControl("ChkRCApplicable");
            ChkRCApplicable.Checked = false;



        }
        //Display Data In GridView
        private void displaydata()
        {
            // string selectquery = "Select Design from designations ORDER BY Design";
            // DataTable DtDesignation = SqlHelper.Instance.GetTableByQuery(selectquery);
            DataTable DtDesignation = GlobalData.Instance.LoadDesigns();

            DataTable DtCategory = GlobalData.Instance.LoadWageCategory();

            DataTable DtHSNNumber = GlobalData.Instance.LoadHSNNumbers();

            gvdesignation.DataSource = DtDesignation;
            gvdesignation.DataBind();

            //gvSWDesignations.DataSource = DtDesignation;
            //gvSWDesignations.DataBind();

            //gvSWDesignations.DataSource = DtCategory;
            //gvSWDesignations.DataBind();

            foreach (GridViewRow grdRow in gvdesignation.Rows)
            {
                bind_dropdownlist = (DropDownList)(gvdesignation.Rows[grdRow.RowIndex].Cells[0].FindControl("DdlDesign"));
                bind_dropdownlist.Items.Clear();
                //bind_dropdownlist.Items.Add("--Select--");
                //for (int i = 0; i < DtDesignation.Rows.Count; i++)
                //{
                //    bind_dropdownlist.Items.Add(DtDesignation.Rows[i][0].ToString());
                //}

                if (DtDesignation.Rows.Count > 0)
                {
                    bind_dropdownlist.DataValueField = "Designid";
                    bind_dropdownlist.DataTextField = "Design";
                    bind_dropdownlist.DataSource = DtDesignation;
                    bind_dropdownlist.DataBind();

                }
                bind_dropdownlist.Items.Insert(0, "--Select--");
                bind_dropdownlist.SelectedIndex = 0;

                break;
            }
        }

        private void ClearDataFromThePage()
        {
            //ddlclientid.SelectedIndex = ddlcname.SelectedIndex =
            DdlPf.SelectedIndex = DdlEsi.SelectedIndex = DdlOt.SelectedIndex = ddlWagesCalnOn.SelectedIndex = ddlPTOn.SelectedIndex = 0;
            txtStartingDate.Text = txtEndingDate.Text = txtValidityDate.Text = "";
            txtBGAmount.Text = txtcontractid.Text = TxtContractDescription.Text = txtEMDValue.Text = txtSecurityDeposit.Text = txtTypeOfWork.Text = txtMaterial.Text =
            txtMachinary.Text = txtEMDValue.Text = txtlampsum.Text = txtPerGurante.Text = txtOWF.Text = txtadmincharges.Text =

            txtservicecharge.Text = txtservicedesc.Text = txtWAWA.Text = txtotsalaryrate.Text = txttlamt.Text = txtadmincharges.Text = "";
            TxtPf.Text = TxtEsi.Text = "100";
            RadioManPower.Checked = radiono.Checked = chkStaxonservicecharge.Checked = chksconpfesi.Checked = RadioPercent.Checked = Radio1to1.Checked =
            RadioWithST.Checked = radiootregular.Checked = RdbIGST.Checked = true;
            chkCGST.Checked = RdbSGST.Checked = RadioLumpsum.Checked = RadioAmount.Checked = RadioStartDate.Checked = RadioCompany.Checked = Chkpdfs.Checked = ChkbillfromPaysheetduties.Checked =
             RadioWithoutST.Checked = radiootspecial.Checked = RadioSpecial.Checked = RadioIndividual.Checked = chkojt.Checked = ChkPFEmpr.Checked = ChkESIEmpr.Checked = chktl.Checked = chkCess1.Checked = chkCess2.Checked = chkNoUnif.Checked = chkNoSal.Checked = chkNoLWF.Checked = chkNoRegFee.Checked = false;
            ddlnoofdays.SelectedIndex = ddlNoOfDaysWages.SelectedIndex = ddlbilldates.SelectedIndex = ddlPaySheetDates.SelectedIndex = ddlpfon.SelectedIndex = ddlesion.SelectedIndex = 0;
            chkotsalaryrate.Checked = checkPFonOT.Checked = checkESIonOT.Checked = chkProfTax.Checked = chkspt.Checked = CheckIncludeST.Checked = Check75ST.Checked = Chkpf.Checked = ChkEsi.Checked = chkrc.Checked = chkGSTLineItem.Checked = false;

            //new pfon check boxes 

            ChkpfonBasic.Checked = ChkpfonDA.Checked = ChkpfonHRA.Checked = ChkpfonConv.Checked = ChkpfonMedicalAllw.Checked = ChkpfonFoodAllw.Checked = ChkpfonSiteAllw.Checked = ChkpfonSpecialAllw.Checked = ChkpfonOA.Checked = ChkpfonWA.Checked = ChkpfonGunAllw.Checked = ChkpfonFireAllw.Checked = ChkpfonBonus.Checked = ChkpfonGratuity.Checked = ChkpfonLA.Checked = ChkpfonOTRate.Checked = ChkpfonESIPayrate.Checked = ChkpfonPFPayrate.Checked = ChkpfonCCA.Checked = ChkpfonNFHS.Checked = ChkpfonRC.Checked = ChkpfonPLAmount.Checked = ChkpfonTLAmount.Checked = ChkpfonServicecharge.Checked = ChkpfonNHSRate.Checked = ChkpfonWoRate.Checked = ChkpfonTravelAllw.Checked = ChkpfonOTHrs.Checked = ChkpfonPerformanceAllw.Checked = ChkpfonMobileAllw.Checked = ChkpfonUniformCharges.Checked = ChkpfonServiceWeightage.Checked = false;

            //end 

            //new ESIon check boxes 

            ChkESIonBasic.Checked = ChkESIonDA.Checked = ChkESIonHRA.Checked = ChkESIonConv.Checked = ChkESIonMedicalAllw.Checked = ChkESIonFoodAllw.Checked = ChkESIonSiteAllw.Checked = ChkESIonSpecialAllw.Checked = ChkESIonOA.Checked = ChkESIonWA.Checked = ChkESIonGunAllw.Checked = ChkESIonFireAllw.Checked = ChkESIonBonus.Checked = ChkESIonGratuity.Checked = ChkESIonLA.Checked = ChkESIonOTRate.Checked = ChkESIonESIPayrate.Checked = ChkESIonPFPayrate.Checked = ChkESIonCCA.Checked = ChkESIonNFHS.Checked = ChkESIonRC.Checked = ChkESIonPLAmount.Checked = ChkESIonTLAmount.Checked = ChkESIonServicecharge.Checked = ChkESIonNHSRate.Checked = ChkESIonWoRate.Checked = ChkESIonTravelAllw.Checked = ChkESIonOTHrs.Checked = ChkESIonPerformanceAllw.Checked = ChkESIonMobileAllw.Checked = ChkESIonUniformCharges.Checked = ChkESIonServiceWeightage.Checked = false;

            //end 
            txtTds.Text = txtPono.Text = txtPoDate.Text = txtExpectdateofreceipt.Text = txtLumpsumtext.Text = string.Empty;

            if (radiono.Checked == true)
            {
                //RadioPercent.Visible = false;
                //RadioAmount.Visible = false;
                //txtservicecharge.Visible = false;
                //txtservicedesc.Visible = false;
                //lbldesc.Visible = false;
                //chkStaxonservicecharge.Visible = false;
            }

            ddlTDSon.SelectedIndex = 0;

            if (RadioManPower.Checked == true)
            {
                txtlampsum.Visible = false;
                txtLumpsumtext.Visible = false;
                lbllumpsumtext.Visible = false;
                lblLumpsumHSN.Visible = false;
                ddlLumpsumHSNNo.Visible = false;
            }


            TxtInvDescription.Text = "Description";
            txtInvNoofDuties.Text = "No.of Duties";
            txtInvNoofEmployees.Text = "No.of Emps";
            txtInvPayrate.Text = "Payrate";
            txtInvAmount.Text = "Amount";
            txtInvUnitPrice.Text = "Unit Price";

            txtInvmonthdays.Text = "No Of Days in a Month";
            txtInvsaccode.Text = "HSN/SAC Code";

            ddltypeofwork.SelectedIndex = 0;

        }

        public void SaveAllContractDetails(string ContractType)
        {
            try
            {
                var testDate = 0;

                #region  Begin Code For Validations As on [18-10-2013]

                #region     Begin Code For Check The Client Id/Name Selected Or Not   as on [18-10-2013]
                if (txtClientID.Text.Length == 0)
                {
                    lblMsg.Text = "Please Select Clientid";
                    //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert(' please Select Clientid ');", true);
                    clearcontractdetails();
                    return;
                }
                #endregion  End Code For Check The Client Id/Name Selected Or Not  as on [18-10-2013]

                #region     Begin Code For Check The Contract Start Date Entered Or Not  as on [18-10-2013]
                if (txtStartingDate.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please fill start date.');", true);
                    return;
                }

                if (txtStartingDate.Text.Trim().Length > 0)
                {
                    testDate = GlobalData.Instance.CheckEnteredDate(txtStartingDate.Text);
                    if (testDate > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(),
                            "show alert", "alert('You Are Entered Invalid Contract Start Date.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return;
                    }
                    else
                    {
                        string CheckSD = Timings.Instance.CheckDateFormat(txtStartingDate.Text);
                        //string CheckSD = DateTime.Parse(txtStartingDate.Text, CultureInfo.GetCultureInfo("en-gb")).ToString();

                        string CheckStartDate = "";

                        if (ddlContractids.SelectedIndex == 0)
                        {
                            CheckStartDate = " select clientid from contracts  where ContractEndDate>='" +
                                CheckSD + "'  and Clientid='" + txtClientID.Text + "'";

                            DataTable Dt = config.ExecuteAdaptorAsyncWithQueryParams(CheckStartDate).Result;
                            if (Dt.Rows.Count > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(),
                                  "show alert", "alert('You Are Entered Invalid Contract Start Date.Start Date Should Not Be Interval of the Previous Contracts Start and End Dates  Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                                return;
                            }
                        }
                        else
                        {
                            if (ddlContractids.SelectedIndex > 1)
                            {
                                string CIDForCheck = (txtcontractid.Text).ToString().Substring((txtcontractid.Text).Length - 2);
                                CheckStartDate = " select clientid from contracts  where ContractEndDate>='" +
                                    CheckSD + "'  and Clientid='" + txtClientID.Text + "'  and Right(contractid,2)<" + CIDForCheck;

                                DataTable Dt = config.ExecuteAdaptorAsyncWithQueryParams(CheckStartDate).Result;
                                if (Dt.Rows.Count > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(),
                                      "show alert", "alert('You Are Entered Invalid Contract Start Date.Start Date Should Not Be Interval of the Previous Contracts Start and End Dates  Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                                    return;
                                }
                            }
                        }

                    }


                }


                #endregion  End Code For Check The Contract Start Date Entered Or Not  as on [18-10-2013]

                #region     Begin Code For Check The Contract End Date Enetered Or Not  as on [18-10-2013]
                if (txtEndingDate.Text.Trim().Length == 0)
                {
                    lblMsg.Text = "Please fill End date.";
                    //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please fill End date.');", true);
                    return;
                }

                if (txtEndingDate.Text.Trim().Length > 0)
                {
                    testDate = GlobalData.Instance.CheckEnteredDate(txtEndingDate.Text);
                    if (testDate > 0)
                    {
                        lblMsg.Text = "You Are Entered Invalid Contract End Date.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990";
                        // ScriptManager.RegisterStartupScript(this, GetType(),
                        //"show alert", "alert('You Are Entered Invalid Contract End Date.Date Format Should be [DD/MM/YYYY].Ex.01/01/1990');", true);
                        return;
                    }

                }



                #endregion  End Code For Check The Contract End Date Enetered Or Not as on [18-10-2013]

                #region     Begin Code For Check The Selected Dates are Valid Or Not  as on [18-10-2013]
                if (txtStartingDate.Text.Trim().Length != 0 && txtEndingDate.Text.Trim().Length != 0)
                {
                    DateTime Dtstartdate = DateTime.Parse(txtStartingDate.Text, CultureInfo.GetCultureInfo("en-gb"));
                    DateTime DtEnddate = DateTime.Parse(txtEndingDate.Text, CultureInfo.GetCultureInfo("en-gb"));


                    if (Dtstartdate >= DtEnddate)
                    {
                        lblMsg.Text = "Invalid Contract End Date . Contract End Date Always Should Be Greater Than To Start Date.";
                        return;
                    }
                }
                #endregion  End Code For Check Selected Dates are Valid Or Not   as on [18-10-2013]

                #region     Begin Code For Check The Lampsum if Lampsum Selected  as on [18-10-2013]
                if (RadioLumpsum.Checked)
                {
                    if (txtlampsum.Text.Trim().Length == 0)
                    {
                        lblMsg.Text = "Please Enter The Lampsum Amount.";
                        return;
                    }
                }

                #endregion  End Code For Check The Lampsum if Lampsum Selected    as on [18-10-2013]

                #region     Begin Code For Check The Service Charge if Service Charge Yes Selected  as on [18-10-2013]
                if (radioyes.Checked)
                {
                    if (txtservicecharge.Text.Trim().Length == 0)
                    {
                        lblMsg.Text = "Please Enter The Service Charge.";
                        //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Enter The Service Charge.');", true);
                        return;
                    }
                }

                #endregion  End Code For Check The Service Charge if Service Charge Yes Selected    as on [18-10-2013]

                #endregion  Begin Code For Validations As on [18-10-2013]

                if (rdbGSTSplYes.Checked == true && ddlGSTSplPer.SelectedIndex == 0)
                {
                    lblMsg.Text = "Please Select GST Spl Per.";
                    return;
                }

                #region  Begin Code For Declaring Variables as on [18-10-2013]

                #region  Begin Code For Variable Declaration Which is Stored into Contracts Table as on [18-10-2013]

                #region  Begin Code For V-D   (1) to (5)  : Ref Clientid To ContractID

                var ClientId = "";
                var ContractStartDate = "01/01/1900";
                var ContractEndDate = "01/01/1900";
                var BGAmount = "0";
                var ContractId = "";
                


                #endregion  End Code For V-D   (1) to (5)  : Ref Clientid To ContractID

                #region  Begin Code For V-D   (6) to (10)  : Ref Security Deposit To Machinary Cost Per Month

                var SecurityDeposit = "0";
                var TypeOfWork = "";
                var MaterialCostPerMonth = "0";
                var ValidityDate = "01/01/1900";
                var MachinaryCostPerMonth = "0";

                #endregion  End Code For V-D   (6) to (10)  : Ref Security Deposit To Machinary Cost Per Month

                #region  Begin Code For V-D   (11) to (15)  : Ref EMD Value To PerFormance Guarantee

                var EMDValue = "0";
                var PaymentType = "0";
                var WageAct = "0";
                var PayLumpsum = "0";
                var PerformanceGuaranty = "0";
                var Grandtotwroff = 0;

                if (Chkgrandtotwroff.Checked)
                {

                    Grandtotwroff = 1;
                }

                #endregion  End Code For V-D   (11) to (15)  : Ref EMD Value To PerFormance Guarantee

                #region  Begin Code For V-D     : Ref PF To ESI On OT

                var PF = "0";
                var PFFrom = 0;
                var PFonOT = 0;
                //new variables for PFon

                var pfonBasic = 0; var pfonDA = 0; var pfonHRA = 0; var pfonConv = 0; var pfonMedicalAllw = 0; var pfonFoodAllw = 0; var pfonSiteAllw = 0; var pfonSpecialAllw = 0; var pfonOA = 0; var pfonWA = 0; var pfonGunAllw = 0; var pfonFireAllw = 0; var pfonBonus = 0; var pfonGratuity = 0; var pfonLA = 0; var pfonOTRate = 0; var pfonESIPayrate = 0; var pfonPFPayrate = 0; var pfonCCA = 0; var pfonNFHS = 0; var pfonRC = 0; var pfonPLAmount = 0; var pfonTLAmount = 0; var pfonServicecharge = 0; var pfonNHSRate = 0; var pfonWoRate = 0; var pfonTravelAllw = 0; var pfonOTHrs = 0; var pfonPerformanceAllw = 0; var pfonMobileAllw = 0; var pfonUniformCharges = 0; var pfonServiceWeightage = 0;

                //end 

                //new variables for ESIon

                var ESIonBasic = 0; var ESIonDA = 0; var ESIonHRA = 0; var ESIonConv = 0; var ESIonMedicalAllw = 0; var ESIonFoodAllw = 0; var ESIonSiteAllw = 0; var ESIonSpecialAllw = 0; var ESIonOA = 0; var ESIonWA = 0; var ESIonGunAllw = 0; var ESIonFireAllw = 0; var ESIonBonus = 0; var ESIonGratuity = 0; var ESIonLA = 0; var ESIonOTRate = 0; var ESIonESIPayrate = 0; var ESIonPFPayrate = 0; var ESIonCCA = 0; var ESIonNFHS = 0; var ESIonRC = 0; var ESIonPLAmount = 0; var ESIonTLAmount = 0; var ESIonServicecharge = 0; var ESIonNHSRate = 0; var ESIonWoRate = 0; var ESIonTravelAllw = 0; var ESIonOTHrs = 0; var ESIonPerformanceAllw = 0; var ESIonMobileAllw = 0; var ESIonUniformCharges = 0; var ESIonServiceWeightage = 0;

                //end 


                var ESI = "0";
                var ESIFrom = 0;
                var ESIonOt = 0;

                var Pflimit = "0";
                var Esilimit = "0";
                var Bpf = 0;
                var Besi = 0;
                var RelChrg = 0;

                #endregion  End Code For V-D     : Ref PF To ESI On OT

                #region    Begin Code For V-D     : Ref    Servicharge  Yes To   Service Chagre Amount
                var ServiceChargeType = 0;
                var ServiceCharge = "0";
                var BillDates = 0;
                var ServiceDesc = "";
                var PaySheetDates = 0;
                var WageType = 0;
                var ProfTax = 0;
                var SProfTax = 0;
                #endregion   End  Code For V-D     : Ref    Servicharge  Yes To   Service Chagre Amount

                #region    Begin Code For V-D     : Ref    ServiceTaxType To   TL No

                var ServiceTaxType = 0;
                var IncludeST = 0;
                var ServiceTax75 = 0;
                var OTPersent = 0;
                var OWF = "";
                var AdminCharges = "";
                var OTAmounttype = 0;
                var Description = "";
                var ContractDescription = "";
                var otsalaryratecheck = 0;
                var otsalaryrat = "0";
                var ojt = 0;
                var PFEmpr = 0;
                var ESIEmpr = 0;
                var TL = 0;
                var TLNo = "0";

                #endregion   End  Code For V-D     : Ref       ServiceTaxType To   Description

                #region    Begin Code For V-D     : Ref    New Field add in Contract on 29/03/2014 by venkat

                float Tds = 0;
                var Pono = "";
                var PoDate = "";
                var ReceiptExpectedDate = 0;
                var Staxonservicecharge = 0;
                var SCOnPFESIEmpr = 0;
                var Lumpsumtext = "";
                var LumpsumHSNo = "0";
                var TDSon = 0;

                #endregion   End  Code For V-D     : Ref       New Field add in Contract on 29/03/2014 by venkat

                #region Begin Code for Esi branche adding as on 02/08/2014
                var Esibranch = "0";
                var pdfs = 0;
                var TypeForBillNo = 0;
                var WithRoundoff = 0;
                var BillFromPayhsheetDuties = 0;
                var WagesCalnOn = 0;
                var PTOn = 0;
                string IndNoOfOts = "0";
                var NoUniform = 0;
                var NoSalAdv = 0;
                var NoLWF = 0;
                var NoRegFee = 0;

                if (ddlIndNoOfOtsPaysheet.SelectedIndex == 0)
                {
                    IndNoOfOts = "99";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 1)
                {
                    IndNoOfOts = "0";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 2)
                {
                    IndNoOfOts = "1";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 3)
                {
                    IndNoOfOts = "2";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 4)
                {
                    IndNoOfOts = "3";
                }

                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 5)
                {
                    IndNoOfOts = "4";
                }

                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 6)
                {
                    IndNoOfOts = "5";
                }

                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 7)
                {
                    IndNoOfOts = "6";
                }

                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 8)
                {
                    IndNoOfOts = "7";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex == 9)
                {
                    IndNoOfOts = "8";
                }
                else if (ddlIndNoOfOtsPaysheet.SelectedIndex > 9)
                {
                    IndNoOfOts = ddlIndNoOfOtsPaysheet.SelectedValue;
                }


                string IndNoOfDays = "0";

                if (ddlIndNoOfDays.SelectedIndex == 0)
                {
                    IndNoOfDays = "99";
                }
                else if (ddlIndNoOfDays.SelectedIndex == 1)
                {
                    IndNoOfDays = "0";
                }
                else if (ddlIndNoOfDays.SelectedIndex == 2)
                {
                    IndNoOfDays = "1";
                }
                else if (ddlIndNoOfDays.SelectedIndex == 3)
                {
                    IndNoOfDays = "2";
                }
                else if (ddlIndNoOfDays.SelectedIndex == 4)
                {
                    IndNoOfDays = "3";
                }

                else if (ddlIndNoOfDays.SelectedIndex == 5)
                {
                    IndNoOfDays = "4";
                }

                else if (ddlIndNoOfDays.SelectedIndex == 6)
                {
                    IndNoOfDays = "5";
                }

                else if (ddlIndNoOfDays.SelectedIndex == 7)
                {
                    IndNoOfDays = "6";
                }

                else if (ddlIndNoOfDays.SelectedIndex == 8)
                {
                    IndNoOfDays = "7";
                }
                else if (ddlIndNoOfDays.SelectedIndex == 9)
                {
                    IndNoOfDays = "8";
                }
                else if (ddlIndNoOfDays.SelectedIndex > 9)
                {
                    IndNoOfDays = ddlIndNoOfDays.SelectedValue;
                }

                #endregion
                #region Gst
                var CGST = 0;
                var SGST = 0;
                var IGST = 0;
                var Cess1 = 0;
                var Cess2 = 0;
                var GSTLineItem = 0;
                var GSTSplCheck = "N";
                var GSTSplPer = "0";
                #endregion Gst

                #region for inv headings

                var InvDescription = "";
                var InvNoOfEmps = "";
                var InvNoofDuties = "";
                var InvPayrate = "";
                var InvAmount = "";
                var InvMonthDays = "";
                var InvSacCode = "";
                var InvUnitPrice = "";
                var InvDescriptionVisibility = "N";
                var InvNoOfEmpsVisibility = "N";
                var InvNoofDutiesVisibility = "N";
                var InvPayrateVisibility = "N";
                var InvAmountVisibility = "N";

                var InvMonthDaysVisibility = "N";
                var InvSacCodeVisibility = "N";
                var InvUnitPriceVisible = "N";

                #endregion

                #region begin code for RCM  and RCMText
                var RCM = 0;
                var RCMText = string.Empty;
                #endregion

                #region Begin code For Stored Procedure related Variables declaration as on [18-10-2013]
                Hashtable HtContracts = new Hashtable();
                string SPName = "";
                var IRecordStatus = 0;
                #endregion  End code For Stored Procedure related Variables declaration as on [18-10-2013]

                #endregion End  Code For Variable Declaration Which is Stored into Contracts Table as on [18-10-2013]

                #endregion End Code For Declaring Variables as on [18-10-2013]

                #region  Begin Code For Assign Values to The Variables as on [18-10-2013]

                #region Begin Code For A-V (1) to (5)  Ref : ClientId To ConractID

                if (ContractType == "Clone")
                {
                    ClientId = ddlClientidNotincontract.SelectedValue;
                    if (ddlClientidNotincontract.SelectedIndex > 0)
                    {
                        CloneContractidautogenrate();
                        ContractId = txtclonecontractid.Text;
                    }
                }
                else
                {
                    ClientId = txtClientID.Text;
                    ContractId = txtcontractid.Text;

                }

                ContractStartDate = Timings.Instance.CheckDateFormat(txtStartingDate.Text);
                ContractEndDate = Timings.Instance.CheckDateFormat(txtEndingDate.Text);

                BGAmount = txtBGAmount.Text;

                #endregion End Code For A-V (1) to (5)  Ref :ClientID To ContractID

                #region Begin Code For A-V (6) to (10)  Ref : Security Deposit To Machinary Cose Per Month
                SecurityDeposit = txtSecurityDeposit.Text;


                TypeOfWork = ddltypeofwork.SelectedValue;




                MaterialCostPerMonth = txtMaterial.Text;
                if (txtValidityDate.Text.Trim().Length != 0)
                {
                    //ValidityDate = DateTime.Parse(txtValidityDate.Text, CultureInfo.GetCultureInfo("en-gb")).ToString();
                    ValidityDate = Timings.Instance.CheckDateFormat(txtValidityDate.Text);

                }

                MachinaryCostPerMonth = txtMachinary.Text;

                #endregion End Code For A-V (6) to (10)  Ref : Security Deposit To Machinary Cose Per Month

                #region Begin Code For A-V (11) to (15)  Ref : EMD Value To PerFormance Guarantee

                EMDValue = txtEMDValue.Text;
                if (RadioLumpsum.Checked)
                {
                    PaymentType = "1";
                    if (txtLumpsumtext.Text.Trim().Length > 0)
                    {
                        Lumpsumtext = txtLumpsumtext.Text;
                    }
                }

                WageAct = txtWAWA.Text;
                if (RadioLumpsum.Checked)
                    PayLumpsum = txtlampsum.Text.Trim();

                LumpsumHSNo = ddlLumpsumHSNNo.SelectedValue;

                PerformanceGuaranty = txtPerGurante.Text;

                #endregion End Code For A-V (11) to (15)  Ref : EMD Value To PerFormance Guarantee

                #region Begin Code For A-V   Ref : Ref PF To ESI On OT

                if (TxtPf.Text.Trim().Length > 0)
                {
                    PF = TxtPf.Text;
                }

                PFFrom = DdlPf.SelectedIndex;

                //if (checkPFonOT.Checked)
                //    PFonOT = 1;

                //new code for pt on check boxes 

                if (ChkpfonBasic.Checked)
                    pfonBasic = 1;

                if (ChkpfonDA.Checked)
                    pfonDA = 1;

                if (ChkpfonHRA.Checked)
                    pfonHRA = 1;

                if (ChkpfonConv.Checked)
                    pfonConv = 1;

                if (ChkpfonMedicalAllw.Checked)
                    pfonMedicalAllw = 1;



                if (ChkpfonFoodAllw.Checked)
                    pfonFoodAllw = 1;

                if (ChkpfonSiteAllw.Checked)
                    pfonSiteAllw = 1;

                if (ChkpfonSpecialAllw.Checked)
                    pfonSpecialAllw = 1;

                if (ChkpfonOA.Checked)
                    pfonOA = 1;

                if (ChkpfonWA.Checked)
                    pfonWA = 1;

                if (ChkpfonGunAllw.Checked)
                    pfonGunAllw = 1;

                if (ChkpfonFireAllw.Checked)
                    pfonFireAllw = 1;

                if (ChkpfonBonus.Checked)
                    pfonBonus = 1;

                if (ChkpfonGratuity.Checked)
                    pfonGratuity = 1;


                if (ChkpfonLA.Checked)
                    pfonLA = 1;

                if (ChkpfonOTRate.Checked)
                    pfonOTRate = 1;

                if (ChkpfonESIPayrate.Checked)
                    pfonESIPayrate = 1;

                if (ChkpfonPFPayrate.Checked)
                    pfonPFPayrate = 1;

                if (ChkpfonCCA.Checked)
                    pfonCCA = 1;

                if (ChkpfonNFHS.Checked)
                    pfonNFHS = 1;

                if (ChkpfonRC.Checked)
                    pfonRC = 1;

                if (ChkpfonPLAmount.Checked)
                    pfonPLAmount = 1;

                if (ChkpfonTLAmount.Checked)
                    pfonTLAmount = 1;

                if (ChkpfonServicecharge.Checked)
                    pfonServicecharge = 1;

                if (ChkpfonNHSRate.Checked)
                    pfonNHSRate = 1;

                if (ChkpfonWoRate.Checked)
                    pfonWoRate = 1;


                if (ChkpfonTravelAllw.Checked)
                    pfonTravelAllw = 1;

                if (ChkpfonOTHrs.Checked)
                    pfonOTHrs = 1;

                if (ChkpfonPerformanceAllw.Checked)
                    pfonPerformanceAllw = 1;

                if (ChkpfonMobileAllw.Checked)
                    pfonMobileAllw = 1;

                if (ChkpfonUniformCharges.Checked)
                    pfonUniformCharges = 1;

                if (ChkpfonServiceWeightage.Checked)
                    pfonServiceWeightage = 1;


                //new code End  for pt on check boxes 


                //new code for pt on check boxes 

                if (ChkESIonBasic.Checked)
                    ESIonBasic = 1;

                if (ChkESIonDA.Checked)
                    ESIonDA = 1;

                if (ChkESIonHRA.Checked)
                    ESIonHRA = 1;

                if (ChkESIonConv.Checked)
                    ESIonConv = 1;

                if (ChkESIonMedicalAllw.Checked)
                    ESIonMedicalAllw = 1;



                if (ChkESIonFoodAllw.Checked)
                    ESIonFoodAllw = 1;

                if (ChkESIonSiteAllw.Checked)
                    ESIonSiteAllw = 1;

                if (ChkESIonSpecialAllw.Checked)
                    ESIonSpecialAllw = 1;

                if (ChkESIonOA.Checked)
                    ESIonOA = 1;

                if (ChkESIonWA.Checked)
                    ESIonWA = 1;

                if (ChkESIonGunAllw.Checked)
                    ESIonGunAllw = 1;

                if (ChkESIonFireAllw.Checked)
                    ESIonFireAllw = 1;

                if (ChkESIonBonus.Checked)
                    ESIonBonus = 1;

                if (ChkESIonGratuity.Checked)
                    ESIonGratuity = 1;


                if (ChkESIonLA.Checked)
                    ESIonLA = 1;

                if (ChkESIonOTRate.Checked)
                    ESIonOTRate = 1;

                if (ChkESIonESIPayrate.Checked)
                    ESIonESIPayrate = 1;

                if (ChkESIonPFPayrate.Checked)
                    ESIonPFPayrate = 1;

                if (ChkESIonCCA.Checked)
                    ESIonCCA = 1;

                if (ChkESIonNFHS.Checked)
                    ESIonNFHS = 1;

                if (ChkESIonRC.Checked)
                    ESIonRC = 1;

                if (ChkESIonPLAmount.Checked)
                    ESIonPLAmount = 1;

                if (ChkESIonTLAmount.Checked)
                    ESIonTLAmount = 1;

                if (ChkESIonServicecharge.Checked)
                    ESIonServicecharge = 1;

                if (ChkESIonNHSRate.Checked)
                    ESIonNHSRate = 1;

                if (ChkpfonWoRate.Checked)
                    ESIonWoRate = 1;


                if (ChkESIonTravelAllw.Checked)
                    ESIonTravelAllw = 1;

                if (ChkESIonOTHrs.Checked)
                    ESIonOTHrs = 1;

                if (ChkESIonPerformanceAllw.Checked)
                    ESIonPerformanceAllw = 1;

                if (ChkESIonMobileAllw.Checked)
                    ESIonMobileAllw = 1;

                if (ChkESIonUniformCharges.Checked)
                    ESIonUniformCharges = 1;

                if (ChkESIonServiceWeightage.Checked)
                    ESIonServiceWeightage = 1;


                //new code End  for pt on check boxes 


                PFonOT = ddlpfon.SelectedIndex;
                if (TxtEsi.Text.Trim().Length > 0)
                {
                    ESI = TxtEsi.Text;
                }
                ESIFrom = DdlEsi.SelectedIndex;

                // if (checkESIonOT.Checked)
                //    ESIonOt = 1;
                ESIonOt = ddlesion.SelectedIndex;

                if (Chkpf.Checked)
                    Bpf = 1;

                if (ChkEsi.Checked)
                    Besi = 1;

                if (txtPfLimit.Text.Trim().Length > 0)
                    Pflimit = txtPfLimit.Text;
                if (txtEsiLimit.Text.Trim().Length > 0)
                    Esilimit = txtEsiLimit.Text;
                if (chkrc.Checked)
                    RelChrg = 1;


                #endregion End Code For A-V   Ref : Ref PF To ESI On OT

                #region Begin Code For A-V   Ref : Ref  ServiceChargeType  To SProfTax

                if (radioyes.Checked)
                {
                    if (RadioPercent.Checked)
                    {
                        ServiceCharge = txtservicecharge.Text.Trim();
                        ServiceChargeType = 0;
                        ServiceDesc = txtservicedesc.Text.Trim();
                    }
                    else
                    {
                        ServiceCharge = txtservicecharge.Text.Trim();
                        ServiceChargeType = 1;
                        ServiceDesc = txtservicedesc.Text.Trim();
                    }

                    if (chkStaxonservicecharge.Checked)
                    {
                        Staxonservicecharge = 1;
                    }

                    if (chksconpfesi.Checked)
                    {
                        SCOnPFESIEmpr = 1;

                    }

                }

                //if (RadioStartDate.Checked == true)
                //    BillDates = 1;
                BillDates = ddlbilldates.SelectedIndex;
                PaySheetDates = ddlPaySheetDates.SelectedIndex;

                if (RadioCompany.Checked)
                {
                    WageType = 0;
                }
                else if (RadioClient.Checked)
                {
                    WageType = 1;
                }
                else if (RadioSpecial.Checked)
                {
                    WageType = 2;
                }
                else if (RadioIndividual.Checked)
                {
                    WageType = 3;
                }
                else if (RadioBoth.Checked)
                {
                    WageType = 4;
                }

                if (chkProfTax.Checked)
                    ProfTax = 1;

                if (chkspt.Checked)
                    SProfTax = 1;

                #endregion End Code For A-V   Ref : Ref  ServiceChargeType  To SProfTax

                #region Begin Code For A-V   Ref : Ref  ServiceTaxType  To TL No

                if (RadioWithoutST.Checked)
                {
                    ServiceTaxType = 1;
                }

                if (CheckIncludeST.Checked)
                {
                    IncludeST = 1;
                }

                if (Check75ST.Checked)
                {
                    ServiceTax75 = 1;
                }

                if (DdlOt.SelectedIndex == 0)
                    OTPersent = 100;
                else
                    OTPersent = 200;

                OWF = txtOWF.Text;
                AdminCharges = txtadmincharges.Text;
                if (radiootspecial.Checked)
                {
                    OTAmounttype = 1;
                }
                Description = txtdescription.Text.Trim();
                ContractDescription = TxtContractDescription.Text;

                if (chkotsalaryrate.Checked)
                {
                    otsalaryratecheck = 1;
                    otsalaryrat = txtotsalaryrate.Text;
                }
                if (chkojt.Checked)
                {
                    ojt = 1;
                }
                if (ChkPFEmpr.Checked)
                {
                    PFEmpr = 1;
                }
                if (ChkESIEmpr.Checked)
                {
                    ESIEmpr = 1;
                }

                if (chktl.Checked)
                {
                    TL = 1;
                    TLNo = txttlamt.Text;
                }


                #endregion End Code For A-V   Ref : Ref  ServiceTaxType  To Description


                #region Begin Code For A-V   Ref : Ref  Tds  To Expect date on 29/03/2014 by venkat

                if (txtTds.Text.Trim().Length > 0)
                {
                    Tds = float.Parse(txtTds.Text);
                }

                if (txtPono.Text.Trim().Length > 0)
                {
                    Pono = txtPono.Text;
                }
                //PoDate = Timings.Instance.CheckDateFormat(txtPoDate.Text);
                if (txtPoDate.Text.Trim().Length > 0)
                {
                    PoDate = txtPoDate.Text;

                }

                if (txtExpectdateofreceipt.Text.Trim().Length > 0)
                {
                    ReceiptExpectedDate = int.Parse(txtExpectdateofreceipt.Text);
                }

                TDSon = ddlTDSon.SelectedIndex;

                #endregion End Code For A-V   Ref : Ref   Tds  To Expecte date

                #region Begin Code for Esi branche adding as on 02/08/2014

                if (ddlEsibranch.SelectedIndex > 0)
                {
                    Esibranch = ddlEsibranch.SelectedValue;
                }
                string PFBranch = "";
                if (ddlPFbranch.SelectedIndex > 0)
                {
                    PFBranch = ddlPFbranch.SelectedValue;
                }

                if (Chkpdfs.Checked)
                {

                    pdfs = 1;
                }
                if (ChkWithRoundoff.Checked)
                {

                    WithRoundoff = 1;
                }

                if (ChkbillfromPaysheetduties.Checked)
                {

                    BillFromPayhsheetDuties = 1;
                }

                if (chkNoUnif.Checked == true)
                {
                    NoUniform = 1;
                }
                else
                {
                    NoUniform = 0;
                }
                if (chkNoSal.Checked == true)
                {
                    NoSalAdv = 1;
                }
                else
                {
                    NoSalAdv = 0;
                }

                if (chkNoLWF.Checked == true)
                {
                    NoLWF = 1;
                }
                else
                {
                    NoLWF = 0;
                }

                if (chkNoRegFee.Checked == true)
                {
                    NoRegFee = 1;
                }
                else
                {
                    NoRegFee = 0;
                }

                WagesCalnOn = ddlWagesCalnOn.SelectedIndex;
                PTOn = ddlPTOn.SelectedIndex;
                #endregion

                #region for Gst


                if (RdbSGST.Checked)
                {
                    SGST = 1;
                    CGST = 1;
                }

                if (RdbIGST.Checked)
                {
                    IGST = 1;
                }

                if (chkCess1.Checked)
                {
                    Cess1 = 1;
                }

                if (chkCess2.Checked)
                {
                    Cess2 = 1;
                }

                if (chkGSTLineItem.Checked)
                {
                    GSTLineItem = 1;
                }


                if (rdbGSTSplYes.Checked == true)
                {
                    GSTSplCheck = "Y";
                    GSTSplPer = ddlGSTSplPer.SelectedValue;
                }
                else
                {
                    GSTSplCheck = "N";
                    GSTSplPer = "0";
                }



                #endregion For Gst


                #endregion   End  Code For Assign Values to The Variables as on [18-10-2013]

                #region for invoice headings

                InvDescription = TxtInvDescription.Text;
                InvNoOfEmps = txtInvNoofEmployees.Text;
                InvPayrate = txtInvPayrate.Text;
                InvNoofDuties = txtInvNoofDuties.Text;
                InvAmount = txtInvAmount.Text;
                InvUnitPrice = txtInvUnitPrice.Text;

                InvMonthDays = txtInvmonthdays.Text;
                InvSacCode = txtInvsaccode.Text;

                if (chkInvDesc.Checked)
                {
                    InvDescriptionVisibility = "Y";
                }

                if (chkInvNoofemp.Checked)
                {
                    InvNoOfEmpsVisibility = "Y";
                }

                if (chkInvNoofduties.Checked)
                {
                    InvNoofDutiesVisibility = "Y";
                }

                if (chkInvPayrate.Checked)
                {
                    InvPayrateVisibility = "Y";
                }

                if (chkInvAmount.Checked)
                {
                    InvAmountVisibility = "Y";
                }

                if (chkInvSaccode.Checked)
                {
                    InvSacCodeVisibility = "Y";
                }

                if (chkInvMonthDays.Checked)
                {
                    InvMonthDaysVisibility = "Y";
                }

                if (chkInvUnitPrice.Checked)
                {
                    InvUnitPriceVisible = "Y";
                }
                #endregion for invoice headings

                #region for RCM and RCM Text
                if (chkrcm.Checked)
                {
                    RCM = 1;
                    RCMText = txtrcmtext.Text;
                }

                #endregion for RCM

                #region Begin Code For Hash Table/Sp Parameters As on [18-10-2013]
                #region  Begin Code For H-S-Parameters   (1) to (5)  : Ref Clientid To ContractID

                HtContracts.Add("@ClientId", ClientId);
                HtContracts.Add("@ContractStartDate", ContractStartDate);
                HtContracts.Add("@ContractEndDate", ContractEndDate);
                HtContracts.Add("@BGAmount", BGAmount);
                HtContracts.Add("@ContractId", ContractId);

                #endregion  End Code For  H-S-Parameters   (1) to (5)  : Ref Clientid To ContractID

                #region  Begin Code For H-S-Parameters    (6) to (10)  : Ref Security Deposit To Machinary Cost Per Month

                HtContracts.Add("@SecurityDeposit", SecurityDeposit);
                HtContracts.Add("@TypeOfWork", TypeOfWork);
                HtContracts.Add("@MaterialCostPerMonth", MaterialCostPerMonth);
                HtContracts.Add("@ValidityDate", ValidityDate);
                HtContracts.Add("@MachinaryCostPerMonth", MachinaryCostPerMonth);

                #endregion  End Code For H-S-Parameters    (6) to (10)  : Ref Security Deposit To Machinary Cost Per Month

                #region  Begin Code For H-S-Parameters    (11) to (15)  : Ref EMD Value To PerFormance Guarantee

                HtContracts.Add("@EMDValue", EMDValue);
                HtContracts.Add("@PaymentType", PaymentType);
                HtContracts.Add("@WageAct", WageAct);
                HtContracts.Add("@PayLumpsum", PayLumpsum);
                HtContracts.Add("@PerformanceGuaranty", PerformanceGuaranty);

                #endregion  End Code For H-S-Parameters    (11) to (15)  : Ref EMD Value To PerFormance Guarantee

                #region  Begin Code For H-S-Parameters     : Ref PF To ESI On OT

                HtContracts.Add("@PF", PF);
                HtContracts.Add("@PFFrom", PFFrom);
                HtContracts.Add("@PFonOT", PFonOT);
                HtContracts.Add("@ESI", ESI);
                HtContracts.Add("@ESIFrom", ESIFrom);
                HtContracts.Add("@ESIonOt", ESIonOt);


                #endregion  End Code For H-S-Parameters      : Ref PF To ESI On OT

                #region For Code For H-S-Parameters      : Ref PFOn To ESI On

                HtContracts.Add("@pfonBasic", pfonBasic);
                HtContracts.Add("@pfonDA", pfonDA);
                HtContracts.Add("@pfonHRA", pfonHRA);
                HtContracts.Add("@pfonConv", pfonConv);
                HtContracts.Add("@pfonMedicalAllw", pfonMedicalAllw);
                HtContracts.Add("@pfonFoodAllw", pfonFoodAllw);
                HtContracts.Add("@pfonSiteAllw", pfonSiteAllw);
                HtContracts.Add("@pfonSpecialAllw", pfonSpecialAllw);
                HtContracts.Add("@pfonOA", pfonOA);
                HtContracts.Add("@pfonWA", pfonWA);
                HtContracts.Add("@pfonGunAllw", pfonGunAllw);
                HtContracts.Add("@pfonFireAllw", pfonFireAllw);
                HtContracts.Add("@pfonBonus", pfonBonus);
                HtContracts.Add("@pfonGratuity", pfonGratuity);
                HtContracts.Add("@pfonLA", pfonLA);
                HtContracts.Add("@pfonOTRate", pfonOTRate);
                HtContracts.Add("@pfonESIPayrate", pfonESIPayrate);
                HtContracts.Add("@pfonPFPayrate", pfonPFPayrate);
                HtContracts.Add("@pfonCCA", pfonCCA);
                HtContracts.Add("@pfonNFHS", pfonNFHS);
                HtContracts.Add("@pfonRC", pfonRC);
                HtContracts.Add("@pfonPLAmount", pfonPLAmount);
                HtContracts.Add("@pfonTLAmount", pfonTLAmount);
                HtContracts.Add("@pfonServicecharge", pfonServicecharge);
                HtContracts.Add("@pfonNHSRate", pfonNHSRate);
                HtContracts.Add("@pfonWoRate", pfonWoRate);
                HtContracts.Add("@pfonTravelAllw", pfonTravelAllw);
                HtContracts.Add("@pfonOTHrs", pfonOTHrs);
                HtContracts.Add("@pfonPerformanceAllw", pfonPerformanceAllw);
                HtContracts.Add("@pfonMobileAllw", pfonMobileAllw);
                HtContracts.Add("@pfonUniformCharges", pfonUniformCharges);
                HtContracts.Add("@pfonServiceWeightage", pfonServiceWeightage);


                HtContracts.Add("@ESIonBasic", ESIonBasic);
                HtContracts.Add("@ESIonDA", ESIonDA);
                HtContracts.Add("@ESIonHRA", ESIonHRA);
                HtContracts.Add("@ESIonConv", ESIonConv);
                HtContracts.Add("@ESIonMedicalAllw", ESIonMedicalAllw);
                HtContracts.Add("@ESIonFoodAllw", ESIonFoodAllw);
                HtContracts.Add("@ESIonSiteAllw", ESIonSiteAllw);
                HtContracts.Add("@ESIonSpecialAllw", ESIonSpecialAllw);
                HtContracts.Add("@ESIonOA", ESIonOA);
                HtContracts.Add("@ESIonWA", ESIonWA);
                HtContracts.Add("@ESIonGunAllw", ESIonGunAllw);
                HtContracts.Add("@ESIonFireAllw", ESIonFireAllw);
                HtContracts.Add("@ESIonBonus", ESIonBonus);
                HtContracts.Add("@ESIonGratuity", ESIonGratuity);
                HtContracts.Add("@ESIonLA", ESIonLA);
                HtContracts.Add("@ESIonOTRate", ESIonOTRate);
                HtContracts.Add("@ESIonESIPayrate", ESIonESIPayrate);
                HtContracts.Add("@ESIonPFPayrate", ESIonPFPayrate);
                HtContracts.Add("@ESIonCCA", ESIonCCA);
                HtContracts.Add("@ESIonNFHS", ESIonNFHS);
                HtContracts.Add("@ESIonRC", ESIonRC);
                HtContracts.Add("@ESIonPLAmount", ESIonPLAmount);
                HtContracts.Add("@ESIonTLAmount", ESIonTLAmount);
                HtContracts.Add("@ESIonServicecharge", ESIonServicecharge);
                HtContracts.Add("@ESIonNHSRate", ESIonNHSRate);
                HtContracts.Add("@ESIonWoRate", ESIonWoRate);
                HtContracts.Add("@ESIonTravelAllw", ESIonTravelAllw);
                HtContracts.Add("@ESIonOTHrs", ESIonOTHrs);
                HtContracts.Add("@ESIonPerformanceAllw", ESIonPerformanceAllw);
                HtContracts.Add("@ESIonMobileAllw", ESIonMobileAllw);
                HtContracts.Add("@ESIonUniformCharges", ESIonUniformCharges);
                HtContracts.Add("@ESIonServiceWeightage", ESIonServiceWeightage);

                #endregion For Code For H-S-Parameters      : Ref PFOn To ESI On

                #region    Begin Code For H-S-Parameters     : Ref    Servicharge  Yes To   Service Chagre Amount

                HtContracts.Add("@ServiceChargeType", ServiceChargeType);
                HtContracts.Add("@ServiceCharge", ServiceCharge);
                HtContracts.Add("@ServiceChargeText", ServiceDesc);
                HtContracts.Add("@BillDates", BillDates);
                HtContracts.Add("@PaySheetDate", PaySheetDates);
                HtContracts.Add("@WageType", WageType);
                HtContracts.Add("@ProfTax", ProfTax);
                HtContracts.Add("@SProfTax", SProfTax);

                #endregion   End  Code For   H-S-Parameters    : Ref    Servicharge  Yes To   Service Chagre Amount


                #region    Begin Code For H-S-Parameters    : Ref    ServiceTaxType To   TL No

                HtContracts.Add("@ServiceTaxType", ServiceTaxType);
                HtContracts.Add("@IncludeST", IncludeST);
                HtContracts.Add("@ServiceTax75", ServiceTax75);
                HtContracts.Add("@OTPersent", OTPersent);
                HtContracts.Add("@OWF", OWF);
                HtContracts.Add("@AdminCharges", AdminCharges);
                HtContracts.Add("@OTAmounttype", OTAmounttype);
                HtContracts.Add("@Description", Description);
                HtContracts.Add("@ContractDescription", ContractDescription);
                HtContracts.Add("@otsalaryratecheck", otsalaryratecheck);
                HtContracts.Add("@otsalaryrat", otsalaryrat);
                HtContracts.Add("@ojt", ojt);
                HtContracts.Add("@PFEmpr", PFEmpr);
                HtContracts.Add("@ESIEmpr", ESIEmpr);
                HtContracts.Add("@tl", TL);
                HtContracts.Add("@tlno", TLNo);
                HtContracts.Add("@PFLimit", Pflimit);
                HtContracts.Add("@ESILimit", Esilimit);
                HtContracts.Add("@Bpf", Bpf);
                HtContracts.Add("@Besi", Besi);
                HtContracts.Add("@RelChrg", RelChrg);

                #endregion   End  Code For H-S-Parameters    : Ref       ServiceTaxType To   Description


                #region    Begin Code For H-S-Parameters    : Ref    Tds To   Lumpsumtext on 29/03/2014 by venkat

                HtContracts.Add("@Tds", Tds);
                HtContracts.Add("@TDSon", TDSon);
                HtContracts.Add("@Pono", Pono);
                HtContracts.Add("@PoDate", PoDate);
                HtContracts.Add("@ReceiptExpectedDate", ReceiptExpectedDate);
                HtContracts.Add("@Staxonservicecharge", Staxonservicecharge);
                HtContracts.Add("@SCOnPFESIEmpr", SCOnPFESIEmpr);
                HtContracts.Add("@Lumpsumtext", Lumpsumtext);
                HtContracts.Add("@LumpsumHSNNo", LumpsumHSNo);

                #endregion   End  Code For H-S-Parameters    : Ref        Tds To   Lumpsumtext on 29/03/2014 by venkat


                HtContracts.Add("@Esibranch", Esibranch);
                HtContracts.Add("@PFBranch", PFBranch);

                HtContracts.Add("@pdfs", pdfs);
                HtContracts.Add("@WithRoundoff", WithRoundoff);
                HtContracts.Add("@BillFromPayhsheetDuties", BillFromPayhsheetDuties);
                HtContracts.Add("@NoUniform", NoUniform);
                HtContracts.Add("@NoSalAdv", NoSalAdv);
                HtContracts.Add("@NoLWF", NoLWF);
                HtContracts.Add("@NoRegFee", NoRegFee);
                HtContracts.Add("@CGST", CGST);
                HtContracts.Add("@IGST", IGST);
                HtContracts.Add("@SGST", SGST);
                HtContracts.Add("@Cess1", Cess1);
                HtContracts.Add("@Cess2", Cess2);
                HtContracts.Add("@GSTLineItem", GSTLineItem);
                HtContracts.Add("@WagesCalnOn", WagesCalnOn);
                HtContracts.Add("@PTOn", PTOn);
                HtContracts.Add("@IndNoOfOts", IndNoOfOts);
                HtContracts.Add("@IndNoOfDays", IndNoOfDays);
                HtContracts.Add("@GSTSplCheck", GSTSplCheck);
                HtContracts.Add("@GSTSplPer", GSTSplPer);
                HtContracts.Add("@Grandtotwroff", Grandtotwroff);



                #endregion  End  Code For Hash Table/Sp Parameters As on [18-10-2013]

                //Code by komali on 20/09/2021
                #region PF/ESI/Wage Calculation Components Parameters

                string PFComponents = "";
                string ESIComponents = "";
                string WageComponents = "";
                string LoanComponents = "";
                string PFqry = @"SELECT STUFF( (SELECT ',' + '[' + FieldName +']'
                                FROM CustomField where GrossIncluded = 1 and (FieldName like 'Basic%' or  FieldName like '%DA%') 
                                ORDER BY FieldID ASC FOR XML PATH('')), 1, 1, '') as pfcol";
                DataTable dtPFqry = config.ExecuteAdaptorAsyncWithQueryParams(PFqry).Result;

                var PFCol = "";

                if (dtPFqry.Rows.Count > 0)
                {
                    PFCol = "," + dtPFqry.Rows[0]["pfcol"].ToString();
                }


                if (hidPFComponents.Value == "")
                {
                    PFComponents = "," + dtPFqry.Rows[0]["pfcol"].ToString();
                }
                else
                {
                    PFComponents = hidPFComponents.Value;
                }

                string ESIqry = @"SELECT STUFF( (SELECT ',' + '[' + FieldName +']'
                                FROM CustomField where GrossIncluded = 1 and FieldName not like '%wash%'
                                ORDER BY FieldID ASC FOR XML PATH('')), 1, 1, '') as esicol";
                DataTable dtESiqry = config.ExecuteAdaptorAsyncWithQueryParams(ESIqry).Result;

                var ESICol = "";

                if (dtESiqry.Rows.Count > 0)
                {
                    ESICol = "," + dtESiqry.Rows[0]["esicol"].ToString();
                }

                if (hidPFComponents.Value == "")
                {
                    ESIComponents = ESICol;
                }
                else
                {
                    ESIComponents = hidEsiCompnents.Value;
                }

                if (HidWageComponents.Value == "")
                {
                    WageComponents = ",NoOfDuties";
                }
                else
                {
                    WageComponents = HidWageComponents.Value;
                }

                string LoanIDComponents = "";


                if (hidLoanDeductions.Value == "")
                {
                    LoanComponents = "";
                }
                else
                {
                    LoanComponents = hidLoanDeductions.Value;

                }

                HtContracts.Add("@PFComponents", PFComponents);
                HtContracts.Add("@ESIComponents", ESIComponents);
                HtContracts.Add("@WageComponents", WageComponents);
                HtContracts.Add("@LoanComponents", LoanComponents);

                #endregion PF/ESI Components Parameters


                #region for inv headings

                HtContracts.Add("@InvDescription", InvDescription);
                HtContracts.Add("@InvNoOfEmps", InvNoOfEmps);
                HtContracts.Add("@InvPayrate", InvPayrate);
                HtContracts.Add("@InvNoofDuties", InvNoofDuties);
                HtContracts.Add("@InvAmount", InvAmount);
                HtContracts.Add("@InvUnitPrice", InvUnitPrice);
                HtContracts.Add("@InvSacCode", InvSacCode);
                HtContracts.Add("@InvMonthDays", InvMonthDays);
                HtContracts.Add("@InvDescriptionVisibility", InvDescriptionVisibility);
                HtContracts.Add("@InvNoOfEmpsVisibility", InvNoOfEmpsVisibility);
                HtContracts.Add("@InvPayratevisibility", InvPayrateVisibility);
                HtContracts.Add("@InvNoofDutiesvisibility", InvNoofDutiesVisibility);
                HtContracts.Add("@InvAmountvisibility", InvAmountVisibility);
                HtContracts.Add("@InvSACCodevisibility", InvSacCodeVisibility);
                HtContracts.Add("@InvMonthDaysvisibility", InvMonthDaysVisibility);
                HtContracts.Add("@InvUnitPriceVisible", InvUnitPriceVisible);

                HtContracts.Add("@RCM", RCM);
                HtContracts.Add("@RCMText", RCMText);
                HtContracts.Add("@Created_By", Usernamev);

                #endregion

                #region Begin Code For Calling Stored Procedure as on [18-10-2013]
                SPName = "AddorModifyContracts";
                IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtContracts).Result;
                #endregion End Code For Calling Stored Procedure as on [18-10-2013]

                addInvoicedetails(ClientId, ContractId);

                SaveSpecialWageGriData();

                if (IRecordStatus != 0)
                {
                    contractidautogenrate();
                    clearcontractdetails();
                    lblSuc.Text = "Contract Added Successfully";

                    ClearDataFromThePage();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void Btn_Save_Contracts_Click(object sender, EventArgs e)
        {

            SaveAllContractDetails("");
        }

        private void contractidautogenrate()
        {
            txtcontractid.Text = GlobalData.Instance.LoadMaxContractId(txtClientID.Text);
            DataTable DtContractIds = GlobalData.Instance.LoadAllContractIds(txtClientID.Text);
            if (DtContractIds.Rows.Count > 0)
            {
                ddlContractids.DataValueField = "Contractid";
                ddlContractids.DataTextField = "Contractid";
                ddlContractids.DataSource = DtContractIds;
                ddlContractids.DataBind();
            }
            ddlContractids.Items.Insert(0, "-Select-");

        }

        //region for clone dropdown() 
        private void CloneContractidautogenrate()
        {
            txtclonecontractid.Text = GlobalData.Instance.LoadMaxContractId(ddlClientidNotincontract.SelectedValue);
            DataTable DtContractIds = GlobalData.Instance.LoadAllContractIds(ddlClientidNotincontract.SelectedValue);

            //if (DtContractIds.Rows.Count > 0)
            //{
            //    ddlContractids.DataValueField = "Contractid";
            //    ddlContractids.DataTextField = "Contractid";
            //    ddlContractids.DataSource = DtContractIds;
            //    ddlContractids.DataBind();
            //}


            //ddlContractids.Items.Insert(0, "-Select-");

        }

        //endregion for clone dropdown() 

        protected void gvdesignation_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
        }

        protected void RadioLumpsum_CheckedChanged1(object sender, EventArgs e)
        {
            if (RadioLumpsum.Checked == true)
            {
                txtlampsum.Visible = true;
                lbllampsum.Visible = true;
                txtLumpsumtext.Visible = true;
                lbllumpsumtext.Visible = true;
                lblLumpsumHSN.Visible = true;
                ddlLumpsumHSNNo.Visible = true;

            }
            else
            {
                txtlampsum.Visible = false;
                lbllampsum.Visible = false;
                txtLumpsumtext.Visible = false;
                lbllumpsumtext.Visible = false;
                lblLumpsumHSN.Visible = false;
                ddlLumpsumHSNNo.Visible = false;
            }

        }

        protected void gvdesignation_RowCommand1(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void gvdesignation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void radioyes_CheckedChanged(object sender, EventArgs e)
        {
            if (radioyes.Checked == true)
            {
                //RadioPercent.Visible = true;
                //RadioAmount.Visible = true;
                //txtservicecharge.Visible = true;
                //chkStaxonservicecharge.Visible = true;
                chkStaxonservicecharge.Checked = true;
                chksconpfesi.Checked = true;

            }
            else
            {
                //RadioPercent.Visible = false;
                //RadioAmount.Visible = false;
                //txtservicecharge.Visible = false;
                //chkStaxonservicecharge.Visible = false;
                chkStaxonservicecharge.Checked = false;
                chksconpfesi.Checked = false;


            }
        }

        protected void clearcontractdetails()
        {
            txtClientID.Text = "";
            txtClientName.Text = "";
            checkPFonOT.Checked = false;

            //new pfon 
            ChkpfonBasic.Checked = ChkpfonDA.Checked = ChkpfonHRA.Checked = ChkpfonConv.Checked = ChkpfonMedicalAllw.Checked = ChkpfonFoodAllw.Checked = ChkpfonSiteAllw.Checked = ChkpfonSpecialAllw.Checked = ChkpfonOA.Checked = ChkpfonWA.Checked = ChkpfonGunAllw.Checked = ChkpfonFireAllw.Checked = ChkpfonBonus.Checked = ChkpfonGratuity.Checked = ChkpfonLA.Checked = ChkpfonOTRate.Checked = ChkpfonESIPayrate.Checked = ChkpfonPFPayrate.Checked = ChkpfonCCA.Checked = ChkpfonNFHS.Checked = ChkpfonRC.Checked = ChkpfonPLAmount.Checked = ChkpfonTLAmount.Checked = ChkpfonServicecharge.Checked = ChkpfonNHSRate.Checked = ChkpfonWoRate.Checked = ChkpfonTravelAllw.Checked = ChkpfonOTHrs.Checked = ChkpfonPerformanceAllw.Checked = ChkpfonMobileAllw.Checked = ChkpfonUniformCharges.Checked = ChkpfonServiceWeightage.Checked = Chkgrandtotwroff.Checked = false;

            //new ESIon

            ChkESIonBasic.Checked = ChkESIonDA.Checked = ChkESIonHRA.Checked = ChkESIonConv.Checked = ChkESIonMedicalAllw.Checked =
            ChkESIonFoodAllw.Checked = ChkESIonSiteAllw.Checked = ChkESIonSpecialAllw.Checked = ChkESIonOA.Checked = ChkESIonWA.Checked = ChkESIonGunAllw.Checked = ChkESIonFireAllw.Checked = ChkESIonBonus.Checked = ChkESIonGratuity.Checked = ChkESIonLA.Checked = ChkESIonOTRate.Checked = ChkESIonESIPayrate.Checked = ChkESIonPFPayrate.Checked = ChkESIonCCA.Checked = ChkESIonNFHS.Checked = ChkESIonRC.Checked = ChkESIonPLAmount.Checked = ChkESIonTLAmount.Checked = ChkESIonServicecharge.Checked = ChkESIonNHSRate.Checked = ChkESIonWoRate.Checked = ChkESIonTravelAllw.Checked = ChkESIonOTHrs.Checked = ChkESIonPerformanceAllw.Checked = ChkESIonMobileAllw.Checked = ChkESIonUniformCharges.Checked = ChkESIonServiceWeightage.Checked = false;


            checkESIonOT.Checked = false;
            TxtPf.Text = "100";
            TxtEsi.Text = "100";
            RadioCompany.Checked = true;
            RadioWithST.Checked = true;
            radiootregular.Checked = true;
            txtTypeOfWork.Text = "";
            radiono.Checked = true;
            Radio1to1.Checked = true;
            ddlEsibranch.SelectedIndex = 0;
            ddlPFbranch.SelectedIndex = 0;
            chkCGST.Checked = true;
            RdbSGST.Checked = true;
            RdbIGST.Checked = false;
            chkCess1.Checked = false;
            chkCess2.Checked = false;
            chkGSTLineItem.Checked = false;

        }

        protected void GetGridData()
        {

            try
            {
                Session["DataContractsAIndex"] = 0;
                Session["DataContractsAIndexsw"] = 0;

                ClearDataFromThePage();

                gvdesignation.Visible = true;
                DateTime today = DateTime.Now.Date;

                #region Begin Old Code as on [19-10-2013]

                //string SqlQry = "Select * from contracts where Clientid='" + txtClientID.Text + "' AND ContractStartDate <= '" +
                //    today.ToString("MM/dd/yyyy") + "' AND ContractEndDate>='" + today.ToString("MM/dd/yyyy") + "'";
                //DataTable DtContractsData = SqlHelper.Instance.GetTableByQuery(SqlQry);

                ////GlobalData.Instance.AppendLog("In GetGridDate- After quering for contracts");
                //if (DtContractsData.Rows.Count == 0)
                //{
                //    lblreslt.Text = "There is no valid Contract for the this Client";
                //    contractidautogenrate();
                //    Enable5Rows();
                //    return;
                //}
                #endregion End Old Code As on [19-10-2013]

                #region    Begin Code For Variable Declaration as on [19-10-2013]
                var SPName = "";
                var ClientID = "";
                Hashtable HtContracts = new Hashtable();
                #endregion  Begin Code For Variable Declaration as on [19-10-2013]

                #region    Begin Code For Assign Values To  Variable Declaration as on [19-10-2013]
                SPName = "GetContracts";
                ClientID = txtClientID.Text; ;
                #endregion  Begin Code For Assign Values To  Variable Declaration as on [19-10-2013]

                #region Begin Code For Hash Table Parameters as on [19-10-2013]
                HtContracts.Add("@clientid", ClientID);
                HtContracts.Add("@Contractid", ddlContractids.SelectedValue);

                #endregion  End  Code For Hash Table Parameters as on [19-10-2013]

                #region  Begin Code For Calling Stored Procedure To Retrive Data from Contracts as on [19-10-2013]
                DataTable DtContractsData = config.ExecuteAdaptorAsyncWithParams(SPName, HtContracts).Result;
                #endregion End Code For Calling Stored Procedure To Retrive Data from Contracts as on [19-10-2013]

                #region  Begin Code Display the Resulted Messages As on [19-10-2013]
                if (DtContractsData.Rows.Count <= 0)
                {
                    lblMsg.Text = "There is no valid Contract for the this Client";
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Show Alert", "alert('There is no valid Contract for the this Client');", true);
                    contractidautogenrate();
                    return;
                }

                #endregion  End  Code Display the Resulted Messages As on [19-10-2013]

                #region  Begin Code For Assign Values to The Controls as on [18-10-2013]

                #region Begin Code For V-C (1) to (5)  Ref : ClientId To ConractID
                // ClientId = txtClientID.Text;
                txtStartingDate.Text = DateTime.Parse(DtContractsData.Rows[0]["ContractStartDate"].ToString()).ToString("dd/MM/yyyy");
                txtEndingDate.Text = DateTime.Parse(DtContractsData.Rows[0]["ContractEndDate"].ToString()).ToString("dd/MM/yyyy");
                txtBGAmount.Text = DtContractsData.Rows[0]["BGAmount"].ToString();
                txtcontractid.Text = DtContractsData.Rows[0]["ContractId"].ToString();



                #endregion End Code For V-C (1) to (5)  Ref :ClientID To ContractID

                #region for RCM

                bool RCM = bool.Parse(DtContractsData.Rows[0]["RCM"].ToString());
                txtrcmtext.Text = DtContractsData.Rows[0]["RCMText"].ToString();
                if (RCM == true)
                {
                    chkrcm.Checked = true;
                    txtrcmtext.Visible = true;
                }
                else
                {
                    chkrcm.Checked = false;
                    txtrcmtext.Visible = false;
                }

                #endregion

                #region Begin Code For V-C (6) to (10)  Ref : Security Deposit To Machinary Cose Per Month
                txtSecurityDeposit.Text = DtContractsData.Rows[0]["SecurityDeposit"].ToString();
                ddltypeofwork.SelectedValue = DtContractsData.Rows[0]["TypeOfWork"].ToString();


                txtMaterial.Text = DtContractsData.Rows[0]["MaterialCostPerMonth"].ToString();
                txtValidityDate.Text = DateTime.Parse(DtContractsData.Rows[0]["ValidityDate"].ToString()).ToString("dd/MM/yyyy");
                if (txtValidityDate.Text == "01/01/1900")
                {
                    txtValidityDate.Text = "";
                }

                txtMachinary.Text = DtContractsData.Rows[0]["MachinaryCostPerMonth"].ToString();

                #endregion End Code For V-C (6) to (10)  Ref : Security Deposit To Machinary Cose Per Month

                #region Begin Code For V-C (11) to (15)  Ref : EMD Value To PerFormance Guarantee

                txtEMDValue.Text = DtContractsData.Rows[0]["EMDValue"].ToString();

                bool PaymentType = bool.Parse(DtContractsData.Rows[0]["PaymentType"].ToString());
                if (PaymentType == false)
                {
                    RadioLumpsum.Checked = false;
                    RadioManPower.Checked = true;
                    txtlampsum.Visible = false;
                    txtLumpsumtext.Visible = false;
                    lbllumpsumtext.Visible = false;
                    ddlLumpsumHSNNo.Visible = false;
                    lblLumpsumHSN.Visible = false;

                }
                else
                {
                    RadioManPower.Checked = false;
                    RadioLumpsum.Checked = true;
                    txtlampsum.Visible = true;
                    txtlampsum.Text = DtContractsData.Rows[0]["PayLumpsum"].ToString();
                    txtLumpsumtext.Visible = true;
                    lbllumpsumtext.Visible = true;
                    txtLumpsumtext.Text = DtContractsData.Rows[0]["Lumpsumtext"].ToString();
                    lblLumpsumHSN.Visible = true;
                    ddlLumpsumHSNNo.SelectedValue= DtContractsData.Rows[0]["LumpsumHSNNo"].ToString();
                }

                txtWAWA.Text = DtContractsData.Rows[0]["WageAct"].ToString();
                txtPerGurante.Text = DtContractsData.Rows[0]["PerformanceGuaranty"].ToString();

                #endregion End Code For V-C(11) to (15)  Ref : EMD Value To PerFormance Guarantee

                #region Begin Code For V-C  Ref : Ref PF To ESI On OT

                TxtPf.Text = DtContractsData.Rows[0]["PF"].ToString();
                DdlPf.SelectedIndex = int.Parse(DtContractsData.Rows[0]["PFfrom"].ToString());
                //checkPFonOT.Checked = bool.Parse(DtContractsData.Rows[0]["PFonOT"].ToString());



                ddlpfon.SelectedIndex = int.Parse(DtContractsData.Rows[0]["PFonOT"].ToString());

                TxtEsi.Text = DtContractsData.Rows[0]["ESI"].ToString();
                DdlEsi.SelectedIndex = int.Parse(DtContractsData.Rows[0]["ESIfrom"].ToString());
                //checkESIonOT.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonOT"].ToString());
                ddlesion.SelectedIndex = int.Parse(DtContractsData.Rows[0]["ESIonOT"].ToString());
                txtPfLimit.Text = DtContractsData.Rows[0]["Pflimit"].ToString();
                txtEsiLimit.Text = DtContractsData.Rows[0]["Esilimit"].ToString();
                Chkpf.Checked = bool.Parse(DtContractsData.Rows[0]["Bpf"].ToString());
                ChkEsi.Checked = bool.Parse(DtContractsData.Rows[0]["Besi"].ToString());
                chkrc.Checked = bool.Parse(DtContractsData.Rows[0]["RelChrg"].ToString());
                Chkgrandtotwroff.Checked = bool.Parse(DtContractsData.Rows[0]["GrandTotalRoff"].ToString());

                #endregion End Code For V-c   Ref : Ref PF To ESI On OT

                //new code for PFon and Esion

                ChkpfonBasic.Checked = bool.Parse(DtContractsData.Rows[0]["pfonBasic"].ToString());
                ChkpfonDA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonDA"].ToString());
                ChkpfonHRA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonHRA"].ToString());
                ChkpfonConv.Checked = bool.Parse(DtContractsData.Rows[0]["pfonConv"].ToString());
                ChkpfonMedicalAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonMedicalAllw"].ToString());
                ChkpfonFoodAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonFoodAllw"].ToString());
                ChkpfonSiteAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonSiteAllw"].ToString());
                ChkpfonSpecialAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonSpecialAllw"].ToString());
                ChkpfonOA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonOA"].ToString());
                ChkpfonWA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonWA"].ToString());
                ChkpfonGunAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonGunAllw"].ToString());
                ChkpfonFireAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonFireAllw"].ToString());
                ChkpfonBonus.Checked = bool.Parse(DtContractsData.Rows[0]["pfonBonus"].ToString());
                ChkpfonGratuity.Checked = bool.Parse(DtContractsData.Rows[0]["pfonGratuity"].ToString());
                ChkpfonLA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonLA"].ToString());
                ChkpfonOTRate.Checked = bool.Parse(DtContractsData.Rows[0]["pfonOTRate"].ToString());
                ChkpfonESIPayrate.Checked = bool.Parse(DtContractsData.Rows[0]["pfonESIPayrate"].ToString());
                ChkpfonPFPayrate.Checked = bool.Parse(DtContractsData.Rows[0]["pfonPFPayrate"].ToString());
                ChkpfonCCA.Checked = bool.Parse(DtContractsData.Rows[0]["pfonCCA"].ToString());
                ChkpfonNFHS.Checked = bool.Parse(DtContractsData.Rows[0]["pfonNFHS"].ToString());
                ChkpfonRC.Checked = bool.Parse(DtContractsData.Rows[0]["pfonRC"].ToString());
                ChkpfonPLAmount.Checked = bool.Parse(DtContractsData.Rows[0]["pfonPLAmount"].ToString());
                ChkpfonTLAmount.Checked = bool.Parse(DtContractsData.Rows[0]["pfonTLAmount"].ToString());
                ChkpfonServicecharge.Checked = bool.Parse(DtContractsData.Rows[0]["pfonServicecharge"].ToString());
                ChkpfonNHSRate.Checked = bool.Parse(DtContractsData.Rows[0]["pfonNHSRate"].ToString());
                ChkpfonWoRate.Checked = bool.Parse(DtContractsData.Rows[0]["pfonWoRate"].ToString());
                ChkpfonTravelAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonTravelAllw"].ToString());
                ChkpfonOTHrs.Checked = bool.Parse(DtContractsData.Rows[0]["pfonOTHrs"].ToString());
                ChkpfonPerformanceAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonPerformanceAllw"].ToString());
                ChkpfonMobileAllw.Checked = bool.Parse(DtContractsData.Rows[0]["pfonMobileAllw"].ToString());
                ChkpfonUniformCharges.Checked = bool.Parse(DtContractsData.Rows[0]["pfonUniformCharges"].ToString());
                ChkpfonServiceWeightage.Checked = bool.Parse(DtContractsData.Rows[0]["pfonServiceWeightage"].ToString());


                ChkESIonBasic.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonBasic"].ToString());
                ChkESIonDA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonDA"].ToString());
                ChkESIonHRA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonHRA"].ToString());
                ChkESIonConv.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonConv"].ToString());
                ChkESIonMedicalAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonMedicalAllw"].ToString());
                ChkESIonFoodAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonFoodAllw"].ToString());
                ChkESIonSiteAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonSiteAllw"].ToString());
                ChkESIonSpecialAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonSpecialAllw"].ToString());
                ChkESIonOA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonOA"].ToString());
                ChkESIonWA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonWA"].ToString());
                ChkESIonGunAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonGunAllw"].ToString());
                ChkESIonFireAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonFireAllw"].ToString());
                ChkESIonBonus.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonBonus"].ToString());
                ChkESIonGratuity.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonGratuity"].ToString());
                ChkESIonLA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonLA"].ToString());
                ChkESIonOTRate.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonOTRate"].ToString());
                ChkESIonESIPayrate.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonESIPayrate"].ToString());
                ChkESIonPFPayrate.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonPFPayrate"].ToString());
                ChkESIonCCA.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonCCA"].ToString());
                ChkESIonNFHS.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonNFHS"].ToString());
                ChkESIonRC.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonRC"].ToString());
                ChkESIonPLAmount.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonPLAmount"].ToString());
                ChkESIonTLAmount.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonTLAmount"].ToString());
                ChkESIonServicecharge.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonServicecharge"].ToString());
                ChkESIonNHSRate.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonNHSRate"].ToString());
                ChkESIonWoRate.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonWoRate"].ToString());
                ChkESIonTravelAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonTravelAllw"].ToString());
                ChkESIonOTHrs.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonOTHrs"].ToString());
                ChkESIonPerformanceAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonPerformanceAllw"].ToString());
                ChkESIonMobileAllw.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonMobileAllw"].ToString());
                ChkESIonUniformCharges.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonUniformCharges"].ToString());
                ChkESIonServiceWeightage.Checked = bool.Parse(DtContractsData.Rows[0]["ESIonServiceWeightage"].ToString());

                //end 

                #region Begin Code For V-C   Ref : Ref  ServiceChargeType  To SProfTax

                txtservicecharge.Text = DtContractsData.Rows[0]["ServiceCharge"].ToString();
                txtservicedesc.Text = DtContractsData.Rows[0]["ServiceChargeDesc"].ToString();
                if (float.Parse(txtservicecharge.Text.Trim().ToString()) == 0)
                {
                    radiono.Checked = true;
                    //RadioPercent.Visible = false;
                    //RadioAmount.Visible = false;
                    txtservicecharge.Text = "0";
                    //txtservicecharge.Visible = false;
                    //txtservicedesc.Visible = false;
                    //lbldesc.Visible = false;
                    // RadioPercent.Checked = true;
                }
                else
                {
                    radiono.Checked = false;
                    //RadioPercent.Visible = true;
                    //RadioAmount.Visible = true;
                    radioyes.Checked = true;
                    //txtservicecharge.Visible = true;
                    //txtservicedesc.Visible = true;
                    //lbldesc.Visible = true;
                    bool ServiceChargeType = false;
                    if (String.IsNullOrEmpty(DtContractsData.Rows[0]["serviceChargeType"].ToString()) != false)
                    {
                        string tempData = DtContractsData.Rows[0]["serviceChargeType"].ToString();
                        if (tempData.Trim().Length > 0)
                        {
                            ServiceChargeType = bool.Parse(tempData);
                        }
                    }
                    else
                    {
                        ServiceChargeType = bool.Parse(DtContractsData.Rows[0]["serviceChargeType"].ToString());
                    }

                    if (ServiceChargeType == true)
                    {
                        RadioAmount.Checked = true;
                    }
                    else
                    {
                        RadioPercent.Checked = true;
                    }
                    //chkStaxonservicecharge.Visible = true;

                    string strStaxonservicecharge = "";

                    if (String.IsNullOrEmpty(DtContractsData.Rows[0]["Staxonservicecharge"].ToString()) == false)
                    {
                        string tempData = DtContractsData.Rows[0]["Staxonservicecharge"].ToString();
                        if (tempData.Trim().Length > 0)
                        {
                            strStaxonservicecharge = tempData;
                        }
                    }
                    else
                    {
                        strStaxonservicecharge = DtContractsData.Rows[0]["serviceChargeType"].ToString();
                    }
                    if (strStaxonservicecharge == "True")
                    {
                        chkStaxonservicecharge.Checked = true;
                    }
                    if (strStaxonservicecharge == "False")
                    {
                        chkStaxonservicecharge.Checked = false;
                    }

                }

                chksconpfesi.Checked = Convert.ToBoolean(DtContractsData.Rows[0]["SCOnPFESIEmpr"].ToString());
                var strBillDate = int.Parse(DtContractsData.Rows[0]["BillDates"].ToString());


                ddlbilldates.SelectedIndex = strBillDate;

                var strPaySheetDates = int.Parse(DtContractsData.Rows[0]["PaySheetDates"].ToString());

                ddlPaySheetDates.SelectedIndex = strPaySheetDates;

                var ojt = bool.Parse(DtContractsData.Rows[0]["ojt"].ToString());
                if (ojt == true)
                {
                    chkojt.Checked = true;
                }

                var PFEmpr = bool.Parse(DtContractsData.Rows[0]["PFEmpr"].ToString());
                if (PFEmpr == true)
                {
                    ChkPFEmpr.Checked = true;
                }

                var ESIEmpr = bool.Parse(DtContractsData.Rows[0]["ESIEmpr"].ToString());
                if (ESIEmpr == true)
                {
                    ChkESIEmpr.Checked = true;
                }



                UInt16 WagesType = 0;
                if (String.IsNullOrEmpty(DtContractsData.Rows[0]["WageType"].ToString()) == false)
                {
                    string tempData = DtContractsData.Rows[0]["WageType"].ToString();
                    if (tempData.Trim().Length > 0)
                    {
                        //WagesType = bool.Parse(tempData);
                        WagesType = Convert.ToUInt16(tempData);
                    }
                }

                if (WagesType == 0)
                {
                    RadioSpecial.Checked = false;
                    RadioClient.Checked = false;
                    RadioIndividual.Checked = false;
                    RadioCompany.Checked = true;
                    SpecialWagesPanel.Visible = false;
                }
                else if (WagesType == 1)
                {
                    RadioSpecial.Checked = false;
                    RadioCompany.Checked = false;
                    RadioClient.Checked = true;
                    RadioIndividual.Checked = false;
                    SpecialWagesPanel.Visible = false;
                }
                else if (WagesType == 2)
                {
                    RadioSpecial.Checked = true;
                    RadioCompany.Checked = false;
                    RadioIndividual.Checked = false;
                    RadioClient.Checked = false;
                    SpecialWagesPanel.Visible = true;
                }
                else if (WagesType == 4)
                {
                    RadioBoth.Checked = true;
                    RadioCompany.Checked = false;
                    RadioIndividual.Checked = false;
                    RadioClient.Checked = false;
                    SpecialWagesPanel.Visible = true;
                }
                else
                {
                    RadioSpecial.Checked = false;
                    RadioCompany.Checked = false;
                    RadioClient.Checked = false;
                    RadioIndividual.Checked = true;
                    SpecialWagesPanel.Visible = false;
                    //btnadddesgnsw.Visible = true;
                }
                if (DtContractsData.Rows[0]["ProfTax"].ToString().Length > 0)
                {
                    bool PTaxStatus = Convert.ToBoolean(DtContractsData.Rows[0]["ProfTax"].ToString());
                    chkProfTax.Checked = PTaxStatus;
                }


                if (DtContractsData.Rows[0]["SProfTax"].ToString().Length > 0)
                {
                    bool SPTaxStatus = Convert.ToBoolean(DtContractsData.Rows[0]["SProfTax"].ToString());
                    chkspt.Checked = SPTaxStatus;
                }
                #endregion End Code For V-C   Ref : Ref  ServiceChargeType  To SProfTax

                #region Begin Code For V-C   Ref : Ref  ServiceTaxType  To TL No

                string stType = DtContractsData.Rows[0]["ServiceTaxType"].ToString();
                if (stType.Length > 0)
                {
                    bool bSTType = Convert.ToBoolean(stType);
                    if (bSTType == true)
                    {
                        RadioWithoutST.Checked = true;
                        RadioWithST.Checked = false;
                    }
                    else
                    {
                        RadioWithST.Checked = true;
                        RadioWithoutST.Checked = false;
                    }
                }


                string SGST = DtContractsData.Rows[0]["SGST"].ToString();
                if (SGST == "False")
                {
                    RdbSGST.Checked = false;
                    chkCGST.Checked = false;
                }
                else
                {
                    RdbSGST.Checked = true;
                    chkCGST.Checked = true;
                }

                string IGST = DtContractsData.Rows[0]["IGST"].ToString();
                if (IGST == "False")
                {
                    RdbIGST.Checked = false;
                }
                else
                {
                    RdbIGST.Checked = true;
                }


                string Cess1 = DtContractsData.Rows[0]["Cess1"].ToString();
                if (Cess1 == "False")
                {
                    chkCess1.Checked = false;
                }
                else
                {
                    chkCess1.Checked = true;
                }


                string Cess2 = DtContractsData.Rows[0]["Cess2"].ToString();
                if (Cess2 == "False")
                {
                    chkCess2.Checked = false;
                }
                else
                {
                    chkCess2.Checked = true;
                }
                string GSTLineitem = DtContractsData.Rows[0]["GSTLineitem"].ToString();
                if (GSTLineitem == "False")
                {
                    chkGSTLineItem.Checked = false;
                }
                else
                {
                    chkGSTLineItem.Checked = true;
                }

                string GSTSplCheck = DtContractsData.Rows[0]["GSTSplCheck"].ToString();

                if (GSTSplCheck == "Y")
                {
                    rdbGSTSplYes.Checked = true;
                    rdbGSTSplNo.Checked = false;
                }
                else
                {
                    rdbGSTSplNo.Checked = true;
                    rdbGSTSplYes.Checked = false;
                }

                ddlGSTSplPer.SelectedValue = DtContractsData.Rows[0]["GSTSplper"].ToString();



                string includeST = DtContractsData.Rows[0]["IncludeST"].ToString();
                CheckIncludeST.Checked = false;
                if (includeST.Length > 0)
                {
                    bool bIncludeST = Convert.ToBoolean(includeST);
                    if (bIncludeST == true)
                    {
                        CheckIncludeST.Checked = true;
                    }
                }
                string ST75 = DtContractsData.Rows[0]["ServiceTax75"].ToString();
                Check75ST.Checked = false;
                if (ST75.Length > 0)
                {
                    bool bST75 = Convert.ToBoolean(ST75);
                    if (bST75 == true)
                    {
                        Check75ST.Checked = true;
                    }
                }

                string OtPercent = DtContractsData.Rows[0]["OTPersent"].ToString();
                if (OtPercent == "100")
                {
                    DdlOt.SelectedIndex = 0;
                }
                else
                {
                    DdlOt.SelectedIndex = 1;
                }

                txtOWF.Text = DtContractsData.Rows[0]["OWF"].ToString();
                txtadmincharges.Text = DtContractsData.Rows[0]["AdminCharges"].ToString();

                string OTAmounttype = DtContractsData.Rows[0]["OTAmounttype"].ToString();
                if (OTAmounttype.Length > 0)
                {
                    bool bSTType = Convert.ToBoolean(OTAmounttype);
                    if (bSTType == false)
                    {
                        radiootregular.Checked = true;
                    }
                    else
                    {
                        radiootspecial.Checked = true;
                    }
                }
                txtdescription.Text = DtContractsData.Rows[0]["Description"].ToString();
                TxtContractDescription.Text = DtContractsData.Rows[0]["ContractDescription"].ToString();

                chktl.Checked = bool.Parse(DtContractsData.Rows[0]["tl"].ToString());
                txttlamt.Text = DtContractsData.Rows[0]["tlno"].ToString();



                #endregion End Code For V-C  Ref : Ref  ServiceTaxType  To Description

                #region Begin Code For V-C   Ref : Ref  Tds  To Expecteddate as on 29/03/2014 by venkat

                txtTds.Text = DtContractsData.Rows[0]["Tds"].ToString();

                txtPoDate.Text = DtContractsData.Rows[0]["PoDate"].ToString();
                txtPono.Text = DtContractsData.Rows[0]["Pono"].ToString();
                // txtPoDate.Text = DateTime.Parse(DtContractsData.Rows[0]["PoDate"].ToString()).ToString("dd/MM/yyyy");

                txtExpectdateofreceipt.Text = DtContractsData.Rows[0]["ReceiptExpectedDate"].ToString();

                ddlTDSon.SelectedIndex = int.Parse(DtContractsData.Rows[0]["TDSon"].ToString());

                #endregion End Code For V-C  Ref : Ref  Tds  To Expecteddate as on 29/03/2014 by venkat

                #region Begin New code for Esibranche as on 02/08/2014 by venkat
                if (DtContractsData.Rows[0]["ESIBranch"].ToString() == "0")
                {
                    ddlEsibranch.SelectedIndex = 0;
                }
                else
                {
                    ddlEsibranch.SelectedValue = DtContractsData.Rows[0]["ESIBranch"].ToString();
                }

                if (DtContractsData.Rows[0]["PFBranch"].ToString() == "0")
                {
                    ddlPFbranch.SelectedIndex = 0;
                }
                else
                {
                    ddlPFbranch.SelectedValue = DtContractsData.Rows[0]["PFBranch"].ToString();
                }

                Chkpdfs.Checked = bool.Parse(DtContractsData.Rows[0]["pdfs"].ToString());

                ChkWithRoundoff.Checked = bool.Parse(DtContractsData.Rows[0]["WithRoundoff"].ToString());
                ChkbillfromPaysheetduties.Checked = bool.Parse(DtContractsData.Rows[0]["BillFromPaysheetDuties"].ToString());

                chkNoUnif.Checked = bool.Parse(DtContractsData.Rows[0]["NoUniform"].ToString());

                chkNoSal.Checked = bool.Parse(DtContractsData.Rows[0]["NoSalAdv"].ToString());
                chkNoLWF.Checked = bool.Parse(DtContractsData.Rows[0]["NoLWF"].ToString());
                chkNoRegFee.Checked = bool.Parse(DtContractsData.Rows[0]["NoRegFee"].ToString());
                ddlWagesCalnOn.SelectedIndex = int.Parse(DtContractsData.Rows[0]["WagesCalnOn"].ToString());

                ddlPTOn.SelectedIndex = int.Parse(DtContractsData.Rows[0]["PTOn"].ToString());

                string IndNoOfOts = "0";
                IndNoOfOts = DtContractsData.Rows[0]["IndNoOfOts"].ToString();
                if (IndNoOfOts == "99")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 0;
                }
                else if (IndNoOfOts == "0")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 1;
                }
                else if (IndNoOfOts == "1")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 2;
                }
                else if (IndNoOfOts == "2")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 3;
                }
                else if (IndNoOfOts == "3")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 4;
                }
                else if (IndNoOfOts == "4")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 5;
                }
                else if (IndNoOfOts == "5")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 6;
                }
                else if (IndNoOfOts == "6")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 7;
                }
                else if (IndNoOfOts == "7")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 8;
                }
                else if (IndNoOfOts == "8")
                {
                    ddlIndNoOfOtsPaysheet.SelectedIndex = 9;
                }
                else if (int.Parse(IndNoOfOts) > 9)
                {
                    ddlIndNoOfOtsPaysheet.SelectedValue = IndNoOfOts;
                }


                string IndNoOfDays = "0";
                IndNoOfDays = DtContractsData.Rows[0]["IndNoOfDays"].ToString();
                if (IndNoOfDays == "99")
                {
                    ddlIndNoOfDays.SelectedIndex = 0;
                }
                else if (IndNoOfDays == "0")
                {
                    ddlIndNoOfDays.SelectedIndex = 1;
                }
                else if (IndNoOfDays == "1")
                {
                    ddlIndNoOfDays.SelectedIndex = 2;
                }
                else if (IndNoOfDays == "2")
                {
                    ddlIndNoOfDays.SelectedIndex = 3;
                }
                else if (IndNoOfDays == "3")
                {
                    ddlIndNoOfDays.SelectedIndex = 4;
                }
                else if (IndNoOfDays == "4")
                {
                    ddlIndNoOfDays.SelectedIndex = 5;
                }
                else if (IndNoOfDays == "5")
                {
                    ddlIndNoOfDays.SelectedIndex = 6;
                }
                else if (IndNoOfDays == "6")
                {
                    ddlIndNoOfDays.SelectedIndex = 7;
                }
                else if (IndNoOfDays == "7")
                {
                    ddlIndNoOfDays.SelectedIndex = 8;
                }
                else if (IndNoOfDays == "8")
                {
                    ddlIndNoOfDays.SelectedIndex = 9;
                }
                else if (int.Parse(IndNoOfDays) > 9)
                {
                    ddlIndNoOfDays.SelectedValue = IndNoOfDays;
                }

                #endregion

                #region for inv headings

                TxtInvDescription.Text = DtContractsData.Rows[0]["InvDescription"].ToString();
                txtInvNoofEmployees.Text = DtContractsData.Rows[0]["InvNoofEmps"].ToString();
                txtInvNoofDuties.Text = DtContractsData.Rows[0]["InvNoofDuties"].ToString();
                txtInvPayrate.Text = DtContractsData.Rows[0]["InvPayrate"].ToString();
                txtInvAmount.Text = DtContractsData.Rows[0]["InvAmount"].ToString();

                txtInvsaccode.Text = DtContractsData.Rows[0]["InvSACCode"].ToString();
                txtInvmonthdays.Text = DtContractsData.Rows[0]["InvMonthDays"].ToString();
                txtInvUnitPrice.Text = DtContractsData.Rows[0]["InvUnitPrice"].ToString();


                if (DtContractsData.Rows[0]["InvSACCodeVisible"].ToString() == "Y")
                {
                    chkInvSaccode.Checked = true;
                }
                else
                {
                    chkInvSaccode.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvMonthDaysVisible"].ToString() == "Y")
                {
                    chkInvMonthDays.Checked = true;
                }
                else
                {
                    chkInvMonthDays.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvDescriptionVisible"].ToString() == "Y")
                {
                    chkInvDesc.Checked = true;
                }
                else
                {
                    chkInvDesc.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvNoofEmpsVisible"].ToString() == "Y")
                {
                    chkInvNoofemp.Checked = true;
                }
                else
                {
                    chkInvNoofemp.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvNoofDutiesVisible"].ToString() == "Y")
                {
                    chkInvNoofduties.Checked = true;
                }
                else
                {
                    chkInvNoofduties.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvPayrateVisible"].ToString() == "Y")
                {
                    chkInvPayrate.Checked = true;
                }
                else
                {
                    chkInvPayrate.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvAmountVisible"].ToString() == "Y")
                {
                    chkInvAmount.Checked = true;
                }
                else
                {
                    chkInvAmount.Checked = false;
                }

                if (DtContractsData.Rows[0]["InvUnitPriceVisible"].ToString() == "Y")
                {
                    chkInvUnitPrice.Checked = true;
                }
                else
                {
                    chkInvUnitPrice.Checked = false;
                }


                #endregion

                #endregion   End  Code For Assign Values to The Controls as on [18-10-2013]

                #region  Begin Code For Client Contract Details Which are Used For The Billing As on [19-10-2013]
                HtContracts.Clear();
                #region    Begin Code For Assign Values To  Variable Declaration as on [19-10-2013]
                SPName = "GetContractDetailForInvoice";
                #endregion  Begin Code For Assign Values To  Variable Declaration as on [19-10-2013]

                #region Begin Code For Hash Table Parameters as on [19-10-2013]
                HtContracts.Add("@clientid", ClientID);
                HtContracts.Add("@Contractid", ddlContractids.SelectedValue);

                #endregion  End  Code For Hash Table Parameters as on [19-10-2013]

                #region  Begin Code For Calling Stored Procedure To Retrive Data from Contracts as on [19-10-2013]
                DataTable DtContractDetailsData = config.ExecuteAdaptorAsyncWithParams(SPName, HtContracts).Result;
                #endregion End Code For Calling Stored Procedure To Retrive Data from Contracts as on [19-10-2013]

                #endregion End  Code For Client Contract Details Which are Used For The Billing As on [19-10-2013]

                #region Assign Values to PF&ESI&Wage Components
                //Code by Komali on 20/09/2021
                string PFComponents = DtContractsData.Rows[0]["PFComponents"].ToString();
                string ESIComponents = DtContractsData.Rows[0]["ESIComponents"].ToString();
                string WageComponents = DtContractsData.Rows[0]["WageComponents"].ToString();
                string LoanComponents = DtContractsData.Rows[0]["NoLoanTypes"].ToString();

                hidPFComponents.Value = PFComponents;
                hidEsiCompnents.Value = ESIComponents;
                HidWageComponents.Value = WageComponents;
                hidLoanDeductions.Value = LoanComponents;

                #endregion Assign Values to PF&ESI Components

                if (DtContractDetailsData.Rows.Count == 0)
                {
                    //lblmsgcontractdetails.Text = "There IS No Contract Details For This Client";
                    lblMsg.Text = "Contract Details Are Not Available . Which Are Generating The Invoice.";

                    //ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Contract Details Are Not Available . Which Are Generating The Invoice.');", true);

                    
                }
                else
                {
                    for (int i = 0; i < DtContractDetailsData.Rows.Count; i++)
                    {


                        gvdesignation.Rows[i].Visible = true;
                        //DefaultRowData(i);

                        DropDownList CDesgn = gvdesignation.Rows[i].FindControl("DdlDesign") as DropDownList;

                        if (String.IsNullOrEmpty(DtContractDetailsData.Rows[i]["Designations"].ToString()) != false)
                        {
                            CDesgn.SelectedIndex = 0;

                        }
                        else
                        {
                            if (int.Parse(DtContractDetailsData.Rows[i]["Designations"].ToString()) != 0)
                            {
                                CDesgn.SelectedValue = DtContractDetailsData.Rows[i]["Designations"].ToString();
                            }
                            else
                            {
                                CDesgn.SelectedIndex = 0;
                            }
                        }

                        //For Employee Duty Type

                        DropDownList CDutytype = gvdesignation.Rows[i].FindControl("ddldutytype") as DropDownList;

                        if (String.IsNullOrEmpty(DtContractDetailsData.Rows[i]["PayType"].ToString()) != false)
                        {
                            CDutytype.SelectedIndex = 0;
                        }
                        else
                        {
                            if (DtContractDetailsData.Rows[i]["PayType"].ToString().Trim().Length > 0)
                            {
                                CDutytype.SelectedIndex = Convert.ToInt32(DtContractDetailsData.Rows[i]["PayType"].ToString().Trim());
                            }
                        }

                        //No Of Days For Billing
                        DropDownList CNoOfDaysForBilling = gvdesignation.Rows[i].FindControl("ddlNoOfDaysBilling") as DropDownList;

                        if (CNoOfDaysForBilling != null)
                        {

                            if (String.IsNullOrEmpty(DtContractDetailsData.Rows[i]["NoofDays"].ToString()) != false)
                            {
                                CNoOfDaysForBilling.SelectedIndex = 0;
                            }
                            else
                            {



                                if (DtContractDetailsData.Rows[i]["NoofDays"].ToString().Trim().Length > 0)
                                {
                                    float noofdays = float.Parse(DtContractDetailsData.Rows[i]["NoofDays"].ToString());
                                    if (noofdays == 0)
                                        CNoOfDaysForBilling.SelectedIndex = 0;
                                    else
                                        if (noofdays == 1)
                                        CNoOfDaysForBilling.SelectedIndex = 1;
                                    else
                                            if (noofdays == 2)
                                        CNoOfDaysForBilling.SelectedIndex = 2;
                                    else
                                                if (noofdays == 3)
                                        CNoOfDaysForBilling.SelectedIndex = 3;
                                    else
                                        CNoOfDaysForBilling.SelectedValue = DtContractDetailsData.Rows[i]["NoofDays"].ToString();
                                }
                            }

                        }


                        #region for GST

                        DropDownList ddlHSNNumber = gvdesignation.Rows[i].FindControl("ddlHSNNumber") as DropDownList;
                        ddlHSNNumber.SelectedValue = DtContractDetailsData.Rows[i]["HSNNumber"].ToString();

                        CheckBox chkcdCGST = gvdesignation.Rows[i].FindControl("chkcdCGST") as CheckBox;
                        chkcdCGST.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdCGST"].ToString());

                        CheckBox chkcdSGST = gvdesignation.Rows[i].FindControl("chkcdSGST") as CheckBox;
                        chkcdSGST.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdSGST"].ToString());

                        CheckBox chkcdIGST = gvdesignation.Rows[i].FindControl("chkcdIGST") as CheckBox;
                        chkcdIGST.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdIGST"].ToString());

                        #endregion for GST

                        #region PF & ESI
                        CheckBox chkcdPF = gvdesignation.Rows[i].FindControl("chkcdPF") as CheckBox;
                        chkcdPF.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdPF"].ToString());

                        CheckBox chkcdESI = gvdesignation.Rows[i].FindControl("chkcdESI") as CheckBox;
                        chkcdESI.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdESI"].ToString());

                        CheckBox chkcdSC = gvdesignation.Rows[i].FindControl("chkcdSC") as CheckBox;
                        chkcdSC.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdSC"].ToString());

                        CheckBox chkcdSCOnPFESI = gvdesignation.Rows[i].FindControl("chkcdSCOnPFESI") as CheckBox;
                        chkcdSCOnPFESI.Checked = bool.Parse(DtContractDetailsData.Rows[i]["cdSCOnPFESI"].ToString());

                        #endregion PF & ESI


                        DropDownList ddlNoOfOtsPaysheet = gvdesignation.Rows[i].FindControl("ddlNoOfOtsPaysheet") as DropDownList;

                        if (ddlNoOfOtsPaysheet != null)
                        {

                            if (String.IsNullOrEmpty(DtContractDetailsData.Rows[i]["Nots"].ToString()) != false)
                            {
                                ddlNoOfOtsPaysheet.SelectedIndex = 0;
                            }
                            else
                            {
                                if (DtContractDetailsData.Rows[i]["Nots"].ToString().Trim().Length > 0)
                                {
                                    float noofdays = float.Parse(DtContractDetailsData.Rows[i]["Nots"].ToString());
                                    if (noofdays == 0)
                                    {
                                        ddlNoOfOtsPaysheet.SelectedIndex = 0;
                                    }

                                    else if (noofdays == 1)
                                    {
                                        ddlNoOfOtsPaysheet.SelectedIndex = 1;
                                    }
                                    else if (noofdays == 2)
                                    {
                                        ddlNoOfOtsPaysheet.SelectedIndex = 2;
                                    }
                                    else if (noofdays == 3)
                                    {
                                        ddlNoOfOtsPaysheet.SelectedIndex = 3;
                                    }
                                    else if (noofdays == 4)
                                    {
                                        ddlNoOfOtsPaysheet.SelectedIndex = 4;
                                    }

                                    else
                                    {
                                        ddlNoOfOtsPaysheet.SelectedValue = DtContractDetailsData.Rows[i]["Nots"].ToString();
                                    }

                                }

                            }
                        }

                        DropDownList ddlType = gvdesignation.Rows[i].FindControl("ddlType") as DropDownList;
                        ddlType.SelectedValue = DtContractDetailsData.Rows[i]["Type"].ToString();

                        TextBox Cdutyhrs = (TextBox)gvdesignation.Rows[i].FindControl("txtdutyhrs");
                        Cdutyhrs.Text = DtContractDetailsData.Rows[i]["DutyHrs"].ToString();

                        TextBox CQuantity = (TextBox)gvdesignation.Rows[i].FindControl("txtquantity");
                        CQuantity.Text = DtContractDetailsData.Rows[i]["Quantity"].ToString();

                        TextBox Csummary = (TextBox)gvdesignation.Rows[i].FindControl("txtsummary");
                        Csummary.Text = DtContractDetailsData.Rows[i]["Summary"].ToString();

                        TextBox Cbasic = (TextBox)gvdesignation.Rows[i].FindControl("TxtBasic");
                        Cbasic.Text = DtContractDetailsData.Rows[i]["Basic"].ToString();

                        CheckBox ChkRCApplicable = (CheckBox)gvdesignation.Rows[i].FindControl("ChkRCApplicable");
                        if (DtContractDetailsData.Rows[i]["RCApplicable"].ToString() == "True")
                        {
                            ChkRCApplicable.Checked = true;
                        }
                        else
                        {
                            ChkRCApplicable.Checked = false;
                        }

                        TextBox Cda = (TextBox)gvdesignation.Rows[i].FindControl("txtda");
                        Cda.Text = DtContractDetailsData.Rows[i]["da"].ToString();

                        TextBox Chra = (TextBox)gvdesignation.Rows[i].FindControl("txthra");
                        Chra.Text = DtContractDetailsData.Rows[i]["hra"].ToString();

                        TextBox CConveyance = (TextBox)gvdesignation.Rows[i].FindControl("txtConveyance");
                        CConveyance.Text = DtContractDetailsData.Rows[i]["Conveyance"].ToString();

                        TextBox Caw = (TextBox)gvdesignation.Rows[i].FindControl("txtoa");
                        Caw.Text = DtContractDetailsData.Rows[i]["OtherAllowance"].ToString();

                        TextBox Cwashallowance = (TextBox)gvdesignation.Rows[i].FindControl("txtwa");
                        Cwashallowance.Text = DtContractDetailsData.Rows[i]["washallownce"].ToString();

                        TextBox Cca = (TextBox)gvdesignation.Rows[i].FindControl("txtcca");
                        Cca.Text = DtContractDetailsData.Rows[i]["cca"].ToString();

                        TextBox LeaveAmount = (TextBox)gvdesignation.Rows[i].FindControl("txtleaveamount");
                        LeaveAmount.Text = DtContractDetailsData.Rows[i]["LeaveAmount"].ToString();

                        TextBox Gratuty = (TextBox)gvdesignation.Rows[i].FindControl("txtgratuty");
                        Gratuty.Text = DtContractDetailsData.Rows[i]["Gratuity"].ToString();

                        TextBox Bonus = (TextBox)gvdesignation.Rows[i].FindControl("txtbonus");
                        Bonus.Text = DtContractDetailsData.Rows[i]["Bonus"].ToString();

                        TextBox CAttBonus = (TextBox)gvdesignation.Rows[i].FindControl("txtattbonus");
                        CAttBonus.Text = DtContractDetailsData.Rows[i]["attbonus"].ToString();

                        TextBox PayRate = (TextBox)gvdesignation.Rows[i].FindControl("txtPayRate");
                        PayRate.Text = DtContractDetailsData.Rows[i]["Amount"].ToString();


                        if (i < DtContractDetailsData.Rows.Count)
                        {
                            Session["DataContractsAIndex"] = i + 1;
                            NewDataRow();
                        }
                        TextBox Nfhs = (TextBox)gvdesignation.Rows[i].FindControl("txtNfhs");
                        Nfhs.Text = DtContractDetailsData.Rows[i]["NFhs"].ToString();


                        TextBox Txtrc = (TextBox)gvdesignation.Rows[i].FindControl("Txtrc");
                        Txtrc.Text = DtContractDetailsData.Rows[i]["rc"].ToString();
                        TextBox CTxtCs = (TextBox)gvdesignation.Rows[i].FindControl("TxtCs");
                        CTxtCs.Text = DtContractDetailsData.Rows[i]["cs"].ToString();
                        TextBox CTxtOTRate = (TextBox)gvdesignation.Rows[i].FindControl("TxtOTRate");
                        CTxtOTRate.Text = DtContractDetailsData.Rows[i]["OTRATE"].ToString();

                        TextBox CTxtScPer = (TextBox)gvdesignation.Rows[i].FindControl("TxtScPer");
                        CTxtScPer.Text = DtContractDetailsData.Rows[i]["ServicechargePer"].ToString();



                    }
                    Session["ContractsAIndex"] = DtContractDetailsData.Rows.Count + 1;

                    //Data For The Second Gridview 


                    if (RadioSpecial.Checked == false && RadioBoth.Checked == false)
                    {
                        return;
                    }
                    else
                    {
                        //Specialwagesdata();
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void NewDataRow()
        {
            int designcount = (int)Session["DataContractsAIndex"];

            if (designcount < gvdesignation.Rows.Count)
            {
                gvdesignation.Rows[designcount].Visible = true;
                DefaultRowData(designcount);

                //string selectquery = "Select Design from designations ORDER BY Design ";
                //DataTable DtDesignation = SqlHelper.Instance.GetTableByQuery(selectquery);

                DataTable DtDesignation = GlobalData.Instance.LoadDesigns();
                DropDownList ddldrow = gvdesignation.Rows[designcount].FindControl("DdlDesign") as DropDownList;
                ddldrow.Items.Clear();

                // ddldrow.Items.Add("--Select--");
                //for (int i = 0; i < DtDesignation.Rows.Count; i++)
                //{
                //    ddldrow.Items.Add(DtDesignation.Rows[i][0].ToString());
                //}


                if (DtDesignation.Rows.Count > 0)
                {
                    ddldrow.DataValueField = "Designid";
                    ddldrow.DataTextField = "Design";
                    ddldrow.DataSource = DtDesignation;
                    ddldrow.DataBind();

                }
                ddldrow.Items.Insert(0, "--Select--");
                ddldrow.SelectedIndex = 0;

            }
        }



        protected void RadioSpecial_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioSpecial.Checked == true || RadioBoth.Checked == true)
            {
                SpecialWagesPanel.Visible = true;
                //btnadddesgnsw.Visible = true;
            }
            else
            {
                SpecialWagesPanel.Visible = false;
                //btnadddesgnsw.Visible = true;
            }
        }

        protected void Btn_Renewal_Click(object sender, EventArgs e)
        {
            if (txtClientID.Text.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select  Client ID/Name');", true);
                return;
            }
            else
            {
                txtcontractid.Text = GlobalData.Instance.LoadMaxContractId(txtClientID.Text);
                ddlContractids.SelectedIndex = 0;
                txtStartingDate.Text = txtEndingDate.Text = "";
            }


        }

        protected void ddlContractids_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlContractids.SelectedIndex > 0)
                {

                    SetInitialRowForInvoice();
                    GetGridData();
                    BindCustomFieldsRowData(txtClientID.Text, ddlContractids.SelectedValue);


                }
                else
                {
                    txtClientID.Text = "";
                    SetInitialRowForInvoice();
                    txtClientName.Text = "";
                    ClearDataFromThePage();
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void ddlclientid_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblreslt.Text = "";
            SpecialWagesPanel.Visible = false;
            ClearDataFromThePage();
            if (txtClientID.Text.Length > 0)
            {
                Fillcname();
                ddlContractids.Items.Clear();
                contractidautogenrate();
            }
            else
            {
                txtClientName.Text = "";

            }
        }

        protected void ddlcname_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            SpecialWagesPanel.Visible = false;
            ClearDataFromThePage();
            if (txtClientName.Text.Length > 0)
            {
                FillClientid();
                ddlContractids.Items.Clear();
                contractidautogenrate();
            }
            else
            {
                txtClientID.Text = "";
            }
        }

        #region Begin New code for Esibranches as on 02/08/2014

        protected void LoadEsibranches()
        {
            DataTable dtEsibranches = GlobalData.Instance.LoadEsibranches();
            if (dtEsibranches.Rows.Count > 0)
            {
                ddlEsibranch.DataValueField = "EsiBranchid";
                ddlEsibranch.DataTextField = "ESIBranchNo";
                ddlEsibranch.DataSource = dtEsibranches;
                ddlEsibranch.DataBind();
            }
            ddlEsibranch.Items.Insert(0, "-Select-");
        }

        protected void LoadPFbranches()
        {
            DataTable dtPFbranches = GlobalData.Instance.LoadPFbranches();
            if (dtPFbranches.Rows.Count > 0)
            {
                ddlPFbranch.DataValueField = "PFBranchid";
                ddlPFbranch.DataTextField = "PFBranchNo";
                ddlPFbranch.DataSource = dtPFbranches;
                ddlPFbranch.DataBind();
            }
            ddlPFbranch.Items.Insert(0, "-Select-");
        }

        #endregion

        protected void FillddlTakedata()
        {
            string SqlqryForClientIdAndName = string.Empty;
            DataTable dtForClientIdAndName = null;

            SqlqryForClientIdAndName = "select Clientid+'-'+ClientName as clientname,Clientid from Clients where ClientId not in (select clientid from Contracts) order by ClientName";
            dtForClientIdAndName = config.ExecuteAdaptorAsyncWithQueryParams(SqlqryForClientIdAndName).Result;

            if (dtForClientIdAndName.Rows.Count > 0)
            {
                ddlClientidNotincontract.DataTextField = "Clientname";
                ddlClientidNotincontract.DataValueField = "Clientid";
                ddlClientidNotincontract.DataSource = dtForClientIdAndName;
                ddlClientidNotincontract.DataBind();
            }
            ddlClientidNotincontract.Items.Insert(0, "-Select-");
        }

        protected void chkrcm_CheckedChanged(object sender, EventArgs e)
        {
            if (chkrcm.Checked)
            {
                txtrcmtext.Visible = true;
            }
            else
            {
                txtrcmtext.Visible = false;
            }
        }

        protected void btnClone_Click(object sender, EventArgs e)
        {


            SaveAllContractDetails("Clone");

        }

        protected void RdbIGST_CheckedChanged(object sender, EventArgs e)
        {

            if (RdbIGST.Checked)
            {
                chkCGST.Checked = false;
                chkCGST.Enabled = false;
            }
            else
            {
                chkCGST.Checked = true;
                chkCGST.Enabled = true;
            }
        }

        protected void RdbSGST_CheckedChanged(object sender, EventArgs e)
        {

            if (RdbIGST.Checked)
            {
                chkCGST.Checked = false;
                chkCGST.Enabled = false;
            }
            else
            {
                chkCGST.Checked = true;
                chkCGST.Enabled = true;
            }
        }

        protected void chkcdSGST_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chkcdIGST_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkcdIGST = sender as CheckBox;
            GridViewRow row = null;
            if (chkcdIGST == null)
                return;

            row = (GridViewRow)chkcdIGST.NamingContainer;
            if (row == null)
                return;


            CheckBox chkcdCGST = row.FindControl("chkcdCGST") as CheckBox;
            CheckBox chkcdSGST = row.FindControl("chkcdSGST") as CheckBox;


            if (chkcdIGST.Checked)
            {
                chkcdCGST.Checked = false;
                chkcdCGST.Enabled = false;

                chkcdSGST.Checked = false;
                chkcdSGST.Enabled = false;

            }
            else
            {
                chkcdCGST.Checked = true;
                chkcdCGST.Enabled = true;

                chkcdSGST.Checked = true;
                chkcdSGST.Enabled = true;

            }
        }

        protected void gvdesignation_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }

        protected void btncalculate_Click(object sender, EventArgs e)
        {

        }

        protected void txtClientName_TextChanged(object sender, EventArgs e)
        {
            SpecialWagesPanel.Visible = false;
            //DisplayDefaultRow();
            // Displaydefaulrowsw();
            ClearDataFromThePage();
            if (txtClientName.Text.Trim().Length > 0)
            {
                FillClientid();
                ddlContractids.Items.Clear();
                contractidautogenrate();
            }
            else
            {
                txtClientName.Text = "";
            }
        }

        protected void txtClientID_TextChanged(object sender, EventArgs e)
        {
            lblreslt.Text = "";
            SpecialWagesPanel.Visible = false;
            // DisplayDefaultRow();
            // Displaydefaulrowsw();
            ClearDataFromThePage();
            if (txtClientID.Text.Trim().Length > 0)
            {
                Fillcname();
                ddlContractids.Items.Clear();
                contractidautogenrate();
            }
            else
            {
                txtClientName.Text = "";

            }
        }


    }
}
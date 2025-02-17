using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KLTS.Data;
using DemoSite.Portal.DAL;
using System.Globalization;

namespace DemoSite.Portal.Module_Employees
{
    public partial class ModifyAttendance : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        string CmpIDPrefix = "";
        string Username = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                CmpIDPrefix = Session["CmpIDPrefix"].ToString();
                Username = Session["UserId"].ToString();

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
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli3");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }

                    AttFieldsGrid();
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


        protected void LoadClientList()
        {
            string query = "select clientid,Clientname from clients where clientid like '" + CmpIDPrefix + "%' order by clientid";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(query).Result;
            if (dt.Rows.Count > 0)
            {
                ddlClientID.DataValueField = "clientid";
                ddlClientID.DataTextField = "clientid";
                ddlClientID.DataSource = dt;
                ddlClientID.DataBind();
            }
            ddlClientID.Items.Insert(0, "Select");

        }

        protected void LoadClientNames()
        {

            string query = "select clientid,Clientname from clients where clientid like'" + CmpIDPrefix + "%' order by clientname";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(query).Result;
            if (dt.Rows.Count > 0)
            {
                ddlCName.DataValueField = "clientid";
                ddlCName.DataTextField = "Clientname";
                ddlCName.DataSource = dt;
                ddlCName.DataBind();
            }
            ddlCName.Items.Insert(0, "Select");
        }

        protected void ddlCName_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlCName.SelectedIndex > 0)
            {
                txtmonth.Text = "";
                ddlClientID.SelectedValue = ddlCName.SelectedValue;
                string month = GetMonth();
                if (month.Length > 0)
                {
                    GetAttendanceData(ddlClientID.SelectedValue, month);
                    GetSummary(ddlClientID.SelectedValue, month);
                }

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
                string month = GetMonth();
                if (month.Length > 0)
                {
                    GetAttendanceData(ddlClientID.SelectedValue, month);
                    GetSummary(ddlClientID.SelectedValue, month);
                }
            }
            else
            {
                ddlCName.SelectedIndex = 0;
            }
        }

        protected void txtmonth_TextChanged(object sender, EventArgs e)
        {
            string month = GetMonth();
            if (month.Length > 0)
            {
                GetAttendanceData(ddlClientID.SelectedValue, month);
                GetSummary(ddlClientID.SelectedValue, month);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            AttFieldsGrid();
        }

        protected void AttFieldsGrid()
        {
            gvAttdata.Columns.Clear();
            gvAttdata.DataSource = null;
            gvAttdata.DataBind();

            DataTable CustomFields = LoadAttFields();
            DataTable dt = null;
            if (ViewState["AttFieldsData"] != null)
            {
                dt = (DataTable)ViewState["AttFieldsData"];
            }

            TemplateField Sno = new TemplateField();
            Sno.HeaderText = "Sno";
            gvAttdata.Columns.Add(Sno);

            for (var i = 0; i < CustomFields.Rows.Count; i++)
            {
                TemplateField tf = new TemplateField();
                tf.HeaderText = CustomFields.Rows[i]["FieldName"].ToString();
                gvAttdata.Columns.Add(tf);
            }



            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {

                    gvAttdata.DataSource = dt;
                    gvAttdata.DataBind();
                }
                else
                {
                    gvAttdata.DataSource = CustomFields;
                    gvAttdata.DataBind();
                }
            }
            else
            {
                gvAttdata.DataSource = CustomFields;
                gvAttdata.DataBind();
            }
        }

        protected DataTable LoadAttFields()
        {
            string ProcedureName = "USP_GetCustomFields";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@tableName", "EmpAttendance");
            Htclientids.Add("@FieldName", DBNull.Value.ToString());
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            return DT;
        }

        protected void gvAttdata_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                string ClientId = "";

                ClientId = ddlClientID.SelectedValue;

                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label SNo = new Label();
                    SNo.ID = "lblSno";
                    SNo.Text = (e.Row.RowIndex + 1).ToString();
                    SNo.Attributes.Add("runat", "server");
                    e.Row.Cells[0].Controls.Add(SNo);

                    for (int i = 1; i < e.Row.Cells.Count; i++)
                    {
                        string columnheading = gvAttdata.HeaderRow.Cells[i].Text;

                        string ProcedureName = "USP_GetCustomFields";
                        Hashtable Htclientids = new Hashtable();
                        Htclientids.Add("@tableName", "EmpAttendance");
                        Htclientids.Add("@FieldName", columnheading);
                        System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

                        for (var field = 0; field < DT.Rows.Count; field++)
                        {
                            DataTable CustomFieldData = null;
                            if (ClientId != "")
                            {
                                CustomFieldData = (DataTable)ViewState["AttFieldsData"];
                            }

                            var FieldName = DT.Rows[field]["FieldName"].ToString();
                            var FieldType = DT.Rows[field]["FieldType"].ToString();
                            var FieldID = DT.Rows[field]["FieldID"].ToString();
                            var ColumnName = DT.Rows[field]["ColumnName"].ToString();

                            var FieldValue = "";
                            if (CustomFieldData != null)
                            {
                                if (CustomFieldData.Rows.Count > 0)
                                {
                                    FieldValue = CustomFieldData.Rows[e.Row.RowIndex][columnheading].ToString();
                                }
                            }

                            if (ColumnName == "GDXID" || ColumnName == "EmpID" || ColumnName == "EmpName" || ColumnName == "Design")
                            {


                                Label lblFieldName = new Label();
                                lblFieldName.ID = "lbl" + FieldName.Replace(" ", string.Empty);
                                lblFieldName.Attributes.Add("runat", "server");
                                e.Row.Cells[i].Controls.Add(lblFieldName);
                                if (ColumnName == "EmpID")
                                {
                                    lblFieldName.Width = Unit.Pixel(100);
                                }
                                else
                                {
                                    lblFieldName.Width = Unit.Pixel(40);
                                }

                                if (FieldValue != "")
                                {
                                    lblFieldName.Text = FieldValue;
                                }
                                else
                                {
                                    lblFieldName.Text = "";
                                }
                                
                                HiddenField hf = new HiddenField();
                                hf.ID = "hf" + FieldName.Replace(" ", string.Empty);
                                hf.Value = FieldID;
                                e.Row.Cells[i].Controls.Add(hf);


                            }

                            else if (ColumnName == "StopPayment")
                            {


                                CheckBox chck = new CheckBox();
                                chck.ID = "chk" + FieldName.Replace(" ", string.Empty);
                                //ddlFieldName.Text = "";
                                chck.Attributes.Add("runat", "server");
                                e.Row.Cells[i].Controls.Add(chck);
                                chck.Width = Unit.Pixel(30);

                                if (FieldValue != "")
                                {
                                    if (FieldValue == "0")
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
                            else
                            {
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
                                        if (FieldValue == "0")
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected string GetContractID(string clientId, string Attsno, DateTime lastday)
        {
            DateTime LastDate = lastday;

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

        public string GetMonth()
        {
            string date = string.Empty;
            string monthvalue = "";

            if (txtmonth.Text.Trim().Length > 0)
            {
                date = DateTime.Parse(txtmonth.Text.Trim(), CultureInfo.GetCultureInfo("en-gb")).ToString();
                monthvalue = DateTime.Parse(date).Month.ToString() + DateTime.Parse(date).Year.ToString().Substring(2, 2);
            }

            return monthvalue;
        }

        public void GetSummary(string ClientID, string Month)
        {

            gvsummary.DataSource = null;
            gvsummary.DataBind();


            string sp = "USP_GetDesignWiseSummary";
            Hashtable ht = new Hashtable();
            ht.Add("@ClientID", ClientID);
            ht.Add("@month", Month);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(sp,ht).Result;
           
            if(dt.Rows.Count>0)
            {
                gvsummary.DataSource = dt;
                gvsummary.DataBind();
            }
        }

        protected void GetAttendanceData(string clientid, string Month)
        {

            var Mon = Month;

            DateTime lastdate = DateTime.Now;

            if (Mon.ToString().Length == 3)
            {
                string year = "20" + Mon.ToString().Substring(1, 2);
                string monthv = 0 + Mon.ToString().Substring(0, 1);
                var Totalnofdays = GlobalData.Instance.GetTotalNoofdaysInMonth(int.Parse(monthv), int.Parse(year));
                lastdate = DateTime.Parse(year + "-" + monthv + "-" + Totalnofdays.ToString());
            }
            else
            {
                string year = "20" + Mon.ToString().Substring(2, 2);
                string monthv = Mon.ToString().Substring(0, 2);
                var Totalnofdays = GlobalData.Instance.GetTotalNoofdaysInMonth(int.Parse(monthv), int.Parse(year));
                lastdate = DateTime.Parse(year + "-" + monthv + "-" + Totalnofdays.ToString());
            }

            var ContractID = GetContractID(clientid, "1", lastdate);


            string SPName = "USP_GetEmpAtt_Rowdata_MA";
            Hashtable ht = new Hashtable();
            ht.Add("@tableName", "EmpAttendance");
            ht.Add("@clientID", clientid);
            ht.Add("@ContractID", ContractID);
            ht.Add("@Month", Mon);
            ht.Add("@EmpID", "0");
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dt.Rows.Count > 0)
            {

                ViewState["AttFieldsData"] = dt;
                gvAttdata.DataSource = dt;
                gvAttdata.DataBind();
            }


        }

        protected void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                var Cdt = gvAttdata.DataSource as DataTable;

                if (ViewState["AttFieldsData"] != null)
                {
                    Cdt = (DataTable)ViewState["AttFieldsData"];
                }

                DataTable EmpAttDT = new DataTable();
                EmpAttDT.Columns.Add("FieldID");
                EmpAttDT.Columns.Add("FieldValue");
                EmpAttDT.Columns.Add("EmpID");
                EmpAttDT.Columns.Add("Month");
                EmpAttDT.Columns.Add("Designation");
                EmpAttDT.Columns.Add("AttSno");
                EmpAttDT.Columns.Add("StopPayment");
                EmpAttDT.Columns.Add("EmpRemarks");
                EmpAttDT.Columns.Add("RowNo");


                var designation = "";


                var Mon = GetMonth();

                DateTime lastdate = DateTime.Now;

                if (Mon.ToString().Length == 3)
                {
                    string year = "20" + Mon.ToString().Substring(1, 2);
                    string monthv = 0 + Mon.ToString().Substring(0, 1);
                    var Totalnofdays = GlobalData.Instance.GetTotalNoofdaysInMonth(int.Parse(monthv), int.Parse(year));
                    lastdate = DateTime.Parse(year + "-" + monthv + "-" + Totalnofdays.ToString());
                }
                else
                {
                    string year = "20" + Mon.ToString().Substring(2, 2);
                    string monthv = Mon.ToString().Substring(0, 2);
                    var Totalnofdays = GlobalData.Instance.GetTotalNoofdaysInMonth(int.Parse(monthv), int.Parse(year));
                    lastdate = DateTime.Parse(year + "-" + monthv + "-" + Totalnofdays.ToString());
                }

                var ContractID = GetContractID(ddlClientID.SelectedValue, "1", lastdate);
                var StopPayment = false;
                var EmpID = "";
                var ClientId = ddlClientID.SelectedValue;
                var Design = "";
                var DesigID = "0";

                foreach (GridViewRow row in gvAttdata.Rows)
                {
                    for (int i = 0; i < gvAttdata.Columns.Count; i++)
                    {



                        string columnheading = gvAttdata.Columns[i].HeaderText;

                        string ProcedureName = "USP_GetCustomFields";
                        Hashtable Htclientids = new Hashtable();
                        Htclientids.Add("@tableName", "EmpAttendance");
                        Htclientids.Add("@FieldName", columnheading);
                        System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

                        for (var field = 0; field < DT.Rows.Count; field++)
                        {

                            DataRow dr = EmpAttDT.NewRow();

                            var FieldName = DT.Rows[field]["FieldName"].ToString();
                            var FieldType = DT.Rows[field]["FieldType"].ToString();
                            var FieldID = DT.Rows[field]["FieldID"].ToString();
                            var ColumnName = DT.Rows[field]["ColumnName"].ToString();


                            string SnoID = "lblSno";
                            Label lblSno = (Label)row.FindControl(SnoID);
                            var Sno = lblSno.Text;

                            if (FieldName == "Emp ID")
                            {

                                string ID = "lbl" + FieldName.Replace(" ", string.Empty);
                                Label tb = (Label)row.FindControl(ID);
                                var tbValue = tb.Text.Trim();

                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                EmpID = tbValue;


                            }


                            if (FieldName == "Emp Designation")
                            {

                                string ID = "lbl" + FieldName.Replace(" ", string.Empty);
                                Label tb = (Label)row.FindControl(ID);
                                var tbValue = tb.Text.Trim();

                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                Design = tbValue;
                            }

                            if (FieldName == "Stop Payment")
                            {

                                string ID = "chk" + FieldName.Replace(" ", string.Empty);
                                CheckBox tb = (CheckBox)row.FindControl(ID);
                                var tbValue = false;

                                if(tb.Checked)
                                {
                                    tbValue = true;
                                }
                                

                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();

                                StopPayment = tbValue;
                            }


                            if (columnheading != "Old Emp ID" && columnheading != "Emp ID" && columnheading != "Emp Name" && columnheading != "Stop Payment" && columnheading != "Emp Designation")
                            {


                                string ID = "txt" + FieldName.Replace(" ", string.Empty);
                                TextBox tb = (TextBox)row.FindControl(ID);
                                var tbValue = tb.Text.Trim();

                                
                                string hid = "hf" + FieldName.Replace(" ", string.Empty);
                                HiddenField hf = (HiddenField)row.FindControl(hid);
                                var hfValue = hf.Value.Trim();






                                string qrychk = "select empid from empdetails where empid='" + EmpID + "' or oldempid='" + EmpID + "'";
                                DataTable dtchk = config.ExecuteAdaptorAsyncWithQueryParams(qrychk).Result;

                                var empstatus = 0;
                                var EmpRemarks = "";

                                if (dtchk.Rows.Count > 0)
                                {
                                    EmpID = dtchk.Rows[0]["empid"].ToString();
                                    empstatus = 1;
                                }
                                else
                                {
                                    empstatus = 0;
                                    EmpRemarks = "Emp ID is not available";
                                }

                                var clientstatus = 0;

                                string clchk = "select clientid from clients where clientid='" + ClientId + "'";
                                DataTable dtclchk = config.ExecuteAdaptorAsyncWithQueryParams(clchk).Result;

                                if (dtclchk.Rows.Count > 0)
                                {
                                    clientstatus = 1;
                                }
                                else
                                {
                                    clientstatus = 0;
                                    EmpRemarks += "Client ID is not available";
                                }


                                var Designstatus = 0;
                                

                                string Desgnchk = "select designid, * from designations where design='" + Design + "' ";
                                DataTable desgchk = config.ExecuteAdaptorAsyncWithQueryParams(Desgnchk).Result;

                                if (desgchk.Rows.Count > 0)
                                {
                                    Designstatus = 1;
                                    DesigID = desgchk.Rows[0]["designid"].ToString();

                                }
                                else
                                {
                                    Designstatus = 0;
                                    EmpRemarks += "\nDesignation is not available";
                                }

                                var Contractstatus = 0;


                                if (ContractID.Length > 0)
                                {
                                    Contractstatus = 1;

                                }
                                else
                                {
                                    Contractstatus = 0;
                                    EmpRemarks += "\n Contract is not available";
                                }

                                dr["FieldID"] = hf.Value;
                                dr["FieldValue"] = !string.IsNullOrEmpty(tbValue) ? tbValue : DBNull.Value.ToString();
                                dr["EmpID"] = EmpID;
                                dr["Designation"] = DesigID;
                                dr["Month"] = Mon;
                                dr["AttSno"] = "1";
                                dr["StopPayment"] = StopPayment;
                                dr["EmpRemarks"] = EmpRemarks;
                                dr["RowNo"] = i + 2;

                                EmpAttDT.Rows.Add(dr);
                            }
                        }
                    }



                }


                if (EmpAttDT.Rows.Count > 0)
                {
                    string SPName = "USP_InsUpd_DynEmpAtt_Data";
                    Hashtable HtAddcustomFields = new Hashtable();
                    HtAddcustomFields.Add("@DynEmpAtt_TableType", EmpAttDT);
                    HtAddcustomFields.Add("@ContractID", ContractID);
                    HtAddcustomFields.Add("@ClientID", ClientId);
                    HtAddcustomFields.Add("@CreatedBy", Username);
                    var IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
                    if (IRecordStatus > 0)
                    {
                        string SP = "USP_SaveEmpAtt";
                        Hashtable HtAddSaveAtt = new Hashtable();
                        HtAddSaveAtt.Add("@tableName", "EmpAttendance");
                        HtAddSaveAtt.Add("@ContractID", ContractID);
                        HtAddSaveAtt.Add("@clientID", ClientId);
                        HtAddSaveAtt.Add("@Month", Mon);
                        var AddSaveAtt = config.ExecuteNonQueryParamsAsync(SP, HtAddSaveAtt).Result;
                        SavePostingOrder(EmpID, DesigID, ClientId, Mon.ToString());
                        GetAttendanceData(ClientId, Mon);
                        GetSummary(ClientId, Mon);

                        ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('Attendance details modified sucessfully');",true);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected string SavePostingOrder(string EmpID, string Designation, string ClientID, string month)
        {
            string SPName = "USP_CreatepostingOrder";
            Hashtable HtAddcustomFields = new Hashtable();
            HtAddcustomFields.Add("@EmpID", EmpID);
            HtAddcustomFields.Add("@Designation", Designation);
            HtAddcustomFields.Add("@ClientID", ClientID);
            HtAddcustomFields.Add("@Month", month);
            var IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
            if (IRecordStatus > 0)
            {
                return "success";
            }
            else
            {
                return "NotSaved";
            }
        }
    }
}

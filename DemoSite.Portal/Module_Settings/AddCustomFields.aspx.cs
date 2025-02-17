using DemoSite.Portal.DAL;
using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DemoSite.Portal.Module_Settings
{
    public partial class AddCustomFields : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        string UserName = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                UserName = Session["UserId"].ToString();
                if (!IsPostBack)
                {
                    DisplayData();
                    LoadCalculationTypes();
                    LoadDependantDuties();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void DisplayData()
        {
            string ProcedureName = "USP_GetCustomFieldsByType";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@Type", ddlType.SelectedValue);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

            DataTable DropDownDT = new DataTable();
            DropDownDT.Columns.Add("FieldID");
            DropDownDT.Columns.Add("FieldName");
            DataRow dr = DropDownDT.NewRow();
            dr["FieldID"] = "0";
            dr["FieldName"] = "--Select--";
            DropDownDT.Rows.Add(dr);
            for (var i = 0; i < DT.Rows.Count; i++)
            {
                var FieldName = DT.Rows[i]["FieldName"].ToString();
                var FieldType = DT.Rows[i]["FieldType"].ToString();
                var FieldID = DT.Rows[i]["FieldID"].ToString();
                var DropDownType = DT.Rows[i]["DropDownType"].ToString();
                if (FieldType == "DropDown")
                {
                    DataRow dr2 = DropDownDT.NewRow();
                    dr2["FieldID"] = FieldID;
                    dr2["FieldName"] = FieldName;
                    DropDownDT.Rows.Add(dr2);
                }
            }

            if (DT.Rows.Count > 0)
            {
                gvCustomFields.DataSource = DT;
                gvCustomFields.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Fields Are Not Avialable');", true);
                return;
            }

            if (DropDownDT.Rows.Count > 0)
            {
                ddlDependencyField.DataValueField = "FieldID";
                ddlDependencyField.DataTextField = "FieldName";
                ddlDependencyField.DataSource = DropDownDT;
                ddlDependencyField.DataBind();
            }
        }

        private void LoadCalculationTypes()
        {
            string ProcedureName = "USP_GetCalculationType";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@Type", ddlType.SelectedValue);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            if (DT.Rows.Count > 0)
            {
                ddlCalclType.DataValueField = "CalType";
                ddlCalclType.DataTextField = "CalType";
                ddlCalclType.DataSource = DT;
                ddlCalclType.DataBind();
            }
        }

        private void LoadDependantDuties()
        {
            string ProcedureName = "USP_GetDependantDuties";
            Hashtable Htclientids = new Hashtable();
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            if (DT.Rows.Count > 0)
            {
                ddlDependendantDts.DataValueField = "fieldname";
                ddlDependendantDts.DataTextField = "fieldname";
                ddlDependendantDts.DataSource = DT;
                ddlDependendantDts.DataBind();
            }

            ddlDependendantDts.Items.Insert(0, "Select");
        }
        protected void btnAddCustomField_Click(object sender, EventArgs e)
        {
            bool validation = true;

            string Type = ddlType.SelectedValue.Trim();
            string FieldName = txtFieldName.Text.Trim();
            string FieldType = ddlFieldType.SelectedValue.Trim();
            string TableName = "";
            if (Type == "SW")
            {
                TableName = "ContractDetailsSW";
            }
            else
            {
                TableName = "EmpAttendance";
            }
            string CreatedBy = UserName;
            string DropDownType = ddlDropDownType.SelectedValue.Trim();
            string CalculationType = ddlCalclType.SelectedValue.Trim();
            bool GrossIncluded = chckGrossInc.Checked;
            string DependencyField = ddlDependencyField.SelectedValue.Trim();
            string DependantDts = ddlDependendantDts.SelectedValue.Trim();

            if (FieldName == "" || FieldType == "0")
            {
                validation = false;
            }
            if (FieldType == "DropDown")
            {
                if (DropDownType == "0")
                {
                    validation = false;
                }
            }

            if (validation)
            {
                string SPName = "USP_CreateCustomField";
                Hashtable HtAddcustomFields = new Hashtable();
                HtAddcustomFields.Add("@Type", Type);
                HtAddcustomFields.Add("@FieldID", "0");
                HtAddcustomFields.Add("@FieldName", FieldName);
                HtAddcustomFields.Add("@FieldType", FieldType);
                HtAddcustomFields.Add("@TableName", TableName);
                HtAddcustomFields.Add("@CreatedBy", CreatedBy);
                HtAddcustomFields.Add("@DropDownType", DropDownType);
                HtAddcustomFields.Add("@CalcultionType", CalculationType);
                HtAddcustomFields.Add("@GrossIncluded", GrossIncluded);
                HtAddcustomFields.Add("@dependencyField", DependencyField);
                HtAddcustomFields.Add("@DependantDts", DependantDts);
                var IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
                if (IRecordStatus > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Added Successfully');", true);
                    ResetFields();
                    LoadCalculationTypes();
                    DisplayData();
                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Field Not Added.Because The Field Already Exist. NOTE:Field Names Must Be Unique');", true);
                }
            }
        }

        protected void ResetFields()
        {
            txtFieldName.Text = "";
            ddlFieldType.SelectedValue = "0";
            ddlDropDownType.SelectedValue = "0";
            ddlCalclType.SelectedValue = "Select";
            chckGrossInc.Checked = false;
        }

       

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayData();
            LoadCalculationTypes();
            var Type = ddlType.SelectedValue;

            if (Type == "SW")
            {

                txtFieldName.Visible = true;
                ddlFieldType.Visible = true;
                ddlDropDownType.Visible = true;
                lblDropDownType.Visible = true;
                ddlCalclType.Visible = true;
                lblCalType.Visible = true;
                chckGrossInc.Visible = true;
                lblGrossincluded.Visible = true;
                lblDependantDts.Visible = true;
                ddlDependendantDts.Visible = true;
            }
            else
            {
                txtFieldName.Visible = true;
                ddlFieldType.Visible = true;
                ddlCalclType.Visible = true;
                lblCalType.Visible = true;
                ddlDropDownType.Visible = false;
                lblDropDownType.Visible = false;
                chckGrossInc.Visible = false;
                lblGrossincluded.Visible = false;
                lblDependantDts.Visible = false;
                ddlDependendantDts.Visible = false;
            }
        }

        protected void gvCustomFields_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            {
                if (ddlType.SelectedValue == "SW")
                {
                    e.Row.Cells[3].Visible = true;
                    e.Row.Cells[5].Visible = true;
                }
                else
                {
                    e.Row.Cells[3].Visible = false;
                    e.Row.Cells[5].Visible = false;
                }

            }
        }

        protected void gvCustomFields_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Label lblFieldID = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblFieldID") as Label;
            Label lblFieldName = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblFieldName") as Label;
            Label lblFieldType = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblFieldType") as Label;
            Label lblDropDownType = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblGDropDownType") as Label;
            Label lblCalculationType = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblCalculationType") as Label;
            Label lblGrossincluded = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblGGrossincluded") as Label;
            Label lblDependencyField = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblDependencyField") as Label;
            Label lblDependantDts = gvCustomFields.Rows[e.NewEditIndex].FindControl("lblDependantDts") as Label;

            gvCustomFields.EditIndex = e.NewEditIndex;
            DisplayData();

            TextBox txtFieldName = gvCustomFields.Rows[e.NewEditIndex].FindControl("txtFieldName") as TextBox;
            DropDownList ddlFieldType = gvCustomFields.Rows[e.NewEditIndex].FindControl("ddlFieldType") as DropDownList;
            DropDownList ddlDropDownType = gvCustomFields.Rows[e.NewEditIndex].FindControl("ddlDropDownType") as DropDownList;
            DropDownList ddlCalculationType = gvCustomFields.Rows[e.NewEditIndex].FindControl("ddlCalclType") as DropDownList;
            CheckBox chckGrossincluded = gvCustomFields.Rows[e.NewEditIndex].FindControl("chckGrossInc") as CheckBox;
            DropDownList ddlDependencyField = gvCustomFields.Rows[e.NewEditIndex].FindControl("ddlDependencyField") as DropDownList;
            DropDownList ddlDependandDts = gvCustomFields.Rows[e.NewEditIndex].FindControl("ddlDependandDts") as DropDownList;

            string SPCalType = "USP_GetCalculationType";
            Hashtable HtCalType = new Hashtable();
            HtCalType.Add("@Type", ddlType.SelectedValue);
            System.Data.DataTable CalTypeDT = config.ExecuteAdaptorAsyncWithParams(SPCalType, HtCalType).Result;
            if (CalTypeDT.Rows.Count > 0)
            {
                ddlCalculationType.DataValueField = "CalType";
                ddlCalculationType.DataTextField = "CalType";
                ddlCalculationType.DataSource = CalTypeDT;
                ddlCalculationType.DataBind();
            }

            string ProcName = "USP_GetDependantDuties";
            Hashtable Htn = new Hashtable();
            System.Data.DataTable DTn = config.ExecuteAdaptorAsyncWithParams(ProcName, Htn).Result;
            if (DTn.Rows.Count > 0)
            {
                ddlDependandDts.DataValueField = "fieldname";
                ddlDependandDts.DataTextField = "fieldname";
                ddlDependandDts.DataSource = DTn;
                ddlDependandDts.DataBind();
            }

            ddlDependandDts.Items.Insert(0, "Select");

            string ProcedureName = "USP_GetCustomFieldsByType";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@Type", ddlType.SelectedValue);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;

            DataTable DropDownDT = new DataTable();
            DropDownDT.Columns.Add("FieldID");
            DropDownDT.Columns.Add("FieldName");
            DataRow dr = DropDownDT.NewRow();
            dr["FieldID"] = "0";
            dr["FieldName"] = "--Select--";
            DropDownDT.Rows.Add(dr);

            for (var i = 0; i < DT.Rows.Count; i++)
            {
                var FieldName = DT.Rows[i]["FieldName"].ToString();
                var FieldType = DT.Rows[i]["FieldType"].ToString();
                var FieldID = DT.Rows[i]["FieldID"].ToString();
                var DropDownType = DT.Rows[i]["DropDownType"].ToString();
                if (FieldType == "DropDown")
                {
                    DataRow dr2 = DropDownDT.NewRow();
                    dr2["FieldID"] = FieldID;
                    dr2["FieldName"] = FieldName;
                    DropDownDT.Rows.Add(dr2);
                }
            }

            if (DropDownDT.Rows.Count > 0)
            {
                ddlDependencyField.DataValueField = "FieldID";
                ddlDependencyField.DataTextField = "FieldName";
                ddlDependencyField.DataSource = DropDownDT;
                ddlDependencyField.DataBind();
            }

            if (lblFieldType.Text != "")
            {
                ddlFieldType.SelectedValue = lblFieldType.Text;
            }
            if (lblDropDownType.Text != "")
            {
                ddlDropDownType.SelectedValue = lblDropDownType.Text;
            }
            if (lblCalculationType.Text != "")
            {
                ddlCalculationType.SelectedValue = lblCalculationType.Text;
            }
            if (lblGrossincluded.Text != "")
            {
                if (lblGrossincluded.Text == "True")
                {
                    chckGrossincluded.Checked = true;
                }
                else
                {
                    chckGrossincluded.Checked = false;
                }
            }
            if (lblDependencyField.Text != "")
            {
                ddlDependencyField.SelectedItem.Text = lblDependencyField.Text;
            }

            if (lblDependantDts.Text != "Select" && lblDependantDts.Text!="")
            {
                ddlDependandDts.SelectedValue = lblDependantDts.Text;
            }

        }

        protected void gvCustomFields_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            //lblresult.Text = "";
            gvCustomFields.EditIndex = -1;
            DisplayData();
        }

        protected void gvCustomFields_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int RowIndex = Convert.ToInt16(e.RowIndex);

            Label lblFieldID = gvCustomFields.Rows[RowIndex].FindControl("lblFieldID") as Label;
            TextBox lblFieldName = gvCustomFields.Rows[RowIndex].FindControl("txtFieldName") as TextBox;
            DropDownList lblFieldType = gvCustomFields.Rows[RowIndex].FindControl("ddlFieldType") as DropDownList;
            DropDownList lblDropDownType = gvCustomFields.Rows[RowIndex].FindControl("ddlDropDownType") as DropDownList;
            DropDownList lblCalculationType = gvCustomFields.Rows[RowIndex].FindControl("ddlCalclType") as DropDownList;
            CheckBox lblGrossincluded = gvCustomFields.Rows[RowIndex].FindControl("chckGrossInc") as CheckBox;
            DropDownList lblDependencyField = gvCustomFields.Rows[RowIndex].FindControl("ddlDependencyField") as DropDownList;
            DropDownList lblDependantDts = gvCustomFields.Rows[RowIndex].FindControl("ddlDependandDts") as DropDownList;


            var FieldID = lblFieldID.Text;
            var FieldName = lblFieldName.Text;
            var FieldType = lblFieldType.Text;
            var DropDownType = lblDropDownType.Text;
            var CalculationType = lblCalculationType.Text;
            var GrossIncluded = lblGrossincluded.Checked;
            var Type = ddlType.SelectedValue;
            string CreatedBy = UserName;
            string TableName = "";
            if (Type == "SW")
            {
                TableName = "ContractDetailsSW";
            }
            else
            {
                TableName = "EmpAttendance";
            }
            var DepedencyField = lblDependencyField.SelectedValue;
            var DependantDts = lblDependantDts.SelectedValue;

            string SPName = "USP_CreateCustomField";
            Hashtable HtAddcustomFields = new Hashtable();
            HtAddcustomFields.Add("@Type", Type);
            HtAddcustomFields.Add("@FieldID", FieldID);
            HtAddcustomFields.Add("@FieldName", FieldName);
            HtAddcustomFields.Add("@FieldType", FieldType);
            HtAddcustomFields.Add("@TableName", TableName);
            HtAddcustomFields.Add("@CreatedBy", CreatedBy);
            HtAddcustomFields.Add("@DropDownType", DropDownType);
            HtAddcustomFields.Add("@CalcultionType", CalculationType);
            HtAddcustomFields.Add("@GrossIncluded", GrossIncluded);
            HtAddcustomFields.Add("@dependencyField", DepedencyField);
            HtAddcustomFields.Add("@DependantDts", DependantDts);

            var IRecordStatus = config.ExecuteNonQueryParamsAsync(SPName, HtAddcustomFields).Result;
            if (IRecordStatus > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Updated Successfully');", true);
                gvCustomFields.EditIndex = -1;
                DisplayData();
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Field Not Updated.Because The Field Already Exist. NOTE:Field Names Must Be Unique');", true);
                gvCustomFields.EditIndex = -1;
                DisplayData();
                return;
            }
        }
    }
}
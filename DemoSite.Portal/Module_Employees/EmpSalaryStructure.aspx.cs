using KLTS.Data;
using DemoSite.Portal.DAL;
using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DemoSite.Portal
{
    public partial class EmpSalaryStructure : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string BranchID = "";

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
                }
            }
            catch (Exception ex)
            {
                GoToLoginPage();
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            Bindfields();
        }

        public void GoToLoginPage()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Your Session Expired.Please Login');", true);
            Response.Redirect("~/login.aspx");
        }

        protected void GetWebConfigdata()
        {
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
        }

        protected void txtEmpid_TextChanged(object sender, EventArgs e)
        {
            GetEmpName();
            LoadIDList();
        }

        protected void txtName_TextChanged(object sender, EventArgs e)
        {
            GetEmpid();
            LoadIDList();
        }

        public string GetFameEmpid()
        {
            string empid = txtEmpid.Text.Substring(0, txtEmpid.Text.IndexOf("-")).Trim();

            return empid;
        }

        protected void GetEmpName()
        {
            if (txtEmpid.Text.Length > 0)
            {
                hidempID.Value = txtEmpid.Text;

                string empid = GetFameEmpid();


                string Sqlqry = "select (empfname+' '+empmname+' '+emplname) as empname,EmpDesgn from empdetails where Branch in (" + BranchID + ") and empid='" + empid + "'  ";
                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Sqlqry).Result;
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        txtName.Text = dt.Rows[0]["empname"].ToString();
                        txtdesignation.Text = dt.Rows[0]["EmpDesgn"].ToString();
                    }
                    catch (Exception ex)
                    {
                        // MessageLabel.Text = ex.Message;
                    }
                }
                else
                {
                    txtEmpid.Text = "";
                    txtName.Text = "";
                }
            }

        }

        protected void GetEmpid()
        {

            #region  Old Code
            string Sqlqry = "select  empid+'- '+oldempid Empid,EmpDesgn from empdetails where Branch in (" + BranchID + ") and (empfname+' '+empmname+' '+emplname)  like '" + txtName.Text + "%' and  empid like '" + EmpIDPrefix + "%' ";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(Sqlqry).Result;
            if (dt.Rows.Count > 0)
            {
                try
                {
                    txtEmpid.Text = dt.Rows[0]["Empid"].ToString();
                    txtdesignation.Text = dt.Rows[0]["EmpDesgn"].ToString();
                }
                catch (Exception ex)
                {
                    // MessageLabel.Text = ex.Message;
                }
            }
            else
            {
                txtEmpid.Text = "";
                txtName.Text = "";
            }
            #endregion // End Old Code


        }

        protected void LoadIDList()
        {
            string Empid = "";
            if (txtEmpid.Text.Length > 0)
            {
                Empid = GetFameEmpid();
            }
            string qry = "select distinct id from EmpSalaryStrucure_data where empid='" + Empid + "'";
            DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;
            if (dt.Rows.Count > 0)
            {
                ddlID.DataValueField = "ID";
                ddlID.DataTextField = "ID";
                ddlID.DataSource = dt;
                ddlID.DataBind();
            }
            ddlID.Items.Insert(0, "-Select-");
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

        protected DataTable GetSalStrData()
        {
            string ProcedureName = "USP_GetEMpSalStr_Data";
            Hashtable Htclientids = new Hashtable();
            Htclientids.Add("@EmpID", GetFameEmpid());
            Htclientids.Add("@ID", ddlID.SelectedValue);
            System.Data.DataTable DT = config.ExecuteAdaptorAsyncWithParams(ProcedureName, Htclientids).Result;
            return DT;
        }

        protected void Bindfields()
        {
            var EmpId = txtEmpid.Text;
            var hempID = hidempID.Value;
            DataTable FieldsDT = LoadCustomFields();
            StringBuilder sb = new StringBuilder();
            int tdcount = 0, trCount = 1;
            var trstart = "<tr style='height: 40px'>";
            var trend = "</tr>";
            sb.Append("<table>");
            for (int i = 0; i < FieldsDT.Rows.Count; i++)
            {
                var FieldName = FieldsDT.Rows[i]["FieldName"].ToString();
                var FieldType = FieldsDT.Rows[i]["FieldType"].ToString();
                var FieldID = FieldsDT.Rows[i]["FieldID"].ToString();
                var DropDownType = FieldsDT.Rows[i]["DropDownType"].ToString();

                if (FieldName != "Designation" && FieldName != "Category" && FieldName != "CSNo")
                {
                    if (tdcount == 0 || tdcount % 4 == 0)
                    {
                        sb.Append(trstart);
                    }
                    sb.Append("<td style='padding-left:10px'>" + FieldName + "<span style='display:none'>" + FieldID + "</span></td>");
                    tdcount++;
                    if (FieldType == "TextBox")
                    {
                        var ID = "txt" + FieldName.Replace(" ", string.Empty);
                        var txtID = "<input name='txtTextBox' type='text' runat='server' class='form-control'  id='" + ID + "' />";
                        sb.Append("<td style='padding-left:15px'>" + txtID + "</td>");
                        tdcount++;
                    }
                    if (FieldType == "DropDown")
                    {
                        var ddlID = "ddl" + FieldName.Replace(" ", string.Empty);
                        var selectID = "<select id='" + ddlID + "' runat='server' class='form-control'> ";
                        var options = "";
                        var DDDT = LoadCustomFieldDropDowns(FieldID, DropDownType);
                        for (var j = 0; j < DDDT.Rows.Count; j++)
                        {
                            var DropDown_Id = DDDT.Rows[j]["DropDown_Id"].ToString();
                            var DropDown_Value = DDDT.Rows[j]["DropDown_Value"].ToString();
                            options = options + "<option value='" + DropDown_Id + "'>" + DropDown_Value + "</option>";
                        }
                        selectID = selectID + options + "</select>";
                        sb.Append("<td style='padding-left:15px'>" + selectID + "</td>");
                        tdcount++;
                    }

                    if (FieldType == "CheckBox")
                    {
                        var ID = "chk" + FieldName.Replace(" ", string.Empty);
                        var ChkID = "<input type = 'checkbox' id ='" + ID + "' name = 'chkcheckbox'  value = 'False' >";
                        sb.Append("<td style='padding-left:15px'>" + ChkID + "</td>");
                        tdcount++;
                    }

                    if (tdcount % 4 == 0)
                    {
                        sb.Append(trend);
                    }
                }
            }
            sb.Append("</table>");
            ltTable.Text = sb.ToString();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var FieldsDT = LoadCustomFields();
            for (var i = 0; i < FieldsDT.Rows.Count; i++)
            {
                var FieldName = FieldsDT.Rows[i]["FieldName"].ToString();
                var FieldType = FieldsDT.Rows[i]["FieldType"].ToString();
                var FieldID = FieldsDT.Rows[i]["FieldID"].ToString();
                var DropDownType = FieldsDT.Rows[i]["DropDownType"].ToString();
                if (FieldType == "TextBox")
                {
                    var ID = "txt" + FieldName.Replace(" ", string.Empty);
                    TextBox txt = Page.FindControl("ltTable").FindControl(ID) as TextBox;
                    var value = txt.Text;
                }
            }
        }

        protected void Btn_Renewal_Click(object sender, EventArgs e)
        {
            if (txtEmpid.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Select  Emp ID/Name');", true);
                return;
            }
            else
            {
                txtID.Text = GlobalData.Instance.LoadMaxId(GetFameEmpid());
                ddlID.SelectedIndex = 0;
                txtStartingDate.Text = txtEndingDate.Text = "";
            }
        }


    }
}
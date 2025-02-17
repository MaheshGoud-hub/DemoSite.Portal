using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using KLTS.Data;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Settings
{
    public partial class AddLoanTypes : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["UserId"] != null && Session["AccessLevel"] != null)
                    {
                    }
                    else
                    {
                        Response.Redirect("login.aspx");
                    }

                    Displaydata();
                }

            }
            catch (Exception ex)
            {

            }
        }

        private void Displaydata()
        {
            Txt_LoanTypes.Text = "";

            DataTable DtLoanTypes = GlobalData.Instance.Get_LoanTypes();
            if (DtLoanTypes.Rows.Count > 0)
            {
                GV_LoanType.DataSource = DtLoanTypes;
                GV_LoanType.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Loan Types Are Not Avialable');", true);
                return;
            }

        }

        protected void Btn_LoanType_Click(object sender, EventArgs e)
        {
            try
            {
                var LoanType = string.Empty;
                var IRecordStatus = 0;

                if (Txt_LoanTypes.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Enter Loan Type.');", true);
                    return;
                }

                LoanType = Txt_LoanTypes.Text.Trim();

                Hashtable HtSPParameters = new Hashtable();
                var ProcedureName = "Add_LoanTypes";
                HtSPParameters.Add("@LoanType", LoanType);

                IRecordStatus = config.ExecuteNonQueryParamsAsync(ProcedureName, HtSPParameters).Result;
                if (IRecordStatus > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Loan Type Added SucessFully.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Loan Type Not  Added. Because The Loan Type Already Exist. NOTE:Loan Types Are UNIQUE');", true);
                }
                Displaydata();

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert(' Please Contact Your Admin..');", true);
                return;
            }

        }

        protected void GV_LoanType_RowUpdating1(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                Label LoanId = GV_LoanType.Rows[e.RowIndex].FindControl("lblLoanId") as Label;
                TextBox LoanType = GV_LoanType.Rows[e.RowIndex].FindControl("TxtLoanType") as TextBox;
                if (LoanType.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Enter the Loan Type');", true);
                    return;
                }
                var Loan_Type = string.Empty;
                var ProcedureName = string.Empty;
                var IRecordStatus = 0;
                Hashtable HtSPParameters = new Hashtable();
                Loan_Type = LoanType.Text.Trim();
                ProcedureName = "Upd_LoanTypes";
                HtSPParameters.Add("@LoanType", Loan_Type);
                HtSPParameters.Add("@ID", LoanId.Text);
                IRecordStatus = config.ExecuteNonQueryParamsAsync(ProcedureName, HtSPParameters).Result;
                if (IRecordStatus > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Loan Type Updated  SucessFully.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Loan Type Not Updated.Because The Name Already Exist. NOTE:Loan Types Are UNIQUE');", true);
                }
                GV_LoanType.EditIndex = -1;
                Displaydata();
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Please Contact Admin.');", true);
                return;
            }
        }

        protected void GV_LoanType_RowEditing1(object sender, GridViewEditEventArgs e)
        {
            GV_LoanType.EditIndex = e.NewEditIndex;
            Displaydata();
        }

        protected void GV_LoanType_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GV_LoanType.EditIndex = -1;
            Displaydata();
        }

        protected void GV_LoanType_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GV_LoanType.PageIndex = e.NewPageIndex;
            Displaydata();
        }

    }
}
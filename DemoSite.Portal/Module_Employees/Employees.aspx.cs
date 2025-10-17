using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using KLTS.Data;
using DemoSite.Portal.DAL;
//using System.Windows.Controls;

namespace DemoSite.Portal
{
    public partial class Employees : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
        string EmpIDPrefix = "";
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
                    DisplayData();
                    EmpEnrolmentPageRedirect();
                }
                

            }
            catch (Exception ex)
            {

            }
        }
        public void EmpEnrolmentPageRedirect()
        {

            string uname = Session["UserId"] as string;

            if (String.IsNullOrEmpty(uname) == false)
            {
                string qry = "select isnull(KYCEnrol,0) as KYC from logindetails where username='" + Session["UserId"].ToString() + "'";
                DataTable dt = config.ExecuteAdaptorAsyncWithQueryParams(qry).Result;

                bool KYC = false;

                if (dt.Rows.Count > 0)
                {
                    KYC = bool.Parse(dt.Rows[0]["KYC"].ToString());
                }

                if (KYC == true)
                {
                    pageredirectid.Attributes["href"] = "EnrolEmp.aspx";
                }
                else
                {
                    pageredirectid.Attributes["href"] = "AddEmployee.aspx";

                }
            }
            else
            {
                pageredirectid.Attributes["href"] = "AddEmployee.aspx";

            }
        }
        public void DisplayData()
        {
            DataTable DtEmployees = new DataTable();
           DataTable dtBranch = new DataTable();

            int OrderBy = 1;
             //DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);
             dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

           // DataTable DtEmployees = GlobalData.Instance.LoadActiveEmployeesOrderBy(EmpIDPrefix, OrderBy, dtBranch);
           
            DtEmployees = GlobalData.Instance.LoadActiveEmployeesOrderBy(EmpIDPrefix, OrderBy, dtBranch);
            if (DtEmployees.Rows.Count > 0)
            {
                gvemployee.DataSource = DtEmployees;
                gvemployee.DataBind();
            }
            else
            {
                gvemployee.DataSource = null;
                gvemployee.DataBind();


                ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('There is No employees . ');", true);
            }
            //DtEmployees.Dispose();
        }

        protected void GetWebConfigdata()
        {
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            BranchID = Session["BranchID"].ToString();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchResult();
        }
        public void SearchResult()
        {
            lblMsg.Text = "";
            lblSuc.Text = "";


            try
            {
                DataTable dtBranch = new DataTable();
                DataTable DtSearchEmployee = new DataTable();

                if (txtsearch.Text.Trim().Length == 0)
                {
                    lblMsg.Text = "Please Enter The Employee ID/Name. Whatever You Want To Search";
                    return;
                }
                Hashtable HtSearchEmployee = new Hashtable();
               // DtSearchEmployee = null;
                var SPName = "IMSearchEmployeeIdorName";
                var SearchedEmpIdOrName = "";
                int Type = ddlSelect.SelectedIndex;


                SearchedEmpIdOrName = txtsearch.Text;

                 //DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);
                dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);
                HtSearchEmployee.Add("@EmpidorName", SearchedEmpIdOrName);
                HtSearchEmployee.Add("@empidprefix", EmpIDPrefix);
                HtSearchEmployee.Add("@Type", ddlSelect.SelectedIndex);
                HtSearchEmployee.Add("@Branch", dtBranch);

                DtSearchEmployee = config.ExecuteAdaptorAsyncWithParams(SPName, HtSearchEmployee).Result;



                if (DtSearchEmployee.Rows.Count > 0)
                {
                    gvemployee.DataSource = DtSearchEmployee;
                    gvemployee.DataBind();
                }
                else
                {
                    gvemployee.DataSource = null;
                    gvemployee.DataBind();
                    lblMsg.Text = "There are no Employees";
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Your Session Expired . Please Login";
            }
        }

        protected void lbtn_Select_Click(object sender, EventArgs e)
        {
            try
            {

                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblempid");
                Response.Redirect("ViewEmployee.aspx?Empid=" + lblid.Text, false);

            }
            catch (Exception ex)
            {
                lblMsg.Text = "Your Session Expired . Please Login";
            }

        }

        protected void lbtn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblempid");
                Response.Redirect("ModifyEmployee.aspx?Empid=" + lblid.Text, false);
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Your Session Expired . Please Login";

            }

        }

        protected void gvemployee_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var EMPID = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label status = (Label)e.Row.FindControl("lblempGen") as Label;
                Label lblempid = (Label)e.Row.FindControl("lblempid") as Label;
                ImageButton edit = (ImageButton)e.Row.FindControl("lbtn_Edit") as ImageButton;

                edit.Visible = true;
                if (status.Text == "INACTIVE")
                {
                    e.Row.ForeColor = System.Drawing.Color.Red;
                }
            }
            }

        protected void linkapprove_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblempid");
                Response.Redirect("ApproveEmployee.aspx?Empid=" + lblid.Text, false);
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Your Session Expired . Please Login";

            }
        }

        protected void lbtn_clntman_Click(object sender, ImageClickEventArgs e)
        {

            try
            {
                ImageButton thisTextBox = (ImageButton)sender;
                GridViewRow thisGridViewRow = (GridViewRow)thisTextBox.Parent.Parent;
                Label lblid = (Label)thisGridViewRow.FindControl("lblempid");
                Response.Redirect("EmpShiftDetails.aspx?Empid=" + lblid.Text, false);
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Your Session Expired . Please Login";
            }

        }
    }
}
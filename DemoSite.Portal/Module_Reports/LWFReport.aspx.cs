using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using KLTS.Data;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Reports
{
    public partial class LWFReport : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();
        GridViewExportUtil gve = new GridViewExportUtil();
       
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
                    if (this.Master != null)
                    {
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("sli2");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }
                    LoadYears();
                    LoadLWFStatenames();
                }
            }
            catch (Exception ex)
            {

            }

        }
        protected void GetWebConfigdata()
        {

            BranchID = Session["BranchID"].ToString();
        }

        protected void LoadYears()
        {
            string SPName = "LWFReport";
            Hashtable ht = new Hashtable();
            ht.Add("@Type", "LoadYears");
            DataTable Dt = config.ExecuteAdaptorAsyncWithParams(SPName,ht).Result;
            if (Dt.Rows.Count > 0)
            {
                ddlYears.DataValueField = "Val";
                ddlYears.DataTextField = "Year";
                ddlYears.DataSource = Dt;
                ddlYears.DataBind();
            }

        }

        protected void LoadLWFStatenames()
        {

            string SPName = "LWFReport";
            Hashtable ht = new Hashtable();
            ht.Add("@Type", "LoadLWFStates");
            ht.Add("@Year", ddlYears.SelectedValue);
            DataTable Dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (Dt.Rows.Count > 0)
            {
                ddlLWFState.DataValueField = "StateID";
                ddlLWFState.DataTextField = "State";
                ddlLWFState.DataSource = Dt;
                ddlLWFState.DataBind();
            }

            ddlLWFState.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All", "0"));
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            
            GVList.DataSource = null;
            GVList.DataBind();


            string sqlqry = string.Empty;

            var SPName = "";
            Hashtable HTPaysheet = new Hashtable();
            SPName = "LWFReport";

            string Year = ddlYears.SelectedValue;
            string LWFState = ddlLWFState.SelectedValue;

            if (ddlLWFState.SelectedIndex == 0)
            {
                LWFState = "%";
            }

            DataTable dtBranch = GlobalData.Instance.LoadBranchOnUserID(BranchID);

            HTPaysheet.Add("@Type", "LWFDedReport");
            HTPaysheet.Add("@Year", ddlYears.SelectedValue);
            HTPaysheet.Add("@State", LWFState);
            HTPaysheet.Add("@Branch", dtBranch);

            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, HTPaysheet).Result;

            if (dt.Rows.Count > 0)
            {
                GVList.DataSource = dt;
                GVList.DataBind();
                lbtn_Export.Visible = true;
            }
            else
            {
                GVList.DataSource = null;
                GVList.DataBind();
                ScriptManager.RegisterStartupScript(this, GetType(), "showlalert", "alert('No records found');", true);

            }

        }
        protected void ClearData()
        {
            GVList.DataSource = null;
            GVList.DataBind();
            lbtn_Export.Visible = false;
        }

        protected void lbtn_Export_Click(object sender, EventArgs e)
        {
            gve.NewExport( ddlYears.SelectedItem.Text+"-LWFReport.xlsx", this.GVList);
        }

        protected void ddlYears_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLWFStatenames();
        }
    }
}
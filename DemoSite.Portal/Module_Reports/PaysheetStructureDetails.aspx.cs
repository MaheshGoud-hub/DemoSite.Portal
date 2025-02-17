using System;
using System.Collections;
using System.Globalization;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Reports
{
    public partial class PaysheetStructureDetails : System.Web.UI.Page
    {
        AppConfiguration config = new AppConfiguration();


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
                    if (this.Master != null)
                    {
                        HtmlControl emplink = (HtmlControl)this.Master.Master.FindControl("ContentPlaceHolder1").FindControl("s4");
                        if (emplink != null)
                        {
                            emplink.Attributes["class"] = "current";
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "Show alert", "alert('Your Session Expired');", true);
                Response.Redirect("~/Login.aspx");
            }

        }

        protected void btn_Submit_Click(object sender, EventArgs e)
        {

            GVData.DataSource = null;
            GVData.DataBind();


            var SPName = "GetPaysheetandBillWages";
            Hashtable ht = new Hashtable();
            ht.Add("@Type", ddlType.SelectedValue);
            DataTable dt = config.ExecuteAdaptorAsyncWithParams(SPName, ht).Result;

            if (dt.Rows.Count > 0)
            {
                GVData.DataSource = dt;
                GVData.DataBind();

            }

        }

        protected void GVData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //add the thead and tbody section programatically
                e.Row.TableSection = TableRowSection.TableHeader;
            }


        }
    }
}
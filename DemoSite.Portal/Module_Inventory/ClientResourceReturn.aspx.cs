using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KLTS.Data;
using DemoSite.Portal.DAL;

namespace DemoSite.Portal.Module_Inventory
{
    public partial class ClientResourceReturn : System.Web.UI.Page
    {
        AppConfiguration Config = new AppConfiguration();
        GridViewExportUtil GVUtill = new GridViewExportUtil();
        DataTable dt;

        string EmpIDPrefix = "";
        string CmpIDPrefix = "";
        string Created_By = "";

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
                        Response.Redirect("Login.aspx");
                    }


                    LoadClientNames();
                    LoadClientList();
                    txtMATERIALIssuedate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
            }
            catch (Exception ex)
            {

            }
        }

        

        public void GoToLoginPage()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "alert('Your Session Expired.Please Login');", true);
            Response.Redirect("~/login.aspx");
        }

        public void LoadClientResources()
        {
            string qry = "select distinct ClientResourceID from ClientResourceDetails where clientid='" + ddlclientid.SelectedValue + "'";
            DataTable dt = Config.ExecuteReaderWithQueryAsync(qry).Result;

            if (dt.Rows.Count > 0)
            {
                ddlResourceID.DataTextField = "ClientResourceID";
                ddlResourceID.DataValueField = "ClientResourceID";
                ddlResourceID.DataSource = dt;
                ddlResourceID.DataBind();
                ddlResourceID.Items.Insert(0, "-Select-");
            }
            else
            {
                ddlResourceID.Items.Clear();
            }
        }

        public void LoadItemsbyInventoryCategory()
        {

            string qry = "select inv.ItemID,itemname,qty,Price, Remarks,case  convert(nvarchar(10),ValidityTill,103) when '01/01/1900' then '' else convert(nvarchar(10),ValidityTill,103) end as ValidityTill,Crd.ReturnQty,(crd.qty-Crd.ReturnQty) balance from ClientResourceDetails crd inner join invstockitemlist inv on inv.itemid=crd.itemid where ClientResourceID='" + ddlResourceID.SelectedValue + "' order by ItemID";
            DataTable dt = Config.ExecuteReaderWithQueryAsync(qry).Result;

            string remarks = "";

            if (dt.Rows.Count > 0)
            {
                txtRemarks.Text = dt.Rows[0]["Remarks"].ToString();

                gvresources.DataSource = dt;
                gvresources.DataBind();

                UpGv.Update();

                GetTotal();
            }
        }

        protected void LoadClientNames()
        {
            string qry = "select Clientid,Clientname from clients  order by clientname";
            DataTable DtClientids = Config.ExecuteReaderWithQueryAsync(qry).Result;
            if (DtClientids.Rows.Count > 0)
            {
                ddlCname.DataValueField = "Clientid";
                ddlCname.DataTextField = "clientname";
                ddlCname.DataSource = DtClientids;
                ddlCname.DataBind();
            }
            ddlCname.Items.Insert(0, "-Select-");

        }

        protected void LoadClientList()
        {
            string qry = "select Clientid from clients  order by clientid";
            DataTable DtClientNames = Config.ExecuteReaderWithQueryAsync(qry).Result;
            if (DtClientNames.Rows.Count > 0)
            {
                ddlclientid.DataValueField = "Clientid";
                ddlclientid.DataTextField = "Clientid";
                ddlclientid.DataSource = DtClientNames;
                ddlclientid.DataBind();
            }
            ddlclientid.Items.Insert(0, "-Select-");
        }

        protected void GetWebConfigdata()
        {
            EmpIDPrefix = Session["EmpIDPrefix"].ToString();
            CmpIDPrefix = Session["CmpIDPrefix"].ToString();
            Created_By = Session["UserID"].ToString();
        }

        protected void ddlclientid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlclientid.SelectedIndex > 0)
            {
                string SqlQryGetCname = "select clientid from clients where clientid='" + ddlclientid.SelectedValue + "'";
                DataTable dt;
                dt = Config.ExecuteReaderWithQueryAsync(SqlQryGetCname).Result;

                ddlCname.SelectedValue = dt.Rows[0]["clientid"].ToString();

                LoadClientResources();
                ArearZoneNames();

            }

        }

        protected void ddlCname_OnSelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlCname.SelectedIndex > 0)
            {
                string SqlQryGetCname = "select clientid from clients where clientid='" + ddlCname.SelectedValue + "'";
                DataTable dt;
                dt = Config.ExecuteReaderWithQueryAsync(SqlQryGetCname).Result;

                if (dt.Rows.Count > 0)
                {
                    ddlclientid.SelectedValue = dt.Rows[0]["clientid"].ToString();
                }

                LoadClientResources();
                ArearZoneNames();
            }
        }

        protected void btncalculate_Click(object sender, EventArgs e)
        {
            GetTotal();

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                #region check employee id
                if (ddlclientid.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Please Select Client Id');", true);
                    return;
                }
                #endregion

                if (rdbNew.Checked == false && rdbOLD.Checked == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Please Select Items CLOSED Or RUNNING');", true);
                    return;
                }

                string qry = "";
                DataTable dt = null;

                foreach (GridViewRow gvr in gvresources.Rows)
                {
                    CheckBox cbcheck = sender as CheckBox;
                    Control ctrlone = gvr.FindControl("CbChecked") as CheckBox;
                    CheckBox chkresource = (CheckBox)ctrlone;
                    if (chkresource != null)
                    {
                        if (chkresource.Checked)
                        {
                            #region Begin Individual Resource Details of the employee



                            TextBox tb = (TextBox)gvr.FindControl("txtresourceprice");
                            Label resourcename = (Label)gvr.FindControl("lblresourcename");
                            Label lblresourceid = (Label)gvr.FindControl("lblresourceid");
                            Label txtIssuedQty = (Label)gvr.FindControl("txtQty");
                            TextBox txtQty = (TextBox)gvr.FindControl("txtReturnQty");
                            Label txtBalance = (Label)gvr.FindControl("txtBalance");
                            RadioButton REUSABEL = (RadioButton)gvr.FindControl("rdbREUSABEL");
                            RadioButton SCRAP = (RadioButton)gvr.FindControl("rdbSCRAP");


                            if (txtIssuedQty.Text == "")
                            {
                                txtIssuedQty.Text = "0";
                            }

                            if (txtQty.Text == "")
                            {
                                txtQty.Text = "0";
                            }

                            if (float.Parse(txtQty.Text) > float.Parse(txtBalance.Text))
                            {
                                gvr.ForeColor = System.Drawing.Color.Red;
                                ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Resources cant be returned as return quantity is exceeding the issued quantity ');", true);
                                return;

                            }
                            else
                            {
                                gvr.ForeColor = System.Drawing.Color.Black;
                            }

                            if (REUSABEL.Checked == false && SCRAP.Checked == false)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Please Select Items Reusable Or Scrap');", true);
                                return;
                            }
                            else
                            {
                                gvr.ForeColor = System.Drawing.Color.Black;
                            }

                        }

                        #endregion
                    }
                }






                int currentrowindex = 0;
                int CheckAtleastOne = 0;

                string ClientID = ddlclientid.SelectedValue;
                string SqlqryForResourceAlloc = string.Empty;
                string ResourceID = ddlResourceID.SelectedValue;
                string Remarks = txtRemarks.Text;
                float amount = 0;
                double sum = 0;


                string MATERIALReturneddate = "";
                string ReturnedBy = "";
                string CLOSEDorRUNNINGUNIT = "C";



                if (txtMATERIALIssuedate.Text.Trim().Length != 0)
                {
                    MATERIALReturneddate = Timings.Instance.CheckDateFormat(txtMATERIALIssuedate.Text);
                }
                else
                {
                    MATERIALReturneddate = "01/01/1900";
                }

                ReturnedBy = TxtReferedBy.Text;

                if (rdbOLD.Checked)
                    CLOSEDorRUNNINGUNIT = "N";


                DataTable DtAddResource = null;
                var IRecordStatus = 0;

                Hashtable HTInserResource = new Hashtable();
                string SPName = "AddResourcesClientwise";
                string paidamt = "";

                if (gvresources.Rows.Count > 0)
                {

                    #region For Each for Gridview Indvidual Rows
                    foreach (GridViewRow gvr in gvresources.Rows)
                    {
                        CheckBox cbcheck = sender as CheckBox;
                        Control ctrlone = gvr.FindControl("CbChecked") as CheckBox;
                        CheckBox chkresource = (CheckBox)ctrlone;
                        if (chkresource != null)
                        {
                            if (chkresource.Checked)
                            {
                                #region Begin Individual Resource Details of the employee

                                int Qty = 0;
                                float TotalPrice = 0;
                                var ValiditityTill = string.Empty;
                                var Condition = "R";

                                CheckAtleastOne = 1;
                                TextBox tb = (TextBox)gvr.FindControl("txtresourceprice");
                                Label resourcename = (Label)gvr.FindControl("lblresourcename");
                                Label lblresourceid = (Label)gvr.FindControl("lblresourceid");
                                TextBox txtReturnQty = (TextBox)gvr.FindControl("txtReturnQty");
                                TextBox txtValiditityTill = (TextBox)gvr.FindControl("txtValiditityTill");
                                RadioButton REUSABEL = (RadioButton)gvr.FindControl("rdbREUSABEL");
                                RadioButton SCRAP = (RadioButton)gvr.FindControl("rdbSCRAP");


                                if (txtValiditityTill.Text.Trim().Length != 0)
                                {
                                    ValiditityTill = Timings.Instance.CheckDateFormat(txtValiditityTill.Text);
                                }
                                else
                                {
                                    ValiditityTill = "01/01/1900";
                                }

                                if (REUSABEL.Checked == true)
                                {
                                    Condition = "R";
                                }
                                else
                                {
                                    Condition = "S";
                                }


                                Qty = int.Parse(txtReturnQty.Text);
                                ResourceID = lblresourceid.Text;
                                amount = float.Parse(tb.Text);
                                TotalPrice = Qty * amount;
                                sum += TotalPrice;

                                #region Begin New code for Insert Resource Details as on 19/07/2014

                                HTInserResource.Clear();
                                HTInserResource.Add("@ClientID", ClientID);
                                HTInserResource.Add("@Itemid", ResourceID);
                                //HTInserResource.Add("@Qty", Qty*-1);
                                //HTInserResource.Add("@Price", amount * -1);
                                HTInserResource.Add("@Qty", Qty);
                                HTInserResource.Add("@Price", amount);
                                HTInserResource.Add("@Remarks", Remarks);
                                HTInserResource.Add("@validityTill", ValiditityTill);
                                HTInserResource.Add("@currentrowindex", currentrowindex + 1);
                                HTInserResource.Add("@IssueType", 'R');
                                HTInserResource.Add("@ClientResourceID", ddlResourceID.SelectedValue);
                                HTInserResource.Add("@Created_By", Created_By);
                                HTInserResource.Add("@MATERIALReturneddate", MATERIALReturneddate);
                                HTInserResource.Add("@ReturnedBy", ReturnedBy);
                                HTInserResource.Add("@CLOSEDorRUNNINGUNIT", CLOSEDorRUNNINGUNIT);
                                HTInserResource.Add("@Condition", Condition);

                                IRecordStatus = Config.ExecuteNonQueryParamsAsync(SPName, HTInserResource).Result;


                                #endregion End New code for Insert Resource Details as on 19/07/2014

                                currentrowindex++;

                                #endregion  //End  Individual Resource Details of the employee
                            }
                        }
                    }
                    #endregion  //End For Each for Gridview Indvidual Rows

                }
                if (IRecordStatus > 0)
                {
                    lblSuc.Text = "Details Added Successfully";
                }

                gvresources.PageIndex = 0;
                ClearData();
            }
            catch (Exception ex)
            {

            }

        }

        private void ArearZoneNames()
        {
            string Qry = "select Zone,d.DivisionName,Location from Clients c inner join Divisions D on d.DivisionId=c.Zone where clientID='" + ddlclientid.SelectedValue + "'";
            dt = Config.ExecuteReaderWithQueryAsync(Qry).Result;
            if (dt.Rows.Count > 0)
            {
                txtArea.Text = dt.Rows[0]["Location"].ToString();
                txtZone.Text = dt.Rows[0]["DivisionName"].ToString();

            }

        }

        protected void ClearData()
        {
            txttotal.Text = "0";
            ddlclientid.SelectedIndex = 0;
            ddlCname.SelectedIndex = 0;
            txtRemarks.Text = "";
            gvresources.DataSource = null;
            gvresources.DataBind();
            ddlResourceID.Items.Clear();
        }

        public void GetTotal()
        {
            try
            {
                float Total = 0;

                for (int i = 0; i < gvresources.Rows.Count; i++)
                {
                    CheckBox CbChecked = gvresources.Rows[i].FindControl("CbChecked") as CheckBox;
                    TextBox txtReturnQty = gvresources.Rows[i].FindControl("txtReturnQty") as TextBox;
                    TextBox txtresourceprice = gvresources.Rows[i].FindControl("txtresourceprice") as TextBox;

                    if (CbChecked.Checked == true)
                    {
                        Total += (Convert.ToSingle(txtReturnQty.Text) * Convert.ToSingle(txtresourceprice.Text));
                    }

                }

                txttotal.Text = (Total).ToString();
                UpTotal.Update();


            }
            catch (Exception ex)
            {

            }
        }

        string Loanno = "";

        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            float Total = 0;
            for (int i = 0; i < gvresources.Rows.Count; i++)
            {
                CheckBox CbChecked = gvresources.Rows[i].FindControl("CbChecked") as CheckBox;
                TextBox txtQty = gvresources.Rows[i].FindControl("txtQty") as TextBox;
                TextBox txtresourceprice = gvresources.Rows[i].FindControl("txtresourceprice") as TextBox;

                if (CbChecked.Checked == true)
                {

                    Total += (Convert.ToSingle(txtQty.Text) * Convert.ToSingle(txtresourceprice.Text));
                }
                else
                {
                    txttotal.Text = "";
                }
            }
            txttotal.Text = Total.ToString();
        }

        protected void CbChecked_CheckedChanged(object sender, EventArgs e)
        {

            GetTotal();

        }

        protected void txtQty_TextChanged1(object sender, EventArgs e)
        {
            GetTotal();
        }

        protected void txtPaidAmnt_TextChanged(object sender, EventArgs e)
        {

            GetTotal();
        }

        protected void ddlResourceID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlResourceID.SelectedIndex > 0)
            {
                LoadItemsbyInventoryCategory();
            }
        }

        protected void rdbOLDItems_CheckedChanged(object sender, EventArgs e)
        {
            try
            {


                if (rdbOLDItems.Checked == true)
                {
                    string qry = "select R.ResourceID ItemID,SI.ItemName,R.Price,0 as ReturnQty ,SI.ActualQuantity,1 as Qty,'' as Balance,'' ValidityTill,category from Resources R inner join invStockItemList SI on R.ResourceID=SI.ItemId where (category='Inventory') order by category,SI.ItemName";
                    DataTable dt = Config.ExecuteReaderWithQueryAsync(qry).Result;

                    if (dt.Rows.Count > 0)
                    {
                        gvresources.DataSource = dt;
                        gvresources.DataBind();
                    }
                    UpGv.Update();
                }
                else
                {
                    gvresources.DataSource = null;
                    gvresources.DataBind();
                }
                UpGv.Update();
            }

            catch (Exception ex)
            {

            }

        }

    }

}
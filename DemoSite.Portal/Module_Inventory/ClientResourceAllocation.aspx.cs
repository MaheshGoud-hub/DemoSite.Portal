using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KLTS.Data;
using DemoSite.Portal.DAL;


namespace DemoSite.Portal.Module_Inventory
{
    public partial class ClientResourceAllocation : System.Web.UI.Page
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

                    ClientInvIDauto();
                    LoadClientNames();
                    LoadClientList();
                    LoadItemsbyInventoryCategory();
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

        private void ClientInvIDauto()
        {
            //getloandata();
            int ClientResourceID;
            string selectqueryclientid = "select max(cast(ClientResourceID as int )) as ClientResourceID from ClientResourceDetails ";
            DataTable dt = Config.ExecuteReaderWithQueryAsync(selectqueryclientid).Result;

            if (dt.Rows.Count > 0)
            {
                //  DtEmpId = dtempid.Rows[dtempid.Rows.Count - 1][0].ToString();
                if (String.IsNullOrEmpty(dt.Rows[0]["ClientResourceID"].ToString()) == false)
                {
                    ClientResourceID = Convert.ToInt32(dt.Rows[0]["ClientResourceID"].ToString()) + 1;
                    txtResourceID.Text = ClientResourceID.ToString();
                }
                else
                {
                    ClientResourceID = int.Parse("1");
                    txtResourceID.Text = ClientResourceID.ToString();
                }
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

        public void LoadItemsbyInventoryCategory()
        {

            //string qry = "select R.ResourceID,SI.ItemName,R.Price,SI.ActualQuantity,1 as Qty,'' as Balance,category from Resources R inner join invStockItemList SI on R.ResourceID=SI.ItemId  order by category,SI.ItemName";

            string qry = "Select ItemId AS ResourceID, ItemName, 1 as Qty, Sellingprice AS Price, Category, ActualQuantity, '' as Balance from InvStockItemList where (Category in ('Others', 'General')) Order by category, SNo, ItemName ";

            DataTable dt = Config.ExecuteReaderWithQueryAsync(qry).Result;

            if (dt.Rows.Count > 0)
            {
                gvresources.DataSource = dt;
                gvresources.DataBind();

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
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Select Client Id');", true);
                    return;
                }
                #endregion

                if (rdbNew.Checked == false && rdbOLD.Checked == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Please Select Items New Or Old');", true);
                    return;
                }


                ClientInvIDauto();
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
                            #region Begin Client Resource Details

                            float Qty = 0;
                            float StockInHand = 0;

                            TextBox tb = (TextBox)gvr.FindControl("txtresourceprice");
                            Label resourcename = (Label)gvr.FindControl("lblresourcename");
                            Label lblresourceid = (Label)gvr.FindControl("lblresourceid");
                            TextBox txtQty = (TextBox)gvr.FindControl("txtQty");
                            Label lblCategory = (Label)gvr.FindControl("lblCategory");

                            if (lblCategory.Text == "Inventory")
                            {
                                qry = "select actualquantity from InvStockItemList where itemid='" + lblresourceid.Text + "'"; //StockItemList
                                dt = Config.ExecuteReaderWithQueryAsync(qry).Result;

                                if (dt.Rows.Count > 0)
                                {
                                    StockInHand = float.Parse(dt.Rows[0]["actualquantity"].ToString());
                                }

                                Qty = float.Parse(txtQty.Text);


                                if (Qty > StockInHand)
                                {
                                    gvr.ForeColor = System.Drawing.Color.Red;
                                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert()", "alert('Resources are not allocated as quantity is exceeding stock in hand');", true);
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
                }





                int currentrowindex = 0;
                int CheckAtleastOne = 0;

                string ClientID = ddlclientid.SelectedValue;
                string SqlqryForResourceAlloc = string.Empty;
                string ResourceID = txtResourceID.Text;
                string Remarks = txtRemarks.Text;
                float amount = 0;
                double sum = 0;
                string MATERIALIssuedate = "";
                string CarriedBy = "";
                string NewOldUnit = "N";



                if (txtMATERIALIssuedate.Text.Trim().Length != 0)
                {
                    MATERIALIssuedate = Timings.Instance.CheckDateFormat(txtMATERIALIssuedate.Text);
                }
                else
                {
                    MATERIALIssuedate = "01/01/1900";
                }

                CarriedBy = TxtReferedBy.Text;

                if (rdbOLD.Checked)
                    NewOldUnit = "O";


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

                                CheckAtleastOne = 1;
                                TextBox tb = (TextBox)gvr.FindControl("txtresourceprice");
                                Label resourcename = (Label)gvr.FindControl("lblresourcename");
                                Label lblresourceid = (Label)gvr.FindControl("lblresourceid");
                                TextBox txtQty = (TextBox)gvr.FindControl("txtQty");
                                TextBox txtValiditityTill = (TextBox)gvr.FindControl("txtValiditityTill");


                                if (txtValiditityTill.Text.Trim().Length != 0)
                                {
                                    ValiditityTill = Timings.Instance.CheckDateFormat(txtValiditityTill.Text);
                                }
                                else
                                {
                                    ValiditityTill = "01/01/1900";
                                }


                                Qty = int.Parse(txtQty.Text);
                                ResourceID = lblresourceid.Text;
                                amount = float.Parse(tb.Text);
                                TotalPrice = Qty * amount;
                                sum += TotalPrice;

                                #region Begin New code for Insert Resource Details as on 19/07/2014

                                HTInserResource.Clear();
                                HTInserResource.Add("@ClientID", ClientID);
                                HTInserResource.Add("@Itemid", ResourceID);
                                HTInserResource.Add("@Qty", Qty);
                                HTInserResource.Add("@Price", amount);
                                HTInserResource.Add("@Remarks", Remarks);
                                HTInserResource.Add("@validityTill", ValiditityTill);
                                HTInserResource.Add("@currentrowindex", currentrowindex + 1);
                                HTInserResource.Add("@IssueType", 'N');
                                HTInserResource.Add("@ClientResourceID", txtResourceID.Text);
                                HTInserResource.Add("@Created_By", Created_By);
                                HTInserResource.Add("@MATERIALIssuedate", MATERIALIssuedate);
                                HTInserResource.Add("@CarriedBy", CarriedBy);
                                HTInserResource.Add("@NewOldUnit", NewOldUnit);

                                IRecordStatus = Config.ExecuteNonQueryParamsAsync(SPName, HTInserResource).Result;


                                #endregion End New code for Insert Resource Details as on 19/07/2014

                                currentrowindex++;

                                #endregion  //End  Individual Resource Details of the employee
                            }
                        }
                    }
                    #endregion  //End For Each for Gridview Indvidual Rows




                }//end Gridview No Of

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

        protected void ClearData()
        {
            txttotal.Text = "0";
            ClientInvIDauto();
            ddlclientid.SelectedIndex = 0;
            ddlCname.SelectedIndex = 0;
            txtRemarks.Text = "";
            ClientInvIDauto();
            LoadItemsbyInventoryCategory();
        }

        public void GetTotal()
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

            }

            txttotal.Text = (Total).ToString();
            UpTotal.Update();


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

    }

}
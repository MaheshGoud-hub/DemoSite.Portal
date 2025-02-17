<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Clients/Clients.master" AutoEventWireup="true" CodeBehind="SalaryRelease.aspx.cs" Inherits="DemoSite.Portal.Module_Clients.SalaryRelease" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">

    <style type="text/css">
        .style1 {
            width: 135px;
        }

        .modalBackground {
            background-color: Gray;
            z-index: 10000;
        }
    </style>
    <script type="text/javascript">
        function checkAll(objRef) {

            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        // row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }

        $(document).ready(function () {
            $('#GVSalaryRelease tr').hover(function () {
                $(this).addClass('selectedCell');
            }, function () { $(this).removeClass('selectedCell'); });
        });
    </script>

    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder" style="width: 1300px">
        <div class="content-holder">
            <h1 class="dashboard_heading">Payments Dashboard</h1>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox" style="width: 1230px">
                        <div class="boxhead">
                            <h2 style="text-align: center">Salary Release
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">

                                <table width="90%" cellpadding="5" cellspacing="5">

                                    <tr>
                                        <td>Month :
                                        </td>
                                        <td>
                                            <asp:textbox id="txtmonth" runat="server" text="" cssclass="form-control" width="130px" ontextchanged="txtmonth_TextChanged" autopostback="true" autocomplete="off" class="sinput"></asp:textbox>
                                            <cc1:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server" BehaviorID="calendar1"
                                                Enabled="true" Format="MMM-yyyy" TargetControlID="txtmonth" DefaultView="Months" OnClientHidden="onCalendarHidden" OnClientShown="onCalendarShown"></cc1:CalendarExtender>
                                        </td>
                                    </tr>

                                    <tr>

                                        <td>Option</td>
                                        <td>
                                            <asp:dropdownlist id="ddloption" runat="server" autopostback="true" cssclass="form-control" width="150px" onselectedindexchanged="ddloption_SelectedIndexChanged">
                                                <asp:ListItem>Client wise</asp:ListItem>
                                                <asp:ListItem>Employee wise</asp:ListItem>
                                            </asp:dropdownlist>
                                        </td>

                                        <td>ID : 
                                        </td>
                                        <td style="width: 50px">

                                            <asp:dropdownlist id="ddlSectorID" runat="server" class="chsn-select" width="150px" tabindex="1" autopostback="True"
                                                onselectedindexchanged="ddlSectorID_SelectedIndexChanged">
                                            </asp:dropdownlist>

                                        </td>
                                        <td>Name :
                                        </td>
                                        <td>
                                            <asp:dropdownlist id="ddlSectorname" runat="server" autopostback="True" tabindex="2" class="chsn-select"
                                                onselectedindexchanged="ddlSectorname_SelectedIndexChanged">
                                            </asp:dropdownlist>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>Release Type</td>
                                        <td>
                                            <asp:dropdownlist id="ddlreleaseType" runat="server" autopostback="true" cssclass="form-control" width="150px" onselectedindexchanged="ddlreleaseType_SelectedIndexChanged">
                                                <asp:ListItem>Earned Salary</asp:ListItem>
                                                <asp:ListItem>Max Salary</asp:ListItem>
                                            </asp:dropdownlist>
                                        </td>
                                        <td>Max Salary
                                        </td>
                                        <td>
                                            <asp:textbox id="txtmaxsalary" runat="server" enabled="false" text="0" placeholder="Max Salary" width="150px" cssclass="form-control"></asp:textbox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                                TargetControlID="txtmaxsalary" ValidChars=".0123456789"></cc1:FilteredTextBoxExtender>
                                        </td>

                                        <td>
                                            <asp:textbox id="Trid" runat="server" enabled="false" placeholder="Tr ID" width="50px" cssclass="form-control"></asp:textbox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                                TargetControlID="txtmaxsalary" ValidChars=".0123456789"></cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:dropdownlist id="ddlpaymentMode" runat="server" autopostback="true" cssclass="form-control" width="100px" onselectedindexchanged="ddlpaymentMode_SelectedIndexChanged">
                                                <asp:ListItem>Bank</asp:ListItem>
                                                <asp:ListItem>Cash</asp:ListItem>
                                            </asp:dropdownlist>
                                        </td>

                                        <td>
                                            <asp:button id="btnRelease" runat="server" text="Release" class=" btn save" onclick="btnRelease_Click" onclientclick='return confirm(" Are you sure you want to release this salary?");' />
                                        </td>
                                    </tr>


                                </table>

                                <br />


                                <asp:scriptmanager runat="server" id="Scriptmanager2">
                                </asp:scriptmanager>

                                <br />

                                <div>
                                    <asp:gridview id="GVSalaryRelease" runat="server" autogeneratecolumns="false" width="100%" cssclass="table table-striped table-bordered table-condensed table-hover"
                                        cellspacing="3" cellpadding="5" forecolor="#333333" gridlines="none" onrowcommand="GVSalaryRelease_RowCommand" style="margin-left: -2px">
                                        <Columns>
                                            <%--  0--%>
                                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSno" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  1--%>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chkAll" runat="server" Checked="true" onclick="checkAll(this);" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkindividual" Checked="true" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  2--%>
                                            <asp:TemplateField HeaderText="Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcode" runat="server" Text='<%#Bind("oldempid") %>'></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblEmpid" runat="server" Text='<%#Bind("empid") %>'></asp:Label>
                                                    <asp:Label ID="lblClientID" Visible="false" runat="server" Text='<%#Bind("ClientID") %>'></asp:Label>
                                                    <asp:Label ID="lblDesignationID" Visible="false" runat="server" Text='<%#Bind("DesignationID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  3--%>
                                            <asp:TemplateField HeaderText="Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblName" runat="server" Text='<%#Bind("EmpFName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  4--%>
                                            <asp:TemplateField HeaderText="Bank Ac No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblempbankacno" runat="server" Text='<%#Bind("empbankacno") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  5--%>
                                            <asp:TemplateField HeaderText="Bank">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblbankName" runat="server" Text='<%#Bind("bankName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  6--%>
                                            <asp:TemplateField HeaderText="Duties">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDuties" runat="server" Text='<%#Bind("NOD") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--  7--%>
                                            <asp:TemplateField HeaderText="Net Pay">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblactualAmount" runat="server" Text='<%#Bind("actualAmount") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  8--%>
                                            <asp:TemplateField HeaderText="F R Days" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFRdays" runat="server" Text='<%#Bind("FRDays") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  9--%>
                                            <asp:TemplateField HeaderText="F R Amount">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFRAmount" runat="server" Text='<%#Bind("FRAmt") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  10--%>
                                            <asp:TemplateField HeaderText="F R Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFRDate" runat="server" Text='<%#Bind("FRDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  11--%>
                                            <asp:TemplateField HeaderText="S R Days" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSRdays" runat="server" Text='<%#Bind("SRDays") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  12--%>
                                            <asp:TemplateField HeaderText="S R Amount">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSRAmount" runat="server" Text='<%#Bind("SRAmt") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  13--%>
                                            <asp:TemplateField HeaderText="S R Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSRDate" runat="server" Text='<%#Bind("SRDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  14--%>
                                            <asp:TemplateField HeaderText="T R Days" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTRdays" runat="server" Text='<%#Bind("TRDays") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  15--%>
                                            <asp:TemplateField HeaderText="T R Amount">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTRAmount" runat="server" Text='<%#Bind("TRAmt") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  16--%>
                                            <asp:TemplateField HeaderText="T R Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTRDate" runat="server" Text='<%#Bind("TRDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  17--%>
                                            <asp:TemplateField HeaderText="Released Amount" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReleasedAmt" runat="server" Text='<%#Bind("ReleasedAmt") %>'></asp:Label>
                                                    <br />
                                                    <asp:LinkButton runat="server" ID="lblviewmore" Visible="false" Text="view details..," CommandName="View"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  18--%>
                                            <asp:TemplateField HeaderText="Pending Amount">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPendingAmt" runat="server" Text='<%#Bind("PendingAmt") %>'></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblReleaseCount" runat="server" Visible="false" Text='<%#Bind("ReleaseCount") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--  19--%>
                                            <asp:TemplateField HeaderText="Other Ded" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtOtherDed" runat="server" CssClass="form-control" Width="60px" Text="0"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:gridview>

                                </div>

                                <asp:textbox id="hfHidden" runat="server" style="display: none" text=""></asp:textbox>
                                <cc1:ModalPopupExtender ID="ModalPopupExtender1"
                                    runat="server"
                                    TargetControlID="hfHidden"
                                    PopupControlID="pnlViewsalaryDetails"
                                    PopupDragHandleControlID="PopupHeader"
                                    BackgroundCssClass="ModalPopupBG"
                                    Drag="true">
                                </cc1:ModalPopupExtender>

                                <asp:panel id="pnlViewsalaryDetails" runat="server" height="60%" width="700px" style="display: none; padding: 15px; position: absolute; background-color: white; border-radius: 5px; box-shadow: 7px 7px 5px #888888;">

                                    <table style="float: right">
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnbillClose" runat="server" Text="Close" class="btn Save" />
                                            </td>
                                        </tr>
                                    </table>

                                    <br />
                                    <br />
                                    <br />
                                    <div style="width: 400px; height: 200px" runat="server">
                                        <asp:GridView ID="GvSalaryreleasePOPUP" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-bordered table-condensed table-hover"
                                            CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Style="width: 700px">

                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="10px">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsno" Text='<%#Container.DataItemIndex+1%>' Width="10px"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Trasntion ID" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblTrasntionID" Text='<%# Bind("TrasntionID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Emp ID" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEmpID" Text='<%# Bind("EmpID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Release Type" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblReleaseType" Text='<%# Bind("ReleaseType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Max Salary" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblMaxSalary" Text='<%# Bind("MaxSalary") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Payment Mode" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbllPaymentMode" Text='<%# Bind("PaymentMode") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Net Pay" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAmount" Text='<%# Bind("NetPay") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- 14 --%>
                                                <asp:TemplateField HeaderText="Released Amount" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSchargeAmt" Text='<%# Bind("ReleasedAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- 15 --%>

                                                <asp:TemplateField HeaderText="Released On" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCGSTAmount" Text='<%# Bind("Released_On") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- 16 --%>

                                                <asp:TemplateField HeaderText="Released By" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSGSTAmount" Text='<%# Bind("Released_by") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>

                                        </asp:GridView>
                                    </div>


                                </asp:panel>

                                <!-- DASHBOARD CONTENT END -->
                            </div>



                        </div>
                    </div>
                </div>
                <div class="clear">
                </div>
            </div>
            <!-- DASHBOARD CONTENT END -->
        </div>
    </div>



    <link href="../css/chosen.css" rel="stylesheet" />
    <script src="../script/jquery.min.js"></script>
    <script src="../script/chosen.jquery.js"></script>

    <script type="text/javascript">
        $(".chsn-select").chosen({
            search_contains: true,

        });
        $(".chsn-select-deselect").chosen({
            allow_single_deselect: true,
        });
    </script>

</asp:Content>

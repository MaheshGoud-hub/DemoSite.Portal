<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Reports/ReportMaster.master" CodeBehind="ReportforBulkClientbillings.aspx.cs" Inherits="DemoSite.Portal.ReportforBulkClientbillings" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>


    <script type="text/javascript">

        function onCalendarHidden() {
            var cal = $find("calendar1");

            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.removeHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function onCalendarShown() {

            var cal = $find("calendar1");

            cal._switchMode("months", true);

            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.addHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function call(eventElement) {
            var target = eventElement.target;
            switch (target.mode) {
                case "month":
                    var cal = $find("calendar1");
                    cal._visibleDate = target.date;
                    cal.set_selectedDate(target.date);
                    //cal._switchMonth(target.date);
                    cal._blur.post(true);
                    cal.raiseDateSelectionChanged();
                    break;
            }
        }
        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            //Get the reference of GridView
            var GridView = row.parentNode;

            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];

                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;

        }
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
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        inputList[i].checked = false;
                    }
                }
            }
        }
    </script>



    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <div id="breadcrumb">
                <ul class="crumbs">
                    <li class="first"><a href="ClientReports.aspx" style="z-index: 8;">Client Reports</a></li>
                    <li class="active"><a href="ReportforBulkClientbillings.aspx" style="z-index: 7;" class="active_bread">Bulk Billing Report</a></li>
                </ul>
            </div>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Bulk Billing Report
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">

                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>

                                <div>

                                    <table cellpadding="5" cellspacing="5">
                                        <tr>
                                            <td>Type
                                            </td>
                                            <td style="width: 15px"></td>
                                            <td>
                                                <asp:DropDownList ID="ddlBillType" runat="server" class="sinput" Height="24px">
                                                    <asp:ListItem Text="Normal"></asp:ListItem>
                                                    <asp:ListItem Text="Manual"></asp:ListItem>
                                                    <asp:ListItem Text="Arrears"></asp:ListItem>
                                                    <asp:ListItem Text="Material"></asp:ListItem>
                                                </asp:DropDownList>

                                            </td>
                                            <td>
                                                <asp:Label ID="lblfrom" runat="server" Text="From"></asp:Label>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txtfrom" runat="server" autocomplete="off" class="form-control" Width="200px"></asp:TextBox>
                                                <cc1:CalendarExtender ID="txtfrom_CalendarExtender" runat="server" BehaviorID="calendar1"
                                                    Enabled="true" Format="dd/MM/yyyy" TargetControlID="txtfrom"></cc1:CalendarExtender>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblto" runat="server" Text="To"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtto" runat="server" autocomplete="off" class="form-control" Width="200px"></asp:TextBox>
                                                <cc1:CalendarExtender ID="txtto_CalendarExtender" runat="server" BehaviorID="calendar2"
                                                    Enabled="true" Format="dd/MM/yyyy" TargetControlID="txtto"></cc1:CalendarExtender>
                                            </td>
                                            <td style="width: 15px"></td>
                                            <td>
                                                <asp:Button runat="server" ID="btn_Submit" Text="Submit" class="btn save" OnClick="btnsearch_Click" />
                                            </td>

                                            <td>Font Size</td>
                                            <td>
                                                <asp:DropDownList ID="ddlfont" runat="server">
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td style="width: 15px"></td>
                                            <td>
                                                <asp:Button ID="btnDownload" runat="server" Text="Download" class="btn save" Visible="false"
                                                    OnClick="btnDownload_Click" />
                                            </td>
                                        </tr>


                                    </table>
                                </div>


                                <div class="rounded_corners">
                                    <asp:GridView ID="GVListClients" runat="server" AutoGenerateColumns="False" Width="100%" Style="margin: 0px auto"
                                        CellSpacing="3" CellPadding="5" GridLines="None" CssClass="table table-striped table-bordered table-condensed table-hover">
                                        <Columns>

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chkAll" runat="server" onclick="checkAll(this);" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkindividual" runat="server" onclick="Check_Click(this)" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Client Id">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblclientid" runat="server" Text='<%#Eval("[Client ID]") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="client name" HeaderText="Client Name" />
                                            <asp:BoundField DataField="Bill Type" HeaderText="Bill Type" />

                                            <asp:TemplateField HeaderText="Bill No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBillNo" runat="server" Text='<%#Eval("BillNo") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="Total" HeaderText="Total" />
                                            <asp:BoundField DataField="CGST" HeaderText="CGST" />
                                            <asp:BoundField DataField="SGST" HeaderText="SGST" />
                                            <asp:BoundField DataField="IGST" HeaderText="IGST" />
                                            <asp:BoundField DataField="Grand Total" HeaderText="Grand Total" />


                                        </Columns>
                                    </asp:GridView>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="clear">
                </div>
            </div>
        </div>
    </div>
    <!-- DASHBOARD CONTENT END -->
</asp:Content>

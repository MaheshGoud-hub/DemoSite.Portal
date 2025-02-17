<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Reports/ReportMaster.master" AutoEventWireup="true" CodeBehind="PFDetailsReportNew.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.PFDetailsReportNew" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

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
    </script>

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

    </script>
    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <div id="breadcrumb">
                <ul class="crumbs">
                    <li class="first"><a href="ClientReports.aspx" style="z-index: 8;">Client Reports</a></li>
                    <li class="active"><a href="PFDetailsReportNew.aspx" style="z-index: 7;" class="active_bread">PF Details</a></li>
                </ul>
            </div>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">PF Details
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>
                                <div >

                                    <table cellpadding="5" cellspacing="5">

                                        <tr>
                                            <td>PF Branch<span style="color: Red">*</span>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPFBranch" OnSelectedIndexChanged="ddlPFBranch_SelectedIndexChanged" AutoPostBack="true" runat="server" TabIndex="30"
                                                    class="sdrop">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                    <table >
                                        <tr>

                                            <td>Month
                                            </td>
                                            <td style="width: 32px"></td>
                                            <td>
                                                <asp:TextBox ID="txtmonth" runat="server" Text="" AutoComplete="off" class="sinput"></asp:TextBox>
                                                <cc1:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server"
                                                    Enabled="true" Format="dd/MM/yyyy" TargetControlID="txtmonth"></cc1:CalendarExtender>
                                            </td>
                                            <td style="width: 10px"></td>
                                            <td>
                                                <asp:Button ID="btnSubmit" Text="Submit" runat="server" OnClick="btnSubmit_Click" />
                                            </td>
                                            <td style="width: 10px"></td>
                                            <td>
                                                <asp:LinkButton ID="lbtnExportClientwise" runat="server" OnClick="lbtnExportClientwise_Click" Visible="false">Export to Excel (Client Wise)</asp:LinkButton>

                                            </td>
                                            <td style="width: 10px"></td>
                                            <td >
                                                <asp:LinkButton ID="lbtnExportEmpwise" runat="server" OnClick="lbtnExportEmpwise_Click" Visible="false">Export to Excel (Emp Wise)</asp:LinkButton>

                                            </td>
                                            <td style="width: 10px"></td>
                                            <td>
                                                <asp:LinkButton ID="lbtn_Export_Text" runat="server" OnClick="lbtn_Export_Text_Click" Visible="false">Export to Text</asp:LinkButton>

                                            </td>
                                        </tr>

                                    </table>
                                </div>

                                <div class="rounded_corners">
                                    <asp:GridView ID="GVListClients" runat="server" AutoGenerateColumns="False" Width="90%" Style="margin: 0px auto"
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
                                                    <asp:Label ID="lblclientid" runat="server" Text='<%#Eval("clientid") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="clientname" HeaderText="Client Name" />
                                            <asp:BoundField DataField="pf" HeaderText="PF Employee" />
                                            <asp:BoundField DataField="pfempr" HeaderText="PF Employer" />
                                            <asp:BoundField DataField="totalPF" HeaderText="Total PF" />

                                        </Columns>
                                    </asp:GridView>
                                </div>



                                <div class="rounded_corners" runat="server" style="overflow: scroll">

                                    <asp:GridView ID="GVPFDetails" runat="server" AutoGenerateColumns="False" ForeColor="Black" CssClass="table table-striped table-bordered table-condensed table-hover"
                                        Width="100%" CellPadding="5" CellSpacing="5" OnRowDataBound="GVPFDetails_RowDataBound">
                                        <Columns>
                                            <asp:BoundField HeaderText="Emp ID" DataField="EmpId" NullDisplayText=" " />
                                            <asp:BoundField HeaderText="UAN NUMBER" DataField="EmpUANNumber" NullDisplayText=" " />
                                            <asp:BoundField HeaderText="MEMBER NAME" DataField="Fullname" />
                                            <asp:BoundField HeaderText="GROSS_WAGES" DataField="Gross" />
                                            <asp:BoundField HeaderText="EPF_WAGES" DataField="PFWAGES" />
                                            <asp:BoundField HeaderText="EPS_WAGES" DataField="EPSWAGESNEW" />
                                            <asp:BoundField HeaderText="EDLI_WAGES" DataField="EDLIWAGESNEW" />
                                            <asp:BoundField HeaderText="EPF_CONTRI_REMITTED" DataField="PF" />
                                            <asp:BoundField HeaderText="EPS_CONTRI_REMITTED" DataField="EPSDuenew" />
                                            <asp:BoundField HeaderText="EPF_EPS_CONTRI_REMITTED" DataField="pfdiffnew" />
                                            <asp:BoundField HeaderText="NCP Days" DataField="NCPDAYS" NullDisplayText=" " />
                                            <asp:BoundField HeaderText="REFUND_OF_ADVANCES" DataField="ADVREF" NullDisplayText=" " />
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="GVExportText" runat="server" AutoGenerateColumns="False" ForeColor="Black" CssClass="table table-striped table-bordered table-condensed table-hover"
                                        Width="100%" CellPadding="5" CellSpacing="5">
                                        <Columns>

                                            <asp:BoundField HeaderText="UAN NUMBER" DataField="EmpUANNumber" NullDisplayText=" " />
                                            <asp:BoundField HeaderText="MEMBER NAME" DataField="Fullname" />
                                            <asp:BoundField HeaderText="GROSS_WAGES" DataField="Gross" />
                                            <asp:BoundField HeaderText="EPF_WAGES" DataField="PFWAGES" />
                                            <asp:BoundField HeaderText="EPS_WAGES" DataField="EPSWAGESNEW" />
                                            <asp:BoundField HeaderText="EDLI_WAGES" DataField="EDLIWAGESNEW" />
                                            <asp:BoundField HeaderText="EPF_CONTRI_REMITTED" DataField="PF" />
                                            <asp:BoundField HeaderText="EPS_CONTRI_REMITTED" DataField="EPSDuenew" />
                                            <asp:BoundField HeaderText="EPF_EPS_CONTRI_REMITTED" DataField="pfdiffnew" />
                                            <asp:BoundField HeaderText="NCP Days" DataField="NCPDAYS" NullDisplayText=" " />
                                            <asp:BoundField HeaderText="REFUND_OF_ADVANCES" DataField="ADVREF" NullDisplayText=" " />
                                        </Columns>
                                    </asp:GridView>

                                    <asp:Label ID="LblResult" runat="server" Text="" Style="color: red"></asp:Label>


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

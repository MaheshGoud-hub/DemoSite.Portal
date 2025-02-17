<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Clients/Clients.master" AutoEventWireup="true" CodeBehind="SalaryIssuedReport.aspx.cs" Inherits="DemoSite.Portal.SalaryIssuedReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="DropDownCheckBoxes" Namespace="Saplin.Controls" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">

    <link href="../css/global.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style2 {
            font-size: 10pt;
            font-weight: bold;
            color: #333333;
            background: #cccccc;
            padding: 5px 5px 2px 10px;
            border-bottom: 1px solid #999999;
            height: 26px;
        }

        .checkboxdropdown {
            width: 180px;
        }
    </style>

    <script type="text/javascript">

        function AssignExportHTML() {
            document.getElementById("ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_hidGridView").value =
          htmlEscape(ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_forExport.innerHTML);
        }

        function htmlEscape(str) {
            return String(str)
            .replace(/&/g, '&amp;')
            .replace(/"/g, '&quot;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
        }

        function onCalendarShown() {

            var cal = $find("calendar1");
            //Setting the default mode to month
            cal._switchMode("months", true);

            //Iterate every month Item and attach click event to it
            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.addHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function onCalendarHidden() {
            var cal = $find("calendar1");
            //Iterate every month Item and remove click event from it
            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.removeHandler(row.cells[j].firstChild, "click", call);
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
                    cal._switchMonth(target.date);
                    cal._blur.post(true);
                    cal.raiseDateSelectionChanged();
                    break;
            }
        }

    </script>

    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">

            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Salary Issued Report
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>
                                <div id="right_content_area" style="text-align: left; font: Tahoma; font-size: small; font-weight: normal">

                                    <div align="right">

                                        <asp:LinkButton ID="lnkpdf" runat="server" OnClick="lnkpdf_Click">Bank Upload Pdf</asp:LinkButton>


                                        <asp:LinkButton ID="lblexcel" runat="server" OnClientClick="AssignExportHTML()" OnClick="lbtn_Bank_Export_Click">Bank Upload Excel</asp:LinkButton>

                                    </div>

                                    <div class="dashboard_firsthalf" style="width: 100%">
                                      
                                        <table width="95%" cellpadding="5" cellspacing="5">


                                            <tr>
                                                <td>Month</td>
                                                <td>
                                                    <asp:TextBox ID="txtmonth" runat="server" Text="" class="sinput" Width="155px" AutoPostBack="true" OnTextChanged="txtmonth_TextChanged"></asp:TextBox>
                                                    <cc1:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server" BehaviorID="calendar1"
                                                        Enabled="true" Format="MMM-yyyy" TargetControlID="txtmonth" DefaultView="Months" OnClientHidden="onCalendarHidden" OnClientShown="onCalendarShown"></cc1:CalendarExtender>
                                                </td>
                                                <td>Dates</td>
                                                <td>
                                                    <asp:DropDownCheckBoxes ID="ddlTrasactionID" runat="server" Height="23px" Width="180px" UseSelectAllNode="true" CssClass="checkboxdropdown">
                                                    </asp:DropDownCheckBoxes>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBankNames" runat="server" Text="Bank"></asp:Label></td>
                                                <td>
                                                    <asp:DropDownList ID="ddlBanknames" runat="server" CssClass="sdrop">
                                                    </asp:DropDownList>

                                                </td>
                                                <td>
                                                    <asp:Button ID="BtnSubmit" runat="server" Text="Submit" class="btn save" OnClick="BtnSubmit_Click" />
                                                </td>

                                            </tr>
                                        </table>
                                        <asp:HiddenField ID="hidGridView" runat="server" />
                                        <div id="forExport" class="rounded_corners" style="overflow: scroll" runat="server">
                                            <asp:GridView ID="GvSpStatus" runat="server" AutoGenerateColumns="True" Width="100%" CssClass="table table-striped table-bordered table-condensed table-hover" OnRowDataBound="GvSpStatus_RowDataBound"
                                                ForeColor="#333333" CellPadding="4" CellSpacing="3" Style="text-align: center; overflow-x: scroll; margin: 0px auto; margin-top: 10px;">
                                            </asp:GridView>

                                        </div>
                                    </div>
                                    <br />

                                    <div style="margin-top: 20px">
                                        <asp:Label ID="LblResult" runat="server" Text="" Style="color: Red"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clear">
                    </div>
                </div>
            </div>
            <!-- DASHBOARD CONTENT END -->
            <!-- FOOTER BEGIN -->
</asp:Content>

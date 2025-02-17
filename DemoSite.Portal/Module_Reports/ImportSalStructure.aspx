<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Reports/ReportMaster.master" AutoEventWireup="true" CodeBehind="ImportSalStructure.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.ImportSalStructure" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">

    <div id="content-holder">
        <div class="content-holder">


            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Import Salary Structure
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">

                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>

                                <div class="dashboard_firsthalf" style="width: 100%">

                                    <div style="float: right; width: 100%">
                                        <asp:LinkButton ID="lbtnSampleExport" runat="server" OnClick="lbtnSampleExport_Click" Style="float: right">Export Sample Excel</asp:LinkButton>
                                    </div>

                                    <table cellpadding="5" cellspacing="5">
                                        <tr style="padding-top: 10px">
                                            <td>From Date <span style="color: Red">*</span></td>
                                            <td>
                                                <asp:TextBox ID="txtFromDate" AutoComplete="off" runat="server" class="sinput" AutoPostBack="true" OnTextChanged="txtFromDate_TextChanged"
                                                    MaxLength="10"></asp:TextBox>
                                                <cc1:CalendarExtender ID="CEFromDate" runat="server" Enabled="true" TargetControlID="txtFromDate"
                                                    Format="dd/MM/yyyy"></cc1:CalendarExtender>
                                                <cc1:FilteredTextBoxExtender ID="FTBFromDate" runat="server" Enabled="True"
                                                    TargetControlID="txtFromDate" ValidChars="/0123456789"></cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td style="width: 10px"></td>

                                            <td>To Date <span style="color: Red">*</span> </td>
                                            <td>
                                                <asp:TextBox ID="txtToDate" AutoComplete="off" runat="server" class="sinput"
                                                    MaxLength="10"></asp:TextBox>
                                                <cc1:CalendarExtender ID="CEToDate" runat="server" Enabled="true" TargetControlID="txtToDate"
                                                    Format="dd/MM/yyyy"></cc1:CalendarExtender>
                                                <cc1:FilteredTextBoxExtender ID="FTBToDate" runat="server" Enabled="True"
                                                    TargetControlID="txtToDate" ValidChars="/0123456789"></cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td style="width: 10px"></td>

                                            <td>Select File :
                                            </td>
                                            <td>
                                                <asp:FileUpload ID="FlUpload" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="clear">
    </div>

</asp:Content>

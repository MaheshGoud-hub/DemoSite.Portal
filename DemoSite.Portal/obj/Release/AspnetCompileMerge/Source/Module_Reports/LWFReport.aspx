<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Reports/ReportMaster.master" AutoEventWireup="true" CodeBehind="LWFReport.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.LWFReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>


    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <div id="breadcrumb">
                <ul class="crumbs">
                    <li class="first"><a href="ClientReports.aspx" style="z-index: 8;">Client Reports</a></li>
                    <li class="active"><a href="LWFReport.aspx" style="z-index: 7;" class="active_bread">LWF Report</a></li>
                </ul>
            </div>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">LWF Report
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>
                                <div style="width: 100%">
                                    <table cellpadding="7" cellspacing="7">
                                        <tr>
                                            <td>Year
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlYears" class="sdrop" AutoPostBack="true" OnSelectedIndexChanged="ddlYears_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>

                                            <td style="position:relative;left:20px">LWF State
                                            </td>
                                            <td style="position:relative;left:20px">
                                                <asp:DropDownList runat="server" ID="ddlLWFState" class="sdrop">
                                                </asp:DropDownList>
                                            </td>
                                            <td style="position:relative;left:20px">
                                                <asp:Button runat="server" ID="btn_Submit" Text="Submit" class="btn save" OnClick="btnsearch_Click" />
                                            </td>
                                            <td style="position:relative;left:50px">
                                                <div align="right">
                                                    <asp:LinkButton ID="lbtn_Export" runat="server" OnClick="lbtn_Export_Click" Visible="False">Export to Excel</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                                                </div>
                                            </td>
                                        </tr>

                                    </table>


                                    <div class="rounded_corners" style="width: 950px">
                                        <asp:GridView ID="GVList" runat="server" AutoGenerateColumns="True" Width="100%" CssClass="table table-striped table-bordered table-condensed table-hover"
                                            EmptyDataText="" CellPadding="4" ForeColor="#333333" CellSpacing="3">
                                            <Columns>
                                            </Columns>
                                        </asp:GridView>
                                    </div>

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
    </div>
</asp:Content>

<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Reports/ReportMaster.master" CodeBehind="Imports.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.Imports" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
    <link href="css/global.css" rel="stylesheet" type="text/css" />
    <link href="css/boostrap/css/bootstrap.css" rel="stylesheet" />

    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>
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
    </style>


    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <h1>Employee Reports</h1>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Bulk Imports
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>
                                <div class="dashboard_firsthalf" style="width: 100%">
                                    <table width="100%" cellpadding="5" cellspacing="5">
                                        <td colspan="6">
                                            <asp:LinkButton ID="lbtn_Export" runat="server" OnClick="lnkImportfromexcel_Click" Style="float: right">Export Sample Excel</asp:LinkButton>
                                        </td>
                                    </table>

                                    <table width="100%" cellpadding="5" cellspacing="5">

                                        <tr>
                                        </tr>
                                        <tr>

                                            <td>Option
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddloption" CssClass="form-control" Width="150px" runat="server">
                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                    <asp:ListItem>DOJ</asp:ListItem>
                                                    <asp:ListItem>DOB</asp:ListItem>
                                                    <asp:ListItem>DOL</asp:ListItem>
                                                    <asp:ListItem>Emp IFSC Code</asp:ListItem>
                                                    <asp:ListItem>Emp Bank A/C No.</asp:ListItem>
                                                    <asp:ListItem>Emp Aadhar Card No</asp:ListItem>
                                                    <asp:ListItem>Emp PAN No</asp:ListItem>
                                                    <asp:ListItem>Emp PF No</asp:ListItem>
                                                    <asp:ListItem>Emp ESI No</asp:ListItem>
                                                    <asp:ListItem>Emp UAN No</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>

                                            <td>Remarks<span style="color: Red">*</span>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                            </td>

                                            <td>Select Sheet :<span style="color: Red">*</span>
                                            </td>
                                            <td>
                                                <asp:FileUpload ID="fileupload1" runat="server" />
                                            </td>



                                            <td>
                                                <asp:Button ID="btnImport" Text="Import" runat="server" class="btn save"
                                                    OnClick="btnImport_Click" /></td>

                                            <td>
                                                <asp:Button ID="btnunsaved" Text="Un Saved" Visible="false" runat="server" class="btn save"
                                                    OnClick="btnunsaved_Click" /></td>
                                        </tr>
                                    </table>

                                </div>
                                <br />
                                <div class="rounded_corners">
                                </div>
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
    </div>
    <!-- DASHBOARD CONTENT END -->
</asp:Content>

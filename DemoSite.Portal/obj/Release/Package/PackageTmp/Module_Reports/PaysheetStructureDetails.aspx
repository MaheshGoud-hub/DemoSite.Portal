<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Reports/ReportMaster.master" AutoEventWireup="true" CodeBehind="PaysheetStructureDetails.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.PaysheetStructureDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">

    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.20/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.7.0/js/dataTables.buttons.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.7.0/js/buttons.html5.min.js"></script>
    <link href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.css" rel="stylesheet" type="text/css" />
    <link href="https://cdn.datatables.net/1.10.24/css/jquery.dataTables.min.css" rel="stylesheet" type="text/css" />
    <link href="https://cdn.datatables.net/buttons/1.7.0/css/buttons.dataTables.min.css" rel="stylesheet" type="text/css" />

    <style type="text/css">
        div.dt-buttons {
            position: relative;
            float: right;
        }

        .loading {
            position: absolute;
            left: 30%;
            top: 50%;
            background: transparent url('../assets/loading.gif') no-repeat 0 0;
            background-color: black;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
        }

        .dataTables_wrapper .dt-buttons {
            float: right;
        }
    </style>

    <script type="text/javascript">


        $(function () {
            $("[id*=GVData]").DataTable(
                {
                    bLengthChange: true,
                    bFilter: false,
                    bSort: false,
                    bPaginate: false,
                    "colResize": {
                        "tableWidthFixed": false
                    },
                    dom: 'Bfrtip',
                    buttons: [
                        {
                            extend: 'excelHtml5',
                            text: 'Export to Excel',
                            title: 'Paysheet Structure Report',
                            download: 'open'

                        }
                    ]
                });
        });



        $(document).ready(function () {
            $('#GVData').DataTable();
        });


    </script>

   

    <div id="content-holder">
        <div class="content-holder">
            <div id="breadcrumb">
                <ul class="crumbs">
                    <li class="first"><a href="ClientReports.aspx" style="z-index: 8;">Client Reports</a></li>
                    <li class="active"><a href="PaysheetStructureDetails.aspx" style="z-index: 7;" class="active_bread">Paysheet Structure Details</a></li>
                </ul>
            </div>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Paysheet Structure Details
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">

                                <asp:ScriptManager runat="server" ID="ScriptReports">
                                </asp:ScriptManager>

                                <div class="dashboard_firsthalf" style="width: 100%;">

                                    <table width="35%" cellpadding="5" cellspacing="5">

                                        <tr>
                                            <td>Type</td>
                                            <td>
                                                <asp:DropDownList ID="ddlType" runat="server" class="sdrop" TabIndex="1">
                                                    <asp:ListItem Value="Contractdetailssw">Contract wise</asp:ListItem>
                                                    <asp:ListItem Value="Salarystructure">Emp wise</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>


                                            <td>
                                                <asp:Button runat="server" ID="btn_Submit" Text="Submit" class="btn save" OnClick="btn_Submit_Click" />
                                            </td>

                                        </tr>
                                    </table>
                                </div>

                                <div class="rounded_corners" style="overflow-x: scroll">
                                    <asp:GridView ID="GVData" runat="server" AutoGenerateColumns="True" Width="90%" Style="margin: 0px auto" OnRowDataBound="GVData_RowDataBound"
                                        CellSpacing="3" CellPadding="5" ForeColor="#333333" GridLines="None" CssClass="table table-striped table-bordered table-condensed table-hover">
                                        <Columns>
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


</asp:Content>

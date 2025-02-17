<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Employees/EmployeeMaster.master" CodeBehind="EmployeePayments.aspx.cs" Inherits="DemoSite.Portal.EmployeePayments" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
    <link href="css/global.css" rel="stylesheet" type="text/css" />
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

        .searchfilters {
            width: 20%;
            float: left;
        }
    </style>

    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.9.1/jquery-ui.min.js"></script>
    <script src="../script/gridviewScroll.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            gridviewScroll();
        });

        function gridviewScroll() {
            $('#<%=GVPaySheetGrid.ClientID%>').gridviewScroll({
                width: 945,
                height: 500,
                freezesize: 8,
                headerrowcount: 1, //Freeze Number of Rows with Header.
                arrowsize: 30,

            });
        }
    </script>


    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/css/select2.min.css" rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            GetResultSet();

            $("#<%=ddlClients.ClientID %>").select2();
            $("#<%=ddlcname.ClientID %>").select2();


            $('#DivResultSet').unbind('change').change(function () {
                var resultset = "";
                $('.searchfilters').each(function () {
                    var value = "";
                    var key = $(this).find('label').text().trim();
                    var value = $(this).find('input').prop('checked');
                    if ($(this).find('input').prop('checked') == true) {
                        resultset = resultset + ",[" + key + "]";
                        $('#<% =hdnResultSet.ClientID %>').val(resultset);
                    }
                })
                console.log(resultset);
            })
        });
        function GetResultSet() {
            var Url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
            var ajaxUrl = Url.substring(0, Url.lastIndexOf('/')) + "/Autocompletion.asmx/GetEmpPaysheetResultSet";
            console.log(ajaxUrl)
            $.ajax({
                url: ajaxUrl,
                type: 'get',
                contentType: 'application/json;charset=utf-8',
                dataType: 'json',
                success: function (data) {
                    console.log(data);
                    console.log(data.d);
                    console.log(data.d.length);
                    if (data.d.length > 0) {
                        var Searchhtml = "";
                        var Resulthtml = "";
                        for (var k = 0; k < data.d.length; k++) {
                            Searchhtml = Searchhtml + "<div class='col-md-6 searchfilters'> <input type='checkbox' id='chckS" + data.d[k].ColumnName.split(" ").join("") + "' />"
                                + "&nbsp;<label> " + data.d[k].DisplayName + " </label> <span class='ColumnValue' style='display:none'> " + data.d[k].ColumnName + " </span></div> ";
                        }
                        $('#DivResultSet').html('').html(Searchhtml);
                    }
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }

        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                //row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    //row.style.backgroundColor = "#C2D69B";
                }
                else {
                    //row.style.backgroundColor = "white";
                }
            }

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
    <asp:ScriptManager runat="server" ID="Scriptmanager1">
    </asp:ScriptManager>
    <div id="content-holder">
        <div class="content-holder">
            <h1 class="dashboard_heading">Payments Dashboard</h1>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Employee Payments
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin" style="min-height: 150px">
                                <table width="100%" cellpadding="5" cellspacing="5">
                                    <tr>
                                        <td>Client ID : <span style="color: Red">*</span>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlClients" runat="server" class="sdrop" AutoPostBack="True" OnSelectedIndexChanged="ddlClients_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td>Client Name :
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlcname" runat="server" class="sdrop" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlcname_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td>Month :
                                        </td>
                                        <td>
                                            <div style="position: relative">
                                                <asp:DropDownList ID="ddlmonth" Width="100px" runat="server" class="sdrop" AutoPostBack="True"
                                                    OnSelectedIndexChanged="ddlmonth_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:TextBox ID="Txt_Month" Width="100px" runat="server" AutoPostBack="true" class="sinput"
                                                    Text="" Visible="false" OnTextChanged="Txt_Month_TextChanged"></asp:TextBox>
                                                <cc1:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server" PopupButtonID="imgCalendar"
                                                    Enabled="true" Format="dd/MM/yyyy" TargetControlID="Txt_Month"></cc1:CalendarExtender>
                                                <cc1:FilteredTextBoxExtender ID="Txt_Month_FilteredTextBoxExtender"
                                                    runat="server" Enabled="True" TargetControlID="Txt_Month"
                                                    ValidChars="/0123456789"></cc1:FilteredTextBoxExtender>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:CheckBox ID="Chk_Month" runat="server" OnCheckedChanged="Chk_Month_CheckedChanged" AutoPostBack="true"
                                                Text="Old" />
                                                <cc1:ModalPopupExtender ID="modelLogindetails" runat="server" TargetControlID="Chk_Month" PopupControlID="pnllogin"
                                                    BackgroundCssClass="modalBackground">
                                                </cc1:ModalPopupExtender>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnGenerate" runat="server" Text="Generate Payment " class=" btn save"
                                                Width="120px" OnClick="btnGenerate_Click" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnExport" />
                                        <asp:PostBackTrigger ControlID="chckdisplayzero" />
                                        <asp:PostBackTrigger ControlID="btnWageSlip" />
                                    </Triggers>
                                    <ContentTemplate>
                                        <div class="dashboard_full" style="padding-bottom: 10px;">
                                            <table width="100%" cellpadding="5" cellspacing="5">
                                                <tr>
                                                    <td>Payment Options :
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlpaymenttype" runat="server" Width="125px" class="sdrop">
                                                            <asp:ListItem Value="all">ALL</asp:ListItem>
                                                            <asp:ListItem Value="newPaysheet">New Paysheet</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>Export Type : 
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlExportType" runat="server" Width="125px" class="sdrop">
                                                            <asp:ListItem Value="excel">Excel</asp:ListItem>
                                                            <asp:ListItem Value="pdf">PDF</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnExport" runat="server" Text="Export" OnClick="btnExport_Click" class="btn save" />
                                                        <asp:Button ID="LoadGrid" Visible="false" runat="server" Text="Load Grid" OnClick="LoadGrid_Click"
                                                            class=" btn save" Width="120px" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="chckdisplayzero" runat="server" AutoPostBack="true" OnCheckedChanged="chckdisplayzero_CheckedChanged"
                                                            Text="Include Zero" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkPerOne" runat="server" Text="Wage Slip Two" />
                                                    </td>
                                                    <td>
                                                        <label runat="server">Font size :     </label>
                                                        <asp:DropDownList ID="ddlfontSize" runat="server">
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnWageSlip" runat="server" Text="Wage Slip" OnClick="btnWageSlip_Click" class="btn save" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="col-md-12" id="DivResultSet" style="display: none">
                                </div>
                                <br />
                                <asp:TextBox ID="hdnResultSet" runat="server" AutoPostBack="true" Style="display: none" Value="" OnTextChanged="hdnResultSet_TextChanged">
                                </asp:TextBox>
                                <asp:Label runat="server" ID="lblNoRecords" BackColor="LightSkyBlue" BorderColor="Aquamarine" Font-Bold="true" Width="98%"> </asp:Label>
                            </div>
                            <asp:UpdatePanel runat="server" ID="ContractSpecialWages">
                                <ContentTemplate>
                                    <asp:Panel ID="SpecialWagesPanel" runat="server">

                                        <div id='table-container' style="white-space: nowrap; width: 1200px">

                                            <asp:GridView ID="GVPaySheetGrid" runat="server" AutoGenerateColumns="true" ItemStyle-CssClass="minWidth"
                                                CellPadding="4" ForeColor="#333333" CssClass="table table-striped table-bordered table-condensed table-hover"
                                                EmptyDataRowStyle-BackColor="BlueViolet" EmptyDataRowStyle-BorderColor="Aquamarine"
                                                EmptyDataText="No Records Found" HeaderStyle-HorizontalAlign="Center" ShowFooter="true">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkAll" runat="server" Checked="true" onclick="checkAll(this);" />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkindividual" runat="server" Checked="true" onclick="Check_Click(this)" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <div class="clear">
                </div>
            </div>
            <!-- DASHBOARD CONTENT END -->
        </div>
    </div>


</asp:Content>


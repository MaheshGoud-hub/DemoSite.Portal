<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Employees/EmployeeMaster.master" CodeBehind="EmpSalaryStructure.aspx.cs" Inherits="DemoSite.Portal.EmpSalaryStructure" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>
    <style type="text/css">
        .style1 {
            width: 135px;
        }

        .custom-combobox {
            position: relative;
            display: inline-block;
        }

        .custom-combobox-toggle {
            position: absolute;
            top: 0;
            bottom: 0;
            margin-left: -1px;
            padding: 0;
        }

        .custom-combobox-input {
            margin: 0;
            padding: 5px 10px;
        }

        .tdPadding {
            padding-left: 15px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            GetEmpid();
            GetEmpName();

        $('#<%=ddlID.ClientID%>').change(function () {
            var EMPID = $('#<%=txtEmpid.ClientID%>').val();
            EMPID = EMPID.substr(0, EMPID.indexOf('-'));
         
            var ID = "1";
            if ($('#<%=ddlID.ClientID%>').val()!='-Select-') {
                ID = $('#<%=ddlID.ClientID%>').val();
            }

            var ajaxUrl = "/Autocompletion.asmx/GetSalStrData";
            $.ajax({
                url: ajaxUrl,
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                dataType: 'json',
                data: JSON.stringify({ EMPID: EMPID, ID: ID, }),
                success: function (data) {
                    console.log(data)
                    if (data.d.length > 0) {
                        var FromDate = data.d[0].FromDate
                        var ToDate = data.d[0].ToDate
                        $('#<%=txtStartingDate.ClientID%>').val(FromDate)
                        $('#<%=txtEndingDate.ClientID%>').val(ToDate)
                        for (var i = 0; i < data.d.length; i++) {
                            debugger
                            var FieldName = data.d[i].FieldName.split(" ").join("");
                            var FieldType = data.d[i].FieldType;
                            var FieldValue = data.d[i].FieldValue;
                            var ID = "";
                            if (FieldType == "DropDown") {
                                ID = "#ddl" + FieldName
                            }
                            else if (FieldType == "CheckBox") {
                                ID = "#chk" + FieldName
                            }
                            else {
                                ID = "#txt" + FieldName;
                            }
                            $(ID).val(FieldValue)
                        }
                    }
                },
                error: function (err) {
                console.log(err)
                alert(err);
            }
            })
        })

        });


        function GetEmpid() {
            $("#<%=txtEmpid.ClientID %>").autocomplete({
                source: function (request, response) {
                    var Url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                    var ajaxUrl = Url.substring(0, Url.lastIndexOf('/')) + "/Autocompletion.asmx/GetEmpIDandoldids";
                    $.ajax({
                        url: ajaxUrl,
                        method: 'post',
                        contentType: 'application/json;charset=utf-8',
                        data: JSON.stringify({
                            term: request.term,
                        }),
                        datatype: 'json',
                        success: function (data) {
                            response(data.d);
                        },
                        error: function (err) {
                            alert(err);
                        }
                    });
                },
                minLength: 4,
                select: function (event, ui) {
                    $("#<%=txtEmpid.ClientID %>").attr("data-Empid", ui.item.value); OnAutoCompletetxtEmpidchange(event, ui);
                }
            });
            }
            function GetEmpName() {
                $("#<%=txtName.ClientID %>").autocomplete({
                    source: function (request, response) {
                        var Url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                        var ajaxUrl = Url.substring(0, Url.lastIndexOf('/')) + "/Autocompletion.asmx/GetFormEmpNames";
                        $.ajax({
                            url: ajaxUrl,
                            method: 'post',
                            contentType: 'application/json;charset=utf-8',
                            data: JSON.stringify({
                                term: request.term
                            }),
                            datatype: 'json',
                            success: function (data) {
                                response(data.d);
                            },
                            error: function (err) {
                                alert(err);
                            }
                        });
                    },
                    minLength: 4,
                    select: function (event, ui) {
                        $("#<%=txtName.ClientID %>").attr("data-EmpName", ui.item.value); OnAutoCompletetxtEmpNamechange(event, ui);
                    }
                });
                }

                function OnAutoCompletetxtEmpidchange(event, ui) {
                    $("#<%=txtEmpid.ClientID %>").trigger('change');
                }

                function OnAutoCompletetxtEmpNamechange(event, ui) {
                    $("#<%=txtName.ClientID %>").trigger('change');
        }

        var EmpDet = [];
        function Save() {
            debugger
            var EMPID = $('#<%=txtEmpid.ClientID%>').val();
            EMPID = EMPID.substr(0, EMPID.indexOf('-'));
            var SID = "1";

            if ($('#<%=ddlID.ClientID%>').val()!='-Select-') {
                SID = $('#<%=ddlID.ClientID%>').val(); 
            }
            else {

                if (parseInt( $('#<%=txtID.ClientID%>').val()) > 1) {
                    SID = $('#<%=txtID.ClientID%>').val()
                }
            }
            var EmpStatus = $('#<%=ddlempsalstatus.ClientID%>').val();
            var FromDate = $('#<%=txtStartingDate.ClientID%>').val();
            var ToDate = $('#<%=txtEndingDate.ClientID%>').val();
            var ajaxUrl = "/Autocompletion.asmx/WageGridFields";
            if (EMPID.length >0 ) {
                $.ajax({
                    url: ajaxUrl,
                    type: 'get',
                    contentType: 'application/json;charset=utf-8',
                    dataType: 'json',
                    success: function (data) {
                        console.log(data)
                        if (data.d.length > 0) {
                            for (var k = 0; k < data.d.length; k++) {
                                debugger
                                if (data.d[k].FieldName != "Designation" && data.d[k].FieldName != "Category" && data.d[k].FieldName != "CSNo") {
                                    var FieldName = data.d[k].FieldName.split(" ").join("");
                                    var FieldID = data.d[k].FieldID;
                                    var ID = "";
                                    if (data.d[k].FieldType == "DropDown") {
                                        ID = "#ddl" + FieldName
                                    }
                                    else if (data.d[k].FieldType == "CheckBox") {
                                        ID = "#chk" + FieldName

                                        alert(FieldName);
                                    }
                                    else {
                                        ID = "#txt" + FieldName;
                                    }

                                    var FieldValue = "0";
                                    if ($(ID).val() != "") {
                                        FieldValue = $(ID).val();
                                    }
                                    else {
                                        FieldValue = "0";
                                    }
                                    EmpDet.push({
                                        FieldID: FieldID,
                                        FieldValue: FieldValue
                                    })
                                }
                            }
                            console.log(EmpDet);
                            var ajaxUrl = "/Autocompletion.asmx/InsertsalStr_data";
                            $.ajax({
                                type: "POST",
                                url: ajaxUrl,
                                data: JSON.stringify({ data: EmpDet, EmpID: EMPID, ID: SID, Status: EmpStatus, FromDate: FromDate, ToDate: ToDate }),
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                success: function (d) {
                                    console.log(d);
                                    if (d.d == "success") {
                                        alert("Salary Structure saved successfully")
                                        window.location.href = "/Module_Employees/EmpSalaryStructure.aspx";
                                    }
                                }
                            })
                        }
                    }
                })
            }
            else {
                alert("Please select Emp ID")
            }
        }


       
    </script>

    <script type="text/javascript">

        function dtval(d, e) {
            var pK = e ? e.which : window.event.keyCode;
            if (pK == 8) { d.value = substr(0, d.value.length - 1); return; }
            var dt = d.value;
            var da = dt.split('/');
            for (var a = 0; a < da.length; a++) { if (da[a] != +da[a]) da[a] = da[a].substr(0, da[a].length - 1); }
            if (da[0] > 31) { da[1] = da[0].substr(da[0].length - 1, 1); da[0] = '0' + da[0].substr(0, da[0].length - 1); }
            if (da[1] > 12) { da[2] = da[1].substr(da[1].length - 1, 1); da[1] = '0' + da[1].substr(0, da[1].length - 1); }
            if (da[2] > 9999) da[1] = da[2].substr(0, da[2].length - 1);
            dt = da.join('/');
            if (dt.length == 2 || dt.length == 5) dt += '/';
            d.value = dt;
        }

        function bindautofilldesgs() {
            $(".txtautofillempid").autocomplete({
                source: eval($("#hdempid").val()),
                minLength: 4
            });
        }

    </script>


    <div id="content-holder">
        <div class="content-holder">
            <div align="center">
                <asp:Label ID="lblMsg" runat="server" Style="border-color: #f0c36d; background-color: #f9edbe; width: auto; font-weight: bold; color: #CC3300;"></asp:Label>
            </div>
            <div align="center">
                <asp:Label ID="lblSuc" runat="server" Style="border-color: #f0c36d; background-color: #f9edbe; width: auto; font-weight: bold; color: #000;"></asp:Label>
            </div>
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">Emp Salary Structure
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                </asp:ScriptManager>
                                
                                <div style="margin-left: 20px">
                                    <asp:UpdatePanel runat="server">
                                        <Triggers>
                                             <asp:PostBackTrigger ControlID="txtEmpid" />
                                            <asp:PostBackTrigger ControlID="txtName" />
                                            <%--<asp:PostBackTrigger ControlID="ddlID" />--%>
                                         </Triggers>
                                        <ContentTemplate>
                                    <table>
                                        <tr style="height:40px">
                                            <td style="height: 20px">Status
                                            </td>
                                            <td style="height: 20px;" class="tdPadding">
                                                <asp:DropDownList ID="ddlempsalstatus" runat="server" CssClass="sdrop">
                                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                                    <asp:ListItem Value="0">Inactive</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td style="height: 20px; width: 190px" class="tdPadding">
                                                <asp:Label runat="server" ID="lblempid" Text="Emp ID"></asp:Label></td>
                                            
                                            <td style="height: 20px;" class="tdPadding">
                                                <asp:TextBox ID="txtEmpid" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtEmpid_TextChanged" Width="190px"></asp:TextBox>
                                                <asp:HiddenField ID="hidempID" runat="server" />
                                            </td>
                                            <td style="width:114px"" class="tdPadding">
                                                <asp:Label runat="server" ID="lblempname" Text="Name" Width="50px"></asp:Label>
                                            </td>
                                            <td class="tdPadding" colspan="2">
                                                <asp:TextBox ID="txtName" runat="server"  TabIndex="2" class="form-control" Width="190px" AutoPostBack="true" OnTextChanged="txtName_TextChanged"></asp:TextBox>
                                            </td>
                                            <asp:TextBox ID="txtdesignation" runat="server"  TabIndex="9" class="sinput" Visible="false"></asp:TextBox>                                                                                      
                                        </tr>
                                        <tr style="height:40px">
                                            <td style="height: 20px">ID </td>
                                            <td style="height: 20px;" class="tdPadding">
                                                <asp:DropDownList ID="ddlID" runat="server" CssClass="sdrop DropdownList1" >
                                                </asp:DropDownList>
                                                <asp:TextBox runat="server" ID="txtID" style="display:none"></asp:TextBox>
                                             </td>
                                             <td style="height: 20px" class="tdPadding">From Date<span style="color: Red">*</span></td>
                                                    <td style="height: 20px;" class="tdPadding"> 
                                                        <asp:TextBox ID="txtStartingDate" TabIndex="3" runat="server" class="sinput"
                                                            MaxLength="10" onkeyup="dtval(this,event)"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CEStartingDate" runat="server" Enabled="true" TargetControlID="txtStartingDate"
                                                            Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:FilteredTextBoxExtender ID="FTBEStartingDate" runat="server" Enabled="True"
                                                            TargetControlID="txtStartingDate" ValidChars="/0123456789">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </td>
                                             <td style="height: 20px" class="tdPadding">To Date<span style="color: Red">*</span></td>
                                            <td  class="tdPadding">
                                                        <asp:TextBox ID="txtEndingDate" TabIndex="4" runat="server" class="sinput" MaxLength="10"
                                                            onkeyup="dtval(this,event)" ></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CEEndingDate" runat="server" Enabled="true" TargetControlID="txtEndingDate"
                                                            Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:FilteredTextBoxExtender ID="FTBEEndingDate" runat="server" Enabled="True" TargetControlID="txtEndingDate"
                                                            ValidChars="/0123456789">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </td>
                                            <td style="width:80px">                                                
                                                <asp:Button ID="Btn_Renewal" runat="server" Text="Renewal" OnClick="Btn_Renewal_Click"  />
                                            </td>
                                        </tr>
                                    </table>
                                            </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <table id="TblFields" runat="server">

                                    </table>
                                    <asp:Literal ID = "ltTable" runat = "server" />
                                    <table>
                                        <tr>
                                            <td>
                                                <button class="btn btn-primary" id="btnSave" onclick="Save();return false;"> Save </button>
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

</asp:Content>

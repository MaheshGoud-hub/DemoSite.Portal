<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="AddCustomFields.aspx.cs" Inherits="DemoSite.Portal.Module_Settings.AddCustomFields" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link rel="shortcut icon" href="assets/Mushroom.ico" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>
    <style type="text/css">
        .style3 {
            height: 24px;
        }
    </style>
    <script type="text/javascript">

        function Validate(e) {
            var keyCode = e.keyCode || e.which


            //Regex for Valid Characters i.e. Alphabets and Numbers.
            var regex = /^[a-zA-Z0-9\s]*$/;

            //Validate TextBox value against the Regex.
            var isValid = regex.test(String.fromCharCode(keyCode));


            return isValid;
        }

        function change(strkey) {
            //$('#txtSearch').keyup(function () {
            debugger
            var tblData = document.getElementById('<%=gvCustomFields.ClientID%>');
            var strData = strkey.value.toLowerCase().split(" ")
            var searchkey = $('#<%=txtSearch.ClientID %>').val()
            console.log(tblData)
            if (searchkey.length >= 1) {
                var rowData;
                var a;
                for (var i = 1; i < tblData.rows.length; i++) {
                    rowData = tblData.rows[i].innerHTML;
                    var styleDisplay = 'none';
                    for (var j = 0; j < strData.length; j++) {
                        if (rowData.toLowerCase().includes(strData[j])) {
                            styleDisplay = '';
                        }
                        else {
                            styleDisplay = 'none';
                            break;
                        }
                    }
                    tblData.rows[i].style.display = styleDisplay;
                }
            }
        }

        $(document).ready(function () {

            $("#<%=btnAddCustomField.ClientID %>").click(function (e) {

                e.preventDefault();
                CheckDuplicateFieldname();
            });

        });

        function CheckDuplicateFieldname() {

            var FieldName = "";

            if ($("#<%=txtFieldName.ClientID %>").val() != "") {

                FieldName = $("#<%=txtFieldName.ClientID %>").val();

            }


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Autocompletion.asmx/CheckDuplicateFieldNames",
                data: "{FieldValue:'" + FieldName + "'}",
                dataType: "json",
                success: function (data) {

                    if (data.d == "Exists") {

                        $("#<%=txtFieldName.ClientID %>").val('');
                                $("#<%=txtFieldName.ClientID %>").focus();
                                alert("Fieldname name already exists")
                                return true;
                            }
                            else {

                                $("#<%=TempBtn.ClientID %>").click();
                                return true;
                            }

                        },
                        error: function (data) {
                            console.log(data);

                        }
                    });
        }

    </script>


    <asp:ScriptManager runat="server" ID="Scriptmanager1">
    </asp:ScriptManager>
    <div id="content-holder">
        <div class="content-holder">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnAddCustomField" />
                </Triggers>
                <ContentTemplate>
                    <div class="col-md-12" style="margin-top: 8px; margin-bottom: 8px">
                        <div class="panel panel-inverse" style="border: 1px solid">
                            <div class="panel-heading" style="border-bottom: 1px solid;">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <h2 class="panel-title" style="text-align: center">ADD CUSTOM FIELDS</h2>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="panel-body">
                                <table width="100%" cellpadding="5" cellspacing="5" style="margin-bottom: 20px">
                                    <tr>
                                        <td>Type </td>
                                        <td>
                                            <asp:DropDownList ID="ddlType" OnSelectedIndexChanged="ddlType_SelectedIndexChanged"
                                                AutoPostBack="true" runat="server" Width="125px" class="sdrop">
                                                <asp:ListItem Value="SW">Special Wage</asp:ListItem>
                                                <asp:ListItem Value="Att">Attendance</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>Field Name : </td>
                                        <td>
                                            <asp:TextBox runat="server" ID="txtFieldName" onkeypress="return Validate(event);"></asp:TextBox></td>
                                        <td>Field Type : </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFieldType" runat="server" Width="125px" class="sdrop">
                                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                <asp:ListItem Value="DropDown">DropDown</asp:ListItem>
                                                <asp:ListItem Value="TextBox">TextBox</asp:ListItem>
                                                <asp:ListItem Value="CheckBox">CheckBox</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Dependency Field : </td>
                                        <td>
                                            <asp:DropDownList ID="ddlDependencyField" runat="server" Width="125px" class="sdrop">
                                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="lblCalType"> Calculation Type : </asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlCalclType" runat="server" Width="125px" class="sdrop">
                                                <%--<asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="Basic">Basic</asp:ListItem>
                                                <asp:ListItem Value="Bonus">Bonus</asp:ListItem>
                                                <asp:ListItem Value="Deduction">Deduction</asp:ListItem>
                                                <asp:ListItem Value="Compliance PF">Compliance PF</asp:ListItem>
                                                <asp:ListItem Value="Compliance ESI">Compliance ESI</asp:ListItem>
                                                <asp:ListItem Value="Compliance OT">Compliance OT</asp:ListItem>
                                                <asp:ListItem Value="OT On ESI">OT On ESI</asp:ListItem>
                                                <asp:ListItem Value="AttBonus">Att Bonus</asp:ListItem>
                                                <asp:ListItem Value="Custom">Custom</asp:ListItem>
                                                <asp:ListItem Value="Attendance Deduction">Attendance Deduction</asp:ListItem>
                                                <asp:ListItem Value="Attendance Addition">Attendance Addition</asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="lblDropDownType"> DropDown Type : </asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlDropDownType" runat="server" Width="125px" class="sdrop">
                                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                <asp:ListItem Value="Days">Days</asp:ListItem>
                                                <asp:ListItem Value="PeriodicalTypes">PeriodicalTypes</asp:ListItem>
                                                <asp:ListItem Value="Designation">Designation</asp:ListItem>
                                                <asp:ListItem Value="Category">Category</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>


                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label runat="server" ID="lblGrossincluded">Gross Included : </asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chckGrossInc" runat="server" />
                                        </td>
                                       
                                        <td>
                                            <asp:Label runat="server" ID="lblDependantDts">Dependendant Duties </asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlDependendantDts" runat="server" CssClass="sdrop" Width="157px"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="TempBtn" Text="Save" OnClick="btnAddCustomField_Click" Style="display: none"></asp:Button>
                                            <asp:Button ID="btnAddCustomField" runat="server" Text="Add Custom Field" OnClick="btnAddCustomField_Click" class="btn save" />
                                            <asp:HiddenField ID="hidFieldID" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                                <%-- </div>                            
                            <div class="panel-body">--%>

                                <asp:TextBox ID="txtSearch" runat="server" Visible="false" Style="height: 20px; width: 175px; float: right; color: blue; font-weight: bold" onkeyup="change(this)" placeholder="Search"></asp:TextBox><br />

                                <asp:GridView ID="gvCustomFields" runat="server" CellPadding="5" CellSpacing="3"
                                    ForeColor="#333333" AutoGenerateColumns="False" Width="100%" BackColor="#f9f9f9"
                                    BorderColor="LightGray" BorderWidth="1px"
                                    HorizontalAlign="Center" RowStyle-HorizontalAlign="Center"
                                    OnRowEditing="gvCustomFields_RowEditing"
                                    OnRowCancelingEdit="gvCustomFields_RowCancelingEdit"
                                    OnRowUpdating="gvCustomFields_RowUpdating"
                                    OnRowDataBound="gvCustomFields_RowDataBound">
                                    <RowStyle BackColor="#EFF3FB" Height="30" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Field ID">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFieldID" Text="<%# Bind('FieldID') %>"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Field Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFieldName" Text="<%# Bind('FieldName') %>"></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtFieldName" runat="server" Text="<%#Bind('FieldName') %>"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Field Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFieldType" Text="<%# Bind('FieldType') %>"></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlFieldType" runat="server" Width="125px" class="sdrop">
                                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                    <asp:ListItem Value="DropDown">DropDown</asp:ListItem>
                                                    <asp:ListItem Value="TextBox">TextBox</asp:ListItem>
                                                    <asp:ListItem Value="CheckBox">CheckBox</asp:ListItem>
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Drop Down Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGDropDownType" Text="<%# Bind('DropDownType') %>"></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlDropDownType" runat="server" Width="125px" class="sdrop">
                                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                    <asp:ListItem Value="Days">Days</asp:ListItem>
                                                    <asp:ListItem Value="PeriodicalTypes">PeriodicalTypes</asp:ListItem>
                                                    <asp:ListItem Value="Designation">Designation</asp:ListItem>
                                                    <asp:ListItem Value="Category">Category</asp:ListItem>
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Calculation Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCalculationType" Text="<%# Bind('CalculationType') %>"></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlCalclType" runat="server" Width="125px" class="sdrop">
                                                    <%--<asp:ListItem Value="Select">Select</asp:ListItem>
                                                    <asp:ListItem Value="Basic">Basic</asp:ListItem>
                                                    <asp:ListItem Value="Bonus">Bonus</asp:ListItem>
                                                    <asp:ListItem Value="Deduction">Deduction</asp:ListItem>
                                                    <asp:ListItem Value="Compliance PF">Compliance PF</asp:ListItem>
                                                    <asp:ListItem Value="Compliance ESI">Compliance ESI</asp:ListItem>
                                                    <asp:ListItem Value="Custom">Custom</asp:ListItem>
                                                    <asp:ListItem Value="Attendance Deduction">Attendance Deduction</asp:ListItem>
                                                    <asp:ListItem Value="Attendance Addition">Attendance Addition</asp:ListItem>--%>
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Gross Included">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGGrossincluded" Text="<%# Bind('GrossIncluded') %>"></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:CheckBox ID="chckGrossInc" runat="server" />
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dependency Field">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDependencyField" Text='<%# Bind("DepedencyField") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlDependencyField" runat="server" Width="125px" class="sdrop">
                                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Dependency Dts">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDependantDts" Text='<%# Bind("DependantDts") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlDependandDts" runat="server" Width="125px" class="sdrop">
                                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="linkedit" runat="server" CommandName="Edit" Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="linkupdate" runat="server" CommandName="update" Text="Update"
                                                    OnClientClick='return confirm(" Are you sure you  want to update?");' Style="color: Black"></asp:LinkButton>
                                                <asp:LinkButton ID="linkcancel" runat="server" CommandName="cancel" Text="Cancel"
                                                    OnClientClick='return confirm(" Are you sure you  want to cancel this entry ?");' Style="color: Black">
                                                </asp:LinkButton>

                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#2461BF" HorizontalAlign="Center" BorderWidth="1px" CssClass="GridPager" />
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" Height="30" />
                                    <EditRowStyle ForeColor="#000" BackColor="#C2D69B" />
                                    <AlternatingRowStyle BackColor="White" />
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </div>

</asp:Content>



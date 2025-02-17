<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/MainMaster.Master" CodeBehind="AddLoanTypes.aspx.cs" Inherits="DemoSite.Portal.Module_Settings.AddLoanTypes" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">

        $(document).ready(function () {

            $("#<%=Btn_LoanType.ClientID %>").click(function (e) {

                e.preventDefault();
                CheckDuplicateFieldname();
            });

        });

        function CheckDuplicateFieldname() {

            var FieldName = "";

            if ($("#<%=Txt_LoanTypes.ClientID %>").val() != "") {

                FieldName = $("#<%=Txt_LoanTypes.ClientID %>").val();

            }


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Autocompletion.asmx/CheckDuplicateFieldNames",
                data: "{FieldValue:'" + FieldName + "'}",
                dataType: "json",
                success: function (data) {

                    if (data.d == "Exists") {

                        $("#<%=Txt_LoanTypes.ClientID %>").val('');
                        $("#<%=Txt_LoanTypes.ClientID %>").focus();
                        alert("Loan Type already exists")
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
    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <div id="breadcrumb">
                <ul class="crumbs">
                    <li class="first"><a href="Settings.aspx" style="z-index: 9;"><span></span>Settings</a></li>
                    <li class="active"><a href="#" style="z-index: 7;" class="active_bread">Loan Types</a></li>
                </ul>
            </div>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <div class="dashboard_center">
                    <div class="sidebox">
                        <div class="boxhead">
                            <h2 style="text-align: center">
                                Loan Types
                            </h2>
                        </div>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                            <div class="boxin">
                                <div class="dashboard_firsthalf" style="width: 100%">
                                 <table width="45%">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblsegment" runat="server" Text="Loan Type :" class="fontstyle"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="Txt_LoanTypes" runat="server" class="sinput"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button runat="server" ID="TempBtn" Text="Save" OnClick="Btn_LoanType_Click" Style="display: none"></asp:Button>

                                                <asp:Button ID="Btn_LoanType" runat="server" Text="Add Loan Type" class="btn save"
                                                    Width="120px"  OnClientClick='return confirm(" Are you sure you want to add the Loan Type?");' />
                                            </td>
                                        </tr>
                                    </table>
                                    </div>
                                    <div class="rounded_corners">
                                        <asp:GridView ID="GV_LoanType" runat="server" AutoGenerateColumns="false" Width="100%"
                                            OnRowCancelingEdit="GV_LoanType_RowCancelingEdit" CellPadding="5" CellSpacing="3"
                                            OnRowEditing="GV_LoanType_RowEditing1" OnRowUpdating="GV_LoanType_RowUpdating1" AllowPaging="True"
                                            OnPageIndexChanging="GV_LoanType_PageIndexChanging" PageSize="15" ForeColor="#333333"
                                            GridLines="None">
                                            <RowStyle BackColor="#EFF3FB" Height="30" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Width="10%">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSno" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblSno" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="LOAN TYPE" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-Width="70%">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLoanType" runat="server" Text='<%#Bind("LoanType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="TxtLoanType" runat="server" Text='<%#Bind("LoanType") %>' Width="500px"></asp:TextBox>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Width="10%">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLoanId" runat="server" Text='<%#Bind("ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblLoanId" runat="server" Text='<%#Bind("ID") %>'></asp:Label>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ACTION" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Width="10%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="linkedit" runat="server" CommandName="Edit" Text="Edit"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="linkupdate" runat="server" CommandName="update" Text="Update"
                                                            OnClientClick='return confirm(" Are you  sure you  want to update  the Loan Type?");'  style="color:Black"></asp:LinkButton>
                                                        <asp:LinkButton ID="linkcancel" runat="server" CommandName="cancel" Text="Cancel"
                                                            OnClientClick='return confirm(" Are you  sure you  want to cancel  the Loan Type?");'  style="color:Black"></asp:LinkButton>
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
                    </div>
                </div>
                <div class="clear">
                </div>
            </div>
        </div>
        <!-- DASHBOARD CONTENT END -->
        <!-- CONTENT AREA END -->
    </div>
   </asp:Content>
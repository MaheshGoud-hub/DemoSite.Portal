<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ZeroAttendanceReport.aspx.cs" Inherits="DemoSite.Portal.Module_Reports.ZeroAttendanceReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
     <link href="css/global.css" rel="stylesheet" type="text/css" />
    <link href="css/Load.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">

        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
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
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        inputList[i].checked = false;
                    }
                }
            }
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

   
        <!-- HEADER SECTION BEGIN -->
        <div id="headerouter">
            <!-- LOGO AND MAIN MENU SECTION BEGIN -->
            
            <!-- LOGO AND MAIN MENU SECTION END -->
            <!-- SUB NAVIGATION SECTION BEGIN -->
            <!--  <div id="submenu"> <img width="1" height="5" src="assets/spacer.gif"> </div> -->
           
            <!-- SUBNAVIGATION SECTION END -->
        </div>
        <!-- HEADER SECTION END -->
        <!-- CONTENT AREA BEGIN -->
        <div id="content-holder">
            <div class="content-holder">
                <div id="breadcrumb">
                    <ul class="crumbs">
                        <li class="first"><a href="Reports.aspx" style="z-index: 8;"><span></span>Reports</a></li>
                        <%-- <li><a href="Reports.aspx" style="z-index: 8;">Employee Reports</a></li>--%>
                        <li class="active"><a href="#" style="z-index: 7;" class="active_bread">Bulk DOL Report</a></li>
                    </ul>
                </div>
                <!-- DASHBOARD CONTENT BEGIN -->
                <div class="contentarea" id="contentarea">
                    <div class="dashboard_center">
                        <div class="sidebox">
                            <div class="boxhead">
                                <h2 style="text-align: center">Bulk Left Employee Details
                                </h2>
                            </div>
                            <div class="boxbody" style="padding: 5px 5px 5px 5px;">
                                <div class="boxin">
                                    <asp:ScriptManager runat="server" ID="ScriptEmployReports">
                                    </asp:ScriptManager>
                                    <div class="dashboard_firsthalf" style="width: 100%">

                                        <table width="70%" cellpadding="5" cellspacing="5">
                                            <tr>

                                                <asp:Label ID="lblMsg" runat="server" ForeColor="#CC3300" align="right" Text=""></asp:Label>
                                            </tr>
                                            <tr>

                                                <td>Month :
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtmonth" runat="server" Text="" AutoPostBack="true" OnTextChanged="txtmonth_TextChanged" class="sinput"></asp:TextBox>
                                                    <%--  <cc1:CalendarExtender ID="CEValidityDate" runat="server" Enabled="true" TargetControlID="txtmonth"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>--%>
                                                    <ajaxToolkit:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server" BehaviorID="calendar1"
                                                        Enabled="true" Format="MMM-yyyy" TargetControlID="txtmonth" DefaultView="Months" OnClientHidden="onCalendarHidden" OnClientShown="onCalendarShown">
                                                    </ajaxToolkit:CalendarExtender>
                                                </td>
                                                <td>
                                                    <asp:Button runat="server" ID="btn_Submit" Visible="false" Text="Save" class="btn save" OnClick="btn_Submit_Click" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lbldol" Visible="false" runat="server" Text="Date Of Leaving"></asp:Label>


                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtDofleaving" Visible="false" runat="server" Text="" class="sinput"></asp:TextBox>
                                                    <ajaxToolkit:CalendarExtender ID="CEValidityDate1" runat="server" Enabled="true" TargetControlID="txtDofleaving"
                                                        Format="dd/MM/yyyy">
                                                    </ajaxToolkit:CalendarExtender>
                                                </td>
                                               
                                              
                                            </tr>

                                        </table>
                                    </div>
                                    <div class="rounded_corners" style="overflow: scroll">


                                        <asp:GridView ID="GVListEmployees" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered table-condensed table-hover"
                                            ForeColor="#333333" GridLines="None" CellPadding="4" CellSpacing="3" Style="text-align: center; margin: 0px auto" Height="50px" HeaderStyle-HorizontalAlign="Center">

                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSno" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="chkAll" runat="server" onclick="checkAll(this);" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkindividual" runat="server" onclick="Check_Click(this)" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Emp ID" HeaderStyle-Width="45px">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEmpId" Text='<%# Bind("EmpId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Emp Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEmpFName" Text='<%# Bind("EmpFName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Site Posted To">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblClientName" Text='<%# Bind("ClientName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="DOJ">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDOJ" Text='<%# Bind("DOJ") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                               <%-- <asp:TemplateField HeaderText="DOB">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDOB" Text='<%# Bind("DOB") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Last Working Month ">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblLastmonthname" Text='<%# Bind("MonthName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                               <asp:TemplateField HeaderText="Date of Leaving">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDOL" runat="server" Text="" class="sinput"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CEValidityDate" runat="server" Enabled="true" TargetControlID="txtDOL"
                                                            Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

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
            <!-- DASHBOARD CONTENT END -->
          
            <!-- CONTENT AREA END -->
        </div>
    
</asp:Content>

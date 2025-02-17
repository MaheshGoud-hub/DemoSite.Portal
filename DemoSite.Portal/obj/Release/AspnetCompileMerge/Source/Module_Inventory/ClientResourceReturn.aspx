<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.Master" AutoEventWireup="true" CodeBehind="ClientResourceReturn.aspx.cs" Inherits="DemoSite.Portal.Module_Inventory.ClientResourceReturn" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <link href="css/global.css" rel="stylesheet" type="text/css" />

    <link href="css/chosen.css" rel="stylesheet" />
    <link href="css/Calendar.css" rel="stylesheet" type="text/css" />
    <link href="css/boostrap/css/bootstrap.css" rel="stylesheet" />
    <script src="script/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="script/jscript.js"> </script>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>

   

    <script type="text/javascript">

        function GetEmpid() {
            $('#txtEmpID').autocomplete({
                source: function (request, response) {


                    $.ajax({
                        url: 'Autocompletion.asmx/GetReferredBy',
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
                            alert("Invalid!!");
                        }
                    });
                },
                minLength: 4

            });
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
        function InvalidEmpData() {
            alert("Invalid !!");
        }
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
        function setProperty() {
            $.widget("custom.combobox", {
                _create: function () {
                    this.wrapper = $("<span>")
                      .addClass("custom-combobox")
                      .insertAfter(this.element);

                    this.element.hide();
                    this._createAutocomplete();
                    this._createShowAllButton();
                },

                _createAutocomplete: function () {
                    var selected = this.element.children(":selected"),
                      value = selected.val() ? selected.text() : "";

                    this.input = $("<input>")
                      .appendTo(this.wrapper)
                      .val(value)
                      .attr("title", "")
                      .addClass("custom-combobox-input ui-widget ui-widget-content ui-state-default ui-corner-left")
                      .autocomplete({
                          delay: 0,
                          minLength: 0,
                          source: $.proxy(this, "_source")
                      })
                      .tooltip({
                          classes: {
                              "ui-tooltip": "ui-state-highlight"
                          }
                      });

                    this._on(this.input, {
                        autocompleteselect: function (event, ui) {
                            ui.item.option.selected = true;
                            this._trigger("select", event, {
                                item: ui.item.option
                            });
                        },

                        autocompletechange: "_removeIfInvalid"
                    });
                },

                _createShowAllButton: function () {
                    var input = this.input,
                      wasOpen = false;

                    $("<a>")
                      .attr("tabIndex", -1)
                      .attr("title", "Show All Items")
                      .tooltip()
                      .appendTo(this.wrapper)
                      .button({
                          icons: {
                              primary: "ui-icon-triangle-1-s"
                          },
                          text: false
                      })
                      .removeClass("ui-corner-all")
                      .addClass("custom-combobox-toggle ui-corner-right")
                      .on("mousedown", function () {
                          wasOpen = input.autocomplete("widget").is(":visible");
                      })
                      .on("click", function () {
                          input.trigger("focus");

                          // Close if already visible
                          if (wasOpen) {
                              return;
                          }

                          // Pass empty string as value to search for, displaying all results
                          input.autocomplete("search", "");
                      });
                },

                _source: function (request, response) {
                    var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
                    response(this.element.children("option").map(function () {
                        var text = $(this).text();
                        if (this.value && (!request.term || matcher.test(text)))
                            return {
                                label: text,
                                value: text,
                                option: this
                            };
                    }));
                },

                _removeIfInvalid: function (event, ui) {

                    // Selected an item, nothing to do
                    if (ui.item) {
                        return;
                    }

                    // Search for a match (case-insensitive)
                    var value = this.input.val(),
                      valueLowerCase = value.toLowerCase(),
                      valid = false;
                    this.element.children("option").each(function () {
                        if ($(this).text().toLowerCase() === valueLowerCase) {
                            this.selected = valid = true;
                            return false;
                        }
                    });

                    // Found a match, nothing to do
                    if (valid) {
                        return;
                    }

                    // Remove invalid value
                    this.input
                      .val("")
                      .attr("title", value + " didn't match any item")
                      .tooltip("open");
                    this.element.val("");
                    this._delay(function () {
                        this.input.tooltip("close").attr("title", "");
                    }, 2500);
                    this.input.autocomplete("instance").term = "";
                },

                _destroy: function () {
                    this.wrapper.remove();
                    this.element.show();
                }
            });
            $(".ddlautocomplete").combobox({
                select: function (event, ui) { $("#<%=ddlclientid.ClientID %>").attr("data-clientId", ui.item.value); OnAutoCompleteDDLClientidchange(event, ui); },
                  select: function (event, ui) { $("#<%=ddlCname.ClientID %>").attr("data-clientId", ui.item.value); OnAutoCompleteDDLClientidchange(event, ui); },
                minLength: 4
            });
        }
        $(document).ready(function () {
            setProperty();
            GetEmpid();
        });
        function OnAutoCompleteDDLClientidchange(event, ui) {
            $("#<%=ddlclientid.ClientID %>").trigger('change');
        }

        function OnAutoCompleteDDLClientnamechange(event, ui) {
            $("#<%=ddlCname.ClientID %>").trigger('change');
        }
        $(document).ready(function () {

            $("#<%=TxtReferedBy.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({

                        url: 'Autocompletion.asmx/GetManagerID',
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
                    $("#<%=TxtReferedBy.ClientID %>").attr("data-EmpName", ui.item.value);
                }
            });

        });



    </script>



        <!-- HEADER SECTION END -->
        <!-- CONTENT AREA BEGIN -->
        <div id="content-holder">
            <div class="content-holder">

                 <div id="breadcrumb">
                    <ul class="crumbs">
                        <li class="first"><a href="ViewItems.aspx" style="z-index: 9;"><span></span>Inventory</a></li>

                        <li class="active"><a href="ClientResourceReturn.aspx" style="z-index: 7;" class="active_bread">Client Resource Return</a></li>
                    </ul>
                </div>

                <asp:ScriptManager runat="server" ID="Scriptmanager1">
                </asp:ScriptManager>

                <!-- DASHBOARD CONTENT BEGIN -->
                <div class="contentarea" id="contentarea">

                    <div class="sidebox">
                        <div class="boxhead">

                            <h2 style="text-align: center">Client Resource Return
                            </h2>
                        </div>
                        <div align="center">
                            <asp:Label ID="lblSuc" runat="server" Style="border-color: #f0c36d; background-color: #f9edbe; width: auto; font-weight: bold; color: #000;"></asp:Label>
                        </div>
                        <div class="contentarea" id="Div1">
                            <div class="boxinc">



                                <asp:UpdatePanel ID="uppanel" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>


                                        <table cellpadding="5" cellspacing="5" width="100%" style="margin: 10px; margin-left: 20px">

                                            <tr>
                                                <asp:RadioButton ID="rdbNewItems" TabIndex="1" Checked="true" runat="server" AutoPostBack="true" OnCheckedChanged="rdbOLDItems_CheckedChanged" GroupName="New" Text="NEW" />
                                                <asp:RadioButton ID="rdbOLDItems" TabIndex="1" runat="server" AutoPostBack="true" OnCheckedChanged="rdbOLDItems_CheckedChanged" GroupName="New" Text="OLD" />
                                            </tr>
                                            <tr style="height: 32px">
                                                <td>Client ID<span style="color: Red">*</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlclientid" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlclientid_SelectedIndexChanged"
                                                        Width="250px">
                                                    </asp:DropDownList>

                                                </td>
                                                <td style="width: 150px"></td>


                                                <td>Client Name<span style="color: Red">*</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlCname" runat="server" placeholder="select" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCname_OnSelectedIndexChanged"
                                                        Style="width: 250px">
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>

                                            <tr style="height: 32px">
                                                <td>AREA
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtArea" TabIndex="4" runat="server" CssClass="form-control" Width="228px"></asp:TextBox>
                                                </td>
                                                <td style="width: 150px"></td>

                                                <td>ZONE
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtZone" TabIndex="4" runat="server" CssClass="form-control" Width="228px"></asp:TextBox>
                                                </td>

                                                <td></td>

                                            </tr>

                                            <tr style="height: 32px">
                                                <td>Material Return Date                                             </td>
                                                <td>
                                                    <asp:TextBox ID="txtMATERIALIssuedate" TabIndex="4" runat="server" CssClass="form-control" Width="228px"></asp:TextBox>
                                                    <cc1:CalendarExtender ID="CEEmpDtofBirth" runat="server" Enabled="true" TargetControlID="txtMATERIALIssuedate"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                </td>
                                                <td style="width: 150px"></td>

                                                <td>Return By
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TxtReferedBy" TabIndex="4" runat="server" CssClass="sinput" Width="228px"></asp:TextBox>
                                                      <cc1:AutoCompleteExtender ID="EmpIdtoAutoCompleteExtender" runat="server"
                                                        ServiceMethod="GetEmpIDNames"
                                                        ServicePath="AutoCompleteAA.asmx"
                                                        MinimumPrefixLength="4"
                                                        CompletionInterval="100"
                                                        EnableCaching="true"
                                                        TargetControlID="TxtReferedBy"
                                                        FirstRowSelected="false"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                </td>

                                                <td></td>

                                            </tr>

                                            <tr style="height: 32px">
                                                <td>New/Existing Unit
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="rdbNew" TabIndex="1" runat="server" GroupName="AB" Text="CLOSED" />
                                                    <asp:RadioButton ID="rdbOLD" TabIndex="1" runat="server" GroupName="AB" Text="RUNNING" />
                                                </td>
                                                <td style="width: 150px"></td>

                                                <td>Remarks
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" TabIndex="4" runat="server" TextMode="MultiLine" CssClass="form-control" Width="228px"></asp:TextBox>
                                                </td>

                                                <td></td>

                                            </tr>


                                            <tr style="height: 32px">
                                                <td>ID
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlResourceID" TabIndex="4" runat="server" CssClass="form-control" Width="250px" AutoPostBack="true" OnSelectedIndexChanged="ddlResourceID_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                                <td style="width: 150px"></td>

                                                <td></td>
                                                <td></td>

                                                <td></td>

                                            </tr>


                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlclientid" EventName="SelectedIndexChanged" />
                                        <asp:AsyncPostBackTrigger ControlID="ddlCname" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>

                                <div align="right" style="margin-right: 30px; margin-top: 10px">
                                    <asp:Label ID="lblresult" runat="server" Text="" Visible="true" Style="color: Red"></asp:Label>
                                    <asp:Button ID="btnSave" runat="server" ValidationGroup="a" Text="SAVE" ToolTip="SAVE" OnClick="btnSave_Click"
                                        TabIndex="5" class="btn save" OnClientClick='return confirm("Are you sure you want to issue resource?");' />
                                    <asp:Button ID="btncancel" runat="server" ValidationGroup="b" TabIndex="6" Text="CANCEL"
                                        ToolTip="CANCEL" class=" btn save" OnClientClick='return confirm("Are you sure you want  to cancel this entry?");' />
                                </div>

                                <asp:UpdatePanel ID="UpTotal" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table style="position: relative; top: -45px">
                                            <tr>

                                                <td>
                                                    <asp:Label ID="lbltotalsum" runat="server" Text="Total Sum" Style="margin-left: 20px"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox runat="server" ID="txttotal" Style="margin-left: 80px; width: 228px" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="btncalculate" runat="server" ImageUrl="~/assets/calculator.png" class="btn save" OnClick="btncalculate_Click" ToolTip="Calculate" Style="margin-left: 2px" />
                                                </td>
                                            </tr>
                                        </table>


                                    </ContentTemplate>
                                </asp:UpdatePanel>


                                <table width="97%" style="margin-top: -30px">
                                    <tr>

                                        <td>
                                            <div align="right">
                                                <asp:Button ID="btnPDF" runat="server" TabIndex="6" Text="PDF"
                                                    ToolTip="PDF" class=" btn save" Style="margin-left: 20px" Visible="false" />
                                            </div>
                                        </td>

                                    </tr>
                                </table>
                                <asp:UpdatePanel ID="UpGv" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <%-- AutoPostBack="true" OnCheckedChanged="CbChecked_CheckedChanged" OnRowDataBound="gvresources_databound" OnRowDataBound="gvresources_RowDataBound"--%>
                                        <div class="rounded_corners;" style="margin-top: 10px;">


                                            <asp:GridView ID="gvresources" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table table-striped table-bordered table-condensed table-hover"
                                                ForeColor="#333333" GridLines="None" CellPadding="4" CellSpacing="3" Style="text-align: center; margin: 0px auto" Height="50px" HeaderStyle-HorizontalAlign="Center">

                                                <Columns>
                                                    <%-- 0 --%>

                                                    <asp:TemplateField HeaderStyle-BackColor="#fcf8e3">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkAll" runat="server" onclick="checkAll(this);" />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CbChecked" runat="server" Checked="false" AutoPostBack="true" OnCheckedChanged="CbChecked_CheckedChanged" />
                                                        </ItemTemplate>
                                                        <ItemStyle></ItemStyle>
                                                    </asp:TemplateField>


                                                    <%-- 1 --%>
                                                    <asp:TemplateField HeaderText="Resource ID" HeaderStyle-Width="70px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblresourceid" runat="server" Text='<%#Bind("ItemID")%>' Width="70px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%-- 2 --%>
                                                    <asp:TemplateField HeaderText="Resource Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblresourcename" runat="server" Text='<%#Bind("ItemName")%>' Width="200px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%-- 3 --%>
                                                    <asp:TemplateField HeaderText="Issued Qty" HeaderStyle-Width="70px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:Label ID="txtQty" runat="server" Width="70px" Text='<%#Bind("Qty")%>' Enabled="true"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%-- 4 --%>
                                                    <asp:TemplateField HeaderText="Already Returned Qty" HeaderStyle-Width="70px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:Label ID="txtAlreadyReturnQty" runat="server" Width="70px" Text='<%#Bind("ReturnQty")%>' Enabled="true"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%-- 5 --%>
                                                    <asp:TemplateField HeaderText="Balance" HeaderStyle-Width="50px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:Label ID="txtBalance" runat="server" Width="50px" Text='<%#Bind("Balance")%>' Enabled="true"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%-- 6 --%>
                                                    <asp:TemplateField HeaderText="Being Return Qty" HeaderStyle-Width="70px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtReturnQty" runat="server" Width="70px" Text="0" Enabled="true" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtQty_TextChanged1"></asp:TextBox>
                                                            <cc1:FilteredTextBoxExtender ID="FTBEQty" runat="server" TargetControlID="txtReturnQty"
                                                                ValidChars="0123456789.">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--  7--%>
                                                    <asp:TemplateField HeaderText="Condition" HeaderStyle-Width="100px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="rdbREUSABEL" TabIndex="1" runat="server" GroupName="CD" Text="Reusable" />
                                                            <asp:RadioButton ID="rdbSCRAP" TabIndex="1" runat="server" GroupName="CD" Text="Scrap" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--  8--%>
                                                    <asp:TemplateField HeaderText="Validity Till" HeaderStyle-Width="150px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtValiditityTill" runat="server" Width="150px" Text='<%#Bind("ValidityTill") %>' CssClass="form-control"></asp:TextBox>
                                                            <cc1:CalendarExtender ID="CEValidityDate" runat="server" Enabled="True" TargetControlID="txtValiditityTill"
                                                                Format="dd/MM/yyyy">
                                                            </cc1:CalendarExtender>
                                                            <cc1:FilteredTextBoxExtender ID="FTBE_To_Date" runat="server" Enabled="True" TargetControlID="txtValiditityTill"
                                                                ValidChars="/0123456789">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--  9--%>
                                                    <asp:TemplateField HeaderText="Price" HeaderStyle-Width="90px" HeaderStyle-BackColor="#fcf8e3">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtresourceprice" runat="server" Width="90px" Enabled="false" Text='<%#Bind("Price") %>' CssClass="form-control"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                            <asp:Label ID="lblTotalamt" runat="server" Text=""></asp:Label>

                                        </div>

                                    </ContentTemplate>
                                    <%-- <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
                                    </Triggers>--%>
                                </asp:UpdatePanel>




                            </div>

                            <%--   <div class="loading" align="center">

                                    <img src="assets/loader.gif" alt="" />
                                </div>--%>


                            <div class="clear">
                            </div>
                        </div>
                    </div>
                    <%--   </div>--%>
                </div>
                <div class="clear">
                </div>
                <!-- DASHBOARD CONTENT END -->
            </div>

            <!-- CONTENT AREA END -->
            <!-- FOOTER BEGIN -->
            <div id="footerouter">
                <div class="footer">
                    <div class="footerlogo">
                        <a href="http://www.diyostech.Com" target="_blank">Powered by DIYOS </a>
                    </div>
                    <!--    <div class="footerlogo">&nbsp;</div> -->
                    <div class="footercontent">
                        <a href="#">Terms &amp; Conditions</a> | <a href="#">Privacy Policy</a> | &copy;
                <asp:Label ID="lblcname" runat="server"></asp:Label>.
                    </div>
                    <div class="clear">
                    </div>
                </div>
            </div>
        </div>
        <!-- FOOTER END -->




    <script type="text/javascript">
        Sys.Browser.WebKit = {};
        if (navigator.userAgent.indexOf('WebKit/') > -1) {
            Sys.Browser.agent = Sys.Browser.WebKit;
            Sys.Browser.version = parseFloat(navigator.userAgent.match(/WebKit\/(\d+(\.\d+)?)/)[1]);
            Sys.Browser.name = 'WebKit';
        }

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function () {

                setProperty();
                GetEmpid();

            });
        };
    </script>

</asp:Content>

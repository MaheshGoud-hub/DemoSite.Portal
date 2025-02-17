<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Reports/ReportMaster.master" CodeBehind="ImportAttendance.aspx.cs" Inherits="DemoSite.Portal.ImportAttendance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

    <link rel="shortcut icon" href="assets/Mushroom.ico" />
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
        .loading {
            position: absolute;
            left: 50%;
            top: 50%;
                z-index: 20;
        }

     

        .modalbackground {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .overlay {
    background: #e9e9e9;
    display: none;
    position: absolute;
    top: 0;
    right: 0;
    bottom: 0;
    left: 0;
    opacity: 0.5;
}

        #social div {
            display: block;
        }

        .HeaderStyle {
            text-align: Left;
        }

        .style1 {
            width: 106px;
            padding-left: 40px;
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
            width: 130px;
        }

        .center {
            display: block;
            margin-left: auto;
            margin-right: auto;
            width: 50%;
        }
    </style>

    <script type="text/javascript">

        var month = "";
        var clientid = "%";



        function onCalendarHidden() {
            var cal = $find("calendar1");

            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.removeHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function onCalendarShown() {

            var cal = $find("calendar1");

            cal._switchMode("months", true);

            if (cal._monthsBody) {
                for (var i = 0; i < cal._monthsBody.rows.length; i++) {
                    var row = cal._monthsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.addHandler(row.cells[j].firstChild, "click", call);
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
                    //cal._switchMonth(target.date);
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
                select: function (event, ui) { $("#<%=ddlClientID.ClientID %>").attr("data-clientId", ui.item.value); OnAutoCompleteDDLClientidchange(event, ui); },
                select: function (event, ui) { $("#<%=ddlCName.ClientID %>").attr("data-clientId", ui.item.value); OnAutoCompleteDDLClientnamechange(event, ui); },
                minLength: 4
            });
        }

        function getSummaryData(ExcelNo) {

            if ($("#<%=txtmonth.ClientID %>").val() != "") {

                month = $("#<%=txtmonth.ClientID %>").val();
            }

            if ($("#<%=ddlClientID.ClientID %>").find('option:selected').text() != '-Select-' || $("#<%=ddlClientID.ClientID %>").find('option:selected').text() != '') {
                clientid = $("#<%=ddlClientID.ClientID %>").find('option:selected').val();
            }
            else {
                clientid = "%";
            }



            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/FameService.asmx/GetAttSummary",
                data: "{month:'" + month + "',Clientid:'" + clientid + "',ExcelNo:'" + ExcelNo+"'}",
                dataType: "json",
                //beforeSend: function () {
                //    $('#image').show();
                //},
                //complete: function () {
                //    $('#image').hide();
                //},
                success: function (data) {

                    console.log(data);
                    if ($.parseJSON(data.d).length > 0) {
                        var objdata = $.parseJSON(data.d);
                        document.getElementById('pnlAttSummary').style.visibility = 'visible';

                       
                        populateDataTable(objdata, ExcelNo);
                    }
                    else {

                        
                        $('#gvattsummarydata').hide();
                        document.getElementById('pnlAttSummary').style.visibility = 'hidden';
                    }
                },
                error: function (data) {
                    console.log(data);

                }
            });

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/FameService.asmx/GetUnsavedAttSummary",
                data: "{month:'" + month + "',Clientid:'" + clientid + "',ExcelNo:'" + ExcelNo +"'}",
                dataType: "json",
                //beforeSend: function () {
                //    $('#image').show();
                //},
                //complete: function () {
                //    $('#image').hide();
                //},
                success: function (data) {

                    console.log(data);
                    if ($.parseJSON(data.d).length > 0) {
                        var objdata = $.parseJSON(data.d);
                        document.getElementById('pnlnotinsertdata').style.visibility = 'visible';
                        populateUnsavedDataTable(objdata);
                    }
                    else {

                        // $('#image').hide();
                        $('#gvnotinsert').hide();
                        document.getElementById('pnlnotinsertdata').style.visibility = 'hidden';
                    }
                },
                error: function (data) {
                    console.log(data);

                }
            });
        }

        var populateDataTable;
        var populateUnsavedDataTable;

        $(document).ready(function () {

            setProperty();



            populateDataTable = function (data,ExcelNo) {
                var columns = [];
                var columnNames = [];

                console.log(data);

                if (data.length > 0) {
                    $.each(data[0], function (k, v) {
                        columnNames.push(k)
                    });


                    for (var i in columnNames) {
                        columns.push({ data: columnNames[i], title: columnNames[i] });
                    }

                   

                    $('#gvattsummarydata').show();

                    var GriDetails = $("#gvattsummarydata").on('init.dt', function () {
                    }).DataTable({

                        'processing': true,
                        'language': {
                            'loadingRecords': '&nbsp;',
                            'processing': '<div class="spinner"></div>'
                        },
                        "bPaginate": false,
                        "bDestroy": true,
                        "bInfo": false,
                        "bSort": false,
                        "paging": false,
                        "searching": false,
                        "orderable": false,
                        data: data,
                        columns: columns

                    })

                    if (ExcelNo == "") {
                        GriDetails.columns([3]).visible(true);
                        GriDetails.columns([4,5, 6]).visible(false);

                    }
                    else {
                        GriDetails.columns([4,5, 6]).visible(true);
                        GriDetails.columns([3]).visible(false);

                    }
                }

            }

            populateUnsavedDataTable = function (data) {
                var columns = [];
                var columnNames = [];

                console.log(data);

                if (data.length > 0) {
                    $.each(data[0], function (k, v) {
                        columnNames.push(k)
                    });


                    for (var i in columnNames) {
                        columns.push({ data: columnNames[i], title: columnNames[i] });
                    }

                    $('#gvnotinsert').remove();


                    $('#gvnotinsert').show();



                    var UnsavedGriDetails = $("#gvnotinsert").on('init.dt', function () {
                    }).DataTable({

                        'processing': true,
                        'language': {
                            'loadingRecords': '&nbsp;',
                            'processing': '<div class="spinner"></div>'
                        },
                        "bPaginate": false,
                        "bDestroy": true,
                        "bInfo": false,
                        "bSort": false,
                        "paging": false,
                        "searching": false,
                        "orderable": false,
                        data: data,
                        columns: columns

                    })
                }

            }

            $("#<%=txtmonth.ClientID %>").change(function () {

                getSummaryData("");
            });
        });

        function OnAutoCompleteDDLClientidchange(event, ui) {
            $("#<%=ddlClientID.ClientID %>").trigger('change');
        }

        function OnAutoCompleteDDLClientnamechange(event, ui) {
            $("#<%=ddlCName.ClientID %>").trigger('change');
        }

        var ImportAttendance = function () {
            var fileUpload = $("#leadUploadFile").get(0);
            var files = fileUpload.files;
            var fileData = new FormData();
            for (var i = 0; i < files.length; i++) {
                fileData.append(files[i].name, files[i]);
            }
            console.log(fileData);
            var month = $("#<%=txtmonth.ClientID%>").val();
            var AttSno = $("#<%=ddlAttSNo.ClientID%>").val();
            fileData.append('Month', month);
            fileData.append('AttSno', AttSno);
            if ($("#leadUploadFile").val()) {
                var ajaxUrl = "/FameService.asmx/ImportAttendance";
                $.ajax({
                    url: ajaxUrl,
                    data: fileData,
                    type: "POST",
                    beforeSend: function () {
                      //  $('#image').show();
                        $(".overlay").show();
                    },
                    complete: function () {
                        //$('#image').hide();
                        $(".overlay").hide();
                    },
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        
                        if (data.msg != "Ex") {
                            console.log(data.ExcelNo)
                           // $("#image").hide();
                            $(".overlay").hide();

                            getSummaryData(data.ExcelNo);

                            alert("Successfully Imported")
                            $("#<%=txtmonth.ClientID%>").val('')
                            $("#leadUploadFile").val(null);

                        }
                        else {
                            alert("Error Occurred");
                        }
                    },
                    error: function (err) {
                        console.log(err)
                    }
                })
            }
        }
    </script>


    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder" style="min-height: 600px">
        <div class="content-holder">
            <h1 class="dashboard_heading"></h1>
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea" style="min-height: 550px">
                <div class="dashboard_full">
                    <div class="sidebox">
                        <div>
                            <h4 style="text-align: right">
                                <asp:LinkButton ID="lnkempnameImportfromexcel" Text="Export Sample Excel" runat="server"
                                    OnClick="lnkempnameImportfromexcel_Click"></asp:LinkButton>
                            </h4>
                        </div>
                        <div class="boxhead">
                            <h2 style="text-align: center">Employee Attendance&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </h2>
                        </div>

                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <div class="boxbody" style="padding: 5px 5px 5px 5px; min-height: 600px">
                            <!--  Content to be add here> -->

                            <div>

                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 60px">Option</td>

                                        <td style="width: 100px">
                                            <asp:DropDownList runat="server" ID="ddloption" Width="125px" OnSelectedIndexChanged="ddloption_SelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem>Month Wise</asp:ListItem>
                                                <asp:ListItem>Client Wise</asp:ListItem>
                                            </asp:DropDownList>

                                        </td>

                                        <td style="width: 20px"></td>

                                        <td style="width: 100px; text-align: right; position: relative; right: 8px;">Attendance Mode</td>

                                        <td style="width: 100px">
                                            <asp:DropDownList runat="server" ID="ddlAttendanceMode">
                                                <asp:ListItem>Full Attendance</asp:ListItem>
                                                <%--<asp:ListItem>Individual Attendance</asp:ListItem>--%>
                                            </asp:DropDownList></td>
                                        <td style="width: 60px"></td>

                                        <td style="width: 100px"></td>
                                        <td style="width: 100px"></td>

                                        <td style="width: 60px"></td>

                                        <td></td>

                                    </tr>


                                    <tr style="position: relative; top: 10px">

                                        <td style="width: 60px">Month</td>
                                        <td style="width: 100px">

                                            <asp:TextBox ID="txtmonth" runat="server" Text="" class="sinput" Width="100px"></asp:TextBox>
                                            <cc1:CalendarExtender ID="Txt_Month_CalendarExtender" runat="server" BehaviorID="calendar1"
                                                Enabled="true" Format="MMM-yyyy" TargetControlID="txtmonth" DefaultView="Months" OnClientHidden="onCalendarHidden" OnClientShown="onCalendarShown"></cc1:CalendarExtender>

                                        </td>

                                        <td style="width: 20px"></td>

                                        <td style="width: 100px; text-align: right; position: relative; right: 8px;">
                                            <asp:Label ID="lblclientid" runat="server" Text="Client ID" Visible="false"></asp:Label><span style="color: Red"></span>
                                        </td>
                                        <td style="width: 100px">
                                            <asp:DropDownList ID="ddlClientID" runat="server" Width="120px" TabIndex="2" class="ddlautocomplete chosen-select" AutoPostBack="True"
                                                OnSelectedIndexChanged="ddlClientID_SelectedIndexChanged" Visible="false">
                                            </asp:DropDownList>
                                        </td>

                                        <td style="width: 60px"></td>

                                        <td style="width: 100px">
                                            <asp:Label ID="lblclientname" runat="server" Text="Client Name" Visible="false"></asp:Label>
                                        </td>

                                        <td style="width: 100px">
                                            <asp:DropDownList ID="ddlCName" runat="server" class="ddlautocomplete chosen-select" AutoPostBack="True"
                                                Width="125px" OnSelectedIndexChanged="ddlCName_SelectedIndexChanged" Visible="false">
                                            </asp:DropDownList>

                                        </td>

                                        <td style="width: 60px"></td>

                                        <td >
                                            <asp:Button ID="btnClear" runat="server" Text="Clear" class=" btn save" Visible="false"
                                                OnClick="btnClear_Click" />
                                        </td>

                                    </tr>

                                </table>

                                <table>
                                    <tr style="position: relative; top: 10px">


                                        <td>Select File: </td>
                                        <td>
                                            <input type="file" id="leadUploadFile" />

                                        </td>


                                        <td>
                                            <asp:FileUpload ID="fileupload1" Visible="false" runat="server" />

                                            <asp:Button ID="btnImportExcel" runat="server" Text="Import Excel" class="btn save"
                                                OnClientClick="ImportAttendance();return false;" />

                                            <asp:Button ID="btnExport" runat="server" Text="Unsaved" Style="background-color: #d9534f; border-color: #d43f3a;"
                                                OnClick="btnExport_Click" Visible="false" Width="98px" />
                                        </td>

                                    </tr>

                                </table>

                                <asp:DropDownList runat="server" ID="ddlAttSNo" Visible="false">
                                    <asp:ListItem>1</asp:ListItem>
                                    <asp:ListItem>2</asp:ListItem>
                                </asp:DropDownList>

                            </div>


                           

                            <div class="overlay">
                                  <img id="loading" class="loading" src="../assets/loader.gif" style="display: none" />
                            </div>

                            <br />
                            <br />

                            <div class="panel panel-default" id="pnlAttSummary" style="visibility: hidden; font-size: 14px; font-family: Calibri; width: 900px; border-color: #1dacd6; border-width: 4px; margin: 0px auto; box-shadow: rgba(0, 0, 0, 0.25) 0px 14px 28px, rgba(0, 0, 0, 0.22) 0px 10px 10px;">
                                <div class="panel-heading" style="font-weight: bold; background-color: #1dacd6">Attendance Summary</div>
                                <div class="panel-body" style="overflow-x:scroll">

                                    <%-- <asp:GridView ID="gvattsummarydata" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="table table-striped table-bordered table-condensed table-hover">
                                        <Columns></Columns>
                                    </asp:GridView>--%>

                                    <table class="table table-striped table-bordered" id="gvattsummarydata" style="width: 100%;">
                                        <thead>
                                        </thead>
                                    </table>


                                </div>

                            </div>

                            <div class="panel panel-default" id="pnlnotinsertdata" style="visibility: hidden; font-size: 14px; position: relative; top: 20px; font-family: Calibri; width: 900px; border-color: #ff4040; border-width: 4px; margin: 0px auto; box-shadow: rgba(0, 0, 0, 0.25) 0px 14px 28px, rgba(0, 0, 0, 0.22) 0px 10px 10px;">
                                <div class="panel-heading" style="font-weight: bold; background-color: #ff4040">Unsaved data</div>
                                <div class="panel-body">

                                    <%--                                    <asp:GridView ID="gvnotinsert" runat="server" AutoGenerateColumns="true" ShowHeader="True" Style="background-color: white" CssClass="table table-striped table-bordered table-condensed table-hover">
                                        <Columns></Columns>
                                    </asp:GridView>--%>

                                    <table class="table table-striped table-bordered" id="gvnotinsert" style="width: 100%;">
                                        <thead>
                                        </thead>
                                    </table>

                                </div>
                            </div>


                        </div>
                    </div>
                    <!-- DASHBOARD CONTENT END -->
                </div>
            </div>
            <!-- CONTENT AREA END -->

        </div>
    </div>

</asp:Content>


<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Module_Employees/EmployeeMaster.master" CodeBehind="ClientAttendancePage.aspx.cs" Inherits="DemoSite.Portal.ClientAttendancePage" %>

<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
    <link rel="shortcut icon" href="../assets/Mushroom.ico" />
    <link rel="stylesheet" href="../css/global.css" />
    <link href="../css/boostrap/css/bootstrap.css" rel="stylesheet" />
    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>
    <script src="../script/jquery.stickytableheaders.js" type="text/javascript"></script>

    <style type="text/css">
        .lbl-thin {
            font-weight: 100 !important;
        }

        /* Automatic Serial Number Row */
        .css-serial {
            counter-reset: serial-number; /* Set the serial number counter to 0 */
        }

            .css-serial td:first-child:before {
                counter-increment: serial-number; /* Increment the serial number counter */
                content: counter(serial-number); /* Display the counter */
            }

        #fade {
            display: none;
            position: absolute;
            top: 0%;
            left: 0%;
            width: 100%;
            height: 2000px;
            background-color: #ababab;
            z-index: 1001;
            -moz-opacity: 0.8;
            opacity: .70;
            filter: alpha(opacity=80);
        }

        #modal {
            display: none;
            position: absolute;
            top: 45%;
            left: 45%;
            width: 100px;
            height: 100px;
            padding: 30px 15px 0px;
            border: 3px solid #ababab;
            box-shadow: 1px 1px 10px #ababab;
            border-radius: 20px;
            background-color: white;
            z-index: 1002;
            text-align: center;
            overflow: auto;
        }

        #results {
            font-size: 1.25em;
            color: red;
        }

        .ui-autocomplete {
            max-height: 200px;
            overflow-y: auto; /* prevent horizontal scrollbar */
            overflow-x: hidden;
        }
        /* IE 6 doesn't support max-height
   * we use height instead, but this forces the menu to always be this tall
   */ * html .ui-autocomplete {
            height: 200px;
        }

        .custom-combobox {
            position: relative;
            display: inline-block;
            width: 84%;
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
            width: 100%;
        }

        .btnhgtwt {
            top: 0px;
            height: 31px;
        }

        .num-txt {
            padding: 0 5px;
            width: 40px;
        }
    </style>

    <script type="text/javascript">

        (function ($) {
            $.widget("custom.combobox", {
                _create: function () {
                    this.wrapper = $("<span>")
                        .addClass("custom-combobox")
                        .insertAfter(this.element);

                    this.element.hide();
                    this._createAutocomplete();
                    this._createShowAllButton();
                    this.input.attr("placeholder", this.element.attr('data-placeholder'));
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
                            tooltipClass: "ui-state-highlight"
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
                        .attr("title", "Show All")
                        .tooltip()
                        .appendTo(this.wrapper)
                        .button({
                            icons: {
                                primary: "ui-icon-triangle-1-s"
                            },
                            text: false
                        })
                        .removeClass("ui-corner-all")
                        .addClass("custom-combobox-toggle ui-corner-right btnhgtwt")
                        .mousedown(function () {
                            wasOpen = input.autocomplete("widget").is(":visible");
                        })
                        .click(function () {
                            input.focus();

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
        })(jQuery);


        jQuery.fn.forceNumeric = function () {
            return this.each(function () {
                $(this).keydown(function (e) {
                    var key = e.which || e.keyCode;

                    if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
                        // numbers   
                        key >= 48 && key <= 57 ||
                        // Numeric keypad
                        key >= 96 && key <= 105 ||
                        // comma, period and minus, . on keypad
                        key == 190 || key == 188 || key == 109 || key == 110 ||
                        // Backspace and Tab and Enter
                        key == 8 || key == 9 || key == 13 ||
                        // Home and End
                        key == 35 || key == 36 ||
                        // left and right arrows
                        key == 37 || key == 39 ||
                        // Del and Ins
                        key == 46 || key == 45)
                        return true;

                    return false;
                });
                $(this).keydown(function (e) {
                    CalculateTotals();
                    var linetotal = 0;
                    $(this).parent().parent().find(".num-txt").each(function () {
                        linetotal += parseInt($(this).val());
                    });
                    $(this).parent().parent().find(".txt-linetotal").text(linetotal);
                });
            });
        }

        $(document).ready(function () {

            var AttSNo = $("#<%=ddlAttSNo.ClientID %>").val();
            $('#<%=HidAttSno.ClientID%>').val(AttSNo);
            $(".num-txt").forceNumeric();
            $(".txt-calender").datepicker({ defaultDate: new Date(), dateFormat: 'dd/mm/yy' });
            var tdate = new Date();
            $(".txt-calender").val(getFormattedDate(tdate));
            $(".ddlautocomplete").combobox({
                select: function (event, ui) { $("#<%=divClient.ClientID %>").attr("data-clientId", ui.item.value); OnAutoCompleteDDLchange(event, ui); },
                minLength: 4
            });
            GetClientsValues();
            Get_EmpAtt_Fields();
            chkchange();
            txtoldEmpIdAutoComplete();
            txtEmpIdAutoComplete();


            $("#<%=ddlClientID.ClientID %>").unbind('change').change(function () {
                var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
                $('#<%=hidClientID.ClientID%>').val(clientId);
            })
            $("#<%=ddlMonth.ClientID %>").unbind('change').change(function () {
                var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
                var Month = 0;
                var Chk = $("#<%=chkold.ClientID %>").is(":checked");
                if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                    Month = $("#<%=txtmonth.ClientID %>").val();
                }
                else {
                    Month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
                }
                var AttSNo = $("#<%=ddlAttSNo.ClientID %>").val();
                var Chk = $("#<%=chkold.ClientID %>").is(":checked");
                $('#<%=hidMonth.ClientID%>').val(Month);
                $('#<%=hidClientID.ClientID%>').val(clientId);
                $('#<%=HidAttSno.ClientID%>').val(AttSNo);
                if (Month != "0") {
                    ChangeDesgnValues(clientId, Month, Chk);
                    GetEmpAtt(clientId, Month, AttSNo, "0", Chk);
                    SyncEmpAtt();
                    BindSummary();
                }
            })
            $("#<%=txtmonth.ClientID %>").unbind('change').change(function () {
                var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
                var Month = 0;
                var Chk = $("#<%=chkold.ClientID %>").is(":checked");
                if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                    Month = $("#<%=txtmonth.ClientID %>").val();
                }
                else {
                    Month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
                }
                var AttSNo = $("#<%=ddlAttSNo.ClientID %>").val();
                var Chk = $("#<%=chkold.ClientID %>").is(":checked");

                $('#<%=hidMonth.ClientID%>').val(Month);
                $('#<%=hidClientID.ClientID%>').val(clientId);
                $('#<%=HidAttSno.ClientID%>').val(AttSNo);
                if (Month != "0") {
                    ChangeDesgnValues(clientId, Month, Chk);
                    GetEmpAtt(clientId, Month, AttSNo, "0", Chk);
                    SyncEmpAtt();
                    BindSummary();
                }
            })


            $("#<%=ddlAttSNo.ClientID %>").unbind('change').change(function () {
                var AttSNo = $("#<%=ddlAttSNo.ClientID %>").val();
                $('#<%=HidAttSno.ClientID%>').val(AttSNo);
            })


        })

        function chkchange() {
            if (document.getElementById("<%=chkold.ClientID%>").checked) {

                document.getElementById("<%=txtmonth.ClientID %>").style.visibility = "visible";
                document.getElementById("<%=ddlMonth.ClientID %>").style.visibility = "hidden";
                $("<%=txtmonth.ClientID %>").val("");


            } else {
                document.getElementById("<%=txtmonth.ClientID %>").style.visibility = "hidden";
                document.getElementById("<%=ddlMonth.ClientID %>").style.visibility = "visible";
                $("<%=txtmonth.ClientID %>").val("");

            }
        }

        function GetClientsValues() {
            var json = JSON.parse($("#<%=hdClientData.ClientID %>").val());
            $("#<%=divClient.ClientID %>").attr("data", JSON.stringify(json));
            var data = json;
            BindClientIdDDL(data);
            BindClientNameDDL(data);
        }

        function BindClientIdDDL(data) {
            $("#<%=ddlClientID.ClientID %>").html("");
            $("#<%=ddlClientID.ClientID %>").append("<option value='-1'></option>");

            var databs = [];
            $.each(data, function (index, element) {
                databs.push(element.ClientId);
            });
            databs.sort();
            $.each(databs, function (index, element) {
                $("#<%=ddlClientID.ClientID %>").append("<option value=" + element + ">" + element + "</option>");
            });
        }

        function BindClientNameDDL(data) {
            $("#<%=ddlClientName.ClientID %>").html("");
            $("#<%=ddlClientName.ClientID %>").append("<option value='-1'></option>");
            $.each(data, function (index, element) {
                $("#<%=ddlClientName.ClientID %>").append("<option value=" + element.ClientId + ">" + element.ClientName + "</option>");
                });
        }

        function SetAutoCompleteValue(ddlid, defValue) {

            if (ddlid == "id") {
                $("#<%=ddlClientName.ClientID %>").combobox("destroy");
                $("#<%=ddlClientName.ClientID %>").val(defValue);
                $("#<%=ddlClientName.ClientID %>").combobox({
                    select: function (event, ui) { OnAutoCompleteDDLchange(event, ui); }
                });
            }
            else {
                $("#<%=ddlClientID.ClientID %>").combobox("destroy");
                $("#<%=ddlClientID.ClientID %>").val(defValue);
                $("#<%=ddlClientID.ClientID %>").combobox({
                    select: function (event, ui) { OnAutoCompleteDDLchange(event, ui); }
                });
            }
        }

        function OnAutoCompleteDDLchange(event, ui) {

            var targetddlid = "";
            console.log(event.target.id);
            if (event.target.id === "ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_ddlClientID") { targetddlid = "id"; }
            else if (event.target.id === "ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_ddlClientName") targetddlid = "name";
            SetAutoCompleteValue(targetddlid, ui.item.value);
            $("#<%=ddlMonth.ClientID %>").val(0);
            $("#<%=tblSummary.ClientID%>").find("tr:gt(0)").remove();
            $("#<%=tblattendancegrid.ClientID%>").find("tr:gt(1)").remove();
            if (targetddlid == '#<%=ddlClientName.ClientID %>' || targetddlid == '#<%=ddlClientID.ClientID %>') { ChangeClientValues(ui.item.value); }
        }

        function txtoldEmpIdAutoComplete() {
            $("#<%=txtoldEmpId.ClientID %>").autocomplete({
                source: function (request, response) {

                    var month = 0;
                    var Chk = $("#<%=chkold.ClientID %>").is(":checked");
                    if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                        month = $("#<%=txtmonth.ClientID %>").val();
                            }
                            else {
                                month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
                    }
                    var url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                    var ajaxUrl = url.substring(0, url.lastIndexOf('/')) + "/FameService.asmx/GetEmployessData";
                    $.ajax({
                        type: "POST",
                        url: ajaxUrl,
                        //data: '{ "strid": "' + request.term + '"}',
                        data: "{strid:'" + request.term + "',month:'" + month + "',Chk:'" + Chk + "'}",
                        async: true,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (json) {
                            console.log(json);
                            if (json != "") {

                                response($.map(json, function (item) {
                                    var obj = { value: item.EmpName + "|<>|" + item.empstatus + "|<>|" + item.EmpId, label: item.OLDEMPID };
                                    return obj;
                                }));
                            }
                        },
                        error: function (json) { InvalidEmpData(); }
                    });
                },
                minLength: 3,
                select: function (event, ui) {

                    $("#<%=trAddData.ClientID %>").removeAttr("data-emp-id");
                            $("#<%=trAddData.ClientID %>").removeAttr("data-emp-name");
                   <%-- $("#<%=trAddData.ClientID %>").removeAttr("data-emp-desg");--%>
                            $("#<%=trAddData.ClientID %>").removeAttr("data-emp-empstatus");
                            $("#<%=trAddData.ClientID %>").removeAttr("data-oldemp-id");

                            var vals = ui.item.value.split('|<>|');
                            $("#<%=txtEmpName.ClientID %>").val(vals[0]);
                   <%-- $("#<%=ddlEmpDesg.ClientID %>").val(vals[0]);--%>
                            $("#<%=lblempstatus.ClientID %>").val(vals[1]);
                            $("#<%=txtEmpId.ClientID %>").val(vals[2]);

                            $("#<%=trAddData.ClientID %>").attr("data-emp-id", vals[2]);
                            $("#<%=trAddData.ClientID %>").attr("data-emp-name", vals[0]);
                   <%-- $("#<%=trAddData.ClientID %>").attr("data-emp-desg", vals[0]);--%>
                            $("#<%=trAddData.ClientID %>").attr("data-emp-status", vals[1]);
                            $("#<%=trAddData.ClientID %>").attr("data-oldemp-id", ui.item.label);

                    GetAttendanceDuplicates();
                    this.value = ui.item.label
                    return false;
                }
            })
        }

        function txtEmpIdAutoComplete() {
            $("#<%=txtEmpId.ClientID %>").autocomplete({

                source: function (request, response) {

                    var month = 0;
                    var Chk = $("#<%=chkold.ClientID %>").is(":checked");
                    if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                        month = $("#<%=txtmonth.ClientID %>").val();
                            }
                            else {
                                month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
                    }
                    var url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                    var ajaxUrl = url.substring(0, url.lastIndexOf('/')) + "/FameService.asmx/GetSofwareEmployessData";
                    $.ajax({
                        type: "POST",
                        url: ajaxUrl,
                        //data: '{ "strid": "' + request.term + '"}',
                        data: "{strid:'" + request.term + "',month:'" + month + "',Chk:'" + Chk + "'}",
                        async: true,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (json) {
                            console.log(json);
                            if (json != "") {

                                response($.map(json, function (item) {
                                    var obj = { value: item.EmpName + "|<>|" + item.empstatus + "|<>|" + item.OLDEMPID, label: item.EmpId };
                                    return obj;
                                }));
                            }
                        },
                        error: function (json) { InvalidEmpData(); }
                    });
                },
                minLength: 3,
                select: function (event, ui) {

                    $("#<%=trAddData.ClientID %>").removeAttr("data-emp-id");
                            $("#<%=trAddData.ClientID %>").removeAttr("data-emp-name");
                   <%-- $("#<%=trAddData.ClientID %>").removeAttr("data-emp-desg");--%>
                            $("#<%=trAddData.ClientID %>").removeAttr("data-emp-empstatus");
                            $("#<%=trAddData.ClientID %>").removeAttr("data-oldemp-id");

                            var vals = ui.item.value.split('|<>|');
                            $("#<%=txtEmpName.ClientID %>").val(vals[0]);
                   <%-- $("#<%=ddlEmpDesg.ClientID %>").val(vals[0]);--%>
                            $("#<%=lblempstatus.ClientID %>").val(vals[1]);
                            $("#<%=txtoldEmpId.ClientID %>").val(vals[2]);

                            $("#<%=trAddData.ClientID %>").attr("data-oldemp-id", vals[2]);
                            $("#<%=trAddData.ClientID %>").attr("data-emp-name", vals[0]);
                   <%-- $("#<%=trAddData.ClientID %>").attr("data-emp-desg", vals[0]);--%>
                            $("#<%=trAddData.ClientID %>").attr("data-emp-status", vals[1]);
                            $("#<%=trAddData.ClientID %>").attr("data-emp-id", ui.item.label);


                    GetAttendanceDuplicates();
                    this.value = ui.item.label
                    return false;
                }
            })
        }

        function GetAttendanceDuplicates() {
            // openModal();
            var empid = $("#<%=txtEmpId.ClientID %>").val();
            var oldempid = $("#<%=txtoldEmpId.ClientID %>").val();

            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var month = 0;
            var Chk = $("#<%=chkold.ClientID %>").is(":checked");
            if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                month = $("#<%=txtmonth.ClientID %>").val();
                    }
                    else {
                        month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
            }

            var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();

            var url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
            var ajaxUrl = url.substring(0, url.lastIndexOf('/')) + "/FameService.asmx/GetAttendanceDuplicates";

            if (oldempid != undefined && oldempid != "0" && oldempid != "" && month != undefined && month != "0") {
                $.ajax({
                    type: "POST",
                    url: ajaxUrl,
                    data: "{empid:'" + oldempid + "',month:'" + month + "',Chk:'" + Chk + "',Attsno:'" + AttSno + "'}",
                    async: false,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (json, b, c) {
                        if (json != "") {
                            //var res = JSON.parse(json.d);
                            if (json.msg == "success") {
                                AddDuplicatesTbl(json.Obj);
                                $("#divDuplicates").show();
                            }
                            else if (json.msg == "nodata") {
                                $("#tblDuplicates >tbody").html("");
                                $("#divDuplicates").hide();
                            }
                        }
                    },
                    error: function (json) { alert('fail'); }
                });
            }
            // closeModal();
        }

        function getFormattedDate(date) {
            var year = date.getFullYear();
            var month = (1 + date.getMonth()).toString();
            month = month.length > 1 ? month : '0' + month;
            var day = date.getDate().toString();
            day = day.length > 1 ? day : '0' + day;
            return day + '/' + month + '/' + year;
        }

        // ------------------ GET EMP ATT FIELDS -----------------------------------------//
        function Get_EmpAtt_Fields() {
            var ajaxUrl = "/FameService.asmx/Get_EmpAtt_Fields";
            console.log(ajaxUrl)
            $.ajax({
                url: ajaxUrl,
                type: 'get',
                contentType: 'application/json;charset=utf-8',
                dataType: 'json',
                success: function (data) {
                    console.log(data);
                    var trHtml = "";
                    var thead = "";
                    var trCol = "<td></td>";
                    if (data.d.length > 0) {
                        for (var k = 0; k < data.d.length; k++) {
                            if (data.d[k].ColumnName != "EmpID" && data.d[k].ColumnName != "StopPayment" && data.d[k].ColumnName != "GDXID" && data.d[k].ColumnName != "EmpName" && data.d[k].ColumnName != "Design") {
                                var td = '<td><input id="txt' + data.d[k].ColumnName.split(" ").join("") + '" class="form-control" placeholder="' + data.d[k].Fieldname + '" value = "0" style="width: 40px;"/> </td>'
                                var th = '<th style="width:250px">' + data.d[k].Fieldname + '</th>'
                            }
                            thead = thead + th;
                            trHtml = trHtml + td;
                        }
                        for (var k = 0; k < data.d.length; k++) {
                            if (data.d[k].ColumnName == "StopPayment") {
                                var tdcol = '<td colspan="1" style="text-align: center;">' + data.d[k].Fieldname + '</td>';
                            }
                            else {
                                var tdcol = '<td style="text-align: center;">' + data.d[k].Fieldname + '<span class="SpnFieldID" style="display:none">' + data.d[k].FieldID + '</span></td>';
                            }
                            trCol = trCol + tdcol;
                        }
                        $("#<%=trAddData.ClientID %>").append(trHtml);
                        $("#<%=trColumns.ClientID %>").append(trCol);
                        thead = '<th> Designation </th>' + thead + '<th> Totals </th>'
                        $("#<% =trHeadings.ClientID%>").append(thead);
                    }
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }

        //--------------------- CHANGE DESGN VALUES ---------------------------------
        function ChangeDesgnValues(cid, month, Chk) {
            $("#<%=ddlEmpDesg.ClientID %>").empty();
            var o = new Option("Select", "0");
            $(o).html("Select");
            $("#<%=ddlEmpDesg.ClientID %>").append(o);
            $.ajax({
                type: "POST",
                url: "/FameService.asmx/BindDesgnTempAttendance",
                data: "{clientId:'" + cid + "',month:'" + month + "',Chk:'" + Chk + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (r) {
                    $.each(r, function () {
                        $("#<%=ddlEmpDesg.ClientID %>").append($('<option>').text(this.Design).attr('value', this.DesignId));

                            });
                        },

                        error: function (err) {
                            console.log(err);
                        }
                    });


        }
        // ----------------------- GET EMP ATT---------------------------------
        function GetEmpAtt(ClientID, Month, AttSno, empID, Chck) {
            var ajaxUrl = "/FameService.asmx/GetEmpAtt_Data";
            console.log(ajaxUrl)
            $.ajax({
                url: ajaxUrl,
                data: JSON.stringify({ ClientID: ClientID, Month: Month, AttSno: AttSno, EmpID: empID, Chk: Chck }),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    console.log(data);
                    $('.rowsData').remove();
                    $('.trData').remove();
                    if (data.msg == "Success") {
                        var obj = $.parseJSON(data.Obj);
                        console.log(obj);
                        if (obj.Table.length > 0) {
                            //var Kobj = $.parseJSON(obj);
                            var Tdata = obj.Table;
                            console.log(Tdata);
                            $('.trData').remove();
                            for (var i = 0; i < Tdata.length - 1; i++) {
                                var cls = "trData" + i;
                                var tr = '<tr class="' + cls + ' rowsData"> <td><button type="button" style="display:none" onclick="GetRowData(this);return false;" class="btn btn-link">'
                                    + '<span class="glyphicon glyphicon-pencil"></span>  </button>'
                                    + '<button type="button" class="btn btn-danger" onclick="DeleteRow(this); return false;"><i class="glyphicon glyphicon-trash"></i></button></td></tr>'

                                $("#<%=tblattendancegrid.ClientID %>").append(tr);
                                var trdata = "";
                                var RowData = "";
                                for (var j = 0; j < Tdata[i].length; j++) {
                                    if (j == 0 || j == 1 || j == 2) {
                                        RowData = '<td colspan="1">' + Tdata[i][j] + '</td>';
                                    }
                                    else if (j == 3) {
                                        RowData = '<td colspan="1">' + Tdata[i][j] + ' <span style="display:none">,' + Tdata[i][j + 1] + ' </span></td>';
                                        j++;
                                    }
                                    else if (j == 5) {
                                        var checked = Tdata[i][j];
                                        if (checked == true) {
                                            RowData = '<td>' + '<input type="checkbox" class="StopPayment" checked/></td>'
                                        }
                                        else {
                                            RowData = '<td>' + '<input type="checkbox" class="StopPayment"/>' + '</td>'
                                        }
                                    }
                                    else {
                                        //RowData = '<td>' + Tdata[i][j] + '</td>';
                                        RowData = '<td>' + '<input type="text" class="form-control" value = "' + Tdata[i][j] + '"/>' + '</td>'
                                    }
                                    trdata = trdata + RowData;
                                }
                                var classID = '.trData' + i;
                                $(classID).append(trdata);
                            }

                        }
                    }
                    else if (data.msg == "nodata") {
                        // alert("Attendance Not Avaialable for  this month of the Selected client")
                        //$('.rowsData').remove();
                    }
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }



        // -------------------------------- ROW DATA ----------------------
        function GetRowData(data) {
            console.log(data);
            var _row = $(data).parents("tr");
            var cols = _row.children("td");
            console.log(cols);
            var GDXID = $(cols[1]).text();
            var EmpID = $(cols[2]).text();
            var EmpName = $(cols[3]).text();
            var Designatioon = $(cols[4]).text().split(",")[0].trim();
            var StopPayment = $(cols[5]).text();
            if (StopPayment == "true") {
                $("#<%=chkstoppayment.ClientID %>").prop('checked', true);
            }
            else {
                $("#<%=chkstoppayment.ClientID %>").prop('checked', false);
            }
            $("#<%=chkstoppayment.ClientID %>").val(StopPayment)
            $("#<%=txtEmpId.ClientID %>").val(EmpID)
            $("#<%=txtEmpName.ClientID %>").val(EmpName)
            $("#<%=txtoldEmpId.ClientID %>").val(GDXID)
            $("#<%=ddlEmpDesg.ClientID %> option").filter(function () {
                return this.text == Designatioon;
            }).attr('selected', true);

            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var Month = "0";
            var Chk = $("#<%=chkold.ClientID %>").is(":checked");
            if (Chk == true) {
                Month = $("#<%=txtmonth.ClientID %>").datepicker('getDate');
                    }
                    else {
                        Month = $("#<%=ddlMonth.ClientID %>").find(":selected").index().toString();
            }
            var AttSNo = $("#<%=ddlAttSNo.ClientID %>").val();
            var ajaxUrl = "/FameService.asmx/GetAttFields_Data";
            $.ajax({
                url: ajaxUrl,
                data: JSON.stringify({ ClientID: clientId, Month: Month, AttSno: AttSNo, EmpID: EmpID }),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    console.log(data);
                    for (var k = 0; k < data.d.length; k++) {
                        if (data.d[k].ColumnName != "EmpID" && data.d[k].ColumnName != "EmpName" && data.d[k].ColumnName != "Design") {
                            var ID = "#txt" + data.d[k].ColumnName.split(" ").join("");
                            $(ID).val(data.d[k].FieldValue)
                        }
                    }
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }
        //------------------------ SAVE ATTENDANCE -----------------------
        var AttendanceDet = [];
        function SaveTempAttendance() {
            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var month = "0";
            var Chk = $("#<%=chkold.ClientID %>").is(":checked");
            if (Chk == true) {
                var month = $("#<%=txtmonth.ClientID %>").datepicker('getDate');
                                //var year = date.getFullYear().toString();
                                //var monthv = date.getMonth();
                                //if (monthv == 11) {
                                //    monthv = 12;
                                //}
                                //else {
                                //    monthv = date.getMonth() + 1;
                                //}
                                //month = monthv + year.substr(2, 2);
                            }
                            else {
                                month = $("#<%=ddlMonth.ClientID %>").find(":selected").index().toString();
            }
            var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();
            var ottype = parseInt($("#ddlOTtype").val());
            var empid = $("#<%=txtEmpId.ClientID %>").val();
            var empname = $("#<%=txtEmpName.ClientID %>").val();
            var empdesgid = $("#<%=ddlEmpDesg.ClientID %>").val();
            var empdesgname = $('#<%= ddlEmpDesg.ClientID %> option:selected').text();
            var StopPayment = $('#<%=chkstoppayment.ClientID%>').is(":checked");

            var ajaxUrl = "/FameService.asmx/Get_EmpAtt_Fields";
            console.log(ajaxUrl)
            $.ajax({
                url: ajaxUrl,
                type: 'get',
                contentType: 'application/json;charset=utf-8',
                dataType: 'json',
                success: function (data) {
                    console.log(data);
                    var trHtml = "";
                    AttendanceDet.push({
                        FieldID: "empid",
                        FieldValue: empid
                    })
                    AttendanceDet.push({
                        FieldID: "empname",
                        FieldValue: empname
                    })
                    AttendanceDet.push({
                        FieldID: "empdesgname",
                        FieldValue: empdesgname
                    })
                    AttendanceDet.push({
                        FieldID: "Designation",
                        FieldValue: empdesgid
                    })
                    AttendanceDet.push({
                        FieldID: "StopPayment",
                        FieldValue: StopPayment
                    })
                    if (data.d.length > 0) {
                        for (var k = 0; k < data.d.length; k++) {
                            if (data.d[k].ColumnName != "EmpID" && data.d[k].ColumnName != "EmpName" && data.d[k].ColumnName != "Design" && data.d[k].ColumnName != "StopPayment" && data.d[k].ColumnName != "GDXID") {
                                var ColumnName = data.d[k].ColumnName.split(" ").join("");
                                var FieldID = data.d[k].FieldID;
                                var ID = "#txt" + ColumnName;
                                var ColumnValue = $(ID).val();
                                AttendanceDet.push({
                                    FieldID: FieldID,
                                    FieldValue: ColumnValue
                                })
                            }
                        }
                        AddDataToGrid(AttendanceDet, clientId, month, AttSno, empid, empdesgid, Chk);
                    }
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }
        // ------------------ ADD DATA TO GRID-----------------------------------------
        function AddDataToGrid(AttendanceDet, clientId, month, AttSno, empid, empdesgid, Chk) {
            console.log("data", AttendanceDet)
            var ajaxUrl = "/FameService.asmx/InsertEmpAtt_data";
            $.ajax({
                type: "POST",
                url: ajaxUrl,
                data: JSON.stringify({ data: AttendanceDet, ClientId: clientId, Month: month, AttSno: AttSno, EmpID: empid, DesigID: empdesgid }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (d) {
                    console.log(d);
                    //alert("Added Successfully")
                    $("#<%=trAddData.ClientID %>").each(function () {
                        $(this).find("input:text").each(function () {
                            $(this).val('');
                        });
                        $(this).find("input:checkbox").each(function () {
                            $(this).prop('checked', false);
                        });
                        $(this).find("select").each(function () {
                            $(this).val('0');
                        });
                    });
                    GetEmpAtt(clientId, month, AttSno, "0", Chk)
                    BindSummary()
                },
                error: function (err) {
                    console.log(err)
                    alert(err);
                }
            });
        }

        //-------------------- DELETE ROW---------------------------------
        function DeleteRow(ele) {
            if (confirm("Are you sure you want to remove the employee from this unit?")) {
                var _row = $(ele).parents("tr");
                var cols = _row.children("td");
                console.log(cols);
                var GDXID = $(cols[1]).text();
                var trempid = $(cols[2]).text();
                var EmpName = $(cols[3]).text();
                var trempdesg = $(cols[4]).text().split(",")[1].trim();
                var StopPayment = $(cols[5]).text();
                var trclientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
                // var trmonth = $("#ddlMonth option:selected").index();
                var trmonth = 0;
                var trChk = $("#<%=chkold.ClientID %>").is(":checked");
                if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                    trmonth = $("#<%=txtmonth.ClientID %>").val();
                                }
                                else {
                                    trmonth = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
                }

                var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();

                //var trempid = $(ele).parent().parent().attr("data-emp-id");
                //var trempdesg = $(ele).parent().parent().attr("data-emp-desg");
                var url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                var ajaxUrl = url.substring(0, url.lastIndexOf('/')) + "/FameService.asmx/DeleteAttendance";
                if (trclientId != undefined && trclientId != "0" && trclientId != "" && trmonth != undefined && trmonth != "0") {
                    var dataparam = JSON.stringify({ empId: trempid, empDesgId: trempdesg, clientId: trclientId, month: trmonth, Chk: trChk, AttSno: AttSno });
                    $.ajax({
                        type: "POST",
                        url: ajaxUrl,
                        data: dataparam,
                        async: false,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (json) {
                            if (json != "") {
                                alert(json)
                                $(ele).parent().parent().remove();
                                alert("Employee deleted for current month.");
                                BindSummary();
                                GetEmpAtt(trclientId, trmonth, AttSno, "0", trChk);

                            }
                        },
                        error: function (json) {
                            console.log(json)

                        }
                    });
                } else {
                    alert('select ClientID');
                }
            }
            GetEmpAtt(trclientId, trmonth, AttSno, "0", trChk)
        }

        function SyncEmpAtt() {

            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var month = 0;
            var Chck = $("#<%=chkold.ClientID %>").is(":checked");
            if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                month = $("#<%=txtmonth.ClientID %>").val();
            }
            else {
                month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
            }
            var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();

            var ajaxUrl = "/FameService.asmx/SyncEmpAtt";

            $.ajax({
                url: ajaxUrl,
                data: JSON.stringify({ ClientID: clientId, Month: month, AttSno: AttSno, Chk: Chck }),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (data) {
                    console.log("EmpAtt Data", data);
                }

            });

        }

        function BindSummary() {
            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var month = 0;
            var Chck = $("#<%=chkold.ClientID %>").is(":checked");
            if ($("#<%=chkold.ClientID %>").is(':checked') == true) {
                month = $("#<%=txtmonth.ClientID %>").val();
                            }
                            else {
                                month = $("#<%=ddlMonth.ClientID %>").find(":selected").index();
            }
            var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();
            var url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
            var ajaxUrl = url.substring(0, url.lastIndexOf('/')) + "/FameService.asmx/GetSummary";
            //var ajaxUrl = "/FameService.asmx/GetSummary";
            $.ajax({
                url: ajaxUrl,
                data: JSON.stringify({ ClientID: clientId, Month: month, AttSno: AttSno, Chk: Chck }),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (data) {
                    console.log("Summary Data", data);
                    $('.SrowsData').remove();
                    $("#<%=tblSummary.ClientID %>").hide();
                                    if (data.msg == "Success") {
                                        $("#<%=tblSummary.ClientID %>").show();
                            var obj = $.parseJSON(data.Obj);
                            console.log("Summary Data2", obj);
                            if (obj.Table.length > 0) {
                                var Tdata = obj.Table;
                                for (var i = 0; i < Tdata.length - 1; i++) {
                                    var strdata = "";
                                    var SRowData = "";
                                    var scls = "strData" + i;
                                    var tr = '<tr class="SrowsData" id="' + scls + '"> </tr>';
                                    $("#<%=tblSummary.ClientID %>").append(tr);
                                        for (var j = 0; j < Tdata[i].length; j++) {
                                            if ((Tdata.length - 1) - i == 1 || j == (Tdata[i].length - 1)) {
                                                SRowData = '<td colspan="1"> <b>' + Tdata[i][j] + '</b></td>';
                                            }
                                            else {
                                                SRowData = '<td colspan="1">' + Tdata[i][j] + '</td>';
                                            }
                                            RowData = '<td colspan="1">' + Tdata[i][j] + '</td>';
                                            strdata = strdata + SRowData;
                                        }
                                        var sclassID = '#strData' + i;
                                        $(sclassID).append(strdata);
                                    }
                                }
                                else {
                                    $("#<%=tblSummary.ClientID %>").hide();
                                            $('.SrowsData').remove();
                                        }
                                    }
                                }
                            })
        }

        var SaveAttendanceDet = [];
        var SaveEmpAtt = function () {
            var clientId = $("#<%=divClient.ClientID %>").attr("data-clientId");
            var month = "0";
            var Chk = $("#<%=chkold.ClientID %>").is(":checked");
            if (Chk == true) {
                var month = $("#<%=txtmonth.ClientID %>").datepicker('getDate');
                    }
                    else {
                        month = $("#<%=ddlMonth.ClientID %>").find(":selected").index().toString();
            }
            var AttSno = $("#<%=ddlAttSNo.ClientID %>").val();
            var ottype = parseInt($("#ddlOTtype").val());
            var GDXID = "";
            var empid = "";
            var empname = "";
            var empdesgid = "";
            var empdesgname = "";
            var StopPayment = null;
            var colCount = $("#<%=tblattendancegrid.ClientID%> #<%=trColumns.ClientID%> td").length;
            console.log(colCount);
            $("#<%=tblattendancegrid.ClientID%> tbody .rowsData").each(function () {
                var Data = "";
                var StopPayment;
                var FieldID = "0";
                var SaveAttendanceDet = [];
                for (var i = 1; i < colCount; i++) {
                    var FieldID = $("#<%=tblattendancegrid.ClientID%>").find('tr:eq(1)').find('td').find('.SpnFieldID').eq(i - 2).text();
                            if (i == 1) {
                                GDXID = $(this).find("td").eq(i).text();
                            }
                            else if (i == 2) {
                                empid = $(this).find("td").eq(i).text();
                                SaveAttendanceDet.push({
                                    FieldID: "empid",
                                    FieldValue: empid,
                                    EmpId: empid
                                })
                            }
                            else if (i == 3) {
                                empname = $(this).find("td").eq(i).text();
                                SaveAttendanceDet.push({
                                    FieldID: "empname",
                                    FieldValue: empname,
                                    EmpId: empid
                                })
                            }
                            else if (i == 4) {
                                Data = $(this).find("td").eq(i).text();
                                empdesgid = Data.split(",")[1].trim();
                                empdesgname = Data.split(",")[0].trim();
                                SaveAttendanceDet.push({
                                    FieldID: "empdesgname",
                                    FieldValue: empdesgname,
                                    EmpId: empid
                                })
                                SaveAttendanceDet.push({
                                    FieldID: "Designation",
                                    FieldValue: empdesgid,
                                    EmpId: empid
                                })
                            }
                            else if (i == 5) {
                                var StopPayment = false;
                                StopPayment = $(this).find("td").eq(i).find(":checkbox").prop('checked');
                                SaveAttendanceDet.push({
                                    FieldID: "StopPayment",
                                    FieldValue: StopPayment,
                                    EmpId: empid
                                })
                            }
                            else {
                                var Data = "";
                                Data = $(this).find("td").eq(i).find(":text").val();
                                SaveAttendanceDet.push({
                                    FieldID: FieldID,
                                    FieldValue: Data,
                                    EmpId: empid
                                })
                            }
                        }
                        console.log("SaveAtt", SaveAttendanceDet);
                        AddDataToGrid(SaveAttendanceDet, clientId, month, AttSno, empid, empdesgid, Chk)

                    })
            alert("Added Successfully")
            BindSummary();

            //AddDataToGrid(SaveAttendanceDet, clientId, month, AttSno, empid, empdesgid, Cxhk)
            //AddAddDataToGrid()
        }


    </script>
    <asp:ScriptManager runat="server" ID="Scriptmanager1">
    </asp:ScriptManager>
    <div id="content-holder">
        <div class="content-holder">
            <h1 class="dashboard_heading">Employee Attendance</h1>

            <div class="row">
                <asp:UpdatePanel runat="server" ID="UpdPanel1">
                    <Triggers>
                        <%--<asp:PostBackTrigger ControlID="ddlClientID" />
                        <asp:PostBackTrigger ControlID="ddlClientName" />
                        <asp:PostBackTrigger ControlID="ddlAttSNo" />
                        <asp:PostBackTrigger ControlID="ddlMonth" />--%>
                    </Triggers>
                    <ContentTemplate>
                        <div id="divClient" runat="server">
                            <asp:HiddenField ID="hdClientData" runat="server" />
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                            <table class="table">
                                <tr>
                                    <td>
                                        <label for="exampleInputEmail1">
                                            Client Id</label>
                                    </td>
                                    <td>

                                        <select id="ddlClientID" data-placeholder="select" class="ddlautocomplete chosen-select"
                                            runat="server" name="clientid" style="width: 350px;">
                                        </select>
                                        <asp:HiddenField runat="server" ID="hidClientID" />
                                    </td>
                                    <td>
                                        <label for="exampleInputEmail1">
                                            Client Name</label>
                                    </td>
                                    <td>
                                        <select id="ddlClientName" data-placeholder="select" class="ddlautocomplete chosen-select" runat="server"
                                            style="width: 350px;">
                                        </select>
                                        <asp:HiddenField runat="server" ID="hidClientName" />
                                    </td>
                                </tr>
                                <tr style="display: none">
                                    <td>
                                        <label for="exampleInputEmail1">
                                            Phone N0(s)
                                        </label>
                                    </td>
                                    <td>
                                        <input id="txtphonenumbers" type="text" class="form-control" id="dd" style="width: 350px;">
                                    </td>
                                    <td>
                                        <label for="exampleInputEmail1">
                                            Our Contact Person</label>
                                    </td>
                                    <td>
                                        <input id="txtocp" type="text" class="form-control" id="dd" style="width: 350px;">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <label for="exampleInputEmail1">
                                            Month</label>
                                    </td>
                                    <td>
                                        <select id="ddlMonth" runat="server" class="form-control"
                                            style="width: 350px;">
                                        </select>
                                        <input id="txtmonth" type="text" class="form-control txt-calender" runat="server" style="width: 350px; position: relative; bottom: 25px; visibility: hidden" />
                                        <asp:HiddenField ID="hidMonth" runat="server" />
                                    </td>
                                    <td>
                                        <label for="exampleInputEmail1">
                                            OT in terms of</label>
                                    </td>
                                    <td>
                                        <select id="ddlOTtype" class="form-control" style="width: 350px;">
                                            <option value="0">Days</option>
                                            <option value="1">Hours</option>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <label for="exampleInputEmail1">
                                            Old</label>
                                        <input type="checkbox" id="chkold" title="Old" runat="server" value="false" style="padding-bottom: 5px" onchange="chkchange();" />
                                    </td>
                                    <td style="display: none">
                                        <label for="exampleInputEmail1">
                                            SNo</label>
                                    </td>
                                    <td style="display: none">
                                        <select id="ddlAttSNo" runat="server" class="form-control" onchange="GetEmpAttendanceData();" style="width: 350px;">
                                            <option value="1">1</option>
                                            <option value="2">2</option>
                                        </select>
                                        <asp:HiddenField ID="HidAttSno" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td>

                                        <td>
                                            <li id="li1" runat="server"><a href="~/Module_Employees/ModifyAttendance.aspx" id="A1" runat="server"><span>Modify Attendance</span></a></li>
                                        </td>
                                </tr>
                            </table>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div class="rounded_corners" style="overflow: auto">
                    <table id="tblSummary" style="display: none" runat="server" class="table table-striped table-bordered table-condensed table-hover">
                        <thead>
                            <tr id="trHeadings" data-emp-id='' data-emp-desg='' data-emp-name="" class="active" runat="server"></tr>
                        </thead>
                    </table>
                </div>

                <asp:UpdatePanel runat="server" ID="UpdatePanel2">
                    <Triggers>
                    </Triggers>
                    <ContentTemplate>
                        <div id="divAttendanceGrid" class="row" runat="server">
                            <table id="tblattendancegrid" runat="server" class="table table-striped table-bordered table-condensed table-hover" style="margin-left: -140px">
                                <thead>
                                    <tr id="trAddData" data-emp-id='' data-emp-desg='' data-emp-name="" class="active" runat="server">
                                        <td>
                                            <button class="btn btn-primary" onclick="SaveTempAttendance();return false;" style="height: 60px;">
                                                <i class="glyphicon glyphicon-plus"></i>
                                            </button>
                                        </td>
                                        <td>
                                            <input id="txtoldEmpId" class="form-control" runat="server" onchange="GetAttendanceDuplicates();" placeholder="Old Emp Id" style="width: 95px;" />
                                        </td>
                                        <td>
                                            <input id="txtEmpId" class="form-control" placeholder="Employee Id" runat="server" style="width: 100px;" />
                                            <label id="lblempstatus" visible="false" runat="server" />
                                        </td>
                                        <td>
                                            <input id="txtEmpName" class="form-control" placeholder="Employee Name" runat="server" style="width: 100px;" />
                                        </td>
                                        <td>
                                            <select id="ddlEmpDesg" runat="server" class="form-control emp-ddl" style="width: 100px;">
                                            </select>
                                        </td>
                                        <td>
                                            <input type='checkbox' id='chkstoppayment' runat="server" />
                                        </td>
                                    </tr>
                                    <tr id="trColumns" class="active" runat="server">
                                    </tr>
                                </thead>
                            </table>

                        </div>

                        <button class="btn btn-success" onclick="SaveEmpAtt();return false;" style="float: right">
                            Save
                        </button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>

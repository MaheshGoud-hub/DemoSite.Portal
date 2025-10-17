<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Employees/EmployeeMaster.master" AutoEventWireup="true" CodeBehind="EnrolEmp.aspx.cs" Inherits="DemoSite.Portal.Module_Employees.EnrolEmp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">

    <link href="css/global.css" rel="stylesheet" type="text/css" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.10.2/jquery.min.js" type="text/javascript"></script>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/css/bootstrap.min.css" />
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/jquery@3.6.4/dist/jquery.slim.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/popper.js@1.16.1/dist/umd/popper.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.5.0/css/all.css" integrity="sha384-B4dIYHKNBt8Bc12p+WXckhzcICo0wtJAoU8YZTY5qE0Id1GSseTk6S+L3BlXeVIU"
        crossorigin="anonymous" />
    <script type="text/javascript" src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>

    <link rel="stylesheet" href="//code.jquery.com/ui/1.11.2/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="//code.jquery.com/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="//code.jquery.com/ui/1.11.2/jquery-ui.js"></script>

    <style type="text/css">
        .modal {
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

        .loading {
            font-family: Arial;
            font-size: 10pt;
            /* border: 5px solid #67CFF5;*/
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
            margin-top: 20px
        }

        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                margin-left: 30px;
            }
    </style>


    <style type="text/css">
        b {
            font-size: 15px;
        }

        #wizard1 {
            font-family: -apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,"Noto Sans","Liberation Sans",sans-serif,"Apple Color Emoji","Segoe UI Emoji","Segoe UI Symbol","Noto Color Emoji";
        }

        #wizHeader li .prevStep {
            background-color: #669966;
        }

            #wizHeader li .prevStep:after {
                border-left-color: #669966 !important;
            }

        #wizHeader li .currentStep {
            background-color: #C36615;
        }

            #wizHeader li .currentStep:after {
                border-left-color: #C36615 !important;
            }

        #wizHeader li .nextStep {
            background-color: #C2C2C2;
        }

            #wizHeader li .nextStep:after {
                border-left-color: #C2C2C2 !important;
            }

        #wizHeader {
            list-style: none;
            overflow: hidden;
            font: 14 "Helvetica Neue",Helvetica,Arial,sans-serif;
            margin: 0px;
            padding: 0px;
        }

            #wizHeader li {
                float: left;
            }

                #wizHeader li a {
                    color: white;
                    text-decoration: none;
                    padding: 10px 0 10px 55px;
                    background: brown; /* fallback color */
                    background: hsla(34,85%,35%,1);
                    position: relative;
                    display: block;
                    float: left;
                }

                    #wizHeader li a:after {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent; /* Go big on the size, and let overflow hide */
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid hsla(34,85%,35%,1);
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        left: 100%;
                        z-index: 2;
                    }

                    #wizHeader li a:before {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent;
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid white;
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        margin-left: 1px;
                        left: 100%;
                        z-index: 1;
                    }

                #wizHeader li:first-child a {
                    padding-left: 10px;
                }

                #wizHeader li:last-child {
                    padding-right: 50px;
                }

                #wizHeader li a:hover {
                    background: #FE9400;
                }

                    #wizHeader li a:hover:after {
                        border-left-color: #FE9400 !important;
                    }

        .content {
            min-height: 150px;
            padding-top: 25px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
            font-family: -apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,"Noto Sans","Liberation Sans",sans-serif,"Apple Color Emoji","Segoe UI Emoji","Segoe UI Symbol","Noto Color Emoji";
        }

        .card {
            box-shadow: 0 4px 8px 0 rgba(0,0,0,0.2);
            transition: 0.3s;
            border-radius: 5px;
        }

        .card-body {
            height: auto;
        }

        .form-control {
            font-family: -apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,"Noto Sans","Liberation Sans",sans-serif,"Apple Color Emoji","Segoe UI Emoji","Segoe UI Symbol","Noto Color Emoji";
        }

        #Wizard1_StartNavigationTemplateContainerID_StartNextButton {
            width: 100px;
        }

        #Wizard1_StepNavigationTemplateContainerID_StepPreviousButton {
            width: 100px;
        }

        #Wizard1_StepNavigationTemplateContainerID_StepNextButton {
            width: 100px;
            margin-left: 5px;
        }

        #Wizard1_FinishNavigationTemplateContainerID_FinishButton {
            width: 100px;
            margin-left: 5px;
        }

        #Wizard1_FinishNavigationTemplateContainerID_FinishPreviousButton {
            width: 100px;
            margin-left: 5px;
        }

        input,
        input::placeholder {
            font: 0.8rem/3 sans-serif;
        }

        .input-container {
            display: -ms-flexbox; /* IE10 */
            display: flex;
            width: 100%;
            height: 38px;
        }

        .icon {
            padding: 8px;
            background: #e9ecef;
            color: #495057;
            min-width: 50px;
            text-align: center;
            border: 1px solid #ced4da;
        }

        .input-field {
            width: 100%;
            /* padding: 10px;*/
            outline: none;
        }

            .input-field:focus {
                border: 2px solid dodgerblue;
            }

        #submenu table {
            font: 0.75em/1.5em Arial, Helvetica, sans-serif;
        }

        #mainmenu ul {
            font: 0.75em/1.5em Arial, Helvetica, sans-serif;
        }

        #toplinks {
            font: 0.75em/1.5em Arial, Helvetica, sans-serif;
        }
    </style>

    <script type="text/javascript">



        function AadhaarValidationCheck() {

            if ($("#<%=txtAadharcardNo.ClientID %>").val() != "") {

                var AadhaarNo = $("#<%=txtAadharcardNo.ClientID %>").val();
            }


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Module_Employees/EnrolEmp.aspx/AadhaarValCheck",
                data: "{AadhaarNo:'" + AadhaarNo + "'}",
                dataType: "json",
                success: function (data) {

                    var msg = data.d;
                    if (msg != "YES") {
                        document.getElementById("<%= txtAadharcardNo.ClientID %>").value = "";
                    }
                },
                error: function (data) {
                    console.log(data);

                }
            });
        }

        function displaydata() {



            if ($("#<%= rdbNew.ClientID%>").is(":checked")) {
                GetTempEmpid();

            }

            if ($("#<%= rdbOld.ClientID%>").is(":checked")) {
                GetEmpid();

            }
        }

        function GetTempEmpid() {



            debugger;
            var Url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
            var ajaxUrl = Url.substring(0, Url.lastIndexOf('/')) + "/Autocompletion.asmx/GetTempEmpIDs";


            $.ajax({
                url: ajaxUrl,
                method: 'post',
                contentType: 'application/json;charset=utf-8',
                data: "{}",
                datatype: 'json',
                success: function (data) {
                    debugger;

                    if (data.d != "") {
                        document.getElementById("<%= txtID.ClientID %>").value = data.d;
                        /*AadhaarValidationCheck();*/
                    }

                },
                error: function (err) {
                    alert(err);
                }
            });



        }

        function GetEmpid() {

            $("#<%=txtID.ClientID %>").autocomplete({
                source: function (request, response) {

                    debugger;
                    var Url = window.location.href.substring(0, window.location.href.lastIndexOf('/'));
                    var ajaxUrl = Url.substring(0, Url.lastIndexOf('/')) + "/Autocompletion.asmx/GetKYCEmps";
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

                    $("#<%=txtID.ClientID %>").attr("data-Empid", ui.item.value); OnAutoCompletetxtEmpidchange(event, ui);
                }
            });
        }

        function OnAutoCompletetxtEmpidchange(event, ui) {
            $("#<%=txtID.ClientID %>").trigger('change');

            checkdata();

        }

        function checkdata() {

            if ($("#<%= rdbOld.ClientID%>").is(":checked")) {

                $("#<%= rdbWithAadhaar.ClientID%>").prop("checked", true);
                $("#<%= txtID.ClientID%>").val("");
                document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
            }
        }

        function checkwAdata() {

            displaydata();

            if ($("#<%= rdbWithAadhaar.ClientID%>").is(":checked")) {

                document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';


            }


            if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(":checked")) {

                document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';
            }
        }

        $(function () {






            $("#<%= txtAadharcardNo.ClientID%>").change(function (e) {
                e.preventDefault();
                document.getElementById("<%= btnaadhaar.ClientID %>").click();
                return true;

            });

            $("#<%= rdbNew.ClientID%>").change(function (e) {

                e.preventDefault();
                $("#<%= txtID.ClientID%>").attr('disabled', 'disabled');
                checkwAdata();

                $("#<%= Wizard1.ClientID%>").index = 0;
            });

            $("#<%= rdbOld.ClientID%>").change(function (e) {

                e.preventDefault();
                $("#<%= txtID.ClientID%>").removeAttr('disabled');
                GetEmpid();
                checkdata();

            });

            $("#<%= rdbWithAadhaar.ClientID%>").change(function (e) {

                e.preventDefault();
                checkwAdata();


            });

            $("#<%= rdbWithoutAadhaar.ClientID%>").change(function (e) {

                e.preventDefault();
                checkwAdata();

            });

            $("#ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_Wizard1_StartNavigationTemplateContainerID_StartNextButton").click(function (e) {

                e.preventDefault();




                if ($("#<%= rdbNew.ClientID%>").is(':checked')) {

                    if ($("#<%= txtAadharcardNo.ClientID%>").val() == "") {
                        swal({
                            text: "Aadhaar Verification mandatory",
                            icon: "warning",
                        }).then(function () {
                            $("#<%= txtAadharcardNo.ClientID%>").focus();
                        });
                    }
                    else {

                        if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                            document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                            document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                            document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                            document.getElementById("<%=btnTemp.ClientID %>").click();
                            return true;
                        }

                        if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                            document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                            document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                            document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';
                        }


                    }

                }


                if ($("#<%= rdbOld.ClientID%>").is(':checked')) {

                    if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                        document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                        document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                        document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                        document.getElementById("<%=btnTemp.ClientID %>").click();
                        return true;
                    }

                    if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                        document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                        document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                        document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';
                    }

                }





            })



           <%-- $("#ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_Wizard1_StepNavigationTemplateContainerID_StepNextButton").click(function (e) {

                e.preventDefault();

                if ($("#<%= rdbOld.ClientID%>").is(':checked')) {

                    GetEmpid();
                }

                if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                    document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                    document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                    document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                    document.getElementById("<%=btnTemp.ClientID %>").click();
                    return true;
                }

                if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                    document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                    document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                    document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';

                }


            });--%>




        })


        var parameter = Sys.WebForms.PageRequestManager.getInstance();

        parameter.add_endRequest(function () {



            displaydata();


            $("#<%= rdbNew.ClientID%>").change(function (e) {

                e.preventDefault();
                $("#<%= txtID.ClientID%>").attr('disabled', 'disabled');
                GetTempEmpid();
            });

            $("#<%= rdbOld.ClientID%>").change(function (e) {

                e.preventDefault();
                $("#<%= txtID.ClientID%>").removeAttr('disabled');
                GetEmpid();
                checkdata();

            });

            $("#<%= rdbWithAadhaar.ClientID%>").change(function (e) {

                e.preventDefault();
                checkwAdata();

            });

            $("#<%= rdbWithoutAadhaar.ClientID%>").change(function (e) {

                e.preventDefault();
                checkwAdata();

            });

            $("#<%= txtAadharcardNo.ClientID%>").change(function (e) {
                e.preventDefault();
                document.getElementById("<%= btnaadhaar.ClientID %>").click();
                return true;

            });


            $("#ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_Wizard1_StartNavigationTemplateContainerID_StartNextButton").click(function (e) {

                e.preventDefault();

                if ($("#<%= rdbNew.ClientID%>").is(':checked')) {

                    if ($("#<%= txtAadharcardNo.ClientID%>").val() == "") {
                        swal({
                            text: "Aadhaar Verification mandatory",
                            icon: "warning",
                        }).then(function () {
                            $("#<%= txtAadharcardNo.ClientID%>").focus();
                        });
                    }
                    else {

                        if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                            document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                            document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                            document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                            document.getElementById("<%=btnTemp.ClientID %>").click();
                            return true;
                        }

                        if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                            document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                            document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                            document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';
                        }
                    }

                }


                if ($("#<%= rdbOld.ClientID%>").is(':checked')) {

                    if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                        document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                        document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                        document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                        document.getElementById("<%=btnTemp.ClientID %>").click();
                        return true;
                    }

                    if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                        document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                        document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                        document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';
                    }

                }

            })


          <%--  $("#ctl00_ctl00_ContentPlaceHolder1_ContentPlaceHolder3_Wizard1_StepNavigationTemplateContainerID_StepNextButton").click(function (e) {

                e.preventDefault();


                if ($("#<%= rdbOld.ClientI
        D%>").is(':checked')) {

                    GetEmpid();
                }

               

                if ($("#<%= rdbWithAadhaar.ClientID%>").is(':checked')) {
                    alert("");
                    document.getElementById("<%= Wizard1.ClientID %>").style.display = 'block';
                    document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'none';
                    document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'block';
                    document.getElementById("<%=btnTemp.ClientID %>").click();
                    return true;
                }

                if ($("#<%= rdbWithoutAadhaar.ClientID%>").is(':checked')) {
                    document.getElementById("<%= Wizard1.ClientID %>").style.display = 'none';
                    document.getElementById("<%= btnAddEmp.ClientID %>").style.display = 'block';
                    document.getElementById("<%= tblempdetails.ClientID %>").style.display = 'none';

                }


            });--%>



        });

    </script>
    <div id="content-holder">
        <div class="content-holder">
            <div class="col-md-12" style="margin-top: 8px; margin-bottom: 8px">
                <asp:ScriptManager runat="server" ID="Scriptmanager2">
                </asp:ScriptManager>

                <div class="panel panel-inverse" style="height: 1420px">
                        <div class="panel-body">


                            <asp:UpdatePanel ID="uppanel" runat="server">

                                <ContentTemplate>

                                    <div style="border: 1px solid #808080; box-shadow: rgba(0, 0, 0, 0.16) 0px 3px 6px, rgba(0, 0, 0, 0.23) 0px 3px 6px; padding: 10px">
                                        <table cellpadding="5">
                                            <tr>
                                                <td style="font-weight: bold; margin-left: 30px">KYC</td>
                                                <td style="width: 20px"></td>
                                                <td style="position: relative; top: 5px;">
                                                    <asp:RadioButton ID="rdbNew" runat="server" GroupName="KYE" Text=" New Emp KYC" Checked="true" />
                                                    <asp:RadioButton ID="rdbOld" runat="server" GroupName="KYE" Text=" Old Emp KYC" Style="margin-left: 20px" />
                                                </td>
                                                <td style="width: 20px"></td>

                                            </tr>
                                        </table>
                                    </div>

                                    <div style="box-shadow: rgba(0, 0, 0, 0.16) 0px 3px 6px, rgba(0, 0, 0, 0.23) 0px 3px 6px; padding: 20px; margin-top: 10px">

                                        <asp:Label ID="lblKYC" runat="server" Text="- KYC Verification" Style="font-weight: bold; font-size: 20px; color: #00648e; position: relative; top: 10px;"></asp:Label>
                                        <hr style="border: 1px solid #C2C2C2" />

                                        <asp:Label ID="lblv" runat="server"></asp:Label>

                                        <table cellpadding="5">
                                            <tr>
                                                <td style="font-weight: bold">Enrolment</td>
                                                <td style="width: 20px"></td>
                                                <td style="position: relative; top: 5px">
                                                    <asp:RadioButton ID="rdbWithAadhaar" runat="server" GroupName="KY" Text=" With Aadhaar" />
                                                    <asp:RadioButton ID="rdbWithoutAadhaar" runat="server" GroupName="KY" Text=" Without Aadhaar"  Style="margin-left: 23px" />
                                                </td>
                                                <td style="width: 20px"></td>
                                                <td>
                                                    <asp:Button ID="btnAddEmp" runat="server" CssClass="form-control" Text="→ Proceed to General Enrolment" Style="display: none" OnClick="btnAddEmp_Click" />
                                                </td>
                                            </tr>
                                        </table>

                                        <table id="tblempdetails" style="margin-left: 20%; display: none; margin-top: 10px" runat="server">
                                            <tr align="center">
                                                <td style="font-weight: bold">ID</td>
                                                <td style="width: 15px"></td>
                                                <td>
                                                    <asp:TextBox ID="txtID" runat="server" CssClass="form-control" Enabled="false" Width="450px" AutoPostBack="true" OnTextChanged="txtID_TextChanged"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>

                                        <asp:Wizard ID="Wizard1" runat="server" DisplaySideBar="false" Style="margin-top: 30px; font-weight: bold; font-size: 18px; display: none" OnFinishButtonClick="OnFinishButtonClick">
                                            <WizardSteps>

                                                <asp:WizardStep ID="WizardStep1" runat="server" Title="Aadhaar Verification">
                                                    <div class="content" style="font-size: 14px; padding-bottom: 30px; margin-bottom: 10px">
                                                        <div class="container" style="width: 50%">
                                                            <div class="card">
                                                                <div class="card-body">

                                                                    <div class="row">

                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10">
                                                                            <table style="float: left; margin-left: 10px">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="../assets/KYC/Aadhaar_Logo.png" width="60" height="40" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <label style="font-size: 13px; font-weight: normal">You need to enter your Aadhaar number to receive OTP for verification.</label>

                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </div>

                                                                        <div class="col-sm-3"></div>

                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10">
                                                                            <div class="card-block">
                                                                                <div style="height: 30px">
                                                                                    <h6>
                                                                                        <asp:Label runat="server" ID="lblAadharHeading" Text="← Enter Aadhaar Number" Style="float: left; font-weight: bold"></asp:Label>
                                                                                    </h6>
                                                                                </div>

                                                                                <div class="input-container">
                                                                                    <i class='fas fa-fingerprint icon' style='font-size: 1.4rem'></i>
                                                                                    <asp:TextBox runat="server" ID="txtAadharcardNo" CssClass="form-control" placeholder="12 Digit UID" MaxLength="12" Style="border-radius: 0px" AutoComplete="off"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="FtB1" runat="server" Enabled="True" TargetControlID="txtAadharcardNo"
                                                                                        ValidChars="0123456789">
                                                                                    </cc1:FilteredTextBoxExtender>
                                                                                </div>

                                                                                <div style="height: 15px">
                                                                                </div>

                                                                                <div id="DvAadhaarV" runat="server" style="text-align: center;">

                                                                                    <div class="card border-left-primary shadow h-100 py-2" id="dvAadhaarVerifiedalert" runat="server" style="border: 1px solid rgb(34, 167, 240); min-height: 60px; border-radius: 0px; margin-bottom: 15px" visible="false">
                                                                                        <div class="row">
                                                                                            <div class="col-sm-1">
                                                                                                <img src="../assets/KYC/successblue.png" alt="" width="30" height="30" style="padding: 2px; position: relative; left: 5px;" />
                                                                                            </div>
                                                                                            <div class="col-sm-10">
                                                                                                <asp:Label ID="lblAadhaarVerified" runat="server" Text="" Style="font-size: 12px; margin-left: 8px; font-weight: normal" Visible="false"></asp:Label>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>

                                                                                <div style="height: 50px">
                                                                                    <asp:Button runat="server" ID="btnSendOTP" Text="Generate OTP" CssClass="form-control" OnClick="btnSendOTP_Click" Style="background-color: #04AA6D; color: #ffffff; font-weight: bold; border-color: #04AA6D;"></asp:Button>
                                                                                </div>

                                                                                <div id="VOTPText" runat="server" style="text-align: center">

                                                                                    <div class="card border-left-primary shadow h-100 py-2" id="dvsuccessalert" runat="server" style="background-color: rgba(34, 167, 240,0.2); border: 1px solid rgb(34, 167, 240); min-height: 60px; border-radius: 0px" visible="false">
                                                                                        <div class="row">
                                                                                            <div class="col-sm-1">
                                                                                                <img src="../assets/KYC/successblue.png" alt="" width="30" height="30" style="padding: 2px; position: relative; left: 5px;" />
                                                                                            </div>
                                                                                            <div class="col-sm-10">
                                                                                                <asp:Label ID="lblOTPSuccessAlert" runat="server" Text="OTP has been sent to mobile number registered with Aadhar Card." Style="font-size: 13px; color: rgb(34, 167, 240); font-weight: bold;" Visible="false"></asp:Label>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="card border-left-danger shadow h-100 py-2" id="dvfailuealert" runat="server" style="background-color: rgba(231,74,59,0.2); border: 1px solid #e74a3b; min-height: 60px; border-radius: 0px" visible="false">
                                                                                        <div class="row">
                                                                                            <div class="col-sm-1">
                                                                                                <img src="../assets/KYC/warning.png" width="30" height="30" style="position: relative; left: 4px" />
                                                                                            </div>
                                                                                            <div class="col-sm-10">
                                                                                                <asp:Label ID="lblOTPFailureAlert" runat="server" Style="font-size: 13px; color: #e74a3b; font-weight: bold; text-align: left;" Visible="false"></asp:Label>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>

                                                                        </div>
                                                                        <div class="col-sm-1"></div>
                                                                    </div>

                                                                    <div class="row" id="POTPValidate" runat="server" visible="false">



                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10" style="margin-top: 10px">
                                                                            <div class="card-block">
                                                                                <div style="height: 30px">
                                                                                    <h6>
                                                                                        <asp:Label runat="server" ID="lblEnterOTP" Text="← Validate OTP" Style="float: left; font-weight: bold"></asp:Label>
                                                                                    </h6>
                                                                                </div>
                                                                                <div style="height: 50px">
                                                                                    <asp:TextBox runat="server" ID="txtOTP" CssClass="form-control" placeholder="******" AutoComplete="off"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="FtB2" runat="server" Enabled="True" TargetControlID="txtOTP"
                                                                                        ValidChars="*0123456789">
                                                                                    </cc1:FilteredTextBoxExtender>

                                                                                </div>

                                                                                <div style="height: 50px">
                                                                                    <asp:Button runat="server" ID="btnValidateOTP" Text="Validate Aadhaar" CssClass="form-control" OnClick="btnValidateOTP_Click" Style="background-color: #04AA6D; font-weight: bold; color: #ffffff; border-color: #04AA6D;"></asp:Button>
                                                                                </div>

                                                                                <div id="VAadharText" runat="server" style="height: 30px; text-align: center">


                                                                                    <div class="card border-left-danger shadow h-100 py-2" id="dvvfailure" runat="server" style="background-color: rgba(231,74,59,0.2); border: 1px solid #e74a3b; min-height: 60px; border-radius: 0px" visible="false">
                                                                                        <div class="row">
                                                                                            <div class="col-sm-1">
                                                                                                <img src="../assets/KYC/warning.png" alt="" width="30" height="30" style="position: relative; left: 4px" />
                                                                                            </div>
                                                                                            <div class="col-sm-10">
                                                                                                <asp:Label ID="lblAadharFailureAlert" runat="server" Text="Invalid OTP." Style="font-size: 13px; color: #e74a3b; font-weight: bold; text-align: left;" Visible="false"></asp:Label>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>


                                                                                </div>


                                                                            </div>
                                                                        </div>
                                                                        <div class="col-sm-1"></div>

                                                                        <div class="row" style="height: 60px"></div>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div style="height: 20px"></div>
                                                        <div class="container" style="width: 80%" id="dvAadharDetails" runat="server" visible="false">
                                                            <div class="card">
                                                                <div class="card-body">

                                                                    <div class="row">

                                                                        <div class="col-sm-2"></div>

                                                                        <div class="col-sm-8">
                                                                            <table style="margin: 0px auto">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="../assets/KYC/Aadhaar_Logo.png" width="60" alt="" height="40" />
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </div>


                                                                    </div>

                                                                    <div class="row">

                                                                        <div class="col-sm-4">
                                                                        </div>
                                                                        <div class="col-sm-8">
                                                                            <table style="font-size: 12px; margin-top: 5px">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lbldetails1" runat="server" Text="User Details From Aadhaar Card" Style="font-weight: bold; float: left"></asp:Label>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lbldetails2" runat="server" Text="Below Aadhaar Details are fetched from UIDAI:" Style="font-weight: normal; float: left"></asp:Label><br />
                                                                                        <asp:Label ID="lbldetails3" runat="server" Text="(Unique Indentification Authority of India)" Style="font-weight: normal; float: left"></asp:Label>

                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </div>
                                                                    </div>

                                                                    <div class="row" style="height: 20px"></div>

                                                                    <div class="row">

                                                                        <div class="col-sm-4">
                                                                            <img src="../assets/KYC/checkVerified.gif" alt="" width="80" height="80" runat="server" id="img2" />
                                                                            &nbsp;</img>&nbsp;</img>&nbsp;</img>&nbsp;</img>&nbsp;</img>&nbsp;</img><table style="font-size: 12px; margin-top: 5px; margin-left: 25px">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblaadhaarauth1" runat="server" Text="Aadhaar Authentication" Style="font-size: 12px;"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblaadhaarauth2" runat="server" Text="Successful" Style="color: forestgreen; font-size: 16px;"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </div>
                                                                        <div class="col-sm-8">

                                                                                <table style="font-size: 12px;">

                                                                                     <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblFameNameH" runat="server" Text="Name As Per FaME" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                    </td>

                                                                                    <td>
                                                                                            <asp:Label ID="lblFnameH" runat="server" Text="Full Name" Style="float: left"></asp:Label>


                                                                                    </td>

                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                        <asp:Label ID="lblFameNameV" runat="server" Style="float: left; font-weight: normal" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="lblFnameV" runat="server" Style="float: left; font-weight: normal"></asp:Label>
                                                                                        </td>

                                                                                    </tr>


                                                                                    <tr style="height: 25px">
                                                                                        <td style="width: 130px">
                                                                                            <asp:Label ID="lblfameAadharno" runat="server" Text="Aadhaar Number" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td style="width: 130px">
                                                                                            <asp:Label ID="lblAadharNoH" runat="server" Text="Aadhaar Number" Style="float: left"></asp:Label>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td style="width: 130px">
                                                                                            <asp:Label ID="lblfameaadharnoN" runat="server" Style="float: left; font-weight: normal" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>

                                                                                            <asp:Label ID="lblAadharNoV" runat="server" Style="float: left; font-weight: normal"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblfameDodH" runat="server" Text=" Date of Birth" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblDOBH" runat="server" Text="Date of Birth" Style="float: left"></asp:Label>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblDOBFV" runat="server" Style="float: left; font-weight: normal" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="lblDOBV" runat="server" Style="float: left; font-weight: normal"></asp:Label>
                                                                                        </td>
                                                                                    </tr>

                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblGenderFH" runat="server" Text="Gender" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblGenderH" runat="server" Text="Gender" Style="float: left"></asp:Label>

                                                                                        </td>
                                                                                    </tr>

                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblGenderFV" runat="server" Style="float: left; font-weight: normal" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="lblGenderV" runat="server" Style="float: left; font-weight: normal"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>

                                                                                            <asp:Label ID="lblAddressFH" runat="server" Text="Address" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblAddressH" runat="server" Text="Address" Style="float: left"></asp:Label>


                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblAddressFV" runat="server" Style="float: left; font-weight: normal; text-align: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="lblAddressV" runat="server" Style="float: left; font-weight: normal; text-align: left"></asp:Label>
                                                                                        </td>
                                                                                    </tr>

                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblCareofFH" runat="server" Text="C/O" Style="float: left" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblcareofH" runat="server" Text="C/O" Style="float: left"></asp:Label>


                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr style="height: 25px">
                                                                                        <td>
                                                                                            <asp:Label ID="lblcareofFV" runat="server" Style="float: left; font-weight: normal" Visible="false" ForeColor="Red"></asp:Label>

                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="lblcareofV" runat="server" Style="float: left; font-weight: normal"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>

                                                                                        </td>
                                                                                        <td>

                                                                                        </td>
                                                                                    </tr>

                                                                                </table>
                                                                                <table style="font-size: 12px;">
                                                                                    <tr>
                                                                                        <td style="width: 130px; text-align: left">Photo</td>

                                                                                        <td>
                                                                                            <asp:Image ID="imgphoto" runat="server" Style="float: left" Width="100" Height="100"></asp:Image>

                                                                                        </td>

                                                                                    </tr>
                                                                                  
                                                                                </table>
                                                                            

                                                                            
                                                                        </div>


                                                                    </div>

                                                                </div>
                                                            </div>
                                                        </div>

                                                        <%--<div style="height: 50px; padding: 20px;">

                                                            <asp:Button ID="BtnPdfAadhar" runat="server" Text="Download Aadhaar" CssClass="form-control" Width="160" OnClick="BtnPdfAadhar_Click" Visible="false" Style="background-color: #c82333; font-weight: bold; color: #ffffff; border-color: #bd2130;"></asp:Button>
                                                        </div>--%>

                                                    </div>





                                                </asp:WizardStep>

                                                <%--                                            <asp:WizardStep ID="WizardStep2" runat="server" Title="PAN Verification">
                                                <div class="content">
                                                    <div class="container" style="width: 50%">
                                                        <div class="card">
                                                            <div class="card-body">

                                                                <div class="row">

                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">
                                                                        <table style="margin: 0px auto">
                                                                            <tr>
                                                                                <td>
                                                                                    <img src="../assets/KYC/PANNew.png" width="130" height="80" />
                                                                                </td>
                                                                            </tr>
                                                                            <tr style="height: 5px">
                                                                            </tr>

                                                                            <tr>
                                                                                <td>
                                                                                    <label style="font-size: 13px; font-weight: normal; position: relative; top: -10px;">You need to enter your PAN Card number and then click on Verify PAN Button</label>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </div>

                                                                    <div class="col-sm-1"></div>

                                                                </div>

                                                                <div class="row">
                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">
                                                                        <div class="card-block">

                                                                            <div style="height: 30px">
                                                                                <h6>
                                                                                    <asp:Label runat="server" ID="lblPANText" Text="← Enter PAN Card Number" Style="float: left; font-weight: bold"></asp:Label>
                                                                                </h6>
                                                                            </div>

                                                                            <div class="input-container">
                                                                                <i class="fa fa-address-card icon" style="font-size: 0.4em"></i>
                                                                                <asp:TextBox runat="server" ID="txtPAN" class="form-control" Style="text-transform: uppercase; border-radius: 0px" AutoPostBack="true" OnTextChanged="txtPAN_TextChanged"></asp:TextBox>
                                                                            </div>

                                                                        </div>
                                                                    </div>

                                                                </div>

                                                                <div class="row" style="height: 5px">
                                                                </div>



                                                                <div class="row">


                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">
                                                                        <div id="DvPANV" runat="server" style="text-align: center;">

                                                                            <div class="card border-left-primary shadow h-100 py-2" id="dvPANVerifiedalert" runat="server" style="border: 1px solid rgb(34, 167, 240); min-height: 60px; line-height: 0.2; border-radius: 0px; padding: 3px" visible="false">
                                                                                <div class="row">
                                                                                    <div class="col-sm-1">
                                                                                        <img src="../assets/KYC/successblue.png" width="30" height="30" style="padding: 2px; position: relative; left: 5px" />
                                                                                    </div>
                                                                                    <div class="col-sm-10">
                                                                                        <asp:Label ID="lblPANVerified" runat="server" Text="" Style="font-size: 12px; font-weight: normal; position: relative; top: -8px;" Visible="false"></asp:Label>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        </div>

                                                                        <div>
                                                                            <asp:Button runat="server" ID="btnVerifyPAN" Text="Verify PAN" OnClick="btnVerifyPAN_Click" CssClass="form-control" Style="background-color: #04AA6D; color: #ffffff; font-weight: bold; border-color: #04AA6D;"></asp:Button>
                                                                        </div>

                                                                        <div id="dvPAN" runat="server" style="text-align: center" visible="false">

                                                                            <div class="card border-left-danger shadow h-100 py-2" id="Div3" runat="server" style="background-color: rgba(231,74,59,0.2); border: 1px solid #e74a3b; border-radius: 0px;">
                                                                                <div class="row">

                                                                                    <div class="col-sm-1">
                                                                                        <img src="../assets/KYC/warning.png" width="30" height="30" style="position: relative; left: 8px; top: -12px;" />
                                                                                    </div>
                                                                                    <div class="col-sm-10" style="line-height: 0.2">
                                                                                        <asp:Label ID="lblPanWarning" runat="server" Style="font-size: 13px; position: relative; top: 8px; color: #e74a3b; font-weight: bold; text-align: left;" Visible="false"></asp:Label>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        </div>


                                                                    </div>

                                                                </div>

                                                                <div class="row" style="margin-bottom: 20px">
                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">

                                                                        <img src="../assets/KYC/checkVerified.gif" width="80" height="80" runat="server" id="imgsuccess" visible="false" />

                                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<table style="font-size: 12px; margin: 0px auto;" id="tbpan1" runat="server" visible="false">
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="lblPANAuthentication" runat="server" Text="PAN Verified Successfully" Style="font-size: 14px; text-align: center"></asp:Label>
                                                                                </td>
                                                                            </tr>

                                                                        </table>

                                                                        <table cellpadding="10" cellspacing="10" style="font-size: 13px; margin: 0px auto; position: relative; top: 20px" id="tbpan2" runat="server" visible="false" class="table table-striped table-bordered table-condensed table-hover">
                                                                            <tr style="height: 25px">
                                                                                <td>
                                                                                    <asp:Label ID="lblPANT" runat="server" Text="PAN" Style="float: left"></asp:Label>
                                                                                </td>

                                                                                <td>
                                                                                    <asp:Label ID="lblPANV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                </td>

                                                                            </tr>
                                                                            <tr style="height: 25px">
                                                                                <td>
                                                                                    <asp:Label ID="lblPANFnameT" runat="server" Text="Name" Style="float: left"></asp:Label>
                                                                                </td>

                                                                                <td>
                                                                                    <asp:Label ID="lblPANFnameV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                </td>

                                                                            </tr>

                                                                        </table>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row" style="height: 20px"></div>
                                                    </div>
                                                </div>
                                            </asp:WizardStep>--%>

                                                <asp:WizardStep ID="WizardStep3" runat="server" Title="Bank Verification">
                                                    <div class="content">
                                                        <div class="container" style="width: 50%">
                                                            <div class="card">
                                                                <div class="card-body">

                                                                    <div class="row">

                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10">
                                                                            <table style="margin: 0px auto">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="../assets/KYC/Bank.png" alt="" width="50" height="40" />
                                                                                    </td>
                                                                                </tr>

                                                                                <tr>
                                                                                    <td>
                                                                                        <label style="font-size: 13px; font-weight: normal; position: relative; top: 10px;">You need to enter your Bank account number and IFSC code click on Verify Bank Details Button</label>

                                                                                    </td>
                                                                                </tr>

                                                                            </table>
                                                                        </div>

                                                                        <div class="col-sm-1"></div>

                                                                    </div>

                                                                    <div class="row" style="position: relative; top: -3px">
                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10">
                                                                            <div class="card-block">

                                                                                <div style="height: 30px">
                                                                                    <h6>
                                                                                        <asp:Label runat="server" ID="lblBankacT" Text="← Enter your Bank Account Number" Style="float: left; font-weight: bold"></asp:Label>
                                                                                    </h6>
                                                                                </div>

                                                                                <div class="input-container">
                                                                                    <i class="fa fa-credit-card icon" style="font-size: 0.4em"></i>
                                                                                    <asp:TextBox runat="server" ID="txtBankacV" class="form-control" Style="border-radius: 0px" AutoPostBack="true" OnTextChanged="txtBankacV_TextChanged"></asp:TextBox>
                                                                                </div>

                                                                            </div>
                                                                        </div>

                                                                    </div>

                                                                    <div class="row" style="height: 20px">
                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-11">


                                                                            <div style="height: 30px">
                                                                                <h6>
                                                                                    <asp:Label runat="server" ID="lblIFSCT" Text="← Provide IFSC code of the Bank Branch" Style="float: left; font-weight: bold"> </asp:Label>
                                                                                </h6>
                                                                            </div>

                                                                            <div class="input-container">
                                                                                <i class="fa fa-bank icon" style="font-size: 0.5em"></i>
                                                                                <asp:TextBox runat="server" ID="txtIFSCV" class="form-control" Style="text-transform: uppercase; border-radius: 0px; width: 245px;"></asp:TextBox>

                                                                            </div>

                                                                            <div id="DvBankV" runat="server" style="text-align: center;">

                                                                                <div class="card border-left-primary shadow h-100 py-2" id="dvBankVerifiedalert" runat="server" style="border: 1px solid rgb(34, 167, 240); margin-top: 10px; min-height: 60px; line-height: 0.2; border-radius: 0px" visible="false">
                                                                                    <div class="row">
                                                                                        <div class="col-sm-1">
                                                                                            <img src="../assets/KYC/successblue.png" alt="" width="30" height="30" style="padding: 2px; position: relative; left: 2px;" />
                                                                                        </div>
                                                                                        <div class="col-sm-10">
                                                                                            <asp:Label ID="lblBankVerified" runat="server" Text="" Style="font-size: 12px; font-weight: normal; position: relative; top: -8px;" Visible="false"></asp:Label>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>

                                                                            <div style="height: 80px; padding: 20px;">

                                                                                <asp:Button runat="server" ID="btnVerifyBankDetails" Text="Verify Bank Details" OnClick="btnVerifyBankDetails_Click" CssClass="form-control" Style="background-color: #04AA6D; color: #ffffff; font-weight: bold; border-color: #04AA6D;"></asp:Button>
                                                                            </div>


                                                                            <div id="dvBankDetails" runat="server" style="text-align: center" visible="false">

                                                                                <div class="card border-left-danger shadow h-100 py-2" id="Div4" runat="server" style="background-color: rgba(231,74,59,0.2); border: 1px solid #e74a3b; border-radius: 0px; min-height: 60px">
                                                                                    <div class="row">

                                                                                        <div class="col-sm-1">
                                                                                            <img src="../assets/KYC/warning.png" alt="" width="30" height="30" style="position: relative; left: 8px; top: -12px;" />
                                                                                        </div>
                                                                                        <div class="col-sm-10">
                                                                                            <asp:Label ID="lblBankWarning" runat="server" Style="font-size: 13px; position: relative; left: 4px; color: #e74a3b; font-weight: bold; text-align: left;" Visible="false"></asp:Label>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>

                                                                        </div>
                                                                    </div>



                                                                    <div class="row" style="margin-bottom: 20px">
                                                                        <div class="col-sm-1"></div>
                                                                        <div class="col-sm-10">

                                                                            <img src="../assets/KYC/checkVerified.gif" alt="" width="80" height="80" runat="server" id="img1" visible="false" />

                                                                            <table style="font-size: 12px; margin: 0px auto;" id="tbbank1" runat="server" visible="false">

                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankAuthentication" runat="server" Text="Bank Account Details Verified Successfully" Style="font-size: 14px; text-align: center"></asp:Label>
                                                                                    </td>
                                                                                </tr>

                                                                            </table>

                                                                            <table cellpadding="10" cellspacing="10" style="font-size: 13px; margin: 0px auto; position: relative; top: 20px" id="tbbank2" runat="server" visible="false" class="table table-striped table-bordered table-condensed table-hover">
                                                                                <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankH" runat="server" Text="Name" Style="float: left"></asp:Label>
                                                                                    </td>

                                                                                    <td>
                                                                                        <asp:Label ID="lblBankV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankNameH" runat="server" Text="Bank Name" Style="float: left; width: 90px;"></asp:Label>
                                                                                    </td>

                                                                                    <td>
                                                                                        <asp:Label ID="lblBankNameV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankBranchH" runat="server" Text="Branch" Style="float: left"></asp:Label>
                                                                                    </td>

                                                                                    <td>
                                                                                        <asp:Label ID="lblBankBranchV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankCityH" runat="server" Text="City" Style="float: left"></asp:Label>
                                                                                    </td>

                                                                                    <td>
                                                                                        <asp:Label ID="lblBankCityV" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                    </td>

                                                                                </tr>
                                                                                <tr style="height: 25px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankAddressH" runat="server" Text="Address" Style="float: left"></asp:Label>
                                                                                    </td>

                                                                                    <td>
                                                                                        <asp:Label ID="lblBankAddressV" runat="server" Text="" Style="float: left; font-weight: normal; text-align: justify;"></asp:Label>
                                                                                    </td>

                                                                                </tr>

                                                                            </table>
                                                                        </div>

                                                                    </div>


                                                                </div>
                                                            </div>

                                                            <div class="row" style="height: 20px">
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:WizardStep>

                                                <%--                                            <asp:WizardStep ID="WizardStep4" runat="server" Title="UAN Verification">
                                                <div class="content" style="font-size: 14px; padding-bottom: 30px; margin-bottom: 10px">
                                                    <div class="container" style="width: 50%">
                                                        <div class="card">
                                                            <div class="card-body">

                                                                <div class="row" style="margin-top: 10px">
                                                                    <div class="col-sm-1">
                                                                    </div>
                                                                    <div class="col-sm-10">
                                                                        <table style="margin: 0px auto">
                                                                            <tr>
                                                                                <td>
                                                                                    <img src="../assets/KYC/AadhaarToUAN.png" width="200" height="60" />
                                                                                </td>

                                                                            </tr>
                                                                        </table>
                                                                        <table style="margin: 0px auto; position: relative; top: 10px">
                                                                            <tr style="height: 5px">
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <label style="font-size: 13px; font-weight: normal">You need to enter your Aadhaar number to get UAN details.</label>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </div>

                                                                    <div class="col-sm-3"></div>

                                                                </div>

                                                                <div style="margin-top: 10px"></div>

                                                                <div class="row">
                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">
                                                                        <div class="card-block">
                                                                            <div style="height: 30px">
                                                                                <h6>
                                                                                    <asp:Label runat="server" ID="lblAadhaartoUAN" Text="← Enter Aadhaar Number" Style="float: left; font-weight: bold"></asp:Label>
                                                                                </h6>
                                                                            </div>

                                                                            <div class="input-container">
                                                                                <i class='fas fa-fingerprint icon' style='font-size: 1.4rem'></i>
                                                                                <asp:TextBox runat="server" ID="txtAadhaartoUAN" CssClass="form-control" MaxLength="12" Style="border-radius: 0px" AutoPostBack="true" OnTextChanged="txtAadhaartoUAN_TextChanged"></asp:TextBox>
                                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txtAadharcardNo"
                                                                                    ValidChars="0123456789"></cc1:FilteredTextBoxExtender>
                                                                            </div>

                                                                            <div style="height: 15px">
                                                                            </div>

                                                                            <div id="DvUANV" runat="server" style="text-align: center;">

                                                                            <div class="card border-left-primary shadow h-100 py-2" id="dvUANVerifiedalert" runat="server" style="border: 1px solid rgb(34, 167, 240); margin-top: 10px; min-height: 60px; line-height: 0.2; border-radius: 0px" visible="false">
                                                                                <div class="row">
                                                                                    <div class="col-sm-1">
                                                                                        <img src="../assets/KYC/successblue.png" width="30" height="30" style="padding: 2px; position: relative; left: 2px;" />
                                                                                    </div>
                                                                                    <div class="col-sm-10">
                                                                                        <asp:Label ID="lblUANVerified" runat="server" Text="" Style="font-size: 12px; font-weight: normal; position: relative; top: -8px;" Visible="false"></asp:Label>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        </div>

                                                                            <div style="height: 50px">
                                                                                <asp:Button runat="server" ID="btnGetUAN" Text="Get UAN Details" CssClass="form-control" OnClick="btnGetUAN_Click" Style="background-color: #04AA6D; color: #ffffff; font-weight: bold; border-color: #04AA6D;"></asp:Button>
                                                                            </div>

                                                                            <div id="dvfailureAadhaartoUAN" runat="server" style="text-align: center" visible="false">

                                                                                <div class="card border-left-danger shadow h-100 py-2" id="Div2" runat="server" style="background-color: rgba(231,74,59,0.2); border: 1px solid #e74a3b; border-radius: 0px;">
                                                                                    <div class="row">

                                                                                        <div class="col-sm-1">
                                                                                            <img src="../assets/KYC/warning.png" width="30" height="30" style="position: relative; left: 8px; top: -12px;" />
                                                                                        </div>
                                                                                        <div class="col-sm-10" style="line-height: 0.2">
                                                                                            <asp:Label ID="lblAadhaartoUANWarning" runat="server" Style="font-size: 13px; position: relative; top: 8px; color: #e74a3b; font-weight: bold; text-align: left;" Visible="false"></asp:Label>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>

                                                                        </div>

                                                                    </div>
                                                                    <div class="col-sm-1"></div>
                                                                </div>

                                                                <div class="row" style="margin-bottom: 20px">
                                                                    <div class="col-sm-1"></div>
                                                                    <div class="col-sm-10">

                                                                        <img src="../assets/KYC/checkVerified.gif" width="80" height="80" runat="server" id="imgAadhaartoUANsuccess" visible="false" />

                                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<table style="font-size: 12px; margin: 0px auto;" id="tbUAN1" runat="server" visible="false">
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="lblAadhaartoUANAuthentication" runat="server" Text="UAN Available." Style="font-size: 14px; text-align: center"></asp:Label>
                                                                                </td>
                                                                            </tr>

                                                                        </table>

                                                                        <table cellpadding="10" cellspacing="10" style="font-size: 13px; margin: 0px auto; position: relative; top: 20px" id="tbUAN2" runat="server" visible="false" class="table table-striped table-bordered table-condensed table-hover">
                                                                            <tr style="height: 25px">
                                                                                <td>
                                                                                    <asp:Label ID="lblUANText" runat="server" Text="UAN" Style="float: left"></asp:Label>
                                                                                </td>

                                                                                <td>
                                                                                    <asp:Label ID="lblUANNo" runat="server" Text="" Style="float: left; font-weight: normal"></asp:Label>
                                                                                </td>
                                                                            </tr>

                                                                        </table>
                                                                    </div>

                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:WizardStep>--%>
                                            </WizardSteps>
                                            <HeaderTemplate>
                                                <ul id="wizHeader">
                                                    <asp:Repeater ID="SideBarList" runat="server">
                                                        <ItemTemplate>
                                                            <li>
                                                                <a style="width: 400px" class="<%# GetClassForWizardStep(Container.DataItem) %>" title="<%#Eval("Name")%>">
                                                                    <%# Eval("Name")%></a>

                                                            </li>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </ul>
                                            </HeaderTemplate>
                                        </asp:Wizard>

                                    </div>

                                    <asp:Button ID="btnTemp" runat="server" OnClick="btnTemp_Click" Style="display: none" />
                                    <asp:Button ID="btnTemp1" runat="server" OnClick="btnTemp1_Click" Style="display: none" />
                                    <asp:Button ID="btnaadhaar" runat="server" OnClick="btnaadhaar_Click" Style="display: none" />



                                </ContentTemplate>
                                <%--<Triggers>
                                     
                                 <asp:PostBackTrigger ControlID="BtnPdfAadhar"></asp:PostBackTrigger>
                                </Triggers>--%>
                            </asp:UpdatePanel>


                            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                <ProgressTemplate>
                                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; z-index: 9999999; background-color: #000000; opacity: 0.7;">
                                        <span style="border-width: 0px; position: fixed; padding: 20px; background-color: #FFFFFF; font-size: 30px; left: 45%; top: 45%;">
                                            <img alt="" src="../assets/loader.gif" />
                                        </span>
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>
            </div>
        </div>
    </div>

    <div class="loading" align="center">
       
    </div>
</asp:Content>


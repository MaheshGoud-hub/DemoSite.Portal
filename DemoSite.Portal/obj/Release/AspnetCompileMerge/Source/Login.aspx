<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DemoSite.Portal.Login" %>

<html lang="en-us" class="no-js">
<meta http-equiv="Content-Type" content="text/html;charset=UTF-8" />
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <title>FAME SOFTWARE</title>
    <meta name="description" content="" />
    <link href="images/interface/iOS_icon.png" rel="apple-touch-icon" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Open+Sans:400,700" />
    <link href="https://fonts.googleapis.com/css?family=Lato:300,400,400i,700,700i" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css?family=Inconsolata" rel="stylesheet" />
    <link href="login/login-style.css" rel="stylesheet" type="text/css" />
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.5/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://code.jquery.com/ui/1.11.4/themes/ui-lightness/jquery-ui.css" rel="stylesheet" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.0.2/jquery.min.js"></script>
    <script src="https://code.jquery.com/ui/1.11.4/jquery-ui.min.js"></script>
    <!-- Latest compiled JavaScript -->
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.5/js/bootstrap.min.js"></script>
    <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />



    <style type="text/css">
        .ui-dialog .ui-dialog-title {
            float: left;
            margin: 0.1em 16px 0.1em 0;
            background-color: #ffdad9;
            font-size: 14px;
            color: #FF2E2E;
            padding: 10px;
        }



        .ui-dialog .ui-dialog-buttonpane {
            background-color: white;
        }

        .ui-widget-header {
            background: none;
            border: 1px solid #FF2E2E;
            background-color: white;
        }

        .ui-dialog .ui-dialog-titlebar {
            padding: 0.4em 1em;
            position: relative;
            background-color: #ffdad9;
        }

        .ui-dialog .ui-dialog-titlebar-close span {
            display: block;
            margin: 1px;
            color: #FF2E2E;
        }

        .ui-widget-overlay {
            opacity: .4;
            background: black;
            filter: Alpha(Opacity=50);
        }

        .ui-dialog {
            background-color: white;
        }

            .ui-dialog .ui-dialog-buttonpane button {
                margin: 0.5em 0.4em 0.5em 0;
                cursor: pointer;
                color: #fff;
                background-color: #007bff;
                border-color: #007bff;
                border: 1px solid transparent;
                padding: 0.375rem 0.75rem;
                font-size: 1.7rem;
                line-height: 1.5;
                border-radius: 0.25rem;
                transition: color .15s ease-in-out,background-color .15s ease-in-out,border-color .15s ease-in-out,box-shadow .15s ease-in-out;
                font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol";
            }

            .ui-dialog .ui-dialog-title .ui-icon {
                float: left;
                margin-right: 4px;
            }

        .ui-dialog-titlebar-close {
            background: url("http://code.jquery.com/ui/1.10.3/themes/smoothness/images/ui-icons_888888_256x240.png") repeat scroll -93px -128px rgba(0, 0, 0, 0);
            border: medium none;
        }

            .ui-dialog-titlebar-close:hover {
                background: url("http://code.jquery.com/ui/1.10.3/themes/smoothness/images/ui-icons_222222_256x240.png") repeat scroll -93px -128px rgba(0, 0, 0, 0);
            }

        .buttons {
            border-radius: 4px;
            background-color: #f4511e;
            border: none;
            color: #FFFFFF;
            text-align: center;
            font-size: 28px;
            padding: 20px;
            width: 200px;
            transition: all 0.5s;
            cursor: pointer;
            margin: 5px;
        }

            .buttons span {
                cursor: pointer;
                display: inline-block;
                position: relative;
                transition: 0.5s;
            }

                .buttons span:after {
                    content: '\00bb';
                    position: absolute;
                    opacity: 0;
                    top: 0;
                    right: -20px;
                    transition: 0.5s;
                }

            .buttons:hover {
                background-color: black;
                color: black;
            }

                .buttons:hover span {
                    padding-right: 25px;
                }

                    .buttons:hover span:after {
                        opacity: 1;
                        right: 0;
                    }
    </style>
</head>
<body runat="server">

    <div id="container">
        <form id="Login1" runat="server">
            <div class="login">LOGIN</div>
            <div class="username-text">
                <asp:Label runat="server" ID="lblUserName" Text="User Name"></asp:Label>
            </div>
            <div class="password-text">
                <asp:Label runat="server" ID="lblPassword" Text="Password"></asp:Label>
            </div>
            <div class="username-field">
                <asp:TextBox runat="server" ID="txtUserName" autocomplete="off"></asp:TextBox><br />
                <br />
                <asp:RequiredFieldValidator runat="server" ID="RFVUserName" Visible="true"
                    ControlToValidate="txtUserName" ErrorMessage="UserName Can't be Empty" Display="Dynamic"
                    SetFocusOnError="True"></asp:RequiredFieldValidator>
            </div>
            <div class="password-field">
                <asp:TextBox runat="server" ID="txtPassword" TextMode="Password"></asp:TextBox><br />
                <br />
                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Visible="true"
                    ControlToValidate="txtPassword" ErrorMessage="Password Can't be Empty" Display="Dynamic"
                    SetFocusOnError="True"></asp:RequiredFieldValidator>
            </div>

            <div style="float: right">
                <asp:Button runat="server" ID="btn_Submit" class="button save" Text="Go"
                    Style="cursor: pointer" />
            </div>
            <div>
                <asp:Button ID="ButtonYes" Text="" OnClick="ButtonYes_Click" runat="server" />
                <asp:Button ID="ButtonNo" Text="" OnClick="ButtonNo_Click" runat="server" />
            </div>

            <%-- jus a min --%>

            <script type="text/javascript">


                function show() {
                    if (confirm("Do You Want To Logout all other session And Continue..?")) {
                        $("#<%=ButtonYes.ClientID %>").click();

                    }
                    else {

                        $("#<%=ButtonNo.ClientID %>").click();
                    }
                }

                function Popupalert() {
                    alert("Invalid UserName/Password");
                }

                //Password expiration code done by swathi 15-7-2022


                $(function () {
                    $.widget('ui.dialog', $.extend({}, $.ui.dialog.prototype, {
                        _title: function (title) {
                            var $title = this.options.title || '&nbsp;'
                            if (('titleIsHtml' in this.options) && this.options.titleIsHtml == true)
                                title.html($title);
                            else title.text($title);
                        }
                    }));
                })



                $(document).on("click", "[id*=btn_Submit]", function (e) {

                    e.preventDefault();

                    var uname = "";

                    if ($("#<%=txtUserName.ClientID %>").val() != "") {

                        uname = $("#<%=txtUserName.ClientID %>").val();
                    }





                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "/Autocompletion.asmx/CheckPasswordUpdatedDays",
                        data: "{uname:'" + uname + "'}",
                        dataType: "json",
                        success: function (data) {

                            var totdays = 0;
                            totdays = data.d[0].Dayscount;

                            var ChkPassword = data.d[0].Password;



                            if (ChkPassword != document.getElementById("<%=txtPassword.ClientID %>").value) {

                                swal({
                                    text: "Password entered is wrong",
                                    icon: "warning",
                                });
                                document.getElementById("<%=txtPassword.ClientID %>").focus();

                            }
                            else {
                                document.getElementById("<%=txtuname.ClientID %>").value = document.getElementById("<%=txtUserName.ClientID %>").value;


                                if (totdays > 60) {


                                    $("#dialog").dialog({
                                        title: "<i class='fa fa-warning' style='font - size: 15px; color: red; padding-right:10px'></i>Your password is expired. Please change your password in order to log in",
                                        width: 700,
                                        titleIsHtml: true,
                                        show: {
                                            effect: "drop",
                                            direction: "up",
                                            duration: 300
                                        },
                                        hide: {
                                            effect: "drop",
                                            direction: "up",
                                            duration: 700
                                        },

                                        buttons: {
                                            "Submit": function () {

                                                var OldPassword = document.getElementById("<%=txtOldPassword.ClientID %>").value;
                                                var NewPassword = document.getElementById("<%=txtNewPassword.ClientID %>").value;
                                                var ConfirmPassword = document.getElementById("<%=txtConfirmPassword.ClientID %>").value;

                                                var regexpn = /^(?=.*[~`!@#$%^&*()--+={}\[\]|\\:;"'<>,.?/_₹]).*$/;

                                                if (OldPassword == '') {
                                                    swal({
                                                        text: "Please fill Old Password",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtOldPassword.ClientID %>").focus();
                                                }
                                                else if (OldPassword != document.getElementById("<%=txtPassword.ClientID %>").value) {
                                                    swal({
                                                        text: "Old Password entered is not correct",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtOldPassword.ClientID %>").focus();
                                                }
                                                else if (NewPassword == '') {
                                                    swal({
                                                        text: "Please fill New Password",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtNewPassword.ClientID %>").focus();
                                                }
                                                else if (NewPassword.length < 8) {
                                                    swal({
                                                        text: "Minimum length of Password should be 8 characters",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtNewPassword.ClientID %>").focus();
                                                }
                                                else if (!regexpn.test(NewPassword)) {
                                                    swal({
                                                        text: "Password should contain atleat one special character",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtNewPassword.ClientID %>").focus();
                                                }
                                                else if (ConfirmPassword == '') {

                                                    swal({
                                                        text: "Please fill Confirm Password",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtConfirmPassword.ClientID %>").focus();

                                                }
                                                else if (ConfirmPassword == document.getElementById("<%=hfvoldpassword.ClientID %>").value) {
                                                    swal({
                                                        text: "New Password should'nt be same as old password",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtConfirmPassword.ClientID %>").focus();

                                                }
                                                else if (ConfirmPassword != NewPassword) {

                                                    swal({
                                                        text: "New Password and Confirm Password should match",
                                                        icon: "warning",
                                                    });
                                                    document.getElementById("<%=txtConfirmPassword.ClientID %>").focus();

                                                }

                                                else {

                                                    document.getElementById("<%=hfvnewpassword.ClientID %>").value = document.getElementById("<%=txtNewPassword.ClientID %>").value;
                                                    $(this).dialog("close");

                                                    document.getElementById("<%=btnTemp.ClientID %>").click();
                                                    return true;

                                                }

                                            },
                                            Cancel:
                                                function () {
                                                    /* $("#dialog").empty();*/
                                                    $(this).dialog("close");
                                                    return true;
                                                }


                                        },
                                        modal: true
                                    });

                                    return false;

                                }
                                else {

                                    document.getElementById("<%=btnSubmitTemp.ClientID %>").click();
                                    return true;
                                }

                                return false;
                            }

                        },


                        error: function (xhr, status, error) {
                            console.log(xhr.responseText);
                        }
                    })


                })



            </script>



            <asp:Label ID="lblerror" runat="server" Text="" Style="color: Red; margin-left: 210px;">  </asp:Label>
            <asp:Label ID="lblcname" runat="server" Style="display: none"></asp:Label>

            <!-- Modal Popup -->
            <div id="MyPopup" class="modal fade" role="dialog">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content" style="margin-top: 180px; width: 450px; font-size: 16px; margin-left: 80px;">
                        <div class="modal-header" style="color: black; font-size: 16px">
                            <button type="button" class="close" data-dismiss="modal">
                                &times;</button>
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body" style="color: black">
                        </div>
                        <div class="modal-footer" style="height: 60px">
                            <asp:Button ID="btnOk" Text="Ok" runat="server" OnClick="btnOk_Click" Class="buttons" Style="height: 35px; width: 70px; padding: 0px; font-size: 14px; float: right; margin-top: -10px" />
                            <button type="button" class="btn btn-" data-dismiss="modal" style="visibility: hidden">
                                Close</button>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Modal Popup -->

            <div id="dialog" style="display: none; overflow-x: hidden; margin: 0px auto; font-family: -apple-system,BlinkMacSystemFont,Segoe UI,Roboto,Helvetica Neue,Arial,sans-serif,Apple Color Emoji,Segoe UI Emoji,Segoe UI Symbol;">


                <div style="width: 100%; border: 1px solid #0076CE; min-height: 80px; background: #B9D9EB">


                    <div class="row" style="margin-top: 10px; padding-left: 20px">
                        <div class="form-group">
                            <label style="font-weight: 700; color: #0076CE"><i class="fa fa-info-circle" style="padding-right: 10px" aria-hidden="true"></i>INFORMATION!</label>
                            <ul style="list-style-type: disc; font-size: 13px; padding-left: 20px">
                                <li>The password length must be minimum of 8 characters. </li>
                                <li>Password should contain atleast one special character.</li>
                            </ul>
                        </div>
                    </div>

                </div>

                <div style="width: 50%; margin-left: 170px; border: 1px solid #0076CE; padding: 20px; margin-top: 10px; font-size: 13px">
                    <div class="row" style="margin-top: 20px; margin-left: 20px;">
                        <div class="form-group">
                            <label style="font-weight: 700">Username : </label>
                            <asp:TextBox ID="txtuname" runat="server" CssClass="form-control" Style="min-height: 30px; width: 250px; margin-left: -1px" Enabled="false">  </asp:TextBox>

                        </div>
                    </div>

                    <div class="row" style="margin-left: 20px;">
                        <div class="form-group">
                            <label style="font-weight: 700;">Old Password :</label>
                            <asp:TextBox ID="txtOldPassword" runat="server" CssClass="form-control" type="password" TextMode="Password" Style="min-height: 30px; width: 250px; margin-left: -1px">  </asp:TextBox>
                        </div>
                    </div>

                    <div class="row" style="margin-left: 20px;">
                        <div class="form-group">
                            <label style="font-weight: 700;">New Password :</label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" type="password" TextMode="Password" Style="min-height: 30px; width: 250px; margin-left: -1px">  </asp:TextBox>
                        </div>
                    </div>

                    <div class="row" style="margin-left: 20px;">
                        <div class="form-group">
                            <label style="font-weight: 700">Confirm Password :</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" Style="min-height: 30px; width: 250px; margin-left: -1px"></asp:TextBox>
                        </div>
                    </div>

                </div>
            </div>

            <asp:Button ID="btnTemp" runat="server" Text="Submit" Style="display: none" OnClick="btnTemp_Click" />
            <asp:Button ID="btnSubmitTemp" runat="server" Text="Submit" Style="display: none" OnClick="btn_Submit_Click" />

            <asp:HiddenField ID="hfv" runat="server" />
            <asp:HiddenField ID="hfvoldpassword" runat="server" />
            <asp:HiddenField ID="hfvnewpassword" runat="server" />
            <script type="text/javascript">

                function TriggerPopup() {


                    if (document.getElementById("<%=hfvnewpassword.ClientID %>").value.length > 0) {


                        document.getElementById("<%=btnTemp.ClientID %>").click();
                        return true;
                    }

                }

                function ShowPopup(title, body, BtnText, Width) {
                    debugger;
                    $("#MyPopup .modal-title").html(title);
                    $("#MyPopup .modal-body").html(body);
                    $("#MyPopup").modal("show");
                    $("#btnOk").val(BtnText);
                    $("#btnOk").width(Width);
                }

                function ShowalertPopup() {

                    swal({
                        text: "New Password updated successfully",
                        icon: "success",

                    }).then(function () {

                        $("#txtPassword").focus();
                    });
                }


                $('#btnOk').click(function () {

                    if ($("#hfv").val() == 'INACTIVE') {
                        window.location.href = 'Login.aspx';
                        return false;
                    }

                    else {
                        window.location.href = 'home.aspx';
                        return false;
                    }
                });


            </script>

        </form>
    </div>

</body>
</html>

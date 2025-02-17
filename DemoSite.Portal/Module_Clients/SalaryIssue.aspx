<%@ Page Title="" Language="C#" MasterPageFile="~/Module_Clients/Clients.master" AutoEventWireup="true" CodeBehind="SalaryIssue.aspx.cs" Inherits="DemoSite.Portal.Module_Clients.SalaryIssue" %>


<asp:Content ID="RightOne" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

    <!-- CONTENT AREA BEGIN -->
    <div id="content-holder">
        <div class="content-holder">
            <!-- DASHBOARD CONTENT BEGIN -->
            <div class="contentarea" id="contentarea">
                <ul class="shortcuts-r" style="margin-left: 13px">

                    <li><a href="SalaryRelease.aspx"><span class="shortcuts-icon iconsi-event"></span>
                        <span class="shortcuts-label">Salary Release</span> </a></li>

                    <li><a href="SalaryIssuedReport.aspx"><span class="shortcuts-icon iconsi-event"></span>
                        <span class="shortcuts-label">Salary Issued Report</span> </a></li>

                       <li><a href="MonthWiseUnpaidSalaries.aspx"><span class="shortcuts-icon iconsi-event"></span>
                        <span class="shortcuts-label">Bank & Cash Unpaid Report</span> </a></li>

                </ul>
                <ul class="shortcuts-re" style="margin-left: 13px">
                </ul>

                <div class="clear">
                </div>
            </div>
        </div>
        <!-- DASHBOARD CONTENT END -->
        <!-- CONTENT AREA END -->
    </div>
</asp:Content>

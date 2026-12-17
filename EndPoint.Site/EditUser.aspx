<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="EndPoint.Site.EditUser" %>

<%@ Register Src="~/Component/ValidateInput.ascx" TagPrefix="ucv" TagName="ValidateInput" %>
<%@ Register Src="~/Component/CompareInput.ascx" TagPrefix="ucc" TagName="CompareInput" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NovaDesk - Edit user</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400..800&family=Vazirmatn:wght@400..700&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <link href="Css/Toast.css" rel="stylesheet" />
    <link href="Css/Theme.css" rel="stylesheet" />
</head>

<body class="ui-body">
    <div id="toast-container" class="toast-container" aria-live="polite"></div>
    <script src="JS/Toast.js"></script>

    <form id="form1" runat="server">
        <main class="ui-stage">
            <div class="ui-page ui-page-auth">

                <div class="ui-auth-brand">
                    <span class="ui-brand-mark" aria-hidden="true">
                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                            <path d="M12 2 2 7l10 5 10-5-10-5Z"></path>
                            <path d="m2 12 10 5 10-5"></path>
                            <path d="m2 17 10 5 10-5"></path>
                        </svg>
                    </span>
                    <span class="ui-brand-name">Nova<span>Desk</span></span>
                </div>

                <section class="ui-card ui-card-auth">
                    <header class="ui-card-head">
                        <h1 class="ui-title">Edit user</h1>
                        <p class="ui-subtitle">Update the details for this member and save your changes.</p>
                    </header>

                    <ucv:ValidateInput ID="txtbFirstName" runat="server"
                        LabelTitle="First Name: "
                        IsRequired="false"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="Enter a-z or A-Z"
                        RegexPattern="^[a-zA-Z]+$" />

                    <ucv:ValidateInput ID="txtbLastName" runat="server"
                        LabelTitle="Last Name: "
                        IsRequired="false"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="Enter a-z or A-Z"
                        RegexPattern="^[a-zA-Z]+$" />

                    <ucv:ValidateInput ID="txtbUserName" runat="server"
                        LabelTitle="User Name: "
                        IsRequired="false"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="a-z, A-Z and (@,#,$) are allowed"
                        RegexPattern="^[a-zA-Z@#$\d]+$" />

                    <ucv:ValidateInput ID="txtbPassword" runat="server"
                        LabelTitle="Password: "
                        IsRequired="false"
                        IsPassword="true"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="lower, upper, number and (@,#,$) must be entered"
                        RegexPattern="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$])[a-zA-Z\d@#$]+$" />

                    <ucc:CompareInput ID="txtbConfirmPassword" runat="server"
                        LabelTitle="Confirm Password: "
                        IsReqired="false"
                        IsPassword="true"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        CompareErrorMessage="not matched"
                        ControlToCompare="txtbPassword" />

                    <div class="ui-actions">
                        <asp:Button ID="Back" runat="server" Text="Back" CssClass="btn-text theme-ghost" ValidationGroup="GuideGroup" OnClick="Back_Click" />
                        <asp:Button ID="btnEditUser" runat="server" Text="Edit" ValidationGroup="RegisterGroup" CssClass="btn-text theme-primary" OnClick="btnSubmitUser_Click" />
                    </div>
                </section>

                <p class="ui-footnote">Secure workspace access</p>
            </div>
        </main>
    </form>

    <script src="JS/app.js"></script>
    <script src="JS/Theme.js"></script>
</body>
</html>

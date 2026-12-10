<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddUser.aspx.cs" Inherits="EndPoint.Site.AddUser" %>
<%@ Register Src="~/Component/ValidateInput.ascx" TagPrefix="ucv" TagName="ValidateInput" %>
<%@ Register Src="~/Component/CompareInput.ascx" TagPrefix="ucc" TagName="CompareInput" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <link href="Styles/Style.css" rel="stylesheet" />
    <link href="Css/Toast.css" rel="stylesheet" />
    <title>Add User</title>
</head>

<body>
    <div id="toast-container" class="toast-container" aria-live="polite"></div>

    <form id="form1" runat="server">
        <script src="JS/Toast.js"></script>

        <div style="width: 450px; margin: 40px auto; text-align: left;">

            <section class="card" style="max-width: 320px">
                <div class="card-body">

                    <div style="text-align: center">
                        <h4 class="card-title">Add User</h4>
                    </div>

                    <ucv:ValidateInput ID="txtbFirstName" runat="server"
                        LabelTitle="First Name: "
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="Enter a-z or A-Z"
                        RegexPattern="^[a-zA-Z]+$" />

                    <ucv:ValidateInput ID="txtbLastName" runat="server"
                        LabelTitle="Last Name: "
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="Enter a-z or A-Z"
                        RegexPattern="^[a-zA-Z]+$" />

                    <ucv:ValidateInput ID="txtbUserName" runat="server"
                        LabelTitle="User Name: "
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="a-z, A-Z and (@,#,$) are allowed"
                        RegexPattern="^[a-zA-Z@#$\d]+$" />

                    <ucv:ValidateInput ID="txtbPassword" runat="server"
                        LabelTitle="Password: "
                        IsPassword="true"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        RegexErrorMessage="lower, upper, number and (@,#,$) must be entered"
                        RegexPattern="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$])[a-zA-Z\d@#$]+$" />

                    <ucc:CompareInput ID="txtbConfirmPassword" runat="server"
                        LabelTitle="Confirm Password: "
                        IsPassword="true"
                        ValidationGroup="RegisterGroup"
                        RequiredErrorMessage="This field is required"
                        CompareErrorMessage="not matched"
                        ControlToCompare="txtbPassword" />

                    <div style="text-align: center;">
                        <asp:Button ID="Back" runat="server" Text="Back" class="btn-text theme-danger" OnClick="Back_Click" ValidationGroup="GuideGroup" />
                        <asp:Button ID="btnAddUser" runat="server" Text="Add" ValidationGroup="RegisterGroup" class="btn-text theme-primary" OnClick="btnSubmitUser_Click" />
                    </div>

                </div>
            </section>

        </div>
    </form>

    <script src="JS/app.js"></script>
</body>
</html>
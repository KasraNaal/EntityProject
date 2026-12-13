<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="EndPoint.Site.EditUser" %>

<%@ Register Src="~/Component/ValidateInput.ascx" TagPrefix="ucv" TagName="ValidateInput" %>
<%@ Register Src="~/Component/CompareInput.ascx" TagPrefix="ucc" TagName="CompareInput" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <link href="Css/Toast.css" rel="stylesheet" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <title>EditUser</title>
    <script src="JS/app.js"></script>
</head>

<body>
    <div id="toast-container" class="toast-container" aria-live="polite"></div>
    <script src="JS/Toast.js"></script>

    <form id="form1" runat="server">

        <div style="width: 450px; margin: 40px auto; text-align: left;">

            <section class="card" style="max-width: 320px">
                <div class="card-body">

                    <div style="text-align: center">
                        <h4 class="card-title">Edit User</h4>
                    </div>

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

                    <div style="text-align: center;">
                        <asp:Button ID="Back" runat="server" Text="Back" class="btn-text theme-danger" ValidationGroup="GuideGroup" OnClick="Back_Click" Style="height: 26px" />
                        <asp:Button ID="btnEditUser" runat="server" Text="Edit" ValidationGroup="RegisterGroup" class="btn-text theme-primary" OnClick="btnSubmitUser_Click" />
                    </div>

                    <asp:Label ID="lblMessege" runat="server" ValidationGroup="RegisterGroup"></asp:Label>

                </div>
            </section>
        </div>

    </form>

</body>
</html>

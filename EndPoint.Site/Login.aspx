<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EndPoint.Site.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <link href="Styles/Style.css" rel="stylesheet" />
    <title>Add User</title>
    <script src="JS/app.js"></script>
</head>

<body>
    <form id="form1" runat="server">
        <div style="width: 450px; margin: 40px auto; text-align: left;">

            <section class="card" style="max-width: 320px">
                <div class="card-body">

                    <div style="text-align: center">
                        <h4 class="card-title">Login</h4>

                    </div>


                    <asp:Label ID="lblUserName" runat="server" Text="UserName: "></asp:Label>
                    <asp:TextBox ID="txtbUserName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="fvUserName" runat="server" ErrorMessage="RequiredFieldValidator" ControlToValidate="txtbUserName" ForeColor="Red"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="evUserName" runat="server" ErrorMessage="a-z, A-Z and (@,#,$) are allowed" ValidationExpression="^[a-zA-Z@#$\d]+$" ControlToValidate="txtbUserName" ForeColor="Red" Display="Dynamic" EnableClientScript="false"></asp:RegularExpressionValidator>


                    <asp:Label ID="lblPassword" runat="server" Text="Password: "></asp:Label>


                    <div style="display: flex; align-items: center; gap: 5px">
                        <asp:TextBox ID="txtbPassword" runat="server" ValidationGroup="RegisterGroup" TextMode="Password" Style="flex: 1; min-width: 0;"></asp:TextBox>
                        <button type="button" onclick="togglePassword('<%= txtbPassword.ClientID %>', this)"
                            style="width: 34px; height: 34px; padding: 0; display: flex; align-items: center; justify-content: center; cursor: pointer; border: 1px solid #666; border-radius: 4px; background-color: #2c2c2c; color: white;">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                                <circle cx="12" cy="12" r="3"></circle>
                            </svg>
                        </button>
                    </div>

                    <asp:RequiredFieldValidator ID="fvPassword" runat="server" ErrorMessage="RequiredFieldValidator" ControlToValidate="txtbPassword" ForeColor="Red"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="evPassword" runat="server" ErrorMessage="lower, upper, number and (@,#,$) must be entered" ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$])[a-zA-Z\d@#$]+$" ControlToValidate="txtbPassword" ForeColor="Red" Display="Dynamic" EnableClientScript="false"></asp:RegularExpressionValidator>


                    <br />
                    <div style="text-align: center;">
                        <asp:Button ID="btnRegister" runat="server" Text="Register" class="btn-text theme-success" OnClick="btnRegister_Click" ValidationGroup="RegisterGroup" />
                        <asp:Button ID="btnLogin" runat="server" Text="Login" class="btn-text theme-primary" OnClick="btnLogin_Click" ValidationGroup="LoginGroup" />
                    </div>


                    <br />
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>


                </div>
            </section>

        </div>
    </form>
</body>
</html>

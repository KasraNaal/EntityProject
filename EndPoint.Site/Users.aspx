<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="EndPoint.Site.Users" %>
<%@ Register Src="~/Component/ValidateInput.ascx" TagPrefix="uc" TagName="ValidateInput" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NovaDesk - Users</title>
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

    <form id="GetUser" runat="server">
        <main class="ui-stage">
            <div class="ui-page ui-page-wide">

                <header class="ui-topbar">
                    <div class="ui-brand">
                        <span class="ui-brand-mark" aria-hidden="true">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M12 2 2 7l10 5 10-5-10-5Z"></path>
                                <path d="m2 12 10 5 10-5"></path>
                                <path d="m2 17 10 5 10-5"></path>
                            </svg>
                        </span>
                        <span class="ui-brand-text">
                            <span class="ui-brand-name">Nova<span>Desk</span></span>
                            <span class="ui-brand-sub">User directory</span>
                        </span>
                    </div>

                    <div class="ui-topbar-actions">
                        <asp:Button ID="btnLog" runat="server" OnClick="btnLog_Click" Text="Log" CssClass="btn-text theme-ghost" ValidationGroup="LogGroup" />
                        <asp:Button ID="btnLogOut" runat="server" OnClick="btnLogOut_Click" Text="LogOut" CssClass="btn-text theme-danger" ValidationGroup="LogOutGroup" />
                    </div>
                </header>

                <section class="ui-card">
                    <header class="ui-card-head ui-card-head-row">
                        <div>
                            <h1 class="ui-title">Users</h1>
                            <p class="ui-subtitle">Search, add, edit and remove workspace members.</p>
                        </div>
                        <span class="ui-badge ui-badge-live"><span class="ui-dot" aria-hidden="true"></span>Directory</span>
                    </header>

                    <div class="ui-search-bar">
                        <uc:ValidateInput runat="server" ID="txtbSearchUserName"
                            LabelTitle="Search: "
                            ValidationGroup="SearchGroup" />

                        <asp:Button ID="AddUser" runat="server" Text="+" OnClick="AddUser_Click" CssClass="btn-text theme-success btn-icon" title="Add user" aria-label="Add user" />

                        <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="Search" ValidationGroup="SearchGroup" CssClass="btn-text theme-primary" />
                    </div>

                    <div class="ui-table-wrap">
                        <asp:GridView ID="dgvShowUsers" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" OnRowCommand="dgvShowUsersRowCommand" CssClass="ui-table" AllowPaging="true" AllowCustomPaging="True" PageSize="10" OnPageIndexChanging="dgvShowUsers_PageIndexChanging">
                            <PagerStyle CssClass="custom-pager" HorizontalAlign="Center" ForeColor="White" BackColor="#212529" />
                            <PagerSettings Mode="NumericFirstLast" FirstPageText="First" LastPageText="Last" PageButtonCount="10" />
                            <Columns>
                                <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" />
                                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                                <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                                <asp:BoundField DataField="UserName" HeaderText="UserName" />

                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server"
                                            CommandName="EditUser"
                                            CommandArgument='<%# Eval("Id") %>'
                                            CausesValidation="False"
                                            CssClass="ui-icon-btn ui-icon-edit"
                                            title="Edit user"
                                            aria-label="Edit user">
                                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                                <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path>
                                                <path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path>
                                            </svg>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDelete" runat="server"
                                            CommandName="DeleteUser"
                                            CommandArgument='<%# Eval("Id") + "," + Eval("PersonId") %>'
                                            CausesValidation="False"
                                            OnClientClick="return confirm('Are you sure remove this user?!');"
                                            CssClass="ui-icon-btn ui-icon-delete"
                                            title="Delete user"
                                            aria-label="Delete user">
                                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                                <polyline points="3 6 5 6 21 6"></polyline>
                                                <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                                                <line x1="10" y1="11" x2="10" y2="17"></line>
                                                <line x1="14" y1="11" x2="14" y2="17"></line>
                                            </svg>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </section>

                <p class="ui-footnote">NovaDesk workspace administration</p>
            </div>
        </main>
    </form>

    <script src="JS/Theme.js"></script>
</body>
</html>

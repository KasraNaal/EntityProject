<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExceptionLog.aspx.cs" Inherits="EndPoint.Site.ExceptionLog" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NovaDesk - Exception log</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400..800&family=Vazirmatn:wght@400..700&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <link href="Css/Theme.css" rel="stylesheet" />
</head>

<body class="ui-body">
    <form id="form1" runat="server">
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
                            <span class="ui-brand-sub">System health</span>
                        </span>
                    </div>

                    <span class="ui-badge"><span class="ui-dot" aria-hidden="true"></span>Monitoring</span>
                </header>

                <section class="ui-card">
                    <header class="ui-card-head">
                        <h1 class="ui-title">Exception log</h1>
                        <p class="ui-subtitle">Review recent errors and stack traces. Hover a row to see the full details.</p>
                    </header>

                    <div class="ui-table-wrap">
                        <asp:GridView ID="dgvShowExceptionLog" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                            CssClass="ui-table fixed-grid"
                            AllowPaging="true" PageSize="10" OnPageIndexChanging="dgvShowExceptionLog_PageIndexChanging" OnSelectedIndexChanged="dgvShowExceptionLog_SelectedIndexChanged">

                            <PagerStyle CssClass="custom-pager" HorizontalAlign="Center" ForeColor="White" BackColor="#212529" />
                            <PagerSettings Mode="NumericFirstLast" FirstPageText="First" LastPageText="Last" PageButtonCount="10" />

                            <Columns>
                                <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" ItemStyle-Width="50px" HeaderStyle-Width="50px" />

                                <asp:BoundField DataField="ExceptionType" HeaderText="Exception Type" ItemStyle-Width="190px" HeaderStyle-Width="190px" />

                                <asp:TemplateField HeaderText="Message" ItemStyle-Width="280px" HeaderStyle-Width="280px">
                                    <ItemTemplate>
                                        <div class="ellipsis-wrapper">
                                            <span class="ellipsis-text"><%# Eval("Message") %></span>
                                            <div class="hover-full-text"><%# Eval("Message") %></div>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="StackTrace" ItemStyle-Width="340px" HeaderStyle-Width="340px">
                                    <ItemTemplate>
                                        <div class="ellipsis-wrapper">
                                            <span class="ellipsis-text"><%# Eval("StackTrace") %></span>
                                            <div class="hover-full-text"><%# Eval("StackTrace") %></div>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="CreatedAt" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy/MM/dd HH:mm}" ItemStyle-Width="140px" HeaderStyle-Width="140px" />
                            </Columns>

                        </asp:GridView>
                    </div>

                    <div class="ui-actions">
                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn-text theme-ghost" ValidationGroup="BackGroup" OnClick="btnBack_Click" />
                    </div>
                </section>

                <p class="ui-footnote">NovaDesk system diagnostics</p>
            </div>
        </main>
    </form>

    <script src="JS/Theme.js"></script>
</body>
</html>

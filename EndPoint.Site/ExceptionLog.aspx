<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExceptionLog.aspx.cs" Inherits="EndPoint.Site.ExceptionLog" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-B/GM4XqrwHnWXNOWMbloTmrYXZg10cakYGmpfsR/bbzQ6JAJI4ihuyADKLnBgrCe" crossorigin="anonymous" />
    <script type="module" src="https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.1/dist/js/bootstrap.bundle.min.js" integrity="sha384-1a/pXj49ZQ1aHEmrJ+gMw1otqoVsYwlEnlD8mIfY2TV03r20Y0CN7uqx1tQogjPL" crossorigin="anonymous"></script>
    <title>ExceptionLog</title>
</head>
<body>
    <form id="form1" runat="server">

        <style type="text/css">
            .fixed-grid {
                width: 1000px !important;
                table-layout: fixed !important;
                font-size: 13px;
                margin: 0 auto;
            }

            .ellipsis-wrapper {
                position: relative;
                width: 100%;
            }

            .ellipsis-text {
                display: block;
                white-space: nowrap;
                overflow: hidden;
                text-overflow: ellipsis;
                cursor: help;
            }

            .hover-full-text {
                display: none;
                position: absolute;
                top: 100%;
                left: 0;
                z-index: 9999;
                width: 450px;
                max-height: 220px;
                overflow-y: auto;
                background-color: #181a1d;
                color: #f8f9fa;
                border: 1px solid #0d6efd;
                border-radius: 6px;
                padding: 10px 12px;
                font-size: 12px;
                line-height: 1.5;
                text-align: left;
                white-space: pre-wrap;
                word-break: break-word;
                box-shadow: 0 8px 20px rgba(0, 0, 0, 0.6);
            }

            .ellipsis-wrapper:hover .hover-full-text {
                display: block;
            }

            .custom-pager > td {
                border: none !important;
                background-color: transparent !important;
                padding-top: 15px !important;
            }

            .custom-pager table {
                margin: 0 auto;
            }

                .custom-pager table td {
                    border: none !important;
                    padding: 0 3px !important;
                    background-color: transparent !important;
                }

            .custom-pager a {
                display: inline-block;
                padding: 6px 12px;
                background-color: #212529;
                color: #ffffff;
                border: 1px solid #495057;
                border-radius: 5px;
                text-decoration: none;
            }

                .custom-pager a:hover {
                    background-color: #0d6efd;
                    border-color: #0d6efd;
                }

            .custom-pager span {
                display: inline-block;
                padding: 6px 12px;
                background-color: #0d6efd;
                color: #ffffff;
                border: 1px solid #0d6efd;
                border-radius: 5px;
                font-weight: bold;
            }
        </style>

        <div style="width: fit-content; margin: 40px auto;">
            <section class="card">
                <div class="card-body">
                    <h4 class="card-title text-center mb-3">Exception Log</h4>

                    <asp:GridView ID="dgvShowExceptionLog" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                        CssClass="table table-dark table-bordered table-striped table-hover table-sm text-center align-middle fixed-grid"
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

                            <asp:BoundField DataField="CreatedAt" HeaderText="Date & Time" DataFormatString="{0:yyyy/MM/dd HH:mm}" ItemStyle-Width="140px" HeaderStyle-Width="140px" />
                        </Columns>

                    </asp:GridView>

                    <div class="text-center mt-3">
                        <asp:Button ID="btnBack" runat="server" Text="Back" class="btn-text theme-danger" ValidationGroup="BackGroup" OnClick="btnBack_Click" />
                        <br />
                    </div>

                </div>

            </section>

        </div>

    </form>
</body>
</html>
<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ValidateInput.ascx.cs" Inherits="EndPoint.Site.Component.ValidateInput" %>
<%@ Register Src="~/Component/Password.ascx" TagPrefix="uc" TagName="Password" %>



<div class="ui-field">
    <asp:Label ID="lblTitle" runat="server" AssociatedControlID="ucPassword"></asp:Label>

    <uc:Password ID="ucPassword" runat="server" />

    <asp:RequiredFieldValidator ID="rfvInput" runat="server"
        ControlToValidate="ucPassword" ForeColor="Red" Display="Dynamic" CssClass="ui-error" />

    <asp:RegularExpressionValidator ID="revInput" runat="server"
        ControlToValidate="ucPassword" ForeColor="Red" Display="Dynamic" Enabled="false" CssClass="ui-error" />
</div>

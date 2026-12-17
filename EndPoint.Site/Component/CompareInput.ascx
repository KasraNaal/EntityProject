<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CompareInput.ascx.cs" Inherits="EndPoint.Site.Component.CompareInput" %>
<%@ Register Src="~/Component/Password.ascx" TagPrefix="uc" TagName="Password" %>

<div class="ui-field">
    <asp:Label ID="lblTitle" runat="server" AssociatedControlID="ucPassword"></asp:Label>

    <uc:Password ID="ucPassword" runat="server" />

    <asp:RequiredFieldValidator ID="rfvInput" runat="server"
        ControlToValidate="ucPassword" ForeColor="Red" Display="Dynamic" CssClass="ui-error" />

    <asp:CustomValidator ID="cvInput" runat="server"
        ControlToValidate="ucPassword" ForeColor="Red" Display="Dynamic"
        OnServerValidate="cvInput_ServerValidate" CssClass="ui-error" />
</div>

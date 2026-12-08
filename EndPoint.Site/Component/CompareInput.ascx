<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CompareInput.ascx.cs" Inherits="EndPoint.Site.Component.CompareInput" %>
<%@ Register Src="~/Component/Password.ascx" TagPrefix="uc" TagName="Password" %>

<div class="mb-2">
    <asp:Label ID="lblTitle" runat="server" AssociatedControlID="ucPassword"></asp:Label>

    <uc:Password ID="ucPassword" runat="server" />

    <asp:RequiredFieldValidator ID="rfvInput" runat="server"
        ControlToValidate="ucPassword" ForeColor="Red" Display="Dynamic" />

    <asp:CompareValidator ID="cvInput" runat="server"
        ControlToValidate="ucPassword" Operator="Equal" Type="String" ForeColor="Red" Display="Dynamic" EnableClientScript="false" />
</div>

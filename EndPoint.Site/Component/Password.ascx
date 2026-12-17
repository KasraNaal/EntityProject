<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Password.ascx.cs" Inherits="EndPoint.Site.Component.Password" %>


<div class="ui-input-row">
    <asp:TextBox ID="txtbInput" runat="server" CssClass="ui-input"></asp:TextBox>

    <button type="button" id="btnToggleEye" runat="server" visible="false" class="ui-eye-btn" aria-label="Show or hide password">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
            <circle cx="12" cy="12" r="3"></circle>
        </svg>
    </button>
</div>

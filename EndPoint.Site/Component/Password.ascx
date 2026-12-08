<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Password.ascx.cs" Inherits="EndPoint.Site.Component.Password" %>


<div style="display: flex; align-items: center; gap: 5px; width: 100%;">
    <asp:TextBox ID="txtbInput" runat="server" CssClass="form-control" Style="flex: 1; min-width: 0;"></asp:TextBox>
    
    <button type="button" id="btnToggleEye" runat="server" visible="false"
        style="width: 34px; height: 34px; padding: 0; display: flex; align-items: center; justify-content: center; cursor: pointer; border: 1px solid #666; border-radius: 4px; background-color: #2c2c2c; color: white;">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
            <circle cx="12" cy="12" r="3"></circle>
        </svg>
    </button>
</div>

<%@ Page Title="Knowledge Base – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="KnowledgeBase.aspx.cs" Inherits="desksync.User.KnowledgeBase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Knowledge Base</span>
      </nav>
      <h1 class="page-header__title">Knowledge Base &amp; Help Center</h1>
    </div>
    <div class="page-header__right">
      <a href="CreateTicket.aspx" class="btn btn--primary">Create Ticket</a>
    </div>
  </div>

  <!-- Add New Article Form -->
  <div class="card" style="margin-bottom: 20px;">
    <div class="card-header">
      <h3 class="card-title">Add Help Article</h3>
    </div>
    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Article Title</label>
        <asp:TextBox ID="txttitle" runat="server" CssClass="form-control" placeholder="e.g. How to reset VPN"></asp:TextBox>
      </div>
      <div class="form-group">
        <label class="form-label">Category</label>
        <asp:DropDownList ID="drpcat" runat="server" CssClass="form-control">
          <asp:ListItem>Network &amp; VPN</asp:ListItem>
          <asp:ListItem>Software &amp; Email</asp:ListItem>
          <asp:ListItem>Hardware</asp:ListItem>
          <asp:ListItem>Access &amp; Security</asp:ListItem>
        </asp:DropDownList>
      </div>
    </div>
    <div class="form-group">
      <label class="form-label">Content</label>
      <asp:TextBox ID="txtcnt" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Step-by-step solution..."></asp:TextBox>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Publish Article" CssClass="btn btn--primary" OnClick="Button1_Click" />
  </div>

  <!-- Articles List -->
  <div class="card card--flush">
    <div class="card-header">
      <h3 class="card-title">Help Articles</h3>
    </div>
    <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow">
      <ItemTemplate>
        <div style="padding: 16px 20px; border-bottom: 1px solid var(--border);">
          <div style="display:flex; justify-content:space-between; align-items:center;">
            <strong><%# Eval("Title") %></strong>
            <span class="badge badge--neutral"><%# Eval("Category") %></span>
          </div>
          <p style="margin-top:8px; color: var(--text-secondary);"><%# Eval("Content") %></p>
          <small style="color: var(--text-muted);">Updated <%# Eval("Created_Date") %></small>
        </div>
      </ItemTemplate>
    </asp:DataList>
  </div>
</asp:Content>
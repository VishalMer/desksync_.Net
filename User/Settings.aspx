<%@ Page Title="Account Settings – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="desksync.User.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Settings</span>
      </nav>
      <h1 class="page-header__title">Account Settings</h1>
    </div>
  </div>

  <div class="card form-card">
    <div class="card-header">
      <h3 class="card-title">Profile Information</h3>
    </div>

    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Full Name</label>
        <asp:TextBox ID="txtnm" runat="server" CssClass="form-control"></asp:TextBox>
      </div>
      <div class="form-group">
        <label class="form-label">Department</label>
        <asp:TextBox ID="txtdept" runat="server" CssClass="form-control"></asp:TextBox>
      </div>
    </div>

    <div class="form-group">
      <label class="form-label">New Password (leave blank to keep current)</label>
      <asp:TextBox ID="txtpwd" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
    </div>

    <div class="form-actions">
      <asp:Button ID="Button1" runat="server" Text="Save Changes" CssClass="btn btn--primary" OnClick="Button1_Click" />
    </div>
  </div>
</asp:Content>
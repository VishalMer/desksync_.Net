<%@ Page Title="Notifications – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="desksync.User.Notifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Notifications</span>
      </nav>
      <h1 class="page-header__title">Your Notifications</h1>
    </div>
    <div class="page-header__right">
      <asp:Button ID="btnReadAll" runat="server" Text="Mark all as read" CssClass="btn btn--secondary" OnClick="btnReadAll_Click" />
    </div>
  </div>

  <div class="card card--flush form-card">
    <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow">
      <ItemTemplate>
        <div class="notification-item">
          <div class="notification-item__body">
            <div class="notification-item__top">
              <span class="notification-item__title"><%# Eval("Message") %></span>
              <span class="notification-item__time"><%# Eval("Created_Date") %> (<%# Eval("Is_Read") %>)</span>
            </div>
          </div>
        </div>
      </ItemTemplate>
    </asp:DataList>
  </div>
</asp:Content>
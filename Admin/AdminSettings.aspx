<%@ Page Title="SLA & Categories – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminSettings.aspx.cs" Inherits="desksync.Admin.AdminSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>SLA &amp; Categories</span>
      </nav>
      <h1 class="page-header__title">Ticket Categories &amp; Admin Settings</h1>
    </div>
  </div>

  <!-- Add Category -->
  <div class="card" style="margin-bottom: 20px;">
    <div class="card-header">
      <h3 class="card-title">Add Ticket Category</h3>
    </div>
    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Category Name</label>
        <asp:TextBox ID="txtcat" runat="server" CssClass="form-control" placeholder="e.g. Network & VPN"></asp:TextBox>
      </div>
      <div class="form-group">
        <label class="form-label">Description</label>
        <asp:TextBox ID="txtdesc" runat="server" CssClass="form-control" placeholder="Short description"></asp:TextBox>
      </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Add Category" CssClass="btn btn--primary" OnClick="Button1_Click" />
  </div>

  <!-- Categories List -->
  <div class="card card--flush">
    <div class="table-wrapper">
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table data-table" GridLines="None" OnRowCommand="GridView1_RowCommand">
        <Columns>
          <asp:BoundField DataField="Cat_Id" HeaderText="ID" />
          <asp:BoundField DataField="Cat_Name" HeaderText="Category Name" />
          <asp:BoundField DataField="Cat_Description" HeaderText="Description" />
          <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
              <asp:LinkButton ID="lnkDel" runat="server" CommandName="cmd_del" CommandArgument='<%# Eval("Cat_Id") %>'>Delete</asp:LinkButton>
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>
  </div>
</asp:Content>
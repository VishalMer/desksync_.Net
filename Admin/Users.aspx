<%@ Page Title="Users & Teams – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="desksync.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Users &amp; Teams</span>
      </nav>
      <h1 class="page-header__title">Users &amp; Teams</h1>
    </div>
  </div>

  <!-- Add / Edit User Form -->
  <div class="card" style="margin-bottom: 20px;">
    <div class="card-header">
      <h3 class="card-title">Manage User</h3>
    </div>
    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Full Name</label>
        <asp:TextBox ID="txtnm" runat="server" CssClass="form-control"></asp:TextBox>
      </div>
      <div class="form-group">
        <label class="form-label">Email</label>
        <asp:TextBox ID="txteml" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
      </div>
    </div>
    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Password</label>
        <asp:TextBox ID="txtpwd" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
      </div>
      <div class="form-group">
        <label class="form-label">Department</label>
        <asp:TextBox ID="txtdept" runat="server" CssClass="form-control"></asp:TextBox>
      </div>
    </div>
    <div class="form-row">
      <div class="form-group">
        <label class="form-label">Role</label>
        <asp:DropDownList ID="drprole" runat="server" CssClass="form-control">
          <asp:ListItem>User</asp:ListItem>
          <asp:ListItem>Agent</asp:ListItem>
          <asp:ListItem>Admin</asp:ListItem>
        </asp:DropDownList>
      </div>
      <div class="form-group">
        <label class="form-label">Status</label>
        <asp:DropDownList ID="drpst" runat="server" CssClass="form-control">
          <asp:ListItem>Active</asp:ListItem>
          <asp:ListItem>Inactive</asp:ListItem>
        </asp:DropDownList>
      </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Save User" CssClass="btn btn--primary" OnClick="Button1_Click" />
  </div>

  <!-- Users Table -->
  <div class="card card--flush">
    <div class="table-wrapper">
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table data-table" GridLines="None" OnRowCommand="GridView1_RowCommand">
        <Columns>
          <asp:BoundField DataField="User_Id" HeaderText="ID" />
          <asp:BoundField DataField="Name" HeaderText="Name" />
          <asp:BoundField DataField="Email" HeaderText="Email" />
          <asp:BoundField DataField="Role" HeaderText="Role" />
          <asp:BoundField DataField="Department" HeaderText="Department" />
          <asp:BoundField DataField="Status" HeaderText="Status" />
          <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
              <asp:LinkButton ID="lnkEdt" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("User_Id") %>'>Edit</asp:LinkButton> |
              <asp:LinkButton ID="lnkDel" runat="server" CommandName="cmd_del" CommandArgument='<%# Eval("User_Id") %>'>Delete</asp:LinkButton>
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>
  </div>
</asp:Content>
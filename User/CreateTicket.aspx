<%@ Page Title="Create Ticket – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CreateTicket.aspx.cs" Inherits="desksync.User.CreateTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <a href="Tickets.aspx">Tickets</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Create Ticket</span>
      </nav>
      <h1 class="page-header__title">Create New Ticket</h1>
    </div>
  </div>

  <div class="card form-card">
    <div class="form-group">
      <label class="form-label" for="txtsub">Subject</label>
      <asp:TextBox ID="txtsub" runat="server" CssClass="form-control" placeholder="Brief summary of the issue" required="required"></asp:TextBox>
    </div>

    <div class="form-row">
      <div class="form-group">
        <label class="form-label" for="drpcat">Category</label>
        <asp:DropDownList ID="drpcat" runat="server" CssClass="form-control"></asp:DropDownList>
      </div>
      <div class="form-group">
        <label class="form-label" for="drpprio">Priority</label>
        <asp:DropDownList ID="drpprio" runat="server" CssClass="form-control">
          <asp:ListItem>Low</asp:ListItem>
          <asp:ListItem Selected="True">Medium</asp:ListItem>
          <asp:ListItem>High</asp:ListItem>
          <asp:ListItem>Critical</asp:ListItem>
        </asp:DropDownList>
      </div>
    </div>

    <div class="form-group">
      <label class="form-label" for="txtdesc">Description</label>
      <asp:TextBox ID="txtdesc" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Describe your issue in detail..." required="required"></asp:TextBox>
    </div>

    <div class="form-group">
      <label class="form-label" for="flpatt">Attachment (PNG / JPG)</label>
      <asp:FileUpload ID="flpatt" runat="server" CssClass="form-control" />
    </div>

    <div class="form-actions">
      <a href="Tickets.aspx" class="btn btn--secondary">Cancel</a>
      <asp:Button ID="Button1" runat="server" Text="Submit Ticket" CssClass="btn btn--primary" OnClick="Button1_Click" />
    </div>
  </div>
</asp:Content>
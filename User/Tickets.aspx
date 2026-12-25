<%@ Page Title="Tickets – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Tickets.aspx.cs" Inherits="desksync.User.Tickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Tickets</span>
      </nav>
      <h1 class="page-header__title">Tickets</h1>
    </div>
    <div class="page-header__right">
      <a href="CreateTicket.aspx" class="btn btn--primary">New Ticket</a>
    </div>
  </div>

  <div class="card card--flush">
    <div class="card-header toolbar">
      <div class="toolbar__filters">
        <asp:DropDownList ID="drpStatus" runat="server" CssClass="form-control toolbar__select">
          <asp:ListItem Value="All">All Statuses</asp:ListItem>
          <asp:ListItem Value="Open">Open</asp:ListItem>
          <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
          <asp:ListItem Value="Resolved">Resolved</asp:ListItem>
        </asp:DropDownList>
        <asp:DropDownList ID="drpPriority" runat="server" CssClass="form-control toolbar__select">
          <asp:ListItem Value="All">All Priorities</asp:ListItem>
          <asp:ListItem Value="High">High</asp:ListItem>
          <asp:ListItem Value="Medium">Medium</asp:ListItem>
          <asp:ListItem Value="Low">Low</asp:ListItem>
          <asp:ListItem Value="Critical">Critical</asp:ListItem>
        </asp:DropDownList>
      </div>
      <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn--secondary" OnClick="btnFilter_Click" />
    </div>

    <div class="table-wrapper">
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table data-table" GridLines="None" OnRowCommand="GridView1_RowCommand">
        <Columns>
          <asp:TemplateField HeaderText="Ticket ID">
            <ItemTemplate>
              <asp:LinkButton ID="lnkView" runat="server" CssClass="table-id" CommandName="cmd_view" CommandArgument='<%# Eval("Ticket_Id") %>'>
                TK-<%# Eval("Ticket_Id") %>
              </asp:LinkButton>
            </ItemTemplate>
          </asp:TemplateField>
          <asp:BoundField DataField="Subject" HeaderText="Subject" />
          <asp:BoundField DataField="Status" HeaderText="Status" />
          <asp:BoundField DataField="Priority" HeaderText="Priority" />
          <asp:BoundField DataField="Created_Date" HeaderText="Created" />
          <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
              <asp:LinkButton ID="lnkDel" runat="server" CommandName="cmd_del" CommandArgument='<%# Eval("Ticket_Id") %>'>Delete</asp:LinkButton>
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>
  </div>
</asp:Content>
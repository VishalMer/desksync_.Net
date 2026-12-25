<%@ Page Title="Agent Board – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AgentBoard.aspx.cs" Inherits="desksync.Agent.AgentBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="page-header">
    <div class="page-header__left">
      <nav class="breadcrumb">
        <a href="../Dashboard.aspx">Dashboard</a>
        <span class="breadcrumb__sep">&rsaquo;</span>
        <span>Agent Board</span>
      </nav>
      <h1 class="page-header__title">Agent Ticket Queue</h1>
    </div>
  </div>

  <div class="card card--flush">
    <div class="card-header">
      <h3 class="card-title">Active Support Queue</h3>
    </div>
    <div class="table-wrapper">
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table data-table" GridLines="None" OnRowCommand="GridView1_RowCommand">
        <Columns>
          <asp:BoundField DataField="Ticket_Id" HeaderText="ID" />
          <asp:BoundField DataField="Subject" HeaderText="Subject" />
          <asp:BoundField DataField="Priority" HeaderText="Priority" />
          <asp:BoundField DataField="Status" HeaderText="Status" />
          <asp:TemplateField HeaderText="Quick Actions">
            <ItemTemplate>
              <asp:LinkButton ID="lnkProg" runat="server" CssClass="btn btn--secondary btn--sm" CommandName="cmd_prog" CommandArgument='<%# Eval("Ticket_Id") %>'>In Progress</asp:LinkButton>
              <asp:LinkButton ID="lnkRes" runat="server" CssClass="btn btn--primary btn--sm" CommandName="cmd_res" CommandArgument='<%# Eval("Ticket_Id") %>'>Resolve</asp:LinkButton>
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>
  </div>
</asp:Content>
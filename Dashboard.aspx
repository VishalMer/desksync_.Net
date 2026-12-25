<%@ Page Title="Dashboard – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="desksync.Dashboard" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <div class="page-header__left">
            <h1 class="page-header__title">Dashboard</h1>
            <p class="page-header__subtitle welcome-text">
                Welcome back,
                <asp:Label ID="lblWelcome" runat="server" Text="User"></asp:Label>! Here is an overview of your helpdesk queue.
            </p>
        </div>
        <div class="page-header__right">
            <asp:Button ID="btnExport" runat="server" Text="Export Report" CssClass="btn btn--secondary" OnClick="btnExport_Click" />
            <a href="User/CreateTicket.aspx" class="btn btn--primary">New Ticket</a>
        </div>
    </div>

    <!-- Summary KPI Cards -->
    <div class="kpi-grid">
        <div class="card kpi-card">
            <div class="kpi-card__top">
                <span class="kpi-card__label">Total Tickets</span>
            </div>
            <div class="kpi-card__value">
                <asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></div>
            <div class="kpi-card__meta kpi-card__meta--success">All recorded tickets</div>
        </div>

        <div class="card kpi-card">
            <div class="kpi-card__top">
                <span class="kpi-card__label">Open Tickets</span>
            </div>
            <div class="kpi-card__value">
                <asp:Label ID="lblOpen" runat="server" Text="0"></asp:Label></div>
            <div class="kpi-card__meta kpi-card__meta--warning">Needs attention</div>
        </div>

        <div class="card kpi-card">
            <div class="kpi-card__top">
                <span class="kpi-card__label">In Progress</span>
            </div>
            <div class="kpi-card__value">
                <asp:Label ID="lblProgress" runat="server" Text="0"></asp:Label></div>
            <div class="kpi-card__meta">Currently being worked on</div>
        </div>

        <div class="card kpi-card">
            <div class="kpi-card__top">
                <span class="kpi-card__label">Resolved</span>
            </div>
            <div class="kpi-card__value">
                <asp:Label ID="lblResolved" runat="server" Text="0"></asp:Label></div>
            <div class="kpi-card__meta kpi-card__meta--success">Completed tickets</div>
        </div>
    </div>

    <!-- Recent Tickets -->
    <div class="card card--flush" style="margin-top: 20px;">
        <div class="card-header">
            <h3 class="card-title">Recent Tickets</h3>
            <a href="User/Tickets.aspx" class="btn btn--secondary btn--sm">View All</a>
        </div>
        <div class="table-wrapper">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table data-table" GridLines="None" OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="ID">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkId" runat="server" CssClass="table-id" CommandName="cmd_view" CommandArgument='<%# Eval("Ticket_Id") %>'>
                TK-<%# Eval("Ticket_Id") %>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Subject" HeaderText="Subject" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="Priority" HeaderText="Priority" />
                    <asp:BoundField DataField="Created_Date" HeaderText="Date" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />
</asp:Content>

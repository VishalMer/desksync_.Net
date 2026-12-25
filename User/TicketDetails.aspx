<%@ Page Title="Ticket Details – DeskSync" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="desksync.User.TicketDetails" %>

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
                <span>TK-<asp:Label ID="lblTicketId" runat="server" Text="0"></asp:Label></span>
            </nav>
            <div class="ticket-title-row">
                <h1 class="page-header__title">
                    <asp:Label ID="lblSubject" runat="server" Text="Ticket Subject"></asp:Label></h1>
                <span class="badge badge--open">
                    <asp:Label ID="lblStatus" runat="server" Text="Open"></asp:Label></span>
                <span class="badge badge--high">
                    <asp:Label ID="lblPriority" runat="server" Text="Medium"></asp:Label></span>
            </div>
        </div>
        <div class="page-header__right">
            <a href="Tickets.aspx" class="btn btn--secondary">Back</a>
        </div>
    </div>

    <div class="detail-layout">
        <!-- Left Column: Ticket Description & Comments -->
        <div class="detail-thread">
            <div class="card thread-card--initial">
                <div class="thread-card__header">
                    <div class="thread-card__name">Ticket Description</div>
                    <div class="thread-card__time">
                        <asp:Label ID="lblDate" runat="server" Text=""></asp:Label></div>
                </div>
                <div class="thread-card__body">
                    <p>
                        <asp:Label ID="lblDescription" runat="server" Text=""></asp:Label></p>
                </div>
            </div>

            <!-- Comments List -->
            <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow">
                <ItemTemplate>
                    <div class="card" style="margin-top: 12px;">
                        <div class="thread-card__header">
                            <div class="thread-card__name">User #<%# Eval("Comment_User_Id") %></div>
                            <div class="thread-card__time"><%# Eval("Created_Date") %></div>
                        </div>
                        <div class="thread-card__body">
                            <p><%# Eval("Message") %></p>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>

            <!-- Add Reply -->
            <div class="card" style="margin-top: 16px;">
                <div class="card-header">
                    <h4 class="card-title">Add Reply</h4>
                </div>
                <div class="form-group">
                    <asp:TextBox ID="txtReply" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Type your message here..."></asp:TextBox>
                </div>
                <div class="form-actions">
                    <asp:Button ID="btnReply" runat="server" Text="Send Reply" CssClass="btn btn--primary" OnClick="btnReply_Click" />
                </div>
            </div>
        </div>

        <!-- Right Column: Update Status -->
        <asp:Panel ID="pnlStatus" runat="server">
            <aside class="detail-sidebar">
                <div class="card">
                    <h4 class="panel-heading">Ticket Properties</h4>
                    <div class="prop-list">
                        <div class="form-group">
                            <label class="prop-label">Update Status</label>
                            <asp:DropDownList ID="drpStatus" runat="server" CssClass="form-control">
                                <asp:ListItem>Open</asp:ListItem>
                                <asp:ListItem>In Progress</asp:ListItem>
                                <asp:ListItem>Resolved</asp:ListItem>
                                <asp:ListItem>Closed</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <asp:Button ID="btnUpdateStatus" runat="server" Text="Update Status" CssClass="btn btn--primary btn--block" OnClick="btnUpdateStatus_Click" />
                    </div>
                </div>
            </aside>
        </asp:Panel>
    </div>
</asp:Content>

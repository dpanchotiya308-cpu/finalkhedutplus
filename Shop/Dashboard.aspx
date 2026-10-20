<%@ Page Title="Store Overview" Language="C#" MasterPageFile="~/MasterPages/Shop.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="KhedutPlus.Shop.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ShopHead" runat="server">
<style>
    .overview-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 28px;
        flex-wrap: wrap;
        gap: 16px;
    }
    .kpi-grid {
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 20px;
        margin-bottom: 32px;
    }
    .kpi-card {
        background-color: #ffffff;
        border-radius: 14px;
        border: 1px solid #e2e8f0;
        padding: 24px;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        box-shadow: 0 1px 3px rgba(0,0,0,0.02);
    }
    .kpi-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 12px;
    }
    .kpi-title {
        font-size: 0.8125rem;
        color: #64748b;
        font-weight: 500;
    }
    .kpi-value {
        font-size: 1.875rem;
        font-weight: 800;
        color: #0f172a;
        line-height: 1.1;
    }
    .customer-cell {
        display: flex;
        align-items: center;
        gap: 12px;
    }
    .customer-avatar {
        width: 32px;
        height: 32px;
        border-radius: 50%;
        object-fit: cover;
    }
    @media (max-width: 1024px) {
        .kpi-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }
    @media (max-width: 640px) {
        .kpi-grid {
            grid-template-columns: 1fr;
        }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ShopContent" runat="server">
    <!-- Header -->
    <div class="overview-header">
        <div>
            <h1 class="page-title">Store Overview</h1>
            <p class="page-subtitle">Welcome back, <asp:Literal ID="litShopOwnerGreeting" runat="server">Store Owner</asp:Literal>. Here's what's happening with your store today.</p>
        </div>

<%--        <div style="display: flex; align-items: center; gap: 12px;">
            <button type="button" class="btn btn-secondary btn-sm" style="border-radius: 8px; height: 38px;">
                <span>📅 Last 30 Days</span>
            </button>
            <asp:Button ID="btnExportReport" runat="server" Text="Export Report" CssClass="btn btn-primary btn-sm" style="border-radius: 8px; height: 38px; background-color: #166534;" OnClick="btnExportReport_Click" />
        </div>--%>
    </div>

    <!-- Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert-success">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
        <asp:Label ID="lblAlert" runat="server"></asp:Label>
    </asp:Panel>

    <!-- 4 KPI Cards -->
    <div class="kpi-grid">
        <!-- 1. Total Sales -->
        <div class="kpi-card">
            <div class="kpi-header">
                <span class="kpi-title">Total Sales</span>
            </div>
            <div class="kpi-value">₹<asp:Literal ID="litTotalSales" runat="server">0.00</asp:Literal></div>
        </div>

        <!-- 2. Total Orders -->
        <div class="kpi-card">
            <div class="kpi-header">
                <span class="kpi-title">Total Orders</span>
            </div>
            <div class="kpi-value"><asp:Literal ID="litTotalOrders" runat="server">0</asp:Literal></div>
        </div>

        <!-- 3. New Customers -->
        <div class="kpi-card">
            <div class="kpi-header">
                <span class="kpi-title">New Customers</span>
            </div>
            <div class="kpi-value"><asp:Literal ID="litNewCustomers" runat="server">0</asp:Literal></div>
        </div>

        <!-- 4. Low Stock Alerts -->
        <div class="kpi-card">
            <div class="kpi-header">
                <span class="kpi-title">Low Stock Alerts</span>
            </div>
            <div class="kpi-value" style="color: #0f172a;"><asp:Literal ID="litLowStockAlerts" runat="server">0</asp:Literal> Items</div>
        </div>
    </div>

    <!-- Recent Orders Section -->
    <div class="card" style="padding: 24px;">
        <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 20px;">
            <h2 style="font-size: 1.125rem; font-weight: 700; color: #0f172a;">Recent Orders</h2>
            <a href="/Shop/Orders.aspx" style="color: #64748b; font-size: 0.875rem; font-weight: 600;">Manage Orders</a>
        </div>

        <div class="table-container" style="box-shadow: none; border: none;">
            <table class="data-table">
                <thead>
                    <tr>
                        <th>ORDER ID</th>
                        <th>CUSTOMER</th>
                        <th>DATE</th>
                        <th>AMOUNT</th>
                        <th>STATUS</th>
<%--                        <th>ACTION</th>--%>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRecentOrders" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td style="font-weight: 600; color: #0f172a;"><a href='/Shop/OrderDetails.aspx?id=<%# Eval("OrderId") %>' style="color: inherit; text-decoration: none;"><%# Eval("OrderId") %></a></td>
                                <td>
                                    <div class="customer-cell">
                                        <img src='<%# Eval("CustomerAvatar") %>' alt="Customer" class="customer-avatar" />
                                        <span style="font-weight: 600;"><%# Eval("CustomerName") %></span>
                                    </div>
                                </td>
                                <td style="color: #64748b;"><%# Eval("DateFormatted") %></td>
                                <td style="font-weight: 600;">₹<%# Eval("TotalAmount", "{0:N2}") %></td>
                                <td><span class="badge badge-gray" style="font-size: 0.6875rem;"><%# Eval("OrderStatus") %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>

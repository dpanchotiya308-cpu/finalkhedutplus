<%@ Page Title="About AgroShop Portal" Language="C#" MasterPageFile="~/MasterPages/Shop.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="KhedutPlus.Shop.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ShopHead" runat="server">
<style>
    .about-portal-header {
        background: linear-gradient(135deg, #f0fdf4 0%, #ecfdf5 100%);
        border: 1px solid #bbf7d0;
        border-radius: 16px;
        padding: 32px 28px;
        margin-bottom: 28px;
        position: relative;
        overflow: hidden;
    }
    .about-portal-header::after {
        content: "🏪";
        position: absolute;
        right: 24px;
        bottom: 10px;
        font-size: 5rem;
        opacity: 0.15;
    }
    .portal-role-grid {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 24px;
        margin-bottom: 32px;
    }
    .portal-role-card {
        background-color: #ffffff;
        border: 1px solid #e2e8f0;
        border-radius: 16px;
        padding: 28px;
        box-shadow: 0 2px 4px rgba(0,0,0,0.02);
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        transition: transform 0.2s, box-shadow 0.2s;
    }
    .portal-role-card:hover {
        transform: translateY(-2px);
        box-shadow: 0 8px 16px -4px rgba(0,0,0,0.06);
    }
    .role-icon-box {
        width: 50px;
        height: 50px;
        border-radius: 12px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.6rem;
        margin-bottom: 16px;
    }
    .stats-strip {
        background: linear-gradient(135deg, #14532d 0%, #166534 100%);
        color: #ffffff;
        border-radius: 16px;
        padding: 32px 24px;
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 20px;
        text-align: center;
        margin-bottom: 32px;
        box-shadow: 0 4px 12px rgba(22, 101, 52, 0.15);
    }
    .stat-number {
        font-size: 2rem;
        font-weight: 800;
        color: #86efac;
        margin-bottom: 4px;
    }
    .stat-label {
        font-size: 0.8125rem;
        color: #cbd5e1;
        font-weight: 500;
    }
    .values-grid {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 20px;
        margin-bottom: 32px;
    }
    .value-card {
        background-color: #ffffff;
        border: 1px solid #e2e8f0;
        border-radius: 14px;
        padding: 24px;
        box-shadow: 0 2px 4px rgba(0,0,0,0.02);
    }
    @media (max-width: 900px) {
        .portal-role-grid { grid-template-columns: 1fr; }
        .stats-strip { grid-template-columns: repeat(2, 1fr); }
        .values-grid { grid-template-columns: 1fr; }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ShopContent" runat="server">
    <!-- Header Banner -->
    <div class="about-portal-header">
        <span class="badge" style="background-color: #dcfce7; color: #166534; font-weight: 700; margin-bottom: 12px; display: inline-block;">
            <asp:Literal ID="litHeaderBadge" runat="server">🏪 AGROSHOP PORTAL • એગ્રો સેન્ટર મેનેજમેન્ટ</asp:Literal>
        </span>
        <h1 style="font-size: 1.85rem; font-weight: 800; color: #0f172a; margin-bottom: 10px;">
            <asp:Literal ID="litMainHeading" runat="server">Empowering Certified Agro Retailers &amp; Input Suppliers</asp:Literal>
        </h1>
        <p style="color: #475569; font-size: 0.9375rem; line-height: 1.6; max-width: 820px; margin: 0 0 16px 0;">
            <asp:Literal ID="litMainDescription" runat="server">KhedutPlus AgroShop Management Portal connects certified fertilizer, seed, and pesticide dealers directly with registered farmers in their district — streamlining inventory management, order processing, and stock updates.</asp:Literal>
        </p>
        <div style="display: flex; gap: 12px; flex-wrap: wrap;">
            <a href="/Shop/Contact.aspx" class="btn btn-primary" style="background-color: #166534; padding: 9px 20px; font-weight: 600; font-size: 0.875rem; text-decoration: none;">Contact Support / સંપર્ક કરો</a>
            <a href="/Shop/Dashboard.aspx" class="btn btn-secondary" style="padding: 9px 20px; font-weight: 600; font-size: 0.875rem; text-decoration: none;">Go to Shop Dashboard</a>
        </div>
    </div>

    <!-- Dual Role Portals Gateway -->
    <div class="portal-role-grid">
        <!-- Agro Store Gateway -->
        <div class="portal-role-card" style="border-top: 4px solid #0284c7;">
            <div>
                <div class="role-icon-box" style="background-color: #e0f2fe; color: #0284c7;">🏪</div>
                <h2 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin-bottom: 8px;">
                    <asp:Literal ID="litShopTitle" runat="server">For AgroStore Owners (એગ્રો વેપારીઓ માટે)</asp:Literal>
                </h2>
                <p style="color: #64748b; font-size: 0.875rem; line-height: 1.6; margin-bottom: 16px;">
                    <asp:Literal ID="litShopDesc" runat="server">Manage your agro-input inventory, log warehouse stock replenishment, maintain transparent customer farmer records, and process orders smoothly with zero complex software.</asp:Literal>
                </p>
                <ul style="color: #334155; font-size: 0.8125rem; line-height: 1.8; margin-bottom: 20px; padding-left: 20px;">
                    <li>Real-time inventory and SKU level stock tracking</li>
                    <li>Stock movement logs (Restock, Sales, Adjustments)</li>
                    <li>Customer records &amp; purchasing history management</li>
                    <li>Fulfillment status: Pending, Delivered, or Cancelled</li>
                </ul>
            </div>
            <div>
                <a href="/Shop/Inventory.aspx" class="btn btn-primary" style="background-color: #0284c7; width: 100%; text-align: center; display: block; text-decoration: none; font-weight: 600; font-size: 0.875rem; padding: 10px;">
                    Manage Inventory &rarr;
                </a>
            </div>
        </div>

        <!-- Farmer Gateway -->
        <div class="portal-role-card" style="border-top: 4px solid #16a34a;">
            <div>
                <div class="role-icon-box" style="background-color: #dcfce7; color: #166534;">🌾</div>
                <h2 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin-bottom: 8px;">
                    <asp:Literal ID="litFarmerTitle" runat="server">For Farmers (ખેડૂતો માટે)</asp:Literal>
                </h2>
                <p style="color: #64748b; font-size: 0.875rem; line-height: 1.6; margin-bottom: 16px;">
                    <asp:Literal ID="litFarmerDesc" runat="server">Farmers in your district can discover your store, check active fertilizer stock, view prices, and contact your store directly through KhedutPlus.</asp:Literal>
                </p>
                <ul style="color: #334155; font-size: 0.8125rem; line-height: 1.8; margin-bottom: 20px; padding-left: 20px;">
                    <li>Direct store listing on district map</li>
                    <li>Transparent subsidy product pricing</li>
                    <li>Fast customer communication &amp; order confirmation</li>
                    <li>Building long-term farmer trust</li>
                </ul>
            </div>
            <div>
                <a href="/Shop/Orders.aspx" class="btn btn-primary" style="background-color: #166534; width: 100%; text-align: center; display: block; text-decoration: none; font-weight: 600; font-size: 0.875rem; padding: 10px;">
                    View Farmer Orders &rarr;
                </a>
            </div>
        </div>
    </div>

    <!-- Stats Strip -->
    <div class="stats-strip">
        <div>
            <div class="stat-number"><asp:Literal ID="litStat1Num" runat="server">5</asp:Literal></div>
            <div class="stat-label"><asp:Literal ID="litStat1Lbl" runat="server">Registered Agro Stores</asp:Literal></div>
        </div>
        <div>
            <div class="stat-number"><asp:Literal ID="litStat2Num" runat="server">10</asp:Literal></div>
            <div class="stat-label"><asp:Literal ID="litStat2Lbl" runat="server">Farmer Customers Reached</asp:Literal></div>
        </div>
        <div>
            <div class="stat-number"><asp:Literal ID="litStat3Num" runat="server">15</asp:Literal></div>
            <div class="stat-label"><asp:Literal ID="litStat3Lbl" runat="server">Monthly Stock Orders</asp:Literal></div>
        </div>
        <div>
            <div class="stat-number"><asp:Literal ID="litStat4Num" runat="server">100%</asp:Literal></div>
            <div class="stat-label"><asp:Literal ID="litStat4Lbl" runat="server">Certified Input Products</asp:Literal></div>
        </div>
    </div>

    <!-- Core Commitments Section -->
    <div style="margin-bottom: 16px;">
        <h2 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin-bottom: 4px;">Merchant Benefits</h2>
        <p style="color: #64748b; font-size: 0.875rem; margin-bottom: 18px;">Designed to simplify daily shop operations and boost agricultural retailer growth.</p>
    </div>

    <div class="values-grid">
        <div class="value-card">
            <div style="font-size: 1.5rem; margin-bottom: 10px;">📦</div>
            <h3 style="font-size: 1rem; font-weight: 700; color: #0f172a; margin-bottom: 8px;">Seamless Inventory Control</h3>
            <p style="color: #64748b; font-size: 0.8125rem; line-height: 1.6; margin: 0;">
                Add new products, update prices, and track stock levels in real time with automated low-stock warnings.
            </p>
        </div>

        <div class="value-card">
            <div style="font-size: 1.5rem; margin-bottom: 10px;">🛡️</div>
            <h3 style="font-size: 1rem; font-weight: 700; color: #0f172a; margin-bottom: 8px;">Authentic License Compliance</h3>
            <p style="color: #64748b; font-size: 0.8125rem; line-height: 1.6; margin: 0;">
                Connect only with verified government licenses, ensuring transparent distribution of subsidized fertilizers and certified seeds.
            </p>
        </div>

        <div class="value-card">
            <div style="font-size: 1.5rem; margin-bottom: 10px;">📊</div>
            <h3 style="font-size: 1rem; font-weight: 700; color: #0f172a; margin-bottom: 8px;">Customer History & Records</h3>
            <p style="color: #64748b; font-size: 0.8125rem; line-height: 1.6; margin: 0;">
                Maintain detailed farmer records, past transactions, outstanding balances, and credit details easily.
            </p>
        </div>
    </div>

    <!-- Helpline Strip -->
    <div class="card" style="background-color: #f8fafc; border: 1px solid #e2e8f0; padding: 24px 28px; display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
        <div>
            <h3 style="font-size: 1.1rem; font-weight: 700; color: #0f172a; margin-bottom: 4px;">
                <asp:Literal ID="litHelplineTitle" runat="server">Need merchant support or technical help?</asp:Literal>
            </h3>
            <p style="color: #64748b; font-size: 0.8125rem; margin: 0;">
                <asp:Literal ID="litHelplineDesc" runat="server">Our retailer helpdesk is available 6 days a week to support your store operations.</asp:Literal>
            </p>
        </div>
        <div style="display: flex; gap: 10px;">
            <a href="/Shop/Contact.aspx" class="btn btn-primary" style="background-color: #166534; font-weight: 600; padding: 9px 20px; font-size: 0.875rem; text-decoration: none;">Contact Helpdesk</a>
            <asp:HyperLink ID="lnkHelplinePhone" runat="server" CssClass="btn btn-secondary" style="font-weight: 600; padding: 9px 20px; font-size: 0.875rem; text-decoration: none;" NavigateUrl="tel:+919601104603">
                <asp:Literal ID="litHelplinePhone" runat="server">📞 +91 96011 04603</asp:Literal>
            </asp:HyperLink>
        </div>
    </div>
</asp:Content>

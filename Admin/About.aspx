<%@ Page Title="About KhedutPlus & Content Manager" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="KhedutPlus.Admin.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminHead" runat="server">
<style>
    .about-card {
        background: #ffffff;
        border: 1px solid #e2e8f0;
        border-radius: 12px;
        padding: 28px 32px;
        margin-bottom: 24px;
    }
    .form-group {
        margin-bottom: 18px;
    }
    .form-label {
        display: block;
        font-weight: 600;
        color: #374151;
        font-size: 0.875rem;
        margin-bottom: 6px;
    }
    .form-input, .form-textarea {
        width: 100%;
        border: 1px solid #d1d5db;
        border-radius: 8px;
        padding: 10px 14px;
        font-size: 0.875rem;
        color: #0f172a;
        box-sizing: border-box;
    }
    .form-textarea { resize: vertical; }
    .grid-2 {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 20px;
    }
    .grid-4 {
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 16px;
    }
    .mission-card {
        background: #ffffff;
        border: 1px solid #e2e8f0;
        border-left: 5px solid #166534;
        border-radius: 0 12px 12px 0;
        padding: 24px 28px;
        margin-bottom: 24px;
    }
    .kpi-grid {
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 20px;
        margin-bottom: 24px;
    }
    .kpi-card {
        background: #ffffff;
        border: 1px solid #e2e8f0;
        border-radius: 12px;
        padding: 24px 20px;
        text-align: center;
    }
    .kpi-value {
        font-size: 2rem;
        font-weight: 700;
        color: #166534;
    }
    .kpi-label {
        font-size: 0.8125rem;
        color: #64748b;
        margin-top: 4px;
    }
    @media(max-width:900px) {
        .grid-2, .grid-4 { grid-template-columns: 1fr; }
        .kpi-grid { grid-template-columns: repeat(2,1fr); }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminPageTitle" runat="server">About Us &amp; Page Content Manager</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="AdminPageSubtitle" runat="server">Manage live public About Us page content, platform mission, and system details.</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- Success Message -->
    <asp:Panel ID="pnlAboutSuccess" runat="server" Visible="false">
        <div style="background-color:#f0fdf4;border:1px solid #bbf7d0;border-radius:8px;padding:14px 20px;margin-bottom:24px;color:#166534;font-weight:600;display:flex;align-items:center;gap:10px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
            <span>User 'About Us' page content updated successfully in database!</span>
        </div>
    </asp:Panel>

    <!-- Content Editor Card for Public About.aspx -->
    <div class="about-card" style="border: 2px solid #bbf7d0;">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; padding-bottom: 12px; border-bottom: 1px solid #f1f5f9; flex-wrap: wrap; gap: 12px;">
            <div>
                <h3 style="font-size: 1.15rem; font-weight: 700; color: #166534; margin: 0;">
                    ✏️ Edit User 'About Us' Page Content (Dynamic CMS)
                </h3>
                <p style="font-size: 0.8125rem; color: #64748b; margin: 4px 0 0 0;">
                    Changes saved here are stored in the SQL Server database and update the public <code>/About.aspx</code> page immediately.
                </p>
            </div>
            <div>
                <a href="/About.aspx" target="_blank" class="btn btn-secondary" style="font-size: 0.8125rem; padding: 7px 16px; text-decoration: none;">
                    👁️ View Live Page ↗
                </a>
            </div>
        </div>

        <!-- Banner & Header Section -->
        <div style="font-size: 0.8rem; font-weight: 700; text-transform: uppercase; color: #166534; letter-spacing: 0.05em; margin-bottom: 12px;">
            1. HEADER BANNER SECTION
        </div>
        <div class="grid-2">
            <div class="form-group">
                <label class="form-label">Banner Badge Text</label>
                <asp:TextBox ID="txtHeaderBadge" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
            <div class="form-group">
                <label class="form-label">Main Heading</label>
                <asp:TextBox ID="txtMainHeading" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
        </div>
        <div class="form-group">
            <label class="form-label">Main Description</label>
            <asp:TextBox ID="txtMainDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-input form-textarea"></asp:TextBox>
        </div>

        <hr style="border: none; border-top: 1px solid #f1f5f9; margin: 24px 0;" />

        <!-- Portals Section -->
        <div style="font-size: 0.8rem; font-weight: 700; text-transform: uppercase; color: #166534; letter-spacing: 0.05em; margin-bottom: 12px;">
            2. PORTAL INTRODUCTIONS (FARMER &amp; AGRO SHOP)
        </div>
        <div class="grid-2">
            <div style="background:#f8fafc; padding:16px; border-radius:10px; border:1px solid #e2e8f0;">
                <div class="form-group">
                    <label class="form-label">🌾 Farmer Card Title</label>
                    <asp:TextBox ID="txtFarmerTitle" runat="server" CssClass="form-input"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label">Farmer Description</label>
                    <asp:TextBox ID="txtFarmerDesc" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-input form-textarea"></asp:TextBox>
                </div>
            </div>

            <div style="background:#f8fafc; padding:16px; border-radius:10px; border:1px solid #e2e8f0;">
                <div class="form-group">
                    <label class="form-label">🏪 Agro Store Card Title</label>
                    <asp:TextBox ID="txtShopTitle" runat="server" CssClass="form-input"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label">Agro Store Description</label>
                    <asp:TextBox ID="txtShopDesc" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-input form-textarea"></asp:TextBox>
                </div>
            </div>
        </div>

        <hr style="border: none; border-top: 1px solid #f1f5f9; margin: 24px 0;" />

        <!-- Platform Highlight Numbers -->
        <div style="font-size: 0.8rem; font-weight: 700; text-transform: uppercase; color: #166534; letter-spacing: 0.05em; margin-bottom: 12px;">
            3. PLATFORM HIGHLIGHT METRICS (STATS STRIP)
        </div>
        <div class="grid-4">
            <div style="background:#f8fafc; padding:12px; border-radius:8px;">
                <label class="form-label">Stat 1 Value</label>
                <asp:TextBox ID="txtStat1Num" runat="server" CssClass="form-input" style="margin-bottom:8px;"></asp:TextBox>
                <label class="form-label">Stat 1 Label</label>
                <asp:TextBox ID="txtStat1Lbl" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
            <div style="background:#f8fafc; padding:12px; border-radius:8px;">
                <label class="form-label">Stat 2 Value</label>
                <asp:TextBox ID="txtStat2Num" runat="server" CssClass="form-input" style="margin-bottom:8px;"></asp:TextBox>
                <label class="form-label">Stat 2 Label</label>
                <asp:TextBox ID="txtStat2Lbl" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
            <div style="background:#f8fafc; padding:12px; border-radius:8px;">
                <label class="form-label">Stat 3 Value</label>
                <asp:TextBox ID="txtStat3Num" runat="server" CssClass="form-input" style="margin-bottom:8px;"></asp:TextBox>
                <label class="form-label">Stat 3 Label</label>
                <asp:TextBox ID="txtStat3Lbl" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
            <div style="background:#f8fafc; padding:12px; border-radius:8px;">
                <label class="form-label">Stat 4 Value</label>
                <asp:TextBox ID="txtStat4Num" runat="server" CssClass="form-input" style="margin-bottom:8px;"></asp:TextBox>
                <label class="form-label">Stat 4 Label</label>
                <asp:TextBox ID="txtStat4Lbl" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
        </div>

        <hr style="border: none; border-top: 1px solid #f1f5f9; margin: 24px 0;" />

        <!-- Helpline Section -->
        <div style="font-size: 0.8rem; font-weight: 700; text-transform: uppercase; color: #166534; letter-spacing: 0.05em; margin-bottom: 12px;">
            4. HELPLINE &amp; CONTACT INFORMATION
        </div>
        <div class="grid-2">
            <div class="form-group">
                <label class="form-label">Helpline Card Title</label>
                <asp:TextBox ID="txtHelplineTitle" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
            <div class="form-group">
                <label class="form-label">Helpline Phone Number</label>
                <asp:TextBox ID="txtHelplinePhone" runat="server" CssClass="form-input"></asp:TextBox>
            </div>
        </div>
        <div class="form-group">
            <label class="form-label">Helpline Subtitle / Location Text</label>
            <asp:TextBox ID="txtHelplineDesc" runat="server" CssClass="form-input"></asp:TextBox>
        </div>

        <div style="margin-top: 24px; display: flex; gap: 12px; align-items: center;">
            <asp:Button ID="btnSaveAbout" runat="server" Text="💾 Save &amp; Update About Us Page" OnClick="btnSaveAbout_Click"
                CssClass="btn btn-primary" style="background-color: #166534; color: #ffffff; padding: 11px 32px; border-radius: 8px; font-weight: 700; font-size: 0.9375rem;" />
        </div>
    </div>

    <!-- Stats KPI Grid (Live Platform Counters) -->
    <h3 style="font-size: 0.875rem; font-weight: 700; text-transform: uppercase; color: #94a3b8; letter-spacing: 0.05em; margin-bottom: 16px;">LIVE DATABASE COUNTERS</h3>
    <div class="kpi-grid">
        <div class="kpi-card">
            <div class="kpi-value">
                <asp:Label ID="lblFarmerCount" runat="server">0</asp:Label>
            </div>
            <div class="kpi-label">Total Farmers</div>
        </div>
        <div class="kpi-card">
            <div class="kpi-value">
                <asp:Label ID="lblShopCount" runat="server">0</asp:Label>
            </div>
            <div class="kpi-label">AgroShops</div>
        </div>
        <div class="kpi-card">
            <div class="kpi-value">
                <asp:Label ID="lblProductCount" runat="server">0</asp:Label>
            </div>
            <div class="kpi-label">Products Listed</div>
        </div>
        <div class="kpi-card">
            <div class="kpi-value">
                <asp:Label ID="lblSchemeCount" runat="server">0</asp:Label>
            </div>
            <div class="kpi-label">Active Schemes</div>
        </div>
    </div>

    <!-- Contact / Developer Info -->
    <div class="about-card">
        <h3 style="font-size: 1rem; font-weight: 700; color: #0f172a; margin-bottom: 16px;">📞 Developer &amp; Administrative Contact</h3>
        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px; font-size: 0.9rem; color: #475569;">
            <div>
                <div style="font-weight: 600; color: #0f172a; margin-bottom: 4px;">System Administrator</div>
                <div>Sanjay Patel &amp; IT Administration Team</div>
                <div>admin@khedutplus.in</div>
                <div>+91 96011 04603</div>
            </div>
            <div>
                <div style="font-weight: 600; color: #0f172a; margin-bottom: 4px;">Organisation</div>
                <div>Department of Agriculture, Gujarat</div>
                <div>Gandhinagar, Gujarat — 382010</div>
                <div><a href="https://agri.gujarat.gov.in/" target="_blank" style="color:#166534;">agri.gujarat.gov.in</a></div>
            </div>
        </div>
    </div>

</asp:Content>

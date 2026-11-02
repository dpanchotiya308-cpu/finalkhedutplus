<%@ Page Title="Manage Agro Shops" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AgroShops.aspx.cs" Inherits="KhedutPlus.Admin.AgroShops" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminHead" runat="server">
<style>
    .verification-verified {
        color: #16a34a;
        font-weight: 600;
        display: inline-flex;
        align-items: center;
        gap: 6px;
    }
    .verification-pending {
        color: #ea580c;
        font-weight: 600;
        display: inline-flex;
        align-items: center;
        gap: 6px;
    }
    .modal-overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(15, 23, 42, 0.6);
        backdrop-filter: blur(4px);
        display: flex;
        align-items: center;
        justify-content: center;
        z-index: 9999;
        padding: 20px;
    }
    .modal-card {
        background-color: #ffffff;
        border-radius: 16px;
        width: 100%;
        max-width: 580px;
        max-height: 90vh;
        overflow-y: auto;
        box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
        padding: 28px;
    }
    .modal-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 20px;
        padding-bottom: 14px;
        border-bottom: 1px solid #e2e8f0;
    }
    .grid-2col {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 16px;
    }
    @media (max-width: 640px) {
        .grid-2col { grid-template-columns: 1fr; }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminPageTitle" runat="server">Manage Agro Shops</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="AdminPageSubtitle" runat="server">Inspect vendor certificates, moderate chemical licenses, and review current inventory lists.</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="AdminContent" runat="server">
    <!-- Controls Row -->
    <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px; margin-bottom: 24px;">
        <div class="search-box" style="max-width: 440px;">
            <svg class="search-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
            <asp:TextBox ID="txtSearchShops" runat="server" CssClass="form-control" placeholder="Search agro shop or owner name..." AutoPostBack="true" OnTextChanged="FilterShops_Changed"></asp:TextBox>
        </div>

        <div>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="width: auto; height: 40px; padding: 6px 14px;" AutoPostBack="true" OnSelectedIndexChanged="FilterShops_Changed">
                <asp:ListItem Value="All" Text="Status: All Status" Selected="True" />
                <asp:ListItem Value="Verified" Text="Status: Verified" />
                <asp:ListItem Value="Pending" Text="Status: Pending" />
            </asp:DropDownList>
        </div>
    </div>

    <!-- Alert -->
    <asp:Panel ID="pnlShopAlert" runat="server" Visible="false" CssClass="alert-success">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
        <asp:Label ID="lblShopAlert" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Table -->
    <div class="table-container">
        <table class="data-table">
            <thead>
                <tr>
                    <th>Shop Name</th>
                    <th>Owner</th>
                    <th>Location</th>
                    <th>Verification</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptShops" runat="server" OnItemCommand="rptShops_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <div style="display: flex; align-items: center; gap: 12px;">
                                    <img src='<%# Eval("AvatarUrl") %>' alt='<%# Eval("Name") %>' style="width: 36px; height: 36px; border-radius: 8px; object-fit: cover;" onerror="this.onerror=null;this.src='/Images/stores/kisan_agro.jpg';" />
                                    <span style="font-weight: 600; color: #0f172a;"><%# Eval("Name") %></span>
                                </div>
                            </td>
                            <td style="color: #475569;"><%# Eval("Owner") %></td>
                            <td style="color: #64748b;"><%# Eval("Location") %></td>
                            <td>
                                <span class='<%# (Eval("Verification") as string) == "Verified" ? "verification-verified" : "verification-pending" %>'>
                                    ● <%# Eval("Verification") %>
                                </span>
                            </td>
                            <td>
                                <div style="display: flex; align-items: center; gap: 8px;">
                                    <asp:LinkButton ID="btnViewShop" runat="server" CommandName="ViewShop" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #166534; font-weight: 600; font-size: 0.75rem;">
                                        View
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnVerifyShop" runat="server" CommandName="ToggleVerification" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style='<%# (Eval("Verification") as string) == "Verified" ? "padding: 4px 10px; color: #d97706; font-weight: 600; font-size: 0.75rem;" : "background-color: #166534; color: #ffffff; padding: 4px 10px; border-radius: 6px; font-weight: 600; font-size: 0.75rem;" %>'>
                                        <%# (Eval("Verification") as string) == "Verified" ? "Revoke" : "Approve" %>
                                    </asp:LinkButton>
                                    <a href="/Admin/Products.aspx" class="btn btn-secondary btn-sm" style="padding: 4px 10px; border-radius: 6px; font-size: 0.75rem; color: #334155;">
                                        Products
                                    </a>
                                    <asp:LinkButton ID="btnDeleteShop" runat="server" CommandName="DeleteShop" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #dc2626; font-weight: 600; font-size: 0.75rem;" OnClientClick="return confirm('Are you sure you want to remove this agro shop?');">
                                        Delete
                                    </asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>

        <div class="table-pagination">
            <div>Showing agro shops list</div>
            <div class="pagination-controls">
                <span class="page-btn active">1</span>
            </div>
        </div>
    </div>

    <!-- Shop Details Modal Overlay -->
    <asp:Panel ID="pnlShopModal" runat="server" Visible="false" CssClass="modal-overlay">
        <div class="modal-card">
            <div class="modal-header">
                <h3 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin: 0;">
                    Agro Shop Details
                </h3>
                <asp:Button ID="btnCloseShopModal" runat="server" Text="✕" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseShopModal_Click" style="border: none; font-size: 1.1rem; padding: 2px 8px;" />
            </div>

            <div style="display: flex; align-items: center; gap: 16px; margin-bottom: 20px; padding-bottom: 16px; border-bottom: 1px solid #f1f5f9;">
                <asp:Image ID="imgModalShopAvatar" runat="server" style="width: 60px; height: 60px; border-radius: 10px; object-fit: cover; border: 2px solid #166534;" />
                <div>
                    <h4 style="font-size: 1.125rem; font-weight: 700; color: #0f172a; margin: 0 0 4px 0;">
                        <asp:Label ID="lblModalShopName" runat="server"></asp:Label>
                    </h4>
                    <span id="lblModalShopVerBadge" runat="server" class="verification-verified">
                        ● <asp:Label ID="lblModalShopVerification" runat="server"></asp:Label>
                    </span>
                </div>
            </div>

            <div class="grid-2col" style="margin-bottom: 16px;">
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">SHOP OWNER</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalShopOwner" runat="server"></asp:Label>
                    </div>
                </div>
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">LOCATION</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalShopLocation" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="grid-2col" style="margin-bottom: 24px;">
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">LICENSE STATUS</div>
                    <div style="font-weight: 600; color: #166534; margin-top: 2px;">
                        Verified Chemical & Seed Dealer
                    </div>
                </div>
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">OPERATION STATUS</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        Active & In Stock
                    </div>
                </div>
            </div>

            <div style="display: flex; justify-content: flex-end; gap: 12px;">
                <asp:Button ID="btnCloseShopModalBtn" runat="server" Text="Close" CssClass="btn btn-secondary" OnClick="btnCloseShopModal_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

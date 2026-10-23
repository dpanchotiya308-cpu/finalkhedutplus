<%@ Page Title="Manage Farmers" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Farmers.aspx.cs" Inherits="KhedutPlus.Admin.Farmers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminHead" runat="server">
<style>
    .status-badge-active {
        background-color: #dcfce7;
        color: #166534;
        font-weight: 700;
        padding: 4px 10px;
        border-radius: 9999px;
        font-size: 0.75rem;
        display: inline-flex;
        align-items: center;
        gap: 5px;
    }
    .status-badge-blocked {
        background-color: #fee2e2;
        color: #991b1b;
        font-weight: 700;
        padding: 4px 10px;
        border-radius: 9999px;
        font-size: 0.75rem;
        display: inline-flex;
        align-items: center;
        gap: 5px;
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

<asp:Content ID="Content2" ContentPlaceHolderID="AdminPageTitle" runat="server">Manage Farmers</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="AdminPageSubtitle" runat="server">Verify identity, review locations, update active statuses, or block unauthorized accounts.</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="AdminContent" runat="server">
    <!-- Controls Row -->
    <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px; margin-bottom: 24px;">
        <div class="search-box" style="max-width: 440px;">
            <svg class="search-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
            <asp:TextBox ID="txtSearchFarmers" runat="server" CssClass="form-control" placeholder="Search farmers by name, district, or mobile..." AutoPostBack="true" OnTextChanged="FilterFarmers_Changed"></asp:TextBox>
        </div>

        <div style="display: flex; align-items: center; gap: 12px; flex-wrap: wrap;">
            <asp:DropDownList ID="ddlDistrictFilter" runat="server" CssClass="form-control" style="width: auto; height: 40px; padding: 6px 14px;" AutoPostBack="true" OnSelectedIndexChanged="FilterFarmers_Changed">
                <asp:ListItem Value="All" Text="District: All" Selected="True" />
                <asp:ListItem Value="Anand" Text="District: Anand" />
                <asp:ListItem Value="Mehsana" Text="District: Mehsana" />
                <asp:ListItem Value="Rajkot" Text="District: Rajkot" />
                <asp:ListItem Value="Kutch" Text="District: Kutch" />
            </asp:DropDownList>

            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="width: auto; height: 40px; padding: 6px 14px;" AutoPostBack="true" OnSelectedIndexChanged="FilterFarmers_Changed">
                <asp:ListItem Value="All" Text="Status: All" />
                <asp:ListItem Value="Active" Text="Status: Active" Selected="True" />
                <asp:ListItem Value="Blocked" Text="Status: Blocked" />
            </asp:DropDownList>

            <asp:Button ID="btnExportFarmers" runat="server" Text="Export" CssClass="btn btn-primary" style="background-color: #166534; padding: 9px 20px; border-radius: 8px;" OnClick="btnExportFarmers_Click" />
        </div>
    </div>

    <!-- Alert -->
    <asp:Panel ID="pnlFarmerAlert" runat="server" Visible="false" CssClass="alert-success">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
        <asp:Label ID="lblFarmerAlert" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Farmers Table -->
    <div class="table-container">
        <table class="data-table">
            <thead>
                <tr>
                    <th>Farmer Name</th>
                    <th>Location</th>
                    <th>Contact Number</th>
                    <th>Registered Date</th>
                    <th>Status</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptFarmers" runat="server" OnItemCommand="rptFarmers_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <div style="display: flex; align-items: center; gap: 12px;">
                                    <img src='<%# Eval("AvatarUrl") %>' alt='<%# Eval("Name") %>' style="width: 36px; height: 36px; border-radius: 50%; object-fit: cover;" onerror="this.onerror=null;this.src='/Images/avatars/raju_patel.jpg';" />
                                    <span style="font-weight: 600; color: #0f172a;"><%# Eval("Name") %></span>
                                </div>
                            </td>
                            <td style="color: #64748b;"><%# Eval("Location") %></td>
                            <td style="color: #475569; font-weight: 500;"><%# Eval("ContactNumber") %></td>
                            <td style="color: #64748b;"><%# Eval("RegisteredDate") %></td>
                            <td>
                                <span class='<%# (Eval("Status") as string) == "Active" ? "status-badge-active" : "status-badge-blocked" %>'>
                                    ● <%# Eval("Status") %>
                                </span>
                            </td>
                            <td>
                                <div style="display: flex; gap: 8px; align-items: center;">
                                    <asp:LinkButton ID="btnView" runat="server" CommandName="ViewFarmer" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #166534; font-weight: 600; font-size: 0.75rem;">
                                        View
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnToggleStatus" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style='<%# (Eval("Status") as string) == "Active" ? "padding: 4px 10px; color: #d97706; font-weight: 600; font-size: 0.75rem;" : "padding: 4px 10px; color: #16a34a; font-weight: 600; font-size: 0.75rem;" %>'>
                                        <%# (Eval("Status") as string) == "Active" ? "Block" : "Activate" %>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDeleteFarmer" runat="server" CommandName="DeleteFarmer" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #dc2626; font-weight: 600; font-size: 0.75rem;" OnClientClick="return confirm('Are you sure you want to remove this farmer account?');">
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
            <div>Showing registered farmers list</div>
            <div class="pagination-controls">
                <span class="page-btn active">1</span>
            </div>
        </div>
    </div>

    <!-- Farmer Details Modal Overlay -->
    <asp:Panel ID="pnlFarmerModal" runat="server" Visible="false" CssClass="modal-overlay">
        <div class="modal-card">
            <div class="modal-header">
                <h3 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin: 0;">
                    Farmer Profile Details
                </h3>
                <asp:Button ID="btnCloseFarmerModal" runat="server" Text="✕" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseFarmerModal_Click" style="border: none; font-size: 1.1rem; padding: 2px 8px;" />
            </div>

            <div style="display: flex; align-items: center; gap: 16px; margin-bottom: 20px; padding-bottom: 16px; border-bottom: 1px solid #f1f5f9;">
                <asp:Image ID="imgModalFarmerAvatar" runat="server" style="width: 60px; height: 60px; border-radius: 50%; object-fit: cover; border: 2px solid #166534;" />
                <div>
                    <h4 style="font-size: 1.125rem; font-weight: 700; color: #0f172a; margin: 0 0 4px 0;">
                        <asp:Label ID="lblModalFarmerName" runat="server"></asp:Label>
                    </h4>
                    <span id="lblModalFarmerStatusBadge" runat="server" class="status-badge-active">
                        <asp:Label ID="lblModalFarmerStatus" runat="server"></asp:Label>
                    </span>
                </div>
            </div>

            <div class="grid-2col" style="margin-bottom: 16px;">
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">LOCATION</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalFarmerLocation" runat="server"></asp:Label>
                    </div>
                </div>
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">CONTACT NUMBER</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalFarmerContact" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="grid-2col" style="margin-bottom: 24px;">
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">REGISTRATION DATE</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalFarmerRegisteredDate" runat="server"></asp:Label>
                    </div>
                </div>
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">PORTAL ACCESS</div>
                    <div style="font-weight: 600; color: #166534; margin-top: 2px;">
                        Verified Farmer (Kisan ID Enabled)
                    </div>
                </div>
            </div>

            <div style="display: flex; justify-content: flex-end; gap: 12px;">
                <asp:Button ID="btnCloseModalBtn" runat="server" Text="Close" CssClass="btn btn-secondary" OnClick="btnCloseFarmerModal_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

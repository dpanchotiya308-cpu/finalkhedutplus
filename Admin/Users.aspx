<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="KhedutPlus.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminHead" runat="server">
<style>
    .user-avatar-initials {
        width: 36px;
        height: 36px;
        border-radius: 50%;
        background-color: #64748b;
        color: #ffffff;
        font-weight: 700;
        font-size: 0.8125rem;
        display: flex;
        align-items: center;
        justify-content: center;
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

<asp:Content ID="Content2" ContentPlaceHolderID="AdminPageTitle" runat="server">Manage Users</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="AdminPageSubtitle" runat="server">Administer platform access, assign roles to field officers and shop owners, and manage permissions across the system.</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="AdminContent" runat="server">
    <!-- Controls Row -->
    <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px; margin-bottom: 24px;">
        <div class="search-box" style="max-width: 440px;">
            <svg class="search-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
            <asp:TextBox ID="txtSearchUsers" runat="server" CssClass="form-control" placeholder="Search user by name, email or ID..." AutoPostBack="true" OnTextChanged="FilterUsers_Changed"></asp:TextBox>
        </div>

        <div style="display: flex; align-items: center; gap: 12px;">
            <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="form-control" style="width: auto; height: 40px; padding: 6px 14px;" AutoPostBack="true" OnSelectedIndexChanged="FilterUsers_Changed">
                <asp:ListItem Value="All" Text="Role: All Roles" Selected="True" />
                <asp:ListItem Value="Field Officer" Text="Field Officer" />
                <asp:ListItem Value="Shop Owner" Text="Shop Owner" />
                <asp:ListItem Value="Admin" Text="Admin" />
            </asp:DropDownList>

            <!--<button type="button" class="btn btn-primary" style="background-color: #166534; padding: 9px 20px; border-radius: 8px;" onclick="alert('Create New System User dialog: enter Name, Organization Email, Role and Region.');">
                <span>+</span>
                <span>Create New User</span>
            </button>-->
        </div>
    </div>

    <!-- Alert -->
    <asp:Panel ID="pnlUserAlert" runat="server" Visible="false" CssClass="alert-success" style="margin-bottom: 20px;">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
        <asp:Label ID="lblUserAlert" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Users Table -->
    <div class="table-container">
        <table class="data-table">
            <thead>
                <tr>
                    <th>USER NAME</th>
                    <th>ROLE</th>
                    <th>REGION/LOCATION</th>
                    <th>LAST LOGIN</th>
                    <th>STATUS</th>
                    <th>ACTIONS</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <div style="display: flex; align-items: center; gap: 12px;">
                                    <%# RenderUserAvatar(Eval("AvatarUrl") as string, Eval("Initials") as string, Eval("Name") as string) %>
                                    <div>
                                        <div style="font-weight: 600; color: #0f172a;"><%# Eval("Name") %></div>
                                        <div style="font-size: 0.75rem; color: #64748b;"><%# Eval("Email") %></div>
                                    </div>
                                </div>
                            </td>
                            <td style="color: #475569; font-weight: 500;"><%# Eval("Role") %></td>
                            <td style="color: #64748b;"><%# Eval("Region") %></td>
                            <td style="color: #64748b;"><%# Eval("LastLogin") %></td>
                            <td>
                                <span class="badge" style='<%# (Eval("Status") as string) == "Active" ? "background-color: #dcfce7; color: #166534; font-weight: 700;" : "background-color: #fee2e2; color: #991b1b; font-weight: 700;" %>'>
                                    ● <%# Eval("Status") %>
                                </span>
                            </td>
                            <td>
                                <div style="display: flex; gap: 8px; align-items: center;">
                                    <asp:LinkButton ID="btnUserPermissions" runat="server" CommandName="ViewPermissions" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #166534; font-weight: 600; font-size: 0.75rem;">
                                        Permissions
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnToggleUserStatus" runat="server" CommandName="ToggleUserStatus" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style='<%# (Eval("Status") as string) == "Active" ? "padding: 4px 10px; color: #d97706; font-weight: 600; font-size: 0.75rem;" : "padding: 4px 10px; color: #16a34a; font-weight: 600; font-size: 0.75rem;" %>'>
                                        <%# (Eval("Status") as string) == "Active" ? "Suspend" : "Activate" %>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDeleteUser" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("Name") %>' CssClass="btn btn-secondary btn-sm" style="padding: 4px 10px; color: #dc2626; font-weight: 600; font-size: 0.75rem;" OnClientClick="return confirm('Are you sure you want to revoke and delete this system user account?');">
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
            <div>Showing system users list</div>
            <div class="pagination-controls">
                <span class="page-btn active">1</span>
            </div>
        </div>
    </div>

    <!-- User Permissions Modal Overlay -->
    <asp:Panel ID="pnlUserModal" runat="server" Visible="false" CssClass="modal-overlay">
        <div class="modal-card">
            <div class="modal-header">
                <h3 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin: 0;">
                    User Account & Permissions
                </h3>
                <asp:Button ID="btnCloseUserModal" runat="server" Text="✕" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseUserModal_Click" style="border: none; font-size: 1.1rem; padding: 2px 8px;" />
            </div>

            <div style="display: flex; align-items: center; gap: 16px; margin-bottom: 20px; padding-bottom: 16px; border-bottom: 1px solid #e2e8f0;">
                <div style="width: 52px; height: 52px; border-radius: 50%; background: #166534; color: #ffffff; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 1.25rem;">
                    <asp:Label ID="lblModalUserInitials" runat="server" Text="U"></asp:Label>
                </div>
                <div>
                    <h4 style="font-size: 1.125rem; font-weight: 700; color: #0f172a; margin: 0 0 4px 0;">
                        <asp:Label ID="lblModalUserName" runat="server"></asp:Label>
                    </h4>
                    <div style="font-size: 0.8125rem; color: #64748b;">
                        <asp:Label ID="lblModalUserEmail" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="grid-2col" style="margin-bottom: 16px;">
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">ASSIGNED ROLE</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalUserRole" runat="server"></asp:Label>
                    </div>
                </div>
                <div style="background: #f8fafc; padding: 12px 16px; border-radius: 8px;">
                    <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">ASSIGNED REGION</div>
                    <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                        <asp:Label ID="lblModalUserRegion" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div style="background: #f8fafc; padding: 16px; border-radius: 8px; margin-bottom: 24px;">
                <div style="font-size: 0.75rem; color: #64748b; font-weight: 700; margin-bottom: 8px;">SYSTEM PRIVILEGES & ACCESS KEYS</div>
                <div style="font-size: 0.8125rem; color: #334155; line-height: 1.8;">
                    ✔ Farmer Registry Inspection<br />
                    ✔ Government Subsidies Processing<br />
                    ✔ Advisory & Content Moderation<br />
                    ✔ Real-Time Field Verification Sign-off
                </div>
            </div>

            <div style="display: flex; justify-content: flex-end; gap: 12px;">
                <asp:Button ID="btnCloseUserModalBtn" runat="server" Text="Close" CssClass="btn btn-secondary" OnClick="btnCloseUserModal_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

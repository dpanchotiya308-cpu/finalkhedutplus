<%@ Page Title="Contact Us & User Queries" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="KhedutPlus.Admin.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminHead" runat="server">
<style>
    .form-card {
        background: #ffffff;
        border: 1px solid #e2e8f0;
        border-radius: 12px;
        padding: 28px 32px;
        margin-bottom: 32px;
    }
    .form-label {
        display: block;
        font-weight: 600;
        color: #374151;
        font-size: 0.875rem;
        margin-bottom: 6px;
    }
    .form-group { margin-bottom: 20px; }
    .form-input, .form-textarea {
        width: 100%;
        border: 1px solid #d1d5db;
        border-radius: 8px;
        padding: 10px 14px;
        font-size: 0.875rem;
        color: #0f172a;
        box-sizing: border-box;
    }
    .form-textarea { resize: vertical; min-height: 100px; }
    .status-open     { background-color: #fef9c3; color: #854d0e; }
    .status-resolved { background-color: #f0fdf4; color: #166534; }

    /* Modal Dialog Styles matching Admin design */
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
        box-sizing: border-box;
    }
    .modal-card {
        background-color: #ffffff;
        border-radius: 16px;
        width: 100%;
        max-width: 650px;
        max-height: 90vh;
        overflow-y: auto;
        box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
        padding: 28px;
        box-sizing: border-box;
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

<asp:Content ID="Content2" ContentPlaceHolderID="AdminPageTitle" runat="server">Contact Us &amp; User Queries</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="AdminPageSubtitle" runat="server">View farmer and agro shop queries, inspect query details, and send responses directly to user notifications.</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- Response sent success notification -->
    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <div style="background-color:#f0fdf4;border:1px solid #bbf7d0;border-radius:8px;padding:14px 20px;margin-bottom:24px;color:#166534;font-weight:600;display:flex;align-items:center;gap:10px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg>
            <asp:Label ID="lblSuccessMessage" runat="server" Text="Response sent successfully and delivered to the user's notifications!"></asp:Label>
        </div>
    </asp:Panel>

    <!-- Controls Row: Search & Status Filter -->
    <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px; margin-bottom: 24px;">
        <div class="search-box" style="max-width: 440px;">
            <svg class="search-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
            <asp:TextBox ID="txtSearchQuery" runat="server" CssClass="form-control" placeholder="Search by name, contact, subject, or ID..." AutoPostBack="true" OnTextChanged="FilterQueries_Changed"></asp:TextBox>
        </div>

        <div style="display: flex; align-items: center; gap: 12px;">
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="width: auto; height: 40px; padding: 6px 14px;" AutoPostBack="true" OnSelectedIndexChanged="FilterQueries_Changed">
                <asp:ListItem Value="All" Text="Status: All Tickets" Selected="True" />
                <asp:ListItem Value="Open" Text="Status: Open / Pending" />
                <asp:ListItem Value="Resolved" Text="Status: Resolved" />
            </asp:DropDownList>
        </div>
    </div>

    <!-- User Queries Table -->
    <div class="table-container">
        <table class="data-table">
            <thead>
                <tr>
                    <th>TICKET ID</th>
                    <th>FROM / CONTACT</th>
                    <th>USER TYPE</th>
                    <th>SUBJECT</th>
                    <th>SUBMITTED DATE</th>
                    <th>STATUS</th>
                    <th style="text-align: right;">ACTION</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptQueries" runat="server" OnItemCommand="rptQueries_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td style="font-weight: 700; color: #166534;">
                                #QRY-<%# Eval("Id") %>
                            </td>
                            <td>
                                <div style="font-weight: 600; color: #0f172a;"><%# System.Web.HttpUtility.HtmlEncode(Eval("From") as string) %></div>
                                <div style="font-size: 0.75rem; color: #64748b;"><%# System.Web.HttpUtility.HtmlEncode(Eval("Contact") as string) %></div>
                            </td>
                            <td>
                                <span class="badge" style='<%# (Eval("Type") as string) == "Shop" ? "background-color:#eff6ff;color:#2563eb;" : "background-color:#f0fdf4;color:#166534;" %>'>
                                    <%# System.Web.HttpUtility.HtmlEncode(Eval("Type") as string) %>
                                </span>
                            </td>
                            <td style="color: #334155; font-weight: 500; max-width: 280px;">
                                <%# System.Web.HttpUtility.HtmlEncode(Eval("Subject") as string) %>
                            </td>
                            <td style="color: #64748b; font-size: 0.8125rem;">
                                <%# System.Web.HttpUtility.HtmlEncode(Eval("Date") as string) %>
                            </td>
                            <td>
                                <span class='badge <%# GetStatusCss(Eval("Status") as string) %>'>
                                    <%# System.Web.HttpUtility.HtmlEncode(Eval("Status") as string) %>
                                </span>
                            </td>
                            <td style="text-align: right;">
                                <asp:LinkButton ID="btnViewQuery" runat="server" CommandName="ViewQuery" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-primary btn-sm" style="background-color: #166534; color: #ffffff; padding: 6px 14px; border-radius: 6px; font-weight: 600; font-size: 0.8125rem; text-decoration: none; display: inline-flex; align-items: center; gap: 4px;">
                                    <span>💬</span>
                                    <span>View &amp; Reply</span>
                                </asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>

        <div class="table-pagination">
            <div>Showing user inquiries &amp; support tickets</div>
            <div class="pagination-controls">
                <span class="page-btn active">1</span>
            </div>
        </div>
    </div>

    <!-- Query Details & Direct Response Modal Overlay -->
    <asp:Panel ID="pnlQueryModal" runat="server" Visible="false" CssClass="modal-overlay">
        <div class="modal-card">
            <div class="modal-header">
                <h3 style="font-size: 1.25rem; font-weight: 700; color: #0f172a; margin: 0;">
                    User Query Details &amp; Response
                </h3>
                <asp:Button ID="btnCloseQueryModal" runat="server" Text="✕" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseModal_Click" CausesValidation="false" style="border: none; font-size: 1.1rem; padding: 2px 8px; cursor: pointer;" />
            </div>

            <asp:HiddenField ID="hfModalQueryId" runat="server" />

            <!-- Ticket Summary Card -->
            <div style="background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; padding: 16px; margin-bottom: 20px;">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; border-bottom: 1px solid #e2e8f0; padding-bottom: 10px;">
                    <div>
                        <span style="font-size: 0.75rem; color: #64748b; font-weight: 600;">TICKET REFERENCE</span>
                        <div style="font-size: 1.125rem; font-weight: 700; color: #166534;">
                            <asp:Label ID="lblModalRef" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div>
                        <asp:Label ID="lblModalStatusBadge" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="grid-2col">
                    <div>
                        <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">SUBMITTED BY</div>
                        <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                            <asp:Label ID="lblModalFromName" runat="server"></asp:Label>
                            <span style="font-weight: 500; color: #64748b; font-size: 0.8125rem;">(<asp:Label ID="lblModalUserType" runat="server"></asp:Label>)</span>
                        </div>
                    </div>
                    <div>
                        <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">SUBMITTED ON</div>
                        <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                            <asp:Label ID="lblModalDate" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div>
                        <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">MOBILE NUMBER</div>
                        <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                            <asp:Label ID="lblModalMobile" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div>
                        <div style="font-size: 0.75rem; color: #64748b; font-weight: 600;">EMAIL ADDRESS</div>
                        <div style="font-weight: 600; color: #0f172a; margin-top: 2px;">
                            <asp:Label ID="lblModalEmail" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Subject & Full Query Message -->
            <div style="margin-bottom: 20px;">
                <div style="font-size: 0.75rem; color: #64748b; font-weight: 700; text-transform: uppercase; margin-bottom: 4px;">
                    SUBJECT
                </div>
                <div style="font-size: 1rem; font-weight: 700; color: #0f172a; margin-bottom: 14px;">
                    <asp:Label ID="lblModalSubject" runat="server"></asp:Label>
                </div>

                <div style="font-size: 0.75rem; color: #64748b; font-weight: 700; text-transform: uppercase; margin-bottom: 4px;">
                    ORIGINAL QUERY / MESSAGE
                </div>
                <div style="background: #ffffff; border: 1px solid #cbd5e1; border-radius: 8px; padding: 14px 16px; color: #1e293b; font-size: 0.9375rem; line-height: 1.6; white-space: pre-wrap; min-height: 70px;">
                    <asp:Label ID="lblModalMessage" runat="server"></asp:Label>
                </div>
            </div>

            <!-- Previous Response if already sent -->
            <asp:Panel ID="pnlPreviousResponse" runat="server" Visible="false" style="margin-bottom: 20px; background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 8px; padding: 14px 16px;">
                <div style="font-size: 0.75rem; color: #166534; font-weight: 700; text-transform: uppercase; margin-bottom: 4px;">
                    PREVIOUS ADMIN RESPONSE (<asp:Label ID="lblModalRespondedAt" runat="server"></asp:Label>)
                </div>
                <div style="color: #15803d; font-size: 0.875rem; line-height: 1.5; white-space: pre-wrap;">
                    <asp:Label ID="lblModalPrevResponse" runat="server"></asp:Label>
                </div>
            </asp:Panel>

            <!-- Dedicated Response Form -->
            <div style="border-top: 1px solid #e2e8f0; padding-top: 18px; margin-top: 10px;">
                <div class="form-group" style="margin-bottom: 14px;">
                    <label class="form-label" style="font-weight: 700; color: #0f172a;">
                        💬 Send Response to User (Delivers directly to their Notification screen) <span style="color:#dc2626;">*</span>
                    </label>
                    <asp:TextBox ID="txtModalResponse" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-textarea" placeholder="Type your detailed solution, recommendation or reply here..."></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvModalResponse" runat="server" ControlToValidate="txtModalResponse" ValidationGroup="vgModalReply" ErrorMessage="Response message cannot be empty." ForeColor="#dc2626" Display="Dynamic" style="font-size:0.8125rem; font-weight:600; margin-top:4px;" />
                </div>

                <div style="display: flex; justify-content: flex-end; gap: 12px; align-items: center;">
                    <asp:Button ID="btnCancelModal" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCloseModal_Click" CausesValidation="false" style="padding: 9px 20px; border-radius: 8px;" />
                    <asp:Button ID="btnSendModalResponse" runat="server" Text="Send Response &amp; Notify User" CssClass="btn btn-primary" ValidationGroup="vgModalReply" OnClick="btnSendModalResponse_Click" style="background-color: #166534; color: #ffffff; padding: 9px 24px; border-radius: 8px; font-weight: 600;" />
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>

<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FarmerFooter.ascx.cs" Inherits="KhedutPlus.UserControls.FarmerFooter" %>
<!-- Institutional Trust Section -->
<%--<div style="background-color: #ffffff; border-top: 1px solid #e2e8f0; border-bottom: 1px solid #e2e8f0; padding: 24px 0;">
  <div style="max-width: 1300px; margin: 0 auto; padding: 0 24px; display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
    <span style="color: #64748b; font-size: 0.875rem; font-weight: 500;">Trusted by agricultural institutions across India</span>
    <div style="display: flex; align-items: center; gap: 28px; color: #64748b;">
      <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" title="University"><path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"></path><polyline points="9 22 9 12 15 12 15 22"></polyline></svg>
      <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" title="Agriculture Research"><path d="M12 2a9 9 0 0 0-9 9c0 5 9 11 9 11s9-6 9-11a9 9 0 0 0-9-9z"></path><circle cx="12" cy="11" r="3"></circle></svg>
      <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" title="Biotech"><circle cx="12" cy="12" r="3"></circle><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z"></path></svg>
      <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" title="Soil Science"><path d="M10 2v7.31"></path><path d="M14 9.3V1.99"></path><path d="M8.5 2h7"></path><path d="M14 9.3a6.5 6.5 0 1 1-4 0"></path><path d="M5.52 16h12.96"></path></svg>
    </div>
  </div>
</div>--%>

<!-- Main Dark Footer -->
<footer class="public-footer">
  <div class="footer-container">
    <div class="footer-top">
      <div class="footer-brand">
        <div style="display: flex; align-items: center; gap: 10px;">
          <img src="/Images/icons/logo_leaf.png" alt="Khedut Plus" style="width: 28px; height: 28px;" />
          <span style="font-size: 1.25rem; font-weight: 700; color: #ffffff;">Khedut Plus</span>
        </div>
        <p>Empowering Indian farmers with real-time crop advisory, accurate disease identification, government support info, and access to certified agricultural supply stores.</p>
      </div>

      <div class="footer-col">
        <h4>Explore</h4>
        <ul>
          <li><a href="/Farmer/Crops.aspx">Crop Advisory</a></li>
          <li><a href="/Farmer/DiseaseSolutions.aspx">Disease Diagnostics</a></li>
          <li><a href="/Farmer/Schemes.aspx">PM-Kisan & Subsidies</a></li>
          <li><a href="/Farmer/AgroStores.aspx">Certified Agro Stores</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Support</h4>
        <ul>
          <li><a href="/Contact.aspx">Contact Us</a></li>
          <li><a href="/About.aspx">About Us</a></li>
          <li><a href="/Admin/Login.aspx">Admin Portal</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Contact</h4>
        <div class="footer-contact-item">
          <span>📍</span>
          <span>Trikon Bagh,Rajkot,Gujrat</span>
        </div>
        <div class="footer-contact-item">
          <span>📞</span>
          <span>Helpline: +919601104603</span>
        </div>
        <div class="footer-contact-item">
          <span>✉️</span>
          <span>khedutplus@gmail.com</span>
        </div>
      </div>
    </div>

    <div class="footer-bottom">
      <%--<div style="display: flex; gap: 20px;">
        <a href="#" style="color: #64748b;">Privacy Policy</a>
        <a href="#" style="color: #64748b;">Terms of Use</a>
      </div>--%>
      <div>&copy; 2026 Khedut Plus. All rights reserved.</div>
      <div class="social-links">
        <a href="#" style="color: #94a3b8;" title="Twitter"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M23 3a10.9 10.9 0 0 1-3.14 1.53 4.48 4.48 0 0 0-7.86 3v1A10.66 10.66 0 0 1 3 4s-4 9 5 13a11.64 11.64 0 0 1-7 2c9 5 20 0 20-11.5a4.5 4.5 0 0 0-.08-.83A7.72 7.72 0 0 0 23 3z"></path></svg></a>
        <a href="#" style="color: #94a3b8;" title="Facebook"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M18 2h-3a5 5 0 0 0-5 5v3H7v4h3v8h4v-8h3l1-4h-4V7a1 1 0 0 1 1-1h3z"></path></svg></a>
        <a href="#" style="color: #94a3b8;" title="YouTube"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M22.54 6.42a2.78 2.78 0 0 0-1.94-2C18.88 4 12 4 12 4s-6.88 0-8.6.46a2.78 2.78 0 0 0-1.94 2A29 29 0 0 0 1 11.75a29 29 0 0 0 .46 5.33A2.78 2.78 0 0 0 3.4 19c1.72.46 8.6.46 8.6.46s6.88 0 8.6-.46a2.78 2.78 0 0 0 1.94-2 29 29 0 0 0 .46-5.25 29 29 0 0 0-.46-5.33z"></path><polygon points="9.75 15.02 15.5 11.75 9.75 8.48 9.75 15.02"></polygon></svg></a>
      </div>
    </div>
  </div>
</footer>

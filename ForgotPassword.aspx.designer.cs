namespace KhedutPlus {
    
    public partial class ForgotPassword {
        
        protected global::System.Web.UI.WebControls.Button btnRoleFarmer;
        protected global::System.Web.UI.WebControls.Button btnRoleShop;
        protected global::System.Web.UI.WebControls.ValidationSummary valSummaryForgot;
        protected global::System.Web.UI.WebControls.Label lblForgotError;
        protected global::System.Web.UI.WebControls.Panel pnlSuccessReset;
        protected global::System.Web.UI.WebControls.Panel pnlOtpSentInfo;
        protected global::System.Web.UI.WebControls.TextBox txtMobileNumber;
        protected global::System.Web.UI.WebControls.Button btnSendOtp;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvMobile;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revMobile;
        protected global::System.Web.UI.WebControls.TextBox txtOtpCode;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvOtp;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revOtp;
        protected global::System.Web.UI.WebControls.TextBox txtNewPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewPassword;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revNewPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvConfirmPassword;
        protected global::System.Web.UI.WebControls.CompareValidator cvConfirmPassword;
        protected global::System.Web.UI.WebControls.Button btnResetPassword;
    }
}

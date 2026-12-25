<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="desksync.Register" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>Create Account – DeskSync</title>
  <link rel="preconnect" href="https://fonts.googleapis.com" />
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
  <link rel="stylesheet" href="assets/css/variables.css" />
  <link rel="stylesheet" href="assets/css/base.css" />
  <link rel="stylesheet" href="assets/css/layout.css" />
  <link rel="stylesheet" href="assets/css/components.css" />
  <link rel="stylesheet" href="assets/css/forms.css" />
  <link rel="stylesheet" href="assets/css/tables.css" />
</head>
<body>
  <form id="form1" runat="server">
    <main class="auth-page">
      <div class="auth-card">
        <div class="auth-brand">
          <div class="auth-brand__icon">
            <svg viewBox="0 0 24 24"><path d="M3 18v-6a9 9 0 0 1 18 0v6"/><path d="M21 19a2 2 0 0 1-2 2h-1a2 2 0 0 1-2-2v-3a2 2 0 0 1 2-2h3v5zM3 19a2 2 0 0 0 2 2h1a2 2 0 0 0 2-2v-3a2 2 0 0 0-2-2H3v5z"/></svg>
          </div>
          <h1 class="auth-brand__title">DeskSync</h1>
          <p class="auth-brand__subtitle">Enterprise IT Support Management</p>
        </div>

        <div class="form-group">
          <label class="form-label" for="txtnm">Full Name</label>
          <asp:TextBox ID="txtnm" runat="server" CssClass="form-control" placeholder="Vishal Kumar" required="required"></asp:TextBox>
        </div>
        <div class="form-group">
          <label class="form-label" for="txteml">Email Address</label>
          <asp:TextBox ID="txteml" runat="server" CssClass="form-control" TextMode="Email" placeholder="you@company.com" required="required"></asp:TextBox>
        </div>
        <div class="form-group">
          <label class="form-label" for="txtpwd">Password</label>
          <asp:TextBox ID="txtpwd" runat="server" CssClass="form-control" TextMode="Password" placeholder="Create a password" required="required"></asp:TextBox>
        </div>

        <asp:Button ID="Button1" runat="server" Text="Create Account" CssClass="btn btn--primary btn--block auth-submit" OnClick="Button1_Click" />

        <div class="auth-footer">
          Already have an account? <a href="Login.aspx">Sign in</a>
        </div>
      </div>
    </main>
  </form>
  <script src="assets/js/app.js"></script>
</body>
</html>
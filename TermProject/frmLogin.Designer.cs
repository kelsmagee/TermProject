using System;
using System.Drawing;
using System.Windows.Forms;

namespace TermProject
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblEmail = new Label();
            this.lblPassword = new Label();
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblRegister = new Label();

            this.SuspendLayout();

            // TITLE
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Location = new Point(95, 20);
            this.lblTitle.Text = "Ticket System Login";

            // EMAIL LABEL
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(40, 90);
            this.lblEmail.Text = "Email:";

            // EMAIL TEXTBOX
            this.txtEmail.Location = new Point(120, 85);
            this.txtEmail.Width = 200;

            // PASSWORD LABEL
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(40, 135);
            this.lblPassword.Text = "Password:";

            // PASSWORD TEXTBOX
            this.txtPassword.Location = new Point(120, 130);
            this.txtPassword.Width = 200;
            this.txtPassword.PasswordChar = '*';

            // LOGIN BUTTON
            this.btnLogin.Location = new Point(120, 185);
            this.btnLogin.Width = 200;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // REGISTER LABEL
            this.lblRegister.AutoSize = true;
            this.lblRegister.ForeColor = Color.Blue;
            this.lblRegister.Location = new Point(150, 235);
            this.lblRegister.Text = "Create an account";
            this.lblRegister.Cursor = Cursors.Hand;
            this.lblRegister.Click += new EventHandler(this.lblRegister_Click);

            // FORM SETTINGS
            this.ClientSize = new Size(380, 300);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblRegister);
            this.Name = "frmLogin";
            this.Text = "Login";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
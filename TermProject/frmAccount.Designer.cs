using System;
using System.Drawing;
using System.Windows.Forms;

namespace TermProject
{
    partial class frmAccount
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeader;
        private Label lblWelcome;
        private Label lblEmail;
        private Label lblCreated;
        private FlowLayoutPanel flowTickets;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblCreated = new System.Windows.Forms.Label();
            this.flowTickets = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.btnHome = new System.Windows.Forms.Button();
            this.pnlHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.SystemColors.Control;
            this.lblHeader.Location = new System.Drawing.Point(3, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(500, 40);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Account Overview";
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(25, 60);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(400, 25);
            this.lblWelcome.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEmail.Location = new System.Drawing.Point(25, 90);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(400, 25);
            this.lblEmail.TabIndex = 2;
            // 
            // lblCreated
            // 
            this.lblCreated.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCreated.Location = new System.Drawing.Point(25, 120);
            this.lblCreated.Name = "lblCreated";
            this.lblCreated.Size = new System.Drawing.Size(400, 25);
            this.lblCreated.TabIndex = 3;
            // 
            // flowTickets
            // 
            this.flowTickets.AutoScroll = true;
            this.flowTickets.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTickets.Location = new System.Drawing.Point(25, 160);
            this.flowTickets.Name = "flowTickets";
            this.flowTickets.Size = new System.Drawing.Size(660, 380);
            this.flowTickets.TabIndex = 4;
            this.flowTickets.WrapContents = false;
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.CornflowerBlue;
            this.pnlHome.Controls.Add(this.lblHeader);
            this.pnlHome.Controls.Add(this.btnHome);
            this.pnlHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHome.Location = new System.Drawing.Point(0, 0);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(720, 39);
            this.pnlHome.TabIndex = 16;
            // 
            // btnHome
            // 
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Location = new System.Drawing.Point(651, 0);
            this.btnHome.Margin = new System.Windows.Forms.Padding(2);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(69, 39);
            this.btnHome.TabIndex = 4;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // frmAccount
            // 
            this.ClientSize = new System.Drawing.Size(720, 570);
            this.Controls.Add(this.pnlHome);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblCreated);
            this.Controls.Add(this.flowTickets);
            this.Name = "frmAccount";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Account";
            this.Load += new System.EventHandler(this.frmAccount_Load);
            this.pnlHome.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Panel pnlHome;
        private Button btnHome;
    }
}
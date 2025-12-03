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
            this.SuspendLayout();

            // lblHeader
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(20, 10);
            this.lblHeader.Size = new System.Drawing.Size(500, 40);
            this.lblHeader.Text = "Account Overview";

            // lblWelcome
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(25, 60);
            this.lblWelcome.Size = new System.Drawing.Size(400, 25);

            // lblEmail
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEmail.Location = new System.Drawing.Point(25, 90);
            this.lblEmail.Size = new System.Drawing.Size(400, 25);

            // lblCreated
            this.lblCreated.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCreated.Location = new System.Drawing.Point(25, 120);
            this.lblCreated.Size = new System.Drawing.Size(400, 25);

            // flowTickets
            this.flowTickets.Location = new System.Drawing.Point(25, 160);
            this.flowTickets.Size = new System.Drawing.Size(660, 380);
            this.flowTickets.AutoScroll = true;
            this.flowTickets.FlowDirection = FlowDirection.TopDown;
            this.flowTickets.WrapContents = false;

            // frmAccount
            this.ClientSize = new System.Drawing.Size(720, 570);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblCreated);
            this.Controls.Add(this.flowTickets);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Account";
            this.Load += new System.EventHandler(this.frmAccount_Load);

            this.ResumeLayout(false);
        }
    }
}
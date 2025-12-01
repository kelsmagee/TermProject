using System;
using System.Drawing;
using System.Windows.Forms;

namespace TermProject
{
    partial class frmAccount
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeader;
        private Label lblNameLabel;
        private Label lblEmailLabel;
        private Label lblName;
        private Label lblEmail;
        private TextBox txtName;
        private Button btnUpdate;
        private Label lblHistory;
        private DataGridView dgvHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblNameLabel = new System.Windows.Forms.Label();
            this.lblEmailLabel = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblHistory = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.btnEditPurchase = new System.Windows.Forms.Button();
            this.btnAddReview = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(20, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(246, 38);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "My Account";
            // 
            // lblNameLabel
            // 
            this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Location = new System.Drawing.Point(20, 80);
            this.lblNameLabel.Name = "lblNameLabel";
            this.lblNameLabel.Size = new System.Drawing.Size(38, 13);
            this.lblNameLabel.TabIndex = 1;
            this.lblNameLabel.Text = "Name:";
            // 
            // lblEmailLabel
            // 
            this.lblEmailLabel.AutoSize = true;
            this.lblEmailLabel.Location = new System.Drawing.Point(20, 110);
            this.lblEmailLabel.Name = "lblEmailLabel";
            this.lblEmailLabel.Size = new System.Drawing.Size(35, 13);
            this.lblEmailLabel.TabIndex = 2;
            this.lblEmailLabel.Text = "Email:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(110, 80);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(60, 13);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "[Full Name]";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(110, 110);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(38, 13);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "[Email]";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(20, 145);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 20);
            this.txtName.TabIndex = 5;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(220, 145);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            // 
            // lblHistory
            // 
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHistory.Location = new System.Drawing.Point(20, 200);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(100, 23);
            this.lblHistory.TabIndex = 7;
            this.lblHistory.Text = "Purchase History";
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.Location = new System.Drawing.Point(20, 235);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.Size = new System.Drawing.Size(460, 220);
            this.dgvHistory.TabIndex = 8;
            // 
            // btnEditPurchase
            // 
            this.btnEditPurchase.Location = new System.Drawing.Point(262, 204);
            this.btnEditPurchase.Name = "btnEditPurchase";
            this.btnEditPurchase.Size = new System.Drawing.Size(106, 23);
            this.btnEditPurchase.TabIndex = 9;
            this.btnEditPurchase.Text = "Edit Purchase";
            this.btnEditPurchase.UseVisualStyleBackColor = true;
            this.btnEditPurchase.Click += new System.EventHandler(this.btnEditPurchase_Click);
            // 
            // btnAddReview
            // 
            this.btnAddReview.Location = new System.Drawing.Point(374, 204);
            this.btnAddReview.Name = "btnAddReview";
            this.btnAddReview.Size = new System.Drawing.Size(106, 23);
            this.btnAddReview.TabIndex = 10;
            this.btnAddReview.Text = "Write Review";
            this.btnAddReview.UseVisualStyleBackColor = true;
            this.btnAddReview.Click += new System.EventHandler(this.btnAddReview_Click);
            // 
            // frmAccount
            // 
            this.ClientSize = new System.Drawing.Size(520, 480);
            this.Controls.Add(this.btnAddReview);
            this.Controls.Add(this.btnEditPurchase);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblNameLabel);
            this.Controls.Add(this.lblEmailLabel);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.dgvHistory);
            this.Name = "frmAccount";
            this.Text = "Account Information";
            this.Load += new System.EventHandler(this.frmAccount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Button btnEditPurchase;
        private Button btnAddReview;
    }
}
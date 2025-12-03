using System;
using System.Drawing;
using System.Windows.Forms;

namespace TermProject
{
    partial class frmEventDetail
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox picEvent;
        private Label lblArtist;
        private Label lblVenue;
        private Label lblDate;
        private Label lblPrice;
        private Button btnBuyTickets;
        private Button btnReviews;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picEvent = new System.Windows.Forms.PictureBox();
            this.lblArtist = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnBuyTickets = new System.Windows.Forms.Button();
            this.btnReviews = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picEvent)).BeginInit();
            this.SuspendLayout();
            // 
            // picEvent
            // 
            this.picEvent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picEvent.Location = new System.Drawing.Point(30, 25);
            this.picEvent.Name = "picEvent";
            this.picEvent.Size = new System.Drawing.Size(250, 250);
            this.picEvent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picEvent.TabIndex = 0;
            this.picEvent.TabStop = false;
            // 
            // lblArtist
            // 
            this.lblArtist.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblArtist.Location = new System.Drawing.Point(300, 25);
            this.lblArtist.Name = "lblArtist";
            this.lblArtist.Size = new System.Drawing.Size(350, 40);
            this.lblArtist.TabIndex = 1;
            this.lblArtist.Text = "Artist Name";
            // 
            // lblVenue
            // 
            this.lblVenue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVenue.Location = new System.Drawing.Point(300, 90);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(350, 25);
            this.lblVenue.TabIndex = 2;
            this.lblVenue.Text = "Venue:";
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.Location = new System.Drawing.Point(300, 130);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(350, 25);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date:";
            // 
            // lblPrice
            // 
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPrice.Location = new System.Drawing.Point(300, 170);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(350, 25);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Price:";
            // 
            // btnBuyTickets
            // 
            this.btnBuyTickets.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnBuyTickets.Location = new System.Drawing.Point(300, 230);
            this.btnBuyTickets.Name = "btnBuyTickets";
            this.btnBuyTickets.Size = new System.Drawing.Size(150, 40);
            this.btnBuyTickets.TabIndex = 5;
            this.btnBuyTickets.Text = "Buy Tickets";
            this.btnBuyTickets.UseVisualStyleBackColor = true;
            this.btnBuyTickets.Click += new System.EventHandler(this.btnBuyTickets_Click);
            // 
            // btnReviews
            // 
            this.btnReviews.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnReviews.Location = new System.Drawing.Point(470, 230);
            this.btnReviews.Name = "btnReviews";
            this.btnReviews.Size = new System.Drawing.Size(150, 40);
            this.btnReviews.TabIndex = 6;
            this.btnReviews.Text = "See Reviews";
            this.btnReviews.UseVisualStyleBackColor = true;
            this.btnReviews.Click += new System.EventHandler(this.btnReviews_Click);
            // 
            // frmEventDetail
            // 
            this.ClientSize = new System.Drawing.Size(700, 320);
            this.Controls.Add(this.btnReviews);
            this.Controls.Add(this.btnBuyTickets);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblVenue);
            this.Controls.Add(this.lblArtist);
            this.Controls.Add(this.picEvent);
            this.Name = "frmEventDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Event Details";
            this.Load += new System.EventHandler(this.frmEventDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picEvent)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
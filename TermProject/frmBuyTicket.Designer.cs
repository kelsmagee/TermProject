using System.Windows.Forms;

namespace TermProject
{
    partial class frmBuyTicket
    {
            private System.ComponentModel.IContainer components = null;

            private Label lblArtist;
            private Label lblVenue;
            private Label lblDate;
            private Label lblPrice;

            private Label lblQuantity;
            private NumericUpDown numQuantity;

            private Button btnPurchase;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                    components.Dispose();
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
            this.lblArtist = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnPurchase = new System.Windows.Forms.Button();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.lblTickly = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.pnlHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblArtist
            // 
            this.lblArtist.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblArtist.Location = new System.Drawing.Point(25, 44);
            this.lblArtist.Name = "lblArtist";
            this.lblArtist.Size = new System.Drawing.Size(380, 35);
            this.lblArtist.TabIndex = 8;
            // 
            // lblVenue
            // 
            this.lblVenue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVenue.Location = new System.Drawing.Point(27, 94);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(380, 25);
            this.lblVenue.TabIndex = 7;
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.Location = new System.Drawing.Point(27, 124);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(380, 25);
            this.lblDate.TabIndex = 6;
            // 
            // lblPrice
            // 
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPrice.Location = new System.Drawing.Point(27, 154);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(380, 25);
            this.lblPrice.TabIndex = 5;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblQuantity.Location = new System.Drawing.Point(27, 220);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(108, 37);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numQuantity.Location = new System.Drawing.Point(150, 218);
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(80, 29);
            this.numQuantity.TabIndex = 1;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnPurchase
            // 
            this.btnPurchase.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPurchase.Location = new System.Drawing.Point(110, 270);
            this.btnPurchase.Name = "btnPurchase";
            this.btnPurchase.Size = new System.Drawing.Size(170, 40);
            this.btnPurchase.TabIndex = 0;
            this.btnPurchase.Text = "Purchase";
            this.btnPurchase.Click += new System.EventHandler(this.btnPurchase_Click);
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.CornflowerBlue;
            this.pnlHome.Controls.Add(this.lblTickly);
            this.pnlHome.Controls.Add(this.btnBack);
            this.pnlHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHome.Location = new System.Drawing.Point(0, 0);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(420, 39);
            this.pnlHome.TabIndex = 16;
            // 
            // lblTickly
            // 
            this.lblTickly.AutoSize = true;
            this.lblTickly.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblTickly.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTickly.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTickly.Location = new System.Drawing.Point(15, 9);
            this.lblTickly.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTickly.Name = "lblTickly";
            this.lblTickly.Size = new System.Drawing.Size(63, 25);
            this.lblTickly.TabIndex = 14;
            this.lblTickly.Text = "Tickly";
            // 
            // btnBack
            // 
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(352, 0);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(68, 39);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // frmBuyTicket
            // 
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.pnlHome);
            this.Controls.Add(this.btnPurchase);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblVenue);
            this.Controls.Add(this.lblArtist);
            this.Name = "frmBuyTicket";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Buy Ticket";
            this.Load += new System.EventHandler(this.frmBuyTicket_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            this.ResumeLayout(false);

            }

        private Panel pnlHome;
        private Label lblTickly;
        private Button btnBack;
    }
    }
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

            private Label lblSeat;
            private TextBox txtSeat;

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
                this.lblSeat = new System.Windows.Forms.Label();
                this.txtSeat = new System.Windows.Forms.TextBox();
                this.lblQuantity = new System.Windows.Forms.Label();
                this.numQuantity = new System.Windows.Forms.NumericUpDown();
                this.btnPurchase = new System.Windows.Forms.Button();
                ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
                this.SuspendLayout();
                // 
                // lblArtist
                // 
                this.lblArtist.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
                this.lblArtist.Location = new System.Drawing.Point(25, 20);
                this.lblArtist.Size = new System.Drawing.Size(380, 35);
                // 
                // lblVenue
                // 
                this.lblVenue.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.lblVenue.Location = new System.Drawing.Point(27, 70);
                this.lblVenue.Size = new System.Drawing.Size(380, 25);
                // 
                // lblDate
                // 
                this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.lblDate.Location = new System.Drawing.Point(27, 100);
                this.lblDate.Size = new System.Drawing.Size(380, 25);
                // 
                // lblPrice
                // 
                this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.lblPrice.Location = new System.Drawing.Point(27, 130);
                this.lblPrice.Size = new System.Drawing.Size(380, 25);
                // 
                // lblSeat
                // 
                this.lblSeat.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.lblSeat.Location = new System.Drawing.Point(27, 180);
                this.lblSeat.Size = new System.Drawing.Size(120, 25);
                this.lblSeat.Text = "Seat:";
                // 
                // txtSeat
                // 
                this.txtSeat.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.txtSeat.Location = new System.Drawing.Point(150, 176);
                this.txtSeat.Size = new System.Drawing.Size(150, 29);
                // 
                // lblQuantity
                // 
                this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.lblQuantity.Location = new System.Drawing.Point(27, 220);
                this.lblQuantity.Text = "Quantity:";
                // 
                // numQuantity
                // 
                this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.numQuantity.Location = new System.Drawing.Point(150, 218);
                this.numQuantity.Minimum = 1;
                this.numQuantity.Size = new System.Drawing.Size(80, 29);
                // 
                // btnPurchase
                // 
                this.btnPurchase.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.btnPurchase.Location = new System.Drawing.Point(110, 270);
                this.btnPurchase.Size = new System.Drawing.Size(170, 40);
                this.btnPurchase.Text = "Purchase";
                this.btnPurchase.Click += new System.EventHandler(this.btnPurchase_Click);
                // 
                // frmBuyTicket
                // 
                this.ClientSize = new System.Drawing.Size(420, 340);
                this.Controls.Add(this.btnPurchase);
                this.Controls.Add(this.numQuantity);
                this.Controls.Add(this.lblQuantity);
                this.Controls.Add(this.txtSeat);
                this.Controls.Add(this.lblSeat);
                this.Controls.Add(this.lblPrice);
                this.Controls.Add(this.lblDate);
                this.Controls.Add(this.lblVenue);
                this.Controls.Add(this.lblArtist);
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                this.Text = "Buy Ticket";
                this.Load += new System.EventHandler(this.frmBuyTicket_Load);
                ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
                this.ResumeLayout(false);
                this.PerformLayout();
            }
        }
    }
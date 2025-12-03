using System.Windows.Forms;

namespace TermProject
{
    partial class frmEdit
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblEventName;
        private Label lblArtist;
        private Label lblDate;
        private Label lblPrice;

        private Label lblSeat;
        private TextBox txtSeat;

        private Label lblQuantity;
        private NumericUpDown numQuantity;

        private Button btnSave;
        private Button btnCancelTicket;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblEventName = new System.Windows.Forms.Label();
            this.lblArtist = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeat = new System.Windows.Forms.Label();
            this.txtSeat = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancelTicket = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEventName
            // 
            this.lblEventName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEventName.Location = new System.Drawing.Point(30, 20);
            this.lblEventName.Name = "lblEventName";
            this.lblEventName.Size = new System.Drawing.Size(400, 35);
            this.lblEventName.Text = "Event Name";
            // 
            // lblArtist
            // 
            this.lblArtist.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblArtist.Location = new System.Drawing.Point(32, 70);
            this.lblArtist.Name = "lblArtist";
            this.lblArtist.Size = new System.Drawing.Size(350, 25);
            this.lblArtist.Text = "Artist:";
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.Location = new System.Drawing.Point(32, 100);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(350, 25);
            this.lblDate.Text = "Date:";
            // 
            // lblPrice
            // 
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPrice.Location = new System.Drawing.Point(32, 130);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(350, 25);
            this.lblPrice.Text = "Price:";
            // 
            // lblSeat
            // 
            this.lblSeat.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSeat.Location = new System.Drawing.Point(32, 180);
            this.lblSeat.Name = "lblSeat";
            this.lblSeat.Size = new System.Drawing.Size(120, 25);
            this.lblSeat.Text = "Seat:";
            // 
            // txtSeat
            // 
            this.txtSeat.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSeat.Location = new System.Drawing.Point(160, 177);
            this.txtSeat.Name = "txtSeat";
            this.txtSeat.Size = new System.Drawing.Size(150, 29);
            // 
            // lblQuantity
            // 
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblQuantity.Location = new System.Drawing.Point(32, 220);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(120, 25);
            this.lblQuantity.Text = "Quantity:";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numQuantity.Location = new System.Drawing.Point(160, 218);
            this.numQuantity.Minimum = 1;
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(80, 29);
            this.numQuantity.Value = 1;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSave.Location = new System.Drawing.Point(35, 270);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 40);
            this.btnSave.Text = "Save Changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancelTicket
            // 
            this.btnCancelTicket.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnCancelTicket.Location = new System.Drawing.Point(200, 270);
            this.btnCancelTicket.Name = "btnCancelTicket";
            this.btnCancelTicket.Size = new System.Drawing.Size(170, 40);
            this.btnCancelTicket.Text = "Cancel Ticket";
            this.btnCancelTicket.Click += new System.EventHandler(this.btnCancelTicket_Click);
            // 
            // frmEdit
            // 
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.btnCancelTicket);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtSeat);
            this.Controls.Add(this.lblSeat);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblArtist);
            this.Controls.Add(this.lblEventName);
            this.Name = "frmEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Ticket";
            this.Load += new System.EventHandler(this.frmEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
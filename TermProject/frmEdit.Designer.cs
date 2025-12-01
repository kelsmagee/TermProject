namespace TermProject
{
    partial class frmEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblEventLabel = new System.Windows.Forms.Label();
            this.lblEventArtist = new System.Windows.Forms.Label();
            this.lblVenueLabel = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblDateVenue = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnUpdateQuantity = new System.Windows.Forms.Button();
            this.lblPriceLabel = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblEventLabel
            // 
            this.lblEventLabel.AutoSize = true;
            this.lblEventLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventLabel.Location = new System.Drawing.Point(16, 46);
            this.lblEventLabel.Name = "lblEventLabel";
            this.lblEventLabel.Size = new System.Drawing.Size(38, 13);
            this.lblEventLabel.TabIndex = 0;
            this.lblEventLabel.Text = "Event:";
            // 
            // lblEventArtist
            // 
            this.lblEventArtist.AutoSize = true;
            this.lblEventArtist.Location = new System.Drawing.Point(60, 46);
            this.lblEventArtist.Name = "lblEventArtist";
            this.lblEventArtist.Size = new System.Drawing.Size(37, 13);
            this.lblEventArtist.TabIndex = 1;
            this.lblEventArtist.Text = "*artist*";
            // 
            // lblVenueLabel
            // 
            this.lblVenueLabel.AutoSize = true;
            this.lblVenueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVenueLabel.Location = new System.Drawing.Point(16, 74);
            this.lblVenueLabel.Name = "lblVenueLabel";
            this.lblVenueLabel.Size = new System.Drawing.Size(41, 13);
            this.lblVenueLabel.TabIndex = 2;
            this.lblVenueLabel.Text = "Venue:";
            // 
            // lblVenue
            // 
            this.lblVenue.AutoSize = true;
            this.lblVenue.Location = new System.Drawing.Point(60, 73);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(45, 13);
            this.lblVenue.TabIndex = 3;
            this.lblVenue.Text = "*venue*";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(16, 168);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(120, 13);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Update Ticket Quantity:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(138, 165);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(60, 20);
            this.txtQuantity.TabIndex = 7;
            // 
            // lblDateVenue
            // 
            this.lblDateVenue.AutoSize = true;
            this.lblDateVenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateVenue.Location = new System.Drawing.Point(19, 102);
            this.lblDateVenue.Name = "lblDateVenue";
            this.lblDateVenue.Size = new System.Drawing.Size(33, 13);
            this.lblDateVenue.TabIndex = 8;
            this.lblDateVenue.Text = "Date:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(60, 102);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(36, 13);
            this.lblDate.TabIndex = 9;
            this.lblDate.Text = "*date*";
            // 
            // btnUpdateQuantity
            // 
            this.btnUpdateQuantity.Location = new System.Drawing.Point(212, 163);
            this.btnUpdateQuantity.Name = "btnUpdateQuantity";
            this.btnUpdateQuantity.Size = new System.Drawing.Size(96, 23);
            this.btnUpdateQuantity.TabIndex = 10;
            this.btnUpdateQuantity.Text = "Update Quantity";
            this.btnUpdateQuantity.UseVisualStyleBackColor = true;
            // 
            // lblPriceLabel
            // 
            this.lblPriceLabel.AutoSize = true;
            this.lblPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceLabel.Location = new System.Drawing.Point(20, 128);
            this.lblPriceLabel.Name = "lblPriceLabel";
            this.lblPriceLabel.Size = new System.Drawing.Size(34, 13);
            this.lblPriceLabel.TabIndex = 11;
            this.lblPriceLabel.Text = "Price:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(63, 128);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(38, 13);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "*price*";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(37, 224);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(256, 23);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel Order";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(249, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 14;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // frmEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(336, 273);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblPriceLabel);
            this.Controls.Add(this.btnUpdateQuantity);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblDateVenue);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblVenue);
            this.Controls.Add(this.lblVenueLabel);
            this.Controls.Add(this.lblEventArtist);
            this.Controls.Add(this.lblEventLabel);
            this.Name = "frmEdit";
            this.Text = "Edit Purchase";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEventLabel;
        private System.Windows.Forms.Label lblEventArtist;
        private System.Windows.Forms.Label lblVenueLabel;
        private System.Windows.Forms.Label lblVenue;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblDateVenue;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnUpdateQuantity;
        private System.Windows.Forms.Label lblPriceLabel;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnBack;
    }
}
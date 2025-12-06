namespace TermProject
{
    partial class frmViewReviews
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
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.lblArtist = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReviews
            // 
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviews.Location = new System.Drawing.Point(24, 167);
            this.dgvReviews.Margin = new System.Windows.Forms.Padding(4);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersWidth = 51;
            this.dgvReviews.Size = new System.Drawing.Size(685, 256);
            this.dgvReviews.TabIndex = 0;
            this.dgvReviews.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReviews_CellContentClick);
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.Location = new System.Drawing.Point(19, 121);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(467, 31);
            this.lblDate.TabIndex = 6;
            this.lblDate.Text = "Date:";
            // 
            // lblVenue
            // 
            this.lblVenue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVenue.Location = new System.Drawing.Point(19, 71);
            this.lblVenue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(467, 31);
            this.lblVenue.TabIndex = 5;
            this.lblVenue.Text = "Venue:";
            // 
            // lblArtist
            // 
            this.lblArtist.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblArtist.Location = new System.Drawing.Point(16, 22);
            this.lblArtist.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblArtist.Name = "lblArtist";
            this.lblArtist.Size = new System.Drawing.Size(467, 49);
            this.lblArtist.TabIndex = 4;
            this.lblArtist.Text = "Artist Name";
            // 
            // frmViewReviews
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(727, 464);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblVenue);
            this.Controls.Add(this.lblArtist);
            this.Controls.Add(this.dgvReviews);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmViewReviews";
            this.Text = "frmViewReviews";
            this.Load += new System.EventHandler(this.frmViewReviews_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblVenue;
        private System.Windows.Forms.Label lblArtist;
        internal System.Windows.Forms.DataGridView dgvReviews;
    }
}
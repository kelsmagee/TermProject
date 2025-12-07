namespace TermProject
{
    partial class frmReview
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
            this.lblOptional = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtEnjoymentRating = new System.Windows.Forms.TextBox();
            this.lblReview = new System.Windows.Forms.Label();
            this.txtReview = new System.Windows.Forms.RichTextBox();
            this.btnSubmitReview = new System.Windows.Forms.Button();
            this.txtSoundRating = new System.Windows.Forms.TextBox();
            this.lblSoundRating = new System.Windows.Forms.Label();
            this.txtAtmosphereRating = new System.Windows.Forms.TextBox();
            this.lblAtmosphereRating = new System.Windows.Forms.Label();
            this.lblRatingEnjoyment = new System.Windows.Forms.Label();
            this.lblFillArtistAndVenue = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblOptional
            // 
            this.lblOptional.AutoSize = true;
            this.lblOptional.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOptional.Location = new System.Drawing.Point(28, 257);
            this.lblOptional.Name = "lblOptional";
            this.lblOptional.Size = new System.Drawing.Size(61, 15);
            this.lblOptional.TabIndex = 18;
            this.lblOptional.Text = "(Optional)";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(405, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtEnjoymentRating
            // 
            this.txtEnjoymentRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnjoymentRating.Location = new System.Drawing.Point(142, 83);
            this.txtEnjoymentRating.Name = "txtEnjoymentRating";
            this.txtEnjoymentRating.Size = new System.Drawing.Size(52, 23);
            this.txtEnjoymentRating.TabIndex = 12;
            // 
            // lblReview
            // 
            this.lblReview.AutoSize = true;
            this.lblReview.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReview.Location = new System.Drawing.Point(12, 9);
            this.lblReview.Name = "lblReview";
            this.lblReview.Size = new System.Drawing.Size(111, 23);
            this.lblReview.TabIndex = 15;
            this.lblReview.Text = "Enter Review:";
            // 
            // txtReview
            // 
            this.txtReview.Location = new System.Drawing.Point(17, 137);
            this.txtReview.Name = "txtReview";
            this.txtReview.Size = new System.Drawing.Size(458, 116);
            this.txtReview.TabIndex = 14;
            this.txtReview.Text = "";
            // 
            // btnSubmitReview
            // 
            this.btnSubmitReview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitReview.Location = new System.Drawing.Point(331, 260);
            this.btnSubmitReview.Name = "btnSubmitReview";
            this.btnSubmitReview.Size = new System.Drawing.Size(144, 23);
            this.btnSubmitReview.TabIndex = 13;
            this.btnSubmitReview.Text = "Submit Review";
            this.btnSubmitReview.UseVisualStyleBackColor = true;
            this.btnSubmitReview.Click += new System.EventHandler(this.btnSubmitReview_Click);
            // 
            // txtSoundRating
            // 
            this.txtSoundRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoundRating.Location = new System.Drawing.Point(142, 107);
            this.txtSoundRating.Name = "txtSoundRating";
            this.txtSoundRating.Size = new System.Drawing.Size(52, 23);
            this.txtSoundRating.TabIndex = 37;
            // 
            // lblSoundRating
            // 
            this.lblSoundRating.AutoSize = true;
            this.lblSoundRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoundRating.Location = new System.Drawing.Point(35, 112);
            this.lblSoundRating.Name = "lblSoundRating";
            this.lblSoundRating.Size = new System.Drawing.Size(107, 15);
            this.lblSoundRating.TabIndex = 36;
            this.lblSoundRating.Text = "Rate Sound (0-10): ";
            // 
            // txtAtmosphereRating
            // 
            this.txtAtmosphereRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAtmosphereRating.Location = new System.Drawing.Point(342, 108);
            this.txtAtmosphereRating.Name = "txtAtmosphereRating";
            this.txtAtmosphereRating.Size = new System.Drawing.Size(52, 23);
            this.txtAtmosphereRating.TabIndex = 35;
            // 
            // lblAtmosphereRating
            // 
            this.lblAtmosphereRating.AutoSize = true;
            this.lblAtmosphereRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtmosphereRating.Location = new System.Drawing.Point(205, 112);
            this.lblAtmosphereRating.Name = "lblAtmosphereRating";
            this.lblAtmosphereRating.Size = new System.Drawing.Size(138, 15);
            this.lblAtmosphereRating.TabIndex = 34;
            this.lblAtmosphereRating.Text = "Rate Atmosphere (0-10): ";
            // 
            // lblRatingEnjoyment
            // 
            this.lblRatingEnjoyment.AutoSize = true;
            this.lblRatingEnjoyment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatingEnjoyment.Location = new System.Drawing.Point(12, 86);
            this.lblRatingEnjoyment.Name = "lblRatingEnjoyment";
            this.lblRatingEnjoyment.Size = new System.Drawing.Size(127, 15);
            this.lblRatingEnjoyment.TabIndex = 33;
            this.lblRatingEnjoyment.Text = "Rate enjoyment (0-10):";
            // 
            // lblFillArtistAndVenue
            // 
            this.lblFillArtistAndVenue.AutoSize = true;
            this.lblFillArtistAndVenue.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblFillArtistAndVenue.Location = new System.Drawing.Point(12, 39);
            this.lblFillArtistAndVenue.Name = "lblFillArtistAndVenue";
            this.lblFillArtistAndVenue.Size = new System.Drawing.Size(158, 25);
            this.lblFillArtistAndVenue.TabIndex = 38;
            this.lblFillArtistAndVenue.Text = "*Artist and Venue*";
            // 
            // frmReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 301);
            this.Controls.Add(this.lblFillArtistAndVenue);
            this.Controls.Add(this.txtSoundRating);
            this.Controls.Add(this.lblSoundRating);
            this.Controls.Add(this.txtAtmosphereRating);
            this.Controls.Add(this.lblAtmosphereRating);
            this.Controls.Add(this.lblRatingEnjoyment);
            this.Controls.Add(this.lblOptional);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtEnjoymentRating);
            this.Controls.Add(this.lblReview);
            this.Controls.Add(this.txtReview);
            this.Controls.Add(this.btnSubmitReview);
            this.Name = "frmReview";
            this.Text = "Review";
            this.Load += new System.EventHandler(this.frmReview_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOptional;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtEnjoymentRating;
        private System.Windows.Forms.Label lblReview;
        private System.Windows.Forms.RichTextBox txtReview;
        private System.Windows.Forms.Button btnSubmitReview;
        private System.Windows.Forms.TextBox txtSoundRating;
        private System.Windows.Forms.Label lblSoundRating;
        private System.Windows.Forms.TextBox txtAtmosphereRating;
        private System.Windows.Forms.Label lblAtmosphereRating;
        private System.Windows.Forms.Label lblRatingEnjoyment;
        private System.Windows.Forms.Label lblFillArtistAndVenue;
    }
}
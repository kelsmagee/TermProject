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
            this.lblOptional.Location = new System.Drawing.Point(42, 329);
            this.lblOptional.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOptional.Name = "lblOptional";
            this.lblOptional.Size = new System.Drawing.Size(78, 20);
            this.lblOptional.TabIndex = 18;
            this.lblOptional.Text = "(Optional)";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(600, 32);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 35);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtEnjoymentRating
            // 
            this.txtEnjoymentRating.Location = new System.Drawing.Point(207, 63);
            this.txtEnjoymentRating.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEnjoymentRating.Name = "txtEnjoymentRating";
            this.txtEnjoymentRating.Size = new System.Drawing.Size(76, 26);
            this.txtEnjoymentRating.TabIndex = 12;
            // 
            // lblReview
            // 
            this.lblReview.AutoSize = true;
            this.lblReview.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReview.Location = new System.Drawing.Point(34, 14);
            this.lblReview.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReview.Name = "lblReview";
            this.lblReview.Size = new System.Drawing.Size(162, 29);
            this.lblReview.TabIndex = 15;
            this.lblReview.Text = "Enter Review:";
            // 
            // txtReview
            // 
            this.txtReview.Location = new System.Drawing.Point(40, 146);
            this.txtReview.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtReview.Name = "txtReview";
            this.txtReview.Size = new System.Drawing.Size(670, 176);
            this.txtReview.TabIndex = 14;
            this.txtReview.Text = "";
            // 
            // btnSubmitReview
            // 
            this.btnSubmitReview.Location = new System.Drawing.Point(496, 334);
            this.btnSubmitReview.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSubmitReview.Name = "btnSubmitReview";
            this.btnSubmitReview.Size = new System.Drawing.Size(216, 35);
            this.btnSubmitReview.TabIndex = 13;
            this.btnSubmitReview.Text = "Submit Review";
            this.btnSubmitReview.UseVisualStyleBackColor = true;
            this.btnSubmitReview.Click += new System.EventHandler(this.btnSubmitReview_Click);
            // 
            // txtSoundRating
            // 
            this.txtSoundRating.Location = new System.Drawing.Point(207, 102);
            this.txtSoundRating.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoundRating.Name = "txtSoundRating";
            this.txtSoundRating.Size = new System.Drawing.Size(76, 26);
            this.txtSoundRating.TabIndex = 37;
            // 
            // lblSoundRating
            // 
            this.lblSoundRating.AutoSize = true;
            this.lblSoundRating.Location = new System.Drawing.Point(48, 106);
            this.lblSoundRating.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoundRating.Name = "lblSoundRating";
            this.lblSoundRating.Size = new System.Drawing.Size(149, 20);
            this.lblSoundRating.TabIndex = 36;
            this.lblSoundRating.Text = "Rate Sound (0-10): ";
            // 
            // txtAtmosphereRating
            // 
            this.txtAtmosphereRating.Location = new System.Drawing.Point(523, 99);
            this.txtAtmosphereRating.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAtmosphereRating.Name = "txtAtmosphereRating";
            this.txtAtmosphereRating.Size = new System.Drawing.Size(76, 26);
            this.txtAtmosphereRating.TabIndex = 35;
            // 
            // lblAtmosphereRating
            // 
            this.lblAtmosphereRating.AutoSize = true;
            this.lblAtmosphereRating.Location = new System.Drawing.Point(326, 102);
            this.lblAtmosphereRating.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAtmosphereRating.Name = "lblAtmosphereRating";
            this.lblAtmosphereRating.Size = new System.Drawing.Size(189, 20);
            this.lblAtmosphereRating.TabIndex = 34;
            this.lblAtmosphereRating.Text = "Rate Atmosphere (0-10): ";
            // 
            // lblRatingEnjoyment
            // 
            this.lblRatingEnjoyment.AutoSize = true;
            this.lblRatingEnjoyment.Location = new System.Drawing.Point(25, 66);
            this.lblRatingEnjoyment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRatingEnjoyment.Name = "lblRatingEnjoyment";
            this.lblRatingEnjoyment.Size = new System.Drawing.Size(171, 20);
            this.lblRatingEnjoyment.TabIndex = 33;
            this.lblRatingEnjoyment.Text = "Rate enjoyment (0-10):";
            // 
            // lblFillArtistAndVenue
            // 
            this.lblFillArtistAndVenue.AutoSize = true;
            this.lblFillArtistAndVenue.Location = new System.Drawing.Point(229, 19);
            this.lblFillArtistAndVenue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFillArtistAndVenue.Name = "lblFillArtistAndVenue";
            this.lblFillArtistAndVenue.Size = new System.Drawing.Size(140, 20);
            this.lblFillArtistAndVenue.TabIndex = 38;
            this.lblFillArtistAndVenue.Text = "*Artist and Venue*";
            // 
            // frmReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(738, 411);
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
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
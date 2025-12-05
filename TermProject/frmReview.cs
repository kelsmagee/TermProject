using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TermProject
{
    public partial class frmReview : Form
    {
        private int eventId;
        //private int userId;
        private User currentUser;
        DatabaseManager db = new DatabaseManager();

        public frmReview()
        {
            InitializeComponent();
        }
        public frmReview(int eventId, User user)
        {
            InitializeComponent();
            this.eventId = eventId;
            //this.userId = userId;
            this.currentUser = user;    
        }
        private void btnSubmitReview_Click(object sender, EventArgs e)
        {
            string enjoymentRating = txtEnjoymentRating.Text.Trim();
            string atmosphereRating = txtAtmosphereRating.Text.Trim();
            string soundRating = txtSoundRating.Text.Trim();
            string reviewText = txtReview.Text.Trim();

            if (string.IsNullOrWhiteSpace(enjoymentRating) ||
                            string.IsNullOrWhiteSpace(atmosphereRating) ||
                            string.IsNullOrWhiteSpace(soundRating))
            {
                MessageBox.Show("Please enter a rating fro all fields.");
                return;
            }

            if (!int.TryParse(enjoymentRating, out int enjoyment) || enjoyment < 1 || enjoyment > 10)
            {
                MessageBox.Show("Enjoyment rating must be an integer between 1 and 10.");
                return;
            }
            if (!int.TryParse(atmosphereRating, out int atmosphere) || atmosphere < 1 || atmosphere > 10)
            {
                MessageBox.Show("Atmosphere rating must be an integer between 1 and 10.");
                return;
            }
            if (!int.TryParse(soundRating, out int sound) || sound < 1 || sound > 10)
            {
                MessageBox.Show("Sound rating must be an integer between 1 and 10.");
                return;
            }
            Rating newReview = new Rating
            {
                EventID = this.eventId,
                //UserID = this.userId,
                RatingEnjoyment = enjoyment,
                RatingAtmosphere = atmosphere,
                RatingSoundQuality = sound,
                WrittenReview = reviewText,
                RatingDate = DateTime.Now
            };

            bool success = db.InsertRating(newReview);

            if (success)
            {
                MessageBox.Show("Review submitted successfully!");
                this.Close();

                frmAccount accountForm = new frmAccount(currentUser);
                accountForm.Show();
            }
            else
            {
                MessageBox.Show("Failed to submit review. Please try again.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            frmAccount accountForm = new frmAccount(currentUser);
            accountForm.Show();
        }
        private void LoadEventDetails()
        {
            Event eventDetails = db.GetEventById(this.eventId);

            if (eventDetails != null)
            {
                lblFillArtistAndVenue.Text = $"{eventDetails.ArtistName} at {eventDetails.Venue} on {eventDetails.EventDate.ToShortDateString()}";
            }
            else
            {
                lblFillArtistAndVenue.Text = "Event details not found.";
            }
        }

        private void frmReview_Load(object sender, EventArgs e)
        {
            LoadEventDetails();
        }
    }
}

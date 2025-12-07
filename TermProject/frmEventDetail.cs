using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace TermProject
{
    public partial class frmEventDetail : Form
    {
        private Event currentEvent;
        private User currentUser;
        private DatabaseManager db;

        public frmEventDetail(Event selectedEvent, User user)
        {
            InitializeComponent();
            currentEvent = selectedEvent;
            currentUser = user;
            db = new DatabaseManager();
        }

        private void frmEventDetail_Load(object sender, EventArgs e)
        {
            LoadEventInformation();
        }

        private void LoadEventInformation()
        {
            // Update labels
            lblArtist.Text = currentEvent.ArtistName;
            lblVenue.Text = "Venue: " + currentEvent.Venue;
            lblDate.Text = "Date: " + currentEvent.EventDate.ToShortDateString();
            lblPrice.Text = "Price: $" + currentEvent.TicketPrice.ToString("F2");

            LoadImage(currentEvent.ImagePath);
        }
        private void LoadImage(string imageURL)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(imageURL))
                {
                    picEvent.SizeMode = PictureBoxSizeMode.Zoom;
                    picEvent.Load(imageURL);
                }
                else
                {
                    picEvent.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error");
                picEvent.Image = null;
            }
        }
        private void btnBuyTickets_Click(object sender, EventArgs e)
        {
            frmBuyTicket buy = new frmBuyTicket(currentEvent, currentUser);
            buy.ShowDialog();

        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            List<Rating> reviews = db.GetRatingsByEvent(currentEvent.EventID);
            if (reviews.Count == 0)
            {
                MessageBox.Show("There are no reviews for this event yet.", "No Reviews", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            frmViewReviews reviewsForm = new frmViewReviews(currentEvent.EventID, currentUser);
            reviewsForm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

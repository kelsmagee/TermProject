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
            // --- Update labels ---
            lblArtist.Text = currentEvent.ArtistName;
            lblVenue.Text = "Venue: " + currentEvent.Venue;
            lblDate.Text = "Date: " + currentEvent.EventDate.ToShortDateString();
            lblPrice.Text = "Price: $" + currentEvent.TicketPrice.ToString("F2");

            // --- Load event image if available ---
            try
            {
                if (!string.IsNullOrWhiteSpace(currentEvent.ImagePath) &&
                    System.IO.File.Exists(currentEvent.ImagePath))
                {
                    picEvent.Image = Image.FromFile(currentEvent.ImagePath);
                    picEvent.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch
            {
                // silently ignore missing images
            }
        }

        private void btnBuyTickets_Click(object sender, EventArgs e)
        {
            frmBuyTicket buy = new frmBuyTicket(currentEvent, currentUser);
            buy.ShowDialog();

        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            //frmReview reviewForm = new frmReview(currentEvent.EventID, currentUser);
            //reviewForm.ShowDialog();
            // need to add in form to view reviews, one above brings to form to write review

        }
    }
}

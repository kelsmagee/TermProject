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
    public partial class frmViewReviews : Form
    {
        private int eventId;
        private User currentUser;
        private DatabaseManager db;
        public frmViewReviews(int eventId, User user)
        {
            InitializeComponent();
            this.eventId = eventId;
            this.currentUser = user;
            db = new DatabaseManager();
        }

        private void dgvReviews_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmViewReviews_Load(object sender, EventArgs e)
        {
            LoadEventDetails();
            LoadReviews();
        }
        private void LoadEventDetails()
        {
            Event currentEvent = db.GetEventById(eventId);
            if (currentEvent != null)
            {
                lblArtist.Text = currentEvent.ArtistName;
                lblVenue.Text = "Venue: " + currentEvent.Venue;
                lblDate.Text = "Date: " + currentEvent.EventDate.ToShortDateString();
            }

        }
        private void LoadReviews()
        {
        try
            {
                List<Rating> reviews = db.GetRatingsByEvent(eventId);
                dgvReviews.DataSource = reviews;

                dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvReviews.Font = new Font("Segoe UI", 10F);
                dgvReviews.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                dgvReviews.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvReviews.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                dgvReviews.Columns["RatingEnjoyment"].HeaderText = "Enjoyment";
                dgvReviews.Columns["RatingAtmosphere"].HeaderText = "Atmosphere";
                dgvReviews.Columns["RatingSoundQuality"].HeaderText = "Sound Quality";
                dgvReviews.Columns["WrittenReview"].HeaderText = "Review";
                dgvReviews.Columns["RatingDate"].HeaderText = "Date";

                dgvReviews.Columns["RatingID"].Visible = false;
                dgvReviews.Columns["EventID"].Visible = false;
                dgvReviews.Columns["UserID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reviews: {ex.Message}", "Error");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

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
    public partial class frmMain : Form
    {
        private User currentUser;
        private DatabaseManager db;
        private int eventId;
        private List<Event> events;
        public frmMain(User user)
        {
            InitializeComponent();
            currentUser = user;
            db = new DatabaseManager();
            LoadEvents();

            ddlSort.Items.Add("Artist (A-Z)");
            ddlSort.Items.Add("Artist (Z-A)");
            ddlSort.Items.Add("Date (Earliest)");
            ddlSort.Items.Add("Date (Latest)");
            ddlSort.Items.Add("Price (Lowest)");
            ddlSort.Items.Add("Price (Highest)");

            lblWelcome.Text = $"Welcome, {currentUser.Name}!";
        }

        private void LoadEvents()
        {
            events = db.GetAllEvents();
            DisplayEvents(events);
        }
        private void DisplayEvents(List<Event> eventsToDisplay)
        {
            dgvEvents.DataSource = null;
            dgvEvents.DataSource = eventsToDisplay;

            // format dgvEvents
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.Font = new Font("Segoe UI", 12F);
            dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dgvEvents.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvEvents.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvEvents.Columns["ArtistName"].HeaderText = "Artist";
            dgvEvents.Columns["EventDate"].HeaderText = "Date";
            dgvEvents.Columns["TicketPrice"].HeaderText = "Ticket Price";
            dgvEvents.Columns["TicketPrice"].DefaultCellStyle.Format = "c";
            dgvEvents.Columns["Description"].Visible = false;
            dgvEvents.Columns["EventID"].Visible = false;
            dgvEvents.Columns["MaxCapacity"].Visible = false;
            dgvEvents.Columns["ImagePath"].Visible = false;
        }
        private void btnAccount_Click(object sender, EventArgs e)
        {
            frmAccount AccountForm = new frmAccount(currentUser);
            AccountForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
           DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", 
                                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                currentUser = null;
                frmLogin LoginForm = new frmLogin();
                LoginForm.Show();

                this.Close();
            }
        }

        private void btnEventDetails_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count > 0)
            {
                int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);
                Event selectedEvent = db.GetEventById(eventId);

                if (selectedEvent != null)
                {
                    frmEventDetail eventDetailsForm = new frmEventDetail(selectedEvent, currentUser);
                    eventDetailsForm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Please select an event to view details.", "No Event Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChartData_Click(object sender, EventArgs e)
        {
            ChartData data = new ChartData(eventId, currentUser);
            data.ChartCreation(currentUser, eventId);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(search))
            {
                MessageBox.Show("Please enter a search.", "Empty Search",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // filter by artist or venue
            List<Event> filteredEvents = events.Where(ev =>
                ev.ArtistName.ToLower().Contains(search) ||
                ev.Venue.ToLower().Contains(search)
                 ).ToList();

            DisplayEvents(filteredEvents);

            if (filteredEvents.Count == 0)
            {
                MessageBox.Show($"No events found matching '{txtSearch.Text}'.");
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();  
            DisplayEvents(events);
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSort.SelectedIndex == -1) return;

            var currentEvents = (List<Event>)dgvEvents.DataSource;
            if (currentEvents == null) return;

            List<Event> sortedEvents;

            switch (ddlSort.SelectedItem.ToString())
            {
                case "Artist (A-Z)":
                    sortedEvents = currentEvents.OrderBy(ev => ev.ArtistName).ToList();
                    break;
                case "Artist (Z-A)":
                    sortedEvents = currentEvents.OrderByDescending(ev => ev.ArtistName).ToList();
                    break;
                case "Date (Earliest)":
                    sortedEvents = currentEvents.OrderBy(ev => ev.EventDate).ToList();
                    break;
                case "Date (Latest)":
                    sortedEvents = currentEvents.OrderByDescending(ev => ev.EventDate).ToList();
                    break;
                case "Price (Lowest)":
                    sortedEvents = currentEvents.OrderBy(ev => ev.TicketPrice).ToList();
                    break;
                case "Price (Highest)":
                    sortedEvents = currentEvents.OrderByDescending(ev => ev.TicketPrice).ToList();
                    break;
                default:
                    return;
            }

            DisplayEvents(sortedEvents);
        }
    }
}

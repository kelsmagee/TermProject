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

        public frmMain(User user)
        {
            InitializeComponent();
            currentUser = user;
            db = new DatabaseManager();
            LoadEvents();

            lblWelcome.Text = $"Welcome, {currentUser.Name}!";
        }

        private void LoadEvents()
        {
            List<Event> events = db.GetAllEvents();
            dgvEvents.DataSource = events;

            // format dgvEvents
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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
           DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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
    }
}

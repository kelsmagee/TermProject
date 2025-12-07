using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace TermProject
{
    public partial class frmAccount : Form
    {
        private User currentUser;
        private List<Ticket> userTickets;
        private DatabaseManager db = new DatabaseManager();


        public frmAccount(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void frmAccount_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {currentUser.Name}";
            lblEmail.Text = $"Email: {currentUser.Email}";
            lblCreated.Text = $"Member Since: {currentUser.CreatedAt.ToShortDateString()}";

            LoadUserTickets();
        }

        private void LoadUserTickets()
        {
            flowTickets.Controls.Clear();

            userTickets = db.GetTicketsByUser(currentUser.UserID);

            foreach (var t in userTickets)
            {
                Event ev = db.GetEventById(t.EventID);

                Panel panel = new Panel();
                panel.Width = 620;
                panel.Height = 120;
                panel.BorderStyle = BorderStyle.FixedSingle;

                Label lbl = new Label();
                lbl.Text = $"{ev.ArtistName} @ {ev.Venue}\n" +
                           $"Date: {ev.EventDate.ToShortDateString()}\n" +
                           $"Qty: {t.Quantity}\n" +
                           $"Purchased: {t.PurchaseDate.ToShortDateString()}";
                lbl.Font = new System.Drawing.Font("Segoe UI", 10F);
                lbl.Location = new System.Drawing.Point(10, 10);
                lbl.Size = new System.Drawing.Size(400, 100);

                Button btnEdit = new Button();
                btnEdit.Text = "Edit";
                btnEdit.Location = new System.Drawing.Point(450, 15);
                btnEdit.Width = 120;
                btnEdit.Click += (s, e) =>
                {
                    frmEdit editForm = new frmEdit(t);
                    editForm.ShowDialog();
                    LoadUserTickets();
                };

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel Ticket";
                btnCancel.Location = new System.Drawing.Point(450, 45);
                btnCancel.Width = 120;
                btnCancel.Click += (s, e) =>
                {
                    if (MessageBox.Show("Cancel this ticket?", "Confirm",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        db.DeleteTicket(t.TicketID);
                        LoadUserTickets();
                    }
                };

                Button btnReview = new Button();
                btnReview.Text = "Write Review";
                btnReview.Location = new System.Drawing.Point(450, 85);
                btnReview.Width = 120;
                btnReview.Click += (s, e) =>
                {
                    frmReview reviewForm = new frmReview(t.EventID, currentUser);
                    reviewForm.ShowDialog();
                    LoadUserTickets();
                };

                panel.Controls.Add(lbl);
                panel.Controls.Add(btnEdit);
                panel.Controls.Add(btnCancel);
                panel.Controls.Add(btnReview);

                flowTickets.Controls.Add(panel);
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}



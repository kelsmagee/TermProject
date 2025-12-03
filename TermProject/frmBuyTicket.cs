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
    public partial class frmBuyTicket : Form
    {
            private Event currentEvent;
            private User currentUser;
            private DatabaseManager db = new DatabaseManager();


        public frmBuyTicket(Event ev, User user)
            {
                InitializeComponent();
                currentEvent = ev;
                currentUser = user;
            }

            private void frmBuyTicket_Load(object sender, EventArgs e)
            {
                // Fill event information
                lblArtist.Text = currentEvent.ArtistName;
                lblVenue.Text = "Venue: " + currentEvent.Venue;
                lblDate.Text = "Date: " + currentEvent.EventDate.ToShortDateString();
                lblPrice.Text = "Price: $" + currentEvent.TicketPrice.ToString("F2");

                numQuantity.Minimum = 1;
                numQuantity.Value = 1;
            }

            private void btnPurchase_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtSeat.Text))
                {
                    MessageBox.Show("Please enter a seat number.");
                    return;
                }

                Ticket newTicket = new Ticket
                {
                    UserID = currentUser.UserID,
                    EventID = currentEvent.EventID,
                    Seat = txtSeat.Text.Trim(),
                    Quantity = (int)numQuantity.Value,
                    PurchaseDate = DateTime.Now
                };

            bool success = db.AddTicket(newTicket);


            if (success)
                {
                    MessageBox.Show("Ticket purchased successfully!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to purchase ticket.");
                }
            }
        }
    }

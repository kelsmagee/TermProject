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
    public partial class frmEdit : Form
    {
        private Ticket currentTicket;
        private DatabaseManager db = new DatabaseManager();
        private Event evt;

        public frmEdit(Ticket ticket)
        {
            InitializeComponent();
            currentTicket = ticket;
        }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            evt = db.GetEventById(currentTicket.EventID);
            LoadDetails();
        }

        private void LoadDetails()
        {
            lblEventName.Text = evt.ArtistName;
            lblArtist.Text = evt.ArtistName;
            lblDate.Text = evt.EventDate.ToShortDateString();
            lblPrice.Text = "$" + evt.TicketPrice.ToString("F2");

            txtSeat.Text = currentTicket.Seat;
            numQuantity.Value = currentTicket.Quantity;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            currentTicket.Seat = txtSeat.Text;
            currentTicket.Quantity = (int)numQuantity.Value;

            bool success = db.UpdateTicket(currentTicket);

            if (success)
            {
                MessageBox.Show("Ticket updated successfully.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update ticket.");
            }
        }

        private void btnCancelTicket_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure?", "Cancel Ticket",
                                          MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                bool success = db.DeleteTicket(currentTicket.TicketID);

                if (success)
                {
                    MessageBox.Show("Ticket cancelled.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Cancel failed.");
                }
            }
        }
    }
}
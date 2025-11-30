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

        public frmEventDetail(Event ev)
        {
            InitializeComponent();
            currentEvent = ev;
            LoadEvent();
        }

        private void LoadEvent()
        {
            lblTitle.Text = currentEvent.Title;
            lblDate.Text = "Date: " + currentEvent.Date.ToShortDateString();
            lblVenue.Text = "Venue: " + currentEvent.Venue;
            lblPrice.Text = "Price: $" + currentEvent.Price.ToString("F2");

           // dgvReviews.DataSource = ReviewManager.GetReviews(currentEvent.EventId);
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            int qty;

            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

           // Cart.AddItem(currentEvent, qty);
            MessageBox.Show("Tickets added to cart!");
        }
    }
}

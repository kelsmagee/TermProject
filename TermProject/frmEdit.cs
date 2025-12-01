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
        private int purchaseId;
        private string eventTitle;
        private int pricePerTicket;
        private int originalQuantity;
        private int originalPrice;
        public frmEdit(int purchaseId, string eventTitle)
        {
            InitializeComponent();
            //this.purchaseID = purchaseId;
            this.eventTitle = eventTitle;
        }

        public frmEdit()
        {
            InitializeComponent();
        }
        // load purchase details
        private void LoadPurchaseDetails()
        {
            //var purchaseDetails = DatabaseManager.GetPurchaseDetails(purchaseId);

            //// display event details
            //lblEventArtist.Text = purchaseDetails["ArtistName"].ToString();
            //lblVenue.Text = purchaseDetails["VenueName"].ToString();
            //lblDate.Text = Convert.ToDateTime(purchaseDetails["EventDate"]).ToString("MM/dd/yyyy");
            //lblPrice.Text = $"${purchaseDetails["PricePerTicket"]}";

            //pricePerTicket = Convert.ToDecimal(purchaseDetails["PricePerTicket"]);

            //originalPrice = Convert.ToInt32(purchaseDetails["PricePerTicket"]);
            //originalQuantity = Convert.ToInt32(purchaseDetails["Quantity"]);

            //txtQuantity.Text = originalQuantity.ToString();

            //UpdateTotalPrice();

        }

        private void UpdateTotalPrice()
        {
            //if (int.TryParse(txtQuantity.Text, out int updatedQuantity) && updatedQuantity > 0)
            //{
            //    decimal totalPrice = originalPrice * quantity;
            //    lblPrice.Text = $"${totalPrice}";
            //}
            //else
            //{
            //    lblPrice.Text = "$0";
            //}
        }
        

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel this purchase?", "Confirm Cancellation", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                //bool success = DatabaseManager.CancelPurchase(purchaseId);

                //if (success)
                //{
                //    MessageBox.Show("Order cancelled successfully. Your refund will be processed.",
                //           "Order Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    this.DialogResult = DialogResult.OK;
                //    this.Close();
                //}
                //else
                //{
                //    MessageBox.Show("Cancellation failed.");
                //}
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmAccount accountForm = new frmAccount();
            accountForm.Show();
            this.Close();
        }
    }
}

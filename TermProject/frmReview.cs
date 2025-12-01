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
    public partial class frmReview : Form
    {
        public frmReview()
        {
            InitializeComponent();
        }

        private void btnSubmitReview_Click(object sender, EventArgs e)
        {
            string rating = txtRating.Text.Trim();
            string reviewText = txtReview.Text.Trim();

            if (string.IsNullOrWhiteSpace(rating))
            {
                MessageBox.Show("Please enter a rating.");
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            frmAccount accountForm = new frmAccount();
            accountForm.Show();
        }
    }
}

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
        public frmAccount()
        {
            InitializeComponent();
        }

        private void frmAccount_Load(object sender, EventArgs e)
        {
            User u = Session.CurrentUser;

            lblName.Text = u.FullName;
            lblEmail.Text = u.Email;

            dgvHistory.DataSource = DatabaseManager.GetUserPurchases(u.UserId);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string newName = txtName.Text.Trim();

            if (!ValidationHelper.IsNotEmpty(newName))
            {
                MessageBox.Show("Name cannot be empty.");
                return;
            }

            Session.CurrentUser.FullName = newName;

            DatabaseManager.UpdateUser(Session.CurrentUser);

            lblName.Text = newName;

            MessageBox.Show("Account updated successfully.");
        }


        // in progress, need review class to finish -- Kelsey
        private void btnAddReview_Click(object sender, EventArgs e)
        {
            //if (dgvHistory.SelectedRows.Count == 0)
            //{
            //    MessageBox.Show("Please select a purchase to review.");
            //    return;
            //}

            //DataGridViewRow selectedRow = dgvHistory.SelectedRows[0];
            //int eventId = Convert.ToInt32(selectedRow.Cells["EventId"].Value);
            //string eventTitle = Convert.ToString(selectedRow.Cells["EventTitle"].Value);

            //frmReview reviewForm = new frmReview(eventId, eventTitle, );
            //reviewForm.ShowDialog();
        }   
        private void btnEditPurchase_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a purchase to edit.");
                return;
            }

            DataGridViewRow selectedRow = dgvHistory.SelectedRows[0];
            int purchaseId = Convert.ToInt32(selectedRow.Cells["PurchaseId"].Value);
            string eventTitle = Convert.ToString(selectedRow.Cells["EventTitle"].Value);

            frmEdit editForm = new frmEdit();
            editForm.ShowDialog();

        }

    }
}


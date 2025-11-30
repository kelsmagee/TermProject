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
    }
}


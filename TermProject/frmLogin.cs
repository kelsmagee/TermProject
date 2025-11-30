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
    public partial class frmLogin : Form
    {
        private DatabaseManager db;

        public frmLogin()
        {
            InitializeComponent();
            db = new DatabaseManager();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (!ValidationHelper.IsNotEmpty(email) ||
                !ValidationHelper.IsNotEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.");
                return;
            }

            User u = db.ValidateUser(email, password);
            if (u != null)
            {
                Session.CurrentUser = u;

                frmMain main = new frmMain(); // Sedley creates this
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid login credentials.");
            }
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            frmRegister reg = new frmRegister(); // Kelsey's form
            reg.Show();
        }
    }
}

    }
}

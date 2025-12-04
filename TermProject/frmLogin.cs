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
        private DatabaseManager db = new DatabaseManager();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Please enter both email and password.";
                lblError.Visible = true;
                return;
            }

            User user = db.AuthenticateUser(email, password);

            if (user == null)
            {
                lblError.Text = "Invalid email or password.";
                lblError.Visible = true;
                return;
            }

            // Success — log in user
            //frmMain main = new frmMain(user); // Sedley needs to create main form
            
            //frmMain main = new frmMain(); // Sedley needs to create main form

            this.Hide();
            //main.ShowDialog();
            this.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister register = new frmRegister();
            this.Hide();
            register.ShowDialog();
            this.Show();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

    }
}



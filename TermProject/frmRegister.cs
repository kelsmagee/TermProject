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
    public partial class frmRegister : Form
    {
        public static DatabaseManager dbManager; 

        public frmRegister()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
        }

        private void btnCreateAcct_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            // validation
            if (password != confirmPassword)
            {
                lblPasswordError.Text = "Passwords do not match.";
                lblPasswordError.Visible = true;
                return;
            }
            if (!IsValidEmail(email))
            {
                lblEmailError.Text = "Invalid email format.";
                lblEmailError.Visible = true;
                return;
            }
         
            User newUser = new User
            {
                Name = fullName,
                Email = email,
                Password = password
            };

            // calls CreateUser method from DatabaseManager
            newUser.CreatedAt = DateTime.Now;
            bool isCreated = dbManager.InsertUser(newUser);


            if (isCreated)
            {
                MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();

                // open login page after account creation
                frmLogin loginForm = new frmLogin();
                loginForm.Show();

            }
            else
            {
                MessageBox.Show("Username or Email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // validate email format
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            frmLogin loginForm = new frmLogin();
            loginForm.Show();
            this.Hide();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
           lblEmailError.Visible = false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblPasswordError.Visible = false;
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            lblPasswordError.Visible = false;
        }
    }
}

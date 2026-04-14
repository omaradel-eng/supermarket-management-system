using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;


namespace WinFormsApp11
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string fullName = textBoxFullName.Text.Trim();
            string email = textBoxEmail.Text.Trim();
            string phone = textBoxPhone.Text.Trim();
            string userName = textBoxUserName.Text.Trim();
            string password = textBoxPassword.Text.Trim();
            string confirm = textBoxConfirm.Text.Trim();

            // Basic validation
            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(userName) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Please fill required fields.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Password and confirmation do not match.");
                return;
            }

            // Check if username already exists
            using (var con = Db.GetConnection())
            using (var checkCmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM USERS WHERE UserName = @u", con))
            {
                checkCmd.Parameters.AddWithValue("@u", userName);
                long count = (long)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("This username is already taken.");
                    return;
                }
            }

            // Insert new user
            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                @"INSERT INTO USERS (FullName, Email, Phone, UserName, Password)
          VALUES (@f, @e, @p, @u, @pw)", con))
            {
                cmd.Parameters.AddWithValue("@f", fullName);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@u", userName);
                cmd.Parameters.AddWithValue("@pw", password);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Account created successfully. You can log in now.");
                    this.Close();   // back to login form
                }
                else
                {
                    MessageBox.Show("Failed to create account.");
                }
            }




        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }
    }
}

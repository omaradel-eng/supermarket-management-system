using System.Data.SQLite;
using WinFormsApp11;


namespace WinFormsApp11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void USER_NAME_CLICK(object sender, EventArgs e)

        {

        }


        private void button1_Click(object sender, EventArgs e)
        {

            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            if (checkBox1.Checked && !checkBox2.Checked)      // Admin
            {
                LoginAdmin(username, password);
            }
            else if (!checkBox1.Checked && checkBox2.Checked) // User
            {
                LoginUser(username, password);
            }
            else
            {
                MessageBox.Show("Please choose only one: Admin or User.");
            }



            


        }

            // these are helper functions
        private void LoginAdmin(string username, string password)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT AdminID, UserName FROM ADMINS WHERE UserName = @u AND Password = @p", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Session.UserId = reader.GetInt32(0);
                        Session.UserName = reader.GetString(1);
                        Session.IsAdmin = true;

                        Form2 adminForm = new Form2();
                        adminForm.Show();


                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid admin username or password.");
                    }
                }
            }
        }

        private void LoginUser(string username, string password)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT UserID, UserName FROM USERS WHERE UserName = @u AND Password = @p", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Session.UserId = reader.GetInt32(0);
                        Session.UserName = reader.GetString(1);
                        Session.IsAdmin = false;

                        Form5 shopForm = new Form5();
                        shopForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
        }








        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            

        }
    }

}

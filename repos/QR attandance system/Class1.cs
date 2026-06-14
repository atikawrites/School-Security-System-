using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace QR_attandance_system
{
    public partial class Form1 : Form
    {
        private MySqlConnection con;

        public Form1()
        {
            InitializeComponent();
            InitializeConnection();
        }

        private void InitializeConnection()
        {
            string connectionString = @"server=localhost;database=u288250035_attendencedb;userid=u288250035_attendenceuser;password=[YourPassword];";
            con = new MySqlConnection(connectionString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (con.State == ConnectionState.Open)
                {
                    MessageBox.Show("Connection Successful");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to database. Error: {ex.Message}");
            }
            finally
            {
                con.Close();
            }
        }

        private void LoginForm_Click(object sender, EventArgs e)
        {
            if (AuthenticateUser(user_text.Text, password_text.Text))
            {
                MessageBox.Show("Login Successful");
                this.Hide();
                MainForm mf = new MainForm();
                mf.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid username or password. If you are an admin, please enter the correct credentials.");
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM login_table WHERE Username = @Username AND Password = @Password", con);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            try
            {
                con.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read();  // True if user exists, false otherwise
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        // The event handlers for label1_Click, label2_Click, and user_text_TextChanged
        // seem to be empty and could be removed unless they are required for future use.
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QR_attandance_system
{
    public partial class Form1 : Form
    {

        private MySqlConnection con = new MySqlConnection();
        public Form1()
        {
            InitializeComponent();
            con.ConnectionString = @"server=localhost;database=user_info;userid=root;password=;";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            con.Open();
            if (con.State == ConnectionState.Open)
            {
                MessageBox.Show("Connect Sucessful");
                con.Close();

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void user_text_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd;
            MySqlDataReader rd;
            try
            {
                con.Open();
                cmd = new MySqlCommand();
                cmd.Connection = con; // Associate the command with the connection
                cmd.CommandText = "SELECT * FROM login_table WHERE Username =  '" + user_text.Text + "' AND Password = '" + password_text.Text + "' ";
                rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    MessageBox.Show("Successful");
                    this.Hide();
                    MainForm mf = new MainForm();
                    mf.ShowDialog();
                }
                else
                {
                    MessageBox.Show("IF YOU ARE ADMIN, PLEASE ENTER USERNAME AND PASSWORD");
                }
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}


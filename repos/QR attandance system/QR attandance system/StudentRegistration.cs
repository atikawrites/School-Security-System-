using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QR_attandance_system
{
    public partial class StudentRegistration : Form
    {
        private MySqlConnection con = new MySqlConnection();
        public StudentRegistration()
        {
            InitializeComponent();
            con.ConnectionString = @"server=localhost;database=user_info;userid=root;password=;";
        }
        string Gender;
        private void StudentRegistration_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //for QR code genrator
            QRCoder.QRCodeGenerator QG = new QRCoder.QRCodeGenerator();
            var MyData = QG.CreateQrCode(id_txt.Text, QRCoder.QRCodeGenerator.ECCLevel.H);
            var code = new QRCoder.QRCode(MyData);
            pictureBox3.Image = code.GetGraphic(100);

            try
            {
                //for image
                MemoryStream ms = new MemoryStream();
                pictureBox2.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] Photo = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(Photo, 0, Photo.Length);
                //Connect DB Connection
                con.Open();
                MySqlCommand coman = new MySqlCommand();
                coman.Connection = con;
                coman.CommandText = "Insert Into registration_tb (ID,Name,FatherName,EmailAddress,DateOfBirth,Class,PhoneNumber,Gender,Photo) values ('" + ids_text.Text + "','" + name_text.Text + "','" + fname_txt.Text + "','" + mailasddress.Text + "','" + dobstudent.Text + "','" + classtext.Text + "','" + phonetext.Text + "','" + Gender + "',@photo)";
                coman.Parameters.AddWithValue("@photo", Photo);
                coman.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }

            //For Save Folder Generate qrcode Image
            string initialDIR = @"C:\Users\kambo\Desktop\QR_files";
            var dialog = new SaveFileDialog();
            dialog.InitialDirectory = initialDIR;
            dialog.Filter = "PNG Images (*.png)|*.png|JPEG Images (*.jpeg)|*.jpeg|BMP Images (*.bmp)|*.bmp|GIF Images (*.gif)|*.gif";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox3.Image.Save(dialog.FileName);

            }

        }

        private void male_CheckedChanged(object sender, EventArgs e)
        {
            Gender = "Male";
        }

        private void female_CheckedChanged(object sender, EventArgs e)
        {
            Gender = "Female";
        }

        private void picture_Click(object sender, EventArgs e)
        {
            //for upload image
            OpenFileDialog fd = new OpenFileDialog();   
            if (fd.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = Image.FromFile(fd.FileName);
            }
        }
    }
}



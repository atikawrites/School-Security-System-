namespace QR_attandance_system
{
    partial class StudentRegistration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRegistration));
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.picture = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.id_txt = new System.Windows.Forms.Label();
            this.name_lbl = new System.Windows.Forms.Label();
            this.ids_text = new System.Windows.Forms.TextBox();
            this.name_text = new System.Windows.Forms.TextBox();
            this.mailasddress = new System.Windows.Forms.TextBox();
            this.fname_txt = new System.Windows.Forms.TextBox();
            this.email = new System.Windows.Forms.Label();
            this.father_name = new System.Windows.Forms.Label();
            this.dob = new System.Windows.Forms.Label();
            this.dobstudent = new System.Windows.Forms.DateTimePicker();
            this.phonetext = new System.Windows.Forms.TextBox();
            this.classtext = new System.Windows.Forms.TextBox();
            this.phno = new System.Windows.Forms.Label();
            this.cl = new System.Windows.Forms.Label();
            this.gender = new System.Windows.Forms.Label();
            this.male = new System.Windows.Forms.RadioButton();
            this.female = new System.Windows.Forms.RadioButton();
            this.save = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 17);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(140, 20);
            this.label9.TabIndex = 4;
            this.label9.Text = "USER PROFILE";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.picture);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 91);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(172, 550);
            this.panel1.TabIndex = 9;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // picture
            // 
            this.picture.ForeColor = System.Drawing.Color.Orange;
            this.picture.Location = new System.Drawing.Point(46, 210);
            this.picture.Name = "picture";
            this.picture.Size = new System.Drawing.Size(81, 30);
            this.picture.TabIndex = 28;
            this.picture.Text = "Picture";
            this.picture.UseVisualStyleBackColor = true;
            this.picture.Click += new System.EventHandler(this.picture_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Location = new System.Drawing.Point(31, 54);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(112, 137);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Orange;
            this.label2.Location = new System.Drawing.Point(145, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(778, 42);
            this.label2.TabIndex = 4;
            this.label2.Text = "STUDENT ATTENDANCE REGISTRATION\r\n";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(90, 91);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(960, 91);
            this.panel2.TabIndex = 8;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox3.Location = new System.Drawing.Point(680, 131);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(261, 250);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 11;
            this.pictureBox3.TabStop = false;
            // 
            // id_txt
            // 
            this.id_txt.AutoSize = true;
            this.id_txt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id_txt.Location = new System.Drawing.Point(231, 135);
            this.id_txt.Name = "id_txt";
            this.id_txt.Size = new System.Drawing.Size(22, 16);
            this.id_txt.TabIndex = 11;
            this.id_txt.Text = "ID";
            // 
            // name_lbl
            // 
            this.name_lbl.AutoSize = true;
            this.name_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_lbl.Location = new System.Drawing.Point(231, 179);
            this.name_lbl.Name = "name_lbl";
            this.name_lbl.Size = new System.Drawing.Size(48, 16);
            this.name_lbl.TabIndex = 12;
            this.name_lbl.Text = "Name";
            // 
            // ids_text
            // 
            this.ids_text.Location = new System.Drawing.Point(377, 131);
            this.ids_text.Name = "ids_text";
            this.ids_text.Size = new System.Drawing.Size(214, 20);
            this.ids_text.TabIndex = 13;
            // 
            // name_text
            // 
            this.name_text.Location = new System.Drawing.Point(377, 178);
            this.name_text.Name = "name_text";
            this.name_text.Size = new System.Drawing.Size(214, 20);
            this.name_text.TabIndex = 14;
            // 
            // mailasddress
            // 
            this.mailasddress.Location = new System.Drawing.Point(377, 271);
            this.mailasddress.Name = "mailasddress";
            this.mailasddress.Size = new System.Drawing.Size(214, 20);
            this.mailasddress.TabIndex = 18;
            // 
            // fname_txt
            // 
            this.fname_txt.Location = new System.Drawing.Point(377, 224);
            this.fname_txt.Name = "fname_txt";
            this.fname_txt.Size = new System.Drawing.Size(214, 20);
            this.fname_txt.TabIndex = 17;
            // 
            // email
            // 
            this.email.AutoSize = true;
            this.email.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email.Location = new System.Drawing.Point(231, 272);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(108, 16);
            this.email.TabIndex = 16;
            this.email.Text = "Email Address";
            // 
            // father_name
            // 
            this.father_name.AutoSize = true;
            this.father_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.father_name.Location = new System.Drawing.Point(231, 228);
            this.father_name.Name = "father_name";
            this.father_name.Size = new System.Drawing.Size(96, 16);
            this.father_name.TabIndex = 15;
            this.father_name.Text = "Father Name";
            // 
            // dob
            // 
            this.dob.AutoSize = true;
            this.dob.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dob.Location = new System.Drawing.Point(231, 324);
            this.dob.Name = "dob";
            this.dob.Size = new System.Drawing.Size(94, 16);
            this.dob.TabIndex = 19;
            this.dob.Text = "Date Of Birth";
            // 
            // dobstudent
            // 
            this.dobstudent.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dobstudent.Location = new System.Drawing.Point(377, 320);
            this.dobstudent.Name = "dobstudent";
            this.dobstudent.Size = new System.Drawing.Size(214, 20);
            this.dobstudent.TabIndex = 20;
            // 
            // phonetext
            // 
            this.phonetext.Location = new System.Drawing.Point(377, 413);
            this.phonetext.Name = "phonetext";
            this.phonetext.Size = new System.Drawing.Size(214, 20);
            this.phonetext.TabIndex = 24;
            // 
            // classtext
            // 
            this.classtext.Location = new System.Drawing.Point(377, 365);
            this.classtext.Name = "classtext";
            this.classtext.Size = new System.Drawing.Size(214, 20);
            this.classtext.TabIndex = 23;
            // 
            // phno
            // 
            this.phno.AutoSize = true;
            this.phno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phno.Location = new System.Drawing.Point(231, 414);
            this.phno.Name = "phno";
            this.phno.Size = new System.Drawing.Size(109, 16);
            this.phno.TabIndex = 22;
            this.phno.Text = "Phone Number";
            // 
            // cl
            // 
            this.cl.AutoSize = true;
            this.cl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cl.Location = new System.Drawing.Point(231, 369);
            this.cl.Name = "cl";
            this.cl.Size = new System.Drawing.Size(46, 16);
            this.cl.TabIndex = 21;
            this.cl.Text = "Class";
            // 
            // gender
            // 
            this.gender.AutoSize = true;
            this.gender.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gender.Location = new System.Drawing.Point(231, 461);
            this.gender.Name = "gender";
            this.gender.Size = new System.Drawing.Size(58, 16);
            this.gender.TabIndex = 25;
            this.gender.Text = "Gender";
            // 
            // male
            // 
            this.male.AutoSize = true;
            this.male.Location = new System.Drawing.Point(381, 460);
            this.male.Name = "male";
            this.male.Size = new System.Drawing.Size(48, 17);
            this.male.TabIndex = 26;
            this.male.TabStop = true;
            this.male.Text = "Male";
            this.male.UseVisualStyleBackColor = true;
            this.male.CheckedChanged += new System.EventHandler(this.male_CheckedChanged);
            // 
            // female
            // 
            this.female.AutoSize = true;
            this.female.Location = new System.Drawing.Point(461, 460);
            this.female.Name = "female";
            this.female.Size = new System.Drawing.Size(59, 17);
            this.female.TabIndex = 27;
            this.female.TabStop = true;
            this.female.Text = "Female";
            this.female.UseVisualStyleBackColor = true;
            this.female.CheckedChanged += new System.EventHandler(this.female_CheckedChanged);
            // 
            // save
            // 
            this.save.ForeColor = System.Drawing.Color.Orange;
            this.save.Location = new System.Drawing.Point(285, 518);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(81, 30);
            this.save.TabIndex = 29;
            this.save.Text = "Save";
            this.save.UseVisualStyleBackColor = true;
            this.save.Click += new System.EventHandler(this.button2_Click);
            // 
            // update
            // 
            this.update.ForeColor = System.Drawing.Color.Orange;
            this.update.Location = new System.Drawing.Point(392, 518);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(81, 30);
            this.update.TabIndex = 30;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            // 
            // delete
            // 
            this.delete.ForeColor = System.Drawing.Color.Orange;
            this.delete.Location = new System.Drawing.Point(510, 518);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(81, 30);
            this.delete.TabIndex = 31;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = true;
            // 
            // StudentRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Orange;
            this.ClientSize = new System.Drawing.Size(960, 641);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.update);
            this.Controls.Add(this.save);
            this.Controls.Add(this.female);
            this.Controls.Add(this.male);
            this.Controls.Add(this.gender);
            this.Controls.Add(this.phonetext);
            this.Controls.Add(this.classtext);
            this.Controls.Add(this.phno);
            this.Controls.Add(this.cl);
            this.Controls.Add(this.dobstudent);
            this.Controls.Add(this.dob);
            this.Controls.Add(this.mailasddress);
            this.Controls.Add(this.fname_txt);
            this.Controls.Add(this.email);
            this.Controls.Add(this.father_name);
            this.Controls.Add(this.name_text);
            this.Controls.Add(this.ids_text);
            this.Controls.Add(this.name_lbl);
            this.Controls.Add(this.id_txt);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "StudentRegistration";
            this.Text = "StudentRegistration";
            this.Load += new System.EventHandler(this.StudentRegistration_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label id_txt;
        private System.Windows.Forms.Label name_lbl;
        private System.Windows.Forms.TextBox ids_text;
        private System.Windows.Forms.TextBox name_text;
        private System.Windows.Forms.TextBox mailasddress;
        private System.Windows.Forms.TextBox fname_txt;
        private System.Windows.Forms.Label email;
        private System.Windows.Forms.Label father_name;
        private System.Windows.Forms.Label dob;
        private System.Windows.Forms.DateTimePicker dobstudent;
        private System.Windows.Forms.TextBox phonetext;
        private System.Windows.Forms.TextBox classtext;
        private System.Windows.Forms.Label phno;
        private System.Windows.Forms.Label cl;
        private System.Windows.Forms.Label gender;
        private System.Windows.Forms.RadioButton male;
        private System.Windows.Forms.RadioButton female;
        private System.Windows.Forms.Button picture;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
    }
}
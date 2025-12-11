namespace Enggat_Crud
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            label1 = new Label();
            cmbYear = new ComboBox();
            cmbProgram = new ComboBox();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            button1 = new Button();
            label4 = new Label();
            label3 = new Label();
            txtID = new TextBox();
            label2 = new Label();
            txtName = new TextBox();
            button2 = new Button();
            label5 = new Label();
            splitContainer1 = new SplitContainer();
            dtpDate = new DateTimePicker();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(7, 90);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(683, 458);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(194, 498);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 43);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 127);
            label1.Name = "label1";
            label1.Size = new Size(304, 27);
            label1.TabIndex = 1;
            label1.Text = "Student's Management System";
            // 
            // cmbYear
            // 
            cmbYear.FormattingEnabled = true;
            cmbYear.Items.AddRange(new object[] { "1st", "2nd", "3rd", "4th" });
            cmbYear.Location = new Point(112, 368);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(216, 31);
            cmbYear.TabIndex = 8;
            // 
            // cmbProgram
            // 
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Items.AddRange(new object[] { "SCJE", "CBA", "CCS", "CTED", "CAFSOE" });
            cmbProgram.Location = new Point(112, 305);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(216, 31);
            cmbProgram.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.student;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(306, 112);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(7, 51);
            label7.Name = "label7";
            label7.Size = new Size(112, 33);
            label7.TabIndex = 11;
            label7.Text = "Students";
            // 
            // button1
            // 
            button1.BackColor = Color.AliceBlue;
            button1.FlatAppearance.BorderSize = 0;
            button1.Location = new Point(465, 41);
            button1.Name = "button1";
            button1.Size = new Size(93, 43);
            button1.TabIndex = 11;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label4.Location = new Point(10, 368);
            label4.Name = "label4";
            label4.Size = new Size(102, 23);
            label4.TabIndex = 4;
            label4.Text = "Year Level";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label3.Location = new Point(10, 305);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 2;
            label3.Text = "Program";
            // 
            // txtID
            // 
            txtID.Location = new Point(97, 184);
            txtID.Name = "txtID";
            txtID.Size = new Size(221, 30);
            txtID.TabIndex = 0;
            txtID.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label2.Location = new Point(12, 235);
            label2.Name = "label2";
            label2.Size = new Size(59, 23);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(112, 235);
            txtName.Name = "txtName";
            txtName.Size = new Size(221, 30);
            txtName.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.AliceBlue;
            button2.FlatAppearance.BorderSize = 0;
            button2.Location = new Point(576, 41);
            button2.Name = "button2";
            button2.Size = new Size(93, 43);
            button2.TabIndex = 11;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 184);
            label5.Name = "label5";
            label5.Size = new Size(31, 23);
            label5.TabIndex = 1;
            label5.Text = "ID";
            label5.Visible = false;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = SystemColors.GradientInactiveCaption;
            splitContainer1.Panel1.Controls.Add(btnAdd);
            splitContainer1.Panel1.Controls.Add(dtpDate);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(cmbYear);
            splitContainer1.Panel1.Controls.Add(cmbProgram);
            splitContainer1.Panel1.Controls.Add(pictureBox1);
            splitContainer1.Panel1.Controls.Add(label6);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(txtID);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(txtName);
            splitContainer1.Panel1.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = SystemColors.GradientInactiveCaption;
            splitContainer1.Panel2.Controls.Add(label7);
            splitContainer1.Panel2.Controls.Add(button1);
            splitContainer1.Panel2.Controls.Add(button2);
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(1058, 562);
            splitContainer1.SplitterDistance = 353;
            splitContainer1.TabIndex = 1;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(128, 427);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(216, 30);
            dtpDate.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label6.Location = new Point(8, 427);
            label6.Name = "label6";
            label6.Size = new Size(125, 23);
            label6.TabIndex = 4;
            label6.Text = "Date Created";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1058, 562);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAdd;
        private Label label1;
        private ComboBox cmbYear;
        private ComboBox cmbProgram;
        private PictureBox pictureBox1;
        private Label label7;
        private Button button1;
        private Label label4;
        private Label label3;
        private TextBox txtID;
        private Label label2;
        private TextBox txtName;
        private Button button2;
        private Label label5;
        private SplitContainer splitContainer1;
        private DateTimePicker dtpDate;
        private Label label6;
    }
}

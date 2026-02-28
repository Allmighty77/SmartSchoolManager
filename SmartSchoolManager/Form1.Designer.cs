namespace SmartSchoolManager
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
            txtName = new TextBox();
            txtClass = new TextBox();
            txtAge = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            txtStudentId = new TextBox();
            txtScore = new TextBox();
            txtSubject = new TextBox();
            btnAddGrade = new Button();
            btnAverage = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.ScrollBar;
            txtName.Location = new Point(79, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 0;
            txtName.Text = "entrer votre nom";
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // txtClass
            // 
            txtClass.BackColor = SystemColors.ScrollBar;
            txtClass.Location = new Point(79, 108);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(100, 23);
            txtClass.TabIndex = 1;
            txtClass.Text = "entrer votre classe";
            // 
            // txtAge
            // 
            txtAge.BackColor = SystemColors.ScrollBar;
            txtAge.Location = new Point(79, 79);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 2;
            txtAge.Text = "entrer votre age";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 53);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 3;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(469, 278);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 111);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 5;
            label3.Text = "Classe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 82);
            label4.Name = "label4";
            label4.Size = new Size(28, 15);
            label4.TabIndex = 6;
            label4.Text = "Age";
            label4.Click += label4_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Location = new Point(164, 152);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 21);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "ajouter";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Gainsboro;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(191, 375);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(486, 143);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtStudentId
            // 
            txtStudentId.BackColor = SystemColors.ScrollBar;
            txtStudentId.Location = new Point(791, 27);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(100, 23);
            txtStudentId.TabIndex = 9;
            txtStudentId.Text = "entre votre id";
            // 
            // txtScore
            // 
            txtScore.BackColor = SystemColors.ScrollBar;
            txtScore.Location = new Point(791, 85);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(100, 23);
            txtScore.TabIndex = 10;
            txtScore.Text = "entrer les notes";
            // 
            // txtSubject
            // 
            txtSubject.BackColor = SystemColors.ScrollBar;
            txtSubject.Location = new Point(791, 56);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(100, 23);
            txtSubject.TabIndex = 11;
            txtSubject.Text = "entrer la matiere";
            // 
            // btnAddGrade
            // 
            btnAddGrade.BackColor = Color.LightGreen;
            btnAddGrade.Location = new Point(696, 150);
            btnAddGrade.Name = "btnAddGrade";
            btnAddGrade.Size = new Size(115, 23);
            btnAddGrade.TabIndex = 12;
            btnAddGrade.Text = "ajouter note";
            btnAddGrade.UseVisualStyleBackColor = false;
            btnAddGrade.Click += btnAddGrade_Click_1;
            // 
            // btnAverage
            // 
            btnAverage.BackColor = Color.LightGreen;
            btnAverage.Location = new Point(891, 148);
            btnAverage.Name = "btnAverage";
            btnAverage.Size = new Size(132, 23);
            btnAverage.TabIndex = 13;
            btnAverage.Text = "calculer moyenne";
            btnAverage.UseVisualStyleBackColor = false;
            btnAverage.Click += btnAverage_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(754, 35);
            label5.Name = "label5";
            label5.Size = new Size(17, 15);
            label5.TabIndex = 14;
            label5.Text = "Id";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(734, 64);
            label6.Name = "label6";
            label6.Size = new Size(47, 15);
            label6.TabIndex = 15;
            label6.Text = "Matiére";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(738, 88);
            label7.Name = "label7";
            label7.Size = new Size(33, 15);
            label7.TabIndex = 16;
            label7.Text = "Note";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(683, 495);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 17;
            button1.Text = "supprimer";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1022, 605);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnAverage);
            Controls.Add(btnAddGrade);
            Controls.Add(txtSubject);
            Controls.Add(txtScore);
            Controls.Add(txtStudentId);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAge);
            Controls.Add(txtClass);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "SmartSchool Manager";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtClass;
        private TextBox txtAge;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private TextBox txtStudentId;
        private TextBox txtScore;
        private TextBox txtSubject;
        private Button btnAddGrade;
        private Button btnAverage;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;
    }
}

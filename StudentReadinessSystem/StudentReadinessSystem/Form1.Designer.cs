namespace StudentReadinessSystem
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtStudentNum = new TextBox();
            cmbYear = new ComboBox();
            txtCourse = new TextBox();
            btnCheck = new Button();
            rtxtDisplay = new RichTextBox();
            txtAge = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(116, 32);
            label1.Name = "label1";
            label1.Size = new Size(358, 40);
            label1.TabIndex = 0;
            label1.Text = "Student Readiness System";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(73, 116);
            label2.Name = "label2";
            label2.Size = new Size(113, 17);
            label2.TabIndex = 1;
            label2.Text = "Enter your name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(73, 210);
            label3.Name = "label3";
            label3.Size = new Size(182, 17);
            label3.TabIndex = 2;
            label3.Text = "Enter your Student Number:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(73, 256);
            label4.Name = "label4";
            label4.Size = new Size(216, 17);
            label4.TabIndex = 3;
            label4.Text = "Enter your current year of studies:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(73, 304);
            label5.Name = "label5";
            label5.Size = new Size(119, 17);
            label5.TabIndex = 4;
            label5.Text = "Enter your course:";
            // 
            // txtName
            // 
            txtName.Location = new Point(386, 115);
            txtName.Name = "txtName";
            txtName.Size = new Size(174, 23);
            txtName.TabIndex = 5;
            // 
            // txtStudentNum
            // 
            txtStudentNum.Location = new Point(386, 209);
            txtStudentNum.Name = "txtStudentNum";
            txtStudentNum.Size = new Size(174, 23);
            txtStudentNum.TabIndex = 6;
            // 
            // cmbYear
            // 
            cmbYear.FormattingEnabled = true;
            cmbYear.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbYear.Location = new Point(386, 255);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(174, 23);
            cmbYear.TabIndex = 7;
            cmbYear.SelectedIndexChanged += cmbYear_SelectedIndexChanged;
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(386, 303);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(174, 23);
            txtCourse.TabIndex = 8;
            // 
            // btnCheck
            // 
            btnCheck.BackColor = Color.DarkRed;
            btnCheck.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheck.ForeColor = Color.White;
            btnCheck.Location = new Point(437, 366);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(123, 30);
            btnCheck.TabIndex = 9;
            btnCheck.Text = "Check Readiness";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // rtxtDisplay
            // 
            rtxtDisplay.Location = new Point(73, 410);
            rtxtDisplay.Name = "rtxtDisplay";
            rtxtDisplay.Size = new Size(271, 146);
            rtxtDisplay.TabIndex = 10;
            rtxtDisplay.Text = "";
            rtxtDisplay.TextChanged += rtxtDisplay_TextChanged;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(386, 167);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(174, 23);
            txtAge.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(73, 168);
            label6.Name = "label6";
            label6.Size = new Size(103, 17);
            label6.TabIndex = 12;
            label6.Text = "Enter your Age:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(646, 588);
            Controls.Add(label6);
            Controls.Add(txtAge);
            Controls.Add(rtxtDisplay);
            Controls.Add(btnCheck);
            Controls.Add(txtCourse);
            Controls.Add(cmbYear);
            Controls.Add(txtStudentNum);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtStudentNum;
        private ComboBox cmbYear;
        private TextBox txtCourse;
        private Button btnCheck;
        private RichTextBox rtxtDisplay;
        private TextBox txtAge;
        private Label label6;
    }
}

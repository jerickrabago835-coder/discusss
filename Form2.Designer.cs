namespace form1
{
    partial class Form2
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
            lbl1 = new Label();
            label1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl5 = new Label();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtAge = new TextBox();
            btn1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(99, 50);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(273, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "Register Student Information";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(74, 118);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 1;
            label1.Text = "First Name:";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl2.Location = new Point(77, 161);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(109, 25);
            lbl2.TabIndex = 2;
            lbl2.Text = "Last Name:";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl3.Location = new Point(91, 200);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(79, 25);
            lbl3.TabIndex = 3;
            lbl3.Text = "Course:";
            lbl3.Click += label3_Click;
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl5.Location = new Point(99, 291);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(52, 25);
            lbl5.TabIndex = 5;
            lbl5.Text = "Age:";
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(192, 123);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(180, 23);
            txtFirstname.TabIndex = 6;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(192, 161);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(180, 23);
            txtLastname.TabIndex = 7;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(192, 205);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(180, 23);
            cmbCourse.TabIndex = 8;
            cmbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(192, 250);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(180, 23);
            cmbSection.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(192, 296);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(180, 23);
            txtAge.TabIndex = 10;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(192, 342);
            btn1.Name = "btn1";
            btn1.Size = new Size(180, 32);
            btn1.TabIndex = 11;
            btn1.Text = "SAVE RECORD";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(91, 205);
            label2.Name = "label2";
            label2.Size = new Size(79, 25);
            label2.TabIndex = 3;
            label2.Text = "Course:";
            label2.Click += label3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(91, 250);
            label3.Name = "label3";
            label3.Size = new Size(83, 25);
            label3.TabIndex = 4;
            label3.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(99, 296);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 5;
            label4.Text = "Age:";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 448);
            Controls.Add(btn1);
            Controls.Add(txtAge);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(label4);
            Controls.Add(lbl5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(label1);
            Controls.Add(lbl1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label label1;
        private Label lbl2;
        private Label lbl3;
        private Label lbl5;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtAge;
        private Button btn1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
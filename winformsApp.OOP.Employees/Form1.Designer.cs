namespace winformsApp.OOP.Employees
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
            txtRate = new Label();
            txtName = new TextBox();
            txtSalary = new TextBox();
            txtHour = new TextBox();
            textBox4 = new TextBox();
            rdoFullTime = new RadioButton();
            rdoPartTime = new RadioButton();
            label4 = new Label();
            lblresult = new Label();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(105, 67);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "ชื่อพนักงาน (txtName)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 109);
            label2.Name = "label2";
            label2.Size = new Size(179, 20);
            label2.TabIndex = 1;
            label2.Text = "เงินเดือนพนักงาน (txtSalary)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(75, 150);
            label3.Name = "label3";
            label3.Size = new Size(145, 20);
            label3.TabIndex = 2;
            label3.Text = "ชั่วโมงทำงาน (txtHour)";
            // 
            // txtRate
            // 
            txtRate.AutoSize = true;
            txtRate.Location = new Point(87, 192);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(133, 20);
            txtRate.TabIndex = 3;
            txtRate.Text = "ค่าตอบแทน(txtRate)";
            // 
            // txtName
            // 
            txtName.Location = new Point(258, 64);
            txtName.Name = "txtName";
            txtName.Size = new Size(280, 27);
            txtName.TabIndex = 4;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(226, 106);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(125, 27);
            txtSalary.TabIndex = 5;
            // 
            // txtHour
            // 
            txtHour.Location = new Point(226, 147);
            txtHour.Name = "txtHour";
            txtHour.Size = new Size(125, 27);
            txtHour.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(226, 189);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 7;
            // 
            // rdoFullTime
            // 
            rdoFullTime.AutoSize = true;
            rdoFullTime.Location = new Point(131, 238);
            rdoFullTime.Name = "rdoFullTime";
            rdoFullTime.Size = new Size(172, 24);
            rdoFullTime.TabIndex = 8;
            rdoFullTime.TabStop = true;
            rdoFullTime.Text = "เต็มเวลา (rdoPartTime)";
            rdoFullTime.UseVisualStyleBackColor = true;
            // 
            // rdoPartTime
            // 
            rdoPartTime.AutoSize = true;
            rdoPartTime.Location = new Point(131, 268);
            rdoPartTime.Name = "rdoPartTime";
            rdoPartTime.Size = new Size(170, 24);
            rdoPartTime.TabIndex = 9;
            rdoPartTime.TabStop = true;
            rdoPartTime.Text = "ชั่วคราว (rdoPartTime)";
            rdoPartTime.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(422, 238);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 10;
            label4.Text = "เงินที่ได้รับ";
            // 
            // lblresult
            // 
            lblresult.BackColor = Color.MediumPurple;
            lblresult.Font = new Font("Segoe UI", 25F);
            lblresult.Location = new Point(422, 268);
            lblresult.Name = "lblresult";
            lblresult.Size = new Size(319, 125);
            lblresult.TabIndex = 11;
            lblresult.Text = "lblResult";
            lblresult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(584, 67);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(157, 117);
            btnCalculate.TabIndex = 12;
            btnCalculate.Text = "คำนวนค่าตอบแทน (btnCalculate)";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculate);
            Controls.Add(lblresult);
            Controls.Add(label4);
            Controls.Add(rdoPartTime);
            Controls.Add(rdoFullTime);
            Controls.Add(textBox4);
            Controls.Add(txtHour);
            Controls.Add(txtSalary);
            Controls.Add(txtName);
            Controls.Add(txtRate);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "ระบบคำนวณเงินเดือนพนักงาน";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label txtRate;
        private TextBox txtName;
        private TextBox txtSalary;
        private TextBox txtHour;
        private TextBox textBox4;
        private RadioButton rdoFullTime;
        private RadioButton rdoPartTime;
        private Label label4;
        private Label lblresult;
        private Button btnCalculate;
    }
}

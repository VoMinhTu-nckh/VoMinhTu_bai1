namespace VoMinhTu_bai1
{
    partial class Bai2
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
            label1 = new Label();
            label2 = new Label();
            txtMonth = new TextBox();
            txtYear = new TextBox();
            btncac = new Button();
            txtNgay = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(157, 99);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "tháng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(307, 102);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 1;
            label2.Text = "năm";
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(201, 99);
            txtMonth.Name = "txtMonth";
            txtMonth.Size = new Size(100, 23);
            txtMonth.TabIndex = 2;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(344, 99);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(100, 23);
            txtYear.TabIndex = 3;
            // 
            // btncac
            // 
            btncac.Location = new Point(201, 158);
            btncac.Name = "btncac";
            btncac.Size = new Size(75, 23);
            btncac.TabIndex = 4;
            btncac.Text = "tính ngày";
            btncac.UseVisualStyleBackColor = true;
            btncac.Click += btncac_Click;
            // 
            // txtNgay
            // 
            txtNgay.Location = new Point(201, 207);
            txtNgay.Name = "txtNgay";
            txtNgay.Size = new Size(100, 23);
            txtNgay.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 215);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 6;
            label3.Text = "số ngày";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(txtNgay);
            Controls.Add(btncac);
            Controls.Add(txtYear);
            Controls.Add(txtMonth);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Tìm số này theo tháng và năm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtMonth;
        private TextBox txtYear;
        private Button btncac;
        private TextBox txtNgay;
        private Label label3;
    }
}
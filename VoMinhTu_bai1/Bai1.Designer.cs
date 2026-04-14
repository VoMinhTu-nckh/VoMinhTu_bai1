namespace VoMinhTu_bai1
{
    partial class Bai1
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
            exitbtn = new Button();
            hsa = new Label();
            onhaphsa = new TextBox();
            label1 = new Label();
            onhaphsb = new TextBox();
            label2 = new Label();
            ketqua = new TextBox();
            result = new Button();
            label3 = new Label();
            ketquax = new TextBox();
            SuspendLayout();
            // 
            // exitbtn
            // 
            exitbtn.Location = new Point(275, 270);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(75, 25);
            exitbtn.TabIndex = 0;
            exitbtn.Text = "Thoát";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exitbtn_Click;
            // 
            // hsa
            // 
            hsa.AutoSize = true;
            hsa.Location = new Point(142, 95);
            hsa.Name = "hsa";
            hsa.Size = new Size(44, 15);
            hsa.TabIndex = 1;
            hsa.Text = "hệ số a";
            // 
            // onhaphsa
            // 
            onhaphsa.Location = new Point(203, 92);
            onhaphsa.Name = "onhaphsa";
            onhaphsa.Size = new Size(147, 23);
            onhaphsa.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(142, 145);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 3;
            label1.Text = "hệ số b";
            // 
            // onhaphsb
            // 
            onhaphsb.Location = new Point(203, 145);
            onhaphsb.Name = "onhaphsb";
            onhaphsb.Size = new Size(147, 23);
            onhaphsb.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 197);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 5;
            label2.Text = "phương trình là:";
            // 
            // ketqua
            // 
            ketqua.Location = new Point(203, 189);
            ketqua.Name = "ketqua";
            ketqua.Size = new Size(147, 23);
            ketqua.TabIndex = 6;
            // 
            // result
            // 
            result.Location = new Point(194, 270);
            result.Name = "result";
            result.Size = new Size(75, 25);
            result.TabIndex = 7;
            result.Text = "tính";
            result.UseVisualStyleBackColor = true;
            result.Click += result_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(94, 237);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 8;
            label3.Text = "kết quả của x là:";
            // 
            // ketquax
            // 
            ketquax.Location = new Point(203, 229);
            ketquax.Name = "ketquax";
            ketquax.Size = new Size(147, 23);
            ketquax.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ketquax);
            Controls.Add(label3);
            Controls.Add(result);
            Controls.Add(ketqua);
            Controls.Add(label2);
            Controls.Add(onhaphsb);
            Controls.Add(label1);
            Controls.Add(onhaphsa);
            Controls.Add(hsa);
            Controls.Add(exitbtn);
            Name = "Form1";
            Text = "Giải phương trình bậc 1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbtn;
        private Label hsa;
        private TextBox onhaphsa;
        private Label label1;
        private TextBox onhaphsb;
        private Label label2;
        private TextBox ketqua;
        private Button result;
        private Label label3;
        private TextBox ketquax;
    }
}

namespace VoMinhTu_bai1
{
    partial class Bai3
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
            txtSoN = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtShow = new TextBox();
            label3 = new Label();
            txtKetQua = new TextBox();
            btnKetQua = new Button();
            btnReset = new Button();
            SuspendLayout();
            // 
            // txtSoN
            // 
            txtSoN.Location = new Point(290, 69);
            txtSoN.Name = "txtSoN";
            txtSoN.Size = new Size(100, 23);
            txtSoN.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(221, 77);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 1;
            label1.Text = "Nhập số N";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(166, 119);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 2;
            label2.Text = "dãy tổng điều hòa là:";
            // 
            // txtShow
            // 
            txtShow.Location = new Point(290, 111);
            txtShow.Name = "txtShow";
            txtShow.ReadOnly = true;
            txtShow.Size = new Size(176, 23);
            txtShow.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(238, 160);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 4;
            label3.Text = "kết quả";
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(290, 152);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(176, 23);
            txtKetQua.TabIndex = 5;
            // 
            // btnKetQua
            // 
            btnKetQua.Location = new Point(290, 215);
            btnKetQua.Name = "btnKetQua";
            btnKetQua.Size = new Size(75, 23);
            btnKetQua.TabIndex = 6;
            btnKetQua.Text = "Tính";
            btnKetQua.UseVisualStyleBackColor = true;
            btnKetQua.Click += btnKetQua_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(371, 215);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 7;
            btnReset.Text = "&Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // Bai3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReset);
            Controls.Add(btnKetQua);
            Controls.Add(txtKetQua);
            Controls.Add(label3);
            Controls.Add(txtShow);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSoN);
            Name = "Bai3";
            Text = "Tính tổng điều hòa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSoN;
        private Label label1;
        private Label label2;
        private TextBox txtShow;
        private Label label3;
        private TextBox txtKetQua;
        private Button btnKetQua;
        private Button btnReset;
    }
}
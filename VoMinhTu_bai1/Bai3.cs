using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace VoMinhTu_bai1
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void btnKetQua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Double.TryParse(txtSoN.Text, out double n))
                {
                    MessageBox.Show("Nhập số N không hợp lệ cần nhập lại", "loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSoN.Clear();
                }
                string k = "1";
                for (int i = 2; i <= n; i++)
                {
                    k += "+1/" + i.ToString();
                }
                txtShow.Text = k;
                txtShow.ReadOnly = true;
                double cnt = 1;
                for (double i = 2; i <= n; i+=1)
                {
                    cnt += (1 / i);
                }
                txtKetQua.Text = cnt.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtKetQua.Clear();
            txtShow.Clear();
            txtSoN.Clear();
        }
    }
}

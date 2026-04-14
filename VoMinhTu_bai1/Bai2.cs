using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace VoMinhTu_bai1
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void btncac_Click(object sender, EventArgs e)
        {
            try 
            {
                int[] dayForMonthNonLeap = {31,28,31,30,31,30,31,31,30,31,30,31};
                int[] dayForMonthLeap    = {31,29,31,30,31,30,31,31,30,31,30,31};
                var res1=Convert.ToInt32(txtMonth.Text);
                var res2=Convert.ToInt32(txtYear.Text);
                if((res2 % 400 == 0) || (res2 % 4 == 0 && res2 % 100 != 0))
                {
                    txtNgay.Text = dayForMonthLeap[res1-1].ToString();
                }
                else
                {
                    txtNgay.Text = dayForMonthNonLeap[res1-1].ToString();
                }
            }catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

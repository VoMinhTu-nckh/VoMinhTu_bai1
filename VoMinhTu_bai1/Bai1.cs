namespace VoMinhTu_bai1
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hiển thị hộp thoại xác nhận khi người dùng cố gắng đóng form bằng cách nhấn nút "X" hoặc sử dụng phím tắt Alt + F4
            // thông báo này có áp dụng cho exitbtn_Click nên chỉ nên tạo 1 cái thôi
            var res = MessageBox.Show("Bạn có muốn thoát không?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                e.Cancel = false;
            }
        }

        private void result_Click(object sender, EventArgs e)
        {
            if(!double.TryParse(onhaphsa.Text, out double a) || !double.TryParse(onhaphsb.Text, out double b))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho hệ số a và b.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ketqua.Text = $"{a}x + {b} = 0";
            ketqua.ReadOnly = true;
            ketquax.Text = $"x = {-b / a}";
        }
    }
}

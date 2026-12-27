using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormDangNhap : Form
    {
        public TaiKhoan TaiKhoanDangNhap { get; private set; }
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            JsonFileService.TaoTaiKhoanAdmin();
            List<TaiKhoan> danhSach = JsonFileService.DocDanhSachTaiKhoan();
            TaiKhoan tk = danhSach.FirstOrDefault(x=>
               string.Equals(
                x.TenDangNhap,
                txtTenDangNhap.Text.Trim(),
                StringComparison.OrdinalIgnoreCase)
                && x.MatKhau == txtMatKhau.Text);
            if (tk == null) 
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.");
                return;
            }
            TaiKhoanDangNhap = tk;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnMoDangKy_Click(object sender, EventArgs e)
        {
            using (var form = new FormDangKy())
                form.ShowDialog();
        }
    }
}

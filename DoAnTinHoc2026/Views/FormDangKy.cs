using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace DoAnTinHoc2026.Views
{
    public partial class FormDangKy : Form
    {
        public FormDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();    
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim();    
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if(string.IsNullOrWhiteSpace(hoTen)||
                string.IsNullOrWhiteSpace(soDienThoai)||
                string.IsNullOrWhiteSpace(tenDangNhap)||
                string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            List<TaiKhoan> danhSachTaiKhoan = JsonFileService.DocDanhSachTaiKhoan();

            bool tenDaTonTai = danhSachTaiKhoan.Any(x => string.Equals(
                x.TenDangNhap,
                tenDangNhap,
                StringComparison.OrdinalIgnoreCase));

            if (tenDaTonTai)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng nhập tên khác !");
                return;
            }
            
            List<KhachHang> danhSachKhachHang = JsonFileService.DocDanhSachKhachHang(); 
            string maKhach = "KH" + Guid.NewGuid().ToString("N").Substring(0,8);
            string maTaiKhoan = "TK" + Guid.NewGuid().ToString("N").Substring(0, 8);
            var khachHang = new KhachHang
            {
                MaKhachHang = maKhach,
                TenKhachHang = hoTen,
                SoDienThoai = soDienThoai,
                Email = email
            };

            var taiKhoan = new TaiKhoan
            {
                MaTaiKhoan = maTaiKhoan,
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau,
                VaiTro = "KhachHang",
                MaKhachHang = maKhach,
            };
            danhSachKhachHang.Add(khachHang);
            danhSachTaiKhoan.Add(taiKhoan);
            JsonFileService.GhiDanhSachKhachHang(danhSachKhachHang);
            JsonFileService.GhiDanhSachTaiKhoan(danhSachTaiKhoan);
            MessageBox.Show("Đăng ký thành công. Bạn có thể đăng nhập.");
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();    
        }
    }
}

using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Collections.Generic;

using System.Drawing;

using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormMain : Form
    {
        private TaiKhoan taiKhoanDangNhap;
        private List<SanTheThao> danhSachSan;
        public FormMain()
        {
            InitializeComponent();
            btnThongKeMenu.Click += btnThongKeMenu_Click;
            pn1menu.Controls.Add(btnThanhToanMenu);
            pn1menu.Controls.Add(btnThongKeMenu);
            this.Load += FormMain_Load;
        }
        public FormMain(TaiKhoan taiKhoan) : this()
        {
            taiKhoanDangNhap = taiKhoan;
            ApDungPhanQuyen();
            LoadSoDoSan();
        }
        private void FormMain_Load(object sender, System.EventArgs e)
        {
            LoadSoDoSan();
        }
        private void LoadSoDoSan()
        {
            flpDanhSachSan.Controls.Clear();
            danhSachSan = JsonFileService.DocDanhSachSan();
            foreach (var san in danhSachSan)
            {
                var btnSan = new Button
                {
                    Width = 150,
                    Height = 115,
                    Margin = new Padding(8),
                    Text = $"{san.TenSan}\n({san.LoaiSan})\n" +
                    $"Giá: {san.DonGiaTheoGio:N0}đ\n" +
                    "Bấm để đặt",
               
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(222, 239, 250),
                    ForeColor = Color.FromArgb(35, 75, 115),
                    Cursor = Cursors.Hand,

                    Font = new Font("Arial", 9, FontStyle.Bold)
                };
                btnSan.FlatAppearance.BorderColor =
                 Color.FromArgb(130, 180, 210);
                btnSan.FlatAppearance.BorderSize = 1;
                btnSan.Click += (sender, e) =>
                {
                    using (var form = new FormDatSan(san.MaSan, taiKhoanDangNhap))
                        form.ShowDialog();
                    LoadSoDoSan();
                };
                flpDanhSachSan.Controls.Add(btnSan);
                if (!san.TrangThai)
                {
                    btnSan.Enabled = false;
                    btnSan.BackColor = Color.Gainsboro;
                    btnSan.Text =
                        $"{san.TenSan}\n({san.LoaiSan})\n" +
                        $"Giá: {san.DonGiaTheoGio:N0}đ\n" +
                        "Ngừng nhận đặt";
                }
            }
        }
        private void btnThanhToanMenu_Click(object sender, EventArgs e)
        {
            using (var form = new FormThanhToan(taiKhoanDangNhap))
                form.ShowDialog();
            LoadSoDoSan();
        }

        private void btnThongKeMenu_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangNhap == null || taiKhoanDangNhap.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng chỉ cho admin !!!");
                return;
            }
            using (var form = new FormThongKe())
                form.ShowDialog();
            LoadSoDoSan();
        }
        private void btnQuanLySan_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangNhap == null ||
                taiKhoanDangNhap.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng chỉ dành cho Admin.");
                return;
            }

            using (var form = new FormQuanLySan())
            {
                form.ShowDialog(this);
            }

            LoadSoDoSan();
        }
        private void ApDungPhanQuyen()
        {
            bool laAdmin = taiKhoanDangNhap != null
                           && taiKhoanDangNhap.VaiTro == "Admin";

            // Khách vẫn được thanh toán.
            btnThanhToanMenu.Visible = true;

            // Chỉ admin được xem thống kê.
            btnThongKeMenu.Visible = laAdmin;
            if (taiKhoanDangNhap != null)
            {
                string vaiTro = laAdmin ? "Admin" : "Khách Hàng";
                lblTaiKhoan.Text = $"Xin Chào {vaiTro} : {taiKhoanDangNhap.TenDangNhap}";
                this.Text = $"Quản lý đặt sân - {vaiTro}";
            }
            btnQuanLySan.Visible = laAdmin;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
            "Bạn có chắc muốn đăng xuất không?",
            "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
            if (xacNhan != DialogResult.Yes)
                return;

            Hide();

            using (var formDangNhap = new FormDangNhap())
            {
                DialogResult ketQua = formDangNhap.ShowDialog();

                if (ketQua == DialogResult.OK)
                {
                    // Lưu tài khoản vừa đăng nhập
                    taiKhoanDangNhap = formDangNhap.TaiKhoanDangNhap;

                    // Cập nhật lời chào và quyền theo tài khoản mới
                    ApDungPhanQuyen();

                    // Nạp lại danh sách sân
                    LoadSoDoSan();

                    // Hiện lại màn hình chính
                    Show();
                }
                else
                {
                    // Người dùng bấm Thoát ở màn hình đăng nhập
                    Close();
                }
            }
        }

        private void btnLichSuMenu_Click(object sender, EventArgs e)
        {
            using (var form = new FormLichSu(taiKhoanDangNhap))
            {
                form.ShowDialog(this);
            }
        }
    }
}

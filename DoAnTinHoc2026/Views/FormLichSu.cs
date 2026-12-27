using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormLichSu : Form
    {
        private readonly TaiKhoan taiKhoanDangNhap;

        public FormLichSu(TaiKhoan taiKhoan)
        {
            InitializeComponent();

            taiKhoanDangNhap = taiKhoan;

            dgvLichSu.ReadOnly = true;
            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.MultiSelect = false;

            LoadLichSu();
            CaiDatGiaoDienBang();
        }

        private void LoadLichSu()
        {
            if (taiKhoanDangNhap == null)
            {
                MessageBox.Show(
                    "Không xác định được tài khoản đang đăng nhập.");
                Close();
                return;
            }

            var danhSach = JsonFileService.DocLichDat();

            if (taiKhoanDangNhap.VaiTro == "KhachHang")
            {
                danhSach = danhSach
                    .Where(x =>
                        x.MaKhachHang ==
                        taiKhoanDangNhap.MaKhachHang)
                    .ToList();
            }
            else if (taiKhoanDangNhap.VaiTro != "Admin")
            {
                MessageBox.Show(
                    "Tài khoản không có quyền xem lịch sử.");
                Close();
                return;
            }

            var danhSachSapXep = danhSach
                .OrderByDescending(x => x.NgayDat)
                .ThenBy(x => x.GioBatDau)
                .ToList();

            var danhSachKhach =
                JsonFileService.DocDanhSachKhachHang();

            var duLieuHienThi = danhSachSapXep.Select(lich =>
            {
                var khach = danhSachKhach.FirstOrDefault(
                    x => x.MaKhachHang == lich.MaKhachHang);

                return new
                {
                    lich.MaLichDat,
                    lich.MaSan,
                    TenKhachHang =
                        khach == null
                            ? "Chưa liên kết"
                            : khach.TenKhachHang,
                    SoDienThoai =
                        khach == null
                            ? ""
                            : khach.SoDienThoai,
                    lich.NgayDat,
                    lich.GioBatDau,
                    lich.GioKetThuc,
                    lich.TongTien,
                    lich.TrangThaiThanhToan,
                    lich.TrangThaiDat
                };
            }).ToList();

            dgvLichSu.DataSource = null;
            dgvLichSu.DataSource = duLieuHienThi;

            DoiTenCot("MaLichDat", "Mã phiếu");
            DoiTenCot("MaSan", "Mã sân");
            DoiTenCot("TenKhachHang", "Tên khách hàng");
            DoiTenCot("SoDienThoai", "Số điện thoại");
            DoiTenCot("NgayDat", "Ngày đặt");
            DoiTenCot("GioBatDau", "Giờ bắt đầu");
            DoiTenCot("GioKetThuc", "Giờ kết thúc");
            DoiTenCot("TongTien", "Tổng tiền");
            DoiTenCot("TrangThaiThanhToan", "Thanh toán");
            DoiTenCot("TrangThaiDat", "Trạng thái đặt");

            CaiDatGiaoDienBang();
        }

        private void CaiDatGiaoDienBang()
        {
            dgvLichSu.EnableHeadersVisualStyles = false;
            dgvLichSu.BackgroundColor = Color.White;
            dgvLichSu.BorderStyle = BorderStyle.None;
            dgvLichSu.GridColor = Color.FromArgb(225, 230, 235);
            dgvLichSu.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLichSu.RowHeadersVisible = false;
            dgvLichSu.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
            dgvLichSu.RowTemplate.Height = 36;
            dgvLichSu.ColumnHeadersHeight = 42;

            dgvLichSu.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 75, 115);
            dgvLichSu.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvLichSu.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvLichSu.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvLichSu.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);
            dgvLichSu.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 65);
            dgvLichSu.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 248);
            dgvLichSu.DefaultCellStyle.SelectionForeColor =
                Color.Black;
            dgvLichSu.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(242, 246, 250);

            DatDoRongCot("MaLichDat", 155);
            DatDoRongCot("MaSan", 75);
            DatDoRongCot("TenKhachHang", 150);
            DatDoRongCot("SoDienThoai", 120);
            DatDoRongCot("NgayDat", 100);
            DatDoRongCot("GioBatDau", 100);
            DatDoRongCot("GioKetThuc", 100);
            DatDoRongCot("TongTien", 110);
            DatDoRongCot("TrangThaiThanhToan", 140);
            DatDoRongCot("TrangThaiDat", 115);

            if (dgvLichSu.Columns.Contains("NgayDat"))
                dgvLichSu.Columns["NgayDat"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvLichSu.Columns.Contains("TongTien"))
                dgvLichSu.Columns["TongTien"]
                    .DefaultCellStyle.Format = "N0";
        }

        private void DatDoRongCot(string tenCot, int doRong)
        {
            if (dgvLichSu.Columns.Contains(tenCot))
                dgvLichSu.Columns[tenCot].Width = doRong;
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvLichSu.Columns.Contains(tenCot))
                dgvLichSu.Columns[tenCot].HeaderText = tieuDe;
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
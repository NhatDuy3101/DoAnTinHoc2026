using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormThanhToan : Form
    {
        private TaiKhoan taiKhoanDangNhap;
        public FormThanhToan(TaiKhoan taiKhoan) : this()
        {
            taiKhoanDangNhap = taiKhoan;
            LoadDanhSachChuaThanhToan();
        }
        public FormThanhToan()
        {
            InitializeComponent();
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.BackColor = Color.FromArgb(35, 75, 115);
            btnThanhToan.ForeColor = Color.White;

            btnHuyPhieu.FlatStyle = FlatStyle.Flat;
            btnHuyPhieu.UseVisualStyleBackColor = false;
            btnHuyPhieu.BackColor = Color.FromArgb(190, 70, 70);
            btnHuyPhieu.ForeColor = Color.White;
            LoadDanhSachChuaThanhToan();
            
        }
        private void LoadDanhSachChuaThanhToan()
        {
            var danhSach = JsonFileService.DocLichDat()
                .Where(x =>
                    x.TrangThaiThanhToan == "Chưa thanh toán" &&
                    x.TrangThaiDat != "Đã hủy")
                .ToList();

            if (taiKhoanDangNhap != null &&
                taiKhoanDangNhap.VaiTro == "KhachHang")
            {
                danhSach = danhSach
                    .Where(x =>
                        x.MaKhachHang == taiKhoanDangNhap.MaKhachHang)
                    .ToList();
            }

            dgvLichDat.DataSource = null;
            dgvLichDat.DataSource = danhSach;
            GiaoDienHelper.DinhDangBang(dgvLichDat);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            
            if (dgvLichDat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn phiếu cần thanh toán.");
                return;
            }

            var lichChon =
                dgvLichDat.SelectedRows[0].DataBoundItem
                as LichDatSan;

            if (lichChon == null)
            {
                MessageBox.Show("Không đọc được phiếu đã chọn.");
                return;
            }

            var danhSachLich = JsonFileService.DocLichDat();
            var lich = danhSachLich.Find(
                x => x.MaLichDat == lichChon.MaLichDat);

            if (lich == null)
            {
                MessageBox.Show("Không tìm thấy phiếu đặt.");
                return;
            }
            if (!CoQuyenThaoTac(lich))
            {
                MessageBox.Show("Bạn không có quyền thao tác trên phiếu này.");
                return;
            }

            if (lich.TrangThaiThanhToan != "Chưa thanh toán" ||
                lich.TrangThaiDat == "Đã hủy")
            {
                MessageBox.Show("Phiếu này không còn ở trạng thái có thể thanh toán.");
                LoadDanhSachChuaThanhToan();
                return;
            }
            var khach = JsonFileService.DocDanhSachKhachHang()
            .FirstOrDefault(x => x.MaKhachHang == lich.MaKhachHang);

            string tenKhach =
                khach == null ? "Không có hồ sơ khách hàng"
                              : khach.TenKhachHang;

            string soDienThoai =
                khach == null ? "" : khach.SoDienThoai;
                
            string noiDung =
                "HÓA ĐƠN THANH TOÁN SÂN\r\n" +
                $"Mã phiếu: {lich.MaLichDat}\r\n" +
                $"Mã sân: {lich.MaSan}\r\n" +
                $"Khách hàng: {tenKhach}\r\n" +
                $"Số điện thoại: {soDienThoai}\r\n" +
                $"Ngày đặt: {lich.NgayDat:dd/MM/yyyy}\r\n" +
                $"Giờ: {lich.GioBatDau} - {lich.GioKetThuc}\r\n" +
                $"Tổng tiền: {lich.TongTien:N0} VNĐ\r\n" +
                "Trạng thái: Đã thanh toán";

            string tenFile =
                "HoaDon_" + lich.MaLichDat + ".txt";
            string thuMucHoaDon = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DoAnTinHoc2026",
                "HoaDon");

            Directory.CreateDirectory(thuMucHoaDon);

            string duongDanHoaDon = Path.Combine(
                thuMucHoaDon,
                tenFile);

            try
            {
                File.WriteAllText(duongDanHoaDon, noiDung);

                lich.TrangThaiThanhToan = "Đã thanh toán";
                JsonFileService.GhiLichDat(danhSachLich);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hoàn tất thanh toán hoặc tạo hóa đơn:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Thanh toán thành công. Đã tạo hóa đơn.");
            LoadDanhSachChuaThanhToan();

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = duongDanHoaDon,
                    UseShellExecute = true
                });
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if(dgvLichDat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn phiếu cần hủy");
                return;
            }
            var phieuChon = dgvLichDat.SelectedRows[0].DataBoundItem as LichDatSan;

            if (phieuChon == null)
            {
                MessageBox.Show("Không đọc được phiếu đã chọn.");
                return;
            }

            var danhSachLich = JsonFileService.DocLichDat();
            var phieu = danhSachLich.Find(
                x => x.MaLichDat == phieuChon.MaLichDat);

            if (phieu == null)
            {
                MessageBox.Show("Không tìm thấy phiếu.");
                return;
            }
            if (!CoQuyenThaoTac(phieu))
            {
                MessageBox.Show("Bạn không có quyền thao tác trên phiếu này.");
                return;
            }

            if (phieu.TrangThaiThanhToan != "Chưa thanh toán" ||
                phieu.TrangThaiDat == "Đã hủy")
            {
                MessageBox.Show("Phiếu này không thể hủy.");
                LoadDanhSachChuaThanhToan();
                return;
            }

            var xacNhan = MessageBox.Show(
                "Bạn có chắc muốn hủy phiếu này?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            phieu.TrangThaiDat = "Đã hủy";
            JsonFileService.GhiLichDat(danhSachLich);
            LoadDanhSachChuaThanhToan();
        }
        private bool CoQuyenThaoTac(LichDatSan lich)
        {
            if(taiKhoanDangNhap == null || lich == null)
                return false;
            if(taiKhoanDangNhap.VaiTro == "Admin")
                return true;
            return taiKhoanDangNhap.VaiTro == "KhachHang"
                && lich.MaKhachHang == taiKhoanDangNhap.MaKhachHang;
        }

    }
}

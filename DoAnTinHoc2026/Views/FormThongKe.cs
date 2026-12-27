using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormThongKe : Form
    {
        public FormThongKe()
        {
            InitializeComponent();
            LoadDuLieuThongKe();    
        }
        private void LoadDuLieuThongKe()
        {
            var danhSachLich = JsonFileService.DocLichDat();

            var danhSachKhach = JsonFileService.DocDanhSachKhachHang();

            var duLieuHienThi = danhSachLich.Select(lich =>
            {
                var khach = danhSachKhach.FirstOrDefault(
                    x => x.MaKhachHang == lich.MaKhachHang);

                return new
                {
                    lich.MaLichDat,
                    lich.MaSan,
                    TenKhachHang =
                        khach == null ? "Chưa liên kết" : khach.TenKhachHang,
                    SoDienThoai =
                        khach == null ? "" : khach.SoDienThoai,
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
            GiaoDienHelper.DinhDangBang(dgvLichSu);
            decimal doanhThu = 0;

            foreach (var lich in danhSachLich)
            {
                if (lich.TrangThaiThanhToan == "Đã thanh toán")
                    doanhThu += lich.TongTien;
            }

            lblDoanhThu.Text =
                $"Doanh thu đã thanh toán: {doanhThu:N0} VNĐ";
            ////decimal doanhThu = danhSachLich
            //.Where(x =>
            // x.TrangThaiThanhToan == "Đã thanh toán" &&
            // x.NgayDat.Date == DateTime.Today)
            //.Sum(x => x.TongTien);
            //    lblDoanhThu.Text =
            //    $"Doanh thu sân đặt hôm nay: {doanhThu:N0} VNĐ";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var danhSach = JsonFileService.DocLichDat();
            if (danhSach.Count == 0) 
            { 
                MessageBox.Show("Không có phiếu nào để xóa.");
                return;
            }
            var xacNhan = MessageBox.Show(
            "Bạn có chắc muốn xóa TẤT CẢ phiếu đặt sân? " +
            "Doanh thu thống kê cũng sẽ bị xóa.",
            "Xác nhận xóa tất cả",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
                return;

            danhSach.Clear();
            JsonFileService.GhiLichDat(danhSach);

            LoadDuLieuThongKe();
        }

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            if (dgvLichSu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn phiếu cần xóa.");
                return;
            }

            var phieuChon =
                dgvLichSu.SelectedRows[0].DataBoundItem as LichDatSan;

            if (phieuChon == null)
            {
                MessageBox.Show("Không đọc được phiếu đã chọn.");
                return;
            }

            var xacNhan = MessageBox.Show(
                "Xóa phiếu này sẽ làm mất bản ghi lịch sử. " +
                "Nếu phiếu đã thanh toán, doanh thu thống kê cũng giảm.",
                "Xác nhận xóa phiếu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
                return;

            string maPhieu = Convert.ToString(
            dgvLichSu.SelectedRows[0].Cells["MaLichDat"].Value);

            var danhSach = JsonFileService.DocLichDat();

            var phieuTrongFile = danhSach.FirstOrDefault(
                x => x.MaLichDat == maPhieu);

            if (phieuTrongFile == null)
            {
                MessageBox.Show("Không tìm thấy phiếu trong dữ liệu.");
                return;
            }
            danhSach.Remove(phieuTrongFile);
            JsonFileService.GhiLichDat(danhSach);
            LoadDuLieuThongKe();
            LoadDuLieuThongKe();
        }
    }
}

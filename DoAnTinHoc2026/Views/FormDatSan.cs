using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    public partial class FormDatSan : Form
    {
        private TaiKhoan taiKhoanDangNhap;
        private string maSanDuocChon;
        public FormDatSan()
        {
            InitializeComponent();

            dtpNgayDat.MinDate = DateTime.Today;
            dtpNgayDat.Value = DateTime.Today;

            cmbGioBatDau.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGioKetThuc.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpNgayDat.ValueChanged += dtpNgayDat_ValueChanged;
            cmbGioBatDau.SelectedIndexChanged +=
                cmbGioBatDau_SelectedIndexChanged;

            CapNhatGioBatDau();
        }
        public FormDatSan(string maSan) : this()
        {
            maSanDuocChon = maSan;
            lblMaSan.Text = "Đang đặt sân: " + maSan;
        }
        public FormDatSan(string maSan, TaiKhoan taiKhoan)
            : this(maSan)
        {
            taiKhoanDangNhap = taiKhoan;
            CauHinhKhachHang();
        }
        private void CauHinhKhachHang()
        {
            lblChonKhach.Visible = false;
            cmbKhachHang.Visible = false;

            if (taiKhoanDangNhap == null)
                return;

            if (taiKhoanDangNhap.VaiTro == "Admin")
            {
                lblChonKhach.Visible = true;
                cmbKhachHang.Visible = true;

                cmbKhachHang.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbKhachHang.DataSource =
                    JsonFileService.DocDanhSachKhachHang();

                cmbKhachHang.DisplayMember = "TenKhachHang";
                cmbKhachHang.ValueMember = "MaKhachHang";

                txtTenKH.ReadOnly = true;
                txtSDT.ReadOnly = true;

                cmbKhachHang.SelectedIndexChanged +=
                    cmbKhachHang_SelectedIndexChanged;

                HienThiKhachDangChon();
            }

            else if (taiKhoanDangNhap.VaiTro == "KhachHang")
            {
                KhachHang khach = JsonFileService
                    .DocDanhSachKhachHang()
                    .FirstOrDefault(x =>
                        x.MaKhachHang == taiKhoanDangNhap.MaKhachHang);

                if (khach != null)
                {
                    txtTenKH.Text = khach.TenKhachHang;
                    txtSDT.Text = khach.SoDienThoai;
                }

                txtTenKH.ReadOnly = true;
                txtSDT.ReadOnly = true;
            }
        }

        private void cmbKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiKhachDangChon();
        }
        private void HienThiKhachDangChon()
        {
            KhachHang khach = cmbKhachHang.SelectedItem as KhachHang;

            if (khach == null)
                return;

            txtTenKH.Text = khach.TenKhachHang;
            txtSDT.Text = khach.SoDienThoai;
        }
        private string LayMaKhachHangDuocChon()
        {
            if (taiKhoanDangNhap == null)
                return null;

            if (taiKhoanDangNhap.VaiTro == "Admin")
            {
                KhachHang khach = cmbKhachHang.SelectedItem as KhachHang;
                return khach == null ? null : khach.MaKhachHang;
            }

            if (taiKhoanDangNhap.VaiTro == "KhachHang")
                return taiKhoanDangNhap.MaKhachHang;

            return null;
        }
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string maKhachHang = LayMaKhachHangDuocChon();

            if (string.IsNullOrWhiteSpace(maKhachHang))
            {
                MessageBox.Show("Vui lòng chọn hoặc xác định khách hàng.");
                return;
            }

            string tenKhach = txtTenKH.Text.Trim();
            string soDienThoai = txtSDT.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenKhach) ||
                string.IsNullOrWhiteSpace(soDienThoai))
            {
                MessageBox.Show(
                    "Không tìm thấy đủ thông tin khách hàng.");
                return;
            }

            if (cmbGioBatDau.SelectedItem == null ||
                cmbGioKetThuc.SelectedItem == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn giờ bắt đầu và giờ kết thúc.");
                return;
            }

            DateTime ngayDat = dtpNgayDat.Value.Date;
            TimeSpan gioBatDau =
                TimeSpan.Parse(cmbGioBatDau.Text);
            TimeSpan gioKetThuc =
                TimeSpan.Parse(cmbGioKetThuc.Text);

            if (gioKetThuc <= gioBatDau)
            {
                MessageBox.Show(
                    "Giờ kết thúc phải sau giờ bắt đầu.");
                return;
            }

            DateTime thoiDiemBatDau = ngayDat.Add(gioBatDau);

            if (thoiDiemBatDau <= DateTime.Now)
            {
                MessageBox.Show(
                    "Giờ bắt đầu đã qua. Vui lòng chọn giờ khác.");
                return;
            }

            List<LichDatSan> danhSachLich =
                JsonFileService.DocLichDat();

            foreach (LichDatSan lich in danhSachLich)
            {
                if (lich.TrangThaiDat == "Đã hủy")
                    continue;

                bool cungSan =
                    lich.MaSan == maSanDuocChon;
                bool cungNgay =
                    lich.NgayDat.Date == ngayDat;

                bool trungGio =
                    gioBatDau < lich.GioKetThuc &&
                    gioKetThuc > lich.GioBatDau;

                if (cungSan && cungNgay && trungGio)
                {
                    MessageBox.Show(
                        "Khung giờ này đã có người đặt. " +
                        "Hãy chọn giờ khác.");
                    return;
                }
            }

            List<SanTheThao> danhSachSan =
                JsonFileService.DocDanhSachSan();

            SanTheThao san = danhSachSan.FirstOrDefault(
                x => x.MaSan == maSanDuocChon);

            if (san == null)
            {
                MessageBox.Show("Không tìm thấy sân.");
                return;
            }

            if (!san.TrangThai)
            {
                MessageBox.Show("Sân hiện không nhận đặt.");
                return;
            }

            decimal soGio =
                (decimal)(gioKetThuc - gioBatDau).TotalHours;

            decimal tongTien =
                soGio * san.DonGiaTheoGio;

            LichDatSan lichMoi = new LichDatSan
            {
                MaLichDat = "LD_" + Guid.NewGuid().ToString("N"),
                MaSan = maSanDuocChon,
                MaKhachHang = maKhachHang,
                NgayDat = ngayDat,
                GioBatDau = gioBatDau,
                GioKetThuc = gioKetThuc,
                TongTien = tongTien,
                TrangThaiThanhToan = "Chưa thanh toán",
                TrangThaiDat = "Đang đặt"
            };

            danhSachLich.Add(lichMoi);
            JsonFileService.GhiLichDat(danhSachLich);

            MessageBox.Show(
                $"Đặt sân thành công. Tổng tiền: {tongTien:N0} VNĐ");

            Hide();

            using (FormThanhToan form =
                   new FormThanhToan(taiKhoanDangNhap))
            {
                form.ShowDialog();
            }

            Close();
        }
        private void CapNhatGioBatDau()
        {
            cmbGioBatDau.Items.Clear();
            cmbGioKetThuc.Items.Clear();


            for (int gio = 6; gio <= 21; gio++)
            {
                DateTime mocGio = dtpNgayDat.Value.Date.AddHours(gio);

                if (dtpNgayDat.Value.Date == DateTime.Today &&
                    mocGio < DateTime.Now)
                {
                    continue;
                }

                cmbGioBatDau.Items.Add(
                    TimeSpan.FromHours(gio).ToString(@"hh\:mm"));
            }

            if (cmbGioBatDau.Items.Count > 0)
                cmbGioBatDau.SelectedIndex = 0;
        }
        private void CapNhatGioKetThuc()
        {
            cmbGioKetThuc.Items.Clear();

            if (cmbGioBatDau.SelectedItem == null)
                return;

            int gioBatDau = (int)TimeSpan
                .Parse(cmbGioBatDau.SelectedItem.ToString())
                .TotalHours;

       
            for (int soGio = 1; soGio <= 2; soGio++)
            {
                int gioKetThuc = gioBatDau + soGio;

                if (gioKetThuc <= 22)
                {
                    cmbGioKetThuc.Items.Add(
                        TimeSpan.FromHours(gioKetThuc).ToString(@"hh\:mm"));
                }
            }

            if (cmbGioKetThuc.Items.Count > 0)
                cmbGioKetThuc.SelectedIndex = 0;
        }
        private void dtpNgayDat_ValueChanged(object sender, EventArgs e)
        {
            CapNhatGioBatDau();
        }

        private void cmbGioBatDau_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatGioKetThuc();
        }
        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

using DoAnTinHoc2026.Models;
using DoAnTinHoc2026.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace DoAnTinHoc2026.Views
{
    public partial class FormQuanLySan : Form
    {
        private List<SanTheThao> danhSachSan;
        public FormQuanLySan()
        {
            InitializeComponent();

            cmbLoaiSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoaiSan.Items.AddRange(new object[]
           {
                "Pickleball",
                "Cầu lông",
                "Tennis",
                "Bóng đá mini"
           });
            dgvSan.SelectionChanged += dgvSan_SelectionChanged;
            LoadDanhSachSan();
            LamMoi();
        }

        private void LoadDanhSachSan()
        {
            danhSachSan = JsonFileService.DocDanhSachSan();

            dgvSan.DataSource = null;
            dgvSan.DataSource = danhSachSan;
            GiaoDienHelper.DinhDangBang(dgvSan);
            DoiTenCot("MaSan", "Mã sân");
            DoiTenCot("TenSan", "Tên sân");
            DoiTenCot("LoaiSan", "Loại sân");
            DoiTenCot("DonGiaTheoGio", "Giá / giờ");
            DoiTenCot("TrangThai", "Cho phép đặt");

            if (dgvSan.Columns.Contains("DonGiaTheoGio"))
                dgvSan.Columns["DonGiaTheoGio"].DefaultCellStyle.Format = "N0";
        }
        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvSan.Columns.Contains(tenCot))
                dgvSan.Columns[tenCot].HeaderText = tieuDe;
        }
        private bool KiemTraThongTin()
        {
            if (string.IsNullOrWhiteSpace(txtMaSan.Text) ||
                string.IsNullOrWhiteSpace(txtTenSan.Text) ||
                cmbLoaiSan.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập mã, tên và loại sân.");
                return false;
            }

            if (nudDonGia.Value <= 0)
            {
                MessageBox.Show("Giá thuê phải lớn hơn 0.");
                return false;
            }

            return true;
        }



        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin())
                return;

            string maSan = txtMaSan.Text.Trim();

            bool maDaTonTai = danhSachSan.Any(x =>
                string.Equals(x.MaSan, maSan,
                    StringComparison.OrdinalIgnoreCase));

            if (maDaTonTai)
            {
                MessageBox.Show("Mã sân đã tồn tại.");
                return;
            }
            var sanMoi = new SanTheThao
            {
                MaSan = maSan,
                TenSan = txtTenSan.Text.Trim(),
                LoaiSan = cmbLoaiSan.SelectedItem.ToString(),
                DonGiaTheoGio = nudDonGia.Value,
                TrangThai = chkTrangThai.Checked
            };
            danhSachSan.Add(sanMoi);
            JsonFileService.GhiDanhSachSan(danhSachSan);
            LoadDanhSachSan();
            LamMoi();
            MessageBox.Show("Đã thêm sân.");
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var sanChon = dgvSan.CurrentRow?.DataBoundItem as SanTheThao;

            if (sanChon == null)
            {
                MessageBox.Show("Hãy chọn sân cần cập nhật.");
                return;
            }

            if (!KiemTraThongTin())
                return;

         
            sanChon.TenSan = txtTenSan.Text.Trim();
            sanChon.LoaiSan = cmbLoaiSan.SelectedItem.ToString();
            sanChon.DonGiaTheoGio = nudDonGia.Value;
            sanChon.TrangThai = chkTrangThai.Checked;

            JsonFileService.GhiDanhSachSan(danhSachSan);

            LoadDanhSachSan();
            LamMoi();

            MessageBox.Show("Đã cập nhật sân.");
        }
        private string TaoMaSanTuDong()
        {
            int maxSo = 0;
            if (danhSachSan != null)
            {
                foreach (var san in danhSachSan)
                {
                    if (!string.IsNullOrWhiteSpace(san.MaSan) && san.MaSan.StartsWith("S", StringComparison.OrdinalIgnoreCase))
                    {
                        string phanSo = san.MaSan.Substring(1);
                        if (int.TryParse(phanSo, out int so) && so > maxSo)
                        {
                            maxSo = so;
                        }
                    }
                }
            }
            return $"S{maxSo + 1:D2}";
        }
        private void LamMoi()
        {
            txtMaSan.ReadOnly = false;
            txtMaSan.Text = TaoMaSanTuDong();
            txtTenSan.Clear();
            cmbLoaiSan.SelectedIndex = -1;
            nudDonGia.Value = 0;
            chkTrangThai.Checked = true;
            dgvSan.ClearSelection();
        }
        private void dgvSan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSan.CurrentRow == null || !dgvSan.CurrentRow.Selected)
                return;

            var sanChon = dgvSan.CurrentRow.DataBoundItem as SanTheThao;
            if (sanChon == null)
                return;

            txtMaSan.Text = sanChon.MaSan;
            txtMaSan.ReadOnly = true;
            txtTenSan.Text = sanChon.TenSan;
            cmbLoaiSan.SelectedItem = sanChon.LoaiSan;
            nudDonGia.Value = sanChon.DonGiaTheoGio;
            chkTrangThai.Checked = sanChon.TrangThai;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var sanChon = dgvSan.CurrentRow?.DataBoundItem as SanTheThao;

            if (sanChon == null)
            {
                MessageBox.Show("Hãy chọn sân cần xóa.");
                return;
            }

            bool daCoPhieuDat = JsonFileService.DocLichDat()
                .Any(x => x.MaSan == sanChon.MaSan);

            if (daCoPhieuDat)
            {
                MessageBox.Show(
                    "Sân đã có phiếu đặt nên không thể xóa. " +
                    "Hãy bỏ chọn 'Cho phép đặt sân' để ngừng kinh doanh.");
                return;
            }

            var xacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa sân này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
                return;

            danhSachSan.RemoveAll(x => x.MaSan == sanChon.MaSan);
            JsonFileService.GhiDanhSachSan(danhSachSan);

            LoadDanhSachSan();
            LamMoi();

            MessageBox.Show("Đã xóa sân.");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
    }
}

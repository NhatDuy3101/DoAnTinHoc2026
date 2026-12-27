using System.Drawing;
using System.Windows.Forms;

namespace DoAnTinHoc2026.Views
{
    internal static class GiaoDienHelper
    {
        public static void DinhDangBang(DataGridView bang)
        {
            bang.ReadOnly = true;
            bang.AllowUserToAddRows = false;
            bang.MultiSelect = false;
            bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bang.RowHeadersVisible = false;

            bang.BackgroundColor = Color.White;
            bang.BorderStyle = BorderStyle.None;
            bang.GridColor = Color.FromArgb(225, 230, 235);
            bang.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            bang.EnableHeadersVisualStyles = false;
            bang.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 75, 115);
            bang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            bang.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            bang.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            bang.ColumnHeadersHeight = 42;

            bang.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            bang.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 65);
            bang.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 248);
            bang.DefaultCellStyle.SelectionForeColor = Color.Black;
            bang.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(242, 246, 250);

            bang.RowTemplate.Height = 36;
            bang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            DoiTenCot(bang, "MaLichDat", "Mã phiếu");
            DoiTenCot(bang, "MaSan", "Mã sân");
            DoiTenCot(bang, "TenKhachHang", "Tên khách hàng");
            DoiTenCot(bang, "SoDienThoai", "Số điện thoại");
            DoiTenCot(bang, "NgayDat", "Ngày đặt");
            DoiTenCot(bang, "GioBatDau", "Giờ bắt đầu");
            DoiTenCot(bang, "GioKetThuc", "Giờ kết thúc");
            DoiTenCot(bang, "TongTien", "Tổng tiền");
            DoiTenCot(bang, "TrangThaiThanhToan", "Thanh toán");
            DoiTenCot(bang, "TrangThaiDat", "Trạng thái đặt");

            if (bang.Columns.Contains("MaKhachHang"))
                bang.Columns["MaKhachHang"].Visible = false;

            if (bang.Columns.Contains("NgayDat"))
                bang.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy";

            if (bang.Columns.Contains("TongTien"))
                bang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
        }
        private static void DoiTenCot(
        DataGridView bang, string tenCot, string tieuDe)
        {
            if (bang.Columns.Contains(tenCot))
                bang.Columns[tenCot].HeaderText = tieuDe;
        }
    }
}
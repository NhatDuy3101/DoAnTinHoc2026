using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc2026.Models
{
    public class SanTheThao
    {
        public string MaSan { get; set; }
        public string TenSan { get; set; }
        public string LoaiSan { get; set; }
        public decimal DonGiaTheoGio {  get; set; }  
        public bool TrangThai {  get; set; }
    }
    public class LichDatSan
    {
        public string MaLichDat { get; set; }
        public string MaSan { get; set; }
        public DateTime NgayDat { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public string TrangThaiDat {  get; set; }
        public string MaKhachHang { get; set; }
    }
    
}

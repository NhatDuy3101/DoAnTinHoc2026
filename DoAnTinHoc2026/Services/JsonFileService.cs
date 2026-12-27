using DoAnTinHoc2026.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
namespace DoAnTinHoc2026.Services
{
    public static class JsonFileService
    {
        private static readonly string ThuMucDuLieu =
               Path.Combine(
                   Environment.GetFolderPath(
                       Environment.SpecialFolder.LocalApplicationData),
                   "DoAnTinHoc2026");
        private static string LayDuongDan(string tenFile)
        {
            Directory.CreateDirectory(ThuMucDuLieu);

            string duongDanMoi = Path.Combine(ThuMucDuLieu, tenFile);

            string duongDanCu = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                tenFile);

            if (!File.Exists(duongDanMoi) && File.Exists(duongDanCu))
            {
                File.Copy(duongDanCu, duongDanMoi);
            }

            return duongDanMoi;
        }

        public static List<SanTheThao> DocDanhSachSan()
        {
            string duongDan = LayDuongDan("san_data.json");

            if (!File.Exists(duongDan))
            {
                var sanMau = new List<SanTheThao>
                {
                    new SanTheThao
                    {
                        MaSan = "S01",
                        TenSan = "Sân 01",
                        LoaiSan = "Pickleball",
                        DonGiaTheoGio = 80000,
                        TrangThai = true
                    },
                    new SanTheThao
                    {
                        MaSan = "S02",
                        TenSan = "Sân 02",
                        LoaiSan = "Cầu lông",
                        DonGiaTheoGio = 50000,
                        TrangThai = true
                    },
                    new SanTheThao
                    {
                        MaSan = "S03",
                        TenSan = "Sân 03",
                        LoaiSan = "Tennis",
                        DonGiaTheoGio = 100000,
                        TrangThai = true
                    },
                    new SanTheThao
                    {
                        MaSan = "S04",
                        TenSan = "Sân 04",
                        LoaiSan = "Bóng đá mini",
                        DonGiaTheoGio = 250000,
                        TrangThai = true
                    }
                };

                GhiDanhSachSan(sanMau);
                return sanMau;
            }

            string json = File.ReadAllText(duongDan);

            return JsonSerializer.Deserialize<List<SanTheThao>>(json)
                   ?? new List<SanTheThao>();
        }

        public static void GhiDanhSachSan(List<SanTheThao> danhSach)
        {
            string duongDan = LayDuongDan("san_data.json");

            string json = JsonSerializer.Serialize(
                danhSach,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(duongDan, json);
        }

        public static List<LichDatSan> DocLichDat()
        {
            string duongDan = LayDuongDan("lich_data.json");

            if (!File.Exists(duongDan))
            {
                return new List<LichDatSan>();
            }

            string json = File.ReadAllText(duongDan);

            return JsonSerializer.Deserialize<List<LichDatSan>>(json)
                   ?? new List<LichDatSan>();
        }

        public static void GhiLichDat(List<LichDatSan> danhSach)
        {
            string duongDan = LayDuongDan("lich_data.json");

            string json = JsonSerializer.Serialize(
                danhSach,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(duongDan, json);
        }


        public static List<TaiKhoan> DocDanhSachTaiKhoan()
        {
            string duongDan = LayDuongDan("taikhoan_data.json");
            
            if(!File.Exists(duongDan))
                return new List<TaiKhoan>();

            string json = File.ReadAllText(duongDan);

            return JsonSerializer.Deserialize<List<TaiKhoan>>(json)
                ?? new List<TaiKhoan>();
        }
        public static void GhiDanhSachTaiKhoan(List<TaiKhoan> danhSach)
        {
            string duongDan = LayDuongDan("taikhoan_data.json");

            string json = JsonSerializer.Serialize(
                danhSach,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(duongDan,json);
        }
        public static void TaoTaiKhoanAdmin()
        {
            List<TaiKhoan> danhSach = DocDanhSachTaiKhoan();
            bool daCoAdmin = danhSach.Any(x => x.VaiTro == "Admin");
            if(!daCoAdmin)
            {
                danhSach.Add(new TaiKhoan
                {
                    MaTaiKhoan = "TK001",
                    TenDangNhap = "admin",
                    MatKhau = "admin123",
                    VaiTro = "Admin",
                    MaKhachHang = ""
                });
                GhiDanhSachTaiKhoan(danhSach);
            }
        }
        public static List<KhachHang> DocDanhSachKhachHang()
        {
            string duongDan = LayDuongDan("khachhang_data.json");
            if (!File.Exists(duongDan)) 
                return new List<KhachHang>();
            string json = File.ReadAllText(duongDan);
            return JsonSerializer.Deserialize<List<KhachHang>>(json)
                ?? new List<KhachHang>();
        }
        public static void GhiDanhSachKhachHang(List<KhachHang> danhSach)
        {
            string duongDan = LayDuongDan("khachhang_data.json");
            string json = JsonSerializer.Serialize(
                danhSach,
                new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(duongDan, json);
        }
    }
}

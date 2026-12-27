using DoAnTinHoc2026.Services;
using DoAnTinHoc2026.Views;
using System;
using DoAnTinHoc2026.Models;
using System.Windows.Forms;

namespace DoAnTinHoc2026
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            JsonFileService.TaoTaiKhoanAdmin();

            using (FormDangNhap formDN = new FormDangNhap())
            {
                if (formDN.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(
                        new FormMain(formDN.TaiKhoanDangNhap));
                }
            }
        }
    }
}

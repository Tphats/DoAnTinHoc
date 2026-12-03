using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien
{
    internal class TaiKhoanDangNhap
    {
            public static int MaTK { get; set; }
            public static string TenDangNhap { get; set; }
            public static string MatKhau { get; set; }
            public static string VaiTro { get; set; }
            public static int? MaDocGia { get; set; }
            public static void DangXuat()
            {
                MaTK = 0;
                TenDangNhap = null;
                MatKhau = null;
                VaiTro = null;
                MaDocGia = null;
            }
    }
}

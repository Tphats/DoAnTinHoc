using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    internal class XuLyDuLieu
    {
        public static int LayMaTheoTen(
                                        string Table,
                                        string KeyName,
                                        string tenCotTen,
                                        string tenCanTim)
        {
            DBConnection Connect = new DBConnection();
            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = $"SELECT {KeyName} FROM {Table} WHERE {tenCotTen} = @Ten";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Ten", SqlDbType.NVarChar).Value = tenCanTim;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return Convert.ToInt32(ketQua);

                    return -1;
                }
            }
        }
        public static string LayTenTheoMa(string Table, string KeyName, string Colum, int key)
        {
            DBConnection Connect = new DBConnection();
            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = $"SELECT {Colum} FROM {Table} WHERE {KeyName} = @Ma";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = key;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return ketQua.ToString();

                    return "";
                }
            }
        }
        public static string LaySDTTheoMaDG(int maDG)
        {
            DBConnection Connect = new DBConnection();

            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = "SELECT SDT FROM DocGia WHERE MaDocGia = @MaDG";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return ketQua.ToString();

                    return "";
                }
            }
        }
        public static string LayEmailTheoMaDG(int maDG)
        {
            DBConnection Connect = new DBConnection();

            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Email FROM DocGia WHERE MaDocGia = @MaDG";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return ketQua.ToString();

                    return "";
                }
            }
        }
        // Đếm tổng số phiếu mượn của độc giả (mỗi dòng trong PhieuMuon là 1 lượt)
        public static int LayLuotMuonTheoMaDG(int maDG)
        {
            DBConnection Connect = new DBConnection();

            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                               FROM PhieuMuon
                               WHERE MaDocGia = @MaDG";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return Convert.ToInt32(ketQua);

                    return 0;
                }
            }
        }
        // Đếm số phiếu quá hạn: chỉ so sánh HanTra với ngày hiện tại, KHÔNG xét TrangThai
        public static int LaySoLanQuaHanTheoMaDG(int maDG)
        {
            DBConnection Connect = new DBConnection();

            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                               FROM PhieuMuon
                               WHERE MaDocGia = @MaDG
                                 AND HanTra < CAST(GETDATE() AS DATE)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;

                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null && ketQua != DBNull.Value)
                        return Convert.ToInt32(ketQua);

                    return 0;
                }
            }
        }
        public static void CapNhatTrangThaiQuaHan()
        {
            DBConnection Connect = new DBConnection();
            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE PhieuMuon
                       SET TrangThai = N'Quá hạn'
                       WHERE CAST(GETDATE() AS DATE) > CAST(HanTra AS DATE)
                       AND TrangThai = N'Đang mượn'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

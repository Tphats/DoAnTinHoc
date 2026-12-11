using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmChiTietDocGia : Form
    {
        int maDG;
        public FrmChiTietDocGia(string maDocGia)
        {
            InitializeComponent();
            maDG = Convert.ToInt32(maDocGia);
            txtMaUser.Text = maDocGia;
            txtTenUser.Text = XuLyDuLieu.LayTenTheoMa("DocGia", "MaDocGia", "HoTen", maDG);
            txtSDT.Text = XuLyDuLieu.LaySDTTheoMaDG(maDG);
            txtEmail.Text = XuLyDuLieu.LayEmailTheoMaDG(maDG);
        }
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
        private void FrmChiTietDocGia_Load(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            txtLuotMuon.Text = XuLyDuLieu.LayLuotMuonTheoMaDG(maDG).ToString();
            txtQuaHan.Text = XuLyDuLieu.LaySoLanQuaHanTheoMaDG(maDG).ToString();
        }
    }
}

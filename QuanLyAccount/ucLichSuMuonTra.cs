using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    public partial class ucLichSuMuonTra : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucLichSuMuonTra()
        {
            InitializeComponent();
        }
        private void ucLichSuMuonTra_Load(object sender, EventArgs e)
        {
            LoadLSMuonTra();
            LoadThongKe();
        }
        private void LoadLSMuonTra()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    string sql = @"
                SELECT
                    PM.MaPM,
                    PM.NgayMuon,
                    PM.HanTra,
                    PM.TrangThai,
                    PT.NgayTra,
                    ISNULL(PT.TienPhat, 0) AS TienPhat,
                    ISNULL(SM.SachMuon, N'') AS SachMuon
                FROM PhieuMuon PM

                LEFT JOIN PhieuTra PT 
                    ON PM.MaPM = PT.MaPM

                OUTER APPLY
                (
                    SELECT STRING_AGG(
                        CONVERT(NVARCHAR(MAX), S.TenSach), N', '
                    ) AS SachMuon
                    FROM ChiTietPhieuMuon CT
                    INNER JOIN Sach S ON CT.MaSach = S.MaSach
                    WHERE CT.MaPM = PM.MaPM
                ) SM

                WHERE PM.MaDocGia = @MaDocGia
                ORDER BY PM.NgayMuon DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaDocGia",
                            Convert.ToInt32(TaiKhoanDangNhap.MaDocGia)
                        );

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dgvDSMT.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải lịch sử mượn trả: " + ex.Message);
                }
            }
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            LoadLSMuonTra();
        }
        private void LocNgay()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    string sql = @"
                SELECT
                    PM.MaPM,
                    PM.NgayMuon,
                    PM.HanTra,
                    PM.TrangThai,
                    PT.NgayTra,
                    ISNULL(PT.TienPhat, 0) AS TienPhat,
                    ISNULL(SM.SachMuon, N'') AS SachMuon
                FROM PhieuMuon PM
                LEFT JOIN PhieuTra PT 
                    ON PM.MaPM = PT.MaPM
                OUTER APPLY
                (
                    SELECT STRING_AGG(
                        CONVERT(NVARCHAR(MAX), S.TenSach), N', '
                    ) AS SachMuon
                    FROM ChiTietPhieuMuon CT
                    INNER JOIN Sach S ON CT.MaSach = S.MaSach
                    WHERE CT.MaPM = PM.MaPM
                ) SM
                WHERE PM.MaDocGia = @MaDocGia
                AND CAST(PM.NgayMuon AS DATE) BETWEEN @TuNgay AND @DenNgay
                ORDER BY PM.NgayMuon DESC";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaDocGia",
                            Convert.ToInt32(TaiKhoanDangNhap.MaDocGia)
                        );
                        cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                        cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvDSMT.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lọc theo ngày: " + ex.Message);
                }
            }
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            if(dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }
            LocNgay();
        }
        private void LoadThongKe()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_DangMuon = @"select COUNT(*) from PhieuMuon
                                            where MaDocGia=@MaDocGia and TrangThai = N'Đang mượn'";
                    string sql_DaTra = @"select COUNT(*) from PhieuMuon
                                        where MaDocGia=@MaDocGia and TrangThai = N'Đã trả'";
                    string sql_TongLuotMuon = @"select COUNT(*) from PhieuMuon
                                                where MaDocGia=@MaDocGia";
                    using (SqlCommand cmd_DangMuon = new SqlCommand(sql_DangMuon, conn))
                    {
                        cmd_DangMuon.Parameters.AddWithValue("@MaDocGia", Convert.ToInt32(TaiKhoanDangNhap.MaDocGia));
                        int countDangMuon = (int)cmd_DangMuon.ExecuteScalar();
                        lblSoDangMuon.Text = countDangMuon.ToString();
                    }
                    using (SqlCommand cmd_DaTra = new SqlCommand(sql_DaTra, conn))
                    {
                        cmd_DaTra.Parameters.AddWithValue("@MaDocGia", Convert.ToInt32(TaiKhoanDangNhap.MaDocGia));
                        int countDaTra = (int)cmd_DaTra.ExecuteScalar();
                        lblDatra.Text = countDaTra.ToString();
                    }
                    using (SqlCommand cmd_TongLuotMuon = new SqlCommand(sql_TongLuotMuon, conn))
                    {
                        cmd_TongLuotMuon.Parameters.AddWithValue("@MaDocGia", Convert.ToInt32(TaiKhoanDangNhap.MaDocGia));
                        int countTongLuotMuon = (int)cmd_TongLuotMuon.ExecuteScalar();
                        lblLuotMuon.Text = countTongLuotMuon.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}

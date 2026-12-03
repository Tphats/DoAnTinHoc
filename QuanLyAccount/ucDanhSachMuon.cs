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
    public partial class ucDanhSachMuon : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucDanhSachMuon()
        {
            InitializeComponent();
        }
        private void ucDanhSachMuon_Load(object sender, EventArgs e)
        {
            LoadDanhSachMuon();
            LoadMaPM_TT();
        }
        private void LoadDanhSachMuon()
        {
            DBConnection Connect = new DBConnection();
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"
                                                                        SELECT phieumuon.MaPM, MaDocGia,TenSach, CT.SoLuong, NgayMuon, HanTra, TrangThai
                                    , DATEDIFF(DAY, CAST(NgayMuon AS DATE), CAST(HanTra AS DATE)) as SoNgayConLai
                                    FROM PhieuMuon join PhieuTra on PhieuMuon.MaPM=PhieuTra.MaPM
                                    join ChiTietPhieuMuon CT on PhieuMuon.MaPM=CT.MaPM
                                    join Sach on Sach.MaSach=CT.MaSach
                                    WHERE MaDocGia = @MaDocGia"; 
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDocGia", TaiKhoanDangNhap.MaDocGia);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvDanhSachMuon.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void dgvDanhSachMuon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDanhSachMuon.Rows.Count)
            {
                DataGridViewRow row = dgvDanhSachMuon.Rows[e.RowIndex];
                lblMa.Text = row.Cells["colMaPM"].Value.ToString();
                dtpNgayMuon.Value = DateTime.Parse(row.Cells["colNgayMuon"].Value.ToString());
                dtpHanTra.Value = DateTime.Parse(row.Cells["colHanTra"].Value.ToString());
                lblTT.Text = row.Cells["colTrangThai"].Value.ToString();
            }
        }
        private void LoadMaPM_TT()
        {
            using (SqlConnection conn = new DBConnection().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_MaPM = "SELECT MaPM FROM PhieuMuon WHERE MaDocGia = @MaDocGia";
                    string sql_TrangThai = "SELECT TrangThai FROM PhieuMuon WHERE MaDocGia = @MaDocGia";
                    using (SqlCommand cmd = new SqlCommand(sql_MaPM, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDocGia", TaiKhoanDangNhap.MaDocGia);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            lblMa.Text = result.ToString();
                        }
                    }
                    using (SqlCommand cmd = new SqlCommand(sql_TrangThai, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDocGia", TaiKhoanDangNhap.MaDocGia);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            lblTT.Text = result.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTraSach_Click(object sender, EventArgs e)
        {
            frmUser frm = this.FindForm() as frmUser;
            if (frm != null)
            {
                frm.HienthiUserControl(new ucLapPhieuTra());
            }
        }

        private void btnMuonSach_Click(object sender, EventArgs e)
        {
            frmUser frm = this.FindForm() as frmUser;
            if (frm != null)
            {
                frm.HienthiUserControl(new ucLapPhieuMuon());
            }
        }
    }
}

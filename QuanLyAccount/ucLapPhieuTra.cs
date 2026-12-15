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
    public partial class ucLapPhieuTra : UserControl
    {
        DBConnection Connect = new DBConnection();
        private decimal TP;
        public ucLapPhieuTra()
        {
            InitializeComponent();
            XuLyDuLieu.CapNhatTrangThaiQuaHan();
            LoadTenDG();
        }
        private decimal getTienPhat()
        {
            decimal TP = 0;
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select TienPhatMoiNgay from CaiDat
                                    where MaCaiDat = 1 ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (cmd.ExecuteScalar() != null || cmd.ExecuteScalar() != DBNull.Value)
                            TP = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                    return TP;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return TP;
                }
            }
        }
        private Decimal TienPhat(DateTime NgayTra, DateTime HanTra)
        {
            decimal tienphat = 0;
            if (NgayTra > HanTra)
            {
                int songay = (NgayTra.Date - HanTra.Date).Days;
                tienphat = getTienPhat() * songay;
            }
            return tienphat;

        }
        private void GetHanTra()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select HanTra from PhieuMuon where MaPM = @MaPM";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaPM", Convert.ToInt32(txtMaPM.Text));
                        object kq = cmd.ExecuteScalar();
                        if (kq != null && kq != DBNull.Value)
                        {
                            dtHanTra.Value = Convert.ToDateTime(kq.ToString());
                        }
                        else
                            dtHanTra.Value = DateTime.Now;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnLapPT_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_check = @"select TrangThai from PhieuMuon where MaPM = @MaPM";
                    using (SqlCommand cmd_check = new SqlCommand(sql_check, conn))
                    {
                        cmd_check.Parameters.AddWithValue("@MaPM", Convert.ToInt32(txtMaPM.Text));
                        object result = cmd_check.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string trangThai = result.ToString();
                            if (trangThai == "Đã trả")
                            {
                                MessageBox.Show("Phiếu mượn này đã được trả trước đó. Không thể lập phiếu trả.");
                                return;
                            }
                        }
                    }
                    string sql = @"insert into PhieuTra (MaPM, NgayTra, TienPhat)
                                    values (@MaPM, @NgayTra, @TienPhat)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaPM", Convert.ToInt32(txtMaPM.Text));
                        cmd.Parameters.AddWithValue("@NgayTra", dtNgayTra.Value);
                        cmd.Parameters.AddWithValue("@TienPhat", TienPhat(dtNgayTra.Value, dtHanTra.Value));
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Lập phiếu phạt thành công");
                            string sql_updateTT = @"UPDATE PhieuMuon
                                            SET TrangThai = N'Đã trả'
                                            WHERE MaPM = @MaPM";

                            using (SqlCommand cmdUpdate = new SqlCommand(sql_updateTT, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@MaPM", Convert.ToInt32(txtMaPM.Text));
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnXemTP_Click(object sender, EventArgs e)
        {
            decimal TP = TienPhat(dtNgayTra.Value, dtHanTra.Value);
            txtTienPhat.Text = Convert.ToString(TP);
        }

        private void bnt_XemDSPM_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    string search = cboDG.Text.Trim();
                    conn.Open();
                    string sql = @"select PM.MaPM, PM.MaDocGia, HoTen, NgayMuon
                            , HanTra, TrangThai, CT.SoLuong as 'Số sách mượn' 
                            from PhieuMuon PM 
                            join ChiTietPhieuMuon CT on PM.MaPM=CT.MaPM
                            join DocGia DG on PM.MaDocGia=DG.MaDocGia
                            where CAST(PM.MaDocGia AS VARCHAR(20)) = @MaDG OR DG.HoTen like @HoTen";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDG", search);
                        cmd.Parameters.AddWithValue("@HoTen", "%" + search + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvDSPM.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void LoadTenDG()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    string sql = @"SELECT MaDocGia, HoTen FROM DocGia";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboDG.DataSource = dt;
                    cboDG.DisplayMember = "HoTen";
                    cboDG.ValueMember = "MaDocGia";
                    cboDG.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh sách độc giả: " + ex.Message);
                }
            }
        }
        private void txtMaPM_TextChanged(object sender, EventArgs e)
        {
            GetHanTra();
        }

        private void dgvDSPM_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataGridViewRow row = dgvDSPM.Rows[e.RowIndex];
            txtMaPM.Text = row.Cells["MaPM"].Value?.ToString();
            //dtHanTra.Value = Convert.ToDateTime(row.Cells["HanTra"].Value);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select HoTen, MaDocGia from DocGia
                                    where HoTen like @maDG";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maDG","%" + cboDG.Text.Trim() + "%");
                        SqlDataAdapter ap = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        ap.Fill(dt);
                        cboDG.DataSource = dt;
                        cboDG.DisplayMember = "HoTen";
                        cboDG.ValueMember = "MaDocGia";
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

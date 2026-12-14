using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    public partial class ucQLPhieuTra : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucQLPhieuTra()
        {
            InitializeComponent();
            
        }
        
        private void LoadTongQuan()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_TongPT = @"SELECT COUNT(*)
                                        FROM PhieuTra";
                    using (SqlCommand cmd = new SqlCommand(sql_TongPT, conn))
                    {
                        txtSoLuongPM.Text = cmd.ExecuteScalar().ToString();
                    }
                    string sql_QH = @"SELECT COUNT(*)
                                    FROM PhieuMuon
                                    where TrangThai = N'Quá hạn'";

                    using (SqlCommand cmd = new SqlCommand(sql_QH, conn))
                    {
                        txtQuaHan.Text = cmd.ExecuteScalar().ToString();
                    }
                    string sql_DungHan = @"SELECT COUNT(*)
                                    FROM PhieuTra PT
                                    join PhieuMuon PM on PM.MaPM=PT.MaPM
                                    where PT.NgayTra < PM.HanTra";
                    using (SqlCommand cmd = new SqlCommand(sql_DungHan, conn))
                    {
                        txtDungHan.Text = cmd.ExecuteScalar().ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadTen_Search()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT MaDocGia, HoTen FROM DocGia";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboTenDG.DataSource = dt;
                        cboTenDG.DisplayMember = "HoTen";
                        cboTenDG.ValueMember = "MaDocGia";
                        cboTenDG.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            FrmChiTietPhieu frm = new FrmChiTietPhieu(txtMaPT.Text,txtMaPM.Text, "PT");
            frm.Show();
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (txtMaPT.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mã phiếu trả hoặc mã độc giả", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmChiTietPhieu frm = new FrmChiTietPhieu(txtMaPT.Text, txtMaPM.Text , "PT");
            frm.Show();
        }
        private void LoadDgv()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_DGV = @"SELECT 
                                        PM.MaPM, PT.MaPT, HoTen,
                                        NgayMuon,
                                        HanTra,
                                        PT.NgayTra,
                                        TrangThai,
                                        TenSach,
                                        CTPM.SoLuong,
                                        TienPhat
                                        FROM PhieuTra PT
                                        JOIN PhieuMuon PM ON PM.MaPM = PT.MaPM
                                        JOIN ChiTietPhieuMuon CTPM ON PM.MaPM = CTPM.MaPM
                                        join DocGia DG on PM.MaDocGia=DG.MaDocGia
                                        JOIN Sach S ON S.MaSach = CTPM.MaSach";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql_DGV, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPT.DataSource = dt;
                    LoadTongQuan();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXemDS_Click(object sender, EventArgs e)
        {
            LoadDgv();
        }

        private void dgvPT_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPT.Rows[e.RowIndex];

            txtMaPM.Text = row.Cells["MaPM"].Value?.ToString();
            txtMaPT.Text = row.Cells["MaPT"].Value?.ToString();
            cboTrangThai.Text =row.Cells["TrangThai"].Value?.ToString();
            dtNgayTra.Value = Convert.ToDateTime(row.Cells["NgayTra"].Value);
            dtHanTra.Value = Convert.ToDateTime(row.Cells["HanTra"].Value);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Xác nhận trước khi xóa
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu trả này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"DELETE FROM PhieuTra
                           WHERE MaPT = @MaPT";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaPT", SqlDbType.Int).Value =
                            Convert.ToInt32(txtMaPT.Text);

                        int soDong = cmd.ExecuteNonQuery();

                        if (soDong > 0)
                        {
                            MessageBox.Show("Xóa phiếu trả thành công!");

                            txtMaPT.Clear();
                            LoadDgv();
                            LoadTongQuan();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy phiếu trả cần xóa!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void ucQLPhieuTra_Load(object sender, EventArgs e)
        {
            LoadTongQuan();
            LoadDgv();
            LoadTen_Search();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPM.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();

                string sql = @"
            UPDATE PhieuTra
            SET NgayTra = @NgayTra
            WHERE MaPM = @MaPM";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@NgayTra", dtNgayTra.Value.Date);
                    cmd.Parameters.AddWithValue("@MaPM", txtMaPM.Text);

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Cập nhật phiếu trả thành công!");
                        LoadDgv();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phiếu trả!");
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maDG = cboTenDG.Text.Trim();
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT 
                PM.MaPM, PT.MaPT,
                Hoten,PM.NgayMuon,
                PM.HanTra,
                PT.NgayTra,
                PM.TrangThai,
                S.TenSach,
                CTPM.SoLuong,
                PT.TienPhat
               FROM PhieuTra PT
               JOIN PhieuMuon PM ON PM.MaPM = PT.MaPM
               JOIN DocGia DG ON DG.MaDocGia = PM.MaDocGia
               JOIN ChiTietPhieuMuon CTPM ON PM.MaPM = CTPM.MaPM
               JOIN Sach S ON S.MaSach = CTPM.MaSach

                                WHERE CAST(DG.MaDocGia AS VARCHAR(20)) = @MaDG
                                OR DG.HoTen LIKE @HoTen";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaDG", SqlDbType.VarChar).Value = maDG;
                        cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = "%" + maDG + "%";
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvPT.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
    }
}

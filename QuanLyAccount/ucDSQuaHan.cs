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
    public partial class ucDSQuaHan : UserControl
    {
        DBConnection Connect = new DBConnection();

        public ucDSQuaHan()
        {
            InitializeComponent();
        }

        private void ucDSQuaHan_Load(object sender, EventArgs e)
        {
            XuLyDuLieu.CapNhatTrangThaiQuaHan();
            LoadMaDG();
            LoadTenDG();
            LoadDgv();
        }

        private void LoadMaDG()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT MaDocGia FROM DocGia";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboMaDG.DataSource = dt;
                        cboMaDG.DisplayMember = "MaDocGia";
                        cboMaDG.ValueMember = "MaDocGia";
                        cboMaDG.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadTenDG()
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

                        cboTenSach.DataSource = dt;
                        cboTenSach.DisplayMember = "HoTen";
                        cboTenSach.ValueMember = "MaDocGia";
                        cboTenSach.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadDgv()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"
                                    SELECT
                                        pm.MaPM,
                                        dg.MaDocGia,
                                        dg.HoTen,
                                        pm.HanTra,
                                        pm.TrangThai,
                                        pt.NgayTra,
                                        s.MaSach,
                                        s.TenSach,
                                        ct.SoLuong
                                    FROM PhieuMuon pm
                                    JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                                    JOIN ChiTietPhieuMuon ct ON pm.MaPM = ct.MaPM
                                    JOIN Sach s ON ct.MaSach = s.MaSach
                                    LEFT JOIN PhieuTra pt ON pm.MaPM = pt.MaPM
                                    WHERE pm.HanTra < CAST(GETDATE() AS DATE)
                                    AND (pt.MaPT IS NULL OR pt.NgayTra > pm.HanTra)";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSach.DataSource = dt;

                    DataTable dtDG = dt.DefaultView.ToTable(true, "MaDocGia");
                    label8.Text = "Tổng Số Độc Giả: " + dtDG.Rows.Count;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadDgv_Loc(int maDG)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"
                                    SELECT
                                        pm.MaPM,
                                        dg.MaDocGia,
                                        dg.HoTen,
                                        pm.HanTra,
                                        pm.TrangThai,
                                        pt.NgayTra,
                                        s.MaSach,
                                        s.TenSach,
                                        ct.SoLuong
                                    FROM PhieuMuon pm
                                    JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                                    JOIN ChiTietPhieuMuon ct ON pm.MaPM = ct.MaPM
                                    JOIN Sach s ON ct.MaSach = s.MaSach
                                    LEFT JOIN PhieuTra pt ON pm.MaPM = pt.MaPM
                                    WHERE pm.HanTra < CAST(GETDATE() AS DATE)
                                    AND (pt.MaPT IS NULL OR pt.NgayTra > pm.HanTra)
                                    AND dg.MaDocGia = @MaDG";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvSach.DataSource = dt;

                        DataTable dtDG = dt.DefaultView.ToTable(true, "MaDocGia");
                        label8.Text = "Tổng Số Độc Giả: " + dtDG.Rows.Count;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void bntTim_Click(object sender, EventArgs e)
        {
            if (cboMaDG.SelectedIndex == -1 && cboTenSach.SelectedIndex == -1)
            {
                LoadDgv();
                return;
            }

            int maDG;
            if (cboMaDG.SelectedValue != null)
                maDG = Convert.ToInt32(cboMaDG.SelectedValue);
            else
                maDG = Convert.ToInt32(cboTenSach.SelectedValue);

            LoadDgv_Loc(maDG);
        }

        private void dgvSach_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSach.Rows[e.RowIndex];

            cboMaDG.Text = row.Cells["MaDocGia"].Value?.ToString();
            cboTenSach.Text = row.Cells["HoTen"].Value?.ToString();

            if (row.Cells["HanTra"].Value != null && row.Cells["HanTra"].Value != DBNull.Value)
                dtNgayMuon.Value = Convert.ToDateTime(row.Cells["HanTra"].Value);
        }

        private void cboMaDG_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboMaDG.SelectedValue != null)
            {
                cboTenSach.SelectedValue = cboMaDG.SelectedValue;
            }
        }

        private void cboTenSach_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboTenSach.SelectedValue != null)
            {
                cboMaDG.SelectedValue = cboTenSach.SelectedValue;
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

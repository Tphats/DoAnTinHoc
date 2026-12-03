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
    public partial class ucDanhSachSach : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucDanhSachSach()
        {
            InitializeComponent();
        }

        private void ucDanhSachSach_Load(object sender, EventArgs e)
        {
            LoadDanhSachSach();
            LoadTheLoai();
        }
        private void LoadDanhSachSach()
        {
            using(SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT
                                        S.MaSach,
                                        S.TenSach,
                                        S.SoLuongCon,
                                        TG.TenTacGia,
                                        NXB.TenNXB,
                                        TL.TenTheLoai
                                    FROM Sach S
                                    LEFT JOIN TacGia TG ON S.MaTacGia = TG.MaTacGia
                                    LEFT JOIN NhaXuatBan NXB ON S.MaNXB = NXB.MaNXB
                                    LEFT JOIN TheLoai TL ON S.MaTheLoai = TL.MaTheLoai";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvDanhSachSach.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadTheLoai()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT MaTheLoai, TenTheLoai FROM TheLoai";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            cboTheLoai.DataSource = dt;
                            cboTheLoai.DisplayMember = "TenTheLoai";
                            cboTheLoai.ValueMember = "MaTheLoai";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT
                                        S.MaSach,
                                        S.TenSach,
                                        S.SoLuongCon,
                                        TG.TenTacGia,
                                        NXB.TenNXB,
                                        TL.TenTheLoai
                                    FROM Sach S
                                    LEFT JOIN TacGia TG ON S.MaTacGia = TG.MaTacGia
                                    LEFT JOIN NhaXuatBan NXB ON S.MaNXB = NXB.MaNXB
                                    LEFT JOIN TheLoai TL ON S.MaTheLoai = TL.MaTheLoai
                                    WHERE 1=1";
                    if (!string.IsNullOrEmpty(txtTimKiem.Text))
                    {
                        sql += " AND S.TenSach LIKE @TenSach";
                    }
                    if (cboTheLoai.SelectedValue != null && cboTheLoai.SelectedValue.ToString() != "")
                    {
                        sql += " AND TL.MaTheLoai = @MaTheLoai";
                    }
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(txtTimKiem.Text))
                        {
                            cmd.Parameters.AddWithValue("@TenSach", "%" + txtTimKiem.Text + "%");
                        }
                        if (cboTheLoai.SelectedValue != null && cboTheLoai.SelectedValue.ToString() != "")
                        {
                            cmd.Parameters.AddWithValue("@MaTheLoai", cboTheLoai.SelectedValue);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvDanhSachSach.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT
                                        S.MaSach,
                                        S.TenSach,
                                        S.SoLuongCon,
                                        TG.TenTacGia,
                                        NXB.TenNXB,
                                        TL.TenTheLoai
                                    FROM Sach S
                                    LEFT JOIN TacGia TG ON S.MaTacGia = TG.MaTacGia
                                    LEFT JOIN NhaXuatBan NXB ON S.MaNXB = NXB.MaNXB
                                    LEFT JOIN TheLoai TL ON S.MaTheLoai = TL.MaTheLoai";
                    if (cboTheLoai.SelectedValue != null && cboTheLoai.SelectedValue.ToString() != "")
                    {
                        sql += " WHERE TL.MaTheLoai = @MaTheLoai";
                    }
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (cboTheLoai.SelectedValue != null && cboTheLoai.SelectedValue.ToString() != "")
                        {
                            cmd.Parameters.AddWithValue("@MaTheLoai", cboTheLoai.SelectedValue);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvDanhSachSach.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            LoadDanhSachSach();
        }
    }
}

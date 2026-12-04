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
    public partial class ucThongTinCaNhan : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucThongTinCaNhan()
        {
            InitializeComponent();
            LoadInfo();
        }
        private void LoadInfo()
        {
            int maUser = TaiKhoanDangNhap.MaDocGia;
            using(SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM DocGia WHERE MaDocGia = @MaDocGia";
                using(SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = maUser;
                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtHoTen.Text = reader["HoTen"].ToString();
                            txtMaDG.Text = reader["MaDocGia"].ToString();
                            txtSoDT.Text = reader["SDT"].ToString();
                            txtEmail.Text = reader["Email"].ToString();
                            txtDiaChi.Text = reader["DiaChi"].ToString();
                            if(reader["GioiTinh"].ToString() == "Nam")
                            {
                                radNam.Checked = true;
                            }
                            else
                            {
                                radNu.Checked = true;
                            }
                        }
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtSoDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtHoTen.Clear();
            txtMaDG.Clear();
        }
    }
}

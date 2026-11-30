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
    public partial class ucQuaHan : UserControl
    {
        DBConnection Connect = new DBConnection();
        private int quahan;
        public ucQuaHan()
        {
            InitializeComponent();
            LoadDgv();
            LoadTongQH();
        }
        private void LoadTongQH()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();
                try
                {
                    string sql = @"select count(*) from PhieuMuon
                                    join DocGia on PhieuMuon.MaDocGia=DocGia.MaDocGia
                                    where TrangThai = N'Quá hạn'";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        txtQuaHan.Text = cmd.ExecuteScalar().ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void LoadDgv()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                conn.Open();
                try
                {
                    string sql = @"select * from PhieuMuon
                                    join DocGia on PhieuMuon.MaDocGia=DocGia.MaDocGia
                                    where TrangThai = N'Quá hạn'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DgvQuaHan.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}

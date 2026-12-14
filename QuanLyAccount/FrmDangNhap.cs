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
    public partial class FrmDangNhap : Form
    {
        DBConnection Connect = new DBConnection();
        public FrmDangNhap()
        {
            InitializeComponent();
            
        }
        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            
        }
        public void HienthiUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            pnlRegister.Controls.Clear();
            pnlRegister.Controls.Add(uc);
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text == "" || txtMK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT MaTK, TenDangNhap, MatKhau, VaiTro
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                AND MatKhau = @MatKhau";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                            .Value = txtTenDN.Text.Trim();

                        cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 100)
                            .Value = txtMK.Text;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                TaiKhoanDangNhap.MaTK = Convert.ToInt32(reader["MaTK"]);
                                TaiKhoanDangNhap.TenDangNhap = reader["TenDangNhap"].ToString();
                                TaiKhoanDangNhap.MatKhau = reader["MatKhau"].ToString();
                                TaiKhoanDangNhap.VaiTro = reader["VaiTro"].ToString();
                                if (TaiKhoanDangNhap.VaiTro == "Admin")
                                {
                                    FrmAdmin frm = new FrmAdmin();
                                    frm.Show();
                                }
                                else
                                {
                                    FrmNhanVien frm = new FrmNhanVien();
                                    frm.Show();
                                }
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void Thoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        

        private void checkMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMK.UseSystemPasswordChar = !checkMK.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn thoát chương trình ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

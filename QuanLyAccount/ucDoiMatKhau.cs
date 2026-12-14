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
    public partial class ucDoiMatKhau : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string tenDN = TaiKhoanDangNhap.TenDangNhap; // Lấy tên đăng nhập từ lớp TaiKhoanDangNhap
                    string matKhauCu = txtMatKhauCu.Text;
                    string matKhauMoi = txtMatKhauMoi.Text;
                    //Kiểm tra xem mật khẩu mới có trùng với mật khẩu cũ không
                    if(matKhauCu == matKhauMoi)
                    {
                        MessageBox.Show("Mật khẩu mới không được trùng với mật khẩu cũ");
                        return;
                    }    
                    //Kiểm tra xem mật khẩu cũ có đúng không
                    if(matKhauCu != TaiKhoanDangNhap.MatKhau)
                    {
                        MessageBox.Show("Mật khẩu cũ không đúng!");
                        return;
                    }
                    string xacNhanMatKhauMoi = txtXacNhanMatKhau.Text;
                    if(matKhauMoi != xacNhanMatKhauMoi)
                    {
                        MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu mới không khớp!");
                        return;
                    }
                    // Cập nhật mật khẩu mới vào cơ sở dữ liệu
                    string sql_doiMatKhau = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDN";
                    using (SqlCommand cmd = new SqlCommand(sql_doiMatKhau, conn))
                    {
                        cmd.Parameters.AddWithValue("@MatKhauMoi", matKhauMoi);
                        cmd.Parameters.AddWithValue("@TenDN", tenDN);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đổi mật khẩu thành công!");
                        TaiKhoanDangNhap.MatKhau = matKhauMoi;

                        txtMatKhauCu.Clear();
                        txtMatKhauMoi.Clear();
                        txtXacNhanMatKhau.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauCu.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            txtMatKhauMoi.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            txtXacNhanMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
    }
}

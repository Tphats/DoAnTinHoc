using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class ucDangkyTK : UserControl
    {
        DBConnection connect = new DBConnection();
        public ucDangkyTK()
        {
            InitializeComponent();
        }
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text == "" || txtMK.Text == "" || txtNhaplaiMK.Text == "" || txtTen.Text == "" || txtSDT.Text == "" || txtEmail.Text == ""
                || txtDC.Text == "" || rbtnNam.Checked == false && rbtnNu.Checked == false)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            using (SqlConnection conn = connect.GetConnection())
            {
                conn.Open();
                if (txtMK.Text.Trim() != txtNhaplaiMK.Text.Trim())
                {
                    MessageBox.Show("Nhập lại mật khẩu chưa khớp!");
                    return;
                }
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        //Kiểm tra tên đăng nhập đã tồn tại chưa
                        string sql_Check = @"SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                        using (SqlCommand cmdCheck = new SqlCommand(sql_Check, conn, tran))
                        {
                            cmdCheck.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = txtTenDN.Text.Trim();
                            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Tên đăng nhập đã tồn tại!");
                                return;
                            }
                        }
                        //Info
                        int maDG;
                        string sql_Info = @"INSERT INTO DocGia (HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email)
                                        VALUES
                                        (@HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email)
                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (SqlCommand cmd = new SqlCommand(sql_Info, conn, tran))
                        {
                            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtTen.Text.Trim();
                            cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtNgaySinh.Value;
                            if (rbtnNam.Checked)
                                cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = "Nam";
                            else
                                cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = "Nu";
                            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDC.Text;
                            cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 15).Value = txtSDT.Text;
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = txtEmail.Text;
                            maDG = Convert.ToInt32(cmd.ExecuteScalar());

                        }
                        //Account
                        string sql_Acc = @"INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, MaDocGia)
                                           VALUES 
                                           (@TenDangNhap, @MatKhau, @VaiTro, @MaDocGia)";
                        using (SqlCommand cmd = new SqlCommand(sql_Acc, conn, tran))
                        {
                            cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = txtTenDN.Text.Trim();
                            cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 100).Value = txtMK.Text.Trim();
                            if(TaiKhoanDangNhap.VaiTro == "Admin")
                                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "Librarian";
                            else
                                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "User";
                            cmd.Parameters.AddWithValue("@MaDocGia", maDG);
                            cmd.ExecuteNonQuery();
                            tran.Commit();
                            MessageBox.Show("Đăng ký thành công");
                        }
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void ucDangkyTK_Load(object sender, EventArgs e)
        {
            
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

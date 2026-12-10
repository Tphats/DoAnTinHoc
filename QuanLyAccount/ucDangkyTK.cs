using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
        private bool KiemTraSDT(string sdt)
        {
            return Regex.IsMatch(sdt, @"^0\d{9}$");
        }
        private bool kiemTraEmail(string email)
        {
            return Regex.IsMatch(email, @"\A[a-zA-Z0-9]+@(gmail\.com|outlook\.com|hotmail\.com|yahoo\.com|icloud\.com)\z", RegexOptions.IgnoreCase);
        }
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (txtTen.Text == "" || txtSDT.Text == "" || txtEmail.Text == ""
                || txtDC.Text == "" || rbtnNam.Checked == false && rbtnNu.Checked == false)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            //Kiểm tra SDT
            if (!KiemTraSDT(txtSDT.Text.Trim()))
            {
                MessageBox.Show("Số điện thoại không hợp lệ");
                txtSDT.Focus();
                return;
            }
            //Kiểm tra Email
            if (!kiemTraEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Email không hợp lệ");
                txtEmail.Focus();
                return;
            }
            using (SqlConnection conn = connect.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        //Kiểm tra số điện thoại đã tồn tại chưa
                        string sql_Check = @"SELECT COUNT(*) FROM DocGia WHERE SDT = @SDT";
                        using (SqlCommand cmdCheck = new SqlCommand(sql_Check, conn, tran))
                        {
                            cmdCheck.Parameters.Add("@SDT", SqlDbType.VarChar, 50).Value = txtSDT.Text.Trim();
                            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Số điện thoại đã tồn tại!");
                                return;
                            }
                        }
                        //Info
                        string sql_Info = @"INSERT INTO DocGia (HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email)
                                        VALUES
                                        (@HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email);";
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
                            if(cmd.ExecuteNonQuery() > 0)
                            {
                                tran.Commit();
                                MessageBox.Show("Đăng ký thành công Độc giả " + txtTen.Text);
                            }    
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

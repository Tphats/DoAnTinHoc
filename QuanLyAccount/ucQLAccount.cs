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
    public partial class ucQLAccount : UserControl
    {
        DBConnection Connect = new DBConnection();
        public ucQLAccount()
        {
            InitializeComponent();
        }

        private void hienthidanhsach()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT * FROM TaiKhoan tk";
                    SqlDataAdapter Adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    Adapter.Fill(dt);
                    dgvDsUser.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void ucQLAccount_Load(object sender, EventArgs e)
        {
            hienthidanhsach();
        }
        private void ClearData()
        {
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            rBtnThuThu.Checked = false;
            rBtnAdmin.Checked = false;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn = Connect.GetConnection())
            {
                if (string.IsNullOrWhiteSpace(txtMaUser.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                    return;
                }

                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int maTK = Convert.ToInt32(txtMaUser.Text);
                        //Không được xóa Admin
                        string sql_KiemTraAdmin = @"
                        SELECT VaiTro
                        FROM TaiKhoan
                        WHERE MaTK = @MaTK";
                        using (SqlCommand cmd = new SqlCommand(sql_KiemTraAdmin, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;

                            object result = cmd.ExecuteScalar();

                            if (result != DBNull.Value && result != null && result.ToString() == "Admin")
                            {
                                throw new Exception("Không thể xóa tài khoản admin!");
                            }
                        }
                        // Xóa tài khoản
                        string sql_XoaTK = "DELETE FROM TaiKhoan WHERE MaTK = @MaTK";

                        using (SqlCommand cmd = new SqlCommand(sql_XoaTK, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;
                            cmd.ExecuteNonQuery();
                        }
                        //
                        tran.Commit();
                        ClearData();
                        hienthidanhsach();
                        MessageBox.Show("Xóa thành công");
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void dgvDsUser_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDsUser.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = dgvDsUser.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;
            txtMaUser.Text = dgvDsUser.Rows[e.RowIndex].Cells["MaTK"].Value?.ToString() ?? "";
            txtTenDangNhap.Text = dgvDsUser.Rows[e.RowIndex].Cells["TenDangNhap"].Value?.ToString() ?? "";
            txtMatKhau.Text = dgvDsUser.Rows[e.RowIndex].Cells["MatKhau"].Value?.ToString() ?? "";
            if (dgvDsUser.Rows[e.RowIndex].Cells["VaiTro"].Value?.ToString() == "Librarian")
                rBtnThuThu.Checked = true;
            else
                rBtnAdmin.Checked = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    //Không được xóa Admin
                    string vaiTro = "";
                    string sql_KiemTraAdmin = @"
                        SELECT VaiTro
                        FROM TaiKhoan
                        WHERE MaTK = @MaTK";
                    using (SqlCommand cmd = new SqlCommand(sql_KiemTraAdmin, conn))
                    {
                        cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = Convert.ToInt32(txtMaUser.Text.Trim());

                        object result = cmd.ExecuteScalar();

                        if (result != DBNull.Value && result != null)
                        {
                            vaiTro = result.ToString();
                        }
                    }
                    string sql = @"UPDATE TaiKhoan
                                    SET TenDangNhap = @TenDN,
                                         MatKhau = @MK,
                                         VaiTro = @VaiTro
                                         WHERE MaTK = @MaUser";      
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaUser", SqlDbType.Int).Value = Convert.ToInt32(txtMaUser.Text.Trim());
                        cmd.Parameters.Add("@TenDN", SqlDbType.VarChar, 50).Value = txtTenDangNhap.Text.Trim();
                        cmd.Parameters.Add("@MK", SqlDbType.VarChar, 100).Value = txtMatKhau.Text.Trim();
                        cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                       
                        
                        //Kiểm tra số dòng thực hiện thành công
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            hienthidanhsach();
                            MessageBox.Show("Sửa thành công");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string TenDangNhap = txtTimKiem.Text.Trim();
                    string sql = @"select * from TaiKhoan where TenDangNhap like @TenDN";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {


                        cmd.Parameters.AddWithValue("@TenDN", "%" + TenDangNhap + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Tên đăng nhập không tồn tại");
                            dgvDsUser.DataSource = null;
                            return;
                        }
                        dgvDsUser.DataSource = dt;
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
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_Acc = @"INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
                                           VALUES 
                                           (@TenDangNhap, @MatKhau, @VaiTro)";
                    using (SqlCommand cmd = new SqlCommand(sql_Acc, conn))
                    {
                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = txtTenDangNhap.Text.Trim();
                        cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 100).Value = txtMatKhau.Text.Trim();
                        if (!rBtnAdmin.Checked && !rBtnThuThu.Checked)
                        {
                            MessageBox.Show("Vui lòng chọn vai trò!");
                            return;
                        }
                        if (rBtnAdmin.Checked)
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "Admin";
                        else
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "Librarian";
                        cmd.ExecuteNonQuery();
                        hienthidanhsach();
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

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
                    string sql = @"SELECT * FROM TaiKhoan tk
                                  Left JOIN DocGia dg ON tk.MaDocGia = dg.MaDocGia";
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
            txtMaUser.Text = "";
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
                        int? maDG = null;
                        //Lấy mã DG
                        string sql_LayMa = @"
                        SELECT MaDocGia
                        FROM TaiKhoan
                        WHERE MaTK = @MaTK";
                        using (SqlCommand cmd = new SqlCommand(sql_LayMa, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;

                            object resultMa = cmd.ExecuteScalar();

                            if (resultMa != DBNull.Value && resultMa != null)
                            {
                                maDG = Convert.ToInt32(resultMa);
                            }
                        }
                        //Kiểm tra xem độc giả có lịch sử mượn sách hay không
                        string sql_KiemTra = @"
                                                SELECT COUNT(*)
                                                FROM PhieuMuon
                                                WHERE MaDocGia = @MaDocGia";

                        using (SqlCommand cmd = new SqlCommand(sql_KiemTra, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = maDG.Value;

                            int soPhieuMuon = Convert.ToInt32(cmd.ExecuteScalar());

                            if (soPhieuMuon > 0)
                            {
                                throw new Exception(
                                    "Độc giả đã có lịch sử mượn sách, không thể xóa!");
                            }
                        }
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
                        //Xóa info
                        string sql_XoaDG = @"
                            DELETE FROM DocGia
                            WHERE MaDocGia = @MaDocGia";

                        using (SqlCommand cmd = new SqlCommand(sql_XoaDG, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = maDG.Value;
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
                        if (rBtnAdmin.Checked)
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "Admin";
                        else
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = "Librarian";
                        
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
                    string sql = "select * from TaiKhoan where MaTK = @MaUser";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int maTK;

                        if (!int.TryParse(txtTimKiem.Text.Trim(), out maTK))
                        {
                            MessageBox.Show("Mã tài khoản phải là số nguyên!");
                            return;
                        }

                        cmd.Parameters.Add("@MaUser", SqlDbType.Int).Value = maTK;
                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                            txtMaUser.Text = reader["MaTK"].ToString();
                            txtTenDangNhap.Text = reader["TenDangNhap"].ToString();
                            txtMatKhau.Text = reader["MatKhau"].ToString();
                            if (reader["VaiTro"].ToString() == "Librarian")
                                rBtnThuThu.Checked = true;
                            else
                                rBtnAdmin.Checked = true;

                            }    
                            else
                                MessageBox.Show("Không tìm thấy tài khoản!");
                        }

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
                    string sql_Acc = @"INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, MaDocGia)
                                           VALUES 
                                           (@TenDangNhap, @MatKhau, @VaiTro, @MaDocGia)";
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
                        cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = DBNull.Value;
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

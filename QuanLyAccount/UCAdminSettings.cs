using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class UCAdminSettings : UserControl
    {
        DBConnection Connect = new DBConnection();
        public FrmAdmin frmCha;
        public UCAdminSettings()
        {
            InitializeComponent();
        }
        private void LoadSetting()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"SELECT TenThuVien, Email, Hotline, DiaChi,
                                  SoSachToiDa, SoNgayMuon, TienPhatMoiNgay
                           FROM CaiDat
                           WHERE MaCaiDat = 1";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtTenThuVien.Text = reader["TenThuVien"].ToString();
                            txtEmail.Text = reader["Email"].ToString();
                            txtSDT.Text = reader["Hotline"].ToString();
                            txtDiaChi.Text = reader["DiaChi"].ToString();

                            numSoSachToiDa.Value = Convert.ToDecimal(reader["SoSachToiDa"]);
                            numSoNgayMuon.Value = Convert.ToDecimal(reader["SoNgayMuon"]);
                            numTienPhat.Value = Convert.ToDecimal(reader["TienPhatMoiNgay"]);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu cài đặt!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải cài đặt: " + ex.Message);
                }
            }
        }
        private void upDateDL()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql_update = @"update CaiDat 
                                        set
                                        TenThuVien = @TenTV,
                                        Email = @Email,
                                        Hotline = @Hotline, 
                                        DiaChi = @DiaChi, 
                                        SoSachToiDa = @SachToiDa, 
                                        SoNgayMuon = @SoNgayMuon, 
                                        TienPhatMoiNgay = @TienPhat, 
                                        SoLanGiaHan = @LanGiaHan 

                                        where MaCaiDat = 1";
                    using (SqlCommand cmd = new SqlCommand(sql_update, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenTV", txtTenThuVien.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@Hotline", txtSDT.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@SachToiDa", numSoSachToiDa.Value);
                        cmd.Parameters.AddWithValue("@SoNgayMuon", numSoNgayMuon.Value);
                        cmd.Parameters.AddWithValue("@TienPhat", numTienPhat.Value);
                        cmd.Parameters.AddWithValue("@LanGiaHan", 0);
                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                            MessageBox.Show("Lưu cài đặt thành công!");
                        else
                            MessageBox.Show("Không tìm thấy dữ liệu cài đặt!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void bntGiaTriBanDau_Click(object sender, EventArgs e)
        {
            numSoSachToiDa.Value = 5;
            numSoNgayMuon.Value = 120;
            numTienPhat.Value = 2000;
            txtTenThuVien.Text = "Thư viện STU";
            txtEmail.Text = "admin@gmail.com";
            txtSDT.Text = "09090000";
            txtDiaChi.Text = "TP. Hồ Chí Minh";
            upDateDL();
            FrmAdmin frm =
    this.FindForm() as FrmAdmin;

            if (frm != null)
            {
                frm.LoadSetting();
            }
        }

        private void bntLuu_Click(object sender, EventArgs e)
        {
            upDateDL();
            frmCha.LoadSetting();
        }

        private void UCAdminSettings_Load(object sender, EventArgs e)
        {
            LoadSetting();
        }
    }
}

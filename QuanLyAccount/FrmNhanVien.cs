using QuanLyThuVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmNhanVien : Form
    {
        DBConnection Connect = new DBConnection();
        public FrmNhanVien()
        {
            InitializeComponent();
            hienThiTrangChu();
            LoadSetting();
        }
        public void LoadSetting()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"SELECT TenThuVien, Email, Hotline, DiaChi
                           FROM CaiDat
                           WHERE MaCaiDat = 1";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTenTV.Text = reader["TenThuVien"].ToString();
                            lblEmail.Text = reader["Email"].ToString();
                            lblHotline.Text = reader["Hotline"].ToString();
                            lblDiaChi.Text = reader["DiaChi"].ToString();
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
        public void HienthiUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            pnl_Content.Controls.Clear();
            pnl_Content.Controls.Add(uc);
        }
        private void DoiTrangThaiButton(Button btn)
        {
            foreach (Control ctrl in Pnl_Sidebar.Controls)
            {
                ctrl.Font = new Font(ctrl.Font, FontStyle.Regular);
                ctrl.BackColor = Color.White;
                ctrl.ForeColor = Color.Black;
            }
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.BackColor = Color.LightBlue;
            btn.ForeColor = Color.Blue;
        }
        private void btnCreatUser_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnCreatUser);
            HienthiUserControl(new ucDangkyTK());
        }
        private void btnQLDocGia_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQLDocGia);
            HienthiUserControl(new ucQLUser());
        }

        private void btnQLSach_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQLSach);
            HienthiUserControl(new ucQLSach_Chung());
        }

        private void btnQLPhieuMuon_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQLPhieuMuon);
            HienthiUserControl(new ucQLPhieu_Chung());
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnLapPhieu);
            HienthiUserControl(new ucLapPhieu_Chung());
        }
        private void btnQuaHan_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQuaHan);
            HienthiUserControl(new ucDSQuaHan());
        }

        

        private void btn_TaiKhoan_Click(object sender, EventArgs e)
        {
            cmsTaiKhoan.Show(btn_TaiKhoan, new Point(0, btn_TaiKhoan.Height));
        }

        private void itemInfo_Click(object sender, EventArgs e)
        {
            
        }

        private void itemDoiMK_Click(object sender, EventArgs e)
        {
            HienthiUserControl(new ucDoiMatKhau());
        }

        private void itemDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                                                "Bạn có chắc chắn muốn đăng xuất?",
                                                "Xác nhận",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question
                                               );

            if (kq == DialogResult.Yes)
            {
                this.Close();
                FrmDangNhap frm = new FrmDangNhap();
                frm.Show();
            }
        }

        private void Pnl_Sidebar_Paint(object sender, PaintEventArgs e)
        {

        }
        private void hienThiTrangChu()
        {
            DoiTrangThaiButton(btnTrangChu);
            HienthiUserControl(new ucTrangchu());
        }
        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            hienThiTrangChu();
        }

        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn thoát chương trình ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void itemDangXuat_Click_1(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                this.Close();
                FrmDangNhap frm = new FrmDangNhap();
                frm.Show();
            }
        }

        private void itemDoiMK_Click_1(object sender, EventArgs e)
        {
            HienthiUserControl(new ucDoiMatKhau());
        }
    }
}

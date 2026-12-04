using QuanLyAccount;
using QuanLyThuVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }
        public void HienthiUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            pnl_Content.Controls.Clear();
            pnl_Content.Controls.Add(uc);
        }
        public void DoiTrangThaiButton(Button btn)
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
        private void btnQLAccount_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQLAccount);
            HienthiUserControl(new ucQLAccount());
        }

        private void btnDSDocGia_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnDSDocGia);
            HienthiUserControl(new ucQLUser());
        }

        private void btnqlsach_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btn_qlsach);
            HienthiUserControl(new ucQLSach_Chung());
        }
        

        private void btnDSPhieuMuon_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnDSPhieuMuon);
            HienthiUserControl(new ucQLPhieu_Chung());
        }

        private void btnDSQuaHan_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnDSQuaHan);
            HienthiUserControl(new ucDSQuaHan());
        }

        private void btn_TaiKhoan_Click(object sender, EventArgs e)
        {
            cmsTaiKhoan.Show(btn_TaiKhoan, new Point(0, btn_TaiKhoan.Height));

        }

        private void itemDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                this.Close();
                FrmDangNhap frm = new FrmDangNhap();
                frm.Show();
            }
        }

        private void itemDoiMK_Click(object sender, EventArgs e)
        {
            HienthiUserControl(new ucDoiMatKhau());
        }

        private void btnQLThuthu_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnQLThuthu);
            HienthiUserControl(new ucQLThuThu());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(button1);
            HienthiUserControl(new ucDangkyTK());
        }

        private void itemInfo_Click(object sender, EventArgs e)
        {
            HienthiUserControl(new ucThongTinCaNhan());
        }
    }
}

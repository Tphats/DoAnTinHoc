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
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
        }
        public void HienthiUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(uc);
        }
        private void DoiTrangThaiButton(Button btn)
        {
            foreach (Control ctrl in panelSideBar.Controls)
            {
                ctrl.Font = new Font(ctrl.Font, FontStyle.Regular);
                ctrl.BackColor = Color.White;
                ctrl.ForeColor = Color.Black;
            }
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.BackColor = Color.LightBlue;
            btn.ForeColor = Color.Blue;
        }
        private void btnDanhSachSach_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnDanhSachSach);
            HienthiUserControl(new ucDanhSachSach());

        }

        private void btnDanhSachMuon_Click(object sender, EventArgs e)
        {

            DoiTrangThaiButton(btnDanhSachMuon);
            HienthiUserControl(new ucDanhSachMuon());
        }

        private void btnLichSuMuonTra_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnLichSuMuonTra);
            HienthiUserControl(new ucLichSuMuonTra());
        }

        private void btnThongTinCaNhan_Click(object sender, EventArgs e)
        {
            DoiTrangThaiButton(btnThongTinCaNhan);
            cmsTaiKhoan.Show(btnThongTinCaNhan, new Point(0, btnThongTinCaNhan.Height));

        }

        private void itemInfo_Click(object sender, EventArgs e)
        {
            HienthiUserControl(new ucThongTinCaNhan());
        }

        private void itemDangXuat_Click(object sender, EventArgs e)
        {
            TaiKhoanDangNhap.DangXuat();
            this.Close();
            FrmDangNhap frmDangNhap = new FrmDangNhap();
            frmDangNhap.Show();
        }

        private void itemDoiMK_Click(object sender, EventArgs e)
        {
            HienthiUserControl(new ucDoiMatKhau());
        }

        private void cmsTaiKhoan_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            foreach (Control ctrl in panelSideBar.Controls)
            {
                ctrl.Font = new Font(ctrl.Font, FontStyle.Regular);
                ctrl.BackColor = Color.White;
                ctrl.ForeColor = Color.Black;
            }
        }
    }
}

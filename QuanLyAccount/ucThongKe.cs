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
    public partial class ucThongKeMoi : UserControl
    {
        public ucThongKeMoi()
        {
            InitializeComponent();
            AnTatCaBang();
        }
        private void AnTatCaBang()
        {
            panelQuaHan.Visible = false;
            panelLuotMuon.Visible = false;
            panelTheLoai.Visible = false;
        }
        private void HienBang(Panel bang)
        {
            AnTatCaBang();
            bang.Visible = true;
            bang.BringToFront();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            bool dangMo = panelQuaHan.Visible || panelLuotMuon.Visible || panelTheLoai.Visible;
            if (keyData == Keys.Escape && dangMo)
            {
                AnTatCaBang();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void btnQuaHan_Click(object sender, EventArgs e)
        {
            HienBang(panelQuaHan);
        }

        private void btnBieuDoCot_Click(object sender, EventArgs e)
        {
            HienBang(panelLuotMuon);
        }

        private void btnTheLoai_Click(object sender, EventArgs e)
        {
            HienBang(panelTheLoai);
        }



        private void btnLamMoi_Click(object sender, EventArgs e)
        {

        }

        private void cboThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

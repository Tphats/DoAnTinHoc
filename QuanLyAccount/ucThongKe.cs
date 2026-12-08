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
    public partial class ucThongKe : UserControl
    {
        public ucThongKe()
        {
            InitializeComponent();
        }

        private void btnBieuDoCot_Click(object sender, EventArgs e)
        {
            panelBieuDoCot.Visible = true;
            panelBieuDoCot.BringToFront();
        }

        private void btnTheLoai_Click(object sender, EventArgs e)
        {
            panelThang.Visible = true;
            panelThang.BringToFront();
        }

        private void ucThongKe_Load(object sender, EventArgs e)
        {
            panelBieuDoCot.Visible = false;
            panelThang.Visible = false;
            panelQuaHan.Visible = false;
        }

        private void btnQuaHan_Click(object sender, EventArgs e)
        {
            panelQuaHan.Visible = true;
            panelQuaHan.BringToFront();
        }

        private void btnDongMuon_Click(object sender, EventArgs e)
        {
            panelBieuDoCot.Visible = false;
        }

        private void btnDongQuaHan_Click(object sender, EventArgs e)
        {
            panelQuaHan.Visible = false;
        }

        private void btnDongTheLoai_Click(object sender, EventArgs e)
        {
            panelThang.Visible = false;
        }
    }
}

        

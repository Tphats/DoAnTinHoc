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
    public partial class FrmChiTietDocGia : Form
    {
        int maDG;
        public FrmChiTietDocGia(string maDocGia)
        {
            InitializeComponent();
            maDG = Convert.ToInt32(maDocGia);
            txtMaUser.Text = maDocGia;
            txtTenUser.Text = XuLyDuLieu.LayTenTheoMa("DocGia", "MaDocGia", "HoTen", maDG);
            txtSDT.Text = XuLyDuLieu.LaySDTTheoMaDG(maDG);
            txtEmail.Text = XuLyDuLieu.LayEmailTheoMaDG(maDG);
        }

    }
}

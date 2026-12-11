using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class UCAdminSettings : UserControl
    {
        public UCAdminSettings()
        {
            InitializeComponent();
        }
        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            numSoSachToiDa.Value = 5;
            numSoNgayMuon.Value = 14;
            numTienPhat.Value = 5000;
        }
    }
}

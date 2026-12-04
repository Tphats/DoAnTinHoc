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

namespace QuanLyAccount
{
    public partial class ucQLThuThu : UserControl
    {
        public ucQLThuThu()
        {
            InitializeComponent();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            FrmAdmin frmAdmin = (FrmAdmin)this.FindForm();
            frmAdmin.HienthiUserControl(new ucDangkyTK());
        }
    }
}

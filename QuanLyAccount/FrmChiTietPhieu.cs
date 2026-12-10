using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmChiTietPhieu : Form
    {
        private string maPh, maDG, TenDG ;
        private string loaiPh;
        DBConnection Connect = new DBConnection();
        private void FrmChiTietPhieu_Load(object sender, EventArgs e)
        {
            if (loaiPh == "PM")
            {
                using(SqlConnection conn = Connect.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string sql = @"select PM.MaPM, NgayMuon, HanTra, TrangThai, TenSach, CTPM.SoLuong from PhieuMuon PM
                                        join ChiTietPhieuMuon CTPM on PM.MaPM=CTPM.MaPM
                                        join Sach S on S.MaSach = CTPM.MaSach
                                        where PM.MaDocGia = @MaDG and PM.MaPM = @MaPM";
                        using(SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@MaDG", SqlDbType.Int).Value = maDG;
                            cmd.Parameters.Add("@MaPM", SqlDbType.Int).Value = maPh;
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvChiTietP.DataSource = dt;
                        }


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }    
            }
            else
            {
                using (SqlConnection conn = Connect.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string sql = @"select * from PhieuTra PT
                                        where PT.MaPM = @MaPM and PT.MaPT = @MaPT";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@MaPM", SqlDbType.Int).Value = maDG;
                            cmd.Parameters.Add("@MaPT", SqlDbType.Int).Value = maPh;
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvChiTietP.DataSource = dt;
                        }


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        public FrmChiTietPhieu(string MaPhieu,string MaDocGia, string LoaiPhieu)
        {
            InitializeComponent();
            maPh = MaPhieu;
            loaiPh = LoaiPhieu;
            maDG = MaDocGia;
            TenDG = XuLyDuLieu.LayTenTheoMa("DocGia", "MaDocGia", "HoTen",Convert.ToInt32(maDG));
            txtMaPM.Text = maPh;
            txtMaDG.Text = maDG;
            txtTenDG.Text = TenDG;
        }
    }
}

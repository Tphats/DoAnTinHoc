using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class ucLapPhieuMuon : UserControl
    {
 
        DBConnection Connect = new DBConnection();
        private DataTable dtSachMuon = new DataTable();
        public ucLapPhieuMuon()
        {
            InitializeComponent();
            LoadTenSach();
            dtSachMuon.Columns.Add("MaSach", typeof(int));
            dtSachMuon.Columns.Add("TenSach", typeof(string));
            dtSachMuon.Columns.Add("SoLuong", typeof(int));
        }
        private void hienthids()
        {
            LoadDgv();
        }

        private int getSoSachMax()
        {
            int sach = 1;
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select SoSachToiDa from CaiDat
                                    where MaCaiDat = 1 ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if(cmd.ExecuteScalar() != null || cmd.ExecuteScalar() != DBNull.Value)
                            sach = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    return sach;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return sach;
                }
            }
        }
        private void btnThemSach_Click(object sender, EventArgs e)
        {
            if (cboTenDG.Text == "")
                return;
            using (SqlConnection conn = Connect.GetConnection())
            {
                
                try
                {
                    conn.Open();
                    
                    if (txtSoCuon.Text == "")
                        throw new Exception("Hãy nhập số sách cần mượn");
                    int maSach = Convert.ToInt32(txtMaSach.Text);
                    string tenSach = cboTenSach.Text;
                    int slMuon = Convert.ToInt32(txtSoCuon.Text);
                    int slCon;
                    int slMax = getSoSachMax();
                    //Kiểm tra SL sách còn lại
                    string sql_SLCon = @"select SoLuongCon from Sach where MaSach = @MaSach";
                    using (SqlCommand cmd = new SqlCommand(sql_SLCon, conn))
                    {
                        cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSach;
                        object kq = cmd.ExecuteScalar();
                        if (kq == null || kq == DBNull.Value)
                            throw new Exception("Không tìm thấy sách!");
                        slCon = Convert.ToInt32(kq);
                    }
                    //Kiểm tra SL mượn
                    if(slCon == 0)
                        throw new Exception("Số mượn phải lớn hơn 0");
                    if (slCon < slMuon)
                        throw new Exception("Số lượng sách không đủ");
                    if (slMuon > slMax)
                        throw new Exception("Bạn chỉ mượn được tối đa " + slMax + " sách!");
                    DataRow[] rows = dtSachMuon.Select("MaSach =" + maSach); //lấy những dòng đk thỏa mã MaSach =" + maSach
                    int sLDachon = 0;
                    if(rows.Length > 0) // MaSach tồn tại
                    {
                        sLDachon = Convert.ToInt32(rows[0]["SoLuong"]);
                    }
                    if (slCon < slMuon + sLDachon)
                        throw new Exception("Sách không còn đủ để mượn!");
                    if(rows.Length > 0) //MaSach tồn tại cộng thêm sách
                    {
                        rows[0]["SoLuong"] = slMuon + sLDachon;
                    }    
                    else // thêm dòng Mã Sách mới
                    {
                        dtSachMuon.Rows.Add(maSach, tenSach, slMuon);
                    }    
                    MessageBox.Show("Thêm sách vào phiếu mượn thành công!");
                    //Hiện chức năng thêm phiếu
                    btnLapPM.Enabled = true;
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnLapPM_Click(object sender, EventArgs e)
        {
            if (cboTenDG.Text == "")
                return;
            if (dtHanTra.Value.Date <= dtNgayMuon.Value.Date)
            {
                MessageBox.Show("Hạn trả phải lớn hơn ngày mượn!");
                dtHanTra.Focus();
                return;
            }
            using (SqlConnection conn = Connect.GetConnection())
            {
                //Kiểm tra dữ liệu
                if (dtSachMuon.Rows.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm sách trước khi lập phiếu!");
                    return;
                }
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction(); //Kiểm tra giao dịch thành công hết hoặc hủy tất cả
                try
                {
                    int maPM;
                    string sql = @"INSERT INTO PhieuMuon (MaDocGia, NgayMuon, HanTra, TrangThai)
                                    VALUES (@MaDocGia, @NgayMuon, @HanTra, @TrangThai);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";//ép kiểu MãPM thành int
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = Convert.ToInt32(cboTenDG.SelectedValue);
                        cmd.Parameters.Add("@NgayMuon", SqlDbType.Date).Value = dtNgayMuon.Value;
                        cmd.Parameters.Add("@HanTra", SqlDbType.Date).Value = dtHanTra.Value;
                        cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = "Đang Mượn";
                        maPM = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    foreach (DataRow row in dtSachMuon.Rows)
                    {
                        int maSach = Convert.ToInt32(row["MaSach"]);
                        int SoLuong = Convert.ToInt32(row["SoLuong"]);
                        string sqlSach = @"
                                            UPDATE Sach
                                            SET SoLuongCon = SoLuongCon - @SoLuong
                                            WHERE MaSach = @MaSach
                                            AND SoLuongCon >= @SoLuong";
                        using (SqlCommand cmd = new SqlCommand(sqlSach, conn, tran)) 
                        {
                            cmd.Parameters.AddWithValue("@MaSach", maSach);
                            cmd.Parameters.AddWithValue("@SoLuong", SoLuong);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception(
                                    "Sách mã " + maSach +
                                    " không đủ số lượng hoặc không tồn tại!"
                                );
                        }
                        //Thêm chi tiết phiếu mượn
                        string sqlCT = @"
                                            INSERT INTO ChiTietPhieuMuon
                                            (MaPM, MaSach, SoLuong)
                                            VALUES
                                            (@MaPM, @MaSach, @SoLuong);";

                        using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPM", SqlDbType.Int).Value = maPM;
                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSach;
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = SoLuong;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    tran.Commit();
                    MessageBox.Show("Lập phiếu mượn thành công!\nMã phiếu: " + maPM);
                    dtSachMuon.Clear();
                    hienthids();
                    maPM = 0;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                        tran.Rollback();
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                //Hiện chức năng thêm sách
                btnLapPM.Enabled = false;
                btnThemSach.Enabled = true;
            }
        }

        
        private void LoadMaDG()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"SELECT MaDocGia, HoTen FROM DocGia";
                   
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboTenDG.DataSource = dt;
                        cboTenDG.DisplayMember = "HoTen";
                        cboTenDG.ValueMember = "MaDocGia";
                        cboTenDG.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private int getNgayMuonMax()
        {
            int ngaymuon = 1;
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select SoNgayMuon from CaiDat
                                    where MaCaiDat = 1 ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (cmd.ExecuteScalar() != null || cmd.ExecuteScalar() != DBNull.Value)
                            ngaymuon = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    return ngaymuon;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return ngaymuon;
                }
            }
        }
        private void FrmLapPhieuMuon_Load(object sender, EventArgs e)
        {
            dtHanTra.Value = dtNgayMuon.Value.AddDays(getNgayMuonMax());
            btnLapPM.Enabled = false;
            btnThemSach.Enabled = true;
            LoadMaDG();
            LoadDgv();
        }

        private void cboMaDG_SelectionChangeCommitted(object sender, EventArgs e) //Sau khi chọn mãDG thì sẽ hiện tênDG
        {
            btnLapPM.Enabled = false;
            btnThemSach.Enabled = true;
        }

        private void dgvDSSach_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataGridViewRow row = dgvDSSach.Rows[e.RowIndex];
            txtMaSach.Text = row.Cells["MaSach"].Value?.ToString();
            txtSLSachCon.Text = row.Cells["SoLuongCon"].Value?.ToString();
            cboTenSach.Text = row.Cells["TenSach"].Value?.ToString();
        }
        private void LoadTenSach()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT MaSach, TenSach FROM Sach";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboTenSach.DataSource = dt;
                        cboTenSach.DisplayMember = "TenSach";
                        cboTenSach.ValueMember = "MaSach";
                        cboTenSach.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadTenSach_Loc()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT MaSach, TenSach FROM Sach";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboLoc.DataSource = dt;
                        cboLoc.DisplayMember = "TenSach";
                        cboLoc.ValueMember = "MaSach";
                        cboLoc.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadTheLoai()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT MaTheLoai, TenTheLoai FROM TheLoai";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboLoc.DataSource = dt;
                        cboLoc.DisplayMember = "TenTheLoai";
                        cboLoc.ValueMember = "MaTheLoai";
                        cboLoc.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadNXB()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT MaNXB, TenNXB FROM NhaXuatBan";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboLoc.DataSource = dt;
                        cboLoc.DisplayMember = "TenNXB";
                        cboLoc.ValueMember = "MaNXB";
                        cboLoc.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadTG()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT MaTacGia, TenTacGia FROM TacGia";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboLoc.DataSource = dt;
                        cboLoc.DisplayMember = "TenTacGia";
                        cboLoc.ValueMember = "MaTacGia";
                        cboLoc.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void LoadDgv_Loc(int ma, string LoaiLoc)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql;
                    if (LoaiLoc == "Tên sách")//Tên sách
                    {
                         sql = @"SELECT MaSach, TenSach, SoLuongCon
                                   FROM Sach
                                   where Sach.MaSach = @ma";
                    }
                    else if (LoaiLoc == "Tác giả")//Tác giả
                    {
                        sql = @"SELECT MaSach, TenSach, SoLuongCon, TG.TenTacGia
                                   FROM Sach
                                   join TacGia TG on Sach.MaTacGia = TG.MaTacGia
                                   where Sach.MaTacGia = @ma";
                    }
                    else if (LoaiLoc == "Thể loại") //Thể loại
                    {
                        sql = @"SELECT MaSach, TenSach, SoLuongCon, TL.TenTheLoai
                                   FROM Sach
                                   join TheLoai TL on Sach.MaTheLoai = TL.MaTheLoai
                                   where Sach.MaTheLoai = @ma";
                    }
                    else //Nhà xuất bản
                    {
                        sql = @"SELECT MaSach, TenSach, SoLuongCon, NXB.TenNXB
                                   FROM Sach
                                   join NhaXuatBan NXB on Sach.MaNXB = NXB.MaNXB
                                   where Sach.MaNXB = @ma";
                    }
                    using(SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvDSSach.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void LoadDgv()
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"
                                    SELECT
                                        S.MaSach,
                                        S.TenSach,
                                        S.SoLuongCon,
                                        TG.TenTacGia,
                                        NXB.TenNXB,
                                        TL.TenTheLoai
                                    FROM Sach S
                                    LEFT JOIN TacGia TG ON S.MaTacGia = TG.MaTacGia
                                    LEFT JOIN NhaXuatBan NXB ON S.MaNXB = NXB.MaNXB
                                    LEFT JOIN TheLoai TL ON S.MaTheLoai = TL.MaTheLoai";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvDSSach.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dtNgayMuon_ValueChanged(object sender, EventArgs e)
        {
            dtHanTra.Value = dtNgayMuon.Value.AddDays(getNgayMuonMax());
        }

        private void cboLoaiLoc_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (cboLoaiLoc.SelectedIndex == -1 || cboLoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại lọc và giá trị cần lọc!");
                return;
            }
            LoadDgv_Loc(Convert.ToInt32(cboLoc.SelectedValue), cboLoaiLoc.Text);
        }

        private void btnXemAll_Click(object sender, EventArgs e)
        {
            LoadDgv();
        }

        private void cboLoaiLoc_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cboLoaiLoc.Text == "")
            {
                lblLoc.Text = "";
                cboLoc.DataSource = null;
            }
            if (cboLoaiLoc.Text == "Tên sách")
            {
                lblLoc.Text = "Tên sách:";
                LoadTenSach_Loc();
            }
            else if (cboLoaiLoc.Text == "Tác giả")
            {
                lblLoc.Text = "Tên tác giả:";
                LoadTG();
            }
            else if (cboLoaiLoc.Text == "Thể loại")
            {
                lblLoc.Text = "Tên thể loại:";
                LoadTheLoai();
            }
            else if (cboLoaiLoc.Text == "Nhà xuất bản")
            {
                lblLoc.Text = "Tên nhà xuất bản:";
                LoadNXB();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();

                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"
            SELECT
                s.MaSach,
                s.TenSach,
                tg.TenTacGia,
                nxb.TenNXB,
                tl.TenTheLoai,
                s.SoLuong,s.SoLuongCon,
                s.NamXuatBan
            FROM Sach s
            INNER JOIN TacGia tg
                ON s.MaTacGia = tg.MaTacGia
            INNER JOIN NhaXuatBan nxb
                ON s.MaNXB = nxb.MaNXB
            INNER JOIN TheLoai tl
                ON s.MaTheLoai = tl.MaTheLoai
            WHERE
                s.TenSach LIKE @TuKhoa
                OR tg.TenTacGia LIKE @TuKhoa
                OR nxb.TenNXB LIKE @TuKhoa
                OR tl.TenTheLoai LIKE @TuKhoa";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@TuKhoa",
                        "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvDSSach.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_DG_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Connect.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"select HoTen, MaDocGia from DocGia
                                    where HoTen like @maDG";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maDG", "%" + cboTenDG.Text.Trim() + "%");
                        SqlDataAdapter ap = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        ap.Fill(dt);
                        cboTenDG.DataSource = dt;
                        cboTenDG.DisplayMember = "HoTen";
                        cboTenDG.ValueMember = "MaDocGia";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}

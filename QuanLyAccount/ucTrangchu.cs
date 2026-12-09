using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class ucTrangchu : UserControl
    {
        private readonly DBConnection _db = new DBConnection();

        public ucTrangchu()
        {
            InitializeComponent();
            if (IsDesignMode())
            {
                RenderChart(GetSampleTheLoaiData());
                ApplySampleDanhMuc();
            }
        }

        private bool IsDesignMode()
        {
            if (DesignMode) return true;
            return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        }

        private void ucTrangchu_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                // Đồng bộ trạng thái quá hạn theo cùng quy tắc của hệ thống
                XuLyDuLieu.CapNhatTrangThaiQuaHan();

                LoadThongKe();
                LoadSachTheoTheLoai();
                LoadDanhMucHeThong();
                lblNgayCapNhat.Text = "Cập nhật: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu trang chủ.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThongKe()
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();

                // Tổng số cuốn sách (tổng bản sách trong thư viện)
                lblTongSach.Text = ExecuteScalarString(conn,
                    "SELECT ISNULL(SUM(SoLuong), 0) FROM Sach");

                // Số độc giả
                lblSoDocGia.Text = ExecuteScalarString(conn,
                    "SELECT COUNT(*) FROM DocGia");

                // Còn trong kho
                lblConTrongKho.Text = ExecuteScalarString(conn,
                    "SELECT ISNULL(SUM(SoLuongCon), 0) FROM Sach");

                // Phiếu quá hạn: phiếu mượn đã quá hạn và chưa trả
                string sqlQuaHan = @"
                    SELECT COUNT(DISTINCT pm.MaPM)
                    FROM PhieuMuon pm
                    LEFT JOIN PhieuTra pt ON pm.MaPM = pt.MaPM
                    WHERE pm.HanTra < CAST(GETDATE() AS DATE)
                      AND pt.MaPT IS NULL";
                lblPhieuQuaHan.Text = ExecuteScalarString(conn, sqlQuaHan);
            }
        }

        private void LoadSachTheoTheLoai()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                // Gộp theo tên thể loại để tránh trùng nếu DB có bản ghi thể loại bị lặp
                string sql = @"
                    SELECT LTRIM(RTRIM(tl.TenTheLoai)) AS TenTheLoai, ISNULL(SUM(s.SoLuong), 0) AS TongSoCuon
                    FROM TheLoai tl
                    LEFT JOIN Sach s ON s.MaTheLoai = tl.MaTheLoai
                    GROUP BY LTRIM(RTRIM(tl.TenTheLoai))
                    ORDER BY TenTheLoai";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }

            RenderChart(dt);
        }

        private void RenderChart(DataTable dt)
        {
            pnlChartBars.SuspendLayout();
            pnlChartBars.Controls.Clear();
            pnlChartBars.RowStyles.Clear();
            pnlChartBars.RowCount = Math.Max(dt.Rows.Count, 1);

            // Điều chỉnh chiều cao chart theo số thể loại thực tế
            int rowH = 42;
            int chartHeight = Math.Max(160, dt.Rows.Count * rowH + 90);
            pnlChart.Height = chartHeight;
            pnlDanhMuc.Top = pnlChart.Bottom + 15;

            int max = 1;
            foreach (DataRow row in dt.Rows)
            {
                int val = Convert.ToInt32(row["TongSoCuon"]);
                if (val > max) max = val;
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                string ten = row["TenTheLoai"].ToString();
                int val = Convert.ToInt32(row["TongSoCuon"]);

                pnlChartBars.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

                Label lblName = new Label();
                lblName.Text = ten;
                lblName.Dock = DockStyle.Fill;
                lblName.TextAlign = ContentAlignment.MiddleLeft;
                lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                lblName.ForeColor = Color.FromArgb(55, 65, 81);
                lblName.Padding = new Padding(0, 0, 8, 0);
                lblName.AutoEllipsis = true;
                lblName.Margin = new Padding(0);

                Panel barTrack = new Panel();
                barTrack.Dock = DockStyle.Fill;
                barTrack.BackColor = Color.FromArgb(229, 231, 235);
                barTrack.Margin = new Padding(0, 10, 0, 10);
                barTrack.Padding = new Padding(0);

                Panel barFill = new Panel();
                barFill.BackColor = Color.FromArgb(37, 99, 168);
                barFill.Dock = DockStyle.Left;
                barFill.Width = 0;
                barTrack.Tag = new BarInfo { Value = val, Max = max, Fill = barFill };
                barTrack.Controls.Add(barFill);
                barTrack.Resize += BarTrack_Resize;

                Label lblValue = new Label();
                lblValue.Text = val.ToString("N0");
                lblValue.Dock = DockStyle.Fill;
                lblValue.TextAlign = ContentAlignment.MiddleLeft;
                lblValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblValue.ForeColor = Color.FromArgb(26, 74, 120);
                lblValue.Padding = new Padding(8, 0, 0, 0);
                lblValue.Margin = new Padding(0);

                pnlChartBars.Controls.Add(lblName, 0, i);
                pnlChartBars.Controls.Add(barTrack, 1, i);
                pnlChartBars.Controls.Add(lblValue, 2, i);
            }

            pnlChartBars.ResumeLayout();
            // Áp dụng kích thước ban đầu cho các thanh
            pnlChartBars.PerformLayout();
            foreach (Control c in pnlChartBars.Controls)
            {
                Panel track = c as Panel;
                if (track != null && track.Tag is BarInfo)
                {
                    ApplyBarWidth(track);
                }
            }
        }

        private DataTable GetSampleTheLoaiData()
        {
            // Dữ liệu mẫu chỉ để hiển thị preview trong Designer (khi chạy app sẽ lấy từ DB)
            DataTable dt = new DataTable();
            dt.Columns.Add("TenTheLoai", typeof(string));
            dt.Columns.Add("TongSoCuon", typeof(int));
            dt.Rows.Add("Công nghệ thông tin", 1000);
            dt.Rows.Add("Khoa học - Đời sống", 1000);
            dt.Rows.Add("Kinh tế - Quản trị", 1000);
            dt.Rows.Add("Kỹ năng sống", 1000);
            dt.Rows.Add("Văn học", 1000);
            return dt;
        }

        private void ApplySampleDanhMuc()
        {
            lblTongSach.Text = "5.000";
            lblSoDocGia.Text = "10";
            lblConTrongKho.Text = "5.000";
            lblPhieuQuaHan.Text = "0";
            lblTacGiaCount.Text = "20";
            lblNXBCount.Text = "10";
            lblTheLoaiCount.Text = "5";
            lblThuThuCount.Text = "5";
            lblNgayCapNhat.Text = "Cập nhật: (xem khi chạy)";
        }

        private class BarInfo
        {
            public int Value { get; set; }
            public int Max { get; set; }
            public Panel Fill { get; set; }
        }

        private void BarTrack_Resize(object sender, EventArgs e)
        {
            ApplyBarWidth(sender as Panel);
        }

        private void ApplyBarWidth(Panel track)
        {
            if (track == null) return;
            BarInfo info = track.Tag as BarInfo;
            if (info == null || info.Fill == null) return;
            int w = track.ClientSize.Width;
            int fillW = (info.Max <= 0) ? 0 : (int)Math.Round((double)info.Value / info.Max * w);
            if (fillW < 2 && info.Value > 0) fillW = 2;
            if (fillW > w) fillW = w;
            info.Fill.Width = fillW;
        }

        private void LoadDanhMucHeThong()
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();

                // Theo yêu cầu: chỉ lấy Tác giả, Nhà xuất bản, Thể loại, Thủ thư (bỏ Đầu sách)
                SetDanhMuc(lblTacGiaCount, lblTacGiaSub,
                    ExecuteScalarInt(conn, "SELECT COUNT(*) FROM TacGia"), "tác giả");
                SetDanhMuc(lblNXBCount, lblNXBSub,
                    ExecuteScalarInt(conn, "SELECT COUNT(*) FROM NhaXuatBan"), "nhà xuất bản");
                SetDanhMuc(lblTheLoaiCount, lblTheLoaiSub,
                    ExecuteScalarInt(conn, "SELECT COUNT(*) FROM TheLoai"), "thể loại");
                SetDanhMuc(lblThuThuCount, lblThuThuSub,
                    ExecuteScalarInt(conn, "SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro = N'Librarian'"), "thủ thư");
            }
        }

        private void SetDanhMuc(Label lblCount, Label lblSub, int count, string name)
        {
            lblCount.Text = count.ToString("N0");
            lblSub.Text = "Số lượng " + name + " hiện có";
        }

        private static string ExecuteScalarString(SqlConnection conn, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                object val = cmd.ExecuteScalar();
                if (val == null || val == DBNull.Value) return "0";
                decimal n;
                if (decimal.TryParse(val.ToString(), out n))
                    return n.ToString("N0");
                return val.ToString();
            }
        }

        private static int ExecuteScalarInt(SqlConnection conn, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                object val = cmd.ExecuteScalar();
                if (val == null || val == DBNull.Value) return 0;
                return Convert.ToInt32(val);
            }
        }
    }
}

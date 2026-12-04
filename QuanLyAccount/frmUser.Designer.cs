
namespace QuanLyThuVien
{
    partial class frmUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUser));
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnLichSuMuonTra = new System.Windows.Forms.Button();
            this.btnDanhSachMuon = new System.Windows.Forms.Button();
            this.btnDanhSachSach = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnThongTinCaNhan = new System.Windows.Forms.Button();
            this.cmsTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.itemInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.itemDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.itemDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.panelMain.SuspendLayout();
            this.panelSideBar.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.cmsTaiKhoan.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelSideBar);
            this.panelMain.Controls.Add(this.panelTop);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1133, 582);
            this.panelMain.TabIndex = 1;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(250, 88);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(883, 494);
            this.panelContent.TabIndex = 5;
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.White;
            this.panelSideBar.Controls.Add(this.btnLichSuMuonTra);
            this.panelSideBar.Controls.Add(this.btnDanhSachMuon);
            this.panelSideBar.Controls.Add(this.btnDanhSachSach);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 88);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(250, 494);
            this.panelSideBar.TabIndex = 4;
            // 
            // btnLichSuMuonTra
            // 
            this.btnLichSuMuonTra.BackColor = System.Drawing.Color.White;
            this.btnLichSuMuonTra.FlatAppearance.BorderSize = 0;
            this.btnLichSuMuonTra.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.btnLichSuMuonTra.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnLichSuMuonTra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichSuMuonTra.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLichSuMuonTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLichSuMuonTra.Image = ((System.Drawing.Image)(resources.GetObject("btnLichSuMuonTra.Image")));
            this.btnLichSuMuonTra.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichSuMuonTra.Location = new System.Drawing.Point(0, 136);
            this.btnLichSuMuonTra.Name = "btnLichSuMuonTra";
            this.btnLichSuMuonTra.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnLichSuMuonTra.Size = new System.Drawing.Size(250, 58);
            this.btnLichSuMuonTra.TabIndex = 3;
            this.btnLichSuMuonTra.Text = "  Lịch sử mượn trả";
            this.btnLichSuMuonTra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichSuMuonTra.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLichSuMuonTra.UseVisualStyleBackColor = false;
            this.btnLichSuMuonTra.Click += new System.EventHandler(this.btnLichSuMuonTra_Click);
            // 
            // btnDanhSachMuon
            // 
            this.btnDanhSachMuon.BackColor = System.Drawing.Color.White;
            this.btnDanhSachMuon.FlatAppearance.BorderSize = 0;
            this.btnDanhSachMuon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.btnDanhSachMuon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnDanhSachMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhSachMuon.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDanhSachMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDanhSachMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhSachMuon.Image")));
            this.btnDanhSachMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachMuon.Location = new System.Drawing.Point(0, 74);
            this.btnDanhSachMuon.Name = "btnDanhSachMuon";
            this.btnDanhSachMuon.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDanhSachMuon.Size = new System.Drawing.Size(250, 58);
            this.btnDanhSachMuon.TabIndex = 2;
            this.btnDanhSachMuon.Text = "  Sách đang mượn";
            this.btnDanhSachMuon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachMuon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDanhSachMuon.UseVisualStyleBackColor = false;
            this.btnDanhSachMuon.Click += new System.EventHandler(this.btnDanhSachMuon_Click);
            // 
            // btnDanhSachSach
            // 
            this.btnDanhSachSach.BackColor = System.Drawing.Color.White;
            this.btnDanhSachSach.FlatAppearance.BorderSize = 0;
            this.btnDanhSachSach.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.btnDanhSachSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnDanhSachSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhSachSach.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDanhSachSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDanhSachSach.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhSachSach.Image")));
            this.btnDanhSachSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachSach.Location = new System.Drawing.Point(0, 12);
            this.btnDanhSachSach.Name = "btnDanhSachSach";
            this.btnDanhSachSach.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDanhSachSach.Size = new System.Drawing.Size(250, 58);
            this.btnDanhSachSach.TabIndex = 1;
            this.btnDanhSachSach.Text = "  Danh sách sách";
            this.btnDanhSachSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDanhSachSach.UseVisualStyleBackColor = false;
            this.btnDanhSachSach.Click += new System.EventHandler(this.btnDanhSachSach_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.panelTop.Controls.Add(this.lblMoTa);
            this.panelTop.Controls.Add(this.lblTieuDe);
            this.panelTop.Controls.Add(this.picLogo);
            this.panelTop.Controls.Add(this.btnThongTinCaNhan);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1133, 88);
            this.panelTop.TabIndex = 3;
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(241)))));
            this.lblMoTa.Location = new System.Drawing.Point(273, 52);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(234, 15);
            this.lblMoTa.TabIndex = 12;
            this.lblMoTa.Text = "Tra cứu sách và quản lý thông tin mượn trả";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(270, 17);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(275, 28);
            this.lblTieuDe.TabIndex = 11;
            this.lblTieuDe.Text = "CỔNG THÔNG TIN ĐỘC GIẢ";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(0, 5);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(250, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 10;
            this.picLogo.TabStop = false;
            // 
            // btnThongTinCaNhan
            // 
            this.btnThongTinCaNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongTinCaNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(73)))), ((int)(((byte)(111)))));
            this.btnThongTinCaNhan.ContextMenuStrip = this.cmsTaiKhoan;
            this.btnThongTinCaNhan.FlatAppearance.BorderSize = 0;
            this.btnThongTinCaNhan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.btnThongTinCaNhan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnThongTinCaNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongTinCaNhan.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnThongTinCaNhan.ForeColor = System.Drawing.Color.White;
            this.btnThongTinCaNhan.Location = new System.Drawing.Point(968, 30);
            this.btnThongTinCaNhan.Name = "btnThongTinCaNhan";
            this.btnThongTinCaNhan.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.btnThongTinCaNhan.Size = new System.Drawing.Size(153, 28);
            this.btnThongTinCaNhan.TabIndex = 4;
            this.btnThongTinCaNhan.Text = "Tài khoản  ▼";
            this.btnThongTinCaNhan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThongTinCaNhan.UseVisualStyleBackColor = false;
            this.btnThongTinCaNhan.Click += new System.EventHandler(this.btnThongTinCaNhan_Click);
            // 
            // cmsTaiKhoan
            // 
            this.cmsTaiKhoan.BackColor = System.Drawing.Color.White;
            this.cmsTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsTaiKhoan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemInfo,
            this.itemDoiMK,
            this.toolStripSeparator1,
            this.itemDangXuat});
            this.cmsTaiKhoan.Name = "cmsTaiKhoan";
            this.cmsTaiKhoan.Size = new System.Drawing.Size(190, 124);
            this.cmsTaiKhoan.Closed += new System.Windows.Forms.ToolStripDropDownClosedEventHandler(this.cmsTaiKhoan_Closed);
            // 
            // itemInfo
            // 
            this.itemInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.itemInfo.Name = "itemInfo";
            this.itemInfo.Padding = new System.Windows.Forms.Padding(8);
            this.itemInfo.Size = new System.Drawing.Size(205, 38);
            this.itemInfo.Text = "Thông tin cá nhân";
            this.itemInfo.Click += new System.EventHandler(this.itemInfo_Click);
            // 
            // itemDoiMK
            // 
            this.itemDoiMK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.itemDoiMK.Name = "itemDoiMK";
            this.itemDoiMK.Padding = new System.Windows.Forms.Padding(8);
            this.itemDoiMK.Size = new System.Drawing.Size(205, 38);
            this.itemDoiMK.Text = "Đổi mật khẩu";
            this.itemDoiMK.Click += new System.EventHandler(this.itemDoiMK_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(186, 6);
            // 
            // itemDangXuat
            // 
            this.itemDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.itemDangXuat.Name = "itemDangXuat";
            this.itemDangXuat.Padding = new System.Windows.Forms.Padding(8);
            this.itemDangXuat.Size = new System.Drawing.Size(205, 38);
            this.itemDangXuat.Text = "Đăng xuất";
            this.itemDangXuat.Click += new System.EventHandler(this.itemDangXuat_Click);
            // 
            // frmUser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1133, 582);
            this.Controls.Add(this.panelMain);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao diện độc giả";
            this.panelMain.ResumeLayout(false);
            this.panelSideBar.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.cmsTaiKhoan.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.Button btnThongTinCaNhan;
        private System.Windows.Forms.Button btnLichSuMuonTra;
        private System.Windows.Forms.Button btnDanhSachMuon;
        private System.Windows.Forms.Button btnDanhSachSach;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.ContextMenuStrip cmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem itemInfo;
        private System.Windows.Forms.ToolStripMenuItem itemDoiMK;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem itemDangXuat;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
    }
}

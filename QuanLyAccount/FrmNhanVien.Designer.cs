
namespace QuanLyThuVien
{
    partial class FrmNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNhanVien));
            this.pnl_Main = new System.Windows.Forms.Panel();
            this.pnl_Content = new System.Windows.Forms.Panel();
            this.Pnl_Sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnQLAccount = new System.Windows.Forms.Button();
            this.btnCreatUser = new System.Windows.Forms.Button();
            this.btnQLDocGia = new System.Windows.Forms.Button();
            this.btnQLSach = new System.Windows.Forms.Button();
            this.btnQLPhieuMuon = new System.Windows.Forms.Button();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnQuaHan = new System.Windows.Forms.Button();
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.btn_TaiKhoan = new System.Windows.Forms.Button();
            this.cmsTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.itemInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.itemDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.itemDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_Main.SuspendLayout();
            this.Pnl_Sidebar.SuspendLayout();
            this.pnl_Top.SuspendLayout();
            this.cmsTaiKhoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Main
            // 
            this.pnl_Main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnl_Main.Controls.Add(this.pnl_Content);
            this.pnl_Main.Controls.Add(this.Pnl_Sidebar);
            this.pnl_Main.Controls.Add(this.pnl_Top);
            this.pnl_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Main.Location = new System.Drawing.Point(0, 0);
            this.pnl_Main.Name = "pnl_Main";
            this.pnl_Main.Size = new System.Drawing.Size(1200, 720);
            this.pnl_Main.TabIndex = 7;
            // 
            // pnl_Content
            // 
            this.pnl_Content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnl_Content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Content.Location = new System.Drawing.Point(250, 80);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Padding = new System.Windows.Forms.Padding(18);
            this.pnl_Content.Size = new System.Drawing.Size(950, 640);
            this.pnl_Content.TabIndex = 2;
            // 
            // Pnl_Sidebar
            // 
            this.Pnl_Sidebar.AutoScroll = true;
            this.Pnl_Sidebar.BackColor = System.Drawing.Color.White;
            this.Pnl_Sidebar.Controls.Add(this.btnQLAccount);
            this.Pnl_Sidebar.Controls.Add(this.btnCreatUser);
            this.Pnl_Sidebar.Controls.Add(this.btnQLDocGia);
            this.Pnl_Sidebar.Controls.Add(this.btnQLSach);
            this.Pnl_Sidebar.Controls.Add(this.btnQLPhieuMuon);
            this.Pnl_Sidebar.Controls.Add(this.btnLapPhieu);
            this.Pnl_Sidebar.Controls.Add(this.btnQuaHan);
            this.Pnl_Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pnl_Sidebar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.Pnl_Sidebar.Location = new System.Drawing.Point(0, 80);
            this.Pnl_Sidebar.Name = "Pnl_Sidebar";
            this.Pnl_Sidebar.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.Pnl_Sidebar.Size = new System.Drawing.Size(250, 640);
            this.Pnl_Sidebar.TabIndex = 6;
            this.Pnl_Sidebar.WrapContents = false;
            // 
            // btnQLAccount
            // 
            this.btnQLAccount.BackColor = System.Drawing.Color.White;
            this.btnQLAccount.FlatAppearance.BorderSize = 0;
            this.btnQLAccount.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQLAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLAccount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQLAccount.Image = ((System.Drawing.Image)(resources.GetObject("btnQLAccount.Image")));
            this.btnQLAccount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.Location = new System.Drawing.Point(0, 18);
            this.btnQLAccount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnQLAccount.Name = "btnQLAccount";
            this.btnQLAccount.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnQLAccount.Size = new System.Drawing.Size(250, 52);
            this.btnQLAccount.TabIndex = 11;
            this.btnQLAccount.Text = "  Quản lý tài khoản";
            this.btnQLAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLAccount.UseVisualStyleBackColor = false;
            this.btnQLAccount.Click += new System.EventHandler(this.btnQLAccount_Click);
            // 
            // btnCreatUser
            // 
            this.btnCreatUser.BackColor = System.Drawing.Color.White;
            this.btnCreatUser.FlatAppearance.BorderSize = 0;
            this.btnCreatUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnCreatUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCreatUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnCreatUser.Image = ((System.Drawing.Image)(resources.GetObject("btnCreatUser.Image")));
            this.btnCreatUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreatUser.Location = new System.Drawing.Point(0, 75);
            this.btnCreatUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnCreatUser.Name = "btnCreatUser";
            this.btnCreatUser.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCreatUser.Size = new System.Drawing.Size(250, 52);
            this.btnCreatUser.TabIndex = 8;
            this.btnCreatUser.Text = "  Tạo hồ sơ Độc giả";
            this.btnCreatUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreatUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCreatUser.UseVisualStyleBackColor = false;
            this.btnCreatUser.Click += new System.EventHandler(this.btnCreatUser_Click);
            // 
            // btnQLDocGia
            // 
            this.btnQLDocGia.BackColor = System.Drawing.Color.White;
            this.btnQLDocGia.FlatAppearance.BorderSize = 0;
            this.btnQLDocGia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQLDocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLDocGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLDocGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQLDocGia.Image = ((System.Drawing.Image)(resources.GetObject("btnQLDocGia.Image")));
            this.btnQLDocGia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLDocGia.Location = new System.Drawing.Point(0, 132);
            this.btnQLDocGia.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnQLDocGia.Name = "btnQLDocGia";
            this.btnQLDocGia.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnQLDocGia.Size = new System.Drawing.Size(250, 52);
            this.btnQLDocGia.TabIndex = 3;
            this.btnQLDocGia.Text = "  Quản lý Độc giả";
            this.btnQLDocGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLDocGia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLDocGia.UseVisualStyleBackColor = false;
            this.btnQLDocGia.Click += new System.EventHandler(this.btnQLDocGia_Click);
            // 
            // btnQLSach
            // 
            this.btnQLSach.BackColor = System.Drawing.Color.White;
            this.btnQLSach.FlatAppearance.BorderSize = 0;
            this.btnQLSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQLSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLSach.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQLSach.Image = ((System.Drawing.Image)(resources.GetObject("btnQLSach.Image")));
            this.btnQLSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLSach.Location = new System.Drawing.Point(0, 189);
            this.btnQLSach.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnQLSach.Name = "btnQLSach";
            this.btnQLSach.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnQLSach.Size = new System.Drawing.Size(250, 52);
            this.btnQLSach.TabIndex = 2;
            this.btnQLSach.Text = "  Quản lý Sách";
            this.btnQLSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLSach.UseVisualStyleBackColor = false;
            this.btnQLSach.Click += new System.EventHandler(this.btnQLSach_Click);
            // 
            // btnQLPhieuMuon
            // 
            this.btnQLPhieuMuon.BackColor = System.Drawing.Color.White;
            this.btnQLPhieuMuon.FlatAppearance.BorderSize = 0;
            this.btnQLPhieuMuon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQLPhieuMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLPhieuMuon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLPhieuMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQLPhieuMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnQLPhieuMuon.Image")));
            this.btnQLPhieuMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.Location = new System.Drawing.Point(0, 246);
            this.btnQLPhieuMuon.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnQLPhieuMuon.Name = "btnQLPhieuMuon";
            this.btnQLPhieuMuon.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnQLPhieuMuon.Size = new System.Drawing.Size(250, 52);
            this.btnQLPhieuMuon.TabIndex = 5;
            this.btnQLPhieuMuon.Text = "  Quản lý Phiếu Mượn/Trả";
            this.btnQLPhieuMuon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLPhieuMuon.UseVisualStyleBackColor = false;
            this.btnQLPhieuMuon.Click += new System.EventHandler(this.btnQLPhieuMuon_Click);
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.BackColor = System.Drawing.Color.White;
            this.btnLapPhieu.FlatAppearance.BorderSize = 0;
            this.btnLapPhieu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnLapPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPhieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLapPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnLapPhieu.Image = ((System.Drawing.Image)(resources.GetObject("btnLapPhieu.Image")));
            this.btnLapPhieu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLapPhieu.Location = new System.Drawing.Point(0, 303);
            this.btnLapPhieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnLapPhieu.Size = new System.Drawing.Size(250, 52);
            this.btnLapPhieu.TabIndex = 12;
            this.btnLapPhieu.Text = "  Lập Phiếu mượn/trả";
            this.btnLapPhieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLapPhieu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLapPhieu.UseVisualStyleBackColor = false;
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // btnQuaHan
            // 
            this.btnQuaHan.BackColor = System.Drawing.Color.White;
            this.btnQuaHan.FlatAppearance.BorderSize = 0;
            this.btnQuaHan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQuaHan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuaHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuaHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQuaHan.Image = ((System.Drawing.Image)(resources.GetObject("btnQuaHan.Image")));
            this.btnQuaHan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.Location = new System.Drawing.Point(0, 360);
            this.btnQuaHan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnQuaHan.Name = "btnQuaHan";
            this.btnQuaHan.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnQuaHan.Size = new System.Drawing.Size(250, 52);
            this.btnQuaHan.TabIndex = 10;
            this.btnQuaHan.Text = "  Quản lý Quá hạn";
            this.btnQuaHan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuaHan.UseVisualStyleBackColor = false;
            this.btnQuaHan.Click += new System.EventHandler(this.btnQuaHan_Click);
            // 
            // pnl_Top
            // 
            this.pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(120)))));
            this.pnl_Top.Controls.Add(this.label1);
            this.pnl_Top.Controls.Add(this.pictureBox1);
            this.pnl_Top.Controls.Add(this.label3);
            this.pnl_Top.Controls.Add(this.btn_TaiKhoan);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1200, 80);
            this.pnl_Top.TabIndex = 0;
            // 
            // btn_TaiKhoan
            // 
            this.btn_TaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_TaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(73)))), ((int)(((byte)(111)))));
            this.btn_TaiKhoan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(111)))), ((int)(((byte)(150)))));
            this.btn_TaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(94)))), ((int)(((byte)(139)))));
            this.btn_TaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_TaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btn_TaiKhoan.Location = new System.Drawing.Point(1015, 17);
            this.btn_TaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TaiKhoan.Name = "btn_TaiKhoan";
            this.btn_TaiKhoan.Size = new System.Drawing.Size(165, 46);
            this.btn_TaiKhoan.TabIndex = 9;
            this.btn_TaiKhoan.Text = "Tài khoản  ▼";
            this.btn_TaiKhoan.UseVisualStyleBackColor = false;
            this.btn_TaiKhoan.Click += new System.EventHandler(this.btn_TaiKhoan_Click);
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
            // 
            // itemInfo
            // 
            this.itemInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.itemInfo.Name = "itemInfo";
            this.itemInfo.Padding = new System.Windows.Forms.Padding(8);
            this.itemInfo.Size = new System.Drawing.Size(205, 38);
            this.itemInfo.Text = "Thông tin cá nhân";
            this.itemInfo.Click += new System.EventHandler(this.itemInfo_Click);
            // 
            // itemDoiMK
            // 
            this.itemDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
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
            this.itemDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.itemDangXuat.Name = "itemDangXuat";
            this.itemDangXuat.Padding = new System.Windows.Forms.Padding(8);
            this.itemDangXuat.Size = new System.Drawing.Size(205, 38);
            this.itemDangXuat.Text = "Đăng xuất";
            this.itemDangXuat.Click += new System.EventHandler(this.itemDangXuat_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(277, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(327, 42);
            this.label3.TabIndex = 12;
            this.label3.Text = "GIAO DIỆN THỦ THƯ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 80);
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(280, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 15);
            this.label1.TabIndex = 14;
            this.label1.Text = "QUẢN LÝ VÀ ĐIỀU HÀNH ";
            // 
            // FrmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnl_Main);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "FrmNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thư viện - Giao diện thủ thư";
            this.pnl_Main.ResumeLayout(false);
            this.Pnl_Sidebar.ResumeLayout(false);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            this.cmsTaiKhoan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Main;
        private System.Windows.Forms.Panel pnl_Top;
        private System.Windows.Forms.FlowLayoutPanel Pnl_Sidebar;
        private System.Windows.Forms.Button btnQLSach;
        private System.Windows.Forms.Button btnQLDocGia;
        private System.Windows.Forms.Button btnQLPhieuMuon;
        private System.Windows.Forms.Button btnCreatUser;
        private System.Windows.Forms.Button btn_TaiKhoan;
        private System.Windows.Forms.Button btnQuaHan;
        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.Button btnQLAccount;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.ContextMenuStrip cmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem itemInfo;
        private System.Windows.Forms.ToolStripMenuItem itemDoiMK;
        private System.Windows.Forms.ToolStripMenuItem itemDangXuat;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
    }
}

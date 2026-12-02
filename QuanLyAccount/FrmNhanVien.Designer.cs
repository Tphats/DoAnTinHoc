namespace QuanLyThuVien
{
    partial class FrmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_TaiKhoan = new System.Windows.Forms.Button();
            this.cmsTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.itemInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.itemDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.itemDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_Main.SuspendLayout();
            this.Pnl_Sidebar.SuspendLayout();
            this.pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.cmsTaiKhoan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Main
            // 
            this.pnl_Main.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnl_Main.Controls.Add(this.pnl_Content);
            this.pnl_Main.Controls.Add(this.Pnl_Sidebar);
            this.pnl_Main.Controls.Add(this.pnl_Top);
            this.pnl_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Main.Location = new System.Drawing.Point(0, 0);
            this.pnl_Main.Name = "pnl_Main";
            this.pnl_Main.Size = new System.Drawing.Size(1076, 642);
            this.pnl_Main.TabIndex = 7;
            // 
            // pnl_Content
            // 
            this.pnl_Content.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_Content.Location = new System.Drawing.Point(254, 81);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Size = new System.Drawing.Size(821, 561);
            this.pnl_Content.TabIndex = 2;
            // 
            // Pnl_Sidebar
            // 
            this.Pnl_Sidebar.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Pnl_Sidebar.Controls.Add(this.btnQLAccount);
            this.Pnl_Sidebar.Controls.Add(this.btnCreatUser);
            this.Pnl_Sidebar.Controls.Add(this.btnQLDocGia);
            this.Pnl_Sidebar.Controls.Add(this.btnQLSach);
            this.Pnl_Sidebar.Controls.Add(this.btnQLPhieuMuon);
            this.Pnl_Sidebar.Controls.Add(this.btnLapPhieu);
            this.Pnl_Sidebar.Controls.Add(this.btnQuaHan);
            this.Pnl_Sidebar.Location = new System.Drawing.Point(3, 87);
            this.Pnl_Sidebar.Name = "Pnl_Sidebar";
            this.Pnl_Sidebar.Size = new System.Drawing.Size(252, 552);
            this.Pnl_Sidebar.TabIndex = 6;
            // 
            // btnQLAccount
            // 
            this.btnQLAccount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnQLAccount.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQLAccount.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnQLAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLAccount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnQLAccount.Image = ((System.Drawing.Image)(resources.GetObject("btnQLAccount.Image")));
            this.btnQLAccount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.Location = new System.Drawing.Point(0, 0);
            this.btnQLAccount.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLAccount.Name = "btnQLAccount";
            this.btnQLAccount.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnQLAccount.Size = new System.Drawing.Size(248, 47);
            this.btnQLAccount.TabIndex = 11;
            this.btnQLAccount.Text = "Quản lý tài khoản";
            this.btnQLAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLAccount.UseVisualStyleBackColor = false;
            this.btnQLAccount.Click += new System.EventHandler(this.btnQLAccount_Click);
            // 
            // btnCreatUser
            // 
            this.btnCreatUser.BackColor = System.Drawing.Color.AliceBlue;
            this.btnCreatUser.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCreatUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCreatUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnCreatUser.Image = ((System.Drawing.Image)(resources.GetObject("btnCreatUser.Image")));
            this.btnCreatUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreatUser.Location = new System.Drawing.Point(0, 47);
            this.btnCreatUser.Margin = new System.Windows.Forms.Padding(0);
            this.btnCreatUser.Name = "btnCreatUser";
            this.btnCreatUser.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCreatUser.Size = new System.Drawing.Size(248, 47);
            this.btnCreatUser.TabIndex = 8;
            this.btnCreatUser.Text = "Tạo hồ sơ Độc giả";
            this.btnCreatUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreatUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCreatUser.UseVisualStyleBackColor = false;
            this.btnCreatUser.Click += new System.EventHandler(this.btnCreatUser_Click);
            // 
            // btnQLDocGia
            // 
            this.btnQLDocGia.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQLDocGia.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnQLDocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLDocGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLDocGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnQLDocGia.Image = ((System.Drawing.Image)(resources.GetObject("btnQLDocGia.Image")));
            this.btnQLDocGia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLDocGia.Location = new System.Drawing.Point(0, 94);
            this.btnQLDocGia.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLDocGia.Name = "btnQLDocGia";
            this.btnQLDocGia.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnQLDocGia.Size = new System.Drawing.Size(248, 47);
            this.btnQLDocGia.TabIndex = 3;
            this.btnQLDocGia.Text = "Quản lý Độc giả";
            this.btnQLDocGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLDocGia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLDocGia.UseVisualStyleBackColor = false;
            this.btnQLDocGia.Click += new System.EventHandler(this.btnQLDocGia_Click);
            // 
            // btnQLSach
            // 
            this.btnQLSach.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQLSach.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnQLSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLSach.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnQLSach.Image = ((System.Drawing.Image)(resources.GetObject("btnQLSach.Image")));
            this.btnQLSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLSach.Location = new System.Drawing.Point(0, 141);
            this.btnQLSach.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLSach.Name = "btnQLSach";
            this.btnQLSach.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnQLSach.Size = new System.Drawing.Size(248, 47);
            this.btnQLSach.TabIndex = 2;
            this.btnQLSach.Text = "Quản lý Sách";
            this.btnQLSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLSach.UseVisualStyleBackColor = false;
            this.btnQLSach.Click += new System.EventHandler(this.btnQLSach_Click);
            // 
            // btnQLPhieuMuon
            // 
            this.btnQLPhieuMuon.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQLPhieuMuon.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnQLPhieuMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLPhieuMuon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLPhieuMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnQLPhieuMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnQLPhieuMuon.Image")));
            this.btnQLPhieuMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.Location = new System.Drawing.Point(0, 188);
            this.btnQLPhieuMuon.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLPhieuMuon.Name = "btnQLPhieuMuon";
            this.btnQLPhieuMuon.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnQLPhieuMuon.Size = new System.Drawing.Size(248, 47);
            this.btnQLPhieuMuon.TabIndex = 5;
            this.btnQLPhieuMuon.Text = "Quản lý Phiếu Mượn/Trả";
            this.btnQLPhieuMuon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLPhieuMuon.UseVisualStyleBackColor = false;
            this.btnQLPhieuMuon.Click += new System.EventHandler(this.btnQLPhieuMuon_Click);
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.BackColor = System.Drawing.Color.AliceBlue;
            this.btnLapPhieu.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLapPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPhieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLapPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnLapPhieu.Image = ((System.Drawing.Image)(resources.GetObject("btnLapPhieu.Image")));
            this.btnLapPhieu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLapPhieu.Location = new System.Drawing.Point(0, 235);
            this.btnLapPhieu.Margin = new System.Windows.Forms.Padding(0);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnLapPhieu.Size = new System.Drawing.Size(248, 47);
            this.btnLapPhieu.TabIndex = 12;
            this.btnLapPhieu.Text = "Lập Phiếu mượn/trả";
            this.btnLapPhieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLapPhieu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLapPhieu.UseVisualStyleBackColor = false;
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // btnQuaHan
            // 
            this.btnQuaHan.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQuaHan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnQuaHan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuaHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuaHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnQuaHan.Image = ((System.Drawing.Image)(resources.GetObject("btnQuaHan.Image")));
            this.btnQuaHan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.Location = new System.Drawing.Point(0, 282);
            this.btnQuaHan.Margin = new System.Windows.Forms.Padding(0);
            this.btnQuaHan.Name = "btnQuaHan";
            this.btnQuaHan.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnQuaHan.Size = new System.Drawing.Size(248, 47);
            this.btnQuaHan.TabIndex = 10;
            this.btnQuaHan.Text = "Quản lý Quá hạn";
            this.btnQuaHan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuaHan.UseVisualStyleBackColor = false;
            this.btnQuaHan.Click += new System.EventHandler(this.btnQuaHan_Click);
            // 
            // pnl_Top
            // 
            this.pnl_Top.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_Top.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnl_Top.Controls.Add(this.picLogo);
            this.pnl_Top.Controls.Add(this.label3);
            this.pnl_Top.Controls.Add(this.btn_TaiKhoan);
            this.pnl_Top.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1073, 81);
            this.pnl_Top.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.SystemColors.HighlightText;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(0, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(252, 66);
            this.picLogo.TabIndex = 9;
            this.picLogo.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.HighlightText;
            this.label3.Font = new System.Drawing.Font("Calibri", 35F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(326, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(430, 58);
            this.label3.TabIndex = 12;
            this.label3.Text = "GIAO DIỆN THỦ THƯ";
            // 
            // btn_TaiKhoan
            // 
            this.btn_TaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_TaiKhoan.BackColor = System.Drawing.Color.AliceBlue;
            this.btn_TaiKhoan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_TaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_TaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btn_TaiKhoan.Image = ((System.Drawing.Image)(resources.GetObject("btn_TaiKhoan.Image")));
            this.btn_TaiKhoan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TaiKhoan.Location = new System.Drawing.Point(936, 12);
            this.btn_TaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TaiKhoan.Name = "btn_TaiKhoan";
            this.btn_TaiKhoan.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btn_TaiKhoan.Size = new System.Drawing.Size(71, 47);
            this.btn_TaiKhoan.TabIndex = 9;
            this.btn_TaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TaiKhoan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_TaiKhoan.UseVisualStyleBackColor = false;
            this.btn_TaiKhoan.Click += new System.EventHandler(this.btn_TaiKhoan_Click);
            // 
            // cmsTaiKhoan
            // 
            this.cmsTaiKhoan.BackColor = System.Drawing.Color.White;
            this.cmsTaiKhoan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemInfo,
            this.itemDoiMK,
            this.toolStripSeparator1,
            this.itemDangXuat});
            this.cmsTaiKhoan.Name = "cmsTaiKhoan";
            this.cmsTaiKhoan.Size = new System.Drawing.Size(188, 124);
            // 
            // itemInfo
            // 
            this.itemInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemInfo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.itemInfo.Name = "itemInfo";
            this.itemInfo.Padding = new System.Windows.Forms.Padding(8);
            this.itemInfo.Size = new System.Drawing.Size(203, 38);
            this.itemInfo.Text = "Thông tin cá nhân";
            this.itemInfo.Click += new System.EventHandler(this.itemInfo_Click);
            // 
            // itemDoiMK
            // 
            this.itemDoiMK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemDoiMK.Name = "itemDoiMK";
            this.itemDoiMK.Padding = new System.Windows.Forms.Padding(8);
            this.itemDoiMK.Size = new System.Drawing.Size(203, 38);
            this.itemDoiMK.Text = "Đổi mật khẩu";
            this.itemDoiMK.Click += new System.EventHandler(this.itemDoiMK_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(184, 6);
            // 
            // itemDangXuat
            // 
            this.itemDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.itemDangXuat.Name = "itemDangXuat";
            this.itemDangXuat.Padding = new System.Windows.Forms.Padding(8);
            this.itemDangXuat.Size = new System.Drawing.Size(203, 38);
            this.itemDangXuat.Text = "Đăng xuất";
            this.itemDangXuat.Click += new System.EventHandler(this.itemDangXuat_Click);
            // 
            // FrmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1076, 642);
            this.Controls.Add(this.pnl_Main);
            this.MinimumSize = new System.Drawing.Size(1092, 681);
            this.Name = "FrmNhanVien";
            this.Text = "FrmNhanVien";
            this.pnl_Main.ResumeLayout(false);
            this.Pnl_Sidebar.ResumeLayout(false);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.cmsTaiKhoan.ResumeLayout(false);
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
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnQuaHan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.Button btnQLAccount;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.ContextMenuStrip cmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem itemInfo;
        private System.Windows.Forms.ToolStripMenuItem itemDoiMK;
        private System.Windows.Forms.ToolStripMenuItem itemDangXuat;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}
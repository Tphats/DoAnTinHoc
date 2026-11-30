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
            this.pnl_Main.SuspendLayout();
            this.Pnl_Sidebar.SuspendLayout();
            this.pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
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
            this.pnl_Main.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Main.Name = "pnl_Main";
            this.pnl_Main.Size = new System.Drawing.Size(1364, 729);
            this.pnl_Main.TabIndex = 7;
            // 
            // pnl_Content
            // 
            this.pnl_Content.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_Content.Location = new System.Drawing.Point(339, 107);
            this.pnl_Content.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Content.MinimumSize = new System.Drawing.Size(1025, 622);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Size = new System.Drawing.Size(1025, 622);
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
            this.Pnl_Sidebar.Location = new System.Drawing.Point(4, 107);
            this.Pnl_Sidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Pnl_Sidebar.Name = "Pnl_Sidebar";
            this.Pnl_Sidebar.Size = new System.Drawing.Size(336, 618);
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
            this.btnQLAccount.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQLAccount.Size = new System.Drawing.Size(331, 58);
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
            this.btnCreatUser.Location = new System.Drawing.Point(0, 58);
            this.btnCreatUser.Margin = new System.Windows.Forms.Padding(0);
            this.btnCreatUser.Name = "btnCreatUser";
            this.btnCreatUser.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnCreatUser.Size = new System.Drawing.Size(331, 58);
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
            this.btnQLDocGia.Location = new System.Drawing.Point(0, 116);
            this.btnQLDocGia.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLDocGia.Name = "btnQLDocGia";
            this.btnQLDocGia.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQLDocGia.Size = new System.Drawing.Size(331, 58);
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
            this.btnQLSach.Location = new System.Drawing.Point(0, 174);
            this.btnQLSach.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLSach.Name = "btnQLSach";
            this.btnQLSach.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQLSach.Size = new System.Drawing.Size(331, 58);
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
            this.btnQLPhieuMuon.Location = new System.Drawing.Point(0, 232);
            this.btnQLPhieuMuon.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLPhieuMuon.Name = "btnQLPhieuMuon";
            this.btnQLPhieuMuon.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQLPhieuMuon.Size = new System.Drawing.Size(331, 58);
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
            this.btnLapPhieu.Location = new System.Drawing.Point(0, 290);
            this.btnLapPhieu.Margin = new System.Windows.Forms.Padding(0);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnLapPhieu.Size = new System.Drawing.Size(331, 58);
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
            this.btnQuaHan.Location = new System.Drawing.Point(0, 348);
            this.btnQuaHan.Margin = new System.Windows.Forms.Padding(0);
            this.btnQuaHan.Name = "btnQuaHan";
            this.btnQuaHan.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQuaHan.Size = new System.Drawing.Size(331, 58);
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
            this.pnl_Top.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1364, 100);
            this.pnl_Top.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.SystemColors.HighlightText;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(-4, -4);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(340, 103);
            this.picLogo.TabIndex = 9;
            this.picLogo.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.HighlightText;
            this.label3.Font = new System.Drawing.Font("Calibri", 35F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(433, 25);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(535, 72);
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
            this.btn_TaiKhoan.Location = new System.Drawing.Point(1165, 25);
            this.btn_TaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TaiKhoan.Name = "btn_TaiKhoan";
            this.btn_TaiKhoan.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btn_TaiKhoan.Size = new System.Drawing.Size(187, 58);
            this.btn_TaiKhoan.TabIndex = 9;
            this.btn_TaiKhoan.Text = "Tài khoản";
            this.btn_TaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TaiKhoan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_TaiKhoan.UseVisualStyleBackColor = false;
            // 
            // FrmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1364, 729);
            this.Controls.Add(this.pnl_Main);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1379, 766);
            this.Name = "FrmNhanVien";
            this.Text = "FrmNhanVien";
            this.pnl_Main.ResumeLayout(false);
            this.Pnl_Sidebar.ResumeLayout(false);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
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
    }
}
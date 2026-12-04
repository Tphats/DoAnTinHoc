namespace QuanLyThuVien
{
    partial class FrmAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdmin));
            this.pnl_Main = new System.Windows.Forms.Panel();
            this.pnl_Content = new System.Windows.Forms.Panel();
            this.Pnl_Sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnQLAccount = new System.Windows.Forms.Button();
            this.btnDSDocGia = new System.Windows.Forms.Button();
            this.btn_qlsach = new System.Windows.Forms.Button();
            this.btnDSPhieuMuon = new System.Windows.Forms.Button();
            this.btnDSQuaHan = new System.Windows.Forms.Button();
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            this.pnl_Main.Size = new System.Drawing.Size(1148, 590);
            this.pnl_Main.TabIndex = 8;
            // 
            // pnl_Content
            // 
            this.pnl_Content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Content.Location = new System.Drawing.Point(250, 81);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Size = new System.Drawing.Size(898, 509);
            this.pnl_Content.TabIndex = 2;
            // 
            // Pnl_Sidebar
            // 
            this.Pnl_Sidebar.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Pnl_Sidebar.Controls.Add(this.btnQLAccount);
            this.Pnl_Sidebar.Controls.Add(this.btnDSDocGia);
            this.Pnl_Sidebar.Controls.Add(this.btn_qlsach);
            this.Pnl_Sidebar.Controls.Add(this.btnDSPhieuMuon);
            this.Pnl_Sidebar.Controls.Add(this.btnDSQuaHan);
            this.Pnl_Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pnl_Sidebar.Location = new System.Drawing.Point(0, 81);
            this.Pnl_Sidebar.Name = "Pnl_Sidebar";
            this.Pnl_Sidebar.Size = new System.Drawing.Size(250, 509);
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
            this.btnQLAccount.Size = new System.Drawing.Size(250, 47);
            this.btnQLAccount.TabIndex = 11;
            this.btnQLAccount.Text = "Quản lý Tài khoản";
            this.btnQLAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLAccount.UseVisualStyleBackColor = false;
            this.btnQLAccount.Click += new System.EventHandler(this.btnQLAccount_Click);
            // 
            // btnDSDocGia
            // 
            this.btnDSDocGia.BackColor = System.Drawing.Color.AliceBlue;
            this.btnDSDocGia.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDSDocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDSDocGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDSDocGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnDSDocGia.Image = ((System.Drawing.Image)(resources.GetObject("btnDSDocGia.Image")));
            this.btnDSDocGia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSDocGia.Location = new System.Drawing.Point(0, 47);
            this.btnDSDocGia.Margin = new System.Windows.Forms.Padding(0);
            this.btnDSDocGia.Name = "btnDSDocGia";
            this.btnDSDocGia.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDSDocGia.Size = new System.Drawing.Size(250, 47);
            this.btnDSDocGia.TabIndex = 3;
            this.btnDSDocGia.Text = "Quản lý Độc giả";
            this.btnDSDocGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSDocGia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDSDocGia.UseVisualStyleBackColor = false;
            this.btnDSDocGia.Click += new System.EventHandler(this.btnDSDocGia_Click);
            // 
            // btn_qlsach
            // 
            this.btn_qlsach.BackColor = System.Drawing.Color.AliceBlue;
            this.btn_qlsach.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_qlsach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_qlsach.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_qlsach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btn_qlsach.Image = ((System.Drawing.Image)(resources.GetObject("btn_qlsach.Image")));
            this.btn_qlsach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_qlsach.Location = new System.Drawing.Point(0, 94);
            this.btn_qlsach.Margin = new System.Windows.Forms.Padding(0);
            this.btn_qlsach.Name = "btn_qlsach";
            this.btn_qlsach.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btn_qlsach.Size = new System.Drawing.Size(250, 47);
            this.btn_qlsach.TabIndex = 2;
            this.btn_qlsach.Text = "Quản lý Sách";
            this.btn_qlsach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_qlsach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_qlsach.UseVisualStyleBackColor = false;
            this.btn_qlsach.Click += new System.EventHandler(this.btnqlsach_Click);
            // 
            // btnDSPhieuMuon
            // 
            this.btnDSPhieuMuon.BackColor = System.Drawing.Color.AliceBlue;
            this.btnDSPhieuMuon.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDSPhieuMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDSPhieuMuon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDSPhieuMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnDSPhieuMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnDSPhieuMuon.Image")));
            this.btnDSPhieuMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSPhieuMuon.Location = new System.Drawing.Point(0, 141);
            this.btnDSPhieuMuon.Margin = new System.Windows.Forms.Padding(0);
            this.btnDSPhieuMuon.Name = "btnDSPhieuMuon";
            this.btnDSPhieuMuon.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDSPhieuMuon.Size = new System.Drawing.Size(250, 47);
            this.btnDSPhieuMuon.TabIndex = 5;
            this.btnDSPhieuMuon.Text = "Quản lý Phiếu Mượn";
            this.btnDSPhieuMuon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSPhieuMuon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDSPhieuMuon.UseVisualStyleBackColor = false;
            this.btnDSPhieuMuon.Click += new System.EventHandler(this.btnDSPhieuMuon_Click);
            // 
            // btnDSQuaHan
            // 
            this.btnDSQuaHan.BackColor = System.Drawing.Color.AliceBlue;
            this.btnDSQuaHan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDSQuaHan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDSQuaHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDSQuaHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnDSQuaHan.Image = ((System.Drawing.Image)(resources.GetObject("btnDSQuaHan.Image")));
            this.btnDSQuaHan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSQuaHan.Location = new System.Drawing.Point(0, 188);
            this.btnDSQuaHan.Margin = new System.Windows.Forms.Padding(0);
            this.btnDSQuaHan.Name = "btnDSQuaHan";
            this.btnDSQuaHan.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDSQuaHan.Size = new System.Drawing.Size(250, 47);
            this.btnDSQuaHan.TabIndex = 10;
            this.btnDSQuaHan.Text = "Xem DS Quá Hạn";
            this.btnDSQuaHan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDSQuaHan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDSQuaHan.UseVisualStyleBackColor = false;
            this.btnDSQuaHan.Click += new System.EventHandler(this.btnDSQuaHan_Click);
            // 
            // pnl_Top
            // 
            this.pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(120)))));
            this.pnl_Top.Controls.Add(this.pictureBox1);
            this.pnl_Top.Controls.Add(this.label3);
            this.pnl_Top.Controls.Add(this.btn_TaiKhoan);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(120)))));
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1148, 81);
            this.pnl_Top.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 80);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(120)))));
            this.label3.Font = new System.Drawing.Font("Calibri", 23F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(267, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(256, 38);
            this.label3.TabIndex = 12;
            this.label3.Text = "GIAO DIỆN ADMIN";
            // 
            // btn_TaiKhoan
            // 
            this.btn_TaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_TaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(73)))), ((int)(((byte)(111)))));
            this.btn_TaiKhoan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_TaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_TaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btn_TaiKhoan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TaiKhoan.Location = new System.Drawing.Point(995, 20);
            this.btn_TaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TaiKhoan.Name = "btn_TaiKhoan";
            this.btn_TaiKhoan.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btn_TaiKhoan.Size = new System.Drawing.Size(123, 28);
            this.btn_TaiKhoan.TabIndex = 9;
            this.btn_TaiKhoan.Text = "Tài khoản ▼";
            this.btn_TaiKhoan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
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
            // FrmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 590);
            this.Controls.Add(this.pnl_Main);
            this.Name = "FrmAdmin";
            this.Text = "FrmAdmin";
            this.pnl_Main.ResumeLayout(false);
            this.Pnl_Sidebar.ResumeLayout(false);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.cmsTaiKhoan.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Main;
        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.FlowLayoutPanel Pnl_Sidebar;
        private System.Windows.Forms.Button btnQLAccount;
        private System.Windows.Forms.Button btnDSDocGia;
        private System.Windows.Forms.Button btn_qlsach;
        private System.Windows.Forms.Button btnDSPhieuMuon;
        private System.Windows.Forms.Button btnDSQuaHan;
        private System.Windows.Forms.Panel pnl_Top;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_TaiKhoan;
        private System.Windows.Forms.ContextMenuStrip cmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem itemInfo;
        private System.Windows.Forms.ToolStripMenuItem itemDoiMK;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem itemDangXuat;
    }
}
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
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.btnQLAccount = new System.Windows.Forms.Button();
            this.btn_qlsach = new System.Windows.Forms.Button();
            this.btnQLPhieuMuon = new System.Windows.Forms.Button();
            this.btnQuaHan = new System.Windows.Forms.Button();
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_TaiKhoan = new System.Windows.Forms.Button();
            this.cmsTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.itemDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.itemDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.btnThongKe = new System.Windows.Forms.Button();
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
            this.pnl_Main.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Main.Name = "pnl_Main";
            this.pnl_Main.Size = new System.Drawing.Size(1371, 726);
            this.pnl_Main.TabIndex = 8;
            // 
            // pnl_Content
            // 
            this.pnl_Content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Content.Location = new System.Drawing.Point(339, 94);
            this.pnl_Content.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Size = new System.Drawing.Size(1032, 632);
            this.pnl_Content.TabIndex = 2;
            // 
            // Pnl_Sidebar
            // 
            this.Pnl_Sidebar.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Pnl_Sidebar.Controls.Add(this.btnTrangChu);
            this.Pnl_Sidebar.Controls.Add(this.btnQLAccount);
            this.Pnl_Sidebar.Controls.Add(this.btn_qlsach);
            this.Pnl_Sidebar.Controls.Add(this.btnQLPhieuMuon);
            this.Pnl_Sidebar.Controls.Add(this.btnQuaHan);
            this.Pnl_Sidebar.Controls.Add(this.btnThongKe);
            this.Pnl_Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pnl_Sidebar.Location = new System.Drawing.Point(0, 94);
            this.Pnl_Sidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Pnl_Sidebar.Name = "Pnl_Sidebar";
            this.Pnl_Sidebar.Size = new System.Drawing.Size(339, 632);
            this.Pnl_Sidebar.TabIndex = 6;
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.BackColor = System.Drawing.Color.AliceBlue;
            this.btnTrangChu.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTrangChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnTrangChu.Image = ((System.Drawing.Image)(resources.GetObject("btnTrangChu.Image")));
            this.btnTrangChu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangChu.Location = new System.Drawing.Point(0, 0);
            this.btnTrangChu.Margin = new System.Windows.Forms.Padding(0);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnTrangChu.Size = new System.Drawing.Size(339, 58);
            this.btnTrangChu.TabIndex = 14;
            this.btnTrangChu.Text = "Trang chủ";
            this.btnTrangChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangChu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrangChu.UseVisualStyleBackColor = false;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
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
            this.btnQLAccount.Location = new System.Drawing.Point(0, 58);
            this.btnQLAccount.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLAccount.Name = "btnQLAccount";
            this.btnQLAccount.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btnQLAccount.Size = new System.Drawing.Size(339, 58);
            this.btnQLAccount.TabIndex = 11;
            this.btnQLAccount.Text = "Quản lý Tài khoản";
            this.btnQLAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLAccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLAccount.UseVisualStyleBackColor = false;
            this.btnQLAccount.Click += new System.EventHandler(this.btnQLAccount_Click);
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
            this.btn_qlsach.Location = new System.Drawing.Point(0, 116);
            this.btn_qlsach.Margin = new System.Windows.Forms.Padding(0);
            this.btn_qlsach.Name = "btn_qlsach";
            this.btn_qlsach.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btn_qlsach.Size = new System.Drawing.Size(339, 58);
            this.btn_qlsach.TabIndex = 2;
            this.btn_qlsach.Text = "Quản lý Sách";
            this.btn_qlsach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_qlsach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_qlsach.UseVisualStyleBackColor = false;
            this.btn_qlsach.Click += new System.EventHandler(this.btnqlsach_Click);
            // 
            // btnQLPhieuMuon
            // 
            this.btnQLPhieuMuon.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQLPhieuMuon.FlatAppearance.BorderSize = 0;
            this.btnQLPhieuMuon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQLPhieuMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLPhieuMuon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQLPhieuMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQLPhieuMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnQLPhieuMuon.Image")));
            this.btnQLPhieuMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.Location = new System.Drawing.Point(0, 174);
            this.btnQLPhieuMuon.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnQLPhieuMuon.Name = "btnQLPhieuMuon";
            this.btnQLPhieuMuon.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnQLPhieuMuon.Size = new System.Drawing.Size(333, 64);
            this.btnQLPhieuMuon.TabIndex = 12;
            this.btnQLPhieuMuon.Text = "Quản lý Phiếu Mượn/Trả";
            this.btnQLPhieuMuon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQLPhieuMuon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQLPhieuMuon.UseVisualStyleBackColor = false;
            this.btnQLPhieuMuon.Click += new System.EventHandler(this.btnQLPhieuMuon_Click);
            // 
            // btnQuaHan
            // 
            this.btnQuaHan.BackColor = System.Drawing.Color.AliceBlue;
            this.btnQuaHan.FlatAppearance.BorderSize = 0;
            this.btnQuaHan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnQuaHan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuaHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuaHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnQuaHan.Image = ((System.Drawing.Image)(resources.GetObject("btnQuaHan.Image")));
            this.btnQuaHan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.Location = new System.Drawing.Point(0, 244);
            this.btnQuaHan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnQuaHan.Name = "btnQuaHan";
            this.btnQuaHan.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnQuaHan.Size = new System.Drawing.Size(333, 64);
            this.btnQuaHan.TabIndex = 13;
            this.btnQuaHan.Text = "Quản lý Quá hạn";
            this.btnQuaHan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuaHan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuaHan.UseVisualStyleBackColor = false;
            this.btnQuaHan.Click += new System.EventHandler(this.btnQuaHan_Click);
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
            this.pnl_Top.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1371, 94);
            this.pnl_Top.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(4, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(333, 94);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(120)))));
            this.label3.Font = new System.Drawing.Font("Calibri", 23F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(392, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(321, 47);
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
            this.btn_TaiKhoan.Location = new System.Drawing.Point(1167, 25);
            this.btn_TaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TaiKhoan.Name = "btn_TaiKhoan";
            this.btn_TaiKhoan.Padding = new System.Windows.Forms.Padding(21, 0, 0, 0);
            this.btn_TaiKhoan.Size = new System.Drawing.Size(164, 34);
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
            this.cmsTaiKhoan.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsTaiKhoan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemDoiMK,
            this.toolStripSeparator1,
            this.itemDangXuat});
            this.cmsTaiKhoan.Name = "cmsTaiKhoan";
            this.cmsTaiKhoan.Size = new System.Drawing.Size(184, 94);
            // 
            // itemDoiMK
            // 
            this.itemDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.itemDoiMK.Name = "itemDoiMK";
            this.itemDoiMK.Padding = new System.Windows.Forms.Padding(8);
            this.itemDoiMK.Size = new System.Drawing.Size(199, 42);
            this.itemDoiMK.Text = "Đổi mật khẩu";
            this.itemDoiMK.Click += new System.EventHandler(this.itemDoiMK_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(180, 6);
            // 
            // itemDangXuat
            // 
            this.itemDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.itemDangXuat.Name = "itemDangXuat";
            this.itemDangXuat.Padding = new System.Windows.Forms.Padding(8);
            this.itemDangXuat.Size = new System.Drawing.Size(199, 42);
            this.itemDangXuat.Text = "Đăng xuất";
            this.itemDangXuat.Click += new System.EventHandler(this.itemDangXuat_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.AliceBlue;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            this.btnThongKe.Image = ((System.Drawing.Image)(resources.GetObject("btnThongKe.Image")));
            this.btnThongKe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThongKe.Location = new System.Drawing.Point(0, 314);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnThongKe.Size = new System.Drawing.Size(333, 64);
            this.btnThongKe.TabIndex = 15;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThongKe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // FrmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1371, 726);
            this.Controls.Add(this.pnl_Main);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btn_qlsach;
        private System.Windows.Forms.Panel pnl_Top;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_TaiKhoan;
        private System.Windows.Forms.ContextMenuStrip cmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem itemDoiMK;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem itemDangXuat;
        private System.Windows.Forms.Button btnQLPhieuMuon;
        private System.Windows.Forms.Button btnQuaHan;
        private System.Windows.Forms.Button btnThongKe;
    }
}


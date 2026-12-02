namespace QuanLyThuVien
{
    partial class frmUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUser));
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnThongTinCaNhan = new System.Windows.Forms.Button();
            this.btnLichSuMuonTra = new System.Windows.Forms.Button();
            this.btnDanhSachMuon = new System.Windows.Forms.Button();
            this.btnDanhSachSach = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.dtpTime2 = new System.Windows.Forms.DateTimePicker();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblThuVien = new System.Windows.Forms.Label();
            this.picLOGO = new System.Windows.Forms.PictureBox();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelSideBar.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLOGO)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelSideBar);
            this.panelMain.Controls.Add(this.panelTop);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1133, 582);
            this.panelMain.TabIndex = 1;
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(322, 117);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(811, 465);
            this.panelContent.TabIndex = 5;
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelSideBar.Controls.Add(this.btnDoiMatKhau);
            this.panelSideBar.Controls.Add(this.btnThoat);
            this.panelSideBar.Controls.Add(this.btnThongTinCaNhan);
            this.panelSideBar.Controls.Add(this.btnLichSuMuonTra);
            this.panelSideBar.Controls.Add(this.btnDanhSachMuon);
            this.panelSideBar.Controls.Add(this.btnDanhSachSach);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 117);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(322, 465);
            this.panelSideBar.TabIndex = 4;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.Black;
            this.btnThoat.Image = ((System.Drawing.Image)(resources.GetObject("btnThoat.Image")));
            this.btnThoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThoat.Location = new System.Drawing.Point(0, 408);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(322, 59);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "Đăng Xuất";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnThongTinCaNhan
            // 
            this.btnThongTinCaNhan.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnThongTinCaNhan.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongTinCaNhan.ForeColor = System.Drawing.Color.Black;
            this.btnThongTinCaNhan.Image = ((System.Drawing.Image)(resources.GetObject("btnThongTinCaNhan.Image")));
            this.btnThongTinCaNhan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThongTinCaNhan.Location = new System.Drawing.Point(0, 198);
            this.btnThongTinCaNhan.Name = "btnThongTinCaNhan";
            this.btnThongTinCaNhan.Size = new System.Drawing.Size(322, 59);
            this.btnThongTinCaNhan.TabIndex = 4;
            this.btnThongTinCaNhan.Text = "Thông Tin Cá Nhân";
            this.btnThongTinCaNhan.UseVisualStyleBackColor = false;
            this.btnThongTinCaNhan.Click += new System.EventHandler(this.btnThongTinCaNhan_Click);
            // 
            // btnLichSuMuonTra
            // 
            this.btnLichSuMuonTra.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnLichSuMuonTra.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLichSuMuonTra.ForeColor = System.Drawing.Color.Black;
            this.btnLichSuMuonTra.Image = ((System.Drawing.Image)(resources.GetObject("btnLichSuMuonTra.Image")));
            this.btnLichSuMuonTra.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichSuMuonTra.Location = new System.Drawing.Point(0, 133);
            this.btnLichSuMuonTra.Name = "btnLichSuMuonTra";
            this.btnLichSuMuonTra.Size = new System.Drawing.Size(322, 59);
            this.btnLichSuMuonTra.TabIndex = 3;
            this.btnLichSuMuonTra.Text = "Lịch Sử Mượn Trả";
            this.btnLichSuMuonTra.UseVisualStyleBackColor = false;
            this.btnLichSuMuonTra.Click += new System.EventHandler(this.btnLichSuMuonTra_Click);
            // 
            // btnDanhSachMuon
            // 
            this.btnDanhSachMuon.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnDanhSachMuon.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDanhSachMuon.ForeColor = System.Drawing.Color.Black;
            this.btnDanhSachMuon.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhSachMuon.Image")));
            this.btnDanhSachMuon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachMuon.Location = new System.Drawing.Point(0, 68);
            this.btnDanhSachMuon.Name = "btnDanhSachMuon";
            this.btnDanhSachMuon.Size = new System.Drawing.Size(322, 59);
            this.btnDanhSachMuon.TabIndex = 2;
            this.btnDanhSachMuon.Text = "Danh Sách Mượn";
            this.btnDanhSachMuon.UseVisualStyleBackColor = false;
            this.btnDanhSachMuon.Click += new System.EventHandler(this.btnDanhSachMuon_Click);
            // 
            // btnDanhSachSach
            // 
            this.btnDanhSachSach.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnDanhSachSach.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDanhSachSach.ForeColor = System.Drawing.Color.Black;
            this.btnDanhSachSach.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhSachSach.Image")));
            this.btnDanhSachSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhSachSach.Location = new System.Drawing.Point(0, 3);
            this.btnDanhSachSach.Name = "btnDanhSachSach";
            this.btnDanhSachSach.Size = new System.Drawing.Size(322, 59);
            this.btnDanhSachSach.TabIndex = 1;
            this.btnDanhSachSach.Text = "Danh Sách Sách";
            this.btnDanhSachSach.UseVisualStyleBackColor = false;
            this.btnDanhSachSach.Click += new System.EventHandler(this.btnDanhSachSach_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelTop.Controls.Add(this.dtpTime2);
            this.panelTop.Controls.Add(this.dtpTime);
            this.panelTop.Controls.Add(this.lblSlogan);
            this.panelTop.Controls.Add(this.lblThuVien);
            this.panelTop.Controls.Add(this.picLOGO);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1133, 117);
            this.panelTop.TabIndex = 3;
            // 
            // dtpTime2
            // 
            this.dtpTime2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTime2.CalendarMonthBackground = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtpTime2.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTime2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTime2.Location = new System.Drawing.Point(792, 60);
            this.dtpTime2.Name = "dtpTime2";
            this.dtpTime2.Size = new System.Drawing.Size(291, 34);
            this.dtpTime2.TabIndex = 4;
            // 
            // dtpTime
            // 
            this.dtpTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTime.CalendarMonthBackground = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtpTime.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.Location = new System.Drawing.Point(792, 17);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Size = new System.Drawing.Size(291, 34);
            this.dtpTime.TabIndex = 3;
            // 
            // lblSlogan
            // 
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlogan.Location = new System.Drawing.Point(172, 60);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(495, 31);
            this.lblSlogan.TabIndex = 2;
            this.lblSlogan.Text = "Tri Thức Hôm Nay - Thành Công Ngày Mai";
            // 
            // lblThuVien
            // 
            this.lblThuVien.AutoSize = true;
            this.lblThuVien.Font = new System.Drawing.Font("Segoe UI Black", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThuVien.ForeColor = System.Drawing.Color.White;
            this.lblThuVien.Location = new System.Drawing.Point(168, 0);
            this.lblThuVien.Name = "lblThuVien";
            this.lblThuVien.Size = new System.Drawing.Size(333, 59);
            this.lblThuVien.TabIndex = 1;
            this.lblThuVien.Text = "THƯ VIỆN STU";
            // 
            // picLOGO
            // 
            this.picLOGO.Image = ((System.Drawing.Image)(resources.GetObject("picLOGO.Image")));
            this.picLOGO.Location = new System.Drawing.Point(23, 6);
            this.picLOGO.Name = "picLOGO";
            this.picLOGO.Size = new System.Drawing.Size(122, 88);
            this.picLOGO.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLOGO.TabIndex = 0;
            this.picLOGO.TabStop = false;
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoiMatKhau.ForeColor = System.Drawing.Color.Black;
            this.btnDoiMatKhau.Image = ((System.Drawing.Image)(resources.GetObject("btnDoiMatKhau.Image")));
            this.btnDoiMatKhau.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(0, 263);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(322, 59);
            this.btnDoiMatKhau.TabIndex = 5;
            this.btnDoiMatKhau.Text = "Đổi Mật Khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = false;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMauKhau_Click);
            // 
            // frmUser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1133, 582);
            this.Controls.Add(this.panelMain);
            this.Name = "frmUser";
            this.Text = "frmUser";
            this.panelMain.ResumeLayout(false);
            this.panelSideBar.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLOGO)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.DateTimePicker dtpTime2;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label lblThuVien;
        private System.Windows.Forms.PictureBox picLOGO;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnThongTinCaNhan;
        private System.Windows.Forms.Button btnLichSuMuonTra;
        private System.Windows.Forms.Button btnDanhSachMuon;
        private System.Windows.Forms.Button btnDanhSachSach;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnDoiMatKhau;
    }
}
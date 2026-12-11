using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    partial class UCAdminSettings
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLibraryInfo = new System.Windows.Forms.Panel();
            this.lblLibraryInfo = new System.Windows.Forms.Label();
            this.lblInfo0 = new System.Windows.Forms.Label();
            this.txtTenThuVien = new System.Windows.Forms.TextBox();
            this.lblInfo1 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblInfo2 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblInfo3 = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.pnlBorrowSettings = new System.Windows.Forms.Panel();
            this.lblBorrowSettings = new System.Windows.Forms.Label();
            this.lblRule0 = new System.Windows.Forms.Label();
            this.numSoSachToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblRule1 = new System.Windows.Forms.Label();
            this.numSoNgayMuon = new System.Windows.Forms.NumericUpDown();
            this.lblRule2 = new System.Windows.Forms.Label();
            this.numTienPhat = new System.Windows.Forms.NumericUpDown();
            this.pnlDatabaseSettings = new System.Windows.Forms.Panel();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.bntSaoLuu = new System.Windows.Forms.Button();
            this.bntKhoiPhuc = new System.Windows.Forms.Button();
            this.pnlSecuritySettings = new System.Windows.Forms.Panel();
            this.lblSecurity = new System.Windows.Forms.Label();
            this.bntDoiMatKhau = new System.Windows.Forms.Button();
            this.bntQuanLyTaiKhoan = new System.Windows.Forms.Button();
            this.bntGiaTriBanDau = new System.Windows.Forms.Button();
            this.bntLuu = new System.Windows.Forms.Button();
            this.pnlLibraryInfo.SuspendLayout();
            this.pnlBorrowSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoSachToiDa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNgayMuon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienPhat)).BeginInit();
            this.pnlDatabaseSettings.SuspendLayout();
            this.pnlSecuritySettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblTitle.Location = new System.Drawing.Point(24, 24);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1104, 90);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CÀI ĐẶT HỆ THỐNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLibraryInfo
            // 
            this.pnlLibraryInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLibraryInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlLibraryInfo.Controls.Add(this.lblLibraryInfo);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo0);
            this.pnlLibraryInfo.Controls.Add(this.txtTenThuVien);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo1);
            this.pnlLibraryInfo.Controls.Add(this.txtEmail);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo2);
            this.pnlLibraryInfo.Controls.Add(this.txtSDT);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo3);
            this.pnlLibraryInfo.Controls.Add(this.txtDiaChi);
            this.pnlLibraryInfo.Location = new System.Drawing.Point(24, 132);
            this.pnlLibraryInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLibraryInfo.Name = "pnlLibraryInfo";
            this.pnlLibraryInfo.Size = new System.Drawing.Size(540, 348);
            this.pnlLibraryInfo.TabIndex = 2;
            // 
            // lblLibraryInfo
            // 
            this.lblLibraryInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLibraryInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblLibraryInfo.Location = new System.Drawing.Point(18, 10);
            this.lblLibraryInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLibraryInfo.Name = "lblLibraryInfo";
            this.lblLibraryInfo.Size = new System.Drawing.Size(504, 48);
            this.lblLibraryInfo.TabIndex = 0;
            this.lblLibraryInfo.Text = "Thông tin thư viện";
            this.lblLibraryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInfo0
            // 
            this.lblInfo0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblInfo0.Location = new System.Drawing.Point(18, 70);
            this.lblInfo0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfo0.Name = "lblInfo0";
            this.lblInfo0.Size = new System.Drawing.Size(156, 36);
            this.lblInfo0.TabIndex = 1;
            this.lblInfo0.Text = "Tên thư viện";
            this.lblInfo0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTenThuVien
            // 
            this.txtTenThuVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenThuVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenThuVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.txtTenThuVien.Location = new System.Drawing.Point(174, 70);
            this.txtTenThuVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTenThuVien.Name = "txtTenThuVien";
            this.txtTenThuVien.Size = new System.Drawing.Size(342, 34);
            this.txtTenThuVien.TabIndex = 2;
            this.txtTenThuVien.Text = "Thư viện";
            // 
            // lblInfo1
            // 
            this.lblInfo1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblInfo1.Location = new System.Drawing.Point(18, 134);
            this.lblInfo1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfo1.Name = "lblInfo1";
            this.lblInfo1.Size = new System.Drawing.Size(156, 36);
            this.lblInfo1.TabIndex = 3;
            this.lblInfo1.Text = "Email";
            this.lblInfo1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.txtEmail.Location = new System.Drawing.Point(174, 134);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(342, 34);
            this.txtEmail.TabIndex = 4;
            // 
            // lblInfo2
            // 
            this.lblInfo2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblInfo2.Location = new System.Drawing.Point(18, 199);
            this.lblInfo2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfo2.Name = "lblInfo2";
            this.lblInfo2.Size = new System.Drawing.Size(156, 36);
            this.lblInfo2.TabIndex = 5;
            this.lblInfo2.Text = "Hotline";
            this.lblInfo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSDT
            // 
            this.txtSDT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.txtSDT.Location = new System.Drawing.Point(174, 199);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(342, 34);
            this.txtSDT.TabIndex = 6;
            // 
            // lblInfo3
            // 
            this.lblInfo3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblInfo3.Location = new System.Drawing.Point(18, 264);
            this.lblInfo3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfo3.Name = "lblInfo3";
            this.lblInfo3.Size = new System.Drawing.Size(156, 36);
            this.lblInfo3.TabIndex = 7;
            this.lblInfo3.Text = "Địa chỉ";
            this.lblInfo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.txtDiaChi.Location = new System.Drawing.Point(174, 264);
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(342, 34);
            this.txtDiaChi.TabIndex = 8;
            // 
            // pnlBorrowSettings
            // 
            this.pnlBorrowSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBorrowSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlBorrowSettings.Controls.Add(this.lblBorrowSettings);
            this.pnlBorrowSettings.Controls.Add(this.lblRule0);
            this.pnlBorrowSettings.Controls.Add(this.numSoSachToiDa);
            this.pnlBorrowSettings.Controls.Add(this.lblRule1);
            this.pnlBorrowSettings.Controls.Add(this.numSoNgayMuon);
            this.pnlBorrowSettings.Controls.Add(this.lblRule2);
            this.pnlBorrowSettings.Controls.Add(this.numTienPhat);
            this.pnlBorrowSettings.Location = new System.Drawing.Point(582, 132);
            this.pnlBorrowSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBorrowSettings.Name = "pnlBorrowSettings";
            this.pnlBorrowSettings.Size = new System.Drawing.Size(560, 348);
            this.pnlBorrowSettings.TabIndex = 3;
            // 
            // lblBorrowSettings
            // 
            this.lblBorrowSettings.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBorrowSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblBorrowSettings.Location = new System.Drawing.Point(18, 10);
            this.lblBorrowSettings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBorrowSettings.Name = "lblBorrowSettings";
            this.lblBorrowSettings.Size = new System.Drawing.Size(516, 48);
            this.lblBorrowSettings.TabIndex = 0;
            this.lblBorrowSettings.Text = "Quy định mượn trả";
            this.lblBorrowSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRule0
            // 
            this.lblRule0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRule0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblRule0.Location = new System.Drawing.Point(18, 103);
            this.lblRule0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRule0.Name = "lblRule0";
            this.lblRule0.Size = new System.Drawing.Size(282, 36);
            this.lblRule0.TabIndex = 1;
            this.lblRule0.Text = "Số sách tối đa";
            this.lblRule0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSoSachToiDa
            // 
            this.numSoSachToiDa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoSachToiDa.Location = new System.Drawing.Point(312, 103);
            this.numSoSachToiDa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numSoSachToiDa.Name = "numSoSachToiDa";
            this.numSoSachToiDa.Size = new System.Drawing.Size(222, 34);
            this.numSoSachToiDa.TabIndex = 2;
            this.numSoSachToiDa.ThousandsSeparator = true;
            this.numSoSachToiDa.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblRule1
            // 
            this.lblRule1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRule1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblRule1.Location = new System.Drawing.Point(18, 167);
            this.lblRule1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRule1.Name = "lblRule1";
            this.lblRule1.Size = new System.Drawing.Size(282, 36);
            this.lblRule1.TabIndex = 3;
            this.lblRule1.Text = "Số ngày mượn";
            this.lblRule1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSoNgayMuon
            // 
            this.numSoNgayMuon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoNgayMuon.Location = new System.Drawing.Point(312, 167);
            this.numSoNgayMuon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numSoNgayMuon.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numSoNgayMuon.Name = "numSoNgayMuon";
            this.numSoNgayMuon.Size = new System.Drawing.Size(222, 34);
            this.numSoNgayMuon.TabIndex = 4;
            this.numSoNgayMuon.ThousandsSeparator = true;
            this.numSoNgayMuon.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            // 
            // lblRule2
            // 
            this.lblRule2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRule2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblRule2.Location = new System.Drawing.Point(18, 232);
            this.lblRule2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRule2.Name = "lblRule2";
            this.lblRule2.Size = new System.Drawing.Size(282, 36);
            this.lblRule2.TabIndex = 5;
            this.lblRule2.Text = "Tiền phạt / ngày";
            this.lblRule2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTienPhat
            // 
            this.numTienPhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTienPhat.Location = new System.Drawing.Point(312, 232);
            this.numTienPhat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numTienPhat.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numTienPhat.Name = "numTienPhat";
            this.numTienPhat.Size = new System.Drawing.Size(222, 34);
            this.numTienPhat.TabIndex = 6;
            this.numTienPhat.ThousandsSeparator = true;
            this.numTienPhat.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            // 
            // pnlDatabaseSettings
            // 
            this.pnlDatabaseSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDatabaseSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlDatabaseSettings.Controls.Add(this.lblDatabase);
            this.pnlDatabaseSettings.Controls.Add(this.bntSaoLuu);
            this.pnlDatabaseSettings.Controls.Add(this.bntKhoiPhuc);
            this.pnlDatabaseSettings.Location = new System.Drawing.Point(24, 498);
            this.pnlDatabaseSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDatabaseSettings.Name = "pnlDatabaseSettings";
            this.pnlDatabaseSettings.Size = new System.Drawing.Size(540, 156);
            this.pnlDatabaseSettings.TabIndex = 4;
            // 
            // lblDatabase
            // 
            this.lblDatabase.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDatabase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblDatabase.Location = new System.Drawing.Point(18, 10);
            this.lblDatabase.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(504, 48);
            this.lblDatabase.TabIndex = 0;
            this.lblDatabase.Text = "Cơ sở dữ liệu";
            this.lblDatabase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bntSaoLuu
            // 
            this.bntSaoLuu.BackColor = System.Drawing.Color.DodgerBlue;
            this.bntSaoLuu.Enabled = false;
            this.bntSaoLuu.FlatAppearance.BorderSize = 0;
            this.bntSaoLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntSaoLuu.ForeColor = System.Drawing.Color.White;
            this.bntSaoLuu.Location = new System.Drawing.Point(18, 72);
            this.bntSaoLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntSaoLuu.Name = "bntSaoLuu";
            this.bntSaoLuu.Size = new System.Drawing.Size(234, 48);
            this.bntSaoLuu.TabIndex = 1;
            this.bntSaoLuu.Text = "Sao lưu";
            this.bntSaoLuu.UseVisualStyleBackColor = false;
            // 
            // bntKhoiPhuc
            // 
            this.bntKhoiPhuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntKhoiPhuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bntKhoiPhuc.Enabled = false;
            this.bntKhoiPhuc.FlatAppearance.BorderSize = 0;
            this.bntKhoiPhuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntKhoiPhuc.ForeColor = System.Drawing.Color.White;
            this.bntKhoiPhuc.Location = new System.Drawing.Point(270, 72);
            this.bntKhoiPhuc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntKhoiPhuc.Name = "bntKhoiPhuc";
            this.bntKhoiPhuc.Size = new System.Drawing.Size(234, 48);
            this.bntKhoiPhuc.TabIndex = 2;
            this.bntKhoiPhuc.Text = "Khôi phục";
            this.bntKhoiPhuc.UseVisualStyleBackColor = false;
            // 
            // pnlSecuritySettings
            // 
            this.pnlSecuritySettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSecuritySettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlSecuritySettings.Controls.Add(this.lblSecurity);
            this.pnlSecuritySettings.Controls.Add(this.bntDoiMatKhau);
            this.pnlSecuritySettings.Controls.Add(this.bntQuanLyTaiKhoan);
            this.pnlSecuritySettings.Location = new System.Drawing.Point(582, 498);
            this.pnlSecuritySettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSecuritySettings.Name = "pnlSecuritySettings";
            this.pnlSecuritySettings.Size = new System.Drawing.Size(560, 156);
            this.pnlSecuritySettings.TabIndex = 5;
            // 
            // lblSecurity
            // 
            this.lblSecurity.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSecurity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.lblSecurity.Location = new System.Drawing.Point(18, 10);
            this.lblSecurity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSecurity.Name = "lblSecurity";
            this.lblSecurity.Size = new System.Drawing.Size(522, 48);
            this.lblSecurity.TabIndex = 0;
            this.lblSecurity.Text = "Bảo mật tài khoản";
            this.lblSecurity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bntDoiMatKhau
            // 
            this.bntDoiMatKhau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bntDoiMatKhau.Enabled = false;
            this.bntDoiMatKhau.FlatAppearance.BorderSize = 0;
            this.bntDoiMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntDoiMatKhau.ForeColor = System.Drawing.Color.White;
            this.bntDoiMatKhau.Location = new System.Drawing.Point(18, 72);
            this.bntDoiMatKhau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntDoiMatKhau.Name = "bntDoiMatKhau";
            this.bntDoiMatKhau.Size = new System.Drawing.Size(240, 48);
            this.bntDoiMatKhau.TabIndex = 1;
            this.bntDoiMatKhau.Text = "Đổi mật khẩu";
            this.bntDoiMatKhau.UseVisualStyleBackColor = false;
            // 
            // bntQuanLyTaiKhoan
            // 
            this.bntQuanLyTaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntQuanLyTaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bntQuanLyTaiKhoan.Enabled = false;
            this.bntQuanLyTaiKhoan.FlatAppearance.BorderSize = 0;
            this.bntQuanLyTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntQuanLyTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.bntQuanLyTaiKhoan.Location = new System.Drawing.Point(276, 72);
            this.bntQuanLyTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntQuanLyTaiKhoan.Name = "bntQuanLyTaiKhoan";
            this.bntQuanLyTaiKhoan.Size = new System.Drawing.Size(258, 48);
            this.bntQuanLyTaiKhoan.TabIndex = 2;
            this.bntQuanLyTaiKhoan.Text = "quản lý tài khoản";
            this.bntQuanLyTaiKhoan.UseVisualStyleBackColor = false;
            // 
            // bntGiaTriBanDau
            // 
            this.bntGiaTriBanDau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntGiaTriBanDau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bntGiaTriBanDau.FlatAppearance.BorderSize = 0;
            this.bntGiaTriBanDau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntGiaTriBanDau.ForeColor = System.Drawing.Color.White;
            this.bntGiaTriBanDau.Location = new System.Drawing.Point(702, 678);
            this.bntGiaTriBanDau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntGiaTriBanDau.Name = "bntGiaTriBanDau";
            this.bntGiaTriBanDau.Size = new System.Drawing.Size(204, 54);
            this.bntGiaTriBanDau.TabIndex = 6;
            this.bntGiaTriBanDau.Text = "Giá trị mặc định";
            this.bntGiaTriBanDau.UseVisualStyleBackColor = false;
            // 
            // bntLuu
            // 
            this.bntLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bntLuu.Enabled = false;
            this.bntLuu.FlatAppearance.BorderSize = 0;
            this.bntLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntLuu.ForeColor = System.Drawing.Color.White;
            this.bntLuu.Location = new System.Drawing.Point(924, 678);
            this.bntLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bntLuu.Name = "bntLuu";
            this.bntLuu.Size = new System.Drawing.Size(218, 54);
            this.bntLuu.TabIndex = 7;
            this.bntLuu.Text = "Lưu cài đặt";
            this.bntLuu.UseVisualStyleBackColor = false;
            // 
            // UCAdminSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(238)))));
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlLibraryInfo);
            this.Controls.Add(this.pnlBorrowSettings);
            this.Controls.Add(this.pnlDatabaseSettings);
            this.Controls.Add(this.pnlSecuritySettings);
            this.Controls.Add(this.bntGiaTriBanDau);
            this.Controls.Add(this.bntLuu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(45)))));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UCAdminSettings";
            this.Size = new System.Drawing.Size(1166, 784);
            this.pnlLibraryInfo.ResumeLayout(false);
            this.pnlLibraryInfo.PerformLayout();
            this.pnlBorrowSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSoSachToiDa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNgayMuon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienPhat)).EndInit();
            this.pnlDatabaseSettings.ResumeLayout(false);
            this.pnlSecuritySettings.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
        private Label lblTitle;
        private Panel pnlLibraryInfo;
        private Panel pnlBorrowSettings;
        private Label lblLibraryInfo;
        private Label lblInfo0;
        private TextBox txtTenThuVien;
        private Label lblInfo1;
        private TextBox txtEmail;
        private Label lblInfo2;
        private TextBox txtSDT;
        private Label lblInfo3;
        private TextBox txtDiaChi;
        private Label lblBorrowSettings;
        private Label lblRule0;
        private NumericUpDown numSoSachToiDa;
        private Label lblRule1;
        private NumericUpDown numSoNgayMuon;
        private Label lblRule2;
        private NumericUpDown numTienPhat;
        private Panel pnlDatabaseSettings;
        private Label lblDatabase;
        private Button bntSaoLuu;
        private Button bntKhoiPhuc;
        private Panel pnlSecuritySettings;
        private Label lblSecurity;
        private Button bntDoiMatKhau;
        private Button bntQuanLyTaiKhoan;
        private Button bntGiaTriBanDau;
        private Button bntLuu;
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    partial class UCAdminSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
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
            this.bntGiaTriBanDau = new System.Windows.Forms.Button();
            this.bntLuu = new System.Windows.Forms.Button();
            this.pnlLibraryInfo.SuspendLayout();
            this.pnlBorrowSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoSachToiDa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNgayMuon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienPhat)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(120)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(745, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CÀI ĐẶT HỆ THỐNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLibraryInfo
            // 
            this.pnlLibraryInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLibraryInfo.BackColor = System.Drawing.Color.White;
            this.pnlLibraryInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLibraryInfo.Controls.Add(this.lblLibraryInfo);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo0);
            this.pnlLibraryInfo.Controls.Add(this.txtTenThuVien);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo1);
            this.pnlLibraryInfo.Controls.Add(this.txtEmail);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo2);
            this.pnlLibraryInfo.Controls.Add(this.txtSDT);
            this.pnlLibraryInfo.Controls.Add(this.lblInfo3);
            this.pnlLibraryInfo.Controls.Add(this.txtDiaChi);
            this.pnlLibraryInfo.Location = new System.Drawing.Point(16, 82);
            this.pnlLibraryInfo.Name = "pnlLibraryInfo";
            this.pnlLibraryInfo.Size = new System.Drawing.Size(360, 238);
            this.pnlLibraryInfo.TabIndex = 2;
            // 
            // lblLibraryInfo
            // 
            this.lblLibraryInfo.BackColor = System.Drawing.Color.White;
            this.lblLibraryInfo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLibraryInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(120)))));
            this.lblLibraryInfo.Location = new System.Drawing.Point(12, 8);
            this.lblLibraryInfo.Name = "lblLibraryInfo";
            this.lblLibraryInfo.Size = new System.Drawing.Size(334, 32);
            this.lblLibraryInfo.TabIndex = 0;
            this.lblLibraryInfo.Text = "THÔNG TIN THƯ VIỆN";
            this.lblLibraryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInfo0
            // 
            this.lblInfo0.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo0.Location = new System.Drawing.Point(12, 51);
            this.lblInfo0.Name = "lblInfo0";
            this.lblInfo0.Size = new System.Drawing.Size(100, 25);
            this.lblInfo0.TabIndex = 1;
            this.lblInfo0.Text = "Tên thư viện";
            this.lblInfo0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTenThuVien
            // 
            this.txtTenThuVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenThuVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenThuVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenThuVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtTenThuVien.Location = new System.Drawing.Point(116, 51);
            this.txtTenThuVien.Name = "txtTenThuVien";
            this.txtTenThuVien.Size = new System.Drawing.Size(230, 24);
            this.txtTenThuVien.TabIndex = 2;
            this.txtTenThuVien.Text = "Thư viện";
            // 
            // lblInfo1
            // 
            this.lblInfo1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo1.Location = new System.Drawing.Point(12, 96);
            this.lblInfo1.Name = "lblInfo1";
            this.lblInfo1.Size = new System.Drawing.Size(100, 25);
            this.lblInfo1.TabIndex = 3;
            this.lblInfo1.Text = "Email";
            this.lblInfo1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtEmail.Location = new System.Drawing.Point(116, 96);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(230, 24);
            this.txtEmail.TabIndex = 4;
            // 
            // lblInfo2
            // 
            this.lblInfo2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo2.Location = new System.Drawing.Point(12, 141);
            this.lblInfo2.Name = "lblInfo2";
            this.lblInfo2.Size = new System.Drawing.Size(100, 25);
            this.lblInfo2.TabIndex = 5;
            this.lblInfo2.Text = "Hotline";
            this.lblInfo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSDT
            // 
            this.txtSDT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSDT.Location = new System.Drawing.Point(116, 141);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(230, 24);
            this.txtSDT.TabIndex = 6;
            // 
            // lblInfo3
            // 
            this.lblInfo3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo3.Location = new System.Drawing.Point(12, 186);
            this.lblInfo3.Name = "lblInfo3";
            this.lblInfo3.Size = new System.Drawing.Size(100, 25);
            this.lblInfo3.TabIndex = 7;
            this.lblInfo3.Text = "Địa chỉ";
            this.lblInfo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtDiaChi.Location = new System.Drawing.Point(116, 186);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(230, 24);
            this.txtDiaChi.TabIndex = 8;
            // 
            // pnlBorrowSettings
            // 
            this.pnlBorrowSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBorrowSettings.BackColor = System.Drawing.Color.White;
            this.pnlBorrowSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBorrowSettings.Controls.Add(this.lblBorrowSettings);
            this.pnlBorrowSettings.Controls.Add(this.lblRule0);
            this.pnlBorrowSettings.Controls.Add(this.numSoSachToiDa);
            this.pnlBorrowSettings.Controls.Add(this.lblRule1);
            this.pnlBorrowSettings.Controls.Add(this.numSoNgayMuon);
            this.pnlBorrowSettings.Controls.Add(this.lblRule2);
            this.pnlBorrowSettings.Controls.Add(this.numTienPhat);
            this.pnlBorrowSettings.Location = new System.Drawing.Point(388, 82);
            this.pnlBorrowSettings.Name = "pnlBorrowSettings";
            this.pnlBorrowSettings.Size = new System.Drawing.Size(373, 238);
            this.pnlBorrowSettings.TabIndex = 3;
            // 
            // lblBorrowSettings
            // 
            this.lblBorrowSettings.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBorrowSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(120)))));
            this.lblBorrowSettings.Location = new System.Drawing.Point(12, 8);
            this.lblBorrowSettings.Name = "lblBorrowSettings";
            this.lblBorrowSettings.Size = new System.Drawing.Size(344, 32);
            this.lblBorrowSettings.TabIndex = 0;
            this.lblBorrowSettings.Text = "QUY ĐỊNH MƯỢN TRẢ";
            this.lblBorrowSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRule0
            // 
            this.lblRule0.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRule0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblRule0.Location = new System.Drawing.Point(12, 67);
            this.lblRule0.Name = "lblRule0";
            this.lblRule0.Size = new System.Drawing.Size(188, 27);
            this.lblRule0.TabIndex = 1;
            this.lblRule0.Text = "Số sách tối đa";
            this.lblRule0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSoSachToiDa
            // 
            this.numSoSachToiDa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoSachToiDa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoSachToiDa.Location = new System.Drawing.Point(208, 67);
            this.numSoSachToiDa.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoSachToiDa.Name = "numSoSachToiDa";
            this.numSoSachToiDa.Size = new System.Drawing.Size(148, 24);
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
            this.lblRule1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRule1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblRule1.Location = new System.Drawing.Point(12, 117);
            this.lblRule1.Name = "lblRule1";
            this.lblRule1.Size = new System.Drawing.Size(188, 27);
            this.lblRule1.TabIndex = 3;
            this.lblRule1.Text = "Số ngày mượn";
            this.lblRule1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSoNgayMuon
            // 
            this.numSoNgayMuon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoNgayMuon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoNgayMuon.Location = new System.Drawing.Point(208, 117);
            this.numSoNgayMuon.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numSoNgayMuon.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoNgayMuon.Name = "numSoNgayMuon";
            this.numSoNgayMuon.Size = new System.Drawing.Size(148, 24);
            this.numSoNgayMuon.TabIndex = 4;
            this.numSoNgayMuon.ThousandsSeparator = true;
            this.numSoNgayMuon.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // lblRule2
            // 
            this.lblRule2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRule2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblRule2.Location = new System.Drawing.Point(12, 167);
            this.lblRule2.Name = "lblRule2";
            this.lblRule2.Size = new System.Drawing.Size(188, 27);
            this.lblRule2.TabIndex = 5;
            this.lblRule2.Text = "Tiền phạt / ngày";
            this.lblRule2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTienPhat
            // 
            this.numTienPhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTienPhat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numTienPhat.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numTienPhat.Location = new System.Drawing.Point(208, 167);
            this.numTienPhat.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numTienPhat.Name = "numTienPhat";
            this.numTienPhat.Size = new System.Drawing.Size(148, 24);
            this.numTienPhat.TabIndex = 6;
            this.numTienPhat.ThousandsSeparator = true;
            this.numTienPhat.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // bntGiaTriBanDau
            // 
            this.bntGiaTriBanDau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntGiaTriBanDau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.bntGiaTriBanDau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bntGiaTriBanDau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.bntGiaTriBanDau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntGiaTriBanDau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bntGiaTriBanDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(120)))));
            this.bntGiaTriBanDau.Location = new System.Drawing.Point(468, 345);
            this.bntGiaTriBanDau.Name = "bntGiaTriBanDau";
            this.bntGiaTriBanDau.Size = new System.Drawing.Size(136, 38);
            this.bntGiaTriBanDau.TabIndex = 6;
            this.bntGiaTriBanDau.Text = "Giá trị mặc định";
            this.bntGiaTriBanDau.UseVisualStyleBackColor = false;
            this.bntGiaTriBanDau.Click += new System.EventHandler(this.bntGiaTriBanDau_Click);
            // 
            // bntLuu
            // 
            this.bntLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(91)))), ((int)(((byte)(160)))));
            this.bntLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bntLuu.FlatAppearance.BorderSize = 0;
            this.bntLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntLuu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bntLuu.ForeColor = System.Drawing.Color.White;
            this.bntLuu.Location = new System.Drawing.Point(616, 345);
            this.bntLuu.Name = "bntLuu";
            this.bntLuu.Size = new System.Drawing.Size(145, 38);
            this.bntLuu.TabIndex = 7;
            this.bntLuu.Text = "Lưu cài đặt";
            this.bntLuu.UseVisualStyleBackColor = false;
            this.bntLuu.Click += new System.EventHandler(this.bntLuu_Click);
            // 
            // UCAdminSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlLibraryInfo);
            this.Controls.Add(this.pnlBorrowSettings);
            this.Controls.Add(this.bntGiaTriBanDau);
            this.Controls.Add(this.bntLuu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.Name = "UCAdminSettings";
            this.Size = new System.Drawing.Size(777, 523);
            this.Load += new System.EventHandler(this.UCAdminSettings_Load);
            this.pnlLibraryInfo.ResumeLayout(false);
            this.pnlLibraryInfo.PerformLayout();
            this.pnlBorrowSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSoSachToiDa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNgayMuon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienPhat)).EndInit();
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
        private Button bntGiaTriBanDau;
        private Button bntLuu;
    }
}

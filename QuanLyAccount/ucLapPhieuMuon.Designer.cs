
namespace QuanLyThuVien
{
    partial class ucLapPhieuMuon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.cboTenSach = new System.Windows.Forms.ComboBox();
            this.dgvDSSach = new System.Windows.Forms.DataGridView();
            this.txtSLSachCon = new System.Windows.Forms.TextBox();
            this.label_SL = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboMaDG = new System.Windows.Forms.ComboBox();
            this.txtSoCuon = new System.Windows.Forms.TextBox();
            this.labelSoCuon = new System.Windows.Forms.Label();
            this.labelMaSach = new System.Windows.Forms.Label();
            this.btnThemSach = new System.Windows.Forms.Button();
            this.btnLapPM = new System.Windows.Forms.Button();
            this.dtHanTra = new System.Windows.Forms.DateTimePicker();
            this.dtNgayMuon = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaSach = new System.Windows.Forms.TextBox();

            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.pnlChonSach = new System.Windows.Forms.Panel();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            //this.lblTieuDe = new System.Windows.Forms.Label();
            //this.lblMoTa = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblChonSach = new System.Windows.Forms.Label();
            this.lblDanhSach = new System.Windows.Forms.Label();
            //this.lblDonVi = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDSSach)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            this.pnlChonSach.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            this.SuspendLayout();

            // pnlThongTin
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTin.Location = new System.Drawing.Point(10, 10);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(1036, 145);
            this.pnlThongTin.TabIndex = 0;

            // lblThongTin
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.lblThongTin.Location = new System.Drawing.Point(18, 12);
            this.lblThongTin.Text = "THÔNG TIN PHIẾU MƯỢN";

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label1.Location = new System.Drawing.Point(20, 55);
            this.label1.Name = "label1";
            this.label1.Text = "Độc giả";

            // cboMaDG
            this.cboMaDG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaDG.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboMaDG.Location = new System.Drawing.Point(20, 82);
            this.cboMaDG.Name = "cboMaDG";
            this.cboMaDG.Size = new System.Drawing.Size(290, 28);
            this.cboMaDG.TabIndex = 34;
            this.cboMaDG.SelectionChangeCommitted += new System.EventHandler(this.cboMaDG_SelectionChangeCommitted);

            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label4.Location = new System.Drawing.Point(355, 55);
            this.label4.Name = "label4";
            this.label4.Text = "Ngày mượn";

            // dtNgayMuon
            this.dtNgayMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtNgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgayMuon.Location = new System.Drawing.Point(355, 82);
            this.dtNgayMuon.Name = "dtNgayMuon";
            this.dtNgayMuon.Size = new System.Drawing.Size(230, 23);
            this.dtNgayMuon.TabIndex = 27;
            this.dtNgayMuon.ValueChanged += new System.EventHandler(this.dtNgayMuon_ValueChanged);

            // label5
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label5.Location = new System.Drawing.Point(635, 55);
            this.label5.Name = "label5";
            this.label5.Text = "Hạn trả";

            // dtHanTra
            this.dtHanTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtHanTra.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtHanTra.Location = new System.Drawing.Point(635, 82);
            this.dtHanTra.Name = "dtHanTra";
            this.dtHanTra.Size = new System.Drawing.Size(230, 23);
            this.dtHanTra.TabIndex = 28;

            this.pnlThongTin.Controls.Add(this.lblThongTin);
            this.pnlThongTin.Controls.Add(this.label1);
            this.pnlThongTin.Controls.Add(this.cboMaDG);
            this.pnlThongTin.Controls.Add(this.label4);
            this.pnlThongTin.Controls.Add(this.dtNgayMuon);
            this.pnlThongTin.Controls.Add(this.label5);
            this.pnlThongTin.Controls.Add(this.dtHanTra);

            // pnlChonSach
            this.pnlChonSach.BackColor = System.Drawing.Color.White;
            this.pnlChonSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChonSach.Location = new System.Drawing.Point(10, 165);
            this.pnlChonSach.Name = "pnlChonSach";
            this.pnlChonSach.Size = new System.Drawing.Size(1036, 150);
            this.pnlChonSach.TabIndex = 1;

            // lblChonSach
            this.lblChonSach.AutoSize = true;
            this.lblChonSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblChonSach.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.lblChonSach.Location = new System.Drawing.Point(18, 12);
            this.lblChonSach.Text = "CHỌN SÁCH";

            // labelMaSach
            this.labelMaSach.AutoSize = true;
            this.labelMaSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.labelMaSach.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.labelMaSach.Location = new System.Drawing.Point(20, 52);
            this.labelMaSach.Text = "Mã sách";

            // txtMaSach
            this.txtMaSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtMaSach.Location = new System.Drawing.Point(20, 78);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.ReadOnly = true;
            this.txtMaSach.Size = new System.Drawing.Size(160, 23);
            this.txtMaSach.TabIndex = 42;

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label2.Location = new System.Drawing.Point(205, 52);
            this.label2.Name = "label2";
            this.label2.Text = "Tên sách";

            // cboTenSach
            this.cboTenSach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTenSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboTenSach.FormattingEnabled = true;
            this.cboTenSach.Location = new System.Drawing.Point(205, 77);
            this.cboTenSach.Name = "cboTenSach";
            this.cboTenSach.Size = new System.Drawing.Size(270, 28);
            this.cboTenSach.TabIndex = 39;

            // label_SL
            this.label_SL.AutoSize = true;
            this.label_SL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label_SL.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label_SL.Location = new System.Drawing.Point(500, 52);
            this.label_SL.Name = "label_SL";
            this.label_SL.Text = "Số lượng còn";

            // txtSLSachCon
            this.txtSLSachCon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.txtSLSachCon.ForeColor = System.Drawing.Color.FromArgb(25, 145, 105);
            this.txtSLSachCon.Location = new System.Drawing.Point(500, 78);
            this.txtSLSachCon.Name = "txtSLSachCon";
            this.txtSLSachCon.ReadOnly = true;
            this.txtSLSachCon.Size = new System.Drawing.Size(110, 23);
            this.txtSLSachCon.TabIndex = 37;

            // labelSoCuon
            this.labelSoCuon.AutoSize = true;
            this.labelSoCuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.labelSoCuon.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.labelSoCuon.Location = new System.Drawing.Point(635, 52);
            this.labelSoCuon.Name = "labelSoCuon";
            this.labelSoCuon.Text = "Số cuốn";

            // txtSoCuon
            this.txtSoCuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtSoCuon.Location = new System.Drawing.Point(635, 78);
            this.txtSoCuon.Name = "txtSoCuon";
            this.txtSoCuon.Size = new System.Drawing.Size(110, 23);
            this.txtSoCuon.TabIndex = 33;

            // btnThemSach
            this.btnThemSach.BackColor = System.Drawing.Color.FromArgb(238, 245, 253);
            this.btnThemSach.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnThemSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnThemSach.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.btnThemSach.Location = new System.Drawing.Point(790, 72);
            this.btnThemSach.Name = "btnThemSach";
            this.btnThemSach.Size = new System.Drawing.Size(190, 40);
            this.btnThemSach.TabIndex = 30;
            this.btnThemSach.Text = "+  Thêm sách";
            this.btnThemSach.UseVisualStyleBackColor = false;
            this.btnThemSach.Click += new System.EventHandler(this.btnThemSach_Click);

            this.pnlChonSach.Controls.Add(this.lblChonSach);
            this.pnlChonSach.Controls.Add(this.labelMaSach);
            this.pnlChonSach.Controls.Add(this.txtMaSach);
            this.pnlChonSach.Controls.Add(this.label2);
            this.pnlChonSach.Controls.Add(this.cboTenSach);
            this.pnlChonSach.Controls.Add(this.label_SL);
            this.pnlChonSach.Controls.Add(this.txtSLSachCon);
            this.pnlChonSach.Controls.Add(this.labelSoCuon);
            this.pnlChonSach.Controls.Add(this.txtSoCuon);
            this.pnlChonSach.Controls.Add(this.btnThemSach);

            // pnlDanhSach
            this.pnlDanhSach.BackColor = System.Drawing.Color.White;
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDanhSach.Location = new System.Drawing.Point(10, 325);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1036, 230);
            this.pnlDanhSach.TabIndex = 2;

            // lblDanhSach
            this.lblDanhSach.AutoSize = true;
            this.lblDanhSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.lblDanhSach.Location = new System.Drawing.Point(15, 10);
            this.lblDanhSach.Text = "DANH SÁCH SÁCH MƯỢN";

            // dgvDSSach
            this.dgvDSSach.AllowUserToAddRows = false;
            this.dgvDSSach.AllowUserToDeleteRows = false;
            this.dgvDSSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDSSach.BackgroundColor = System.Drawing.Color.White;
            this.dgvDSSach.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDSSach.ColumnHeadersHeight = 38;
            this.dgvDSSach.EnableHeadersVisualStyles = false;
            this.dgvDSSach.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.dgvDSSach.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDSSach.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDSSach.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvDSSach.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(215, 232, 250);
            this.dgvDSSach.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 50, 70);
            this.dgvDSSach.Location = new System.Drawing.Point(12, 42);
            this.dgvDSSach.Name = "dgvDSSach";
            this.dgvDSSach.ReadOnly = true;
            this.dgvDSSach.RowHeadersWidth = 45;
            this.dgvDSSach.RowTemplate.Height = 30;
            this.dgvDSSach.Size = new System.Drawing.Size(1008, 175);
            this.dgvDSSach.TabIndex = 38;
            this.dgvDSSach.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSSach_RowEnter);

            this.pnlDanhSach.Controls.Add(this.lblDanhSach);
            this.pnlDanhSach.Controls.Add(this.dgvDSSach);

            // btnLapPM
            this.btnLapPM.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLapPM.BackColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnLapPM.FlatAppearance.BorderSize = 0;
            this.btnLapPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnLapPM.ForeColor = System.Drawing.Color.White;
            this.btnLapPM.Location = new System.Drawing.Point(390, 565);
            this.btnLapPM.Name = "btnLapPM";
            this.btnLapPM.Size = new System.Drawing.Size(280, 43);
            this.btnLapPM.TabIndex = 29;
            this.btnLapPM.Text = "LẬP PHIẾU MƯỢN";
            this.btnLapPM.UseVisualStyleBackColor = false;
            this.btnLapPM.Click += new System.EventHandler(this.btnLapPM_Click);

            // ucLapPhieuMuon
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlChonSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.btnLapPM);
            this.Name = "ucLapPhieuMuon";
            this.Size = new System.Drawing.Size(1056, 622);
            this.Load += new System.EventHandler(this.FrmLapPhieuMuon_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvDSSach)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            this.pnlChonSach.ResumeLayout(false);
            this.pnlChonSach.PerformLayout();
            this.pnlDanhSach.ResumeLayout(false);
            this.pnlDanhSach.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox cboTenSach;
        private System.Windows.Forms.DataGridView dgvDSSach;
        private System.Windows.Forms.TextBox txtSLSachCon;
        private System.Windows.Forms.Label label_SL;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboMaDG;
        private System.Windows.Forms.TextBox txtSoCuon;
        private System.Windows.Forms.Label labelSoCuon;
        private System.Windows.Forms.Label labelMaSach;
        private System.Windows.Forms.Button btnThemSach;
        private System.Windows.Forms.Button btnLapPM;
        private System.Windows.Forms.DateTimePicker dtHanTra;
        private System.Windows.Forms.DateTimePicker dtNgayMuon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaSach;

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Panel pnlChonSach;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblChonSach;
        private System.Windows.Forms.Label lblDanhSach;
    }
}

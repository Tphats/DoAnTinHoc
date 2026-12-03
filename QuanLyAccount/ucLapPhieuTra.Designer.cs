
namespace QuanLyThuVien
{
    partial class ucLapPhieuTra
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bnt_XemDSPM = new System.Windows.Forms.Button();
            this.dgvDSPM = new System.Windows.Forms.DataGridView();
            this.cboDG = new System.Windows.Forms.ComboBox();
            this.btnXemTP = new System.Windows.Forms.Button();
            this.txtTienDaDong = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTienPhat = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnLapPT = new System.Windows.Forms.Button();
            this.dtHanTra = new System.Windows.Forms.DateTimePicker();
            this.dtNgayTra = new System.Windows.Forms.DateTimePicker();
            this.txtMaPM = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTienPhat = new System.Windows.Forms.Panel();
            this.lblTienPhat = new System.Windows.Forms.Label();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.lblDanhSach = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSPM)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            this.pnlTienPhat.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // bnt_XemDSPM
            // 
            this.bnt_XemDSPM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.bnt_XemDSPM.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(190)))));
            this.bnt_XemDSPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bnt_XemDSPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.bnt_XemDSPM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.bnt_XemDSPM.Location = new System.Drawing.Point(20, 120);
            this.bnt_XemDSPM.Name = "bnt_XemDSPM";
            this.bnt_XemDSPM.Size = new System.Drawing.Size(250, 30);
            this.bnt_XemDSPM.TabIndex = 46;
            this.bnt_XemDSPM.Text = "Xem danh sách phiếu mượn";
            this.bnt_XemDSPM.UseVisualStyleBackColor = false;
            this.bnt_XemDSPM.Click += new System.EventHandler(this.bnt_XemDSPM_Click);
            // 
            // dgvDSPM
            // 
            this.dgvDSPM.AllowUserToAddRows = false;
            this.dgvDSPM.AllowUserToDeleteRows = false;
            this.dgvDSPM.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDSPM.BackgroundColor = System.Drawing.Color.White;
            this.dgvDSPM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDSPM.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDSPM.ColumnHeadersHeight = 38;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(232)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDSPM.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDSPM.EnableHeadersVisualStyles = false;
            this.dgvDSPM.Location = new System.Drawing.Point(12, 42);
            this.dgvDSPM.Name = "dgvDSPM";
            this.dgvDSPM.ReadOnly = true;
            this.dgvDSPM.RowHeadersWidth = 45;
            this.dgvDSPM.RowTemplate.Height = 30;
            this.dgvDSPM.Size = new System.Drawing.Size(1008, 245);
            this.dgvDSPM.TabIndex = 45;
            this.dgvDSPM.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSPM_RowEnter);
            // 
            // cboDG
            // 
            this.cboDG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDG.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboDG.FormattingEnabled = true;
            this.cboDG.Location = new System.Drawing.Point(20, 82);
            this.cboDG.Name = "cboDG";
            this.cboDG.Size = new System.Drawing.Size(250, 28);
            this.cboDG.TabIndex = 44;
            // 
            // btnXemTP
            // 
            this.btnXemTP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.btnXemTP.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(190)))));
            this.btnXemTP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnXemTP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnXemTP.Location = new System.Drawing.Point(230, 70);
            this.btnXemTP.Name = "btnXemTP";
            this.btnXemTP.Size = new System.Drawing.Size(150, 35);
            this.btnXemTP.TabIndex = 43;
            this.btnXemTP.Text = "Xem tiền phạt";
            this.btnXemTP.UseVisualStyleBackColor = false;
            this.btnXemTP.Click += new System.EventHandler(this.btnXemTP_Click);
            // 
            // txtTienDaDong
            // 
            this.txtTienDaDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.txtTienDaDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(145)))), ((int)(((byte)(105)))));
            this.txtTienDaDong.Location = new System.Drawing.Point(430, 75);
            this.txtTienDaDong.Name = "txtTienDaDong";
            this.txtTienDaDong.ReadOnly = true;
            this.txtTienDaDong.Size = new System.Drawing.Size(200, 26);
            this.txtTienDaDong.TabIndex = 42;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label7.Location = new System.Drawing.Point(430, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 18);
            this.label7.TabIndex = 44;
            this.label7.Text = "Số tiền đã đóng";
            // 
            // txtTienPhat
            // 
            this.txtTienPhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.txtTienPhat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.txtTienPhat.Location = new System.Drawing.Point(20, 75);
            this.txtTienPhat.Name = "txtTienPhat";
            this.txtTienPhat.ReadOnly = true;
            this.txtTienPhat.Size = new System.Drawing.Size(190, 26);
            this.txtTienPhat.TabIndex = 40;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label6.Location = new System.Drawing.Point(20, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 18);
            this.label6.TabIndex = 1;
            this.label6.Text = "Tiền phạt";
            // 
            // btnLapPT
            // 
            this.btnLapPT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(190)))));
            this.btnLapPT.FlatAppearance.BorderSize = 0;
            this.btnLapPT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnLapPT.ForeColor = System.Drawing.Color.White;
            this.btnLapPT.Location = new System.Drawing.Point(700, 65);
            this.btnLapPT.Name = "btnLapPT";
            this.btnLapPT.Size = new System.Drawing.Size(280, 43);
            this.btnLapPT.TabIndex = 38;
            this.btnLapPT.Text = "LẬP PHIẾU TRẢ";
            this.btnLapPT.UseVisualStyleBackColor = false;
            this.btnLapPT.Click += new System.EventHandler(this.btnLapPT_Click);
            // 
            // dtHanTra
            // 
            this.dtHanTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtHanTra.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtHanTra.Location = new System.Drawing.Point(760, 82);
            this.dtHanTra.Name = "dtHanTra";
            this.dtHanTra.Size = new System.Drawing.Size(220, 26);
            this.dtHanTra.TabIndex = 37;
            // 
            // dtNgayTra
            // 
            this.dtNgayTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtNgayTra.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgayTra.Location = new System.Drawing.Point(520, 82);
            this.dtNgayTra.Name = "dtNgayTra";
            this.dtNgayTra.Size = new System.Drawing.Size(200, 26);
            this.dtNgayTra.TabIndex = 36;
            // 
            // txtMaPM
            // 
            this.txtMaPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtMaPM.Location = new System.Drawing.Point(310, 82);
            this.txtMaPM.Name = "txtMaPM";
            this.txtMaPM.ReadOnly = true;
            this.txtMaPM.Size = new System.Drawing.Size(170, 26);
            this.txtMaPM.TabIndex = 35;
            this.txtMaPM.TextChanged += new System.EventHandler(this.txtMaPM_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label5.Location = new System.Drawing.Point(760, 55);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 18);
            this.label5.TabIndex = 49;
            this.label5.Text = "Hạn trả";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label4.Location = new System.Drawing.Point(520, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 18);
            this.label4.TabIndex = 48;
            this.label4.Text = "Ngày trả";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label2.Location = new System.Drawing.Point(20, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên độc giả";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(80)))));
            this.label1.Location = new System.Drawing.Point(310, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 18);
            this.label1.TabIndex = 47;
            this.label1.Text = "Mã phiếu mượn";
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTin.Controls.Add(this.lblThongTin);
            this.pnlThongTin.Controls.Add(this.label2);
            this.pnlThongTin.Controls.Add(this.cboDG);
            this.pnlThongTin.Controls.Add(this.bnt_XemDSPM);
            this.pnlThongTin.Controls.Add(this.label1);
            this.pnlThongTin.Controls.Add(this.txtMaPM);
            this.pnlThongTin.Controls.Add(this.label4);
            this.pnlThongTin.Controls.Add(this.dtNgayTra);
            this.pnlThongTin.Controls.Add(this.label5);
            this.pnlThongTin.Controls.Add(this.dtHanTra);
            this.pnlThongTin.Location = new System.Drawing.Point(10, 10);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(1036, 160);
            this.pnlThongTin.TabIndex = 0;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblThongTin.Location = new System.Drawing.Point(18, 12);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(237, 24);
            this.lblThongTin.TabIndex = 0;
            this.lblThongTin.Text = "THÔNG TIN PHIẾU TRẢ";
            // 
            // pnlTienPhat
            // 
            this.pnlTienPhat.BackColor = System.Drawing.Color.White;
            this.pnlTienPhat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTienPhat.Controls.Add(this.lblTienPhat);
            this.pnlTienPhat.Controls.Add(this.label6);
            this.pnlTienPhat.Controls.Add(this.txtTienPhat);
            this.pnlTienPhat.Controls.Add(this.btnXemTP);
            this.pnlTienPhat.Controls.Add(this.label7);
            this.pnlTienPhat.Controls.Add(this.txtTienDaDong);
            this.pnlTienPhat.Controls.Add(this.btnLapPT);
            this.pnlTienPhat.Location = new System.Drawing.Point(10, 180);
            this.pnlTienPhat.Name = "pnlTienPhat";
            this.pnlTienPhat.Size = new System.Drawing.Size(1036, 120);
            this.pnlTienPhat.TabIndex = 1;
            // 
            // lblTienPhat
            // 
            this.lblTienPhat.AutoSize = true;
            this.lblTienPhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTienPhat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblTienPhat.Location = new System.Drawing.Point(18, 10);
            this.lblTienPhat.Name = "lblTienPhat";
            this.lblTienPhat.Size = new System.Drawing.Size(237, 24);
            this.lblTienPhat.TabIndex = 0;
            this.lblTienPhat.Text = "THÔNG TIN TIỀN PHẠT";
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDanhSach.BackColor = System.Drawing.Color.White;
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDanhSach.Controls.Add(this.lblDanhSach);
            this.pnlDanhSach.Controls.Add(this.dgvDSPM);
            this.pnlDanhSach.Location = new System.Drawing.Point(10, 310);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1036, 300);
            this.pnlDanhSach.TabIndex = 2;
            // 
            // lblDanhSach
            // 
            this.lblDanhSach.AutoSize = true;
            this.lblDanhSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblDanhSach.Location = new System.Drawing.Point(15, 10);
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.Size = new System.Drawing.Size(265, 24);
            this.lblDanhSach.TabIndex = 0;
            this.lblDanhSach.Text = "DANH SÁCH PHIẾU MƯỢN";
            // 
            // ucLapPhieuTra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlTienPhat);
            this.Controls.Add(this.pnlThongTin);
            this.Name = "ucLapPhieuTra";
            this.Size = new System.Drawing.Size(1056, 622);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSPM)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            this.pnlTienPhat.ResumeLayout(false);
            this.pnlTienPhat.PerformLayout();
            this.pnlDanhSach.ResumeLayout(false);
            this.pnlDanhSach.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bnt_XemDSPM;
        private System.Windows.Forms.DataGridView dgvDSPM;
        private System.Windows.Forms.ComboBox cboDG;
        private System.Windows.Forms.Button btnXemTP;
        private System.Windows.Forms.TextBox txtTienDaDong;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTienPhat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLapPT;
        private System.Windows.Forms.DateTimePicker dtHanTra;
        private System.Windows.Forms.DateTimePicker dtNgayTra;
        private System.Windows.Forms.TextBox txtMaPM;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Panel pnlTienPhat;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTienPhat;
        private System.Windows.Forms.Label lblDanhSach;
    }
}

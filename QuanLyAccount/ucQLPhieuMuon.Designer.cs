
namespace QuanLyThuVien
{
    partial class ucQLPhieuMuon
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lab_MaDG_Search = new System.Windows.Forms.Label();
            this.cboMaDG_Search = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQuaHan = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDangMuon = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSoLuongPM = new System.Windows.Forms.TextBox();

            this.panel2 = new System.Windows.Forms.Panel();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnXemDS = new System.Windows.Forms.Button();
            this.txtMaDG = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboMaPM = new System.Windows.Forms.ComboBox();
            this.btnChiTiet = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();

            this.dgvPM = new System.Windows.Forms.DataGridView();
            this.timerLoadTQ = new System.Windows.Forms.Timer(this.components);

            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPM)).BeginInit();
            this.SuspendLayout();

            // panel1 - Thống kê và tìm kiếm
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtSoLuongPM);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtDangMuon);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtQuaHan);
            this.panel1.Controls.Add(this.lab_MaDG_Search);
            this.panel1.Controls.Add(this.cboMaDG_Search);
            this.panel1.Controls.Add(this.btnTim);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(8, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1040, 90);
            this.panel1.TabIndex = 0;

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(20, 12);
            this.label1.Text = "Tổng phiếu";

            // txtSoLuongPM
            this.txtSoLuongPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.txtSoLuongPM.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.txtSoLuongPM.Location = new System.Drawing.Point(20, 35);
            this.txtSoLuongPM.Name = "txtSoLuongPM";
            this.txtSoLuongPM.ReadOnly = true;
            this.txtSoLuongPM.Size = new System.Drawing.Size(100, 32);
            this.txtSoLuongPM.TabIndex = 0;

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(145, 12);
            this.label2.Text = "Đang mượn";

            // txtDangMuon
            this.txtDangMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.txtDangMuon.ForeColor = System.Drawing.Color.FromArgb(25, 145, 105);
            this.txtDangMuon.Location = new System.Drawing.Point(145, 35);
            this.txtDangMuon.Name = "txtDangMuon";
            this.txtDangMuon.ReadOnly = true;
            this.txtDangMuon.Size = new System.Drawing.Size(100, 32);
            this.txtDangMuon.TabIndex = 2;

            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(270, 12);
            this.label3.Text = "Quá hạn";

            // txtQuaHan
            this.txtQuaHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.txtQuaHan.ForeColor = System.Drawing.Color.FromArgb(210, 75, 75);
            this.txtQuaHan.Location = new System.Drawing.Point(270, 35);
            this.txtQuaHan.Name = "txtQuaHan";
            this.txtQuaHan.ReadOnly = true;
            this.txtQuaHan.Size = new System.Drawing.Size(100, 32);
            this.txtQuaHan.TabIndex = 4;

            // lab_MaDG_Search
            this.lab_MaDG_Search.AutoSize = true;
            this.lab_MaDG_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lab_MaDG_Search.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.lab_MaDG_Search.Location = new System.Drawing.Point(540, 12);
            this.lab_MaDG_Search.Name = "lab_MaDG_Search";
            this.lab_MaDG_Search.Text = "Tìm theo độc giả";

            // cboMaDG_Search
            this.cboMaDG_Search.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaDG_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboMaDG_Search.Location = new System.Drawing.Point(540, 38);
            this.cboMaDG_Search.Name = "cboMaDG_Search";
            this.cboMaDG_Search.Size = new System.Drawing.Size(270, 28);
            this.cboMaDG_Search.TabIndex = 17;

            // btnTim
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(825, 35);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(145, 34);
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            // panel2 - Thông tin và thao tác
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.cboMaPM);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txtMaDG);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.cboTrangThai);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txtMaSach);
            this.panel2.Controls.Add(this.btnXemDS);
            this.panel2.Controls.Add(this.btnXoa);
            this.panel2.Controls.Add(this.btnChiTiet);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(8, 98);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1040, 125);
            this.panel2.TabIndex = 1;

            // label5
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label5.Location = new System.Drawing.Point(20, 12);
            this.label5.Text = "Mã phiếu mượn";

            // cboMaPM
            this.cboMaPM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.cboMaPM.Location = new System.Drawing.Point(150, 8);
            this.cboMaPM.Name = "cboMaPM";
            this.cboMaPM.Size = new System.Drawing.Size(200, 26);
            this.cboMaPM.TabIndex = 13;
            this.cboMaPM.SelectionChangeCommitted += new System.EventHandler(this.cboMaPM_SelectionChangeCommitted);

            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label4.Location = new System.Drawing.Point(20, 48);
            this.label4.Text = "Mã độc giả";

            // txtMaDG
            this.txtMaDG.Location = new System.Drawing.Point(150, 44);
            this.txtMaDG.Name = "txtMaDG";
            this.txtMaDG.ReadOnly = true;
            this.txtMaDG.Size = new System.Drawing.Size(200, 22);
            this.txtMaDG.TabIndex = 18;

            // label6
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label6.Location = new System.Drawing.Point(20, 82);
            this.label6.Text = "Trạng thái";

            // cboTrangThai
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.cboTrangThai.Items.AddRange(new object[] {
                "Đang mượn", "Đã Trả", "Quá Hạn"
            });
            this.cboTrangThai.Location = new System.Drawing.Point(150, 78);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(200, 26);
            this.cboTrangThai.TabIndex = 8;

            // label9
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label9.Location = new System.Drawing.Point(390, 12);
            this.label9.Text = "Mã sách";

            // txtMaSach
            this.txtMaSach.Location = new System.Drawing.Point(470, 8);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.ReadOnly = true;
            this.txtMaSach.Size = new System.Drawing.Size(160, 22);
            this.txtMaSach.TabIndex = 23;

            // btnXemDS
            this.btnXemDS.BackColor = System.Drawing.Color.FromArgb(238, 245, 253);
            this.btnXemDS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemDS.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnXemDS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnXemDS.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.btnXemDS.Location = new System.Drawing.Point(690, 12);
            this.btnXemDS.Name = "btnXemDS";
            this.btnXemDS.Size = new System.Drawing.Size(280, 32);
            this.btnXemDS.Text = "Xem danh sách phiếu";
            this.btnXemDS.UseVisualStyleBackColor = false;
            this.btnXemDS.Click += new System.EventHandler(this.btnXemDS_Click);

            // btnXoa
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 75, 75);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(690, 62);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(130, 38);
            this.btnXoa.Text = "Xóa phiếu";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // btnChiTiet
            this.btnChiTiet.BackColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnChiTiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChiTiet.FlatAppearance.BorderSize = 0;
            this.btnChiTiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnChiTiet.ForeColor = System.Drawing.Color.White;
            this.btnChiTiet.Location = new System.Drawing.Point(840, 62);
            this.btnChiTiet.Name = "btnChiTiet";
            this.btnChiTiet.Size = new System.Drawing.Size(130, 38);
            this.btnChiTiet.Text = "Chi tiết phiếu";
            this.btnChiTiet.UseVisualStyleBackColor = false;
            this.btnChiTiet.Click += new System.EventHandler(this.btnChiTiet_Click);

            // dgvPM
            this.dgvPM.AllowUserToAddRows = false;
            this.dgvPM.AllowUserToDeleteRows = false;
            this.dgvPM.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPM.BackgroundColor = System.Drawing.Color.White;
            this.dgvPM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPM.ColumnHeadersHeight = 40;
            this.dgvPM.EnableHeadersVisualStyles = false;
            this.dgvPM.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.dgvPM.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPM.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.dgvPM.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPM.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(215, 232, 250);
            this.dgvPM.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 50, 70);
            this.dgvPM.Location = new System.Drawing.Point(8, 231);
            this.dgvPM.Name = "dgvPM";
            this.dgvPM.ReadOnly = true;
            this.dgvPM.RowHeadersWidth = 45;
            this.dgvPM.RowTemplate.Height = 32;
            this.dgvPM.Size = new System.Drawing.Size(1040, 325);
            this.dgvPM.TabIndex = 2;
            this.dgvPM.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPM_RowEnter);

            // timerLoadTQ
            this.timerLoadTQ.Interval = 1000;
            this.timerLoadTQ.Tick += new System.EventHandler(this.timerLoadTQ_Tick);

            // ucQLPhieuMuon
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.Controls.Add(this.dgvPM);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ucQLPhieuMuon";
            this.Size = new System.Drawing.Size(1056, 564);
            this.Load += new System.EventHandler(this.ucQLPhieuMuon_Load);

            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPM)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQuaHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDangMuon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSoLuongPM;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.DataGridView dgvPM;
        private System.Windows.Forms.Button btnChiTiet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.ComboBox cboMaPM;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtMaDG;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboMaDG_Search;
        private System.Windows.Forms.Label lab_MaDG_Search;
        private System.Windows.Forms.Button btnXemDS;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Timer timerLoadTQ;
    }
}

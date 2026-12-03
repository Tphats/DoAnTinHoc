
namespace QuanLyThuVien
{
    partial class ucQLPhieuTra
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnXemDS = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboMaPM = new System.Windows.Forms.ComboBox();
            this.btnChiTiet = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.conboBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.txtMaPT = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();

            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cboTenDG = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQuaHan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDangMuon = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSoLuongPM = new System.Windows.Forms.TextBox();

            this.dgvPT = new System.Windows.Forms.DataGridView();

            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPT)).BeginInit();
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
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cboTenDG);
            this.panel1.Controls.Add(this.btnTimKiem);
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
            this.label2.Text = "Đúng hạn";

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

            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label4.Location = new System.Drawing.Point(540, 12);
            this.label4.Text = "Tìm theo độc giả";

            // cboTenDG
            this.cboTenDG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTenDG.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboTenDG.Location = new System.Drawing.Point(540, 38);
            this.cboTenDG.Name = "cboTenDG";
            this.cboTenDG.Size = new System.Drawing.Size(270, 28);
            this.cboTenDG.TabIndex = 15;

            // btnTimKiem
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(825, 35);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(145, 34);
            this.btnTimKiem.TabIndex = 15;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;

            // panel2 - Thông tin và thao tác
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.cboMaPM);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txtMaPT);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.conboBoxTrangThai);
            this.panel2.Controls.Add(this.btnXemDS);
            this.panel2.Controls.Add(this.btnXoa);
            this.panel2.Controls.Add(this.btnChiTiet);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(8, 98);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1040, 125);
            this.panel2.TabIndex = 1;

            // label6
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label6.Location = new System.Drawing.Point(20, 12);
            this.label6.Text = "Mã phiếu mượn";

            // cboMaPM
            this.cboMaPM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.cboMaPM.Location = new System.Drawing.Point(150, 8);
            this.cboMaPM.Name = "cboMaPM";
            this.cboMaPM.Size = new System.Drawing.Size(200, 26);
            this.cboMaPM.TabIndex = 13;

            // label5
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label5.Location = new System.Drawing.Point(20, 48);
            this.label5.Text = "Mã phiếu trả";

            // txtMaPT
            this.txtMaPT.Location = new System.Drawing.Point(150, 44);
            this.txtMaPT.Name = "txtMaPT";
            this.txtMaPT.ReadOnly = true;
            this.txtMaPT.Size = new System.Drawing.Size(200, 22);
            this.txtMaPT.TabIndex = 7;

            // label7
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(55, 65, 80);
            this.label7.Location = new System.Drawing.Point(20, 82);
            this.label7.Text = "Trạng thái";

            // conboBoxTrangThai
            this.conboBoxTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.conboBoxTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.conboBoxTrangThai.Items.AddRange(new object[] {
                "Đang mượn", "Đã Trả", "Quá Hạn"
            });
            this.conboBoxTrangThai.Location = new System.Drawing.Point(150, 78);
            this.conboBoxTrangThai.Name = "conboBoxTrangThai";
            this.conboBoxTrangThai.Size = new System.Drawing.Size(200, 26);
            this.conboBoxTrangThai.TabIndex = 8;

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

            // dgvPT
            this.dgvPT.AllowUserToAddRows = false;
            this.dgvPT.AllowUserToDeleteRows = false;
            this.dgvPT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPT.BackgroundColor = System.Drawing.Color.White;
            this.dgvPT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPT.ColumnHeadersHeight = 40;
            this.dgvPT.EnableHeadersVisualStyles = false;
            this.dgvPT.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.dgvPT.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPT.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.dgvPT.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dgvPT.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(215, 232, 250);
            this.dgvPT.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 50, 70);
            this.dgvPT.Location = new System.Drawing.Point(8, 231);
            this.dgvPT.Name = "dgvPT";
            this.dgvPT.ReadOnly = true;
            this.dgvPT.RowHeadersWidth = 45;
            this.dgvPT.RowTemplate.Height = 32;
            this.dgvPT.Size = new System.Drawing.Size(1040, 325);
            this.dgvPT.TabIndex = 4;
            this.dgvPT.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPT_RowEnter);

            // ucQLPhieuTra
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.Controls.Add(this.dgvPT);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ucQLPhieuTra";
            this.Size = new System.Drawing.Size(1056, 564);
            this.Load += new System.EventHandler(this.ucQLPhieuTra_Load);

            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPT)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnChiTiet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.ComboBox conboBoxTrangThai;
        private System.Windows.Forms.TextBox txtMaPT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQuaHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDangMuon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSoLuongPM;
        private System.Windows.Forms.DataGridView dgvPT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboMaPM;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ComboBox cboTenDG;
        private System.Windows.Forms.Button btnXemDS;
    }
}

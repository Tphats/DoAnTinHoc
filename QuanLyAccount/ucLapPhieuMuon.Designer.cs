namespace QuanLyThuVien
{
    partial class ucLapPhieuMuon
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSSach)).BeginInit();
            this.SuspendLayout();
            // 
            // cboTenSach
            // 
            this.cboTenSach.FormattingEnabled = true;
            this.cboTenSach.Location = new System.Drawing.Point(567, 110);
            this.cboTenSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboTenSach.Name = "cboTenSach";
            this.cboTenSach.Size = new System.Drawing.Size(195, 24);
            this.cboTenSach.TabIndex = 39;
            // 
            // dgvDSSach
            // 
            this.dgvDSSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDSSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSSach.Location = new System.Drawing.Point(4, 315);
            this.dgvDSSach.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvDSSach.Name = "dgvDSSach";
            this.dgvDSSach.RowHeadersWidth = 51;
            this.dgvDSSach.Size = new System.Drawing.Size(1035, 251);
            this.dgvDSSach.TabIndex = 38;
            this.dgvDSSach.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSSach_RowEnter);
            // 
            // txtSLSachCon
            // 
            this.txtSLSachCon.Location = new System.Drawing.Point(892, 137);
            this.txtSLSachCon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSLSachCon.Multiline = true;
            this.txtSLSachCon.Name = "txtSLSachCon";
            this.txtSLSachCon.ReadOnly = true;
            this.txtSLSachCon.Size = new System.Drawing.Size(45, 34);
            this.txtSLSachCon.TabIndex = 37;
            // 
            // label_SL
            // 
            this.label_SL.AutoSize = true;
            this.label_SL.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_SL.Location = new System.Drawing.Point(837, 110);
            this.label_SL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_SL.Name = "label_SL";
            this.label_SL.Size = new System.Drawing.Size(149, 20);
            this.label_SL.TabIndex = 36;
            this.label_SL.Text = "Số lượng Sách còn";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(49, 57);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 35;
            this.label1.Text = "Tên Độc giả";
            // 
            // cboMaDG
            // 
            this.cboMaDG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaDG.FormattingEnabled = true;
            this.cboMaDG.Location = new System.Drawing.Point(188, 57);
            this.cboMaDG.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboMaDG.Name = "cboMaDG";
            this.cboMaDG.Size = new System.Drawing.Size(231, 24);
            this.cboMaDG.TabIndex = 34;
            this.cboMaDG.SelectionChangeCommitted += new System.EventHandler(this.cboMaDG_SelectionChangeCommitted);
            // 
            // txtSoCuon
            // 
            this.txtSoCuon.Location = new System.Drawing.Point(567, 169);
            this.txtSoCuon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSoCuon.Multiline = true;
            this.txtSoCuon.Name = "txtSoCuon";
            this.txtSoCuon.Size = new System.Drawing.Size(195, 34);
            this.txtSoCuon.TabIndex = 33;
            // 
            // labelSoCuon
            // 
            this.labelSoCuon.AutoSize = true;
            this.labelSoCuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelSoCuon.Location = new System.Drawing.Point(475, 172);
            this.labelSoCuon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSoCuon.Name = "labelSoCuon";
            this.labelSoCuon.Size = new System.Drawing.Size(73, 20);
            this.labelSoCuon.TabIndex = 32;
            this.labelSoCuon.Text = "Số Cuốn";
            // 
            // labelMaSach
            // 
            this.labelMaSach.AutoSize = true;
            this.labelMaSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelMaSach.Location = new System.Drawing.Point(475, 56);
            this.labelMaSach.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaSach.Name = "labelMaSach";
            this.labelMaSach.Size = new System.Drawing.Size(75, 20);
            this.labelMaSach.TabIndex = 31;
            this.labelMaSach.Text = "Mã Sách";
            // 
            // btnThemSach
            // 
            this.btnThemSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnThemSach.Location = new System.Drawing.Point(479, 234);
            this.btnThemSach.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThemSach.Name = "btnThemSach";
            this.btnThemSach.Size = new System.Drawing.Size(287, 38);
            this.btnThemSach.TabIndex = 30;
            this.btnThemSach.Text = "Thêm sách";
            this.btnThemSach.UseVisualStyleBackColor = true;
            this.btnThemSach.Click += new System.EventHandler(this.btnThemSach_Click);
            // 
            // btnLapPM
            // 
            this.btnLapPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnLapPM.Location = new System.Drawing.Point(53, 234);
            this.btnLapPM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLapPM.Name = "btnLapPM";
            this.btnLapPM.Size = new System.Drawing.Size(341, 43);
            this.btnLapPM.TabIndex = 29;
            this.btnLapPM.Text = "Lập phiếu mượn";
            this.btnLapPM.UseVisualStyleBackColor = true;
            this.btnLapPM.Click += new System.EventHandler(this.btnLapPM_Click);
            // 
            // dtHanTra
            // 
            this.dtHanTra.Location = new System.Drawing.Point(188, 169);
            this.dtHanTra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtHanTra.Name = "dtHanTra";
            this.dtHanTra.Size = new System.Drawing.Size(231, 22);
            this.dtHanTra.TabIndex = 28;
            // 
            // dtNgayMuon
            // 
            this.dtNgayMuon.Location = new System.Drawing.Point(188, 115);
            this.dtNgayMuon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtNgayMuon.Name = "dtNgayMuon";
            this.dtNgayMuon.Size = new System.Drawing.Size(231, 22);
            this.dtNgayMuon.TabIndex = 27;
            this.dtNgayMuon.ValueChanged += new System.EventHandler(this.dtNgayMuon_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(49, 171);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 26;
            this.label5.Text = "Hạn trả";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(49, 114);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 20);
            this.label4.TabIndex = 25;
            this.label4.Text = "Ngày mượn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(473, 110);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 41;
            this.label2.Text = "Tên Sách";
            // 
            // txtMaSach
            // 
            this.txtMaSach.Location = new System.Drawing.Point(567, 57);
            this.txtMaSach.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.ReadOnly = true;
            this.txtMaSach.Size = new System.Drawing.Size(197, 22);
            this.txtMaSach.TabIndex = 42;
            // 
            // ucLapPhieuMuon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Controls.Add(this.txtMaSach);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboTenSach);
            this.Controls.Add(this.dgvDSSach);
            this.Controls.Add(this.txtSLSachCon);
            this.Controls.Add(this.label_SL);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboMaDG);
            this.Controls.Add(this.txtSoCuon);
            this.Controls.Add(this.labelSoCuon);
            this.Controls.Add(this.labelMaSach);
            this.Controls.Add(this.btnThemSach);
            this.Controls.Add(this.btnLapPM);
            this.Controls.Add(this.dtHanTra);
            this.Controls.Add(this.dtNgayMuon);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ucLapPhieuMuon";
            this.Size = new System.Drawing.Size(1043, 570);
            this.Load += new System.EventHandler(this.FrmLapPhieuMuon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
    }
}

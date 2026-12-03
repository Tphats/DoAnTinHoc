
namespace QuanLyThuVien
{
    partial class ucDanhSachMuon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelMain = new System.Windows.Forms.Panel();
            this.dgvDanhSachMuon = new System.Windows.Forms.DataGridView();
            this.panelThongKe = new System.Windows.Forms.Panel();
            this.btnTraSach = new System.Windows.Forms.Button();
            this.dtpHanTra = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayMuon = new System.Windows.Forms.DateTimePicker();
            this.lblTT = new System.Windows.Forms.Label();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblHanTra = new System.Windows.Forms.Label();
            this.lblNgayMuon = new System.Windows.Forms.Label();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.panelTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.colMaPM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSachMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnMuonSach = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachMuon)).BeginInit();
            this.panelThongKe.SuspendLayout();
            this.panelTieuDe.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.panelMain.Controls.Add(this.dgvDanhSachMuon);
            this.panelMain.Controls.Add(this.panelThongKe);
            this.panelMain.Controls.Add(this.panelTieuDe);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(18);
            this.panelMain.Size = new System.Drawing.Size(950, 600);
            this.panelMain.TabIndex = 1;
            // 
            // dgvDanhSachMuon
            // 
            this.dgvDanhSachMuon.AllowUserToAddRows = false;
            this.dgvDanhSachMuon.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.dgvDanhSachMuon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDanhSachMuon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSachMuon.BackgroundColor = System.Drawing.Color.White;
            this.dgvDanhSachMuon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDanhSachMuon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDanhSachMuon.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDanhSachMuon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDanhSachMuon.ColumnHeadersHeight = 44;
            this.dgvDanhSachMuon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDanhSachMuon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaPM,
            this.colSachMuon,
            this.colNgayMuon,
            this.colHanTra,
            this.colConLai,
            this.colTrangThai});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(66)))), ((int)(((byte)(88)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDanhSachMuon.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDanhSachMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSachMuon.EnableHeadersVisualStyles = false;
            this.dgvDanhSachMuon.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(244)))));
            this.dgvDanhSachMuon.Location = new System.Drawing.Point(18, 100);
            this.dgvDanhSachMuon.MultiSelect = false;
            this.dgvDanhSachMuon.Name = "dgvDanhSachMuon";
            this.dgvDanhSachMuon.ReadOnly = true;
            this.dgvDanhSachMuon.RowHeadersVisible = false;
            this.dgvDanhSachMuon.RowTemplate.Height = 38;
            this.dgvDanhSachMuon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachMuon.Size = new System.Drawing.Size(914, 250);
            this.dgvDanhSachMuon.TabIndex = 12;
            this.dgvDanhSachMuon.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachMuon_CellClick);
            // 
            // panelThongKe
            // 
            this.panelThongKe.BackColor = System.Drawing.Color.White;
            this.panelThongKe.Controls.Add(this.btnMuonSach);
            this.panelThongKe.Controls.Add(this.btnTraSach);
            this.panelThongKe.Controls.Add(this.dtpHanTra);
            this.panelThongKe.Controls.Add(this.dtpNgayMuon);
            this.panelThongKe.Controls.Add(this.lblTT);
            this.panelThongKe.Controls.Add(this.lblMa);
            this.panelThongKe.Controls.Add(this.lblTrangThai);
            this.panelThongKe.Controls.Add(this.lblHanTra);
            this.panelThongKe.Controls.Add(this.lblNgayMuon);
            this.panelThongKe.Controls.Add(this.lblMaPhieu);
            this.panelThongKe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelThongKe.Location = new System.Drawing.Point(18, 350);
            this.panelThongKe.Name = "panelThongKe";
            this.panelThongKe.Size = new System.Drawing.Size(914, 232);
            this.panelThongKe.TabIndex = 9;
            // 
            // btnTraSach
            // 
            this.btnTraSach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTraSach.BackColor = System.Drawing.Color.Brown;
            this.btnTraSach.FlatAppearance.BorderSize = 0;
            this.btnTraSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(91)))), ((int)(((byte)(153)))));
            this.btnTraSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraSach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTraSach.ForeColor = System.Drawing.Color.White;
            this.btnTraSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTraSach.Location = new System.Drawing.Point(775, 162);
            this.btnTraSach.Name = "btnTraSach";
            this.btnTraSach.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTraSach.Size = new System.Drawing.Size(108, 41);
            this.btnTraSach.TabIndex = 16;
            this.btnTraSach.Text = "Trả sách";
            this.btnTraSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTraSach.UseVisualStyleBackColor = false;
            this.btnTraSach.Click += new System.EventHandler(this.btnTraSach_Click);
            // 
            // dtpHanTra
            // 
            this.dtpHanTra.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpHanTra.CustomFormat = "dd/MM/yyyy";
            this.dtpHanTra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHanTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHanTra.Location = new System.Drawing.Point(155, 105);
            this.dtpHanTra.Name = "dtpHanTra";
            this.dtpHanTra.Size = new System.Drawing.Size(150, 25);
            this.dtpHanTra.TabIndex = 7;
            // 
            // dtpNgayMuon
            // 
            this.dtpNgayMuon.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpNgayMuon.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayMuon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayMuon.Location = new System.Drawing.Point(155, 62);
            this.dtpNgayMuon.Name = "dtpNgayMuon";
            this.dtpNgayMuon.Size = new System.Drawing.Size(150, 25);
            this.dtpNgayMuon.TabIndex = 6;
            // 
            // lblTT
            // 
            this.lblTT.AutoSize = true;
            this.lblTT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(112)))), ((int)(((byte)(82)))));
            this.lblTT.Location = new System.Drawing.Point(155, 151);
            this.lblTT.Name = "lblTT";
            this.lblTT.Size = new System.Drawing.Size(36, 19);
            this.lblTT.TabIndex = 5;
            this.lblTT.Text = "Null";
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(91)))));
            this.lblMa.Location = new System.Drawing.Point(155, 22);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(36, 19);
            this.lblMa.TabIndex = 4;
            this.lblMa.Text = "Null";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(91)))), ((int)(((byte)(111)))));
            this.lblTrangThai.Location = new System.Drawing.Point(20, 151);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(80, 19);
            this.lblTrangThai.TabIndex = 3;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // lblHanTra
            // 
            this.lblHanTra.AutoSize = true;
            this.lblHanTra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(91)))), ((int)(((byte)(111)))));
            this.lblHanTra.Location = new System.Drawing.Point(20, 108);
            this.lblHanTra.Name = "lblHanTra";
            this.lblHanTra.Size = new System.Drawing.Size(63, 19);
            this.lblHanTra.TabIndex = 2;
            this.lblHanTra.Text = "Hạn trả:";
            // 
            // lblNgayMuon
            // 
            this.lblNgayMuon.AutoSize = true;
            this.lblNgayMuon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayMuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(91)))), ((int)(((byte)(111)))));
            this.lblNgayMuon.Location = new System.Drawing.Point(20, 65);
            this.lblNgayMuon.Name = "lblNgayMuon";
            this.lblNgayMuon.Size = new System.Drawing.Size(92, 19);
            this.lblNgayMuon.TabIndex = 1;
            this.lblNgayMuon.Text = "Ngày mượn:";
            // 
            // lblMaPhieu
            // 
            this.lblMaPhieu.AutoSize = true;
            this.lblMaPhieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(91)))), ((int)(((byte)(111)))));
            this.lblMaPhieu.Location = new System.Drawing.Point(20, 22);
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.Size = new System.Drawing.Size(75, 19);
            this.lblMaPhieu.TabIndex = 0;
            this.lblMaPhieu.Text = "Mã phiếu:";
            // 
            // panelTieuDe
            // 
            this.panelTieuDe.BackColor = System.Drawing.Color.White;
            this.panelTieuDe.Controls.Add(this.lblTieuDe);
            this.panelTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTieuDe.Location = new System.Drawing.Point(18, 18);
            this.panelTieuDe.Name = "panelTieuDe";
            this.panelTieuDe.Size = new System.Drawing.Size(914, 82);
            this.panelTieuDe.TabIndex = 7;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(91)))));
            this.lblTieuDe.Location = new System.Drawing.Point(18, 19);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(262, 36);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "DANH SÁCH MƯỢN";
            // 
            // colMaPM
            // 
            this.colMaPM.DataPropertyName = "MaPM";
            this.colMaPM.FillWeight = 65F;
            this.colMaPM.HeaderText = "Mã phiếu";
            this.colMaPM.MinimumWidth = 65;
            this.colMaPM.Name = "colMaPM";
            this.colMaPM.ReadOnly = true;
            // 
            // colSachMuon
            // 
            this.colSachMuon.DataPropertyName = "SachMuon";
            this.colSachMuon.FillWeight = 180F;
            this.colSachMuon.HeaderText = "Sách mượn";
            this.colSachMuon.MinimumWidth = 120;
            this.colSachMuon.Name = "colSachMuon";
            this.colSachMuon.ReadOnly = true;
            // 
            // colNgayMuon
            // 
            this.colNgayMuon.DataPropertyName = "NgayMuon";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.colNgayMuon.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNgayMuon.HeaderText = "Ngày mượn";
            this.colNgayMuon.MinimumWidth = 90;
            this.colNgayMuon.Name = "colNgayMuon";
            this.colNgayMuon.ReadOnly = true;
            // 
            // colHanTra
            // 
            this.colHanTra.DataPropertyName = "HanTra";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            this.colHanTra.DefaultCellStyle = dataGridViewCellStyle4;
            this.colHanTra.HeaderText = "Hạn trả";
            this.colHanTra.MinimumWidth = 85;
            this.colHanTra.Name = "colHanTra";
            this.colHanTra.ReadOnly = true;
            // 
            // colConLai
            // 
            this.colConLai.DataPropertyName = "SoNgayConLai";
            this.colConLai.FillWeight = 70F;
            this.colConLai.HeaderText = "Số ngày còn lại";
            this.colConLai.MinimumWidth = 65;
            this.colConLai.Name = "colConLai";
            this.colConLai.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 90;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // btnMuonSach
            // 
            this.btnMuonSach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMuonSach.BackColor = System.Drawing.Color.Green;
            this.btnMuonSach.FlatAppearance.BorderSize = 0;
            this.btnMuonSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(91)))), ((int)(((byte)(153)))));
            this.btnMuonSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMuonSach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMuonSach.ForeColor = System.Drawing.Color.White;
            this.btnMuonSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMuonSach.Location = new System.Drawing.Point(775, 105);
            this.btnMuonSach.Name = "btnMuonSach";
            this.btnMuonSach.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMuonSach.Size = new System.Drawing.Size(108, 41);
            this.btnMuonSach.TabIndex = 17;
            this.btnMuonSach.Text = "Mượn sách";
            this.btnMuonSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMuonSach.UseVisualStyleBackColor = false;
            this.btnMuonSach.Click += new System.EventHandler(this.btnMuonSach_Click);
            // 
            // ucDanhSachMuon
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(792, 446);
            this.Name = "ucDanhSachMuon";
            this.Size = new System.Drawing.Size(950, 600);
            this.Load += new System.EventHandler(this.ucDanhSachMuon_Load);
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachMuon)).EndInit();
            this.panelThongKe.ResumeLayout(false);
            this.panelThongKe.PerformLayout();
            this.panelTieuDe.ResumeLayout(false);
            this.panelTieuDe.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelThongKe;
        private System.Windows.Forms.Button btnTraSach;
        private System.Windows.Forms.DateTimePicker dtpHanTra;
        private System.Windows.Forms.DateTimePicker dtpNgayMuon;
        private System.Windows.Forms.Label lblTT;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblHanTra;
        private System.Windows.Forms.Label lblNgayMuon;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Panel panelTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridView dgvDanhSachMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaPM;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSachMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Button btnMuonSach;
    }
}

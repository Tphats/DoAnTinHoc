namespace QuanLyThuVien
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvDanhSachMuon = new System.Windows.Forms.DataGridView();
            this.colMaPM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSachMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachMuon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDanhSachMuon
            // 
            this.dgvDanhSachMuon.AllowUserToAddRows = false;
            this.dgvDanhSachMuon.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.dgvDanhSachMuon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDanhSachMuon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSachMuon.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDanhSachMuon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDanhSachMuon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDanhSachMuon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachMuon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaPM,
            this.colSachMuon,
            this.colNgayMuon,
            this.colHanTra,
            this.colConLai,
            this.colTrangThai});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDanhSachMuon.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDanhSachMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSachMuon.EnableHeadersVisualStyles = false;
            this.dgvDanhSachMuon.Location = new System.Drawing.Point(0, 0);
            this.dgvDanhSachMuon.MultiSelect = false;
            this.dgvDanhSachMuon.Name = "dgvDanhSachMuon";
            this.dgvDanhSachMuon.ReadOnly = true;
            this.dgvDanhSachMuon.RowHeadersVisible = false;
            this.dgvDanhSachMuon.RowHeadersWidth = 51;
            this.dgvDanhSachMuon.RowTemplate.Height = 24;
            this.dgvDanhSachMuon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachMuon.Size = new System.Drawing.Size(800, 450);
            this.dgvDanhSachMuon.TabIndex = 11;
            // 
            // colMaPM
            // 
            this.colMaPM.DataPropertyName = "MaPM";
            this.colMaPM.FillWeight = 55F;
            this.colMaPM.HeaderText = "Mã Phiếu";
            this.colMaPM.MinimumWidth = 6;
            this.colMaPM.Name = "colMaPM";
            this.colMaPM.ReadOnly = true;
            // 
            // colSachMuon
            // 
            this.colSachMuon.DataPropertyName = "SachMuon";
            this.colSachMuon.FillWeight = 200F;
            this.colSachMuon.HeaderText = "Sách Mượn";
            this.colSachMuon.MinimumWidth = 6;
            this.colSachMuon.Name = "colSachMuon";
            this.colSachMuon.ReadOnly = true;
            // 
            // colNgayMuon
            // 
            this.colNgayMuon.DataPropertyName = "NgayMuon";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy";
            this.colNgayMuon.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNgayMuon.HeaderText = "Ngày Mượn";
            this.colNgayMuon.MinimumWidth = 6;
            this.colNgayMuon.Name = "colNgayMuon";
            this.colNgayMuon.ReadOnly = true;
            // 
            // colHanTra
            // 
            this.colHanTra.DataPropertyName = "HanTra";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.colHanTra.DefaultCellStyle = dataGridViewCellStyle3;
            this.colHanTra.HeaderText = "Hạn Trả";
            this.colHanTra.MinimumWidth = 6;
            this.colHanTra.Name = "colHanTra";
            this.colHanTra.ReadOnly = true;
            // 
            // colConLai
            // 
            this.colConLai.DataPropertyName = "SoNgayConLai";
            this.colConLai.FillWeight = 70F;
            this.colConLai.HeaderText = "Còn Lại";
            this.colConLai.MinimumWidth = 6;
            this.colConLai.Name = "colConLai";
            this.colConLai.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng Thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvDanhSachMuon);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachMuon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDanhSachMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaPM;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSachMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
    }
}
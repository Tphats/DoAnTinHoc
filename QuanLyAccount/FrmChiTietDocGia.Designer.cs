
namespace QuanLyThuVien
{
    partial class FrmChiTietDocGia
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel_Info = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMaUser = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.txtTenUser = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQuaHan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTienPhat = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLuotMuon = new System.Windows.Forms.TextBox();

            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlThongKe = new System.Windows.Forms.Panel();
            this.pnlLuotMuon = new System.Windows.Forms.Panel();
            this.pnlQuaHan = new System.Windows.Forms.Panel();
            this.pnlTienPhat = new System.Windows.Forms.Panel();

            this.panel1.SuspendLayout();
            this.panel_Info.SuspendLayout();
            this.pnlThongKe.SuspendLayout();
            this.pnlLuotMuon.SuspendLayout();
            this.pnlQuaHan.SuspendLayout();
            this.pnlTienPhat.SuspendLayout();
            this.SuspendLayout();

            // 
            // FrmChiTietDocGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 247, 252);
            this.ClientSize = new System.Drawing.Size(850, 570);
            this.MinimumSize = new System.Drawing.Size(800, 550);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "FrmChiTietDocGia";
            this.Text = "Chi tiết độc giả";

            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(243, 247, 252);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Padding = new System.Windows.Forms.Padding(25);
            this.panel1.Name = "panel1";

            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblTieuDe.Location = new System.Drawing.Point(25, 15);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "CHI TIẾT ĐỘC GIẢ";

            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(110, 125, 145);
            this.lblMoTa.Location = new System.Drawing.Point(29, 55);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Text = "Thông tin cá nhân và tình trạng mượn trả của độc giả";

            // 
            // pnlThongKe
            // 
            this.pnlThongKe.BackColor = System.Drawing.Color.Transparent;
            this.pnlThongKe.Location = new System.Drawing.Point(25, 95);
            this.pnlThongKe.Name = "pnlThongKe";
            this.pnlThongKe.Size = new System.Drawing.Size(775, 125);
            this.pnlThongKe.TabIndex = 30;

            // 
            // pnlLuotMuon
            // 
            this.pnlLuotMuon.BackColor = System.Drawing.Color.White;
            this.pnlLuotMuon.Location = new System.Drawing.Point(0, 0);
            this.pnlLuotMuon.Name = "pnlLuotMuon";
            this.pnlLuotMuon.Size = new System.Drawing.Size(245, 115);
            this.pnlLuotMuon.Padding = new System.Windows.Forms.Padding(15);
            this.pnlLuotMuon.TabIndex = 31;

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(90, 105, 125);
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Text = "LƯỢT MƯỢN";

            // 
            // txtLuotMuon
            // 
            this.txtLuotMuon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLuotMuon.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.txtLuotMuon.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.txtLuotMuon.Location = new System.Drawing.Point(15, 43);
            this.txtLuotMuon.Multiline = true;
            this.txtLuotMuon.Name = "txtLuotMuon";
            this.txtLuotMuon.ReadOnly = true;
            this.txtLuotMuon.Size = new System.Drawing.Size(210, 48);
            this.txtLuotMuon.TabIndex = 0;
            this.txtLuotMuon.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLuotMuon.BackColor = System.Drawing.Color.White;

            this.pnlLuotMuon.Controls.Add(this.label1);
            this.pnlLuotMuon.Controls.Add(this.txtLuotMuon);

            // 
            // pnlQuaHan
            // 
            this.pnlQuaHan.BackColor = System.Drawing.Color.White;
            this.pnlQuaHan.Location = new System.Drawing.Point(265, 0);
            this.pnlQuaHan.Name = "pnlQuaHan";
            this.pnlQuaHan.Size = new System.Drawing.Size(245, 115);
            this.pnlQuaHan.Padding = new System.Windows.Forms.Padding(15);
            this.pnlQuaHan.TabIndex = 32;

            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(90, 105, 125);
            this.label3.Location = new System.Drawing.Point(15, 15);
            this.label3.Name = "label3";
            this.label3.Text = "SỐ LẦN QUÁ HẠN";

            // 
            // txtQuaHan
            // 
            this.txtQuaHan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQuaHan.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.txtQuaHan.ForeColor = System.Drawing.Color.FromArgb(220, 140, 45);
            this.txtQuaHan.Location = new System.Drawing.Point(15, 43);
            this.txtQuaHan.Multiline = true;
            this.txtQuaHan.Name = "txtQuaHan";
            this.txtQuaHan.ReadOnly = true;
            this.txtQuaHan.Size = new System.Drawing.Size(210, 48);
            this.txtQuaHan.TabIndex = 4;
            this.txtQuaHan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtQuaHan.BackColor = System.Drawing.Color.White;

            this.pnlQuaHan.Controls.Add(this.label3);
            this.pnlQuaHan.Controls.Add(this.txtQuaHan);

            // 
            // pnlTienPhat
            // 
            this.pnlTienPhat.BackColor = System.Drawing.Color.White;
            this.pnlTienPhat.Location = new System.Drawing.Point(530, 0);
            this.pnlTienPhat.Name = "pnlTienPhat";
            this.pnlTienPhat.Size = new System.Drawing.Size(245, 115);
            this.pnlTienPhat.Padding = new System.Windows.Forms.Padding(15);
            this.pnlTienPhat.TabIndex = 33;

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(90, 105, 125);
            this.label2.Location = new System.Drawing.Point(15, 15);
            this.label2.Name = "label2";
            this.label2.Text = "TỔNG TIỀN PHẠT";

            // 
            // txtTienPhat
            // 
            this.txtTienPhat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTienPhat.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.txtTienPhat.ForeColor = System.Drawing.Color.FromArgb(210, 75, 75);
            this.txtTienPhat.Location = new System.Drawing.Point(15, 43);
            this.txtTienPhat.Multiline = true;
            this.txtTienPhat.Name = "txtTienPhat";
            this.txtTienPhat.ReadOnly = true;
            this.txtTienPhat.Size = new System.Drawing.Size(215, 48);
            this.txtTienPhat.TabIndex = 2;
            this.txtTienPhat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTienPhat.BackColor = System.Drawing.Color.White;

            this.pnlTienPhat.Controls.Add(this.label2);
            this.pnlTienPhat.Controls.Add(this.txtTienPhat);

            // 
            // pnlThongKe controls
            // 
            this.pnlThongKe.Controls.Add(this.pnlLuotMuon);
            this.pnlThongKe.Controls.Add(this.pnlQuaHan);
            this.pnlThongKe.Controls.Add(this.pnlTienPhat);

            // 
            // panel_Info
            // 
            this.panel_Info.BackColor = System.Drawing.Color.White;
            this.panel_Info.Location = new System.Drawing.Point(25, 255);
            this.panel_Info.Name = "panel_Info";
            this.panel_Info.Size = new System.Drawing.Size(775, 245);
            this.panel_Info.Padding = new System.Windows.Forms.Padding(25);
            this.panel_Info.TabIndex = 32;
            this.panel_Info.Cursor = System.Windows.Forms.Cursors.Default;

            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblThongTin.Location = new System.Drawing.Point(25, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Text = "THÔNG TIN CÁ NHÂN";

            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(65, 79, 98);
            this.label4.Location = new System.Drawing.Point(30, 65);
            this.label4.Name = "label4";
            this.label4.Text = "Mã độc giả";

            // 
            // txtMaUser
            // 
            this.txtMaUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaUser.Location = new System.Drawing.Point(175, 62);
            this.txtMaUser.Name = "txtMaUser";
            this.txtMaUser.ReadOnly = true;
            this.txtMaUser.Size = new System.Drawing.Size(550, 25);
            this.txtMaUser.TabIndex = 6;
            this.txtMaUser.BackColor = System.Drawing.Color.FromArgb(243, 247, 252);
            this.txtMaUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(65, 79, 98);
            this.label6.Location = new System.Drawing.Point(30, 108);
            this.label6.Name = "label6";
            this.label6.Text = "Tên độc giả";

            // 
            // txtTenUser
            // 
            this.txtTenUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenUser.Location = new System.Drawing.Point(175, 105);
            this.txtTenUser.Name = "txtTenUser";
            this.txtTenUser.Size = new System.Drawing.Size(550, 25);
            this.txtTenUser.TabIndex = 7;
            this.txtTenUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(65, 79, 98);
            this.label7.Location = new System.Drawing.Point(30, 151);
            this.label7.Name = "label7";
            this.label7.Text = "Số điện thoại";

            // 
            // txtSDT
            // 
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSDT.Location = new System.Drawing.Point(175, 148);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(550, 25);
            this.txtSDT.TabIndex = 8;
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(65, 79, 98);
            this.label5.Location = new System.Drawing.Point(30, 194);
            this.label5.Name = "label5";
            this.label5.Text = "Email";

            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(175, 191);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(550, 25);
            this.txtEmail.TabIndex = 12;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // panel_Info controls
            // 
            this.panel_Info.Controls.Add(this.lblThongTin);
            this.panel_Info.Controls.Add(this.label4);
            this.panel_Info.Controls.Add(this.txtMaUser);
            this.panel_Info.Controls.Add(this.label6);
            this.panel_Info.Controls.Add(this.txtTenUser);
            this.panel_Info.Controls.Add(this.label7);
            this.panel_Info.Controls.Add(this.txtSDT);
            this.panel_Info.Controls.Add(this.label5);
            this.panel_Info.Controls.Add(this.txtEmail);

            // 
            // panel1 controls
            // 
            this.panel1.Controls.Add(this.lblTieuDe);
            this.panel1.Controls.Add(this.lblMoTa);
            this.panel1.Controls.Add(this.pnlThongKe);
            this.panel1.Controls.Add(this.panel_Info);

            // 
            // Add to Form
            // 
            this.Controls.Add(this.panel1);

            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel_Info.ResumeLayout(false);
            this.panel_Info.PerformLayout();
            this.pnlThongKe.ResumeLayout(false);
            this.pnlLuotMuon.ResumeLayout(false);
            this.pnlLuotMuon.PerformLayout();
            this.pnlQuaHan.ResumeLayout(false);
            this.pnlQuaHan.PerformLayout();
            this.pnlTienPhat.ResumeLayout(false);
            this.pnlTienPhat.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQuaHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTienPhat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLuotMuon;
        private System.Windows.Forms.Panel panel_Info;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMaUser;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtTenUser;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Panel pnlThongKe;
        private System.Windows.Forms.Panel pnlLuotMuon;
        private System.Windows.Forms.Panel pnlQuaHan;
        private System.Windows.Forms.Panel pnlTienPhat;
    }
}

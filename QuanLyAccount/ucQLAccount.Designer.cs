//namespace QuanLyThuVien
//{
//    partial class ucQLAccount
//    {
//        /// <summary> 
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary> 
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Component Designer generated code

//        /// <summary> 
//        /// Required method for Designer support - do not modify 
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.panel_Info = new System.Windows.Forms.Panel();
//            this.label1 = new System.Windows.Forms.Label();
//            this.label2 = new System.Windows.Forms.Label();
//            this.label3 = new System.Windows.Forms.Label();
//            this.txtMaUser = new System.Windows.Forms.TextBox();
//            this.txtMatKhau = new System.Windows.Forms.TextBox();
//            this.groupBoxLoaiTK = new System.Windows.Forms.GroupBox();
//            this.rBtnThuThu = new System.Windows.Forms.RadioButton();
//            this.rBtnAdmin = new System.Windows.Forms.RadioButton();
//            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
//            this.pnl_Button = new System.Windows.Forms.Panel();
//            this.btnSua = new System.Windows.Forms.Button();
//            this.btnXoa = new System.Windows.Forms.Button();
//            this.panel_search = new System.Windows.Forms.Panel();
//            this.btnTimKiem = new System.Windows.Forms.Button();
//            this.label4 = new System.Windows.Forms.Label();
//            this.txtTimKiem = new System.Windows.Forms.TextBox();
//            this.dgvDsUser = new System.Windows.Forms.DataGridView();
//            this.btnThem = new System.Windows.Forms.Button();
//            this.panel_Info.SuspendLayout();
//            this.groupBoxLoaiTK.SuspendLayout();
//            this.pnl_Button.SuspendLayout();
//            this.panel_search.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvDsUser)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // panel_Info
//            // 
//            this.panel_Info.Controls.Add(this.label1);
//            this.panel_Info.Controls.Add(this.label2);
//            this.panel_Info.Controls.Add(this.label3);
//            this.panel_Info.Controls.Add(this.txtMaUser);
//            this.panel_Info.Controls.Add(this.txtMatKhau);
//            this.panel_Info.Controls.Add(this.groupBoxLoaiTK);
//            this.panel_Info.Controls.Add(this.txtTenDangNhap);
//            this.panel_Info.Cursor = System.Windows.Forms.Cursors.Default;
//            this.panel_Info.Location = new System.Drawing.Point(4, 34);
//            this.panel_Info.Margin = new System.Windows.Forms.Padding(4);
//            this.panel_Info.Name = "panel_Info";
//            this.panel_Info.Size = new System.Drawing.Size(609, 124);
//            this.panel_Info.TabIndex = 25;
//            // 
//            // label1
//            // 
//            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.label1.AutoSize = true;
//            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
//            this.label1.Location = new System.Drawing.Point(169, 6);
//            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(112, 20);
//            this.label1.TabIndex = 2;
//            this.label1.Text = "Mã Tài Khoản";
//            // 
//            // label2
//            // 
//            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.label2.AutoSize = true;
//            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
//            this.label2.Location = new System.Drawing.Point(169, 42);
//            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(122, 20);
//            this.label2.TabIndex = 3;
//            this.label2.Text = "Tên Đăng nhập";
//            // 
//            // label3
//            // 
//            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.label3.AutoSize = true;
//            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
//            this.label3.Location = new System.Drawing.Point(169, 78);
//            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(77, 20);
//            this.label3.TabIndex = 4;
//            this.label3.Text = "Mật khẩu";
//            // 
//            // txtMaUser
//            // 
//            this.txtMaUser.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.txtMaUser.Location = new System.Drawing.Point(317, 6);
//            this.txtMaUser.Margin = new System.Windows.Forms.Padding(4);
//            this.txtMaUser.Name = "txtMaUser";
//            this.txtMaUser.ReadOnly = true;
//            this.txtMaUser.Size = new System.Drawing.Size(258, 22);
//            this.txtMaUser.TabIndex = 6;
//            // 
//            // txtMatKhau
//            // 
//            this.txtMatKhau.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.txtMatKhau.Location = new System.Drawing.Point(317, 79);
//            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(4);
//            this.txtMatKhau.Name = "txtMatKhau";
//            this.txtMatKhau.Size = new System.Drawing.Size(258, 22);
//            this.txtMatKhau.TabIndex = 8;
//            // 
//            // groupBoxLoaiTK
//            // 
//            this.groupBoxLoaiTK.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.groupBoxLoaiTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
//            this.groupBoxLoaiTK.Controls.Add(this.rBtnThuThu);
//            this.groupBoxLoaiTK.Controls.Add(this.rBtnAdmin);
//            this.groupBoxLoaiTK.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.groupBoxLoaiTK.ForeColor = System.Drawing.SystemColors.ControlText;
//            this.groupBoxLoaiTK.Location = new System.Drawing.Point(1, 4);
//            this.groupBoxLoaiTK.Margin = new System.Windows.Forms.Padding(4);
//            this.groupBoxLoaiTK.Name = "groupBoxLoaiTK";
//            this.groupBoxLoaiTK.Padding = new System.Windows.Forms.Padding(4);
//            this.groupBoxLoaiTK.Size = new System.Drawing.Size(151, 113);
//            this.groupBoxLoaiTK.TabIndex = 21;
//            this.groupBoxLoaiTK.TabStop = false;
//            this.groupBoxLoaiTK.Text = "Loại Tài khoản";
//            // 
//            // rBtnThuThu
//            // 
//            this.rBtnThuThu.AutoSize = true;
//            this.rBtnThuThu.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.rBtnThuThu.Location = new System.Drawing.Point(8, 70);
//            this.rBtnThuThu.Margin = new System.Windows.Forms.Padding(4);
//            this.rBtnThuThu.Name = "rBtnThuThu";
//            this.rBtnThuThu.Size = new System.Drawing.Size(91, 27);
//            this.rBtnThuThu.TabIndex = 2;
//            this.rBtnThuThu.TabStop = true;
//            this.rBtnThuThu.Text = "Thủ thư";
//            this.rBtnThuThu.UseVisualStyleBackColor = true;
//            // 
//            // rBtnAdmin
//            // 
//            this.rBtnAdmin.AutoSize = true;
//            this.rBtnAdmin.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.rBtnAdmin.Location = new System.Drawing.Point(8, 33);
//            this.rBtnAdmin.Margin = new System.Windows.Forms.Padding(4);
//            this.rBtnAdmin.Name = "rBtnAdmin";
//            this.rBtnAdmin.Size = new System.Drawing.Size(81, 27);
//            this.rBtnAdmin.TabIndex = 1;
//            this.rBtnAdmin.TabStop = true;
//            this.rBtnAdmin.Text = "Admin";
//            this.rBtnAdmin.UseVisualStyleBackColor = true;
//            // 
//            // txtTenDangNhap
//            // 
//            this.txtTenDangNhap.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.txtTenDangNhap.Location = new System.Drawing.Point(317, 42);
//            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTenDangNhap.Name = "txtTenDangNhap";
//            this.txtTenDangNhap.Size = new System.Drawing.Size(258, 22);
//            this.txtTenDangNhap.TabIndex = 7;
//            // 
//            // pnl_Button
//            // 
//            this.pnl_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.pnl_Button.Controls.Add(this.btnThem);
//            this.pnl_Button.Controls.Add(this.btnSua);
//            this.pnl_Button.Controls.Add(this.btnXoa);
//            this.pnl_Button.Location = new System.Drawing.Point(704, 213);
//            this.pnl_Button.Margin = new System.Windows.Forms.Padding(4);
//            this.pnl_Button.Name = "pnl_Button";
//            this.pnl_Button.Size = new System.Drawing.Size(192, 299);
//            this.pnl_Button.TabIndex = 24;
//            // 
//            // btnSua
//            // 
//            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnSua.ForeColor = System.Drawing.SystemColors.ControlText;
//            this.btnSua.Location = new System.Drawing.Point(17, 213);
//            this.btnSua.Margin = new System.Windows.Forms.Padding(4);
//            this.btnSua.Name = "btnSua";
//            this.btnSua.Size = new System.Drawing.Size(152, 39);
//            this.btnSua.TabIndex = 13;
//            this.btnSua.Text = "Sửa";
//            this.btnSua.UseVisualStyleBackColor = true;
//            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
//            // 
//            // btnXoa
//            // 
//            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnXoa.ForeColor = System.Drawing.SystemColors.ControlText;
//            this.btnXoa.Location = new System.Drawing.Point(17, 127);
//            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
//            this.btnXoa.Name = "btnXoa";
//            this.btnXoa.Size = new System.Drawing.Size(152, 42);
//            this.btnXoa.TabIndex = 12;
//            this.btnXoa.Text = "Xóa";
//            this.btnXoa.UseVisualStyleBackColor = true;
//            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
//            // 
//            // panel_search
//            // 
//            this.panel_search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.panel_search.Controls.Add(this.btnTimKiem);
//            this.panel_search.Controls.Add(this.label4);
//            this.panel_search.Controls.Add(this.txtTimKiem);
//            this.panel_search.Cursor = System.Windows.Forms.Cursors.Default;
//            this.panel_search.Location = new System.Drawing.Point(670, 59);
//            this.panel_search.Margin = new System.Windows.Forms.Padding(4);
//            this.panel_search.Name = "panel_search";
//            this.panel_search.Size = new System.Drawing.Size(305, 73);
//            this.panel_search.TabIndex = 23;
//            // 
//            // btnTimKiem
//            // 
//            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnTimKiem.Location = new System.Drawing.Point(179, 20);
//            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4);
//            this.btnTimKiem.Name = "btnTimKiem";
//            this.btnTimKiem.Size = new System.Drawing.Size(111, 39);
//            this.btnTimKiem.TabIndex = 16;
//            this.btnTimKiem.Text = "Tìm kiếm";
//            this.btnTimKiem.UseVisualStyleBackColor = true;
//            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
//            // 
//            // label4
//            // 
//            this.label4.AutoSize = true;
//            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
//            this.label4.Location = new System.Drawing.Point(25, 5);
//            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
//            this.label4.Name = "label4";
//            this.label4.Size = new System.Drawing.Size(112, 20);
//            this.label4.TabIndex = 17;
//            this.label4.Text = "Mã Tài Khoản";
//            // 
//            // txtTimKiem
//            // 
//            this.txtTimKiem.Location = new System.Drawing.Point(9, 30);
//            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTimKiem.Name = "txtTimKiem";
//            this.txtTimKiem.Size = new System.Drawing.Size(160, 22);
//            this.txtTimKiem.TabIndex = 15;
//            // 
//            // dgvDsUser
//            // 
//            this.dgvDsUser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
//            | System.Windows.Forms.AnchorStyles.Left) 
//            | System.Windows.Forms.AnchorStyles.Right)));
//            this.dgvDsUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            this.dgvDsUser.Location = new System.Drawing.Point(4, 213);
//            this.dgvDsUser.Margin = new System.Windows.Forms.Padding(4);
//            this.dgvDsUser.Name = "dgvDsUser";
//            this.dgvDsUser.ReadOnly = true;
//            this.dgvDsUser.RowHeadersWidth = 51;
//            this.dgvDsUser.Size = new System.Drawing.Size(688, 314);
//            this.dgvDsUser.TabIndex = 22;
//            this.dgvDsUser.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDsUser_RowEnter);
//            // 
//            // btnThem
//            // 
//            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnThem.ForeColor = System.Drawing.SystemColors.ControlText;
//            this.btnThem.Location = new System.Drawing.Point(17, 44);
//            this.btnThem.Margin = new System.Windows.Forms.Padding(4);
//            this.btnThem.Name = "btnThem";
//            this.btnThem.Size = new System.Drawing.Size(152, 42);
//            this.btnThem.TabIndex = 14;
//            this.btnThem.Text = "Thêm";
//            this.btnThem.UseVisualStyleBackColor = true;
//            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
//            // 
//            // ucQLAccount
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
//            this.Controls.Add(this.panel_Info);
//            this.Controls.Add(this.pnl_Button);
//            this.Controls.Add(this.panel_search);
//            this.Controls.Add(this.dgvDsUser);
//            this.Margin = new System.Windows.Forms.Padding(4);
//            this.Name = "ucQLAccount";
//            this.Size = new System.Drawing.Size(1019, 543);
//            this.Load += new System.EventHandler(this.ucQLAccount_Load);
//            this.panel_Info.ResumeLayout(false);
//            this.panel_Info.PerformLayout();
//            this.groupBoxLoaiTK.ResumeLayout(false);
//            this.groupBoxLoaiTK.PerformLayout();
//            this.pnl_Button.ResumeLayout(false);
//            this.panel_search.ResumeLayout(false);
//            this.panel_search.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvDsUser)).EndInit();
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private System.Windows.Forms.Panel panel_Info;
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.Label label2;
//        private System.Windows.Forms.Label label3;
//        private System.Windows.Forms.TextBox txtMaUser;
//        private System.Windows.Forms.TextBox txtMatKhau;
//        private System.Windows.Forms.TextBox txtTenDangNhap;
//        private System.Windows.Forms.Panel pnl_Button;
//        private System.Windows.Forms.Button btnSua;
//        private System.Windows.Forms.Button btnXoa;
//        private System.Windows.Forms.Panel panel_search;
//        private System.Windows.Forms.Button btnTimKiem;
//        private System.Windows.Forms.Label label4;
//        private System.Windows.Forms.TextBox txtTimKiem;
//        private System.Windows.Forms.DataGridView dgvDsUser;
//        private System.Windows.Forms.GroupBox groupBoxLoaiTK;
//        private System.Windows.Forms.RadioButton rBtnAdmin;
//        private System.Windows.Forms.RadioButton rBtnThuThu;
//        private System.Windows.Forms.Button btnThem;
//    }
//}

namespace QuanLyThuVien
{
    partial class ucQLAccount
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel_Info = new System.Windows.Forms.Panel();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.groupBoxLoaiTK = new System.Windows.Forms.GroupBox();
            this.rBtnThuThu = new System.Windows.Forms.RadioButton();
            this.rBtnAdmin = new System.Windows.Forms.RadioButton();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.pnl_Button = new System.Windows.Forms.Panel();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.panel_search = new System.Windows.Forms.Panel();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvDsUser = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.btn_them = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaUser = new System.Windows.Forms.TextBox();
            this.panel_Info.SuspendLayout();
            this.groupBoxLoaiTK.SuspendLayout();
            this.pnl_Button.SuspendLayout();
            this.panel_search.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDsUser)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Info
            // 
            this.panel_Info.BackColor = System.Drawing.Color.White;
            this.panel_Info.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_Info.Controls.Add(this.lblInfoTitle);
            this.panel_Info.Controls.Add(this.label1);
            this.panel_Info.Controls.Add(this.label2);
            this.panel_Info.Controls.Add(this.label3);
            this.panel_Info.Controls.Add(this.txtMaUser);
            this.panel_Info.Controls.Add(this.txtMatKhau);
            this.panel_Info.Controls.Add(this.groupBoxLoaiTK);
            this.panel_Info.Controls.Add(this.txtTenDangNhap);
            this.panel_Info.Location = new System.Drawing.Point(15, 63);
            this.panel_Info.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel_Info.Name = "panel_Info";
            this.panel_Info.Size = new System.Drawing.Size(457, 110);
            this.panel_Info.TabIndex = 0;
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            this.lblInfoTitle.Location = new System.Drawing.Point(8, 6);
            this.lblInfoTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new System.Drawing.Size(146, 20);
            this.lblInfoTitle.TabIndex = 0;
            this.lblInfoTitle.Text = "Thông tin tài khoản";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label2.Location = new System.Drawing.Point(133, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên đăng nhập";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label3.Location = new System.Drawing.Point(133, 83);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMatKhau.Location = new System.Drawing.Point(232, 80);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(214, 24);
            this.txtMatKhau.TabIndex = 4;
            // 
            // groupBoxLoaiTK
            // 
            this.groupBoxLoaiTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.groupBoxLoaiTK.Controls.Add(this.rBtnThuThu);
            this.groupBoxLoaiTK.Controls.Add(this.rBtnAdmin);
            this.groupBoxLoaiTK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxLoaiTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            this.groupBoxLoaiTK.Location = new System.Drawing.Point(12, 29);
            this.groupBoxLoaiTK.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxLoaiTK.Name = "groupBoxLoaiTK";
            this.groupBoxLoaiTK.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxLoaiTK.Size = new System.Drawing.Size(109, 72);
            this.groupBoxLoaiTK.TabIndex = 1;
            this.groupBoxLoaiTK.TabStop = false;
            this.groupBoxLoaiTK.Text = "Loại tài khoản";
            // 
            // rBtnThuThu
            // 
            this.rBtnThuThu.AutoSize = true;
            this.rBtnThuThu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rBtnThuThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rBtnThuThu.Location = new System.Drawing.Point(9, 44);
            this.rBtnThuThu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rBtnThuThu.Name = "rBtnThuThu";
            this.rBtnThuThu.Size = new System.Drawing.Size(66, 19);
            this.rBtnThuThu.TabIndex = 1;
            this.rBtnThuThu.TabStop = true;
            this.rBtnThuThu.Text = "Thủ thư";
            this.rBtnThuThu.UseVisualStyleBackColor = true;
            // 
            // rBtnAdmin
            // 
            this.rBtnAdmin.AutoSize = true;
            this.rBtnAdmin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rBtnAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rBtnAdmin.Location = new System.Drawing.Point(9, 20);
            this.rBtnAdmin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rBtnAdmin.Name = "rBtnAdmin";
            this.rBtnAdmin.Size = new System.Drawing.Size(61, 19);
            this.rBtnAdmin.TabIndex = 0;
            this.rBtnAdmin.TabStop = true;
            this.rBtnAdmin.Text = "Admin";
            this.rBtnAdmin.UseVisualStyleBackColor = true;
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(232, 54);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(214, 24);
            this.txtTenDangNhap.TabIndex = 3;
            // 
            // pnl_Button
            // 
            this.pnl_Button.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Button.Controls.Add(this.btn_them);
            this.pnl_Button.Controls.Add(this.btnSua);
            this.pnl_Button.Controls.Add(this.btnXoa);
            this.pnl_Button.Location = new System.Drawing.Point(15, 182);
            this.pnl_Button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_Button.Name = "pnl_Button";
            this.pnl_Button.Size = new System.Drawing.Size(734, 35);
            this.pnl_Button.TabIndex = 2;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(253)))));
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(155)))));
            this.btnSua.Location = new System.Drawing.Point(122, 2);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(90, 31);
            this.btnSua.TabIndex = 8;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.btnXoa.Location = new System.Drawing.Point(233, 2);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(90, 31);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // panel_search
            // 
            this.panel_search.BackColor = System.Drawing.Color.White;
            this.panel_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_search.Controls.Add(this.lblSearchTitle);
            this.panel_search.Controls.Add(this.label4);
            this.panel_search.Controls.Add(this.txtTimKiem);
            this.panel_search.Controls.Add(this.btnTimKiem);
            this.panel_search.Location = new System.Drawing.Point(476, 63);
            this.panel_search.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel_search.Name = "panel_search";
            this.panel_search.Size = new System.Drawing.Size(274, 110);
            this.panel_search.TabIndex = 1;
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            this.lblSearchTitle.Location = new System.Drawing.Point(11, 6);
            this.lblSearchTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(143, 20);
            this.lblSearchTitle.TabIndex = 0;
            this.lblSearchTitle.Text = "Tìm kiếm tài khoản";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label4.Location = new System.Drawing.Point(13, 35);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tên tài khoản";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(15, 57);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(154, 24);
            this.txtTimKiem.TabIndex = 5;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(176, 55);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(82, 28);
            this.btnTimKiem.TabIndex = 6;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvDsUser
            // 
            this.dgvDsUser.AllowUserToAddRows = false;
            this.dgvDsUser.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.dgvDsUser.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDsUser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDsUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDsUser.BackgroundColor = System.Drawing.Color.White;
            this.dgvDsUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDsUser.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDsUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDsUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDsUser.ColumnHeadersHeight = 42;
            this.dgvDsUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(233)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDsUser.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDsUser.EnableHeadersVisualStyles = false;
            this.dgvDsUser.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(233)))), ((int)(((byte)(243)))));
            this.dgvDsUser.Location = new System.Drawing.Point(15, 244);
            this.dgvDsUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDsUser.MultiSelect = false;
            this.dgvDsUser.Name = "dgvDsUser";
            this.dgvDsUser.ReadOnly = true;
            this.dgvDsUser.RowHeadersVisible = false;
            this.dgvDsUser.RowHeadersWidth = 51;
            this.dgvDsUser.RowTemplate.Height = 36;
            this.dgvDsUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDsUser.Size = new System.Drawing.Size(734, 183);
            this.dgvDsUser.TabIndex = 10;
            this.dgvDsUser.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDsUser_RowEnter);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            this.lblTitle.Location = new System.Drawing.Point(9, 14);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ TÀI KHOẢN";
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(78)))), ((int)(((byte)(138)))));
            this.lblListTitle.Location = new System.Drawing.Point(15, 222);
            this.lblListTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(184, 20);
            this.lblListTitle.TabIndex = 3;
            this.lblListTitle.Text = "DANH SÁCH TÀI KHOẢN";
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_them.FlatAppearance.BorderSize = 0;
            this.btn_them.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_them.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_them.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(155)))));
            this.btn_them.Location = new System.Drawing.Point(13, 2);
            this.btn_them.Margin = new System.Windows.Forms.Padding(2);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(90, 31);
            this.btn_them.TabIndex = 10;
            this.btn_them.Text = "Thêm";
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.label1.Location = new System.Drawing.Point(133, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã tài khoản";
            // 
            // txtMaUser
            // 
            this.txtMaUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.txtMaUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaUser.Location = new System.Drawing.Point(232, 28);
            this.txtMaUser.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaUser.Name = "txtMaUser";
            this.txtMaUser.ReadOnly = true;
            this.txtMaUser.Size = new System.Drawing.Size(214, 24);
            this.txtMaUser.TabIndex = 2;
            // 
            // ucQLAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panel_Info);
            this.Controls.Add(this.panel_search);
            this.Controls.Add(this.pnl_Button);
            this.Controls.Add(this.lblListTitle);
            this.Controls.Add(this.dgvDsUser);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ucQLAccount";
            this.Size = new System.Drawing.Size(764, 441);
            this.Load += new System.EventHandler(this.ucQLAccount_Load);
            this.panel_Info.ResumeLayout(false);
            this.panel_Info.PerformLayout();
            this.groupBoxLoaiTK.ResumeLayout(false);
            this.groupBoxLoaiTK.PerformLayout();
            this.pnl_Button.ResumeLayout(false);
            this.panel_search.ResumeLayout(false);
            this.panel_search.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDsUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_Info;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTenDangNhap;

        private System.Windows.Forms.Panel pnl_Button;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;

        private System.Windows.Forms.Panel panel_search;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTimKiem;

        private System.Windows.Forms.DataGridView dgvDsUser;
        private System.Windows.Forms.GroupBox groupBoxLoaiTK;
        private System.Windows.Forms.RadioButton rBtnAdmin;
        private System.Windows.Forms.RadioButton rBtnThuThu;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaUser;
    }
}

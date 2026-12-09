
namespace QuanLyThuVien
{
    partial class ucQLSach_Chung
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnl_Content = new System.Windows.Forms.Panel();
            this.pnl_sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnSach = new System.Windows.Forms.Button();
            this.btnTheLoai = new System.Windows.Forms.Button();
            this.btnTG = new System.Windows.Forms.Button();
            this.btnNXB = new System.Windows.Forms.Button();
            this.pnl_sidebar.SuspendLayout();
            this.pnlHeading.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Content
            // 
            this.pnl_Content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.pnl_Content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Content.Location = new System.Drawing.Point(0, 73);
            this.pnl_Content.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_Content.Size = new System.Drawing.Size(792, 432);
            this.pnl_Content.TabIndex = 1;
            // 
            // pnl_sidebar
            // 
            this.pnl_sidebar.BackColor = System.Drawing.Color.White;
            this.pnl_sidebar.Controls.Add(this.pnlHeading);
            this.pnl_sidebar.Controls.Add(this.btnSach);
            this.pnl_sidebar.Controls.Add(this.btnTheLoai);
            this.pnl_sidebar.Controls.Add(this.btnTG);
            this.pnl_sidebar.Controls.Add(this.btnNXB);
            this.pnl_sidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_sidebar.Location = new System.Drawing.Point(0, 0);
            this.pnl_sidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_sidebar.Name = "pnl_sidebar";
            this.pnl_sidebar.Padding = new System.Windows.Forms.Padding(11, 4, 8, 4);
            this.pnl_sidebar.Size = new System.Drawing.Size(792, 73);
            this.pnl_sidebar.TabIndex = 0;
            this.pnl_sidebar.WrapContents = false;
            // 
            // pnlHeading
            // 
            this.pnlHeading.BackColor = System.Drawing.Color.White;
            this.pnlHeading.Controls.Add(this.lblTitle);
            this.pnlHeading.Controls.Add(this.lblSubtitle);
            this.pnlHeading.Location = new System.Drawing.Point(11, 4);
            this.pnlHeading.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeading.Name = "pnlHeading";
            this.pnlHeading.Size = new System.Drawing.Size(285, 65);
            this.pnlHeading.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(190, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ SÁCH";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(5, 31);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(254, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Quản lý sách, thể loại, tác giả và nhà xuất bản";
            // 
            // btnSach
            // 
            this.btnSach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(190)))));
            this.btnSach.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSach.FlatAppearance.BorderSize = 0;
            this.btnSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSach.ForeColor = System.Drawing.Color.White;
            this.btnSach.Location = new System.Drawing.Point(296, 21);
            this.btnSach.Margin = new System.Windows.Forms.Padding(0, 17, 6, 0);
            this.btnSach.Name = "btnSach";
            this.btnSach.Size = new System.Drawing.Size(98, 39);
            this.btnSach.TabIndex = 1;
            this.btnSach.Text = "SÁCH";
            this.btnSach.UseVisualStyleBackColor = false;
            this.btnSach.Click += new System.EventHandler(this.btnSach_Click);
            // 
            // btnTheLoai
            // 
            this.btnTheLoai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.btnTheLoai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTheLoai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.btnTheLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTheLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTheLoai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnTheLoai.Location = new System.Drawing.Point(400, 21);
            this.btnTheLoai.Margin = new System.Windows.Forms.Padding(0, 17, 6, 0);
            this.btnTheLoai.Name = "btnTheLoai";
            this.btnTheLoai.Size = new System.Drawing.Size(98, 39);
            this.btnTheLoai.TabIndex = 2;
            this.btnTheLoai.Text = "THỂ LOẠI";
            this.btnTheLoai.UseVisualStyleBackColor = false;
            this.btnTheLoai.Click += new System.EventHandler(this.btnTheLoai_Click);
            // 
            // btnTG
            // 
            this.btnTG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.btnTG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTG.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.btnTG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTG.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnTG.Location = new System.Drawing.Point(504, 21);
            this.btnTG.Margin = new System.Windows.Forms.Padding(0, 17, 6, 0);
            this.btnTG.Name = "btnTG";
            this.btnTG.Size = new System.Drawing.Size(98, 39);
            this.btnTG.TabIndex = 3;
            this.btnTG.Text = "TÁC GIẢ";
            this.btnTG.UseVisualStyleBackColor = false;
            this.btnTG.Click += new System.EventHandler(this.btnTG_Click);
            // 
            // btnNXB
            // 
            this.btnNXB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.btnNXB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNXB.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.btnNXB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNXB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnNXB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnNXB.Location = new System.Drawing.Point(608, 21);
            this.btnNXB.Margin = new System.Windows.Forms.Padding(0, 17, 0, 0);
            this.btnNXB.Name = "btnNXB";
            this.btnNXB.Size = new System.Drawing.Size(134, 39);
            this.btnNXB.TabIndex = 4;
            this.btnNXB.Text = "NHÀ XUẤT BẢN";
            this.btnNXB.UseVisualStyleBackColor = false;
            this.btnNXB.Click += new System.EventHandler(this.btnNXB_Click);
            // 
            // ucQLSach_Chung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.pnl_Content);
            this.Controls.Add(this.pnl_sidebar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(769, 505);
            this.Name = "ucQLSach_Chung";
            this.Size = new System.Drawing.Size(792, 505);
            this.pnl_sidebar.ResumeLayout(false);
            this.pnlHeading.ResumeLayout(false);
            this.pnlHeading.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.FlowLayoutPanel pnl_sidebar;
        private System.Windows.Forms.Panel pnlHeading;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnSach;
        private System.Windows.Forms.Button btnTheLoai;
        private System.Windows.Forms.Button btnTG;
        private System.Windows.Forms.Button btnNXB;
    }
}

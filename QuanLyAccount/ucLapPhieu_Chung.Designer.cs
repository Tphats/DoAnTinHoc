
namespace QuanLyThuVien
{
    partial class ucLapPhieu_Chung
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
            this.pnl_sidebar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnPM = new System.Windows.Forms.Button();
            this.btnPT = new System.Windows.Forms.Button();
            this.pnl_Content = new System.Windows.Forms.Panel();
            this.pnl_sidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_sidebar
            // 
            this.pnl_sidebar.BackColor = System.Drawing.Color.White;
            this.pnl_sidebar.Controls.Add(this.lblTitle);
            this.pnl_sidebar.Controls.Add(this.lblSubtitle);
            this.pnl_sidebar.Controls.Add(this.btnPM);
            this.pnl_sidebar.Controls.Add(this.btnPT);
            this.pnl_sidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_sidebar.Location = new System.Drawing.Point(0, 0);
            this.pnl_sidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_sidebar.Name = "pnl_sidebar";
            this.pnl_sidebar.Size = new System.Drawing.Size(792, 73);
            this.pnl_sidebar.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblTitle.Location = new System.Drawing.Point(15, 8);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(137, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LẬP PHIẾU";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(16, 35);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(240, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Tạo phiếu mượn sách và thực hiện trả sách";
            // 
            // btnPM
            // 
            this.btnPM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(190)))));
            this.btnPM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPM.FlatAppearance.BorderSize = 0;
            this.btnPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnPM.ForeColor = System.Drawing.Color.White;
            this.btnPM.Location = new System.Drawing.Point(414, 18);
            this.btnPM.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPM.Name = "btnPM";
            this.btnPM.Size = new System.Drawing.Size(191, 39);
            this.btnPM.TabIndex = 1;
            this.btnPM.Text = "LẬP PHIẾU MƯỢN";
            this.btnPM.UseVisualStyleBackColor = false;
            this.btnPM.Click += new System.EventHandler(this.btnPM_Click);
            // 
            // btnPT
            // 
            this.btnPT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(253)))));
            this.btnPT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.btnPT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnPT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnPT.Location = new System.Drawing.Point(609, 18);
            this.btnPT.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPT.Name = "btnPT";
            this.btnPT.Size = new System.Drawing.Size(181, 39);
            this.btnPT.TabIndex = 2;
            this.btnPT.Text = "LẬP PHIẾU TRẢ";
            this.btnPT.UseVisualStyleBackColor = false;
            this.btnPT.Click += new System.EventHandler(this.btnPT_Click);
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
            // ucLapPhieu_Chung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.pnl_Content);
            this.Controls.Add(this.pnl_sidebar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(769, 505);
            this.Name = "ucLapPhieu_Chung";
            this.Size = new System.Drawing.Size(792, 505);
            this.pnl_sidebar.ResumeLayout(false);
            this.pnl_sidebar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_sidebar;
        private System.Windows.Forms.Button btnPM;
        private System.Windows.Forms.Button btnPT;
        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
    }
}

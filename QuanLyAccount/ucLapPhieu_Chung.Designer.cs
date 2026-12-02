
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

            // pnl_sidebar
            this.pnl_sidebar.BackColor = System.Drawing.Color.White;
            this.pnl_sidebar.Controls.Add(this.lblTitle);
            this.pnl_sidebar.Controls.Add(this.lblSubtitle);
            this.pnl_sidebar.Controls.Add(this.btnPM);
            this.pnl_sidebar.Controls.Add(this.btnPT);
            this.pnl_sidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_sidebar.Location = new System.Drawing.Point(0, 0);
            this.pnl_sidebar.Name = "pnl_sidebar";
            this.pnl_sidebar.Size = new System.Drawing.Size(1056, 90);
            this.pnl_sidebar.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 16F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "LẬP PHIẾU";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(22, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text =
                "Tạo phiếu mượn sách và thực hiện trả sách";

            // btnPM
            this.btnPM.BackColor = System.Drawing.Color.FromArgb(25, 105, 190);
            this.btnPM.FlatAppearance.BorderSize = 0;
            this.btnPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPM.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnPM.ForeColor = System.Drawing.Color.White;
            this.btnPM.Location = new System.Drawing.Point(600, 22);
            this.btnPM.Name = "btnPM";
            this.btnPM.Size = new System.Drawing.Size(190, 48);
            this.btnPM.TabIndex = 1;
            this.btnPM.Text = "LẬP PHIẾU MƯỢN";
            this.btnPM.UseVisualStyleBackColor = false;
            this.btnPM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPM.Click += new System.EventHandler(this.btnPM_Click);

            // btnPT
            this.btnPT.BackColor = System.Drawing.Color.FromArgb(238, 245, 253);
            this.btnPT.FlatAppearance.BorderSize = 1;
            this.btnPT.FlatAppearance.BorderColor =
                System.Drawing.Color.FromArgb(190, 210, 235);
            this.btnPT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPT.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnPT.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160);
            this.btnPT.Location = new System.Drawing.Point(800, 22);
            this.btnPT.Name = "btnPT";
            this.btnPT.Size = new System.Drawing.Size(190, 48);
            this.btnPT.TabIndex = 2;
            this.btnPT.Text = "LẬP PHIẾU TRẢ";
            this.btnPT.UseVisualStyleBackColor = false;
            this.btnPT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPT.Click += new System.EventHandler(this.btnPT_Click);

            // pnl_Content
            this.pnl_Content.BackColor =
                System.Drawing.Color.FromArgb(244, 248, 253);
            this.pnl_Content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Content.Location = new System.Drawing.Point(0, 90);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Padding = new System.Windows.Forms.Padding(5);
            this.pnl_Content.Size = new System.Drawing.Size(1056, 532);
            this.pnl_Content.TabIndex = 1;

            // ucLapPhieu_Chung
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.Controls.Add(this.pnl_Content);
            this.Controls.Add(this.pnl_sidebar);
            this.MinimumSize = new System.Drawing.Size(1025, 622);
            this.Name = "ucLapPhieu_Chung";
            this.Size = new System.Drawing.Size(1056, 622);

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

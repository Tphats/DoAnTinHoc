namespace QuanLyThuVien
{
    partial class ucQLPhieu_Chung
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
            this.pnl_Content = new System.Windows.Forms.Panel();
            this.pnl_sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPM = new System.Windows.Forms.Button();
            this.btnPT = new System.Windows.Forms.Button();
            this.pnl_sidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Content
            // 
            this.pnl_Content.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_Content.Location = new System.Drawing.Point(0, 55);
            this.pnl_Content.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_Content.Name = "pnl_Content";
            this.pnl_Content.Size = new System.Drawing.Size(1056, 567);
            this.pnl_Content.TabIndex = 5;
            // 
            // pnl_sidebar
            // 
            this.pnl_sidebar.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnl_sidebar.Controls.Add(this.btnPM);
            this.pnl_sidebar.Controls.Add(this.btnPT);
            this.pnl_sidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_sidebar.Location = new System.Drawing.Point(0, 0);
            this.pnl_sidebar.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_sidebar.Name = "pnl_sidebar";
            this.pnl_sidebar.Size = new System.Drawing.Size(1056, 47);
            this.pnl_sidebar.TabIndex = 6;
            // 
            // btnPM
            // 
            this.btnPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnPM.Location = new System.Drawing.Point(4, 4);
            this.btnPM.Margin = new System.Windows.Forms.Padding(4);
            this.btnPM.Name = "btnPM";
            this.btnPM.Size = new System.Drawing.Size(252, 43);
            this.btnPM.TabIndex = 0;
            this.btnPM.Text = "Phiếu mượn";
            this.btnPM.UseVisualStyleBackColor = true;
            this.btnPM.Click += new System.EventHandler(this.btnPM_Click);
            // 
            // btnPT
            // 
            this.btnPT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnPT.Location = new System.Drawing.Point(264, 4);
            this.btnPT.Margin = new System.Windows.Forms.Padding(4);
            this.btnPT.Name = "btnPT";
            this.btnPT.Size = new System.Drawing.Size(264, 43);
            this.btnPT.TabIndex = 3;
            this.btnPT.Text = "Phiếu trả";
            this.btnPT.UseVisualStyleBackColor = true;
            this.btnPT.Click += new System.EventHandler(this.btnPT_Click);
            // 
            // ucQLPhieu_Chung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Controls.Add(this.pnl_sidebar);
            this.Controls.Add(this.pnl_Content);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1025, 622);
            this.Name = "ucQLPhieu_Chung";
            this.Size = new System.Drawing.Size(1056, 622);
            this.pnl_sidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_Content;
        private System.Windows.Forms.FlowLayoutPanel pnl_sidebar;
        private System.Windows.Forms.Button btnPM;
        private System.Windows.Forms.Button btnPT;
    }
}

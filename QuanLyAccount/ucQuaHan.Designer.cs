namespace QuanLyThuVien
{
    partial class ucQuaHan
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
            this.DgvQuaHan = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQuaHan = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DgvQuaHan)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DgvQuaHan
            // 
            this.DgvQuaHan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DgvQuaHan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvQuaHan.Location = new System.Drawing.Point(3, 124);
            this.DgvQuaHan.Name = "DgvQuaHan";
            this.DgvQuaHan.RowHeadersWidth = 51;
            this.DgvQuaHan.RowTemplate.Height = 24;
            this.DgvQuaHan.Size = new System.Drawing.Size(1050, 495);
            this.DgvQuaHan.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtQuaHan);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1056, 117);
            this.panel1.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(23, 36);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Tổng Quá hạn";
            // 
            // txtQuaHan
            // 
            this.txtQuaHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.txtQuaHan.Location = new System.Drawing.Point(160, 25);
            this.txtQuaHan.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuaHan.Multiline = true;
            this.txtQuaHan.Name = "txtQuaHan";
            this.txtQuaHan.ReadOnly = true;
            this.txtQuaHan.Size = new System.Drawing.Size(61, 47);
            this.txtQuaHan.TabIndex = 4;
            // 
            // ucQuaHan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.DgvQuaHan);
            this.Name = "ucQuaHan";
            this.Size = new System.Drawing.Size(1056, 622);
            ((System.ComponentModel.ISupportInitialize)(this.DgvQuaHan)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView DgvQuaHan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQuaHan;
    }
}

namespace DoAnTinHoc2026.Views
{
    partial class FormMain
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
            this.pn1menu = new System.Windows.Forms.Panel();
            this.btnQuanLySan = new System.Windows.Forms.Button();
            this.btnLichSuMenu = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.btnThongKeMenu = new System.Windows.Forms.Button();
            this.btnThanhToanMenu = new System.Windows.Forms.Button();
            this.flpDanhSachSan = new System.Windows.Forms.FlowLayoutPanel();
            this.pn1menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn1menu
            // 
            this.pn1menu.Controls.Add(this.btnQuanLySan);
            this.pn1menu.Controls.Add(this.btnLichSuMenu);
            this.pn1menu.Controls.Add(this.btnDangXuat);
            this.pn1menu.Controls.Add(this.lblTaiKhoan);
            this.pn1menu.Controls.Add(this.btnThongKeMenu);
            this.pn1menu.Controls.Add(this.btnThanhToanMenu);
            this.pn1menu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn1menu.Location = new System.Drawing.Point(0, 0);
            this.pn1menu.Name = "pn1menu";
            this.pn1menu.Size = new System.Drawing.Size(934, 65);
            this.pn1menu.TabIndex = 0;
            // 
            // btnQuanLySan
            // 
            this.btnQuanLySan.Location = new System.Drawing.Point(246, 25);
            this.btnQuanLySan.Name = "btnQuanLySan";
            this.btnQuanLySan.Size = new System.Drawing.Size(129, 34);
            this.btnQuanLySan.TabIndex = 5;
            this.btnQuanLySan.Text = "Quản lý sân";
            this.btnQuanLySan.UseVisualStyleBackColor = true;
            this.btnQuanLySan.Click += new System.EventHandler(this.btnQuanLySan_Click);
            // 
            // btnLichSuMenu
            // 
            this.btnLichSuMenu.Location = new System.Drawing.Point(411, 25);
            this.btnLichSuMenu.Name = "btnLichSuMenu";
            this.btnLichSuMenu.Size = new System.Drawing.Size(129, 34);
            this.btnLichSuMenu.TabIndex = 5;
            this.btnLichSuMenu.Text = "Lịch sử đặt sân";
            this.btnLichSuMenu.UseVisualStyleBackColor = true;
            this.btnLichSuMenu.Click += new System.EventHandler(this.btnLichSuMenu_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.Location = new System.Drawing.Point(859, 3);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(75, 23);
            this.btnDangXuat.TabIndex = 4;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTaiKhoan.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(99, 22);
            this.lblTaiKhoan.TabIndex = 3;
            this.lblTaiKhoan.Text = "Tài khoản:";
            // 
            // btnThongKeMenu
            // 
            this.btnThongKeMenu.Location = new System.Drawing.Point(712, 25);
            this.btnThongKeMenu.Name = "btnThongKeMenu";
            this.btnThongKeMenu.Size = new System.Drawing.Size(126, 34);
            this.btnThongKeMenu.TabIndex = 2;
            this.btnThongKeMenu.Text = "Xem Thống Kê";
            this.btnThongKeMenu.UseVisualStyleBackColor = true;
            // 
            // btnThanhToanMenu
            // 
            this.btnThanhToanMenu.Location = new System.Drawing.Point(561, 25);
            this.btnThanhToanMenu.Name = "btnThanhToanMenu";
            this.btnThanhToanMenu.Size = new System.Drawing.Size(129, 34);
            this.btnThanhToanMenu.TabIndex = 1;
            this.btnThanhToanMenu.Text = "Thanh Toán";
            this.btnThanhToanMenu.UseVisualStyleBackColor = true;
            this.btnThanhToanMenu.Click += new System.EventHandler(this.btnThanhToanMenu_Click);
            // 
            // flpDanhSachSan
            // 
            this.flpDanhSachSan.AutoScroll = true;
            this.flpDanhSachSan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDanhSachSan.Location = new System.Drawing.Point(0, 65);
            this.flpDanhSachSan.Name = "flpDanhSachSan";
            this.flpDanhSachSan.Size = new System.Drawing.Size(934, 496);
            this.flpDanhSachSan.TabIndex = 1;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 561);
            this.Controls.Add(this.flpDanhSachSan);
            this.Controls.Add(this.pn1menu);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Đặt Sân";
            this.pn1menu.ResumeLayout(false);
            this.pn1menu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pn1menu;
        private System.Windows.Forms.FlowLayoutPanel flpDanhSachSan;
        private System.Windows.Forms.Button btnThongKeMenu;
        private System.Windows.Forms.Button btnThanhToanMenu;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnLichSuMenu;
        private System.Windows.Forms.Button btnQuanLySan;
    }
}
namespace TieuLuan_Demo
{
    partial class frmThemPhieuMuon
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_QuayLai = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.date_NgayMuon = new System.Windows.Forms.DateTimePicker();
            this.lbl_NgayTra = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cbx_MaDG = new System.Windows.Forms.ComboBox();
            this.lbl_NoHienTai = new System.Windows.Forms.Label();
            this.lbl_TenDG = new System.Windows.Forms.Label();
            this.lbl_TheLoaiSach = new System.Windows.Forms.Label();
            this.lbl_TenSach = new System.Windows.Forms.Label();
            this.cbx_MaCuonSach = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_SoLuongCon = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(130, 38);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(952, 710);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_QuayLai);
            this.panel4.Controls.Add(this.btn_Them);
            this.panel4.Controls.Add(this.date_NgayMuon);
            this.panel4.Controls.Add(this.lbl_NgayTra);
            this.panel4.Controls.Add(this.label13);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.panel9);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 391);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(952, 319);
            this.panel4.TabIndex = 2;
            // 
            // btn_QuayLai
            // 
            this.btn_QuayLai.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_QuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_QuayLai.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QuayLai.ForeColor = System.Drawing.Color.Lavender;
            this.btn_QuayLai.Location = new System.Drawing.Point(708, 249);
            this.btn_QuayLai.Name = "btn_QuayLai";
            this.btn_QuayLai.Size = new System.Drawing.Size(158, 52);
            this.btn_QuayLai.TabIndex = 19;
            this.btn_QuayLai.Text = "Quay lại";
            this.btn_QuayLai.UseVisualStyleBackColor = false;
            this.btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // btn_Them
            // 
            this.btn_Them.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Them.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Them.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Them.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Them.Location = new System.Drawing.Point(84, 249);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(158, 52);
            this.btn_Them.TabIndex = 18;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = false;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // date_NgayMuon
            // 
            this.date_NgayMuon.CustomFormat = "dd/MM/yyyy";
            this.date_NgayMuon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_NgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date_NgayMuon.Location = new System.Drawing.Point(201, 155);
            this.date_NgayMuon.Name = "date_NgayMuon";
            this.date_NgayMuon.Size = new System.Drawing.Size(196, 39);
            this.date_NgayMuon.TabIndex = 13;
            this.date_NgayMuon.ValueChanged += new System.EventHandler(this.date_NgayMuon_ValueChanged);
            // 
            // lbl_NgayTra
            // 
            this.lbl_NgayTra.AutoSize = true;
            this.lbl_NgayTra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NgayTra.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_NgayTra.Location = new System.Drawing.Point(618, 155);
            this.lbl_NgayTra.Name = "lbl_NgayTra";
            this.lbl_NgayTra.Size = new System.Drawing.Size(123, 32);
            this.lbl_NgayTra.TabIndex = 7;
            this.lbl_NgayTra.Text = "20/2/2026";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DarkBlue;
            this.label13.Location = new System.Drawing.Point(618, 106);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(104, 30);
            this.label13.TabIndex = 6;
            this.label13.Text = "Ngày trả";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(198, 106);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 30);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ngày mượn";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.SlateBlue;
            this.label4.Location = new System.Drawing.Point(378, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(209, 32);
            this.label4.TabIndex = 3;
            this.label4.Text = "Chi tiết mượn trả";
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.DarkBlue;
            this.panel9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel9.Location = new System.Drawing.Point(203, 13);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(557, 2);
            this.panel9.TabIndex = 2;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbl_SoLuongCon);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.cbx_MaDG);
            this.panel3.Controls.Add(this.lbl_NoHienTai);
            this.panel3.Controls.Add(this.lbl_TenDG);
            this.panel3.Controls.Add(this.lbl_TheLoaiSach);
            this.panel3.Controls.Add(this.lbl_TenSach);
            this.panel3.Controls.Add(this.cbx_MaCuonSach);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 100);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(952, 291);
            this.panel3.TabIndex = 1;
            // 
            // cbx_MaDG
            // 
            this.cbx_MaDG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_MaDG.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_MaDG.FormattingEnabled = true;
            this.cbx_MaDG.Location = new System.Drawing.Point(538, 88);
            this.cbx_MaDG.Name = "cbx_MaDG";
            this.cbx_MaDG.Size = new System.Drawing.Size(246, 40);
            this.cbx_MaDG.TabIndex = 15;
            this.cbx_MaDG.SelectedIndexChanged += new System.EventHandler(this.cbx_MaDG_SelectedIndexChanged);
            // 
            // lbl_NoHienTai
            // 
            this.lbl_NoHienTai.AutoSize = true;
            this.lbl_NoHienTai.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NoHienTai.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_NoHienTai.Location = new System.Drawing.Point(751, 187);
            this.lbl_NoHienTai.Name = "lbl_NoHienTai";
            this.lbl_NoHienTai.Size = new System.Drawing.Size(97, 32);
            this.lbl_NoHienTai.TabIndex = 14;
            this.lbl_NoHienTai.Text = "100.000";
            // 
            // lbl_TenDG
            // 
            this.lbl_TenDG.AutoSize = true;
            this.lbl_TenDG.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TenDG.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_TenDG.Location = new System.Drawing.Point(638, 136);
            this.lbl_TenDG.Name = "lbl_TenDG";
            this.lbl_TenDG.Size = new System.Drawing.Size(180, 32);
            this.lbl_TenDG.TabIndex = 13;
            this.lbl_TenDG.Text = "Phùng Tiến Đạt";
            // 
            // lbl_TheLoaiSach
            // 
            this.lbl_TheLoaiSach.AutoSize = true;
            this.lbl_TheLoaiSach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TheLoaiSach.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_TheLoaiSach.Location = new System.Drawing.Point(160, 185);
            this.lbl_TheLoaiSach.Name = "lbl_TheLoaiSach";
            this.lbl_TheLoaiSach.Size = new System.Drawing.Size(82, 32);
            this.lbl_TheLoaiSach.TabIndex = 12;
            this.lbl_TheLoaiSach.Text = "lịch sử";
            // 
            // lbl_TenSach
            // 
            this.lbl_TenSach.AutoSize = true;
            this.lbl_TenSach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TenSach.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_TenSach.Location = new System.Drawing.Point(131, 134);
            this.lbl_TenSach.Name = "lbl_TenSach";
            this.lbl_TenSach.Size = new System.Drawing.Size(87, 32);
            this.lbl_TenSach.TabIndex = 11;
            this.lbl_TenSach.Text = "Lịch sử";
            // 
            // cbx_MaCuonSach
            // 
            this.cbx_MaCuonSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_MaCuonSach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_MaCuonSach.FormattingEnabled = true;
            this.cbx_MaCuonSach.Location = new System.Drawing.Point(60, 88);
            this.cbx_MaCuonSach.Name = "cbx_MaCuonSach";
            this.cbx_MaCuonSach.Size = new System.Drawing.Size(199, 40);
            this.cbx_MaCuonSach.TabIndex = 9;
            this.cbx_MaCuonSach.SelectedIndexChanged += new System.EventHandler(this.cbx_MaCuonSach_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.DarkBlue;
            this.label12.Location = new System.Drawing.Point(533, 187);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(188, 30);
            this.label12.TabIndex = 8;
            this.label12.Text = "Tổng nợ hiện tại:\r\n";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DarkBlue;
            this.label11.Location = new System.Drawing.Point(533, 136);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(95, 30);
            this.label11.TabIndex = 7;
            this.label11.Text = "Họ tên: ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkBlue;
            this.label10.Location = new System.Drawing.Point(533, 55);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(128, 30);
            this.label10.TabIndex = 6;
            this.label10.Text = "Mã độc giả";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkBlue;
            this.label9.Location = new System.Drawing.Point(54, 187);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 30);
            this.label9.TabIndex = 5;
            this.label9.Text = "Thể loại:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkBlue;
            this.label8.Location = new System.Drawing.Point(54, 136);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 30);
            this.label8.TabIndex = 4;
            this.label8.Text = "Tên: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(54, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(154, 30);
            this.label7.TabIndex = 3;
            this.label7.Text = "Mã cuốn sách";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SlateBlue;
            this.label2.Location = new System.Drawing.Point(617, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Thông tin độc giả";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SlateBlue;
            this.label1.Location = new System.Drawing.Point(131, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thông tin cuốn sách";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DarkBlue;
            this.panel5.Location = new System.Drawing.Point(468, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(2, 290);
            this.panel5.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(952, 100);
            this.panel2.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.SlateBlue;
            this.label3.Location = new System.Drawing.Point(201, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(551, 60);
            this.label3.TabIndex = 2;
            this.label3.Text = "THÊM PHIẾU MƯỢN MỚI";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(55, 241);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 30);
            this.label6.TabIndex = 16;
            this.label6.Text = "Số lượng:";
            // 
            // lbl_SoLuongCon
            // 
            this.lbl_SoLuongCon.AutoSize = true;
            this.lbl_SoLuongCon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SoLuongCon.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_SoLuongCon.Location = new System.Drawing.Point(177, 239);
            this.lbl_SoLuongCon.Name = "lbl_SoLuongCon";
            this.lbl_SoLuongCon.Size = new System.Drawing.Size(82, 32);
            this.lbl_SoLuongCon.TabIndex = 17;
            this.lbl_SoLuongCon.Text = "lịch sử";
            // 
            // frmThongTinPhieuMuon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(1212, 815);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmThongTinPhieuMuon";
            this.Text = "frmThongPhieuMuonTra";
            this.Load += new System.EventHandler(this.frmThongPhieuMuonTra_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_NgayTra;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbx_MaCuonSach;
        private System.Windows.Forms.DateTimePicker date_NgayMuon;
        private System.Windows.Forms.Button btn_QuayLai;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Label lbl_NoHienTai;
        private System.Windows.Forms.Label lbl_TenDG;
        private System.Windows.Forms.Label lbl_TheLoaiSach;
        private System.Windows.Forms.Label lbl_TenSach;
        private System.Windows.Forms.ComboBox cbx_MaDG;
        private System.Windows.Forms.Label lbl_SoLuongCon;
        private System.Windows.Forms.Label label6;
    }
}
namespace TieuLuan_Demo
{
    partial class frmNhapSachDaCo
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btn_QuayLai = new System.Windows.Forms.Button();
            this.btn_Luu = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.txt_SoLuong = new System.Windows.Forms.TextBox();
            this.cbx_SachNhap = new System.Windows.Forms.ComboBox();
            this.btn_Them = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgv_SachNhap = new System.Windows.Forms.DataGridView();
            this.Cot_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_MaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoLuongNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_TongTien = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.data_Nhap = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SachNhap)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(88, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1056, 662);
            this.panel1.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btn_QuayLai);
            this.panel5.Controls.Add(this.btn_Luu);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(0, 564);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1056, 98);
            this.panel5.TabIndex = 3;
            // 
            // btn_QuayLai
            // 
            this.btn_QuayLai.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_QuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_QuayLai.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QuayLai.ForeColor = System.Drawing.Color.Lavender;
            this.btn_QuayLai.Location = new System.Drawing.Point(823, 24);
            this.btn_QuayLai.Name = "btn_QuayLai";
            this.btn_QuayLai.Size = new System.Drawing.Size(159, 57);
            this.btn_QuayLai.TabIndex = 1;
            this.btn_QuayLai.Text = "Quay lại";
            this.btn_QuayLai.UseVisualStyleBackColor = false;
            this.btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // btn_Luu
            // 
            this.btn_Luu.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Luu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Luu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Luu.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Luu.Location = new System.Drawing.Point(137, 24);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(145, 57);
            this.btn_Luu.TabIndex = 0;
            this.btn_Luu.Text = "Lưu";
            this.btn_Luu.UseVisualStyleBackColor = false;
            this.btn_Luu.Click += new System.EventHandler(this.btn_Luu_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.txt_SoLuong);
            this.panel4.Controls.Add(this.cbx_SachNhap);
            this.panel4.Controls.Add(this.btn_Them);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel4.Location = new System.Drawing.Point(0, 448);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1056, 116);
            this.panel4.TabIndex = 2;
            // 
            // txt_SoLuong
            // 
            this.txt_SoLuong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_SoLuong.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_SoLuong.Location = new System.Drawing.Point(646, 62);
            this.txt_SoLuong.Name = "txt_SoLuong";
            this.txt_SoLuong.Size = new System.Drawing.Size(207, 38);
            this.txt_SoLuong.TabIndex = 7;
            // 
            // cbx_SachNhap
            // 
            this.cbx_SachNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_SachNhap.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_SachNhap.FormattingEnabled = true;
            this.cbx_SachNhap.Location = new System.Drawing.Point(20, 54);
            this.cbx_SachNhap.Name = "cbx_SachNhap";
            this.cbx_SachNhap.Size = new System.Drawing.Size(572, 46);
            this.cbx_SachNhap.TabIndex = 6;
            // 
            // btn_Them
            // 
            this.btn_Them.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Them.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Them.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Them.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Them.Location = new System.Drawing.Point(874, 60);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(108, 47);
            this.btn_Them.TabIndex = 5;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = false;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(650, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(171, 32);
            this.label5.TabIndex = 4;
            this.label5.Text = "Số lượng nhập";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(167, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 32);
            this.label4.TabIndex = 3;
            this.label4.Text = "Sách nhập";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgv_SachNhap);
            this.panel3.Controls.Add(this.lbl_TongTien);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 100);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1056, 348);
            this.panel3.TabIndex = 1;
            // 
            // dgv_SachNhap
            // 
            this.dgv_SachNhap.AllowUserToAddRows = false;
            this.dgv_SachNhap.AllowUserToDeleteRows = false;
            this.dgv_SachNhap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_SachNhap.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_SachNhap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_SachNhap.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_SachNhap.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_SachNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_SachNhap.ColumnHeadersHeight = 40;
            this.dgv_SachNhap.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_ID,
            this.Cot_MaSach,
            this.Cot_TenSach,
            this.Cot_DonGia,
            this.Cot_SoLuongNhap,
            this.Cot_ThanhTien});
            this.dgv_SachNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgv_SachNhap.EnableHeadersVisualStyles = false;
            this.dgv_SachNhap.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_SachNhap.Location = new System.Drawing.Point(0, 0);
            this.dgv_SachNhap.MultiSelect = false;
            this.dgv_SachNhap.Name = "dgv_SachNhap";
            this.dgv_SachNhap.ReadOnly = true;
            this.dgv_SachNhap.RowHeadersVisible = false;
            this.dgv_SachNhap.RowHeadersWidth = 62;
            this.dgv_SachNhap.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgv_SachNhap.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_SachNhap.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_SachNhap.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_SachNhap.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_SachNhap.RowTemplate.Height = 35;
            this.dgv_SachNhap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_SachNhap.Size = new System.Drawing.Size(1056, 295);
            this.dgv_SachNhap.TabIndex = 4;
            this.dgv_SachNhap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_SachNhap_KeyDown);
            // 
            // Cot_ID
            // 
            this.Cot_ID.DataPropertyName = "idSach";
            this.Cot_ID.HeaderText = "ID";
            this.Cot_ID.MinimumWidth = 8;
            this.Cot_ID.Name = "Cot_ID";
            this.Cot_ID.ReadOnly = true;
            this.Cot_ID.Visible = false;
            // 
            // Cot_MaSach
            // 
            this.Cot_MaSach.DataPropertyName = "MaSach";
            this.Cot_MaSach.HeaderText = "Mã sách";
            this.Cot_MaSach.MinimumWidth = 8;
            this.Cot_MaSach.Name = "Cot_MaSach";
            this.Cot_MaSach.ReadOnly = true;
            // 
            // Cot_TenSach
            // 
            this.Cot_TenSach.DataPropertyName = "TenSach";
            this.Cot_TenSach.HeaderText = "Tên sách";
            this.Cot_TenSach.MinimumWidth = 8;
            this.Cot_TenSach.Name = "Cot_TenSach";
            this.Cot_TenSach.ReadOnly = true;
            // 
            // Cot_DonGia
            // 
            this.Cot_DonGia.DataPropertyName = "DonGia";
            this.Cot_DonGia.HeaderText = "Đơn giá";
            this.Cot_DonGia.MinimumWidth = 8;
            this.Cot_DonGia.Name = "Cot_DonGia";
            this.Cot_DonGia.ReadOnly = true;
            // 
            // Cot_SoLuongNhap
            // 
            this.Cot_SoLuongNhap.DataPropertyName = "SoLuongNhap";
            this.Cot_SoLuongNhap.HeaderText = "Số lượng nhập";
            this.Cot_SoLuongNhap.MinimumWidth = 8;
            this.Cot_SoLuongNhap.Name = "Cot_SoLuongNhap";
            this.Cot_SoLuongNhap.ReadOnly = true;
            // 
            // Cot_ThanhTien
            // 
            this.Cot_ThanhTien.DataPropertyName = "ThanhTien";
            this.Cot_ThanhTien.HeaderText = "Thành tiền";
            this.Cot_ThanhTien.MinimumWidth = 8;
            this.Cot_ThanhTien.Name = "Cot_ThanhTien";
            this.Cot_ThanhTien.ReadOnly = true;
            // 
            // lbl_TongTien
            // 
            this.lbl_TongTien.AutoSize = true;
            this.lbl_TongTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TongTien.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_TongTien.Location = new System.Drawing.Point(581, 298);
            this.lbl_TongTien.Name = "lbl_TongTien";
            this.lbl_TongTien.Size = new System.Drawing.Size(122, 32);
            this.lbl_TongTien.TabIndex = 2;
            this.lbl_TongTien.Text = "Tổng tiền:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.data_Nhap);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1056, 100);
            this.panel2.TabIndex = 0;
            // 
            // data_Nhap
            // 
            this.data_Nhap.CustomFormat = "dd/MM/yyyy";
            this.data_Nhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.data_Nhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.data_Nhap.Location = new System.Drawing.Point(484, 62);
            this.data_Nhap.Name = "data_Nhap";
            this.data_Nhap.Size = new System.Drawing.Size(200, 35);
            this.data_Nhap.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(347, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày nhập";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SlateBlue;
            this.label1.Location = new System.Drawing.Point(317, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(423, 60);
            this.label1.TabIndex = 0;
            this.label1.Text = "PHIẾU NHẬP SÁCH";
            // 
            // frmNhapSachDaCo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(1232, 750);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmNhapSachDaCo";
            this.Text = "frmNhapSachDaCo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmNhapSachDaCo_Load);
            this.panel1.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SachNhap)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DateTimePicker data_Nhap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_QuayLai;
        private System.Windows.Forms.Button btn_Luu;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_TongTien;
        private System.Windows.Forms.TextBox txt_SoLuong;
        private System.Windows.Forms.ComboBox cbx_SachNhap;
        private System.Windows.Forms.DataGridView dgv_SachNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoLuongNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ThanhTien;
    }
}
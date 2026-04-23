namespace TieuLuan_Demo
{
    partial class frmQLMT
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgv_MT = new System.Windows.Forms.DataGridView();
            this.Cot_SoPhieuMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_MaDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_HanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NgayTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoTienPhat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_TraSach = new System.Windows.Forms.Button();
            this.cbx_MuonTraTinhTrang = new System.Windows.Forms.ComboBox();
            this.btn_Loc = new System.Windows.Forms.Button();
            this.btn_Load = new System.Windows.Forms.Button();
            this.btn_ThemPhieu = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MT)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgv_MT);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 128);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1459, 600);
            this.panel2.TabIndex = 1;
            // 
            // dgv_MT
            // 
            this.dgv_MT.AllowUserToAddRows = false;
            this.dgv_MT.AllowUserToDeleteRows = false;
            this.dgv_MT.AllowUserToResizeColumns = false;
            this.dgv_MT.AllowUserToResizeRows = false;
            this.dgv_MT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_MT.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_MT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_MT.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_MT.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_MT.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_MT.ColumnHeadersHeight = 40;
            this.dgv_MT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_SoPhieuMuon,
            this.Cot_TenSach,
            this.Cot_MaDocGia,
            this.Cot_NgayMuon,
            this.Cot_HanTra,
            this.Cot_NgayTra,
            this.Cot_SoTienPhat,
            this.Cot_TrangThai});
            this.dgv_MT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_MT.EnableHeadersVisualStyles = false;
            this.dgv_MT.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_MT.Location = new System.Drawing.Point(0, 0);
            this.dgv_MT.MultiSelect = false;
            this.dgv_MT.Name = "dgv_MT";
            this.dgv_MT.ReadOnly = true;
            this.dgv_MT.RowHeadersVisible = false;
            this.dgv_MT.RowHeadersWidth = 62;
            this.dgv_MT.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_MT.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_MT.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_MT.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_MT.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_MT.RowTemplate.Height = 35;
            this.dgv_MT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_MT.Size = new System.Drawing.Size(1459, 600);
            this.dgv_MT.TabIndex = 1;
            this.dgv_MT.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgv_MT_RowPrePaint);
            // 
            // Cot_SoPhieuMuon
            // 
            this.Cot_SoPhieuMuon.DataPropertyName = "SoPhieuMuonTra";
            this.Cot_SoPhieuMuon.HeaderText = "Số phiếu mượn";
            this.Cot_SoPhieuMuon.MinimumWidth = 8;
            this.Cot_SoPhieuMuon.Name = "Cot_SoPhieuMuon";
            this.Cot_SoPhieuMuon.ReadOnly = true;
            // 
            // Cot_TenSach
            // 
            this.Cot_TenSach.DataPropertyName = "TenTuaSach";
            this.Cot_TenSach.HeaderText = "Tên sách";
            this.Cot_TenSach.MinimumWidth = 8;
            this.Cot_TenSach.Name = "Cot_TenSach";
            this.Cot_TenSach.ReadOnly = true;
            // 
            // Cot_MaDocGia
            // 
            this.Cot_MaDocGia.DataPropertyName = "TenDocGia";
            this.Cot_MaDocGia.HeaderText = "Tên độc giả";
            this.Cot_MaDocGia.MinimumWidth = 8;
            this.Cot_MaDocGia.Name = "Cot_MaDocGia";
            this.Cot_MaDocGia.ReadOnly = true;
            // 
            // Cot_NgayMuon
            // 
            this.Cot_NgayMuon.DataPropertyName = "NgayMuon";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy";
            dataGridViewCellStyle2.NullValue = null;
            this.Cot_NgayMuon.DefaultCellStyle = dataGridViewCellStyle2;
            this.Cot_NgayMuon.HeaderText = "Ngày mượn";
            this.Cot_NgayMuon.MinimumWidth = 8;
            this.Cot_NgayMuon.Name = "Cot_NgayMuon";
            this.Cot_NgayMuon.ReadOnly = true;
            // 
            // Cot_HanTra
            // 
            this.Cot_HanTra.DataPropertyName = "HanTra";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.Cot_HanTra.DefaultCellStyle = dataGridViewCellStyle3;
            this.Cot_HanTra.HeaderText = "Hạn trả";
            this.Cot_HanTra.MinimumWidth = 8;
            this.Cot_HanTra.Name = "Cot_HanTra";
            this.Cot_HanTra.ReadOnly = true;
            // 
            // Cot_NgayTra
            // 
            this.Cot_NgayTra.DataPropertyName = "NgayTra";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            this.Cot_NgayTra.DefaultCellStyle = dataGridViewCellStyle4;
            this.Cot_NgayTra.HeaderText = "Ngày trả";
            this.Cot_NgayTra.MinimumWidth = 8;
            this.Cot_NgayTra.Name = "Cot_NgayTra";
            this.Cot_NgayTra.ReadOnly = true;
            // 
            // Cot_SoTienPhat
            // 
            this.Cot_SoTienPhat.DataPropertyName = "SoTienPhat";
            this.Cot_SoTienPhat.HeaderText = "Số tiền phạt";
            this.Cot_SoTienPhat.MinimumWidth = 8;
            this.Cot_SoTienPhat.Name = "Cot_SoTienPhat";
            this.Cot_SoTienPhat.ReadOnly = true;
            // 
            // Cot_TrangThai
            // 
            this.Cot_TrangThai.DataPropertyName = "TrangThai";
            this.Cot_TrangThai.HeaderText = "Trạng thái";
            this.Cot_TrangThai.MinimumWidth = 8;
            this.Cot_TrangThai.Name = "Cot_TrangThai";
            this.Cot_TrangThai.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1459, 128);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_TraSach);
            this.panel4.Controls.Add(this.cbx_MuonTraTinhTrang);
            this.panel4.Controls.Add(this.btn_Loc);
            this.panel4.Controls.Add(this.btn_Load);
            this.panel4.Controls.Add(this.btn_ThemPhieu);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 53);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1459, 54);
            this.panel4.TabIndex = 2;
            // 
            // btn_TraSach
            // 
            this.btn_TraSach.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_TraSach.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_TraSach.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TraSach.ForeColor = System.Drawing.Color.Lavender;
            this.btn_TraSach.Location = new System.Drawing.Point(416, 0);
            this.btn_TraSach.Name = "btn_TraSach";
            this.btn_TraSach.Size = new System.Drawing.Size(248, 54);
            this.btn_TraSach.TabIndex = 4;
            this.btn_TraSach.Text = "Phiếu trả sách";
            this.btn_TraSach.UseVisualStyleBackColor = false;
            this.btn_TraSach.Click += new System.EventHandler(this.btn_TraSach_Click);
            // 
            // cbx_MuonTraTinhTrang
            // 
            this.cbx_MuonTraTinhTrang.Dock = System.Windows.Forms.DockStyle.Right;
            this.cbx_MuonTraTinhTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_MuonTraTinhTrang.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_MuonTraTinhTrang.FormattingEnabled = true;
            this.cbx_MuonTraTinhTrang.Location = new System.Drawing.Point(998, 0);
            this.cbx_MuonTraTinhTrang.Name = "cbx_MuonTraTinhTrang";
            this.cbx_MuonTraTinhTrang.Size = new System.Drawing.Size(237, 46);
            this.cbx_MuonTraTinhTrang.TabIndex = 3;
            this.cbx_MuonTraTinhTrang.SelectedIndexChanged += new System.EventHandler(this.cbx_MuonTraTinhTrang_SelectedIndexChanged);
            // 
            // btn_Loc
            // 
            this.btn_Loc.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Loc.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Loc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Loc.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Loc.Location = new System.Drawing.Point(1235, 0);
            this.btn_Loc.Name = "btn_Loc";
            this.btn_Loc.Size = new System.Drawing.Size(224, 54);
            this.btn_Loc.TabIndex = 2;
            this.btn_Loc.Text = "Lọc tình trạng";
            this.btn_Loc.UseVisualStyleBackColor = false;
            // 
            // btn_Load
            // 
            this.btn_Load.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Load.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Load.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Load.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Load.Location = new System.Drawing.Point(248, 0);
            this.btn_Load.Name = "btn_Load";
            this.btn_Load.Size = new System.Drawing.Size(168, 54);
            this.btn_Load.TabIndex = 1;
            this.btn_Load.Text = "Load";
            this.btn_Load.UseVisualStyleBackColor = false;
            this.btn_Load.Click += new System.EventHandler(this.btn_Load_Click);
            // 
            // btn_ThemPhieu
            // 
            this.btn_ThemPhieu.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemPhieu.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThemPhieu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemPhieu.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemPhieu.Location = new System.Drawing.Point(0, 0);
            this.btn_ThemPhieu.Name = "btn_ThemPhieu";
            this.btn_ThemPhieu.Size = new System.Drawing.Size(248, 54);
            this.btn_ThemPhieu.TabIndex = 0;
            this.btn_ThemPhieu.Text = "Thêm phiếu";
            this.btn_ThemPhieu.UseVisualStyleBackColor = false;
            this.btn_ThemPhieu.Click += new System.EventHandler(this.btn_ThemPhieu_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.textBox1);
            this.panel3.Controls.Add(this.btn_TimKiem);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1459, 53);
            this.panel3.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(998, 0);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(237, 45);
            this.textBox1.TabIndex = 3;
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_TimKiem.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_TimKiem.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem.ForeColor = System.Drawing.Color.Lavender;
            this.btn_TimKiem.Location = new System.Drawing.Point(1235, 0);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(224, 53);
            this.btn_TimKiem.TabIndex = 2;
            this.btn_TimKiem.Text = "Tìm kiếm";
            this.btn_TimKiem.UseVisualStyleBackColor = false;
            // 
            // frmQLMT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1459, 728);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQLMT";
            this.Text = "frmQLMT";
            this.Load += new System.EventHandler(this.frmQLMT_Load);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MT)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ComboBox cbx_MuonTraTinhTrang;
        private System.Windows.Forms.Button btn_Loc;
        private System.Windows.Forms.Button btn_Load;
        private System.Windows.Forms.Button btn_ThemPhieu;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn_TimKiem;
        private System.Windows.Forms.DataGridView dgv_MT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoPhieuMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_HanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NgayTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoTienPhat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TrangThai;
        private System.Windows.Forms.Button btn_TraSach;
    }
}
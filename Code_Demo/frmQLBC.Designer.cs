namespace TieuLuan_Demo
{
    partial class frmQLBC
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
            this.btn_ThongKeMuon = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dgv_BaoCao = new System.Windows.Forms.DataGridView();
            this.Cot_MaTheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenTheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoLuotMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_LuotMuon = new System.Windows.Forms.Label();
            this.btn_XuatBaoCao = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.date_DenNgay = new System.Windows.Forms.DateTimePicker();
            this.date_TuNgay = new System.Windows.Forms.DateTimePicker();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btn_ThongKe = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_BaoCao)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_ThongKeMuon);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1279, 134);
            this.panel1.TabIndex = 0;
            // 
            // btn_ThongKeMuon
            // 
            this.btn_ThongKeMuon.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThongKeMuon.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThongKeMuon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongKeMuon.ForeColor = System.Drawing.Color.SlateBlue;
            this.btn_ThongKeMuon.Location = new System.Drawing.Point(0, 0);
            this.btn_ThongKeMuon.Name = "btn_ThongKeMuon";
            this.btn_ThongKeMuon.Size = new System.Drawing.Size(280, 134);
            this.btn_ThongKeMuon.TabIndex = 0;
            this.btn_ThongKeMuon.Text = "Thống kê lượt mượn";
            this.btn_ThongKeMuon.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 134);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1279, 679);
            this.panel2.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControl1.ItemSize = new System.Drawing.Size(0, 1);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1279, 679);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Lavender;
            this.tabPage1.Controls.Add(this.panel4);
            this.tabPage1.Controls.Add(this.panel3);
            this.tabPage1.Location = new System.Drawing.Point(4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1271, 670);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dgv_BaoCao);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 137);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1265, 530);
            this.panel4.TabIndex = 2;
            // 
            // dgv_BaoCao
            // 
            this.dgv_BaoCao.AllowUserToAddRows = false;
            this.dgv_BaoCao.AllowUserToDeleteRows = false;
            this.dgv_BaoCao.AllowUserToResizeColumns = false;
            this.dgv_BaoCao.AllowUserToResizeRows = false;
            this.dgv_BaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_BaoCao.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_BaoCao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_BaoCao.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_BaoCao.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_BaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_BaoCao.ColumnHeadersHeight = 40;
            this.dgv_BaoCao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_MaTheLoai,
            this.Cot_TenTheLoai,
            this.Cot_SoLuotMuon});
            this.dgv_BaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_BaoCao.EnableHeadersVisualStyles = false;
            this.dgv_BaoCao.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_BaoCao.Location = new System.Drawing.Point(0, 0);
            this.dgv_BaoCao.MultiSelect = false;
            this.dgv_BaoCao.Name = "dgv_BaoCao";
            this.dgv_BaoCao.ReadOnly = true;
            this.dgv_BaoCao.RowHeadersVisible = false;
            this.dgv_BaoCao.RowHeadersWidth = 62;
            this.dgv_BaoCao.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_BaoCao.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_BaoCao.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_BaoCao.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_BaoCao.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_BaoCao.RowTemplate.Height = 35;
            this.dgv_BaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_BaoCao.Size = new System.Drawing.Size(1265, 530);
            this.dgv_BaoCao.TabIndex = 1;
            // 
            // Cot_MaTheLoai
            // 
            this.Cot_MaTheLoai.DataPropertyName = "MaTheLoai";
            this.Cot_MaTheLoai.HeaderText = "Mã thể loại";
            this.Cot_MaTheLoai.MinimumWidth = 8;
            this.Cot_MaTheLoai.Name = "Cot_MaTheLoai";
            this.Cot_MaTheLoai.ReadOnly = true;
            // 
            // Cot_TenTheLoai
            // 
            this.Cot_TenTheLoai.DataPropertyName = "TenTheLoai";
            this.Cot_TenTheLoai.HeaderText = "Tên thể loại";
            this.Cot_TenTheLoai.MinimumWidth = 8;
            this.Cot_TenTheLoai.Name = "Cot_TenTheLoai";
            this.Cot_TenTheLoai.ReadOnly = true;
            // 
            // Cot_SoLuotMuon
            // 
            this.Cot_SoLuotMuon.DataPropertyName = "SoLuotMuon";
            this.Cot_SoLuotMuon.HeaderText = "Số lượt mượn";
            this.Cot_SoLuotMuon.MinimumWidth = 8;
            this.Cot_SoLuotMuon.Name = "Cot_SoLuotMuon";
            this.Cot_SoLuotMuon.ReadOnly = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btn_ThongKe);
            this.panel3.Controls.Add(this.lbl_LuotMuon);
            this.panel3.Controls.Add(this.btn_XuatBaoCao);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.date_DenNgay);
            this.panel3.Controls.Add(this.date_TuNgay);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1265, 134);
            this.panel3.TabIndex = 1;
            // 
            // lbl_LuotMuon
            // 
            this.lbl_LuotMuon.AutoSize = true;
            this.lbl_LuotMuon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LuotMuon.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_LuotMuon.Location = new System.Drawing.Point(971, 78);
            this.lbl_LuotMuon.Name = "lbl_LuotMuon";
            this.lbl_LuotMuon.Size = new System.Drawing.Size(148, 32);
            this.lbl_LuotMuon.TabIndex = 5;
            this.lbl_LuotMuon.Text = "Lượt mượn:";
            // 
            // btn_XuatBaoCao
            // 
            this.btn_XuatBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_XuatBaoCao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XuatBaoCao.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btn_XuatBaoCao.Location = new System.Drawing.Point(553, 60);
            this.btn_XuatBaoCao.Name = "btn_XuatBaoCao";
            this.btn_XuatBaoCao.Size = new System.Drawing.Size(199, 53);
            this.btn_XuatBaoCao.TabIndex = 4;
            this.btn_XuatBaoCao.Text = "Xuất báo cáo";
            this.btn_XuatBaoCao.UseVisualStyleBackColor = true;
            this.btn_XuatBaoCao.Click += new System.EventHandler(this.btn_XuatBaoCao_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.label2.Location = new System.Drawing.Point(305, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 32);
            this.label2.TabIndex = 3;
            this.label2.Text = "Đến ngày";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Từ ngày";
            // 
            // date_DenNgay
            // 
            this.date_DenNgay.CalendarFont = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_DenNgay.CustomFormat = "dd/MM/yyyy";
            this.date_DenNgay.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_DenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date_DenNgay.Location = new System.Drawing.Point(311, 68);
            this.date_DenNgay.Name = "date_DenNgay";
            this.date_DenNgay.Size = new System.Drawing.Size(200, 45);
            this.date_DenNgay.TabIndex = 1;
            // 
            // date_TuNgay
            // 
            this.date_TuNgay.CalendarFont = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_TuNgay.CustomFormat = "dd/MM/yyyy";
            this.date_TuNgay.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_TuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date_TuNgay.Location = new System.Drawing.Point(26, 68);
            this.date_TuNgay.Name = "date_TuNgay";
            this.date_TuNgay.Size = new System.Drawing.Size(200, 45);
            this.date_TuNgay.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 5);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1271, 670);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btn_ThongKe
            // 
            this.btn_ThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThongKe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongKe.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btn_ThongKe.Location = new System.Drawing.Point(758, 60);
            this.btn_ThongKe.Name = "btn_ThongKe";
            this.btn_ThongKe.Size = new System.Drawing.Size(199, 53);
            this.btn_ThongKe.TabIndex = 6;
            this.btn_ThongKe.Text = "Thống kê";
            this.btn_ThongKe.UseVisualStyleBackColor = true;
            this.btn_ThongKe.Click += new System.EventHandler(this.btn_ThongKe_Click);
            // 
            // frmQLBC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1279, 813);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQLBC";
            this.Text = "frmQLBC";
            this.Load += new System.EventHandler(this.frmQLBC_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_BaoCao)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btn_ThongKeMuon;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgv_BaoCao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker date_DenNgay;
        private System.Windows.Forms.DateTimePicker date_TuNgay;
        private System.Windows.Forms.Button btn_XuatBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_LuotMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaTheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenTheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoLuotMuon;
        private System.Windows.Forms.Button btn_ThongKe;
    }
}
namespace TieuLuan_Demo
{
    partial class frmQLPT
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_LichSuThu = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgv_LichSuThu = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_ThemPhieuThu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_CongNo = new System.Windows.Forms.Button();
            this.btn_LichSuThu = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.tab_CongNo = new System.Windows.Forms.TabPage();
            this.Cot_SoPhieuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_MaDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoTienThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_CongNo = new System.Windows.Forms.DataGridView();
            this.Cot_MaDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenDocGia_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TongNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tab_LichSuThu.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuThu)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tab_CongNo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CongNo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tab_LichSuThu);
            this.tabControl1.Controls.Add(this.tab_CongNo);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControl1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tabControl1.ItemSize = new System.Drawing.Size(0, 1);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1157, 608);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tab_LichSuThu
            // 
            this.tab_LichSuThu.BackColor = System.Drawing.Color.Lavender;
            this.tab_LichSuThu.Controls.Add(this.panel3);
            this.tab_LichSuThu.Controls.Add(this.panel2);
            this.tab_LichSuThu.Location = new System.Drawing.Point(4, 5);
            this.tab_LichSuThu.Name = "tab_LichSuThu";
            this.tab_LichSuThu.Padding = new System.Windows.Forms.Padding(3);
            this.tab_LichSuThu.Size = new System.Drawing.Size(1149, 599);
            this.tab_LichSuThu.TabIndex = 0;
            this.tab_LichSuThu.Text = "tabPage1";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Lavender;
            this.panel3.Controls.Add(this.dgv_LichSuThu);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 69);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1143, 527);
            this.panel3.TabIndex = 2;
            // 
            // dgv_LichSuThu
            // 
            this.dgv_LichSuThu.AllowUserToAddRows = false;
            this.dgv_LichSuThu.AllowUserToDeleteRows = false;
            this.dgv_LichSuThu.AllowUserToResizeColumns = false;
            this.dgv_LichSuThu.AllowUserToResizeRows = false;
            this.dgv_LichSuThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_LichSuThu.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_LichSuThu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_LichSuThu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LichSuThu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LichSuThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_LichSuThu.ColumnHeadersHeight = 40;
            this.dgv_LichSuThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_SoPhieuThu,
            this.Cot_MaDocGia,
            this.Cot_TenDocGia,
            this.Cot_SoTienThu,
            this.Cot_NgayLap});
            this.dgv_LichSuThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_LichSuThu.EnableHeadersVisualStyles = false;
            this.dgv_LichSuThu.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_LichSuThu.Location = new System.Drawing.Point(0, 0);
            this.dgv_LichSuThu.MultiSelect = false;
            this.dgv_LichSuThu.Name = "dgv_LichSuThu";
            this.dgv_LichSuThu.ReadOnly = true;
            this.dgv_LichSuThu.RowHeadersVisible = false;
            this.dgv_LichSuThu.RowHeadersWidth = 62;
            this.dgv_LichSuThu.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_LichSuThu.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_LichSuThu.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_LichSuThu.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_LichSuThu.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_LichSuThu.RowTemplate.Height = 35;
            this.dgv_LichSuThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_LichSuThu.Size = new System.Drawing.Size(1143, 527);
            this.dgv_LichSuThu.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Lavender;
            this.panel2.Controls.Add(this.btn_ThemPhieuThu);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1143, 66);
            this.panel2.TabIndex = 1;
            // 
            // btn_ThemPhieuThu
            // 
            this.btn_ThemPhieuThu.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemPhieuThu.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThemPhieuThu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemPhieuThu.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemPhieuThu.Location = new System.Drawing.Point(0, 0);
            this.btn_ThemPhieuThu.Name = "btn_ThemPhieuThu";
            this.btn_ThemPhieuThu.Size = new System.Drawing.Size(215, 66);
            this.btn_ThemPhieuThu.TabIndex = 1;
            this.btn_ThemPhieuThu.Text = "Thêm phiếu thu";
            this.btn_ThemPhieuThu.UseVisualStyleBackColor = false;
            this.btn_ThemPhieuThu.Click += new System.EventHandler(this.btn_ThemPhieuThu_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.btn_CongNo);
            this.panel1.Controls.Add(this.btn_LichSuThu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1157, 112);
            this.panel1.TabIndex = 1;
            // 
            // btn_CongNo
            // 
            this.btn_CongNo.BackColor = System.Drawing.Color.Lavender;
            this.btn_CongNo.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CongNo.FlatAppearance.BorderSize = 0;
            this.btn_CongNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CongNo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CongNo.ForeColor = System.Drawing.Color.DarkBlue;
            this.btn_CongNo.Location = new System.Drawing.Point(386, 0);
            this.btn_CongNo.Name = "btn_CongNo";
            this.btn_CongNo.Size = new System.Drawing.Size(386, 112);
            this.btn_CongNo.TabIndex = 1;
            this.btn_CongNo.Text = "Công nợ";
            this.btn_CongNo.UseVisualStyleBackColor = false;
            this.btn_CongNo.Click += new System.EventHandler(this.btn_CongNo_Click);
            // 
            // btn_LichSuThu
            // 
            this.btn_LichSuThu.BackColor = System.Drawing.Color.Lavender;
            this.btn_LichSuThu.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_LichSuThu.FlatAppearance.BorderSize = 0;
            this.btn_LichSuThu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LichSuThu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LichSuThu.ForeColor = System.Drawing.Color.DarkBlue;
            this.btn_LichSuThu.Location = new System.Drawing.Point(0, 0);
            this.btn_LichSuThu.Name = "btn_LichSuThu";
            this.btn_LichSuThu.Size = new System.Drawing.Size(386, 112);
            this.btn_LichSuThu.TabIndex = 0;
            this.btn_LichSuThu.Text = "Lịch sử phiếu thu";
            this.btn_LichSuThu.UseVisualStyleBackColor = false;
            this.btn_LichSuThu.Click += new System.EventHandler(this.btn_LichSuThu_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Lavender;
            this.panel4.Controls.Add(this.tabControl1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 112);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1157, 608);
            this.panel4.TabIndex = 2;
            // 
            // tab_CongNo
            // 
            this.tab_CongNo.BackColor = System.Drawing.Color.Lavender;
            this.tab_CongNo.Controls.Add(this.dgv_CongNo);
            this.tab_CongNo.Location = new System.Drawing.Point(4, 5);
            this.tab_CongNo.Name = "tab_CongNo";
            this.tab_CongNo.Size = new System.Drawing.Size(1149, 599);
            this.tab_CongNo.TabIndex = 1;
            this.tab_CongNo.Text = "tabPage1";
            // 
            // Cot_SoPhieuThu
            // 
            this.Cot_SoPhieuThu.DataPropertyName = "SoPhieuThu";
            this.Cot_SoPhieuThu.HeaderText = "Số phiếu thu";
            this.Cot_SoPhieuThu.MinimumWidth = 8;
            this.Cot_SoPhieuThu.Name = "Cot_SoPhieuThu";
            this.Cot_SoPhieuThu.ReadOnly = true;
            // 
            // Cot_MaDocGia
            // 
            this.Cot_MaDocGia.DataPropertyName = "MaDocGia";
            this.Cot_MaDocGia.HeaderText = "Mã độc giả";
            this.Cot_MaDocGia.MinimumWidth = 8;
            this.Cot_MaDocGia.Name = "Cot_MaDocGia";
            this.Cot_MaDocGia.ReadOnly = true;
            // 
            // Cot_TenDocGia
            // 
            this.Cot_TenDocGia.DataPropertyName = "TenDocGia";
            this.Cot_TenDocGia.HeaderText = "Tên độc giả";
            this.Cot_TenDocGia.MinimumWidth = 8;
            this.Cot_TenDocGia.Name = "Cot_TenDocGia";
            this.Cot_TenDocGia.ReadOnly = true;
            // 
            // Cot_SoTienThu
            // 
            this.Cot_SoTienThu.DataPropertyName = "SoTienThu";
            this.Cot_SoTienThu.HeaderText = "Số tiền thu";
            this.Cot_SoTienThu.MinimumWidth = 8;
            this.Cot_SoTienThu.Name = "Cot_SoTienThu";
            this.Cot_SoTienThu.ReadOnly = true;
            // 
            // Cot_NgayLap
            // 
            this.Cot_NgayLap.DataPropertyName = "NgayLap";
            this.Cot_NgayLap.HeaderText = "Ngày lập";
            this.Cot_NgayLap.MinimumWidth = 8;
            this.Cot_NgayLap.Name = "Cot_NgayLap";
            this.Cot_NgayLap.ReadOnly = true;
            // 
            // dgv_CongNo
            // 
            this.dgv_CongNo.AllowUserToAddRows = false;
            this.dgv_CongNo.AllowUserToDeleteRows = false;
            this.dgv_CongNo.AllowUserToResizeColumns = false;
            this.dgv_CongNo.AllowUserToResizeRows = false;
            this.dgv_CongNo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_CongNo.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_CongNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_CongNo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_CongNo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_CongNo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_CongNo.ColumnHeadersHeight = 40;
            this.dgv_CongNo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_MaDG,
            this.Cot_TenDocGia_No,
            this.Cot_TongNo});
            this.dgv_CongNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_CongNo.EnableHeadersVisualStyles = false;
            this.dgv_CongNo.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_CongNo.Location = new System.Drawing.Point(0, 0);
            this.dgv_CongNo.MultiSelect = false;
            this.dgv_CongNo.Name = "dgv_CongNo";
            this.dgv_CongNo.ReadOnly = true;
            this.dgv_CongNo.RowHeadersVisible = false;
            this.dgv_CongNo.RowHeadersWidth = 62;
            this.dgv_CongNo.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_CongNo.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_CongNo.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_CongNo.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_CongNo.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_CongNo.RowTemplate.Height = 35;
            this.dgv_CongNo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_CongNo.Size = new System.Drawing.Size(1149, 599);
            this.dgv_CongNo.TabIndex = 3;
            // 
            // Cot_MaDG
            // 
            this.Cot_MaDG.DataPropertyName = "MaDocGia";
            this.Cot_MaDG.HeaderText = "Mã độc giả";
            this.Cot_MaDG.MinimumWidth = 8;
            this.Cot_MaDG.Name = "Cot_MaDG";
            this.Cot_MaDG.ReadOnly = true;
            // 
            // Cot_TenDocGia_No
            // 
            this.Cot_TenDocGia_No.DataPropertyName = "TenDocGia";
            this.Cot_TenDocGia_No.HeaderText = "Tên độc giả";
            this.Cot_TenDocGia_No.MinimumWidth = 8;
            this.Cot_TenDocGia_No.Name = "Cot_TenDocGia_No";
            this.Cot_TenDocGia_No.ReadOnly = true;
            // 
            // Cot_TongNo
            // 
            this.Cot_TongNo.DataPropertyName = "TongNoHienTai";
            this.Cot_TongNo.HeaderText = "Tổng nợ hiện tại";
            this.Cot_TongNo.MinimumWidth = 8;
            this.Cot_TongNo.Name = "Cot_TongNo";
            this.Cot_TongNo.ReadOnly = true;
            // 
            // frmQLPT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1157, 720);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQLPT";
            this.Text = " ";
            this.Load += new System.EventHandler(this.frmQLPT_Load);
            this.tabControl1.ResumeLayout(false);
            this.tab_LichSuThu.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuThu)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.tab_CongNo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CongNo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_LichSuThu;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgv_LichSuThu;
        private System.Windows.Forms.Button btn_ThemPhieuThu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_CongNo;
        private System.Windows.Forms.Button btn_LichSuThu;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TabPage tab_CongNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoPhieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoTienThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NgayLap;
        private System.Windows.Forms.DataGridView dgv_CongNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenDocGia_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TongNo;
    }
}
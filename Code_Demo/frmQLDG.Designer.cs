namespace TieuLuan_Demo
{
    partial class frmQLDG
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_LoaiDG = new System.Windows.Forms.Button();
            this.btn_DocGia = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tab_Control = new System.Windows.Forms.TabControl();
            this.tab_DocGia = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dgv_DocGia = new System.Windows.Forms.DataGridView();
            this.Cot_MaDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_ID_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_LoaiDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SachMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NgayHetHan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TongNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_EditDG = new System.Windows.Forms.DataGridViewImageColumn();
            this.qLThuVienDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.qLThuVienDataSet = new TieuLuan_Demo.QLThuVienDataSet();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_TimKiem = new System.Windows.Forms.TextBox();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.btn_Load = new System.Windows.Forms.Button();
            this.btn_ThemDG = new System.Windows.Forms.Button();
            this.tab_LoaiDG = new System.Windows.Forms.TabPage();
            this.panel6 = new System.Windows.Forms.Panel();
            this.dgv_LoaiDG = new System.Windows.Forms.DataGridView();
            this.Cot_MaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenLoaiDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btn_LoadLoaiDG = new System.Windows.Forms.Button();
            this.btn_ThemLoaiDG = new System.Windows.Forms.Button();
            this.txt_ThemDocGia = new System.Windows.Forms.TextBox();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tab_Control.SuspendLayout();
            this.tab_DocGia.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DocGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).BeginInit();
            this.panel3.SuspendLayout();
            this.tab_LoaiDG.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LoaiDG)).BeginInit();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_LoaiDG);
            this.panel1.Controls.Add(this.btn_DocGia);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1209, 100);
            this.panel1.TabIndex = 0;
            // 
            // btn_LoaiDG
            // 
            this.btn_LoaiDG.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_LoaiDG.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_LoaiDG.FlatAppearance.BorderSize = 0;
            this.btn_LoaiDG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoaiDG.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LoaiDG.ForeColor = System.Drawing.Color.Lavender;
            this.btn_LoaiDG.Location = new System.Drawing.Point(170, 0);
            this.btn_LoaiDG.Name = "btn_LoaiDG";
            this.btn_LoaiDG.Size = new System.Drawing.Size(194, 100);
            this.btn_LoaiDG.TabIndex = 1;
            this.btn_LoaiDG.Text = "LOẠI ĐỘC GIẢ";
            this.btn_LoaiDG.UseVisualStyleBackColor = false;
            this.btn_LoaiDG.Click += new System.EventHandler(this.btn_LoaiDG_Click);
            // 
            // btn_DocGia
            // 
            this.btn_DocGia.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_DocGia.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_DocGia.FlatAppearance.BorderSize = 0;
            this.btn_DocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DocGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DocGia.ForeColor = System.Drawing.Color.Lavender;
            this.btn_DocGia.Location = new System.Drawing.Point(0, 0);
            this.btn_DocGia.Name = "btn_DocGia";
            this.btn_DocGia.Size = new System.Drawing.Size(170, 100);
            this.btn_DocGia.TabIndex = 0;
            this.btn_DocGia.Text = "ĐỘC GIẢ";
            this.btn_DocGia.UseVisualStyleBackColor = false;
            this.btn_DocGia.Click += new System.EventHandler(this.btn_DocGia_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tab_Control);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1209, 535);
            this.panel2.TabIndex = 1;
            // 
            // tab_Control
            // 
            this.tab_Control.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tab_Control.Controls.Add(this.tab_DocGia);
            this.tab_Control.Controls.Add(this.tab_LoaiDG);
            this.tab_Control.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_Control.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tab_Control.ItemSize = new System.Drawing.Size(0, 1);
            this.tab_Control.Location = new System.Drawing.Point(0, 0);
            this.tab_Control.Name = "tab_Control";
            this.tab_Control.SelectedIndex = 0;
            this.tab_Control.Size = new System.Drawing.Size(1209, 535);
            this.tab_Control.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Control.TabIndex = 0;
            // 
            // tab_DocGia
            // 
            this.tab_DocGia.BackColor = System.Drawing.Color.Lavender;
            this.tab_DocGia.Controls.Add(this.panel4);
            this.tab_DocGia.Controls.Add(this.panel3);
            this.tab_DocGia.Location = new System.Drawing.Point(4, 5);
            this.tab_DocGia.Name = "tab_DocGia";
            this.tab_DocGia.Padding = new System.Windows.Forms.Padding(3);
            this.tab_DocGia.Size = new System.Drawing.Size(1201, 526);
            this.tab_DocGia.TabIndex = 0;
            this.tab_DocGia.Text = "tabPage1";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dgv_DocGia);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 51);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1195, 472);
            this.panel4.TabIndex = 1;
            // 
            // dgv_DocGia
            // 
            this.dgv_DocGia.AllowUserToAddRows = false;
            this.dgv_DocGia.AllowUserToDeleteRows = false;
            this.dgv_DocGia.AllowUserToResizeColumns = false;
            this.dgv_DocGia.AllowUserToResizeRows = false;
            this.dgv_DocGia.AutoGenerateColumns = false;
            this.dgv_DocGia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_DocGia.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_DocGia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_DocGia.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_DocGia.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_DocGia.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_DocGia.ColumnHeadersHeight = 40;
            this.dgv_DocGia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_MaDocGia,
            this.Cot_ID_DG,
            this.Cot_TenDocGia,
            this.Cot_LoaiDocGia,
            this.Cot_SachMuon,
            this.Cot_NgayHetHan,
            this.Cot_TongNo,
            this.Cot_EditDG});
            this.dgv_DocGia.DataSource = this.qLThuVienDataSetBindingSource;
            this.dgv_DocGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_DocGia.EnableHeadersVisualStyles = false;
            this.dgv_DocGia.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_DocGia.Location = new System.Drawing.Point(0, 0);
            this.dgv_DocGia.MultiSelect = false;
            this.dgv_DocGia.Name = "dgv_DocGia";
            this.dgv_DocGia.ReadOnly = true;
            this.dgv_DocGia.RowHeadersVisible = false;
            this.dgv_DocGia.RowHeadersWidth = 62;
            this.dgv_DocGia.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_DocGia.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_DocGia.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_DocGia.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_DocGia.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_DocGia.RowTemplate.Height = 35;
            this.dgv_DocGia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_DocGia.Size = new System.Drawing.Size(1195, 472);
            this.dgv_DocGia.TabIndex = 0;
            this.dgv_DocGia.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_DocGia_CellClick);
            // 
            // Cot_MaDocGia
            // 
            this.Cot_MaDocGia.DataPropertyName = "MaDocGia";
            this.Cot_MaDocGia.HeaderText = "Mã độc giả";
            this.Cot_MaDocGia.MinimumWidth = 8;
            this.Cot_MaDocGia.Name = "Cot_MaDocGia";
            this.Cot_MaDocGia.ReadOnly = true;
            // 
            // Cot_ID_DG
            // 
            this.Cot_ID_DG.DataPropertyName = "id";
            this.Cot_ID_DG.HeaderText = "id";
            this.Cot_ID_DG.MinimumWidth = 8;
            this.Cot_ID_DG.Name = "Cot_ID_DG";
            this.Cot_ID_DG.ReadOnly = true;
            this.Cot_ID_DG.Visible = false;
            // 
            // Cot_TenDocGia
            // 
            this.Cot_TenDocGia.DataPropertyName = "TenDocGia";
            this.Cot_TenDocGia.HeaderText = "Tên độc giả";
            this.Cot_TenDocGia.MinimumWidth = 8;
            this.Cot_TenDocGia.Name = "Cot_TenDocGia";
            this.Cot_TenDocGia.ReadOnly = true;
            // 
            // Cot_LoaiDocGia
            // 
            this.Cot_LoaiDocGia.DataPropertyName = "TenLoaiDocGia";
            this.Cot_LoaiDocGia.HeaderText = "Loại độc giả";
            this.Cot_LoaiDocGia.MinimumWidth = 8;
            this.Cot_LoaiDocGia.Name = "Cot_LoaiDocGia";
            this.Cot_LoaiDocGia.ReadOnly = true;
            // 
            // Cot_SachMuon
            // 
            this.Cot_SachMuon.DataPropertyName = "SachDangMuon";
            this.Cot_SachMuon.HeaderText = "Sách mượn";
            this.Cot_SachMuon.MinimumWidth = 8;
            this.Cot_SachMuon.Name = "Cot_SachMuon";
            this.Cot_SachMuon.ReadOnly = true;
            // 
            // Cot_NgayHetHan
            // 
            this.Cot_NgayHetHan.DataPropertyName = "NgayHetHan";
            this.Cot_NgayHetHan.HeaderText = "Ngày hết hạn";
            this.Cot_NgayHetHan.MinimumWidth = 8;
            this.Cot_NgayHetHan.Name = "Cot_NgayHetHan";
            this.Cot_NgayHetHan.ReadOnly = true;
            // 
            // Cot_TongNo
            // 
            this.Cot_TongNo.DataPropertyName = "TongNoHienTai";
            this.Cot_TongNo.HeaderText = "Tổng nợ";
            this.Cot_TongNo.MinimumWidth = 8;
            this.Cot_TongNo.Name = "Cot_TongNo";
            this.Cot_TongNo.ReadOnly = true;
            // 
            // Cot_EditDG
            // 
            this.Cot_EditDG.HeaderText = "";
            this.Cot_EditDG.Image = global::TieuLuan_Demo.Properties.Resources.edit;
            this.Cot_EditDG.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.Cot_EditDG.MinimumWidth = 8;
            this.Cot_EditDG.Name = "Cot_EditDG";
            this.Cot_EditDG.ReadOnly = true;
            this.Cot_EditDG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // qLThuVienDataSetBindingSource
            // 
            this.qLThuVienDataSetBindingSource.DataSource = this.qLThuVienDataSet;
            this.qLThuVienDataSetBindingSource.Position = 0;
            // 
            // qLThuVienDataSet
            // 
            this.qLThuVienDataSet.DataSetName = "QLThuVienDataSet";
            this.qLThuVienDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.txt_TimKiem);
            this.panel3.Controls.Add(this.btn_TimKiem);
            this.panel3.Controls.Add(this.btn_Load);
            this.panel3.Controls.Add(this.btn_ThemDG);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1195, 48);
            this.panel3.TabIndex = 0;
            // 
            // txt_TimKiem
            // 
            this.txt_TimKiem.Dock = System.Windows.Forms.DockStyle.Right;
            this.txt_TimKiem.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TimKiem.Location = new System.Drawing.Point(761, 0);
            this.txt_TimKiem.Name = "txt_TimKiem";
            this.txt_TimKiem.Size = new System.Drawing.Size(258, 45);
            this.txt_TimKiem.TabIndex = 3;
            this.txt_TimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_TimKiem_KeyDown);
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_TimKiem.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_TimKiem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem.ForeColor = System.Drawing.Color.Lavender;
            this.btn_TimKiem.Location = new System.Drawing.Point(1019, 0);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(176, 48);
            this.btn_TimKiem.TabIndex = 2;
            this.btn_TimKiem.Text = "Tìm kiếm";
            this.btn_TimKiem.UseVisualStyleBackColor = false;
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // btn_Load
            // 
            this.btn_Load.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_Load.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Load.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Load.ForeColor = System.Drawing.Color.Lavender;
            this.btn_Load.Location = new System.Drawing.Point(190, 0);
            this.btn_Load.Name = "btn_Load";
            this.btn_Load.Size = new System.Drawing.Size(207, 48);
            this.btn_Load.TabIndex = 1;
            this.btn_Load.Text = "Load";
            this.btn_Load.UseVisualStyleBackColor = false;
            this.btn_Load.Click += new System.EventHandler(this.btn_Load_Click);
            // 
            // btn_ThemDG
            // 
            this.btn_ThemDG.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemDG.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThemDG.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemDG.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemDG.Location = new System.Drawing.Point(0, 0);
            this.btn_ThemDG.Name = "btn_ThemDG";
            this.btn_ThemDG.Size = new System.Drawing.Size(190, 48);
            this.btn_ThemDG.TabIndex = 0;
            this.btn_ThemDG.Text = "Thêm độc giả";
            this.btn_ThemDG.UseVisualStyleBackColor = false;
            this.btn_ThemDG.Click += new System.EventHandler(this.btn_ThemDG_Click);
            // 
            // tab_LoaiDG
            // 
            this.tab_LoaiDG.BackColor = System.Drawing.Color.Lavender;
            this.tab_LoaiDG.Controls.Add(this.panel6);
            this.tab_LoaiDG.Controls.Add(this.panel5);
            this.tab_LoaiDG.Location = new System.Drawing.Point(4, 5);
            this.tab_LoaiDG.Name = "tab_LoaiDG";
            this.tab_LoaiDG.Padding = new System.Windows.Forms.Padding(3);
            this.tab_LoaiDG.Size = new System.Drawing.Size(1201, 526);
            this.tab_LoaiDG.TabIndex = 1;
            this.tab_LoaiDG.Text = "tabPage2";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.dgv_LoaiDG);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(3, 58);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1195, 465);
            this.panel6.TabIndex = 1;
            // 
            // dgv_LoaiDG
            // 
            this.dgv_LoaiDG.AllowUserToAddRows = false;
            this.dgv_LoaiDG.AllowUserToDeleteRows = false;
            this.dgv_LoaiDG.AllowUserToResizeColumns = false;
            this.dgv_LoaiDG.AllowUserToResizeRows = false;
            this.dgv_LoaiDG.AutoGenerateColumns = false;
            this.dgv_LoaiDG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_LoaiDG.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_LoaiDG.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_LoaiDG.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LoaiDG.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LoaiDG.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LoaiDG.ColumnHeadersHeight = 40;
            this.dgv_LoaiDG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_MaLoai,
            this.Cot_TenLoaiDG});
            this.dgv_LoaiDG.DataSource = this.qLThuVienDataSetBindingSource;
            this.dgv_LoaiDG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_LoaiDG.EnableHeadersVisualStyles = false;
            this.dgv_LoaiDG.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_LoaiDG.Location = new System.Drawing.Point(0, 0);
            this.dgv_LoaiDG.MultiSelect = false;
            this.dgv_LoaiDG.Name = "dgv_LoaiDG";
            this.dgv_LoaiDG.ReadOnly = true;
            this.dgv_LoaiDG.RowHeadersVisible = false;
            this.dgv_LoaiDG.RowHeadersWidth = 62;
            this.dgv_LoaiDG.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_LoaiDG.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_LoaiDG.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_LoaiDG.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_LoaiDG.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_LoaiDG.RowTemplate.Height = 35;
            this.dgv_LoaiDG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_LoaiDG.Size = new System.Drawing.Size(1195, 465);
            this.dgv_LoaiDG.TabIndex = 1;
            this.dgv_LoaiDG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_LoaiDG_CellClick);
            // 
            // Cot_MaLoai
            // 
            this.Cot_MaLoai.DataPropertyName = "id";
            this.Cot_MaLoai.HeaderText = "Mã loại độc giả";
            this.Cot_MaLoai.MinimumWidth = 8;
            this.Cot_MaLoai.Name = "Cot_MaLoai";
            this.Cot_MaLoai.ReadOnly = true;
            // 
            // Cot_TenLoaiDG
            // 
            this.Cot_TenLoaiDG.DataPropertyName = "TenLoaiDocGia";
            this.Cot_TenLoaiDG.HeaderText = "Tên loại độc giả";
            this.Cot_TenLoaiDG.MinimumWidth = 8;
            this.Cot_TenLoaiDG.Name = "Cot_TenLoaiDG";
            this.Cot_TenLoaiDG.ReadOnly = true;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btn_LoadLoaiDG);
            this.panel5.Controls.Add(this.btn_ThemLoaiDG);
            this.panel5.Controls.Add(this.txt_ThemDocGia);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(3, 3);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1195, 55);
            this.panel5.TabIndex = 0;
            // 
            // btn_LoadLoaiDG
            // 
            this.btn_LoadLoaiDG.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_LoadLoaiDG.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_LoadLoaiDG.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LoadLoaiDG.ForeColor = System.Drawing.Color.Lavender;
            this.btn_LoadLoaiDG.Location = new System.Drawing.Point(576, 0);
            this.btn_LoadLoaiDG.Name = "btn_LoadLoaiDG";
            this.btn_LoadLoaiDG.Size = new System.Drawing.Size(184, 55);
            this.btn_LoadLoaiDG.TabIndex = 2;
            this.btn_LoadLoaiDG.Text = "Load";
            this.btn_LoadLoaiDG.UseVisualStyleBackColor = false;
            // 
            // btn_ThemLoaiDG
            // 
            this.btn_ThemLoaiDG.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemLoaiDG.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThemLoaiDG.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemLoaiDG.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemLoaiDG.Location = new System.Drawing.Point(280, 0);
            this.btn_ThemLoaiDG.Name = "btn_ThemLoaiDG";
            this.btn_ThemLoaiDG.Size = new System.Drawing.Size(296, 55);
            this.btn_ThemLoaiDG.TabIndex = 1;
            this.btn_ThemLoaiDG.Text = "Thêm loại độc giả";
            this.btn_ThemLoaiDG.UseVisualStyleBackColor = false;
            this.btn_ThemLoaiDG.Click += new System.EventHandler(this.btn_ThemLoaiDG_Click);
            // 
            // txt_ThemDocGia
            // 
            this.txt_ThemDocGia.Dock = System.Windows.Forms.DockStyle.Left;
            this.txt_ThemDocGia.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ThemDocGia.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txt_ThemDocGia.Location = new System.Drawing.Point(0, 0);
            this.txt_ThemDocGia.Name = "txt_ThemDocGia";
            this.txt_ThemDocGia.Size = new System.Drawing.Size(280, 55);
            this.txt_ThemDocGia.TabIndex = 0;
            this.txt_ThemDocGia.Text = "Tên loại độc giả";
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.HeaderText = "Column1";
            this.dataGridViewImageColumn1.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dataGridViewImageColumn1.MinimumWidth = 8;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.Width = 150;
            // 
            // frmQLDG
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1209, 635);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQLDG";
            this.Text = "frmQLDG";
            this.Load += new System.EventHandler(this.frmQLDG_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tab_Control.ResumeLayout(false);
            this.tab_DocGia.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DocGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tab_LoaiDG.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LoaiDG)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_LoaiDG;
        private System.Windows.Forms.Button btn_DocGia;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tab_Control;
        private System.Windows.Forms.TabPage tab_DocGia;
        private System.Windows.Forms.TabPage tab_LoaiDG;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.Button btn_Load;
        private System.Windows.Forms.Button btn_ThemDG;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btn_LoadLoaiDG;
        private System.Windows.Forms.Button btn_ThemLoaiDG;
        private System.Windows.Forms.TextBox txt_ThemDocGia;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridView dgv_LoaiDG;
        private System.Windows.Forms.DataGridView dgv_DocGia;
        private System.Windows.Forms.BindingSource qLThuVienDataSetBindingSource;
        private QLThuVienDataSet qLThuVienDataSet;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenLoaiDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_MaDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ID_DG;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_LoaiDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SachMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NgayHetHan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TongNo;
        private System.Windows.Forms.DataGridViewImageColumn Cot_EditDG;
        private System.Windows.Forms.Button btn_TimKiem;
    }
}
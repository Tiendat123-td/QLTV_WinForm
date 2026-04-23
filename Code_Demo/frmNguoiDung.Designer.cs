namespace TieuLuan_Demo
{
    partial class frmNguoiDung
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Phieu = new System.Windows.Forms.Button();
            this.btn_TraCuuSach = new System.Windows.Forms.Button();
            this.btn_ThongTin = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_ThongTin = new System.Windows.Forms.TabPage();
            this.panel6 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_DienThoai = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_DoiMatKhau = new System.Windows.Forms.Button();
            this.btn_DangXuat = new System.Windows.Forms.Button();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lbl_DiaChi = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_NgaySinh = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbl_HoTen = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_LoaiDG = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_MaDoc = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lbl_TongNo = new System.Windows.Forms.Label();
            this.lbl_NgayHetHan = new System.Windows.Forms.Label();
            this.lbl_NgayLapThe = new System.Windows.Forms.Label();
            this.lbl_SachDangMuon = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.tab_Sach = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dgv_TraCuuSach = new System.Windows.Forms.DataGridView();
            this.Cot_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenTuaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenTheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NamXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_NhaXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TacGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_SoLuongConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tab_Phieu = new System.Windows.Forms.TabPage();
            this.qLThuVienDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.qLThuVienDataSet = new TieuLuan_Demo.QLThuVienDataSet();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tab_ThongTin.SuspendLayout();
            this.panel6.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel5.SuspendLayout();
            this.tab_Sach.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TraCuuSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.btn_Phieu);
            this.panel1.Controls.Add(this.btn_TraCuuSach);
            this.panel1.Controls.Add(this.btn_ThongTin);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1604, 113);
            this.panel1.TabIndex = 0;
            // 
            // btn_Phieu
            // 
            this.btn_Phieu.BackColor = System.Drawing.Color.Lavender;
            this.btn_Phieu.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Phieu.FlatAppearance.BorderSize = 0;
            this.btn_Phieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Phieu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Phieu.ForeColor = System.Drawing.Color.DarkBlue;
            this.btn_Phieu.Location = new System.Drawing.Point(772, 0);
            this.btn_Phieu.Name = "btn_Phieu";
            this.btn_Phieu.Size = new System.Drawing.Size(386, 113);
            this.btn_Phieu.TabIndex = 2;
            this.btn_Phieu.Text = "Phiếu";
            this.btn_Phieu.UseVisualStyleBackColor = false;
            this.btn_Phieu.Click += new System.EventHandler(this.btn_Phieu_Click);
            // 
            // btn_TraCuuSach
            // 
            this.btn_TraCuuSach.BackColor = System.Drawing.Color.Lavender;
            this.btn_TraCuuSach.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_TraCuuSach.FlatAppearance.BorderSize = 0;
            this.btn_TraCuuSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TraCuuSach.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TraCuuSach.ForeColor = System.Drawing.Color.DarkBlue;
            this.btn_TraCuuSach.Location = new System.Drawing.Point(386, 0);
            this.btn_TraCuuSach.Name = "btn_TraCuuSach";
            this.btn_TraCuuSach.Size = new System.Drawing.Size(386, 113);
            this.btn_TraCuuSach.TabIndex = 1;
            this.btn_TraCuuSach.Text = "Tra cứu sách";
            this.btn_TraCuuSach.UseVisualStyleBackColor = false;
            this.btn_TraCuuSach.Click += new System.EventHandler(this.btn_Sach_Click);
            // 
            // btn_ThongTin
            // 
            this.btn_ThongTin.BackColor = System.Drawing.Color.Lavender;
            this.btn_ThongTin.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThongTin.FlatAppearance.BorderSize = 0;
            this.btn_ThongTin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThongTin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongTin.ForeColor = System.Drawing.Color.DarkBlue;
            this.btn_ThongTin.Location = new System.Drawing.Point(0, 0);
            this.btn_ThongTin.Name = "btn_ThongTin";
            this.btn_ThongTin.Size = new System.Drawing.Size(386, 113);
            this.btn_ThongTin.TabIndex = 0;
            this.btn_ThongTin.Text = "Thông tin";
            this.btn_ThongTin.UseVisualStyleBackColor = false;
            this.btn_ThongTin.Click += new System.EventHandler(this.btn_ThongTin_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 113);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1604, 634);
            this.panel2.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tab_ThongTin);
            this.tabControl1.Controls.Add(this.tab_Sach);
            this.tabControl1.Controls.Add(this.tab_Phieu);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ItemSize = new System.Drawing.Size(1, 1);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1604, 634);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tab_ThongTin
            // 
            this.tab_ThongTin.BackColor = System.Drawing.Color.Lavender;
            this.tab_ThongTin.Controls.Add(this.panel6);
            this.tab_ThongTin.Controls.Add(this.panel5);
            this.tab_ThongTin.Location = new System.Drawing.Point(4, 5);
            this.tab_ThongTin.Name = "tab_ThongTin";
            this.tab_ThongTin.Padding = new System.Windows.Forms.Padding(3);
            this.tab_ThongTin.Size = new System.Drawing.Size(1596, 625);
            this.tab_ThongTin.TabIndex = 0;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.tableLayoutPanel1);
            this.panel6.Controls.Add(this.lbl_SachDangMuon);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(3, 92);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1590, 530);
            this.panel6.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.lbl_DienThoai, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.btn_DoiMatKhau, 1, 10);
            this.tableLayoutPanel1.Controls.Add(this.btn_DangXuat, 0, 10);
            this.tableLayoutPanel1.Controls.Add(this.lbl_Email, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.label13, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbl_DiaChi, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.label11, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbl_NgaySinh, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbl_HoTen, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_LoaiDG, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_MaDoc, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label19, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.label17, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.label15, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.lbl_TongNo, 1, 9);
            this.tableLayoutPanel1.Controls.Add(this.lbl_NgayHetHan, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.lbl_NgayLapThe, 1, 7);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 11;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1590, 498);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lbl_DienThoai
            // 
            this.lbl_DienThoai.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_DienThoai.AutoSize = true;
            this.lbl_DienThoai.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DienThoai.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_DienThoai.Location = new System.Drawing.Point(1147, 276);
            this.lbl_DienThoai.Name = "lbl_DienThoai";
            this.lbl_DienThoai.Size = new System.Drawing.Size(91, 32);
            this.lbl_DienThoai.TabIndex = 26;
            this.lbl_DienThoai.Text = "label21";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SlateBlue;
            this.label2.Location = new System.Drawing.Point(315, 276);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 32);
            this.label2.TabIndex = 25;
            this.label2.Text = "Số điện thoại";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_DoiMatKhau
            // 
            this.btn_DoiMatKhau.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_DoiMatKhau.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_DoiMatKhau.FlatAppearance.BorderColor = System.Drawing.Color.DarkBlue;
            this.btn_DoiMatKhau.FlatAppearance.BorderSize = 2;
            this.btn_DoiMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DoiMatKhau.ForeColor = System.Drawing.Color.Lavender;
            this.btn_DoiMatKhau.Location = new System.Drawing.Point(1391, 453);
            this.btn_DoiMatKhau.Name = "btn_DoiMatKhau";
            this.btn_DoiMatKhau.Size = new System.Drawing.Size(196, 42);
            this.btn_DoiMatKhau.TabIndex = 24;
            this.btn_DoiMatKhau.Text = "Đổi mật khẩu";
            this.btn_DoiMatKhau.UseVisualStyleBackColor = false;
            this.btn_DoiMatKhau.Click += new System.EventHandler(this.btn_DoiMatKhau_Click);
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_DangXuat.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_DangXuat.FlatAppearance.BorderColor = System.Drawing.Color.DarkBlue;
            this.btn_DangXuat.FlatAppearance.BorderSize = 2;
            this.btn_DangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DangXuat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.ForeColor = System.Drawing.Color.Lavender;
            this.btn_DangXuat.Location = new System.Drawing.Point(3, 453);
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.Size = new System.Drawing.Size(196, 42);
            this.btn_DangXuat.TabIndex = 22;
            this.btn_DangXuat.Text = "Đăng xuất";
            this.btn_DangXuat.UseVisualStyleBackColor = false;
            this.btn_DangXuat.Click += new System.EventHandler(this.btn_DangXuat_Click);
            // 
            // lbl_Email
            // 
            this.lbl_Email.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Email.AutoSize = true;
            this.lbl_Email.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Email.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_Email.Location = new System.Drawing.Point(1147, 231);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(91, 32);
            this.lbl_Email.TabIndex = 12;
            this.lbl_Email.Text = "label14";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.SlateBlue;
            this.label13.Location = new System.Drawing.Point(359, 231);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(76, 32);
            this.label13.TabIndex = 11;
            this.label13.Text = "Email";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DiaChi
            // 
            this.lbl_DiaChi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_DiaChi.AutoSize = true;
            this.lbl_DiaChi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DiaChi.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_DiaChi.Location = new System.Drawing.Point(1147, 186);
            this.lbl_DiaChi.Name = "lbl_DiaChi";
            this.lbl_DiaChi.Size = new System.Drawing.Size(91, 32);
            this.lbl_DiaChi.TabIndex = 10;
            this.lbl_DiaChi.Text = "label12";
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.SlateBlue;
            this.label11.Location = new System.Drawing.Point(351, 186);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 32);
            this.label11.TabIndex = 9;
            this.label11.Text = "Địa chỉ";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_NgaySinh
            // 
            this.lbl_NgaySinh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_NgaySinh.AutoSize = true;
            this.lbl_NgaySinh.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NgaySinh.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_NgaySinh.Location = new System.Drawing.Point(1147, 141);
            this.lbl_NgaySinh.Name = "lbl_NgaySinh";
            this.lbl_NgaySinh.Size = new System.Drawing.Size(91, 32);
            this.lbl_NgaySinh.TabIndex = 8;
            this.lbl_NgaySinh.Text = "label10";
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.SlateBlue;
            this.label9.Location = new System.Drawing.Point(333, 141);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(128, 32);
            this.label9.TabIndex = 7;
            this.label9.Text = "Ngày sinh";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_HoTen
            // 
            this.lbl_HoTen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_HoTen.AutoSize = true;
            this.lbl_HoTen.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HoTen.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_HoTen.Location = new System.Drawing.Point(1153, 96);
            this.lbl_HoTen.Name = "lbl_HoTen";
            this.lbl_HoTen.Size = new System.Drawing.Size(78, 32);
            this.lbl_HoTen.TabIndex = 6;
            this.lbl_HoTen.Text = "label8";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.SlateBlue;
            this.label7.Location = new System.Drawing.Point(352, 96);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 32);
            this.label7.TabIndex = 5;
            this.label7.Text = "Họ tên";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_LoaiDG
            // 
            this.lbl_LoaiDG.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_LoaiDG.AutoSize = true;
            this.lbl_LoaiDG.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LoaiDG.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_LoaiDG.Location = new System.Drawing.Point(1153, 51);
            this.lbl_LoaiDG.Name = "lbl_LoaiDG";
            this.lbl_LoaiDG.Size = new System.Drawing.Size(78, 32);
            this.lbl_LoaiDG.TabIndex = 4;
            this.lbl_LoaiDG.Text = "label6";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.SlateBlue;
            this.label5.Location = new System.Drawing.Point(321, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(152, 32);
            this.label5.TabIndex = 3;
            this.label5.Text = "Loại độc giả";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_MaDoc
            // 
            this.lbl_MaDoc.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_MaDoc.AutoSize = true;
            this.lbl_MaDoc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MaDoc.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_MaDoc.Location = new System.Drawing.Point(1153, 6);
            this.lbl_MaDoc.Name = "lbl_MaDoc";
            this.lbl_MaDoc.Size = new System.Drawing.Size(78, 32);
            this.lbl_MaDoc.TabIndex = 2;
            this.lbl_MaDoc.Text = "label4";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.SlateBlue;
            this.label3.Location = new System.Drawing.Point(327, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 32);
            this.label3.TabIndex = 1;
            this.label3.Text = "Mã độc giả";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            this.label19.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.SlateBlue;
            this.label19.Location = new System.Drawing.Point(296, 411);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(202, 32);
            this.label19.TabIndex = 17;
            this.label19.Text = "Tổng nợ hiện tại";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.SlateBlue;
            this.label17.Location = new System.Drawing.Point(314, 366);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(166, 32);
            this.label17.TabIndex = 15;
            this.label17.Text = "Ngày hết hạn";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.SlateBlue;
            this.label15.Location = new System.Drawing.Point(318, 321);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(159, 32);
            this.label15.TabIndex = 13;
            this.label15.Text = "Ngày lập thẻ";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_TongNo
            // 
            this.lbl_TongNo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_TongNo.AutoSize = true;
            this.lbl_TongNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TongNo.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_TongNo.Location = new System.Drawing.Point(1147, 411);
            this.lbl_TongNo.Name = "lbl_TongNo";
            this.lbl_TongNo.Size = new System.Drawing.Size(91, 32);
            this.lbl_TongNo.TabIndex = 18;
            this.lbl_TongNo.Text = "label20";
            // 
            // lbl_NgayHetHan
            // 
            this.lbl_NgayHetHan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_NgayHetHan.AutoSize = true;
            this.lbl_NgayHetHan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NgayHetHan.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_NgayHetHan.Location = new System.Drawing.Point(1147, 366);
            this.lbl_NgayHetHan.Name = "lbl_NgayHetHan";
            this.lbl_NgayHetHan.Size = new System.Drawing.Size(91, 32);
            this.lbl_NgayHetHan.TabIndex = 16;
            this.lbl_NgayHetHan.Text = "label18";
            // 
            // lbl_NgayLapThe
            // 
            this.lbl_NgayLapThe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_NgayLapThe.AutoSize = true;
            this.lbl_NgayLapThe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NgayLapThe.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lbl_NgayLapThe.Location = new System.Drawing.Point(1147, 321);
            this.lbl_NgayLapThe.Name = "lbl_NgayLapThe";
            this.lbl_NgayLapThe.Size = new System.Drawing.Size(91, 32);
            this.lbl_NgayLapThe.TabIndex = 14;
            this.lbl_NgayLapThe.Text = "label16";
            // 
            // lbl_SachDangMuon
            // 
            this.lbl_SachDangMuon.AutoSize = true;
            this.lbl_SachDangMuon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbl_SachDangMuon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SachDangMuon.Location = new System.Drawing.Point(0, 498);
            this.lbl_SachDangMuon.Name = "lbl_SachDangMuon";
            this.lbl_SachDangMuon.Size = new System.Drawing.Size(174, 32);
            this.lbl_SachDangMuon.TabIndex = 0;
            this.lbl_SachDangMuon.Text = "Số sách mượn";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.label1);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(3, 3);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1590, 89);
            this.panel5.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SlateBlue;
            this.label1.Location = new System.Drawing.Point(543, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(505, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "THÔNG TIN ĐỘC GIẢ";
            // 
            // tab_Sach
            // 
            this.tab_Sach.BackColor = System.Drawing.Color.Lavender;
            this.tab_Sach.Controls.Add(this.panel4);
            this.tab_Sach.Controls.Add(this.panel3);
            this.tab_Sach.Location = new System.Drawing.Point(4, 5);
            this.tab_Sach.Name = "tab_Sach";
            this.tab_Sach.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Sach.Size = new System.Drawing.Size(1596, 625);
            this.tab_Sach.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dgv_TraCuuSach);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 103);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1590, 519);
            this.panel4.TabIndex = 1;
            // 
            // dgv_TraCuuSach
            // 
            this.dgv_TraCuuSach.AllowUserToAddRows = false;
            this.dgv_TraCuuSach.AllowUserToDeleteRows = false;
            this.dgv_TraCuuSach.AllowUserToResizeColumns = false;
            this.dgv_TraCuuSach.AllowUserToResizeRows = false;
            this.dgv_TraCuuSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_TraCuuSach.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_TraCuuSach.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_TraCuuSach.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_TraCuuSach.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_TraCuuSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_TraCuuSach.ColumnHeadersHeight = 40;
            this.dgv_TraCuuSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_ID,
            this.Cot_TenTuaSach,
            this.Cot_TenTheLoai,
            this.Cot_NamXB,
            this.Cot_NhaXB,
            this.Cot_TacGia,
            this.Cot_SoLuong,
            this.Cot_SoLuongConLai});
            this.dgv_TraCuuSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_TraCuuSach.EnableHeadersVisualStyles = false;
            this.dgv_TraCuuSach.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_TraCuuSach.Location = new System.Drawing.Point(0, 0);
            this.dgv_TraCuuSach.MultiSelect = false;
            this.dgv_TraCuuSach.Name = "dgv_TraCuuSach";
            this.dgv_TraCuuSach.ReadOnly = true;
            this.dgv_TraCuuSach.RowHeadersVisible = false;
            this.dgv_TraCuuSach.RowHeadersWidth = 62;
            this.dgv_TraCuuSach.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_TraCuuSach.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_TraCuuSach.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_TraCuuSach.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_TraCuuSach.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_TraCuuSach.RowTemplate.Height = 35;
            this.dgv_TraCuuSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TraCuuSach.Size = new System.Drawing.Size(1590, 519);
            this.dgv_TraCuuSach.TabIndex = 3;
            this.dgv_TraCuuSach.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgv_TraCuuSach_RowPrePaint);
            // 
            // Cot_ID
            // 
            this.Cot_ID.DataPropertyName = "id";
            this.Cot_ID.HeaderText = "Id";
            this.Cot_ID.MinimumWidth = 8;
            this.Cot_ID.Name = "Cot_ID";
            this.Cot_ID.ReadOnly = true;
            this.Cot_ID.Visible = false;
            // 
            // Cot_TenTuaSach
            // 
            this.Cot_TenTuaSach.DataPropertyName = "TenTuaSach";
            this.Cot_TenTuaSach.HeaderText = "Tên tựa sách";
            this.Cot_TenTuaSach.MinimumWidth = 8;
            this.Cot_TenTuaSach.Name = "Cot_TenTuaSach";
            this.Cot_TenTuaSach.ReadOnly = true;
            // 
            // Cot_TenTheLoai
            // 
            this.Cot_TenTheLoai.DataPropertyName = "TenTheLoai";
            this.Cot_TenTheLoai.HeaderText = "Tên thể loại";
            this.Cot_TenTheLoai.MinimumWidth = 8;
            this.Cot_TenTheLoai.Name = "Cot_TenTheLoai";
            this.Cot_TenTheLoai.ReadOnly = true;
            // 
            // Cot_NamXB
            // 
            this.Cot_NamXB.DataPropertyName = "NamXB";
            this.Cot_NamXB.HeaderText = "Năm xuất bản";
            this.Cot_NamXB.MinimumWidth = 8;
            this.Cot_NamXB.Name = "Cot_NamXB";
            this.Cot_NamXB.ReadOnly = true;
            // 
            // Cot_NhaXB
            // 
            this.Cot_NhaXB.DataPropertyName = "NhaXB";
            this.Cot_NhaXB.HeaderText = "Nhà xuất bản";
            this.Cot_NhaXB.MinimumWidth = 8;
            this.Cot_NhaXB.Name = "Cot_NhaXB";
            this.Cot_NhaXB.ReadOnly = true;
            // 
            // Cot_TacGia
            // 
            this.Cot_TacGia.DataPropertyName = "TacGia";
            this.Cot_TacGia.HeaderText = "Tác giả";
            this.Cot_TacGia.MinimumWidth = 8;
            this.Cot_TacGia.Name = "Cot_TacGia";
            this.Cot_TacGia.ReadOnly = true;
            // 
            // Cot_SoLuong
            // 
            this.Cot_SoLuong.DataPropertyName = "SoLuong";
            this.Cot_SoLuong.HeaderText = "Số lượng";
            this.Cot_SoLuong.MinimumWidth = 8;
            this.Cot_SoLuong.Name = "Cot_SoLuong";
            this.Cot_SoLuong.ReadOnly = true;
            // 
            // Cot_SoLuongConLai
            // 
            this.Cot_SoLuongConLai.DataPropertyName = "SoLuongConLai";
            this.Cot_SoLuongConLai.HeaderText = "Hiện tại";
            this.Cot_SoLuongConLai.MinimumWidth = 8;
            this.Cot_SoLuongConLai.Name = "Cot_SoLuongConLai";
            this.Cot_SoLuongConLai.ReadOnly = true;
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1590, 100);
            this.panel3.TabIndex = 0;
            // 
            // tab_Phieu
            // 
            this.tab_Phieu.Location = new System.Drawing.Point(4, 5);
            this.tab_Phieu.Name = "tab_Phieu";
            this.tab_Phieu.Size = new System.Drawing.Size(1596, 625);
            this.tab_Phieu.TabIndex = 2;
            this.tab_Phieu.UseVisualStyleBackColor = true;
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
            // frmNguoiDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(1604, 747);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmNguoiDung";
            this.Text = "frmNguoiDung";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmNguoiDung_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tab_ThongTin.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.tab_Sach.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TraCuuSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Phieu;
        private System.Windows.Forms.Button btn_TraCuuSach;
        private System.Windows.Forms.Button btn_ThongTin;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_ThongTin;
        private System.Windows.Forms.TabPage tab_Sach;
        private System.Windows.Forms.TabPage tab_Phieu;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbl_TongNo;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lbl_NgayHetHan;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lbl_NgayLapThe;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lbl_DiaChi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_NgaySinh;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl_HoTen;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_LoaiDG;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_MaDoc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_SachDangMuon;
        private System.Windows.Forms.BindingSource qLThuVienDataSetBindingSource;
        private QLThuVienDataSet qLThuVienDataSet;
        private System.Windows.Forms.Button btn_DoiMatKhau;
        private System.Windows.Forms.Button btn_DangXuat;
        private System.Windows.Forms.Label lbl_DienThoai;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgv_TraCuuSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenTuaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenTheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NamXB;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_NhaXB;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TacGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_SoLuongConLai;
    }
}
namespace TieuLuan_Demo
{
    partial class frmQLND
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
            this.btn_TaoTaiKhoan = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgv_TaiKhoan = new System.Windows.Forms.DataGridView();
            this.Cot_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenDangNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TenNhom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TaiKhoan)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_Xoa);
            this.panel1.Controls.Add(this.btn_TaoTaiKhoan);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1381, 100);
            this.panel1.TabIndex = 0;
            // 
            // btn_TaoTaiKhoan
            // 
            this.btn_TaoTaiKhoan.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_TaoTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_TaoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TaoTaiKhoan.ForeColor = System.Drawing.Color.SlateBlue;
            this.btn_TaoTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.btn_TaoTaiKhoan.Name = "btn_TaoTaiKhoan";
            this.btn_TaoTaiKhoan.Size = new System.Drawing.Size(206, 100);
            this.btn_TaoTaiKhoan.TabIndex = 0;
            this.btn_TaoTaiKhoan.Text = "Tạo tài khoản";
            this.btn_TaoTaiKhoan.UseVisualStyleBackColor = true;
            this.btn_TaoTaiKhoan.Click += new System.EventHandler(this.btn_TaoTaiKhoan_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgv_TaiKhoan);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1381, 699);
            this.panel2.TabIndex = 1;
            // 
            // dgv_TaiKhoan
            // 
            this.dgv_TaiKhoan.AllowUserToAddRows = false;
            this.dgv_TaiKhoan.AllowUserToDeleteRows = false;
            this.dgv_TaiKhoan.AllowUserToResizeColumns = false;
            this.dgv_TaiKhoan.AllowUserToResizeRows = false;
            this.dgv_TaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_TaiKhoan.BackgroundColor = System.Drawing.Color.Lavender;
            this.dgv_TaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_TaiKhoan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_TaiKhoan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SlateBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_TaiKhoan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_TaiKhoan.ColumnHeadersHeight = 40;
            this.dgv_TaiKhoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_ID,
            this.Cot_TenDangNhap,
            this.Cot_TenNhom});
            this.dgv_TaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_TaiKhoan.EnableHeadersVisualStyles = false;
            this.dgv_TaiKhoan.GridColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_TaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.dgv_TaiKhoan.MultiSelect = false;
            this.dgv_TaiKhoan.Name = "dgv_TaiKhoan";
            this.dgv_TaiKhoan.ReadOnly = true;
            this.dgv_TaiKhoan.RowHeadersVisible = false;
            this.dgv_TaiKhoan.RowHeadersWidth = 62;
            this.dgv_TaiKhoan.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgv_TaiKhoan.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Lavender;
            this.dgv_TaiKhoan.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgv_TaiKhoan.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgv_TaiKhoan.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_TaiKhoan.RowTemplate.Height = 35;
            this.dgv_TaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TaiKhoan.Size = new System.Drawing.Size(1381, 699);
            this.dgv_TaiKhoan.TabIndex = 3;
            this.dgv_TaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_TaiKhoan_CellClick);
            // 
            // Cot_ID
            // 
            this.Cot_ID.DataPropertyName = "id";
            this.Cot_ID.HeaderText = "id";
            this.Cot_ID.MinimumWidth = 8;
            this.Cot_ID.Name = "Cot_ID";
            this.Cot_ID.ReadOnly = true;
            this.Cot_ID.Visible = false;
            // 
            // Cot_TenDangNhap
            // 
            this.Cot_TenDangNhap.DataPropertyName = "TenDangNhap";
            this.Cot_TenDangNhap.HeaderText = "Tên đăng nhập";
            this.Cot_TenDangNhap.MinimumWidth = 8;
            this.Cot_TenDangNhap.Name = "Cot_TenDangNhap";
            this.Cot_TenDangNhap.ReadOnly = true;
            // 
            // Cot_TenNhom
            // 
            this.Cot_TenNhom.DataPropertyName = "TenNhomNguoiDung";
            this.Cot_TenNhom.HeaderText = "Tên nhóm";
            this.Cot_TenNhom.MinimumWidth = 8;
            this.Cot_TenNhom.Name = "Cot_TenNhom";
            this.Cot_TenNhom.ReadOnly = true;
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Xoa.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Xoa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Xoa.ForeColor = System.Drawing.Color.SlateBlue;
            this.btn_Xoa.Location = new System.Drawing.Point(206, 0);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(206, 100);
            this.btn_Xoa.TabIndex = 1;
            this.btn_Xoa.Text = "Xoá tài khoản";
            this.btn_Xoa.UseVisualStyleBackColor = true;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // frmQLND
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1381, 799);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQLND";
            this.Text = "frmQLND";
            this.Load += new System.EventHandler(this.frmQLND_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TaiKhoan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgv_TaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenDangNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TenNhom;
        private System.Windows.Forms.Button btn_TaoTaiKhoan;
        private System.Windows.Forms.Button btn_Xoa;
    }
}
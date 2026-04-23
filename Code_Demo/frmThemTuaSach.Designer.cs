namespace TieuLuan_Demo
{
    partial class frmThemTuaSach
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
            this.panel7 = new System.Windows.Forms.Panel();
            this.btn_QuayLai = new System.Windows.Forms.Button();
            this.btn_ThemTuaSach = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.btn_ThemTG = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cbx_TacGia = new System.Windows.Forms.ComboBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.dgv_DanhSachTG = new System.Windows.Forms.DataGridView();
            this.Cot_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cot_TacGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.cbx_TheLoai = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_ThemTuaSach = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DanhSachTG)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(276, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(616, 805);
            this.panel1.TabIndex = 0;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btn_QuayLai);
            this.panel7.Controls.Add(this.btn_ThemTuaSach);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(0, 638);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(616, 154);
            this.panel7.TabIndex = 5;
            // 
            // btn_QuayLai
            // 
            this.btn_QuayLai.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_QuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_QuayLai.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QuayLai.ForeColor = System.Drawing.Color.Lavender;
            this.btn_QuayLai.Location = new System.Drawing.Point(383, 25);
            this.btn_QuayLai.Name = "btn_QuayLai";
            this.btn_QuayLai.Size = new System.Drawing.Size(156, 62);
            this.btn_QuayLai.TabIndex = 7;
            this.btn_QuayLai.Text = "Quay lại";
            this.btn_QuayLai.UseVisualStyleBackColor = false;
            this.btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // btn_ThemTuaSach
            // 
            this.btn_ThemTuaSach.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemTuaSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThemTuaSach.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemTuaSach.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemTuaSach.Location = new System.Drawing.Point(127, 28);
            this.btn_ThemTuaSach.Name = "btn_ThemTuaSach";
            this.btn_ThemTuaSach.Size = new System.Drawing.Size(156, 62);
            this.btn_ThemTuaSach.TabIndex = 6;
            this.btn_ThemTuaSach.Text = "Thêm ";
            this.btn_ThemTuaSach.UseVisualStyleBackColor = false;
            this.btn_ThemTuaSach.Click += new System.EventHandler(this.btn_ThemTuaSach_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.btn_ThemTG);
            this.panel6.Controls.Add(this.label5);
            this.panel6.Controls.Add(this.cbx_TacGia);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(0, 517);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(616, 121);
            this.panel6.TabIndex = 4;
            // 
            // btn_ThemTG
            // 
            this.btn_ThemTG.BackColor = System.Drawing.Color.SlateBlue;
            this.btn_ThemTG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThemTG.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemTG.ForeColor = System.Drawing.Color.Lavender;
            this.btn_ThemTG.Location = new System.Drawing.Point(366, 45);
            this.btn_ThemTG.Name = "btn_ThemTG";
            this.btn_ThemTG.Size = new System.Drawing.Size(173, 49);
            this.btn_ThemTG.TabIndex = 5;
            this.btn_ThemTG.Text = "Thêm tác giả";
            this.btn_ThemTG.UseVisualStyleBackColor = false;
            this.btn_ThemTG.Click += new System.EventHandler(this.btn_ThemTG_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(122, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 30);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tác giả";
            // 
            // cbx_TacGia
            // 
            this.cbx_TacGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_TacGia.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_TacGia.FormattingEnabled = true;
            this.cbx_TacGia.Location = new System.Drawing.Point(127, 45);
            this.cbx_TacGia.Name = "cbx_TacGia";
            this.cbx_TacGia.Size = new System.Drawing.Size(217, 46);
            this.cbx_TacGia.TabIndex = 3;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.label6);
            this.panel5.Controls.Add(this.dgv_DanhSachTG);
            this.panel5.Controls.Add(this.label4);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 300);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(616, 217);
            this.panel5.TabIndex = 3;
            // 
            // dgv_DanhSachTG
            // 
            this.dgv_DanhSachTG.AllowUserToAddRows = false;
            this.dgv_DanhSachTG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_DanhSachTG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DanhSachTG.ColumnHeadersVisible = false;
            this.dgv_DanhSachTG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cot_ID,
            this.Cot_TacGia});
            this.dgv_DanhSachTG.Location = new System.Drawing.Point(127, 36);
            this.dgv_DanhSachTG.Name = "dgv_DanhSachTG";
            this.dgv_DanhSachTG.RowHeadersVisible = false;
            this.dgv_DanhSachTG.RowHeadersWidth = 62;
            this.dgv_DanhSachTG.RowTemplate.Height = 28;
            this.dgv_DanhSachTG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_DanhSachTG.Size = new System.Drawing.Size(412, 145);
            this.dgv_DanhSachTG.TabIndex = 2;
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
            // Cot_TacGia
            // 
            this.Cot_TacGia.DataPropertyName = "TenTacGia";
            this.Cot_TacGia.HeaderText = "Tác giả";
            this.Cot_TacGia.MinimumWidth = 8;
            this.Cot_TacGia.Name = "Cot_TacGia";
            this.Cot_TacGia.ReadOnly = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(122, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(180, 30);
            this.label4.TabIndex = 1;
            this.label4.Text = "Danh sách tác giả";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.cbx_TheLoai);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 200);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(616, 100);
            this.panel4.TabIndex = 2;
            // 
            // cbx_TheLoai
            // 
            this.cbx_TheLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbx_TheLoai.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_TheLoai.FormattingEnabled = true;
            this.cbx_TheLoai.Location = new System.Drawing.Point(127, 33);
            this.cbx_TheLoai.Name = "cbx_TheLoai";
            this.cbx_TheLoai.Size = new System.Drawing.Size(412, 46);
            this.cbx_TheLoai.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(122, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 30);
            this.label3.TabIndex = 0;
            this.label3.Text = "Thể loại*";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.txt_ThemTuaSach);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 100);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(616, 100);
            this.panel3.TabIndex = 1;
            // 
            // txt_ThemTuaSach
            // 
            this.txt_ThemTuaSach.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_ThemTuaSach.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ThemTuaSach.Location = new System.Drawing.Point(127, 36);
            this.txt_ThemTuaSach.Name = "txt_ThemTuaSach";
            this.txt_ThemTuaSach.Size = new System.Drawing.Size(412, 38);
            this.txt_ThemTuaSach.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(122, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "Thêm tựa sách*";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(616, 100);
            this.panel2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SlateBlue;
            this.label1.Location = new System.Drawing.Point(140, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(382, 60);
            this.label1.TabIndex = 0;
            this.label1.Text = "THÊM TỰA SÁCH";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(294, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(245, 30);
            this.label6.TabIndex = 3;
            this.label6.Text = "Nhấn nút delete để xoá*";
            // 
            // frmThemTuaSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(1168, 891);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmThemTuaSach";
            this.Text = "frmThemTuaSach";
            this.Load += new System.EventHandler(this.frmThemTuaSach_Load);
            this.panel1.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DanhSachTG)).EndInit();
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
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_TheLoai;
        private System.Windows.Forms.TextBox txt_ThemTuaSach;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbx_TacGia;
        private System.Windows.Forms.Button btn_ThemTuaSach;
        private System.Windows.Forms.Button btn_ThemTG;
        private System.Windows.Forms.Button btn_QuayLai;
        private System.Windows.Forms.DataGridView dgv_DanhSachTG;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cot_TacGia;
        private System.Windows.Forms.Label label6;
    }
}
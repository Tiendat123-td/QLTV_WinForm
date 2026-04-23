namespace TieuLuan_Demo
{
    partial class frmReport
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.dsThongKeTheLoaiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsThongKeTheLoai = new TieuLuan_Demo.dsThongKeTheLoai();
            this.qLThuVienDataSet = new TieuLuan_Demo.QLThuVienDataSet();
            this.qLThuVienDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.dsThongKeTheLoaiBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsThongKeTheLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dsThongKeTheLoaiBindingSource
            // 
            this.dsThongKeTheLoaiBindingSource.DataSource = this.dsThongKeTheLoai;
            this.dsThongKeTheLoaiBindingSource.Position = 0;
            // 
            // dsThongKeTheLoai
            // 
            this.dsThongKeTheLoai.DataSetName = "dsThongKeTheLoai";
            this.dsThongKeTheLoai.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // qLThuVienDataSet
            // 
            this.qLThuVienDataSet.DataSetName = "QLThuVienDataSet";
            this.qLThuVienDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // qLThuVienDataSetBindingSource
            // 
            this.qLThuVienDataSetBindingSource.DataSource = this.qLThuVienDataSet;
            this.qLThuVienDataSetBindingSource.Position = 0;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsThongKeTheLoai";
            reportDataSource1.Value = this.dsThongKeTheLoaiBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TieuLuan_Demo.dsThongKeTheLoai.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(800, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "frmReport";
            this.Text = "frmReport";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dsThongKeTheLoaiBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsThongKeTheLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLThuVienDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource thongKeMuonBindingSource;
       // private ThongKeMuon thongKeMuon;
        private System.Windows.Forms.BindingSource qLThuVienDataSetBindingSource;
        private QLThuVienDataSet qLThuVienDataSet;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource dsThongKeTheLoaiBindingSource;
        private dsThongKeTheLoai dsThongKeTheLoai;
    }
}
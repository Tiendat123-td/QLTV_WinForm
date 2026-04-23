using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace TieuLuan_Demo
{
    public partial class frmReport : Form
    {
        DataTable _dt;
        public frmReport(DataTable dt)
        {
            InitializeComponent();
            this._dt = dt;
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            ReportDataSource rds = new ReportDataSource("dsThongKeTheLoai", _dt);

            reportViewer1.LocalReport.ReportEmbeddedResource ="TieuLuan_Demo.rptThongKeTheLoai.rdlc";

            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }
    }
}

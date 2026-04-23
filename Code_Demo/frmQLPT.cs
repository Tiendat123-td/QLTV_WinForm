using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TieuLuan_Demo
{
    public partial class frmQLPT : Form
    {
        public frmQLPT()
        {
            InitializeComponent();
        }
        void LoadCongNo()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = @"
                    SELECT                     
                        DG.MaDocGia,
                        DG.TenDocGia,
                        DG.TongNoHienTai
                    FROM DOCGIA DG
                    WHERE DG.TongNoHienTai > 0";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv_CongNo.DataSource = dt;

            conn.dongKetnoi();
        }
        void LoadPhieuThu()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = @"
                        SELECT 
                            PT.SoPhieuThu,
                            DG.MaDocGia,
                            DG.TenDocGia,
                            PT.SoTienThu,
                            PT.NgayLap
                        FROM PHIEUTHU PT
                        JOIN DOCGIA DG ON PT.idDocGia = DG.id
                        ORDER BY PT.NgayLap DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv_LichSuThu.DataSource = dt;

            conn.dongKetnoi();
        }

        private void frmQLPT_Load(object sender, EventArgs e)
        {
            LoadPhieuThu();
            LoadCongNo();
        }

        private void btn_LichSuThu_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tab_LichSuThu;
        }

        private void btn_CongNo_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tab_CongNo;
        }

        private void btn_ThemPhieuThu_Click(object sender, EventArgs e)
        {
            frmThemPhieuThuPhat f = new frmThemPhieuThuPhat();
            if(f.ShowDialog() == DialogResult.OK)
            {
                LoadPhieuThu();
            }
        }
    }
}

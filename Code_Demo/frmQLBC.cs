using Microsoft.Reporting.WinForms;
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
    public partial class frmQLBC : Form
    {
        public frmQLBC()
        {
            InitializeComponent();
        }

        DataTable LoadThongKe(DateTime tuNgay, DateTime denNgay, out int tong)
        {
            Connection ketnoi = new Connection();
            tong = 0;

            if (!ketnoi.moKetnoi())
                return null;

            string query = @"
                    SELECT 
                        TL.MaTheLoai,
                        TL.TenTheLoai,
                        COUNT(PM.SoPhieuMuonTra) AS SoLuotMuon
                    FROM PHIEUMUONTRA PM
                    JOIN CUONSACH CS ON PM.idCuonSach = CS.id
                    JOIN SACH S ON CS.idSach = S.id
                    JOIN TUASACH TS ON S.idTuaSach = TS.id
                    JOIN THELOAI TL ON TS.idTheLoai = TL.id
                    WHERE PM.NgayMuon BETWEEN @TuNgay AND @DenNgay
                    GROUP BY TL.MaTheLoai, TL.TenTheLoai
                    ORDER BY SoLuotMuon DESC";

            SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            // Tổng
            string queryTong = @"
                SELECT COUNT(*) 
                FROM PHIEUMUONTRA
                WHERE NgayMuon BETWEEN @TuNgay AND @DenNgay";

            SqlCommand cmdTong = new SqlCommand(queryTong, ketnoi.conn);
            cmdTong.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmdTong.Parameters.AddWithValue("@DenNgay", denNgay);

            tong = (int)cmdTong.ExecuteScalar();

            // Tỷ lệ
            dt.Columns.Add("TiLeMuon", typeof(double));

            foreach (DataRow row in dt.Rows)
            {
                int soLuot = Convert.ToInt32(row["SoLuotMuon"]);
                double tiLe = tong == 0 ? 0 : (soLuot * 100.0 / tong);
                row["TiLeMuon"] = Math.Round(tiLe, 2);
            }

            ketnoi.dongKetnoi();
            return dt;
        }
        private void btn_XuatBaoCao_Click(object sender, EventArgs e)
        {
            if (dgv_BaoCao.DataSource == null)
            {
                MessageBox.Show("Vui lòng thống kê trước!");
                return;
            }

            DataTable dt = (DataTable)dgv_BaoCao.DataSource;

            // 🔥 mở form report
            frmReport f = new frmReport(dt);
            f.ShowDialog(); // hoặc Show()
        }

        private void frmQLBC_Load(object sender, EventArgs e)
        {

            
           
        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = date_TuNgay.Value;
            DateTime denNgay = date_DenNgay.Value;

            int tong;
            DataTable dt = LoadThongKe(tuNgay, denNgay, out tong);

            if (dt == null) return;

            dgv_BaoCao.DataSource = dt;

            lbl_LuotMuon.Text = "Tổng lượt mượn: " + tong;

            dgv_BaoCao.Columns["TiLeMuon"].DefaultCellStyle.Format = "N2";
            dgv_BaoCao.Columns["TiLeMuon"].HeaderText = "Tỷ lệ (%)";
        }
    }
}

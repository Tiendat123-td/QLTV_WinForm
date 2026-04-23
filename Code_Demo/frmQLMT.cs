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
    public partial class frmQLMT : Form
    {
        public frmQLMT()
        {
            InitializeComponent();
        }

        private void btn_ThemPhieu_Click(object sender, EventArgs e)
        {
            frmThemPhieuMuon f = new frmThemPhieuMuon();
            f.ShowDialog();
        }

        void LoadPhieuMuon(string filter = "ALL")
        {
            Connection ketnoi = new Connection();
            if (ketnoi.moKetnoi())
            {
                string query = @"
                   SELECT 
                            PM.SoPhieuMuonTra,
                            DG.TenDocGia,
                            TS.TenTuaSach,
                            PM.NgayMuon,
                            PM.HanTra,
                            PM.NgayTra,
                           CASE 
                                WHEN PM.NgayTra IS NOT NULL THEN PM.SoTienPhat
                                ELSE NULL
                            END AS SoTienPhat,
                            CASE 
                                WHEN PM.NgayTra IS NULL THEN N'Chưa trả'
                                ELSE N'Đã trả'
                            END AS TrangThai
                        FROM PHIEUMUONTRA PM
                        JOIN DOCGIA DG ON PM.idDocGia = DG.id
                        JOIN CUONSACH CS ON PM.idCuonSach = CS.id
                        JOIN SACH S ON CS.idSach = S.id
                        JOIN TUASACH TS ON S.idTuaSach = TS.id
                        WHERE 1=1
                    ";

                if (filter == "CHUATRA")
                    query += " AND PM.NgayTra IS NULL";
                else if (filter == "DATRA")
                    query += " AND PM.NgayTra IS NOT NULL";

                SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_MT.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmQLMT_Load(object sender, EventArgs e)
        {
            cbx_MuonTraTinhTrang.Items.Add("Tất cả");
            cbx_MuonTraTinhTrang.Items.Add("Chưa trả");
            cbx_MuonTraTinhTrang.Items.Add("Đã trả");

            cbx_MuonTraTinhTrang.SelectedIndex = 0;
            
            LoadPhieuMuon(); // load ALL
        }

        private void cbx_MuonTraTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_MuonTraTinhTrang.SelectedIndex == 0)
                LoadPhieuMuon("ALL");
            else if (cbx_MuonTraTinhTrang.SelectedIndex == 1)
                LoadPhieuMuon("CHUATRA");
            else
                LoadPhieuMuon("DATRA");
        }

        private void dgv_MT_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = dgv_MT.Rows[e.RowIndex];

            if (row.Cells["Cot_TrangThai"].Value.ToString() == "Chưa trả")
            {
                DateTime hanTra = Convert.ToDateTime(row.Cells["Cot_HanTra"].Value);

                if (hanTra < DateTime.Now)
                    row.DefaultCellStyle.BackColor = Color.OrangeRed; // quá hạn
                else
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }

        private void btn_TraSach_Click(object sender, EventArgs e)
        {
            frmPhieuTraSach f = new frmPhieuTraSach();

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadPhieuMuon(); 
                MessageBox.Show("Đã cập nhật phiếu mượn!");
            }
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            LoadPhieuMuon();
        }
    }
}

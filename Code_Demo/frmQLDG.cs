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
    public partial class frmQLDG : Form
    {
        public frmQLDG()
        {
            InitializeComponent();
        }

        private void frmQLDG_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void btn_DocGia_Click(object sender, EventArgs e)
        {
            tab_Control.SelectedTab = tab_DocGia;
        }

        private void btn_LoaiDG_Click(object sender, EventArgs e)
        {
            tab_Control.SelectedTab = tab_LoaiDG;
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }
                // Độc Giả
                string queryDG = @"
                            SELECT 
                                DG.id,
                                DG.MaDocGia,
                                DG.TenDocGia,
                                DG.NgaySinh,
                                DG.NgayHetHan,
                                DG.TongNoHienTai,
                                LDG.TenLoaiDocGia,
                                (
                                    SELECT COUNT(*) 
                                    FROM PHIEUMUONTRA PMT 
                                    WHERE PMT.idDocGia = DG.id 
                                    AND PMT.NgayTra IS NULL
                                ) AS SachDangMuon
                            FROM DOCGIA DG
                            INNER JOIN LOAIDOCGIA LDG ON DG.idLoaiDocGia = LDG.id";

                SqlDataAdapter daDG = new SqlDataAdapter(queryDG, ketnoi.conn);
                DataTable dtDG = new DataTable();
                daDG.Fill(dtDG);

                dgv_DocGia.DataSource = dtDG;

                // Load Loại Độc Giả
                string queryLoai = "SELECT id, TenLoaiDocGia FROM LOAIDOCGIA";

                SqlDataAdapter daLoai = new SqlDataAdapter(queryLoai, ketnoi.conn);
                DataTable dtLoai = new DataTable();
                daLoai.Fill(dtLoai);

                dgv_LoaiDG.AutoGenerateColumns = false;
                dgv_LoaiDG.DataSource = dtLoai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Load: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }


        private void TimKiemDocGia(string tuKhoa)
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = @"
                            SELECT DG.id, DG.MaDocGia, DG.TenDocGia, 
                                   LDG.TenLoaiDocGia, DG.NgayHetHan, DG.TongNoHienTai,
                                   (
                                       SELECT COUNT(*) 
                                       FROM PHIEUMUONTRA PMT 
                                       WHERE PMT.idDocGia = DG.id 
                                       AND PMT.NgayTra IS NULL
                                   ) AS SachDangMuon
                            FROM DOCGIA DG
                            INNER JOIN LOAIDOCGIA LDG ON DG.idLoaiDocGia = LDG.id
                            WHERE DG.MaDocGia LIKE @key OR DG.TenDocGia LIKE @key";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@key", "%" + tuKhoa + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_DocGia.DataSource = dt;

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            TimKiemDocGia(txt_TimKiem.Text.Trim());
        }

        private void txt_TimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_TimKiem.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
        private void btn_ThemDG_Click(object sender, EventArgs e)
        {
            frmThemDocGia f = new frmThemDocGia();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btn_ThemLoaiDG_Click(object sender, EventArgs e)
        {
            frmThemTheLoaiDG f = new frmThemTheLoaiDG();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void dgv_DocGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv_DocGia.Columns[e.ColumnIndex].Name == "Cot_EditDG")
            {
                try
                {
                    int id = Convert.ToInt32(dgv_DocGia.Rows[e.RowIndex].Cells["Cot_ID_DG"].Value);

                    frmThongTinDG frm = new frmThongTinDG(id);

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lấy ID: " + ex.Message);
                }
            }
        }

        private void dgv_LoaiDG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int idLoaiDG = Convert.ToInt32(dgv_LoaiDG.Rows[e.RowIndex].Cells["Cot_MaLoai"].Value);

                frmSuaTheLoai frm = new frmSuaTheLoai(idLoaiDG);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy ID: " + ex.Message);
            }
        }
    }
}
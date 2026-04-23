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
    public partial class frmNguoiDung : Form
    {
        int idDocGia;
        public frmNguoiDung(int id)
        {
            InitializeComponent();
            this.idDocGia = id;
        }

        private void btn_ThongTin_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tab_ThongTin;
        }

        private void btn_Sach_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tab_Sach;
        }

        private void btn_Phieu_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tab_Phieu;
        }
        private void LoadDataSach()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    string query = @"
                        SELECT 
                            TS.id,
                            TS.TenTuaSach,
                            TL.TenTheLoai,
                            S.NamXB,
                            S.NhaXB,
                            STRING_AGG(TG.TenTacGia, ', ') AS TacGia,
                            S.SoLuong,
                            S.SoLuongConLai
                        FROM SACH S
                        JOIN TUASACH TS ON S.idTuaSach = TS.id
                        JOIN THELOAI TL ON TS.idTheLoai = TL.id
                        LEFT JOIN CT_TACGIA CT ON TS.id = CT.idTuaSach
                        LEFT JOIN TACGIA TG ON CT.idTacGia = TG.id
                        GROUP BY 
                            TS.id,
                            TS.TenTuaSach,
                            TL.TenTheLoai,
                            S.NamXB,
                            S.NhaXB,
                            S.SoLuong,
                            S.SoLuongConLai
                        ORDER BY TS.TenTuaSach
                        ";
                    SqlDataReader reader = ketnoi.truyvan(query);

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();

                    dgv_TraCuuSach.DataSource = dt;

                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sách: " + ex.Message);
            }
        }

        private void frmNguoiDung_Load(object sender, EventArgs e)
        {
            LoadDataSach();
            LoadDataThongTin();
        }
        private void LoadDataThongTin()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    string query = @"
                SELECT 
                    DG.MaDocGia,
                    DG.TenDocGia,
                    LDG.TenLoaiDocGia,
                    DG.Email,
                    DG.DiaChi,
                    DG.SoDienThoai,
                    DG.NgayLapThe,
                    DG.NgayHetHan,
                    DG.TongNoHienTai,
                    (
                        SELECT COUNT(*) 
                        FROM PHIEUMUONTRA PMT
                        WHERE PMT.idDocGia = DG.id AND PMT.NgayTra IS NULL
                    ) AS SachDangMuon
                FROM DOCGIA DG
                JOIN LOAIDOCGIA LDG ON DG.idLoaiDocGia = LDG.id
                WHERE DG.idNguoiDung = @idNguoiDung
            ";

                    SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                    cmd.Parameters.AddWithValue("@idNguoiDung",idDocGia);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lbl_HoTen.Text = reader["TenDocGia"].ToString();
                        lbl_MaDoc.Text = reader["MaDocGia"].ToString();
                        lbl_LoaiDG.Text = reader["TenLoaiDocGia"].ToString();
                        lbl_NgaySinh.Text = Convert.ToDateTime(reader["NgayLapThe"]).ToShortDateString();
                        lbl_DiaChi.Text = reader["DiaChi"].ToString();
                        lbl_Email.Text = reader["Email"].ToString();
                        lbl_DienThoai.Text = reader["SoDienThoai"].ToString();
                        lbl_NgayLapThe.Text = Convert.ToDateTime(reader["NgayLapThe"]).ToShortDateString();
                        lbl_NgayHetHan.Text = Convert.ToDateTime(reader["NgayHetHan"]).ToShortDateString();
                        lbl_TongNo.Text = reader["TongNoHienTai"].ToString();
                        lbl_SachDangMuon.Text = "Sách đang mượn: " + reader["SachDangMuon"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thông tin: " + ex.Message);
            }
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btn_DoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau(idDocGia);
            if (f.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Bạn vừa đổi mật khẩu!");
            }
        }

        private void dgv_TraCuuSach_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            foreach (DataGridViewRow row in dgv_TraCuuSach.Rows)
            {
                if (row.Cells["Cot_SoLuongConLai"].Value != null)
                {
                    int sl = Convert.ToInt32(row.Cells["Cot_SoLuongConLai"].Value);

                    if (sl == 0)
                        row.DefaultCellStyle.BackColor = Color.LightCoral; // hết sách
                    else
                        row.DefaultCellStyle.BackColor = Color.LightGreen; // còn sách
                }
            }
        }
    }
}

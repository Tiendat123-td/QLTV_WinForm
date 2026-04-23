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
    public partial class frmThongTinDG : Form
    {
  
        int idDocGia;
        public frmThongTinDG(int id)
        {
            InitializeComponent();
            this.idDocGia = id;
        }

        public frmThongTinDG()
        {
        }

        private void LoadThongTinDocGia()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = "SELECT * FROM DOCGIA WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idDocGia);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    //HIỂN THỊ TRỰC TIẾP
                    lbl_MaDG.Text = dr["MaDocGia"]?.ToString() ?? "N/A";
                    lbl_HoTen.Text = dr["TenDocGia"]?.ToString() ?? "N/A";

                    lbl_Email.Text = string.IsNullOrEmpty(dr["Email"]?.ToString())
                        ? "N/A"
                        : dr["Email"].ToString();

                    lbl_SDT.Text = string.IsNullOrEmpty(dr["SoDienThoai"]?.ToString())
                        ? "N/A"
                        : dr["SoDienThoai"].ToString();

                    lbl_Diachi.Text = string.IsNullOrEmpty(dr["DiaChi"]?.ToString())
                        ? "N/A"
                        : dr["DiaChi"].ToString();

                    // ngày sinh
                    if (dr["NgaySinh"] != DBNull.Value)
                        lbl_NgaySinh.Text = Convert.ToDateTime(dr["NgaySinh"]).ToString("dd/MM/yyyy");
                    else
                        lbl_NgaySinh.Text = "N/A";

                    // ngày lập
                    if (dr["NgayLapThe"] != DBNull.Value)
                        lbl_NgayLap.Text = Convert.ToDateTime(dr["NgayLapThe"]).ToString("dd/MM/yyyy");
                    else
                        lbl_NgayLap.Text = "N/A";

                    // ngày hết hạn
                    if (dr["NgayHetHan"] != DBNull.Value)
                        lbl_NgayHetHan.Text = Convert.ToDateTime(dr["NgayHetHan"]).ToString("dd/MM/yyyy");
                    else
                        lbl_NgayHetHan.Text = "N/A";

                    // tổng nợ
                    int tongNo = dr["TongNoHienTai"] != DBNull.Value
                        ? Convert.ToInt32(dr["TongNoHienTai"])
                        : 0;

                    lbl_TongNo.Text = string.Format("{0:N0} VND", tongNo);

                    // lưu lại id loại để load tên
                    int idLoai = dr["idLoaiDocGia"] != DBNull.Value
                        ? Convert.ToInt32(dr["idLoaiDocGia"])
                        : 0;

                    dr.Close();

                    // load loại độc giả
                    LoadLoaiDocGia(idLoai);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy độc giả");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thông tin: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }
        private void LoadLoaiDocGia(int idLoai)
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi()) return;

                string sql = "SELECT TenLoaiDocGia FROM LOAIDOCGIA WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idLoai);

                object result = cmd.ExecuteScalar();

                lbl_LoaiDG.Text = result != null ? result.ToString() : "N/A";

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load loại DG: " + ex.Message);
            }
        }


        private void btn_SuaThongTin_Click(object sender, EventArgs e)
        {
            frmSuaTheDocGia f = new frmSuaTheDocGia(idDocGia);

            if (f.ShowDialog() == DialogResult.OK)
            {
                // reload lại dữ liệu mới nhất
                LoadThongTinDocGia();
                LoadLichSuMuon();
            }
        }

        private void LoadLichSuMuon()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = @"
                        SELECT 
                            PM.SoPhieuMuonTra,
                            CS.MaCuonSach,
                            TS.TenTuaSach,
                            PM.NgayMuon,
                            PM.HanTra,
                            PM.SoTienPhat
                        FROM PHIEUMUONTRA PM
                        JOIN CUONSACH CS ON PM.idCuonSach = CS.id
                        JOIN SACH S ON CS.idSach = S.id
                        JOIN TUASACH TS ON S.idTuaSach = TS.id
                        WHERE PM.idDocGia = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idDocGia);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_LichSuMuon.DataSource = dt;

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load lịch sử mượn: " + ex.Message);
            }
        }

        private void frmThongTinDG_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            LoadThongTinDocGia();
            LoadLichSuMuon();
        }

        private void btn_Quaylai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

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
    public partial class frmThemPhieuMuon : Form
    {
        public frmThemPhieuMuon()
        {
            InitializeComponent();
        }

        private void frmThongPhieuMuonTra_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadDocGia();
            LoadTuaSach();

            date_NgayMuon.Value = DateTime.Now;
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadTuaSach()
        {
            Connection ketnoi = new Connection();
            if (!ketnoi.moKetnoi()) return;

            string query = @"
                    SELECT 
                        TS.id,
                        TS.TenTuaSach,
                        TL.TenTheLoai,
                        S.SoLuongConLai
                    FROM TUASACH TS
                    LEFT JOIN THELOAI TL ON TS.idTheLoai = TL.id
                    LEFT JOIN SACH S ON S.idTuaSach = TS.id
                    ORDER BY TS.TenTuaSach";

            SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbx_MaCuonSach.DataSource = dt;
            cbx_MaCuonSach.DisplayMember = "TenTuaSach";
            cbx_MaCuonSach.ValueMember = "id";

            ketnoi.dongKetnoi();
        }
        private void LoadDocGia()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = "SELECT id, TenDocGia, TongNoHienTai FROM DOCGIA";
            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbx_MaDG.DataSource = dt;
            cbx_MaDG.DisplayMember = "TenDocGia";
            cbx_MaDG.ValueMember = "id";

            conn.dongKetnoi();
        }


        private void cbx_MaDG_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_MaDG.SelectedIndex != -1)
            {
                DataRowView drv = cbx_MaDG.SelectedItem as DataRowView;
                lbl_TenDG.Text = drv["TenDocGia"].ToString();
                lbl_NoHienTai.Text = drv["TongNoHienTai"].ToString() + " VNĐ";
            }
            else
            {
                lbl_TenDG.Text = "";
                lbl_NoHienTai.Text = "0 VNĐ";
            }
        }

        private void date_NgayMuon_ValueChanged(object sender, EventArgs e)
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            SqlCommand cmd = new SqlCommand("SELECT SoNgayMuonToiDa FROM THAMSO WHERE TrangThai = 1", conn.conn);
            int soNgay = (int)cmd.ExecuteScalar();

            DateTime hanTra = date_NgayMuon.Value.AddDays(soNgay);
            lbl_NgayTra.Text = hanTra.ToString("dd/MM/yyyy");

            conn.dongKetnoi();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (cbx_MaDG.SelectedIndex == -1 || cbx_MaCuonSach.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn đầy đủ Độc Giả và Tựa Sách!");
                return;
            }

            int idDocGia = (int)cbx_MaDG.SelectedValue;
            int idTuaSach = (int)cbx_MaCuonSach.SelectedValue;
            DateTime ngayMuon = date_NgayMuon.Value;

            try
            {
                Connection conn = new Connection();
                if (!conn.moKetnoi()) return;

                // 1. Kiểm tra còn sách không
                SqlCommand cmdCheck = new SqlCommand(
                    "SELECT COUNT(*) \r\nFROM CUONSACH CS\r\nJOIN SACH S ON CS.idSach = S.id\r\nWHERE S.idTuaSach = @idTuaSach\r\nAND CS.TinhTrang = 1",
                    conn.conn
                );
                cmdCheck.Parameters.AddWithValue("@idTuaSach", idTuaSach);

                object checkResult = cmdCheck.ExecuteScalar();
                int soLuongCon = (checkResult != DBNull.Value) ? Convert.ToInt32(checkResult) : 0;

                if (soLuongCon <= 0)
                {
                    MessageBox.Show("Tựa sách này đã hết, không thể mượn!");
                    conn.dongKetnoi();
                    return;
                }

                // 2. Gọi stored procedure mượn sách
                SqlCommand cmd = new SqlCommand("SP_MuonSach_TuDong", conn.conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idDocGia", idDocGia);
                cmd.Parameters.AddWithValue("@idTuaSach", idTuaSach);
                cmd.Parameters.AddWithValue("@NgayMuon", ngayMuon);       
                cmd.ExecuteNonQuery();

                conn.dongKetnoi();

                MessageBox.Show("Thêm phiếu mượn thành công!");

                // Reload UI để cập nhật số lượng sách còn
                LoadTuaSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void cbx_MaCuonSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_MaCuonSach.SelectedIndex != -1)
            {
                DataRowView drv = (DataRowView)cbx_MaCuonSach.SelectedItem;
                lbl_TenSach.Text = drv["TenTuaSach"].ToString();
                lbl_TheLoaiSach.Text = drv["TenTheLoai"].ToString();
                lbl_SoLuongCon.Text = drv["SoLuongConLai"].ToString() + " cuốn còn";
            }
            else
            {
                lbl_TenSach.Text = "";
                lbl_TheLoaiSach.Text = "";
                lbl_SoLuongCon.Text = "0 cuốn";
            }
        }
    }
}



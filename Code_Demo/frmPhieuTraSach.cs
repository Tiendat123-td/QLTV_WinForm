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
    public partial class frmPhieuTraSach : Form
    {
        public frmPhieuTraSach()
        {
            InitializeComponent();
        }
        int _tienPhatMoiNgay = 0;
        private void frmPhieuTraSach_Load(object sender, EventArgs e)
        {
            LoadThamSo();
            LoadPhieuMuon();
        }
        void LoadThamSo()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            SqlCommand cmd = new SqlCommand(@"
                        SELECT TienPhatMoiNgay 
                        FROM THAMSO 
                        WHERE TrangThai = 1
                    ", conn.conn);

            _tienPhatMoiNgay = (int)cmd.ExecuteScalar();

            conn.dongKetnoi();
        }
        void LoadPhieuMuon()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = @"
                    SELECT 
                        PM.SoPhieuMuonTra,
                        TS.TenTuaSach,
                        PM.NgayMuon,
                        PM.NgayTra,
                        PM.HanTra,
                        DG.TenDocGia,
                        DG.MaDocGia,
                        DG.id,
                        DG.TongNoHienTai,
                        CS.MaCuonSach
                    FROM PHIEUMUONTRA PM
                    JOIN DOCGIA DG ON PM.idDocGia = DG.id
                    JOIN CUONSACH CS ON PM.idCuonSach = CS.id
                    JOIN SACH S ON CS.idSach = S.id
                    JOIN TUASACH TS ON S.idTuaSach = TS.id
                    WHERE PM.NgayTra IS NULL";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbx_SoPhieuMuon.DataSource = dt;
            cbx_SoPhieuMuon.DisplayMember = "SoPhieuMuonTra";
            cbx_SoPhieuMuon.ValueMember = "SoPhieuMuonTra";

            conn.dongKetnoi();
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbx_SoPhieuMuon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_SoPhieuMuon.SelectedIndex == -1) return;

            DataRowView drv = (DataRowView)cbx_SoPhieuMuon.SelectedItem;

            lbl_TenDG.Text = drv["TenDocGia"].ToString();
            lbl_MaDocGia.Text = drv["MaDocGia"].ToString();
            lbl_MaCuonSach.Text = drv["MaCuonSach"].ToString();
            lbl_TenSach.Text = drv["TenTuaSach"].ToString();

            DateTime ngayMuon = Convert.ToDateTime(drv["NgayMuon"]);
            DateTime hanTra = Convert.ToDateTime(drv["HanTra"]);

            lbl_NgayMuon.Text = ngayMuon.ToString("dd/MM/yyyy");
            lbl_HanTra.Text = hanTra.ToString("dd/MM/yyyy");

            // Ngày trả = today
            DateTime ngayTra = DateTime.Now;
            lbl_NgayTra.Text = ngayTra.ToString("dd/MM/yyyy");

            // Số ngày trễ
            int soNgayTre = (ngayTra - hanTra).Days > 0 ? (ngayTra - hanTra).Days : 0;
            lbl_SoNgayTre.Text = soNgayTre.ToString();

            lbl_DonGia.Text = _tienPhatMoiNgay.ToString("N0") + " VNĐ";

            int tienPhat = soNgayTre * _tienPhatMoiNgay;
            lbl_SoTienPhat.Text = tienPhat.ToString("N0") + " VNĐ";

            int noCu = Convert.ToInt32(drv["TongNoHienTai"]);
            lbl_TongNo.Text = (noCu + tienPhat).ToString("N0") + " VNĐ";
        }

        private void btn_Tra_Click(object sender, EventArgs e)
        {
            if (cbx_SoPhieuMuon.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn phiếu mượn trước khi trả!");
                return;
            }

            DataRowView drv = (DataRowView)cbx_SoPhieuMuon.SelectedItem;
            int soPhieu = Convert.ToInt32(drv["SoPhieuMuonTra"]);

            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            try
            {
                SqlCommand cmd = new SqlCommand(@"
                        UPDATE PHIEUMUONTRA
                        SET NgayTra = GETDATE()
                        WHERE SoPhieuMuonTra = @SoPhieu
                    ", conn.conn);

                cmd.Parameters.AddWithValue("@SoPhieu", soPhieu);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Trả sách thành công!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.dongKetnoi();
            }
        }
    }
}

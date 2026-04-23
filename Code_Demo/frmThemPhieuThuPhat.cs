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
    public partial class frmThemPhieuThuPhat : Form
    {
        public frmThemPhieuThuPhat()
        {
            InitializeComponent();
        }

        private void frmThemPhieuPhat_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadDocGia();
            date_NgayLap.Value = DateTime.Now;
        }
        void LoadDocGia()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = "SELECT id, MaDocGia+'-'+TenDocGia AS hienthi, TongNoHienTai FROM DOCGIA";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbx_DG.DataSource = dt;
            cbx_DG.DisplayMember = "hienthi";
            cbx_DG.ValueMember = "id";

            conn.dongKetnoi();
        }
        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbx_DG_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cbx_DG.SelectedItem is DataRowView drv)) return;

            int no = Convert.ToInt32(drv["TongNoHienTai"]);
            lbl_NoHienTai.Text = no.ToString();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (cbx_DG.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn độc giả!");
                return;
            }

            if (!int.TryParse(txt_SoTienThu.Text, out int soTienThu) || soTienThu <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }

            int idDocGia = (int)cbx_DG.SelectedValue;
            DateTime ngayLap = date_NgayLap.Value;

            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            try
            {
                // ===== 1. Lấy nợ hiện tại =====
                SqlCommand cmdNo = new SqlCommand(
                    "SELECT TongNoHienTai FROM DOCGIA WHERE id = @id",
                    conn.conn
                );
                cmdNo.Parameters.AddWithValue("@id", idDocGia);

                int noCu = (int)cmdNo.ExecuteScalar();

                if (soTienThu > noCu)
                {
                    MessageBox.Show("Không được thu vượt quá số nợ!");
                    return;
                }
                // ===== 2. Tính nợ mới =====
                int noMoi = noCu - soTienThu;
                if (noMoi < 0) noMoi = 0;
                if (MessageBox.Show("Xác nhận thu tiền?", "Confirm",
    MessageBoxButtons.YesNo) == DialogResult.No) return;
                // ===== 3. Insert phiếu thu =====
                SqlCommand cmdInsert = new SqlCommand(
                    @"INSERT INTO PHIEUTHU(idDocGia, SoTienThu, NgayLap)
              VALUES(@idDocGia, @soTien, @ngayLap)",
                    conn.conn
                );

                cmdInsert.Parameters.AddWithValue("@idDocGia", idDocGia);
                cmdInsert.Parameters.AddWithValue("@soTien", soTienThu);
                cmdInsert.Parameters.AddWithValue("@ngayLap", ngayLap);

                cmdInsert.ExecuteNonQuery();

                // ===== 4. Update công nợ =====
                SqlCommand cmdUpdate = new SqlCommand(
                    @"UPDATE DOCGIA 
                  SET TongNoHienTai = @noMoi
                  WHERE id = @idDocGia",
                    conn.conn
            );

                cmdUpdate.Parameters.AddWithValue("@noMoi", noMoi);
                cmdUpdate.Parameters.AddWithValue("@idDocGia", idDocGia);

                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Thu tiền thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            conn.dongKetnoi();
        }
    }
}

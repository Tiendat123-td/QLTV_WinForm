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
    public partial class frmNhapSachDaCo : Form
    {
        public frmNhapSachDaCo()
        {
            InitializeComponent();
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadComboSachDaCo()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi()) return;

                string query = @"SELECT S.id, TS.TenTuaSach + ' - ' + S.MaSach AS TenSach
                         FROM SACH S
                         INNER JOIN TUASACH TS ON S.idTuaSach = TS.id
                         ORDER BY TS.TenTuaSach";

                SqlDataReader rdr = ketnoi.truyvan(query);
                DataTable dt = new DataTable();
                dt.Load(rdr);
                rdr.Close();
                cbx_SachNhap.DataSource = dt;
                cbx_SachNhap.DisplayMember = "TenSach";
                cbx_SachNhap.ValueMember = "id";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách sách: " + ex.Message);
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (cbx_SachNhap.SelectedValue == null) return;

            int idSach = Convert.ToInt32(cbx_SachNhap.SelectedValue);
            string maSach = "";
            string tenSach = cbx_SachNhap.Text;

            int soLuong = 0;
            if (!int.TryParse(txt_SoLuong.Text.Trim(), out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ.");
                return;
            }

            decimal donGia = 0;
            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    string query = "SELECT MaSach, DonGia FROM SACH WHERE id = @idSach";
                    SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                    cmd.Parameters.AddWithValue("@idSach", idSach);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        maSach = reader["MaSach"].ToString();
                        donGia = Convert.ToDecimal(reader["DonGia"]);
                    }
                    reader.Close();
                    ketnoi.dongKetnoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin sách: " + ex.Message);
                return;
            }
            bool daTonTai = false;

            foreach (DataGridViewRow row in dgv_SachNhap.Rows)
            {
                if (row.Cells["Cot_ID"].Value != null &&
                    int.TryParse(row.Cells["Cot_ID"].Value.ToString(), out int existingId) &&
                    existingId == idSach)
                {
                    int soLuongHienTai = Convert.ToInt32(row.Cells["Cot_SoLuongNhap"].Value);
                    row.Cells["Cot_SoLuongNhap"].Value = soLuongHienTai + soLuong;
                    row.Cells["Cot_ThanhTien"].Value = Convert.ToDecimal(row.Cells["Cot_DonGia"].Value) * Convert.ToInt32(row.Cells["Cot_SoLuongNhap"].Value);
                    daTonTai = true;
                    break;
                }
            }

            if (daTonTai)
            {
                UpdateTongTien();
                MessageBox.Show("Sách đã tồn tại, số lượng được cộng thêm.");
                return;
            }
            dgv_SachNhap.Rows.Add(idSach, maSach, tenSach, donGia, soLuong, donGia * soLuong);
            UpdateTongTien();
        }

        private void UpdateTongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgv_SachNhap.Rows)
            {
                tongTien += Convert.ToDecimal(row.Cells["Cot_ThanhTien"].Value);
            }

            lbl_TongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + " VND";
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            Connection ketnoi = new Connection();
            if (!ketnoi.moKetnoi()) return;

            try
            {
                if (dgv_SachNhap.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có sách để lưu!");
                    return;
                }

                foreach (DataGridViewRow row in dgv_SachNhap.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells["Cot_ID"].Value == null ||
                        row.Cells["Cot_SoLuongNhap"].Value == null ||
                        row.Cells["Cot_DonGia"].Value == null)
                    {
                        MessageBox.Show("Dữ liệu không hợp lệ!");
                        return;
                    }

                    int idSach = Convert.ToInt32(row.Cells["Cot_ID"].Value);
                    int soLuong = Convert.ToInt32(row.Cells["Cot_SoLuongNhap"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["Cot_DonGia"].Value);

                    if (soLuong <= 0 || donGia <= 0)
                    {
                        MessageBox.Show("Số lượng và đơn giá phải > 0");
                        return;
                    }

                    //Update sách
                    string updateSach = @"
                UPDATE SACH 
                SET SoLuong = SoLuong + @SoLuong, 
                    SoLuongConLai = SoLuongConLai + @SoLuong 
                WHERE id = @idSach";

                    SqlCommand cmdUpdate = new SqlCommand(updateSach, ketnoi.conn);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@idSach", idSach);

                    int kq = cmdUpdate.ExecuteNonQuery();
                    if (kq == 0)
                    {
                        MessageBox.Show("Cập nhật sách thất bại!");
                        return;
                    }

                    // Lưu lịch sử (QUAN TRỌNG)
                    string insertLS = @"
                INSERT INTO LICHSUNHAPSACH(idSach, SoLuong, DonGia, NgayNhap)
                VALUES(@idSach, @SoLuong, @DonGia, GETDATE())";

                    SqlCommand cmdLS = new SqlCommand(insertLS, ketnoi.conn);
                    cmdLS.Parameters.AddWithValue("@idSach", idSach);
                    cmdLS.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdLS.Parameters.AddWithValue("@DonGia", donGia);
                    cmdLS.ExecuteNonQuery();
                }

                //Thông báo 1 lần
                MessageBox.Show("Nhập sách thành công!");

                // reset UI
                dgv_SachNhap.Rows.Clear();
                txt_SoLuong.Clear();
                cbx_SachNhap.SelectedIndex = 0;
                UpdateTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }

        private void frmNhapSachDaCo_Load(object sender, EventArgs e)
        {
            LoadComboSachDaCo();
        }

        private void dgv_SachNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (dgv_SachNhap.CurrentRow != null && !dgv_SachNhap.CurrentRow.IsNewRow)
                {
                    DialogResult result = MessageBox.Show(
                        "Bạn có chắc muốn xoá sách này?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes)
                    {
                        dgv_SachNhap.Rows.RemoveAt(dgv_SachNhap.CurrentRow.Index);
                        UpdateTongTien(); // cập nhật lại tổng tiền
                    }
                }
            }
        }
    }
}

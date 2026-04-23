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
    public partial class frmNhapSachMoi : Form
    {
        public frmNhapSachMoi()
        {
            InitializeComponent();
        }
        bool isFormLoading = true;
        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNhapSachMoi_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadComboTuaSach();
            if (cbx_TuaSach.Items.Count > 0)
                cbx_TuaSach.SelectedIndex = 0;

            isFormLoading = false;
        }
        private void LoadComboTuaSach()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi()) return;

                string query = @"SELECT id, TenTuaSach 
                         FROM TUASACH 
                         ORDER BY TenTuaSach";

                SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbx_TuaSach.DataSource = null;
                cbx_TuaSach.DataSource = dt;
                cbx_TuaSach.DisplayMember = "TenTuaSach";
                cbx_TuaSach.ValueMember = "id";

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load tựa sách: " + ex.Message);
            }
        }

        private void cbx_TuaSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoading) return;
            if (cbx_TuaSach.SelectedValue == null) return;
            
            if (!int.TryParse(cbx_TuaSach.SelectedValue.ToString(), out int idSach))
            {
                MessageBox.Show("Chọn tựa sách hợp lệ!");
                return;
            }

            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi()) return;

                string query = @"SELECT TOP 1 NamXB, NhaXB, DonGia 
                                 FROM SACH 
                                 WHERE idTuaSach = @idTuaSach 
                                 ORDER BY id ASC";
                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@idTuaSach", idSach);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txt_NamXB.Text = reader["NamXB"].ToString();
                    txt_NhaXB.Text = reader["NhaXB"].ToString();
                    txt_DonGia.Text = reader["DonGia"].ToString();
                }
                reader.Close();
                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin sách: " + ex.Message);
            }
        }
        private void TinhThanhTien()
        {
            if (decimal.TryParse(txt_DonGia.Text, out decimal donGia) &&
               int.TryParse(txt_SoLuong.Text, out int soLuong))
            {
                decimal thanhTien = donGia * soLuong;
                lbl_ThanhTien.Text = thanhTien.ToString("N0") + " VND";
            }
            else
            {
                lbl_ThanhTien.Text = "0 VND";
            }
        }


        private void txt_DonGia_TextChanged(object sender, EventArgs e) => TinhThanhTien();

        private void txt_SoLuong_TextChanged(object sender, EventArgs e) => TinhThanhTien();

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            // ❗ 1. Kiểm tra chọn tựa sách
            if (cbx_TuaSach.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tựa sách!");
                return;
            }

            int idTuaSach;
            if (!int.TryParse(cbx_TuaSach.SelectedValue.ToString(), out idTuaSach))
            {
                MessageBox.Show("Tựa sách không hợp lệ!");
                return;
            }

            // ❗ 2. Validate số lượng
            if (string.IsNullOrWhiteSpace(txt_SoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng!");
                txt_SoLuong.Focus();
                return;
            }

            if (!int.TryParse(txt_SoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên > 0!");
                txt_SoLuong.Focus();
                return;
            }

            // ❗ 3. Validate đơn giá
            if (string.IsNullOrWhiteSpace(txt_DonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập đơn giá!");
                txt_DonGia.Focus();
                return;
            }

            if (!decimal.TryParse(txt_DonGia.Text.Trim(), out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải > 0!");
                txt_DonGia.Focus();
                return;
            }

            decimal thanhTien = soLuong * donGia;

            Connection ketnoi = new Connection();
            if (!ketnoi.moKetnoi()) return;

            try
            {
                //Lấy 1 sách thuộc tựa sách
                string getSach = "SELECT TOP 1 id FROM SACH WHERE idTuaSach = @idTuaSach";
                SqlCommand cmdGet = new SqlCommand(getSach, ketnoi.conn);
                cmdGet.Parameters.AddWithValue("@idTuaSach", idTuaSach);

                object result = cmdGet.ExecuteScalar();
                if (result == null)
                {
                    MessageBox.Show("Không tìm thấy sách!");
                    return;
                }

                int idSach = Convert.ToInt32(result);

                //Cập nhật sách
                string updateSach = @"UPDATE SACH 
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
                else
                {
                    MessageBox.Show("Nhập sách thành công!");
                }

                // 2. Thành công rồi mới lưu lịch sử
                string insertLS = @"INSERT INTO LICHSUNHAPSACH(idSach, SoLuong, NgayNhap, DonGia) 
                   VALUES(@idSach, @SoLuong, GETDATE(), @DonGia)";
                SqlCommand cmdLS = new SqlCommand(insertLS, ketnoi.conn);
                cmdLS.Parameters.AddWithValue("@idSach", idSach);
                cmdLS.Parameters.AddWithValue("@SoLuong", soLuong);
                cmdLS.Parameters.AddWithValue("@DonGia", donGia);
                cmdLS.ExecuteNonQuery();

                this.Close(); 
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

        private void txt_DonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}

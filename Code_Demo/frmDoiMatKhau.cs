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
    public partial class frmDoiMatKhau : Form
    {
        int idNguoiDung;

        // Cập nhật Constructor để nhận thông tin người dùng
        public frmDoiMatKhau(int id)
        {
            InitializeComponent();
            this.idNguoiDung = id;
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
        int _doDaiMatKhauToiThieu = 6;
        void LoadThamSo()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

                        SqlCommand cmd = new SqlCommand(@"
                    SELECT DoDaiMatKhauToiThieu
                    FROM THAMSO
                    WHERE TrangThai = 1
                ", conn.conn);

            var result = cmd.ExecuteScalar();
            if (result != null)
                _doDaiMatKhauToiThieu = Convert.ToInt32(result);

            conn.dongKetnoi();
        }
        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MatKhauCu.Text) ||
        string.IsNullOrWhiteSpace(txt_MatKhauMoi.Text) ||
        string.IsNullOrWhiteSpace(txt_NLMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (txt_MatKhauMoi.Text != txt_NLMatKhau.Text)
            {
                MessageBox.Show("Nhập lại mật khẩu không đúng!");
                return;
            }

            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            try
            {
                // ===== 1. Kiểm tra mật khẩu cũ trong DB =====
                SqlCommand cmdCheck = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM NGUOIDUNG
                        WHERE id = @id AND MatKhau = @mkCu
                    ", conn.conn);

                cmdCheck.Parameters.AddWithValue("@id", idNguoiDung);
                cmdCheck.Parameters.AddWithValue("@mkCu", txt_MatKhauCu.Text);

                int kq = (int)cmdCheck.ExecuteScalar();

                if (kq == 0)
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng!");
                    return;
                }

                // ===== 2. Không cho trùng mật khẩu cũ =====
                if (txt_MatKhauMoi.Text == txt_MatKhauCu.Text)
                {
                    MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!");
                    return;
                }

                // ===== 3. Update mật khẩu =====
                SqlCommand cmdUpdate = new SqlCommand(@"
                            UPDATE NGUOIDUNG
                            SET MatKhau = @mkMoi
                            WHERE id = @id
                        ", conn.conn);

                cmdUpdate.Parameters.AddWithValue("@mkMoi", txt_MatKhauMoi.Text);
                cmdUpdate.Parameters.AddWithValue("@id", idNguoiDung);

                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Đổi mật khẩu thành công!");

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
        private void txt_MatKhauCu_Enter(object sender, EventArgs e)
        {
            if (txt_MatKhauCu.Text == "Mật khẩu hiện tại")
            {
                txt_MatKhauCu.Text = "";
                txt_MatKhauCu.ForeColor = Color.Black;
                txt_MatKhauCu.UseSystemPasswordChar = true; 
            }
        }

        private void txt_MatKhauCu_Leave(object sender, EventArgs e)
        {
            if (txt_MatKhauCu.Text == "")
            {
                txt_MatKhauCu.Text = "Mật khẩu hiện tại";
                txt_MatKhauCu.ForeColor = Color.Lavender;
                txt_MatKhauCu.UseSystemPasswordChar = false;
            }
        }
        private void txt_MatKhauMoi_Enter(object sender, EventArgs e)
        {
            if (txt_MatKhauMoi.Text == "Mật khẩu mới")
            {
                txt_MatKhauMoi.Text = "";
                txt_MatKhauMoi.ForeColor = Color.Black;
                txt_MatKhauMoi.UseSystemPasswordChar = true;
            }
        }

        private void txt_MatKhauMoi_Leave(object sender, EventArgs e)
        {
            if (txt_MatKhauMoi.Text == "")
            {
                txt_MatKhauMoi.Text = "Mật khẩu mới";
                txt_MatKhauMoi.ForeColor = Color.Lavender;
                txt_MatKhauMoi.UseSystemPasswordChar = false;
            }
        }

        private void txt_NLMatKhau_Enter(object sender, EventArgs e)
        {
            if (txt_NLMatKhau.Text == "Nhập lại mật khẩu")
            {
                txt_NLMatKhau.Text = "";
                txt_NLMatKhau.ForeColor = Color.Black;
                txt_NLMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void txt_NLMatKhau_Leave(object sender, EventArgs e)
        {
            if (txt_NLMatKhau.Text == "")
            {
                txt_NLMatKhau.Text = "Nhập lại mật khẩu";
                txt_NLMatKhau.ForeColor = Color.Lavender;
                txt_NLMatKhau.UseSystemPasswordChar = false;
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
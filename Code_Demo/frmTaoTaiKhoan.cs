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
    public partial class frmTaoTaiKhoan : Form
    {
        public frmTaoTaiKhoan()
        {
            InitializeComponent();
        }
        void LoadNhomNguoiDung()
        {
            Connection conn = new Connection();

            if (!conn.moKetnoi()) return;

            string query = @"
            SELECT id, TenNhomNguoiDung
            FROM NHOMNGUOIDUNG
            WHERE TenNhomNguoiDung IN (N'Quản Lý', N'Thủ Thư')
                ";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbx_NhomND.DataSource = dt;
            cbx_NhomND.DisplayMember = "TenNhomNguoiDung";
            cbx_NhomND.ValueMember = "id";

            conn.dongKetnoi();
        }
        bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txt_HoTen.Text))
            {
                MessageBox.Show("Tên người dùng không được trống!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_TaiKhoan.Text))
            {
                MessageBox.Show("Tài khoản không được trống!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_MatKhau.Text))
            {
                MessageBox.Show("Mật khẩu không được trống!");
                return false;
            }

            return true;
        }
        private void btn_Tao_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            Connection conn = new Connection();

            try
            {
                if (!conn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                //
                string check = "SELECT COUNT(*) FROM NGUOIDUNG WHERE TenDangNhap = @user";
                SqlCommand cmdCheck = new SqlCommand(check, conn.conn);
                cmdCheck.Parameters.AddWithValue("@user", txt_TaiKhoan.Text.Trim());

                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Tài khoản đã tồn tại!");
                    return;
                }

                // 
                string query = @"
                        INSERT INTO NGUOIDUNG
                        (TenNguoiDung, TenDangNhap, MatKhau, idNhomNguoiDung)
                        VALUES
                        (@ten, @user, @pass, @nhom)
                        ";

                SqlCommand cmd = new SqlCommand(query, conn.conn);

                cmd.Parameters.AddWithValue("@ten", txt_HoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@user", txt_TaiKhoan.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", txt_MatKhau.Text);
                cmd.Parameters.AddWithValue("@nhom", cbx_NhomND.SelectedValue);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Tạo tài khoản thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tạo thất bại!");
                }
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

        private void frmTaoTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadNhomNguoiDung();
        }
    }
}

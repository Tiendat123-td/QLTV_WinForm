using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TieuLuan_Demo
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            
        }
        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TaiKhoan.Text) || string.IsNullOrEmpty(txt_MatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            try
            {
                Connection conn = new Connection();
                if (!conn.moKetnoi()) return;

                string sql = @"
                        SELECT id, idNhomNguoiDung
                        FROM NGUOIDUNG
                        WHERE TenDangNhap = @tk AND MatKhau = @mk
                    ";

                SqlCommand cmd = new SqlCommand(sql, conn.conn);
                cmd.Parameters.AddWithValue("@tk", txt_TaiKhoan.Text);
                cmd.Parameters.AddWithValue("@mk", txt_MatKhau.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int id = Convert.ToInt32(reader["id"]);
                    int idNhom = Convert.ToInt32(reader["idNhomNguoiDung"]);

                    MessageBox.Show("Đăng nhập thành công!");

                    reader.Close();
                    conn.dongKetnoi();

                    // ===== PHÂN QUYỀN =====
                    if (idNhom == 1 || idNhom == 2)
                    {
                        frmTrangChu f = new frmTrangChu(id);
                        this.Hide();
                        f.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        frmNguoiDung f = new frmNguoiDung(id);
                        this.Hide();
                        f.ShowDialog();
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại!");
                    reader.Close();
                    conn.dongKetnoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}

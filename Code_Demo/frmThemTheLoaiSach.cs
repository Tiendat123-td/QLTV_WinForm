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
    public partial class frmThemTheLoaiSach : Form
    {
        public frmThemTheLoaiSach()
        {
            InitializeComponent();
        }
        private bool KiemTraTrungLoaiSach(string ten)
        {
            Connection ketnoi = new Connection();

            try
            {
                if (ketnoi.moKetnoi())
                {
                    string sql = @"
                        SELECT COUNT(*) 
                        FROM THELOAI 
                        WHERE LOWER(TenTheLoai) = LOWER(@ten)";

                    SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                    cmd.Parameters.AddWithValue("@ten", ten.Trim());

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra trùng: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }

            return true;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenTL.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại sách!");
                txt_TenTL.Focus();
                return;
            }

            string tenLoai = txt_TenTL.Text.Trim();

            if (KiemTraTrungLoaiSach(tenLoai))
            {
                MessageBox.Show("Loại sách đã tồn tại!");
                txt_TenTL.Focus();
                return;
            }

            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = @"INSERT INTO THELOAI (TenTheLoai) VALUES (@ten)";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@ten", tenLoai);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Thêm loại sách thành công!");
                    txt_TenTL.Clear();
                    txt_TenTL.Focus();

                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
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
    }
}

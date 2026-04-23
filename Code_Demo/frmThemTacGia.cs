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
    public partial class frmThemTacGia : Form
    {
        public frmThemTacGia()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string tenTacGia = txt_ThemTacGia.Text.Trim();

            // 1. Validate
            if (string.IsNullOrEmpty(tenTacGia))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả!");
                return;
            }

            Connection kn = new Connection();

            try
            {
                if (!kn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối được database!");
                    return;
                }

                //Kiểm tra trùng
                string checkQuery = @"
                    SELECT COUNT(*) 
                    FROM TACGIA 
                    WHERE LTRIM(RTRIM(LOWER(TenTacGia))) = LTRIM(RTRIM(LOWER(@TenTacGia)))";

                SqlCommand cmdCheck = new SqlCommand(checkQuery, kn.conn);
                cmdCheck.Parameters.AddWithValue("@TenTacGia", tenTacGia);

                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Tác giả đã tồn tại!");
                    return;
                }

                //Insert
                string insertQuery = "INSERT INTO TACGIA (TenTacGia) VALUES (@TenTacGia)";
                SqlCommand cmdInsert = new SqlCommand(insertQuery, kn.conn);
                cmdInsert.Parameters.AddWithValue("@TenTacGia", tenTacGia);

                int kq = cmdInsert.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Thêm tác giả thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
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
                kn.dongKetnoi(); // luôn đóng
            }
        }
    }
}

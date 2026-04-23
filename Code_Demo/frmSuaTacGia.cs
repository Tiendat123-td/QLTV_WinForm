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
    public partial class frmSuaTacGia : Form
    {
       int idTacGia;
        public frmSuaTacGia(int id)
        {
            InitializeComponent();
            this.idTacGia = id;
        }

        private void frmSuaTacGia_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadThongTinTacGia();
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadThongTinTacGia()
        {
            try
            {
                Connection kn = new Connection();
                if (!kn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = "SELECT MaTacGia, TenTacGia FROM TACGIA WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, kn.conn);
                cmd.Parameters.AddWithValue("@id", idTacGia);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    lbl_MaTG.Text = rd["MaTacGia"].ToString();
                    txt_TenTG.Text = rd["TenTacGia"].ToString();
                }

                rd.Close();
                kn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load: " + ex.Message);
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            string tenMoi = txt_TenTG.Text.Trim();

            if (string.IsNullOrEmpty(tenMoi))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả!");
                return;
            }

            try
            {
                Connection kn = new Connection();
                if (!kn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = @"
                UPDATE TACGIA 
                SET TenTacGia = @ten
                WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, kn.conn);
                cmd.Parameters.AddWithValue("@ten", tenMoi);
                cmd.Parameters.AddWithValue("@id", idTacGia);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không cập nhật được!");
                }

                kn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}

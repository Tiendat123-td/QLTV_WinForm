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
    public partial class frmSuaTheLoai : Form
    {
      
        int idLoaiDG;
        public frmSuaTheLoai(int id)
        {
            InitializeComponent();
            this.idLoaiDG = id;
        }

        private void frmSuaTheLoai_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadLoaiDG();
        }
        private void LoadLoaiDG()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = "SELECT id, TenLoaiDocGia FROM LOAIDOCGIA WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idLoaiDG);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lbl_MaTL.Text = dr["id"].ToString();
                    txt_TenTL.Text = dr["TenLoaiDocGia"].ToString();
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }
        private bool KiemTraTenTrung(string ten)
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi()) return true;

                string sql = @"SELECT COUNT(*) 
                       FROM LOAIDOCGIA 
                       WHERE TenLoaiDocGia = @ten AND id <> @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@id", idLoaiDG);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra trùng: " + ex.Message);
                return true;
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }
        private void btn_Luu_Click(object sender, EventArgs e)
        {
            string tenMoi = txt_TenTL.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMoi))
            {
                MessageBox.Show("Tên loại độc giả không được để trống!");
                txt_TenTL.Focus();
                return;
            }

            // check trùng
            if (KiemTraTenTrung(tenMoi))
            {
                MessageBox.Show("Tên loại độc giả đã tồn tại!");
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

                string query = "UPDATE LOAIDOCGIA SET TenLoaiDocGia = @ten WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@ten", tenMoi);
                cmd.Parameters.AddWithValue("@id", idLoaiDG);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được cập nhật!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


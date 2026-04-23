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
    public partial class frmQLND : Form
    {
        public frmQLND()
        {
            InitializeComponent();
        }
        void LoadTaiKhoan()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            string query = @"
                    SELECT 
                        ND.id,
                        ND.TenDangNhap,
                        NND.TenNhomNguoiDung
                    FROM NGUOIDUNG ND
                    JOIN NHOMNGUOIDUNG NND ON ND.idNhomNguoiDung = NND.id
                ";

            SqlDataAdapter da = new SqlDataAdapter(query, conn.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv_TaiKhoan.DataSource = dt;

            conn.dongKetnoi();
        }

        private void frmQLND_Load(object sender, EventArgs e)
        {
            LoadTaiKhoan();
        }

        private void btn_TaoTaiKhoan_Click(object sender, EventArgs e)
        {
            frmTaoTaiKhoan frm = new frmTaoTaiKhoan();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                LoadTaiKhoan();
            }
        }
        int id = -1;
        private void dgv_TaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_TaiKhoan.Rows[e.RowIndex];

                id = Convert.ToInt32(row.Cells["Cot_ID"].Value);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (id == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            Connection conn = new Connection();

            try
            {
                if (!conn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string check = "SELECT COUNT(*) FROM DOCGIA WHERE idNguoiDung = @id";
                SqlCommand cmdCheck = new SqlCommand(check, conn.conn);
                cmdCheck.Parameters.AddWithValue("@id", id);

                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Tài khoản này đã gắn với độc giả, không thể xóa!");
                    return;
                }

               
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xóa tài khoản này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes) return;

                string query = "DELETE FROM NGUOIDUNG WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@id", id);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadTaiKhoan();
                    id = -1;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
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
    }
}

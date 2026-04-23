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
    public partial class frmSuaThongTinTuaSach : Form
    {
        int idTuaSach;
        public frmSuaThongTinTuaSach(int id)
        {
            InitializeComponent();
            this.idTuaSach = id;
        }

        private void frmSuaThongTinTuaSach_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadAllComboBox();   // load trước
            LoadThongTin();      // rồi load data
            LoadTacGiaCu();
        }
        private void LoadAllComboBox()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                //thể loại
                string sqlTL = "SELECT id, TenTheLoai FROM THELOAI";
                SqlDataAdapter daTL = new SqlDataAdapter(sqlTL, ketnoi.conn);
                DataTable dtTL = new DataTable();
                daTL.Fill(dtTL);

                cbx_TheLoai.DataSource = dtTL;
                cbx_TheLoai.DisplayMember = "TenTheLoai";
                cbx_TheLoai.ValueMember = "id";

                //tác giả
                string sqlTG = "SELECT id, TenTacGia FROM TACGIA";
                SqlDataAdapter daTG = new SqlDataAdapter(sqlTG, ketnoi.conn);
                DataTable dtTG = new DataTable();
                daTG.Fill(dtTG);

                cbx_TacGia.DataSource = dtTG;
                cbx_TacGia.DisplayMember = "TenTacGia";
                cbx_TacGia.ValueMember = "id";
                cbx_TacGia.SelectedIndex = -1;

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load ComboBox: " + ex.Message);
            }
        }


        private void LoadTacGiaCu()
        {
            try
            {
                Connection conn = new Connection();
                if (!conn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = @"
                        SELECT TG.id, TG.TenTacGia 
                        FROM CT_TACGIA CT 
                        JOIN TACGIA TG ON CT.idTacGia = TG.id 
                        WHERE CT.idTuaSach = @idTS";

                SqlCommand cmd = new SqlCommand(sql, conn.conn);
                cmd.Parameters.AddWithValue("@idTS", idTuaSach);

                SqlDataReader dr = cmd.ExecuteReader();

                dgv_SuaDanhSachTG.Rows.Clear();

                while (dr.Read())
                {
                    dgv_SuaDanhSachTG.Rows.Add(
                        dr["id"].ToString(),
                        dr["TenTacGia"].ToString()
                    );
                }

                dr.Close();
                conn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load tác giả: " + ex.Message);
            }
        }

        private void btn_ThemTG_Click(object sender, EventArgs e)
        {
            if (cbx_TacGia.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tác giả!");
                return;
            }

            int idTG = (int)cbx_TacGia.SelectedValue;
            string tenTG = cbx_TacGia.Text;

            foreach (DataGridViewRow row in dgv_SuaDanhSachTG.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Cot_ID"].Value != null &&
                    row.Cells["Cot_ID"].Value.ToString() == idTG.ToString())
                {
                    MessageBox.Show("Tác giả đã tồn tại!");
                    return;
                }
            }

            dgv_SuaDanhSachTG.Rows.Add(idTG, tenTG);
        }
        void LoadThongTin()
        {
            try
            {
                Connection conn = new Connection();
                if (!conn.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = @"
            SELECT TS.MaTuaSach, TS.TenTuaSach, TS.idTheLoai
            FROM TUASACH TS
            WHERE TS.id = @id";

                SqlCommand cmd = new SqlCommand(sql, conn.conn);
                cmd.Parameters.AddWithValue("@id", idTuaSach);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    lbl_MaTuaSach.Text = rd["MaTuaSach"].ToString();
                    txt_TenTuaSach.Text = rd["TenTuaSach"].ToString();

                    if (rd["idTheLoai"] != DBNull.Value)
                        cbx_TheLoai.SelectedValue = Convert.ToInt32(rd["idTheLoai"]);
                }

                rd.Close();
                conn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load tựa sách: " + ex.Message);
            }
        }
        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenTuaSach.Text))
            {
                MessageBox.Show("Tên tựa sách không được để trống!");
                return;
            }

            if (cbx_TheLoai.SelectedValue == null)
            {
                MessageBox.Show("Chọn thể loại!");
                return;
            }

            Connection conn = new Connection();
            if (!conn.moKetnoi())
            {
                MessageBox.Show("Không kết nối DB");
                return;
            }

            try
            {
                int idTheLoai = Convert.ToInt32(cbx_TheLoai.SelectedValue);

                // 1. Update TUASACH
                SqlCommand cmdTS = new SqlCommand(@"
            UPDATE TUASACH 
            SET TenTuaSach = @ten, idTheLoai = @idTL 
            WHERE id = @id", conn.conn);

                cmdTS.Parameters.AddWithValue("@ten", txt_TenTuaSach.Text.Trim());
                cmdTS.Parameters.AddWithValue("@idTL", idTheLoai);
                cmdTS.Parameters.AddWithValue("@id", idTuaSach);

                cmdTS.ExecuteNonQuery();

                // 2. Xóa tác giả cũ
                SqlCommand cmdDel = new SqlCommand(
                    "DELETE FROM CT_TACGIA WHERE idTuaSach = @id",
                    conn.conn);

                cmdDel.Parameters.AddWithValue("@id", idTuaSach);
                cmdDel.ExecuteNonQuery();

                // 3. Insert lại
                foreach (DataGridViewRow row in dgv_SuaDanhSachTG.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["Cot_ID"].Value == null) continue;

                    int idTG = Convert.ToInt32(row.Cells["Cot_ID"].Value);

                    SqlCommand cmdIns = new SqlCommand(
                        "INSERT INTO CT_TACGIA (idTuaSach, idTacGia) VALUES (@idTS, @idTG)",
                        conn.conn);

                    cmdIns.Parameters.AddWithValue("@idTS", idTuaSach);
                    cmdIns.Parameters.AddWithValue("@idTG", idTG);

                    cmdIns.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật thành công!");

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
        private void dgv_SuaDanhSachTG_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgv_SuaDanhSachTG.CurrentRow != null)
            {
                dgv_SuaDanhSachTG.Rows.Remove(dgv_SuaDanhSachTG.CurrentRow);
            }
        }

        private void btn_QuayLai_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

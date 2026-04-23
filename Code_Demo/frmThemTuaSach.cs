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
using static System.Net.Mime.MediaTypeNames;

namespace TieuLuan_Demo
{
    public partial class frmThemTuaSach : Form
    {
        // Khởi tạo đối tượng kết nối dùng chung cho Form


        public frmThemTuaSach()
        {
            InitializeComponent();
        }

        private void frmThemTuaSach_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadDanhMuc();
        }

        private void LoadDanhMuc()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    //Load Thể loại
                    string sqlTL = "SELECT id, TenTheLoai FROM THELOAI";
                    SqlDataReader readerTL = ketnoi.truyvan(sqlTL);
                    DataTable dtTL = new DataTable();
                    dtTL.Load(readerTL);
                    cbx_TheLoai.DataSource = dtTL;
                    cbx_TheLoai.DisplayMember = "TenTheLoai";
                    cbx_TheLoai.ValueMember = "id";
                    cbx_TheLoai.SelectedIndex = -1;

                    //Load Tác giả
                    string sqlTG = "SELECT id, TenTacGia FROM TACGIA";
                    SqlDataReader readerTG = ketnoi.truyvan(sqlTG);
                    DataTable dtTG = new DataTable();
                    dtTG.Load(readerTG);
                    cbx_TacGia.DataSource = dtTG;
                    cbx_TacGia.DisplayMember = "TenTacGia";
                    cbx_TacGia.ValueMember = "id";
                    cbx_TacGia.SelectedIndex = -1;

                    ketnoi.dongKetnoi();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh mục: " + ex.Message); }
        }

        private void btn_ThemTG_Click(object sender, EventArgs e)
        {
            if (cbx_TacGia.SelectedValue == null || cbx_TacGia.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một tác giả từ danh sách!");
                return;
            }

            int idTG = Convert.ToInt32(cbx_TacGia.SelectedValue);
            string tenTG = cbx_TacGia.Text;

            //kiểm tra trùng
            foreach (DataGridViewRow row in dgv_DanhSachTG.Rows)
            {
                if (row.Cells["Cot_ID"].Value != null && (int)row.Cells["Cot_ID"].Value == idTG)
                {
                    MessageBox.Show("Tác giả này đã có trong danh sách lựa chọn!");
                    return;
                }
            }

            //thêm vào Grid 
            dgv_DanhSachTG.Rows.Add(idTG, tenTG);
        }
        private bool KiemTraTrungTuaSach(string ten, int idTheLoai)
        {
            Connection ketnoi = new Connection();

            try
            {
                if (ketnoi.moKetnoi())
                {
                    string sql = @"
                            SELECT COUNT(*) 
                            FROM TUASACH 
                            WHERE LOWER(TenTuaSach) = LOWER(@ten)
                            AND idTheLoai = @idTL ";

                    SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                    cmd.Parameters.AddWithValue("@ten", ten.Trim());
                    cmd.Parameters.AddWithValue("@idTL", idTheLoai);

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

        private void btn_ThemTuaSach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ThemTuaSach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tựa sách!");
                txt_ThemTuaSach.Focus();
                return;
            }

            if (cbx_TheLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại!");
                return;
            }

            int idTL = Convert.ToInt32(cbx_TheLoai.SelectedValue);
            string tenTS = txt_ThemTuaSach.Text.Trim();

            // 🔥 CHECK TRÙNG
            if (KiemTraTrungTuaSach(tenTS, idTL))
            {
                MessageBox.Show("Tựa sách đã tồn tại trong thể loại này!");
                txt_ThemTuaSach.Focus();
                return;
            }

            // 🔥 CHECK CÓ TÁC GIẢ
            bool coTacGia = dgv_DanhSachTG.Rows
                .Cast<DataGridViewRow>()
                .Any(r => !r.IsNewRow && r.Cells["Cot_ID"].Value != null);

            if (!coTacGia)
            {
                MessageBox.Show("Phải có ít nhất 1 tác giả!");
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

                // 1. Thêm TỰA SÁCH
                string sqlTS = @"
                    INSERT INTO TUASACH (TenTuaSach, idTheLoai) 
                    OUTPUT INSERTED.ID 
                    VALUES (@ten, @idTL)";

                SqlCommand cmdTS = new SqlCommand(sqlTS, ketnoi.conn);
                cmdTS.Parameters.AddWithValue("@ten", tenTS);
                cmdTS.Parameters.AddWithValue("@idTL", idTL);

                int idMoi = Convert.ToInt32(cmdTS.ExecuteScalar());

                // 2. Thêm tác giả
                foreach (DataGridViewRow row in dgv_DanhSachTG.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells["Cot_ID"].Value == null)
                        continue;

                    int idTG;
                    if (!int.TryParse(row.Cells["Cot_ID"].Value.ToString(), out idTG))
                        continue;

                    string sqlCT = @"
                INSERT INTO CT_TACGIA (idTuaSach, idTacGia) 
                VALUES (@idTS, @idTG)";

                    SqlCommand cmdCT = new SqlCommand(sqlCT, ketnoi.conn);
                    cmdCT.Parameters.AddWithValue("@idTS", idMoi);
                    cmdCT.Parameters.AddWithValue("@idTG", idTG);

                    cmdCT.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm tựa sách thành công!");

                this.DialogResult = DialogResult.OK;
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

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


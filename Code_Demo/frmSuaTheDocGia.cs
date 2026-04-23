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
    public partial class frmSuaTheDocGia : Form
    {
        int idDocGia;
        public frmSuaTheDocGia(int id)
        {
            InitializeComponent();
            this.idDocGia = id;
        }

        private void LoadComboBoxLoaiDG()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (ketnoi.moKetnoi())
                {
                    string query = "SELECT id, TenLoaiDocGia FROM LOAIDOCGIA";
                    SqlDataReader rdr = ketnoi.truyvan(query);

                    DataTable dt = new DataTable();
                    dt.Load(rdr);
                    rdr.Close();

                    cbx_LoaiDG.DataSource = dt;
                    cbx_LoaiDG.DisplayMember = "TenLoaiDocGia";
                    cbx_LoaiDG.ValueMember = "id";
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
        int _tuoiMin = 0;
        int _tuoiMax = 0;

        void LoadThamSo()
        {
            Connection conn = new Connection();
            if (!conn.moKetnoi()) return;

            SqlCommand cmd = new SqlCommand(@"
                SELECT TuoiToiThieu, TuoiToiDa
                FROM THAMSO
                WHERE TrangThai = 1
            ", conn.conn);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                _tuoiMin = Convert.ToInt32(dr["TuoiToiThieu"]);
                _tuoiMax = Convert.ToInt32(dr["TuoiToiDa"]);
            }

            dr.Close();
            conn.dongKetnoi();
        }
        private void frmSuaTheDocGia_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            // 1. Load danh sách vào cbx trước
            LoadComboBoxLoaiDG();
            LoadThamSo();
            LoadThongTin();
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txt_HoTen.Text))
            {
                MessageBox.Show("Họ tên không được để trống!");
                txt_HoTen.Focus();
                return false;
            }

            if (cbx_LoaiDG.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại độc giả!");
                return false;
            }
            DateTime ngaySinh = date_NgaySinh.Value;
            int tuoi = DateTime.Now.Year - ngaySinh.Year;

            if (DateTime.Now < ngaySinh.AddYears(tuoi))
                tuoi--;

            if (tuoi < _tuoiMin || tuoi > _tuoiMax)
            {
                MessageBox.Show($"Tuổi phải từ {_tuoiMin} đến {_tuoiMax}!");
                date_NgaySinh.Focus();
                return false;
            }

            // Email
            if (!string.IsNullOrWhiteSpace(txt_Email.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txt_Email.Text,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không hợp lệ! (ví dụ: abc@gmail.com)");
                txt_Email.Focus();
                return false;
            }

            // SĐT
            if (!string.IsNullOrWhiteSpace(txt_SoDienThoai.Text) &&
               !System.Text.RegularExpressions.Regex.IsMatch(txt_SoDienThoai.Text, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải đúng 10 chữ số và bắt đầu số 0!");
                txt_SoDienThoai.Focus();
                return false;
            }

            return true;
        }
        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = @"
                            UPDATE DOCGIA 
                            SET TenDocGia = @ten, 
                                NgaySinh = @ns, 
                                idLoaiDocGia = @loai,
                                DiaChi = @dc,
                                Email = @email,
                                SoDienThoai = @sdt
                            WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);

                cmd.Parameters.AddWithValue("@ten", txt_HoTen.Text.Trim());
                cmd.Parameters.Add("@ns", SqlDbType.DateTime).Value = date_NgaySinh.Value;
                cmd.Parameters.AddWithValue("@loai", Convert.ToInt32(cbx_LoaiDG.SelectedValue));
                cmd.Parameters.AddWithValue("@dc", txt_DiaChi.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txt_Email.Text.Trim());
                cmd.Parameters.AddWithValue("@sdt", txt_SoDienThoai.Text.Trim());
                cmd.Parameters.AddWithValue("@id", idDocGia);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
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
        private void LoadThongTin()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = "SELECT * FROM DOCGIA WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idDocGia);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lbl_MaDG.Text = dr["MaDocGia"].ToString();
                    txt_HoTen.Text = dr["TenDocGia"].ToString();

                    if (dr["NgaySinh"] != DBNull.Value)
                        date_NgaySinh.Value = Convert.ToDateTime(dr["NgaySinh"]);

                    txt_DiaChi.Text = dr["DiaChi"]?.ToString();
                    txt_Email.Text = dr["Email"]?.ToString();
                    txt_SoDienThoai.Text = dr["SoDienThoai"]?.ToString();

                    if (dr["idLoaiDocGia"] != DBNull.Value)
                        cbx_LoaiDG.SelectedValue = Convert.ToInt32(dr["idLoaiDocGia"]);
                }

                dr.Close();
                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }
        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
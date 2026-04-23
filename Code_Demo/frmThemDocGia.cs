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
    public partial class frmThemDocGia : Form
    {
        public frmThemDocGia()
        {
            InitializeComponent();
        }

        private void frmThemDocGia_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            LoadComboBoxLoaiDG();
            date_NgayLapThe.Value = DateTime.Now;
            dateTine_NgaySinh.Value = new DateTime(2004, 6, 24);

            date_NgayLapThe.Value = DateTime.Now;
            TinhNgayHetHan();
        }

        private int LayIdNhomDocGia()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                    throw new Exception("Không kết nối DB");

                string sql = "SELECT id FROM NHOMNGUOIDUNG WHERE TenNhomNguoiDung = N'Độc giả'";
                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);

                object result = cmd.ExecuteScalar();

                if (result != null)
                    return Convert.ToInt32(result);
                else
                    throw new Exception("Không tìm thấy nhóm Độc giả!");
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }
        private bool KiemTraTaiKhoanTonTai(string username)
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi()) return true;

                string sql = "SELECT COUNT(*) FROM NGUOIDUNG WHERE TenDangNhap = @user";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@user", username);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra tài khoản: " + ex.Message);
                return true;
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txt_HoTen.Text))
            {
                MessageBox.Show("Họ tên không được để trống!");
                txt_HoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_TaiKhoan.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!");
                txt_TaiKhoan.Focus();
                return false;
            }

            if (!txt_TaiKhoan.Text.StartsWith("DG"))
            {
                MessageBox.Show("Tài khoản phải bắt đầu bằng DG!");
                txt_TaiKhoan.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_MatKhau.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống!");
                txt_MatKhau.Focus();
                return false;
            }

            if (cbx_LoaiDG.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại độc giả!");
                return false;
            }

            // tuổi >= 18
            DateTime ns = dateTine_NgaySinh.Value;
            int tuoi = DateTime.Now.Year - ns.Year;
            if (DateTime.Now < ns.AddYears(tuoi)) tuoi--;

            if (tuoi < 18)
            {
                MessageBox.Show("Độc giả phải từ 18 tuổi!");
                return false;
            }

            // email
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
        private void LoadComboBoxLoaiDG()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = "SELECT id, TenLoaiDocGia FROM LOAIDOCGIA";

                SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbx_LoaiDG.DataSource = dt;
                cbx_LoaiDG.DisplayMember = "TenLoaiDocGia";
                cbx_LoaiDG.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load loại DG: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }

        private DateTime LayNgayHetHan()
        {
            return date_NgayLapThe.Value.AddMonths(6);
        }

        private void TinhNgayHetHan()
        {
            lbl_NgayHetHan.Text = LayNgayHetHan().ToString("dd/MM/yyyy");
        }
        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            // check trùng tài khoản
            if (KiemTraTaiKhoanTonTai(txt_TaiKhoan.Text.Trim()))
            {
                MessageBox.Show("Tài khoản đã tồn tại!");
                txt_TaiKhoan.Focus();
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

                int idNhom = LayIdNhomDocGia();

                // 1. NGUOIDUNG
                string sqlND = @"
                    INSERT INTO NGUOIDUNG
                    (TenNguoiDung, NgaySinh, TenDangNhap, MatKhau, idNhomNguoiDung)
                    VALUES (@ten, @ns, @user, @pass, @nhom);
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmdND = new SqlCommand(sqlND, ketnoi.conn);

                cmdND.Parameters.AddWithValue("@ten", txt_HoTen.Text.Trim());
                cmdND.Parameters.Add("@ns", SqlDbType.DateTime).Value = dateTine_NgaySinh.Value;
                cmdND.Parameters.AddWithValue("@user", txt_TaiKhoan.Text.Trim());
                cmdND.Parameters.AddWithValue("@pass", txt_MatKhau.Text.Trim());
                cmdND.Parameters.AddWithValue("@nhom", idNhom);

                int idNguoiDung = Convert.ToInt32(cmdND.ExecuteScalar());

                // 2. DOCGIA
                string sqlDG = @"
                    INSERT INTO DOCGIA
                    (TenDocGia, NgaySinh, NgayLapThe, NgayHetHan, idLoaiDocGia, idNguoiDung, Email, SoDienThoai)
                    VALUES (@ten, @ns, @lap, @het, @loai, @idND, @email, @sdt)";

                SqlCommand cmdDG = new SqlCommand(sqlDG, ketnoi.conn);

                cmdDG.Parameters.AddWithValue("@ten", txt_HoTen.Text.Trim());
                cmdDG.Parameters.Add("@ns", SqlDbType.DateTime).Value = dateTine_NgaySinh.Value;
                cmdDG.Parameters.Add("@lap", SqlDbType.DateTime).Value = date_NgayLapThe.Value;
                cmdDG.Parameters.Add("@het", SqlDbType.DateTime).Value = LayNgayHetHan();
                cmdDG.Parameters.AddWithValue("@loai", cbx_LoaiDG.SelectedValue);
                cmdDG.Parameters.AddWithValue("@idND", idNguoiDung);
                cmdDG.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txt_Email.Text) ? DBNull.Value : (object)txt_Email.Text);
                cmdDG.Parameters.AddWithValue("@sdt", string.IsNullOrWhiteSpace(txt_SoDienThoai.Text) ? DBNull.Value : (object)txt_SoDienThoai.Text);

                cmdDG.ExecuteNonQuery();

                MessageBox.Show("Thêm độc giả thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi();
            }
        }

        private void date_NgayLapThe_ValueChanged(object sender, EventArgs e)
        {
            TinhNgayHetHan();
        }
    }
}
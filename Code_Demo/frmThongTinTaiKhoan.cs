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
    public partial class frmThongTinTaiKhoan : Form
    {
        int idNguoiDung;

        public frmThongTinTaiKhoan(int id)
        {
            InitializeComponent();
            this.idNguoiDung = id;
        }

        private void btn_DoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau doiMatKhau = new frmDoiMatKhau(idNguoiDung);
            doiMatKhau.ShowDialog();
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        void LoadThongTin()
        {
            try
            {
                Connection conn = new Connection();
                if (!conn.moKetnoi()) return;

                string query = @"
                    SELECT 
                        ND.MaNguoiDung,
                        ND.TenNguoiDung,
                        ND.NgaySinh,
                        ND.idNhomNguoiDung
                    FROM NGUOIDUNG ND
                    WHERE ND.id = @id
                ";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@id", idNguoiDung);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lbl_HoTen.Text = dr["TenNguoiDung"].ToString();
                    lbl_HoTen2.Text = dr["TenNguoiDung"].ToString();
                    lbl_MaNguoiDung.Text = dr["MaNguoiDung"].ToString();

                    int idNhom = Convert.ToInt32(dr["idNhomNguoiDung"]);

                    // Load chức năng
                    lst_ChucNang_Load(idNhom);

                    // Phân quyền
                    if (idNhom == 1)
                    {
                        lbl_ChucVu.Text = "Admin";
                        lbl_ChucVu2.Text = "Admin";
                    }
                    else if (idNhom == 2)
                    {
                        lbl_ChucVu.Text = "Thủ thư";
                        lbl_ChucVu2.Text = "Thủ thư";
                    }

                    // Ngày sinh
                    if (dr["NgaySinh"] != DBNull.Value)
                        lbl_NgaySinh.Text = Convert.ToDateTime(dr["NgaySinh"]).ToString("dd/MM/yyyy");
                    else
                        lbl_NgaySinh.Text = "Chưa cập nhật";
                }

                dr.Close();
                conn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thông tin: " + ex.Message);
            }
        }
        private void lst_ChucNang_Load(int idNhom)
        {
            lst_ChucNang.View = View.Details;
            lst_ChucNang.Columns.Clear();
            lst_ChucNang.Columns.Add("", 30);
            lst_ChucNang.Columns.Add("", 250);
            lst_ChucNang.Items.Clear();

            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    string sql = @"
                            SELECT CN.TenChucNang, CN.TenManHinh
                            FROM CHUCNANG CN
                            JOIN PHANQUYEN PQ ON CN.id = PQ.idChucNang
                            WHERE PQ.idNhomNguoiDung = @idNhom
                        ";

                    SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                    cmd.Parameters.AddWithValue("@idNhom", idNhom);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ListViewItem item = new ListViewItem(" - ");
                        item.SubItems.Add(reader["TenManHinh"].ToString());
                        lst_ChucNang.Items.Add(item);
                    }

                    reader.Close();
                    ketnoi.dongKetnoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị chức năng: " + ex.Message);
            }
        }

        private void frmThongTinUser_Load(object sender, EventArgs e)
        {
            LoadThongTin();
        }
       
    }
}
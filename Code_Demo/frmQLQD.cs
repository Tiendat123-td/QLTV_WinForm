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
    public partial class frmQLQD : Form
    {
        public frmQLQD()
        {
            InitializeComponent();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            Connection kn = new Connection();

            if (!kn.moKetnoi())
            {
                MessageBox.Show("Lỗi kết nối!");
                return;
            }

            // Validate
            if (npd_ToiThieu.Value > npb_ToiDa.Value)
            {
                MessageBox.Show("Tuổi tối thiểu phải nhỏ hơn tuổi tối đa!");
                return;
            }

            if (!int.TryParse(txt_DonGia.Text, out int tienPhat))
            {
                MessageBox.Show("Tiền phạt không hợp lệ!");
                return;
            }

            string query = @"
                    UPDATE THAMSO
                    SET 
                        TuoiToiThieu = @min,
                        TuoiToiDa = @max,
                        SoNgayGiaHan = @songaygiahan,
                        TienPhatMoiNgay = @tien
                    WHERE TrangThai = 1
                ";

            SqlCommand cmd = new SqlCommand(query, kn.conn);

            cmd.Parameters.AddWithValue("@min", npd_ToiThieu.Value);
            cmd.Parameters.AddWithValue("@max", npb_ToiDa.Value);
            cmd.Parameters.AddWithValue("@songaygiahan", npd_HanThe.Value);
            cmd.Parameters.AddWithValue("@tien", tienPhat);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cập nhật quy định thành công!");

            kn.dongKetnoi();
        }

        private void frmQLQD_Load(object sender, EventArgs e)
        {
            Connection kn = new Connection();

            if (!kn.moKetnoi())
            {
                MessageBox.Show("Lỗi kết nối!");
                return;
            }

            string query = "SELECT TOP 1 * FROM THAMSO WHERE TrangThai = 1";

            SqlCommand cmd = new SqlCommand(query, kn.conn);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                npd_ToiThieu.Value = Convert.ToInt32(reader["TuoiToiThieu"]);
                npb_ToiDa.Value = Convert.ToInt32(reader["TuoiToiDa"]);
                npd_HanThe.Value = Convert.ToInt32(reader["SoNgayGiaHan"]);
                txt_DonGia.Text = reader["TienPhatMoiNgay"].ToString();
            }

            reader.Close();
            kn.dongKetnoi();
        }
    }
}

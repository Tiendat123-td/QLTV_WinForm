using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TieuLuan_Demo
{
    public partial class frmThongTinTuaSach : Form
    {
        int id;
        public frmThongTinTuaSach(int idTuaSach)
        {
            InitializeComponent();
            this.id = idTuaSach;
        }
        void LoadThongTinTuaSach()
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
            SELECT 
                TS.MaTuaSach,
                TS.TenTuaSach,
                TL.TenTheLoai,
                TS.MoTa,
                TS.HinhAnh,
                ISNULL(STRING_AGG(TG.TenTacGia, ', '), N'Chưa có') AS TacGia
            FROM TUASACH TS
            JOIN THELOAI TL ON TS.idTheLoai = TL.id
            LEFT JOIN CT_TACGIA CT ON TS.id = CT.idTuaSach
            LEFT JOIN TACGIA TG ON CT.idTacGia = TG.id
            WHERE TS.id = @id
            GROUP BY TS.MaTuaSach, TS.TenTuaSach, TL.TenTheLoai, TS.MoTa, TS.HinhAnh";

                SqlCommand cmd = new SqlCommand(sql, conn.conn);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    lbl_MaTuSach.Text = rd["MaTuaSach"].ToString();
                    lbl_TuaSach.Text = rd["TenTuaSach"].ToString();
                    lbl_TheLoai.Text = rd["TenTheLoai"].ToString();
                    lbl_DanhSachTG.Text = rd["TacGia"].ToString();
                    lbl_MoTa.Text = rd["MoTa"]?.ToString();

                    // hình ảnh
                    if (rd["HinhAnh"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])rd["HinhAnh"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            pic_HinhAnh.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pic_HinhAnh.Image = null;
                    }
                }

                rd.Close();
                conn.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load: " + ex.Message);
            }
        }


        private void btn_SuaThongTin_Click(object sender, EventArgs e)
        {

            frmSuaThongTinTuaSach frmSua = new frmSuaThongTinTuaSach(id);
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinTuaSach();
            }
        }

        private void frmThongTinTuaSach_Load(object sender, EventArgs e)
        {
            LoadThongTinTuaSach();
        }

        private void btn_ThemMoTa_Click(object sender, EventArgs e)
        {
            frmThemMoTa_TuaSach f = new frmThemMoTa_TuaSach(id);

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinTuaSach();              
            }
        }
        private void btn_Quaylai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

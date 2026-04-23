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
    public partial class frmThemMoTa_TuaSach : Form
    {
        int idTuaSach;

        public frmThemMoTa_TuaSach(int id)
        {
            InitializeComponent();
            this.idTuaSach = id;
        }
        private void btn_ThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn hình ảnh";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pic_HinhAnh.Image = Image.FromFile(ofd.FileName);
                pic_HinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void frmThemMoTa_TuaSach_Load(object sender, EventArgs e)
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string sql = "SELECT MoTa, HinhAnh, TenTuaSach FROM TUASACH WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@id", idTuaSach);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    lbl_TenCuonSach.Text = rd["TenTuaSach"]?.ToString() ?? "";
                    txt_MoTa.Text = rd["MoTa"]?.ToString() ?? "";

                    if (rd["HinhAnh"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])rd["HinhAnh"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            pic_HinhAnh.Image = Image.FromStream(ms);
                            pic_HinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
                        }
                    }
                    else
                    {
                        pic_HinhAnh.Image = null;
                    }
                }

                rd.Close();
                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load mô tả: " + ex.Message);
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không thể kết nối DB");
                    return;
                }

                byte[] hinhAnh = null;

                if (pic_HinhAnh.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pic_HinhAnh.Image.Save(ms, pic_HinhAnh.Image.RawFormat);
                        hinhAnh = ms.ToArray();
                    }
                }

                string sql = @"
                    UPDATE TUASACH 
                    SET MoTa = @mota,
                        HinhAnh = @hinh
                    WHERE id = @id";

                SqlCommand cmd = new SqlCommand(sql, ketnoi.conn);
                cmd.Parameters.AddWithValue("@mota", txt_MoTa.Text);
                cmd.Parameters.AddWithValue("@hinh", (object)hinhAnh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", idTuaSach);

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

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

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
    public partial class frmQLSach : Form
    {
        public frmQLSach()
        {
            InitializeComponent();
        }
        private void LoadDataTuaSach()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối được database");
                    return;
                }

                string query = @"
                            SELECT 
                                TS.id,
                                TS.MaTuaSach,
                                TS.TenTuaSach,
                                TL.TenTheLoai,
                                ISNULL(STRING_AGG(TG.TenTacGia, ', '), N'Chưa có') AS TacGia
                            FROM TUASACH TS
                            INNER JOIN THELOAI TL ON TS.idTheLoai = TL.id
                            LEFT JOIN CT_TACGIA CT ON TS.id = CT.idTuaSach
                            LEFT JOIN TACGIA TG ON CT.idTacGia = TG.id
                            GROUP BY TS.id, TS.MaTuaSach, TS.TenTuaSach, TL.TenTheLoai";

                SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_TuaSach.DataSource = dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }
        private void LoadDataSach(string keyword = "")
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi()) return;

                string query = @"
                    SELECT 
                        S.id,
                        S.MaSach,
                        TS.TenTuaSach,
                        S.NamXB,
                        S.NhaXB,
                        S.SoLuong,
                        S.SoLuongConLai
                    FROM SACH S
                    INNER JOIN TUASACH TS ON S.idTuaSach = TS.id
                    WHERE TS.TenTuaSach LIKE @keyword
                    ORDER BY TS.TenTuaSach";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_Sach.DataSource = dt;

                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sách: " + ex.Message);
            }
        }
        private void LoadComboTheLoai()
        {
            try
            {
                Connection ketnoi = new Connection();
                if (ketnoi.moKetnoi())
                {
                    string query = "SELECT id, TenTheLoai FROM THELOAI";

                    SqlDataReader reader = ketnoi.truyvan(query);
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // thêm dòng "Tất cả"
                    DataRow row = dt.NewRow();
                    row["id"] = 0;
                    row["TenTheLoai"] = "Tất cả";
                    dt.Rows.InsertAt(row, 0);

                    cbx_TheLoai.DataSource = dt;
                    cbx_TheLoai.DisplayMember = "TenTheLoai";
                    cbx_TheLoai.ValueMember = "id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thể loại: " + ex.Message);
            }
        }

        void ResetMenu()
        {
            btn_TuaSach.BackColor = Color.SlateBlue;
            btn_TuaSach.ForeColor = Color.Lavender;

            btn_Sach.BackColor = Color.SlateBlue;
            btn_Sach.ForeColor = Color.Lavender;

            btn_CuonSach.BackColor = Color.SlateBlue;
            btn_CuonSach.ForeColor = Color.Lavender;

            btn_TacGia.BackColor = Color.SlateBlue;
            btn_TacGia.ForeColor = Color.Lavender;

            btn_TheLoai.BackColor = Color.SlateBlue;
            btn_TheLoai.ForeColor = Color.Lavender;

            btn_PhieuNhap.BackColor = Color.SlateBlue;
            btn_PhieuNhap.ForeColor = Color.Lavender;
        }
        private void btn_TuaSach_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_TuaSach.BackColor = Color.Lavender;
            btn_TuaSach.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_TuaSach;
            LoadDataTuaSach();
        }

        private void btn_Sach_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_Sach.BackColor = Color.Lavender;
            btn_Sach.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_Sach;
            LoadDataSach();
        }

        private void btn_NhapSach_Click(object sender, EventArgs e)
        {
            frmNhapSachMoi sachMoi = new frmNhapSachMoi();
            sachMoi.ShowDialog();
        }

        private void btn_NhapSachDaCo_Click(object sender, EventArgs e)
        {
            frmNhapSachDaCo sachDaCo = new frmNhapSachDaCo();
            sachDaCo.ShowDialog();
        }

        private void btn_ThemTuaSach_Click(object sender, EventArgs e)
        {
            frmThemTuaSach themTuaSach = new frmThemTuaSach();
            themTuaSach.ShowDialog();
        }

        private void btn_CuonSach_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_CuonSach.BackColor = Color.Lavender;
            btn_CuonSach.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_CuonSach;
        }

        private void btn_TacGia_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_TacGia.BackColor = Color.Lavender;
            btn_TacGia.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_TacGia;
        }

        private void btn_TheLoai_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_TheLoai.BackColor = Color.Lavender;
            btn_TheLoai.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_TheLoai;
        }

        private void btn_PhieuNhap_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_PhieuNhap.BackColor = Color.Lavender;
            btn_PhieuNhap.ForeColor = Color.SteelBlue;

            tab_Control.SelectedTab = tab_PhieuNhap;
        }

        private void frmQLSach_Load(object sender, EventArgs e)
        {
            LoadDataTuaSach();
            LoadDataSach();
            LoadDataCuonSach();
            LoadComboTinhTrang();
            LoadTacGia();
            LoadTheLoai();
            LoadLichSuNhap();
            LoadComboTheLoai();
        }


        private void TimKiemSach(string tuKhoa, int idTheLoai)
        {
            try
            {
                Connection ketnoi = new Connection();
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối DB");
                    return;
                }

                string query = @"
                            SELECT TS.id, TS.MaTuaSach, TS.TenTuaSach, 
                                   TL.TenTheLoai,
                                   ISNULL(STRING_AGG(TG.TenTacGia, ', '), N'Chưa có tác giả') AS TacGia
                            FROM TUASACH TS
                            INNER JOIN THELOAI TL ON TS.idTheLoai = TL.id
                            LEFT JOIN CT_TACGIA CT ON TS.id = CT.idTuaSach
                            LEFT JOIN TACGIA TG ON CT.idTacGia = TG.id
                            WHERE (@Ten = '' OR TS.TenTuaSach LIKE N'%' + @Ten + '%')
                              AND (@idTL = 0 OR TS.idTheLoai = @idTL)
                            GROUP BY TS.id, TS.MaTuaSach, TS.TenTuaSach, TL.TenTheLoai";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);

                // chuẩn hóa dữ liệu
                string keyword = tuKhoa?.Trim() ?? "";

                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar).Value = keyword;
                cmd.Parameters.Add("@idTL", SqlDbType.Int).Value = idTheLoai;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_TuaSach.DataSource = dt;
                if (dgv_TuaSach.Rows.Count > 0)
                {
                    dgv_TuaSach.ClearSelection();
                    dgv_TuaSach.Rows[0].Selected = true;
                }
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả!");
                }
                ketnoi.dongKetnoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }


        private void cbx_TheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbx_TheLoai.SelectedValue == null) return;

            int idTL;
            if (int.TryParse(cbx_TheLoai.SelectedValue.ToString(), out idTL))
            {
                TimKiemSach(txt_TimKiemTuaSach.Text.Trim(), idTL);
            }
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            LoadDataTuaSach();
        }

        private void dgv_TuaSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                DataGridViewRow row = dgv_TuaSach.Rows[e.RowIndex];

                if (row.Cells["Cot_ID_TuaSach"].Value == null)
                {
                    MessageBox.Show("Không lấy được ID tựa sách");
                    return;
                }

                int idTuaSach;
                if (!int.TryParse(row.Cells["Cot_ID_TuaSach"].Value.ToString(), out idTuaSach))
                {
                    MessageBox.Show("ID không hợp lệ");
                    return;
                }

                frmThongTinTuaSach f = new frmThongTinTuaSach(idTuaSach);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadDataTuaSach();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form: " + ex.Message);
            }

        }

        private void LoadDataCuonSach(int? tinhtrang = null, string keyword = "")
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối được DB");
                    return;
                }

                string query = @"
                    SELECT 
                        CS.id, 
                        CS.MaCuonSach, 
                        S.MaSach, 
                        TS.TenTuaSach,
                        CASE 
                            WHEN CS.TinhTrang = 1 THEN N'Còn sách'
                            ELSE N'Đang được mượn'
                        END AS TinhTrang
                    FROM CUONSACH CS
                    JOIN SACH S ON CS.idSach = S.id
                    JOIN TUASACH TS ON S.idTuaSach = TS.id
                    WHERE TS.TenTuaSach LIKE @keyword
                    ";

                if (tinhtrang != null)
                {
                    if (tinhtrang == 1)
                        query += " AND CS.TinhTrang = 1";
                    else if (tinhtrang == 0)
                        query += " AND CS.TinhTrang = 0";
                }

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_CuonSach.DataSource = dt;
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
        private void LoadComboTinhTrang()
        {
            cbx_TinhTrangCuonSach.Items.Clear();

            cbx_TinhTrangCuonSach.Items.Add("Tất cả");   // 0
            cbx_TinhTrangCuonSach.Items.Add("Còn sách"); // 1
            cbx_TinhTrangCuonSach.Items.Add("Đang mượn"); // 2

            cbx_TinhTrangCuonSach.SelectedIndex = 0;
        }

        private void btn_TinhTrangCuonSach_Click(object sender, EventArgs e)
        {
            if (cbx_TinhTrangCuonSach.SelectedItem == null) return;

            string tinhTrang = cbx_TinhTrangCuonSach.SelectedItem.ToString();
            DataView dv = ((DataTable)dgv_CuonSach.DataSource).DefaultView;
            dv.RowFilter = $"TinhTrang = '{tinhTrang}'";
        }

        private void cbx_TinhTrangCuonSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_TinhTrangCuonSach.SelectedIndex == 0)
            {
                LoadDataCuonSach(null); // tất cả
            }
            else if (cbx_TinhTrangCuonSach.SelectedIndex == 1)
            {
                LoadDataCuonSach(1); // còn sách
            }
            else if (cbx_TinhTrangCuonSach.SelectedIndex == 2)
            {
                LoadDataCuonSach(0); // hết sách
            }
        }
        private void LoadTacGia(string keyword = "")
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi()) return;

                string query = @"
                            SELECT MaTacGia, TenTacGia 
                            FROM TACGIA
                            WHERE TenTacGia LIKE @keyword
                            ORDER BY TenTacGia";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_TacGia.DataSource = dt;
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
        private void btn_LoadSach_Click(object sender, EventArgs e)
        {
            LoadDataSach();
        }

        private void btn_ThemTacGia_Click(object sender, EventArgs e)
        {
            frmThemTacGia f = new frmThemTacGia();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadTacGia();
            }
        }

        private void btn_LoadTG_Click(object sender, EventArgs e)
        {
            LoadTacGia();
        }

        private void dgv_TacGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgv_TacGia.Rows[e.RowIndex];

                int idTG = Convert.ToInt32(row.Cells["Cot_ID"].Value);

                frmSuaTacGia f = new frmSuaTacGia(idTG);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadTacGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void txt_TimKiemTacGia_TextChanged(object sender, EventArgs e)
        {
            LoadTacGia(txt_TimKiemTacGia.Text);
        }
        private void LoadTheLoai()
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối được DB");
                    return;
                }

                string query = @"
                        SELECT 
                            TL.MaTheLoai, 
                            TL.TenTheLoai,
                            COUNT(TS.id) AS SoLuongTuaSach
                        FROM THELOAI TL
                        LEFT JOIN TUASACH TS ON TL.id = TS.idTheLoai
                        GROUP BY TL.MaTheLoai, TL.TenTheLoai
                        ORDER BY TL.TenTheLoai";

                SqlDataAdapter da = new SqlDataAdapter(query, ketnoi.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_TheLoai.DataSource = dt;

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thể loại: " + ex.Message);
            }
            finally
            {
                ketnoi.dongKetnoi(); // luôn đóng
            }
        }

        private void btn_ThemTheLoai_Click(object sender, EventArgs e)
        {
            frmThemTheLoaiSach f = new frmThemTheLoaiSach();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadTheLoai();
            }
        }
        private void LoadLichSuNhap(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            Connection ketnoi = new Connection();

            try
            {
                if (!ketnoi.moKetnoi())
                {
                    MessageBox.Show("Không kết nối được DB");
                    return;
                }

                string query = @"
                            SELECT 
                                LS.id,
                                TS.TenTuaSach,
                                S.MaSach,
                                LS.SoLuong * LS.DonGia AS TongTien,
                                LS.NgayNhap
                            FROM LICHSUNHAPSACH LS
                            JOIN SACH S ON LS.idSach = S.id
                            JOIN TUASACH TS ON S.idTuaSach = TS.id
                            WHERE 1=1";

                if (tuNgay != null)
                    query += " AND LS.NgayNhap >= @TuNgay";

                if (denNgay != null)
                    query += " AND LS.NgayNhap <= @DenNgay";

                query += " ORDER BY LS.NgayNhap DESC";

                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);

                if (tuNgay != null)
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Value.Date);

                if (denNgay != null)
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgv_NhapPhieu.DataSource = dt;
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

        private void btn_LoadCuonSach_Click(object sender, EventArgs e)
        {
            LoadDataTuaSach();
        }

        private void btn_TimKiemSach_Click(object sender, EventArgs e)
        {
            string keyword = txt_TimKiemSach.Text.Trim();
            LoadDataSach(keyword);
        }

        private void txt_TimKiemSach_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiemSach.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadDataSach();
            }
            else
            {
                LoadDataSach(keyword);
            }
        }

        private void txt_TimKiemCuonSach_TextChanged(object sender, EventArgs e)
        {
            LoadDataCuonSach(null, txt_TimKiemCuonSach.Text);
        }

        private void btn_LoadPhieu_Click(object sender, EventArgs e)
        {
            LoadLichSuNhap();
        }

        private void cbx_PhieuNhap_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            if (cbx_PhieuNhap.SelectedIndex == 0) // hôm nay
            {
                LoadLichSuNhap(now, now);
            }
            else if (cbx_PhieuNhap.SelectedIndex == 1) // tháng này
            {
                DateTime firstDay = new DateTime(now.Year, now.Month, 1);
                LoadLichSuNhap(firstDay, now);
            }
            else if (cbx_PhieuNhap.SelectedIndex == 2) // năm nay
            {
                DateTime firstDay = new DateTime(now.Year, 1, 1);
                LoadLichSuNhap(firstDay, now);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_CuonSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn cuốn sách!");
                return;
            }

            string maCuonSach = dgv_CuonSach.CurrentRow.Cells["Cot_MaCuonSach"].Value.ToString();

            Connection ketnoi = new Connection();
            if (ketnoi.moKetnoi())
            {

                // 1. Lấy id và tình trạng
                string query = "SELECT id, TinhTrang FROM CUONSACH WHERE MaCuonSach = @Ma";
                SqlCommand cmd = new SqlCommand(query, ketnoi.conn);
                cmd.Parameters.AddWithValue("@Ma", maCuonSach);

                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Không tìm thấy sách!");
                    reader.Close();
                    ketnoi.dongKetnoi();
                    return;
                }

                int idCuonSach = (int)reader["id"];
                int tinhTrang = (int)reader["TinhTrang"];

                reader.Close();

                // 2. Nếu đang mượn
                if (tinhTrang == 0)
                {
                    MessageBox.Show("Sách đang được mượn, không thể xoá!");
                    ketnoi.dongKetnoi();
                    return;
                }

                // 3. Kiểm tra đã từng mượn chưa (tránh lỗi FK)
                string checkPM = "SELECT COUNT(*) FROM PHIEUMUONTRA WHERE idCuonSach = @id";
                SqlCommand cmdCheck = new SqlCommand(checkPM, ketnoi.conn);
                cmdCheck.Parameters.AddWithValue("@id", idCuonSach);

                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Sách đã có lịch sử mượn, không thể xoá!");
                    ketnoi.dongKetnoi();
                    return;
                }

                // 4. Xác nhận xoá
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xoá cuốn sách này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string delete = "DELETE FROM CUONSACH WHERE id = @id";
                    SqlCommand cmdDelete = new SqlCommand(delete, ketnoi.conn);
                    cmdDelete.Parameters.AddWithValue("@id", idCuonSach);

                    cmdDelete.ExecuteNonQuery();

                    MessageBox.Show("Xoá thành công!");
                    LoadDataCuonSach();
                }

                ketnoi.dongKetnoi();
            }
            else
            {
                MessageBox.Show("Không kết nối được DB");
            }
        }
    }
}
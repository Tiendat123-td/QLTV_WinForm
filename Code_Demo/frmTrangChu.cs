using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TieuLuan_Demo
{
    public partial class frmTrangChu : Form
    {
       int idNguoiDung;
        public frmTrangChu(int id)
        {
            InitializeComponent();
            this.idNguoiDung = id;
        }
        void ResetMenu()
        {
            btn_TaiKhoan.BackColor = Color.SlateBlue;
            btn_TaiKhoan.ForeColor = Color.Lavender;

            btn_QLDG.BackColor = Color.SlateBlue;
            btn_QLDG.ForeColor = Color.Lavender;

            btn_QLS.BackColor = Color.SlateBlue;
            btn_QLS.ForeColor = Color.Lavender;

            btn_QLMT.BackColor = Color.SlateBlue;
            btn_QLMT.ForeColor = Color.Lavender;

            btn_QLPT.BackColor = Color.SlateBlue;
            btn_QLPT.ForeColor = Color.Lavender;

            btn_QLND.BackColor = Color.SlateBlue;
            btn_QLND.ForeColor = Color.Lavender;

            btn_BC.BackColor = Color.SlateBlue;
            btn_BC.ForeColor = Color.Lavender;

            btn_QLQD.BackColor = Color.SlateBlue;
            btn_QLQD.ForeColor = Color.Lavender;

        }
        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            btn_TaiKhoan.PerformClick();
            if(idNguoiDung == 1)
            {
                btn_QLDG.Enabled = false;
                btn_QLMT.Enabled = false;
                btn_QLPT.Enabled = false;
                btn_QLS.Enabled = false;
                btn_QLND.Enabled = true;
                btn_BC.Enabled = false;
                btn_QLQD.Enabled = false;


            }
            else if(idNguoiDung == 2)
            {
                btn_QLND.Enabled = false;
                btn_QLDG.Enabled = true;
                btn_QLMT.Enabled = true;
                btn_QLPT.Enabled = true;
                btn_QLS.Enabled = true;
                btn_BC.Enabled = true;
            }
        }

        private void btn_TaiKhoan_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_TaiKhoan.BackColor = Color.Lavender;
            btn_TaiKhoan.ForeColor = Color.SlateBlue;

            tab_TaiKhoan.Controls.Clear();

            frmThongTinTaiKhoan f = new frmThongTinTaiKhoan(idNguoiDung);
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_TaiKhoan.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_TaiKhoan;
        }

        private void btn_QLDG_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLDG.BackColor = Color.Lavender;
            btn_QLDG.ForeColor = Color.SlateBlue;

            tab_QLDG.Controls.Clear();

            frmQLDG f = new frmQLDG();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLDG.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLDG;
        }

        private void btn_QLS_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLS.BackColor = Color.Lavender;
            btn_QLS.ForeColor = Color.SlateBlue;

            tab_QLS.Controls.Clear();

            frmQLSach f = new frmQLSach();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLS.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLS;
        }

        private void btn_QLMT_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLMT.BackColor = Color.Lavender;
            btn_QLMT.ForeColor = Color.SlateBlue;

            tab_QLMT.Controls.Clear();

            frmQLMT f = new frmQLMT();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLMT.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLMT;
        }

        private void btn_QLPT_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLPT.BackColor = Color.Lavender;
            btn_QLPT.ForeColor = Color.SlateBlue;

            tab_QLPT.Controls.Clear();

            frmQLPT f = new frmQLPT();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLPT.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLPT;
        }

        private void btn_QLND_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLND.BackColor = Color.Lavender;
            btn_QLND.ForeColor = Color.SlateBlue;

            tab_QLND.Controls.Clear();

            frmQLND f = new frmQLND();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLND.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLND;
        }

        private void btn_BC_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_BC.BackColor = Color.Lavender;
            btn_BC.ForeColor = Color.SlateBlue;

            tab_BC.Controls.Clear();

            frmQLBC f = new frmQLBC();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_BC.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_BC;
        }

        private void btn_QLQD_Click(object sender, EventArgs e)
        {
            ResetMenu();

            btn_QLQD.BackColor = Color.Lavender;
            btn_QLQD.ForeColor = Color.SlateBlue;

            tab_QLQD.Controls.Clear();

            frmQLQD f = new frmQLQD();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            tab_QLQD.Controls.Add(f);
            f.Show();

            tab_Control.SelectedTab = tab_QLQD;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace TieuLuan_Demo
{
    internal class Connection
    {
        string connstr = @"Data Source=DESKTOP-GVLIP10\SQLEXPRESS;Initial Catalog=QLThuVien;Integrated Security=True;TrustServerCertificate=True";
        


        public SqlConnection conn { get; set; }
        public SqlCommand cmd { get; set; }
        public SqlDataAdapter adapter { get; set; } 
        public Connection()
        {
            conn = new SqlConnection(connstr);
        }
        public bool moKetnoi()
        {
            try
            {
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool dongKetnoi()
        {
            try
            {
                conn.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public SqlDataReader truyvan(string query)
        {
            cmd = new SqlCommand(query, conn);
            return cmd.ExecuteReader();
        }

        public int thucthi(string query)
        {
            cmd = new SqlCommand(query, conn);
            return cmd.ExecuteNonQuery();
        }
        //Lấy nhanh dữ liệu của DataTable
        public DataTable layDataTable(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi Adapter: " + ex.Message);
            }
            return dt;
        }
    }
}
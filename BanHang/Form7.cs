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

namespace BanHang
{
    public partial class Form6 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=QL_BH;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public Form6()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                daTable = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadData();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }
    }
}

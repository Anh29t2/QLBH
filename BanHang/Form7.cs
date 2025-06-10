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
            LoadThanhPho();
            LoadData(); // Tải dữ liệu khách hàng khi form được tải 

        }
        void LoadThanhPho()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "SELECT MaTP,TenThanhPho FROM ThanhPho";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daTP = new SqlDataAdapter();
                daTP.SelectCommand = cmd;
                DataTable dtTP = new DataTable();
                daTP.Fill(dtTP);
                cmd.Dispose();

                // Gán dữ liệu vào ComboBox
                DataRow row = dtTP.NewRow();
                row["MaTP"] = ""; // Mã thành phố rỗng để hiển thị "Chọn thành phố"
                row["MaTP"] = "--Chọn thành phố--"; // Hiển thị "Chọn thành phố"
                dtTP.Rows.InsertAt(row, 0); // Thêm dòng đầu tiên vào DataTable
                cmbThanhPho.DataSource = dtTP;
                cmbThanhPho.DisplayMember = "MaTP"; // Hiển thị tên thành phố
                cmbThanhPho.ValueMember = "MaTP"; // Lưu mã thành phố

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách thành phố: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nếu người dùng chưa chọn thành phố
                if (cmbThanhPho.SelectedIndex == 0 || cmbThanhPho.SelectedValue == null || cmbThanhPho.SelectedValue.ToString() == "")
                {
                    MessageBox.Show("Vui lòng chọn thành phố!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string query = "INSERT INTO KhachHang (MaKH, TenKH, DiaChi, MaTP, DienThoai) VALUES (@MaKH, @TenKH, @DiaChi, @MaTP, @DienThoai)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@MaTP", cmbThanhPho.SelectedValue); // Lấy mã thành phố từ ComboBox
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn khách hàng để sửa hay không
                if (string.IsNullOrEmpty(txtMaKH.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra nếu người dùng chưa chọn thành phố
                if (cmbThanhPho.SelectedIndex == 0 || cmbThanhPho.SelectedValue == null || cmbThanhPho.SelectedValue.ToString() == "")
                {
                    MessageBox.Show("Vui lòng chọn thành phố!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string query = "UPDATE KhachHang SET TenKH = @TenKH, DiaChi = @DiaChi, MaTP = @MaTP, DienThoai = @DienThoai WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@MaTP", cmbThanhPho.SelectedValue); // Lấy mã thành phố từ ComboBox
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData(); // Cập nhật danh sách khách hàng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvThanhPho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThanhPho.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                cmbThanhPho.SelectedValue = row.Cells["MaTP"].Value; // Chọn thành phố tương ứng trong ComboBox

            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn khách hàng để xóa hay không
                if (string.IsNullOrEmpty(txtMaKH.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi lại người dùng trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData(); // Cập nhật danh sách khách hàng

                // Xóa dữ liệu trên các ô nhập để tránh trường hợp xóa trùng
                txtMaKH.Clear();
                txtTenKH.Clear();
                txtDiaChi.Clear();
                txtDienThoai.Clear();
                cmbThanhPho.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form5 khi mở Form1
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            cmbThanhPho.SelectedIndex = 0; // Đặt lại ComboBox về giá trị mặc định
            LoadData(); // Tải lại dữ liệu từ cơ sở dữ liệu
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                string sql = "SELECT * FROM KhachHang WHERE 1=1";
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(txtTenKH.Text))
                {
                    sql += " AND TenKH LIKE @TenKH";
                    cmd.Parameters.AddWithValue("@TenKH", "%" + txtTenKH.Text + "%");
                }
                if (!string.IsNullOrEmpty(txtDienThoai.Text))
                {
                    sql += " AND DienThoai LIKE @DienThoai";
                    cmd.Parameters.AddWithValue("@DienThoai", "%" + txtDienThoai.Text + "%");
                }
                if (cmbThanhPho.SelectedIndex > 0) // Chỉ tìm kiếm nếu đã chọn thành phố khác mặc định
                {
                    sql += " AND MaTP = @MaTP";
                    cmd.Parameters.AddWithValue("@MaTP", cmbThanhPho.SelectedValue);
                }
                cmd.CommandText = sql;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvThanhPho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}

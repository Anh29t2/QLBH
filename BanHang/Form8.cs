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
    public partial class Form8 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=QL_BH;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public Form8()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                daTable = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form8_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                conn = new SqlConnection(strConnection);
                conn.Open();

                // Tạo câu lệnh SQL để thêm dữ liệu
                string query = "INSERT INTO NhanVien (MaNV, TenNV, NamSinh, GioiTinh , DiaChi, DienThoai) VALUES (@MaNV, @TenNV, @NamSinh,@GioiTinh,@DiaChi, @DienThoai)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text);
                cmd.Parameters.AddWithValue("@NamSinh", dtpNS.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGT.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                // Thực thi lệnh
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Đóng kết nối
                conn.Close();

                // Tải lại dữ liệu
                LoadData();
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
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                dtpNS.Value = Convert.ToDateTime(row.Cells["NamSinh"].Value);
                cboGT.SelectedItem = row.Cells["GioiTinh"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn nhân viên để sửa hay không
                if (string.IsNullOrEmpty(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                // Tạo câu lệnh SQL để cập nhật dữ liệu
                string query = "UPDATE NhanVien SET TenNV = @TenNV, NamSinh = @NamSinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaNV = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text);
                cmd.Parameters.AddWithValue("@NamSinh", dtpNS.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGT.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                // Thực thi lệnh
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Đóng kết nối
                conn.Close();

                // Tải lại dữ liệu để hiển thị thông tin mới
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn nhân viên để xóa hay không
                if (string.IsNullOrEmpty(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi lại người dùng trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string query = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData(); // Cập nhật danh sách nhân viên

                // Xóa dữ liệu trên các ô nhập để tránh trường hợp xóa trùng
                txtMaNV.Clear();
                txtTenNV.Clear();
                dtpNS.Value = DateTime.Now;
                cboGT.SelectedIndex = 0;
                txtDiaChi.Clear();
                txtDienThoai.Clear();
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
            this.Hide(); // Ẩn Form8 khi mở Form1
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            dtpNS.Value = DateTime.Now;
            cboGT.SelectedIndex = 0; // Giả sử có ít nhất 2 mục trong cboGT
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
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
                string sql = "SELECT * FROM NhanVien WHERE 1=1";
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(txtTenNV.Text.Trim()))
                {
                    sql += " AND TenNV LIKE @TenNV";
                    cmd.Parameters.AddWithValue("@TenNV", "%" + txtTenNV.Text.Trim() + "%");
                }
                if (!string.IsNullOrEmpty(txtDiaChi.Text.Trim()))
                {
                    sql += " AND DiaChi LIKE @DiaChi";
                    cmd.Parameters.AddWithValue("@DiaChi", "%" + txtDiaChi.Text.Trim() + "%");
                }
                if (!string.IsNullOrEmpty(txtDienThoai.Text.Trim()))
                {
                    sql += " AND DienThoai LIKE @DienThoai";
                    cmd.Parameters.AddWithValue("@DienThoai", "%" + txtDienThoai.Text.Trim() + "%");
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

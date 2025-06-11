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
using static System.Net.WebRequestMethods;

namespace BanHang
{
    public partial class Form9 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=QL_BH;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public Form9()
        {
            InitializeComponent();
            LoadMaNV(); // Gọi hàm để tải mã nhân viên vào ComboBox
            LoadMaKH(); // Gọi hàm để tải mã khách hàng vào ComboBox

        }

        private void Form9_Load(object sender, EventArgs e)
        {
            LoadHoaDon(); // Gọi hàm để tải dữ liệu hóa đơn khi form được tải
        }
        void LoadMaNV()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "SELECT MaNV FROM NhanVien";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daNV = new SqlDataAdapter(cmd);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);
                cmd.Dispose();

                DataRow row = dtNV.NewRow();
                row["MaNV"] = "---Chọn mã nhân viên---"; // Thêm dòng đầu tiên với giá trị mặc định
                dtNV.Rows.InsertAt(row, 0); // Chèn dòng đầu tiên vào DataTable

                // Gán dữ liệu vào ComboBox
                cmbMaNV.DataSource = dtNV;
                cmbMaNV.DisplayMember = "MaNV";  // Cột hiển thị
                cmbMaNV.ValueMember = "MaNV";    // Giá trị thực tế

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void LoadMaKH()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "SELECT MaKH FROM KhachHang";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daKH = new SqlDataAdapter(cmd);
                DataTable dtKH = new DataTable();
                daKH.Fill(dtKH);
                cmd.Dispose();

                DataRow row = dtKH.NewRow();
                row["MaKH"] = "---Chọn mã khách hàng---"; // Thêm dòng đầu tiên với giá trị mặc định
                dtKH.Rows.InsertAt(row, 0); // Chèn dòng đầu tiên vào DataTable
                // Gán dữ liệu vào ComboBox
                cmbMaKH.DataSource = dtKH;
                cmbMaKH.DisplayMember = "MaKH";   // Cột hiển thị
                cmbMaKH.ValueMember = "MaKH";     // Giá trị lưu trữ

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtMaHD.Text) ||
                cmbMaNV.SelectedIndex <= 0 ||
                cmbMaKH.SelectedIndex <= 0 ||
                cmbThanhToan.SelectedIndex == -1 ||
                cmbTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "INSERT INTO HoaDon (MaHD, MaNV, MaKH, NgayLapHD, HinhThucTT, TrangThai,GhiChu) " +
                             "VALUES (@MaHD, @MaNV, @MaKH, @NgayLapHD, @HinhThucTT, @TrangThai,@GhiChu)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text.Trim());
                cmd.Parameters.AddWithValue("@MaNV", cmbMaNV.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@MaKH", cmbMaKH.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@NgayLapHD", dtpNgayLapHD.Value);
                cmd.Parameters.AddWithValue("@HinhThucTT", cmbThanhToan.Text);
                cmd.Parameters.AddWithValue("@TrangThai", cmbTrangThai.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim()); // Thêm tham số ghi chú

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Có thể gọi hàm Load lại danh sách hóa đơn ở đây
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                cmd.Dispose();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvThanhPho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn không
            if (e.RowIndex >= 0 && e.RowIndex < dgvThanhPho.Rows.Count)
            {
                // Lấy dữ liệu từ hàng đã chọn
                DataGridViewRow row = dgvThanhPho.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHD"].Value.ToString();
                cmbMaNV.SelectedValue = row.Cells["MaNV"].Value.ToString();
                cmbMaKH.SelectedValue = row.Cells["MaKH"].Value.ToString();
                dtpNgayLapHD.Value = Convert.ToDateTime(row.Cells["NgayLapHD"].Value);
                cmbThanhToan.Text = row.Cells["HinhThucTT"].Value.ToString();
                cmbTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString(); // Hiển thị ghi chú nếu có
            }
        }
        void LoadHoaDon()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM HoaDon";
                daTable = new SqlDataAdapter(sql, conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable; // Gán dữ liệu cho DataGridView
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM HoaDon";
                daTable = new SqlDataAdapter(sql, conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable; // Hiển thị dữ liệu lên DataGridView
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lại dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text) ||
                cmbMaNV.SelectedIndex <= 0 ||
                cmbMaKH.SelectedIndex <= 0 ||
                cmbThanhToan.SelectedIndex == -1 ||
                cmbTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "UPDATE HoaDon SET MaNV = @MaNV, MaKH = @MaKH, NgayLapHD = @NgayLapHD, " +
                             "HinhThucTT = @HinhThucTT, TrangThai = @TrangThai, GhiChu = @GhiChu WHERE MaHD = @MaHD";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text.Trim());
                cmd.Parameters.AddWithValue("@MaNV", cmbMaNV.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@MaKH", cmbMaKH.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@NgayLapHD", dtpNgayLapHD.Value);
                cmd.Parameters.AddWithValue("@HinhThucTT", cmbThanhToan.Text);
                cmd.Parameters.AddWithValue("@TrangThai", cmbTrangThai.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHoaDon(); // Load lại danh sách sau khi cập nhật
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                cmd.Dispose();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form9 khi mở Form1
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra mã hóa đơn có được chọn không
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn mã hóa đơn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hỏi lại người dùng trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "DELETE FROM HoaDon WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text.Trim());

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHoaDon(); // Tải lại danh sách sau khi xóa

                    // Xóa nội dung các trường nhập
                    txtMaHD.Clear();
                    cmbMaNV.SelectedIndex = 0;
                    cmbMaKH.SelectedIndex = 0;
                    cmbThanhToan.SelectedIndex = 0;
                    cmbTrangThai.SelectedIndex = 0;
                    txtGhiChu.Clear();
                    dtpNgayLapHD.Value = DateTime.Now;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                cmd.Dispose();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            string keyword = cmbMaNV.Text.Trim(); // Lấy từ khóa tìm kiếm từ ComboBox

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                // Tìm theo MaHD hoặc MaNV
                string sql = "SELECT * FROM HoaDon WHERE MaHD LIKE @keyword OR MaNV LIKE @keyword";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter daTK = new SqlDataAdapter(cmd);
                DataTable dtTK = new DataTable();
                daTK.Fill(dtTK);

                if (dtTK.Rows.Count > 0)
                {
                    dgvThanhPho.DataSource = dtTK;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy kết quả phù hợp.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                cmd.Dispose();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

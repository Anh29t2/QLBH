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
using ex_cel = Microsoft.Office.Interop.Excel;

namespace BanHang
{
    public partial class Form12 : Form
    {
        string strConnection = "Data Source=LAPTOP-B8FUS925;Initial Catalog=QL_BH;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public Form12()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                daTable = new SqlDataAdapter("SELECT * FROM NhaCungCap", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvNCC.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        private void Form12_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private bool CheckTrungMaNCC(string MaNCC)
        {
            if(conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "SELECT COUNT(*) FROM NhaCungCap WHERE MaNCC = @MaNCC";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
            int kq = (int)cmd.ExecuteScalar();
            if (kq > 0) return true; // Mã nhà cung cấp đã tồn tại
            else return false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text;
            string TenNCC = txtTenNCC.Text;
            string DT = txtĐT.Text;
            string DiaChi = txtDC.Text;
            string Email = txtEmail.Text;
            if(CheckTrungMaNCC(MaNCC))
            {
                txtMaNCC.Focus();
                MessageBox.Show("Mã nhà cung cấp đã tồn tại. Vui lòng nhập mã khác.");
                return;
            }
            if (string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(TenNCC) || string.IsNullOrEmpty(DT) || string.IsNullOrEmpty(DiaChi) || string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp.");
                return;
            }
            if (!DT.All(char.IsDigit) || !DT.StartsWith("0") || DT.Length < 10 || DT.Length > 11)
            {
                MessageBox.Show("Vui lòng nhập đúng, đủ số điện thoại");
                txtĐT.Focus();
                return;
            }
            if (!Email.Contains("@gmail.com"))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập lại.");
                txtEmail.Focus();
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "INSERT INTO NhaCungCap (MaNCC, TenNCC, Sdt, DiaChi, Email) VALUES (@MaNCC, @TenNCC, @Sdt, @DiaChi, @Email)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm nhà cung cấp thành công.");
                LoadData(); // Tải lại dữ liệu sau khi thêm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhà cung cấp: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text;
            string TenNCC = txtTenNCC.Text;
            string DT = txtĐT.Text;
            string DiaChi = txtDC.Text;
            string Email = txtEmail.Text;
            if (string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(TenNCC) || string.IsNullOrEmpty(DT) || string.IsNullOrEmpty(DiaChi) || string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp.");
                return;
            }
            if (!DT.All(char.IsDigit) || !DT.StartsWith("0") || DT.Length < 10 || DT.Length > 11)
            {
                MessageBox.Show("Vui lòng nhập đúng, đủ số điện thoại");
                txtĐT.Focus();
                return;
            }
            if (!Email.Contains("@gmail.com"))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập lại.");
                txtEmail.Focus();
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "UPDATE NhaCungCap SET TenNCC = @TenNCC, Sdt = @Sdt, DiaChi = @DiaChi, Email = @Email WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật nhà cung cấp thành công.");
                LoadData(); // Tải lại dữ liệu sau khi cập nhật
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật nhà cung cấp: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNCC.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value.ToString();
                txtĐT.Text = row.Cells["Sdt"].Value.ToString();
                txtDC.Text = row.Cells["DiaChi"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtMaNCC.Enabled = false; // Không cho phép sửa mã nhà cung cấp
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text;
            if (string.IsNullOrEmpty(MaNCC))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return; // Nếu người dùng chọn No thì không thực hiện xóa
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa nhà cung cấp thành công.");
                LoadData(); // Tải lại dữ liệu sau khi xóa
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhà cung cấp: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            string TenNCC = txtTenNCC.Text;
            string DT = txtĐT.Text;
            string DiaChi = txtDC.Text;
            if (string.IsNullOrEmpty(TenNCC) && string.IsNullOrEmpty(DT) && string.IsNullOrEmpty(DiaChi))
            {
                MessageBox.Show("Vui lòng nhập thông tin để tìm kiếm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM NhaCungCap WHERE TenNCC like '%'+ @TenNCC +'%' AND Sdt like '%'+ @Sdt +'%' AND DiaChi like '%'+ @DiaChi +'%'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                daTable = new SqlDataAdapter(cmd);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvNCC.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtĐT.Clear();
            txtDC.Clear();
            txtEmail.Clear();
            txtMaNCC.Enabled = true; // Cho phép nhập mã nhà cung cấp mới
            LoadData(); // Tải lại dữ liệu
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form12 khi mở Form1
        }

        public void ExportExcel(DataTable tb, string sheetname)
        {
            //Tạo các đối tượng Excel

            ex_cel.Application oExcel = new ex_cel.Application();
            ex_cel.Workbooks oBooks;
            ex_cel.Sheets oSheets;
            ex_cel.Workbook oBook;
            ex_cel.Worksheet oSheet;
            //Tạo mới một Excel WorkBook 
            oExcel.Visible = true;
            oExcel.DisplayAlerts = false;
            oExcel.Application.SheetsInNewWorkbook = 1;
            oBooks = oExcel.Workbooks;
            oBook = (ex_cel.Workbook)(oExcel.Workbooks.Add(Type.Missing));
            oSheets = oBook.Worksheets;
            oSheet = (ex_cel.Worksheet)oSheets.get_Item(1);
            oSheet.Name = sheetname;
            // Tạo phần đầu nếu muốn
            ex_cel.Range head = oSheet.get_Range("A1", "F1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH NHÀ CUNG CẤP";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "16";
            head.HorizontalAlignment = ex_cel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            ex_cel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "STT";
            cl1.ColumnWidth = 7.5;

            ex_cel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "MÃ NCC";
            cl2.ColumnWidth = 25.0;

            ex_cel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl3.Value2 = "TÊN NCC";
            cl3.ColumnWidth = 40.0;

            ex_cel.Range cl4 = oSheet.get_Range("D3", "D3");
            cl4.Value2 = "SĐT";
            cl4.ColumnWidth = 15.0;

            ex_cel.Range cl5 = oSheet.get_Range("E3", "E3");
            cl5.Value2 = "ĐỊA CHỈ";
            cl5.ColumnWidth = 25.0;

            ex_cel.Range cl6 = oSheet.get_Range("F3", "F3");
            cl6.Value2 = "EMAIL";
            cl6.ColumnWidth = 20.0;
            //ex_cel.Range cl6_1 = oSheet.get_Range("F4", "F1000");
            //cl6_1.Columns.NumberFormat = "dd/mm/yyyy";

            ex_cel.Range rowHead = oSheet.get_Range("A3", "F3");
            rowHead.Font.Bold = true;
            // Kẻ viền
            rowHead.Borders.LineStyle = ex_cel.Constants.xlSolid;
            // Thiết lập màu nền
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = ex_cel.XlHAlign.xlHAlignCenter;
            // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,
            // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
            object[,] arr = new object[tb.Rows.Count, tb.Columns.Count];
            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                for (int c = 0; c < tb.Columns.Count; c++)

                {
                    arr[r, c] = dr[c];

                }
            }
            //Thiết lập vùng điền dữ liệu
            int rowStart = 4;
            int columnStart = 1;
            int rowEnd = rowStart + tb.Rows.Count - 1;
            int columnEnd = tb.Columns.Count;

            ex_cel.Range sdtColumn = oSheet.get_Range("D" + rowStart, "D" + rowEnd);
            sdtColumn.NumberFormat = "@";
            // Ô bắt đầu điền dữ liệu
            ex_cel.Range c1 = (ex_cel.Range)oSheet.Cells[rowStart, columnStart];
            // Ô kết thúc điền dữ liệu
            ex_cel.Range c2 = (ex_cel.Range)oSheet.Cells[rowEnd, columnEnd];
            // Lấy về vùng điền dữ liệu
            ex_cel.Range range = oSheet.get_Range(c1, c2);
            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;

            // Kẻ viền
            range.Borders.LineStyle = ex_cel.Constants.xlSolid;
            // Căn giữa cột STT
            ex_cel.Range c3 = (ex_cel.Range)oSheet.Cells[rowEnd, columnStart];
            ex_cel.Range c4 = oSheet.get_Range(c1, c3);
            oSheet.get_Range(c3, c4).HorizontalAlignment = ex_cel.XlHAlign.xlHAlignCenter;
            //Định dạng ngày sinh
            

        }
        private void btnExcel_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text.Trim();
            string TenNCC = txtTenNCC.Text.Trim();
            string DT = txtĐT.Text.Trim();
            string DiaChi = txtDC.Text.Trim();
            string Email = txtEmail.Text.Trim();
            if(conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = @"
            SELECT 
            ROW_NUMBER() OVER (ORDER BY MaNCC) AS STT,
            MaNCC,
            TenNCC,
            Sdt,
            DiaChi,
            Email
            FROM NhaCungCap
            WHERE MaNCC LIKE '%' + @MaNCC + '%'
            AND TenNCC LIKE '%' + @TenNCC + '%'
            AND Sdt LIKE '%' + @DT + '%'
            AND DiaChi LIKE '%' + @DiaChi + '%'
            AND Email LIKE '%' + @Email + '%'
            ";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
            cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
            cmd.Parameters.AddWithValue("@DT", DT);
            cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
            cmd.Parameters.AddWithValue("@Email", Email);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmd.Dispose();
            conn.Close();
            ExportExcel(dt, "DanhSachSanPham");
        }
    }
}

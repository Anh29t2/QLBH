using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ex_cel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;

namespace BanHang
{
    public partial class Form10 : Form
    {
        string strConnection = "Data Source=LAPTOP-B8FUS925;Initial Catalog=QL_BH;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public Form10()
        {
            InitializeComponent();
            cboMaNCC.SelectedIndexChanged += cboMaNCC_SelectedIndexChanged; // Đăng ký sự kiện khi chọn nhà cung cấp
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                daTable = new SqlDataAdapter(
                @"SELECT 
                sp.*, 
                ncc.TenNCC 
                FROM SanPham sp
                LEFT JOIN NhaCungCap ncc ON sp.MaNCC = ncc.MaNCC
                ", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvSanPham.DataSource = dtTable;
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
        void LoadMaNCC()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT MaNCC FROM NhaCungCap";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daTP = new SqlDataAdapter();
                daTP.SelectCommand = cmd;
                DataTable dtTP = new DataTable();
                daTP.Fill(dtTP);
                cmd.Dispose();
                DataRow row = dtTP.NewRow();
                row["MaNCC"] = "";
                row["MaNCC"] = "--Chọn nhà cung cấp--";
                dtTP.Rows.InsertAt(row, 0);
                cboMaNCC.DataSource = dtTP;
                cboMaNCC.DisplayMember = "MaNCC";
                cboMaNCC.ValueMember = "MaNCC";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã hóa đơn: " + ex.Message);
            }

        }
        private bool CheckTrungMaSP (string MaSP)
        {
            if(conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaSP = @MaSP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", MaSP);
            int kq = (int)cmd.ExecuteScalar();
            if (kq > 0) return true; // Mã sản phẩm đã tồn tại
            else return false; // Mã sản phẩm chưa tồn tại
        }
        private bool ChecktrungTenSP(string TenSP)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "SELECT COUNT(*) FROM SanPham WHERE TenSP = @TenSP";
            SqlCommand cmd = new SqlCommand (sql, conn);
            cmd.Parameters.AddWithValue("@TenSP",TenSP);
            int kq = (int)cmd.ExecuteScalar();
            if (kq > 0) return true;
            else return false;
        }

        private void Form10_Load(object sender, EventArgs e)
        {
           LoadData();
           LoadMaNCC();
           txtNCC.Enabled = false; // Không cho phép sửa tên nhà cung cấp
        }

        private void cboMaNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNCC.SelectedIndex > 0)
            {
                string maNCC = cboMaNCC.SelectedValue.ToString();
                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    conn.Open();
                    string sql = "SELECT TenNCC FROM NhaCungCap WHERE MaNCC = @MaNCC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                    object result = cmd.ExecuteScalar();
                    txtNCC.Text = result != null ? result.ToString() : "";
                }
            }
            else
            {
                txtNCC.Text = "";
            }
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenSP = txtTenSP.Text;
            string maSP = txtMaSP.Text;
            string MaNCC = cboMaNCC.SelectedValue.ToString();
            String gia = txtDonGia.Text;
            String donvi = txtDVT.Text;
            if(CheckTrungMaSP(maSP))
            {
                txtMaSP.Focus();
                MessageBox.Show("Mã sản phẩm đã tồn tại. Vui lòng nhập mã khác.");
                return;
            }
            if (ChecktrungTenSP(tenSP))
            {
                txtMaSP.Focus();
                MessageBox.Show("Ten ton tai");
                return;
            }
            if (string.IsNullOrEmpty(tenSP) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(gia) || string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.");
                return;
            }
            if (!decimal.TryParse(gia, out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sqlInsert = "INSERT INTO SanPham (MaSP, TenSP, MaNCC, DonGia, DonViTinh) VALUES (@MaSP, @TenSP, @MaNCC , @DonGia, @DVT)";
                SqlCommand cmd = new SqlCommand(sqlInsert, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@DonGia", gia);
                cmd.Parameters.AddWithValue("@DVT", donvi);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                txtNCC.Text = row.Cells["TenNCC"].Value.ToString(); // Hiển thị tên nhà cung cấp
                cboMaNCC.SelectedValue = row.Cells["MaNCC"].Value.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
                txtDVT.Text = row.Cells["DonViTinh"].Value.ToString();
                txtMaSP.Enabled = false; // Không cho phép sửa mã sản phẩm

            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa.");
                return;
            }
            String tenSP = txtTenSP.Text;
            String maSP = txtMaSP.Text;
            String MaNCC = cboMaNCC.SelectedValue.ToString();
            String gia = txtDonGia.Text;
            String donvi = txtDVT.Text;
            if (string.IsNullOrEmpty(tenSP) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(gia) || string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.");
                return;
            }
            if (!decimal.TryParse(gia, out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sqlUpdate = "UPDATE SanPham SET TenSP = @TenSP, MaNCC = @MaNCC, DonGia = @DonGia, DonViTinh = @DVT WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlUpdate, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@DonGia", gia);
                cmd.Parameters.AddWithValue("@DVT", donvi);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sản phẩm: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sqlDelete = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlDelete, conn);
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message);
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
            string tensp = txtTenSP.Text.Trim();
            string donvi = txtDVT.Text.Trim();
            if (string.IsNullOrEmpty(tensp) && string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = @"
                SELECT sp.*, ncc.TenNCC
                FROM SanPham sp
                LEFT JOIN NhaCungCap ncc ON sp.MaNCC = ncc.MaNCC
                WHERE sp.TenSP LIKE '%' + @TenSP + '%'
                AND sp.DonViTinh LIKE '%' + @DVT + '%'
                ";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenSP",tensp);
                cmd.Parameters.AddWithValue("@DVT",donvi);
                daTable = new SqlDataAdapter(cmd);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvSanPham.DataSource = dtTable;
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
            conn.Dispose();
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Clear();
            txtDVT.Clear();
            cboMaNCC.SelectedIndex = 0; // Chọn mục "--Chọn nhà cung cấp--"
            txtMaSP.Enabled = true; // Cho phép nhập mã sản phẩm mới
            LoadData();
        }

        private void label5_Click(object sender, EventArgs e)
        {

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
            ex_cel.Range head = oSheet.get_Range("A1", "G1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH SẢN PHẨM";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "16";
            head.HorizontalAlignment = ex_cel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            ex_cel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "STT";
            cl1.ColumnWidth = 7.5;

            ex_cel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "MÃ SP";
            cl2.ColumnWidth = 25.0;

            ex_cel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl3.Value2 = "TÊN SP";
            cl3.ColumnWidth = 40.0;

            ex_cel.Range cl4 = oSheet.get_Range("D3", "D3");
            cl4.Value2 = "MÃ NCC";
            cl4.ColumnWidth = 15.0;

            ex_cel.Range cl5 = oSheet.get_Range("E3", "E3");
            cl5.Value2 = "ĐƠN GIÁ";
            cl5.ColumnWidth = 25.0;

            ex_cel.Range cl6 = oSheet.get_Range("F3", "F3");
            cl6.Value2 = "ĐƠN VỊ TÍNH";
            cl6.ColumnWidth = 20.0;

            ex_cel.Range c17 = oSheet.get_Range("G3", "G3");
            c17.Value2 = "TÊN NCC";
            c17.ColumnWidth = 25.0;
            //ex_cel.Range cl6_1 = oSheet.get_Range("F4", "F1000");
            //cl6_1.Columns.NumberFormat = "dd/mm/yyyy";

            ex_cel.Range rowHead = oSheet.get_Range("A3", "G3");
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
            // Ô bắt đầu điền dữ liệu
            ex_cel.Range c1 = (ex_cel.Range)oSheet.Cells[rowStart, columnStart];
            // Ô kết thúc điền dữ liệu
            ex_cel.Range c2 = (ex_cel.Range)oSheet.Cells[rowEnd, columnEnd];
            // Lấy về vùng điền dữ liệu
            ex_cel.Range range = oSheet.get_Range(c1, c2);
            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;
            ex_cel.Range giaRange = oSheet.get_Range("E4", "E" + rowEnd);
            giaRange.NumberFormat = "#,##0.000";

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
            string maSP = txtMaSP.Text.Trim();
            string tenSP = txtTenSP.Text.Trim();
            string maNCC = cboMaNCC.SelectedIndex > 0 ? cboMaNCC.SelectedValue.ToString() : "";
            string donGia = txtDonGia.Text.Trim();
            string donViTinh = txtDVT.Text.Trim();
            if(conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            string sql = @"
            SELECT 
            ROW_NUMBER() OVER (ORDER BY sp.MaSP) AS STT,
            sp.MaSP,
            sp.TenSP,
            sp.MaNCC,
            sp.DonGia,
            sp.DonViTinh,
            ncc.TenNCC
            FROM SanPham sp
            LEFT JOIN NhaCungCap ncc ON sp.MaNCC = ncc.MaNCC
            WHERE sp.MaSP LIKE '%' + @MaSP + '%'
            AND sp.TenSP LIKE '%' + @TenSP + '%'
            AND sp.MaNCC LIKE '%' + @MaNCC + '%'
            AND sp.DonGia LIKE '%' + @DonGia + '%'
            AND sp.DonViTinh LIKE '%' + @DonViTinh + '%'
            ";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            cmd.Parameters.AddWithValue("@TenSP", tenSP);
            cmd.Parameters.AddWithValue("@MaNCC", maNCC);
            cmd.Parameters.AddWithValue("@DonGia", donGia);
            cmd.Parameters.AddWithValue("@DonViTinh", donViTinh);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmd.Dispose();
            conn.Close();
            ExportExcel(dt, "DanhSachSanPham");
        }
    }
}

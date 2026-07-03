using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace QL_NONGSAN
{
    public partial class Form_ql_khachhang : Form
    {
        string hoTen;
        string vaiTro;

        public Form_ql_khachhang(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        // Chuỗi kết nối
        string connectionString =
            @"Data Source=ADMIN-PC\SQLEXPRESS;
        Initial Catalog=QLNONGSAN1;
        Integrated Security=True";

        private void Form_ql_khachhang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();

        }
        private void LoadKhachHang()
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    KH.SoDienThoai AS [Số điện thoại],
    KH.HoTen AS [Họ tên],
    KH.Email AS [Email],
    KH.DiaChi AS [Địa chỉ],
    KH.NgayDangKy AS [Ngày đăng ký],
    KH.DiemTichLuy AS [Điểm tích lũy],

    ISNULL(DH.SoDonOnline,0)
    + ISNULL(HD.SoDonOffline,0)
        AS [Số đơn hàng],

    ISNULL(DH.TongTienOnline,0)
    + ISNULL(HD.TongTienOffline,0)
        AS [Tổng chi tiêu],

    CASE
        WHEN ISNULL(DH.TongTienOnline,0)
           + ISNULL(HD.TongTienOffline,0)
            < 5000000
            THEN N'Đồng'

        WHEN ISNULL(DH.TongTienOnline,0)
           + ISNULL(HD.TongTienOffline,0)
            < 20000000
            THEN N'Bạc'

        WHEN ISNULL(DH.TongTienOnline,0)
           + ISNULL(HD.TongTienOffline,0)
            < 50000000
            THEN N'Vàng'

        ELSE N'Kim Cương'
    END AS [Hạng thành viên],

    CASE
        WHEN KH.DaDangKyOnline = 1
            THEN N'Khách hàng Online'
        ELSE
            N'Khách hàng Offline'
    END AS [Loại khách hàng]

FROM KhachHang KH

LEFT JOIN
(
    SELECT
        SoDienThoaiKhachHang,
        COUNT(*) AS SoDonOnline,
        SUM(TongThanhToan) AS TongTienOnline
    FROM DonHangOnline
   WHERE TrangThai =N'Đã giao'
    GROUP BY SoDienThoaiKhachHang
) DH
ON KH.SoDienThoai = DH.SoDienThoaiKhachHang

LEFT JOIN
(
    SELECT
        SoDienThoaiKhachHang,
        COUNT(*) AS SoDonOffline,
        SUM(TongTien) AS TongTienOffline
    FROM HoaDon
WHERE TrangThai = N'Đã thanh toán'
    GROUP BY SoDienThoaiKhachHang
) HD
ON KH.SoDienThoai = HD.SoDienThoaiKhachHang

ORDER BY KH.NgayDangKy DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                datagrid_dl_khachhang.DataSource = dt;

                conn.Close();

                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FormatDataGridView()
        {
            datagrid_dl_khachhang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            datagrid_dl_khachhang.RowTemplate.Height = 35;

            datagrid_dl_khachhang.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            datagrid_dl_khachhang.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            datagrid_dl_khachhang.ColumnHeadersHeight = 40;

            datagrid_dl_khachhang.EnableHeadersVisualStyles = false;

            datagrid_dl_khachhang.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(26, 122, 53);

            datagrid_dl_khachhang.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            datagrid_dl_khachhang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            datagrid_dl_khachhang.ReadOnly = true;

            datagrid_dl_khachhang.AllowUserToAddRows = false;

            datagrid_dl_khachhang.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 245, 245);
            datagrid_dl_khachhang.Columns["Tổng chi tiêu"]
    .DefaultCellStyle.Format = "N0";
        }
        private void txt_timkiem_nguoidung_TextChanged(object sender, EventArgs e)
        {
            TimKhachHang();
        }
        private void TimKhachHang()
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    SoDienThoai AS [Số điện thoại],
    HoTen AS [Họ tên],
    Email AS [Email],
    DiaChi AS [Địa chỉ],
    NgayDangKy AS [Ngày đăng ký],
    DiemTichLuy AS [Điểm tích lũy],

    CASE
        WHEN DaDangKyOnline = 1
            THEN N'Khách hàng Online'
        ELSE
            N'Khách hàng Offline'
    END AS [Loại khách hàng]
FROM KhachHang
WHERE
    HoTen LIKE N'%' + @tk + '%'
    OR SoDienThoai LIKE '%' + @tk + '%'
ORDER BY NgayDangKy DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@tk",
                    txt_timkiem_khachhang.Text.Trim());

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                datagrid_dl_khachhang.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string duongDanAnh = "";
        bool dangThemMoi = false;

        private void btn_them_kh_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;

            txt_ten_khach_hang.Clear();
            txt_dia_chi.Clear();
            txt_sdt.Clear();
            txt_mk.Clear();
            txt_email.Clear();

            txt_diem_tich_luy.Text = "0";
            CirclePictureBox_anh_daidien.Image = null;

            duongDanAnh = "";

            txt_ten_khach_hang.Focus();
        }

        private void btn_luu_tt_kh_Click(object sender, EventArgs e)
        {
            if (!dangThemMoi)
            {
                MessageBox.Show("Hãy nhấn Thêm khách hàng trước.");
                return;
            }

            if (txt_ten_khach_hang.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                txt_ten_khach_hang.Focus();
                return;
            }

            if (txt_sdt.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                txt_sdt.Focus();
                return;
            }

            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
INSERT INTO KhachHang
(
    SoDienThoai,
    HoTen,
    MatKhau,
    Email,
    DiaChi,
    AnhDaiDien,
    HangThanhVien,
    DiemTichLuy,
    DaDangKyOnline
)
VALUES
(
    @sdt,
    @ten,
    @mk,
    @email,
    @diachi,
    @anh,
    @diem,
    0
)";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@sdt",
                    txt_sdt.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@ten",
                    txt_ten_khach_hang.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@mk",
                    txt_mk.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@email",
                    txt_email.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@diachi",
                    txt_dia_chi.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@anh",
                    duongDanAnh);

                cmd.Parameters.AddWithValue("@diem", txt_diem_tich_luy.Text.Trim());
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show(
                    "Thêm khách hàng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadKhachHang();

                dangThemMoi = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Số điện thoại đã tồn tại.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void CirclePictureBox_anh_daidien_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Chọn ảnh đại diện";

            ofd.Filter =
                "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                duongDanAnh = ofd.FileName;

                CirclePictureBox_anh_daidien.Image =
                    Image.FromFile(duongDanAnh);

                CirclePictureBox_anh_daidien.SizeMode =
                    PictureBoxSizeMode.Zoom;
            }
        }

        private void btn_xoa_kh_Click(object sender, EventArgs e)
        {
            if (sdtDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa.");
                return;
            }

            DialogResult rs =
                MessageBox.Show(
                    "Bạn có chắc muốn xóa khách hàng này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (rs == DialogResult.No)
                return;

            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql =
                    "DELETE FROM KhachHang WHERE SoDienThoai=@sdt";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@sdt",
                    sdtDangChon);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show(
                    "Xóa khách hàng thành công.");

                LoadKhachHang();

                XoaTrangThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa khách hàng.\n" +
                    ex.Message);
            }
        }
        string sdtDangChon = "";
        private void XoaTrangThongTin()
        {
            txt_ten_khach_hang.Clear();
            txt_dia_chi.Clear();
            txt_sdt.Clear();
            txt_mk.Clear();
            txt_email.Clear();

            txt_diem_tich_luy.Clear();
            CirclePictureBox_anh_daidien.Image = null;

            duongDanAnh = "";
            sdtDangChon = "";

            txt_ten_khach_hang.Focus();
        }
        private void btn_sua_tt_kh_Click(object sender, EventArgs e)
        {
            if (sdtDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa.");
                return;
            }

            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
UPDATE KhachHang
SET
    HoTen=@ten,
    MatKhau=@mk,
    Email=@email,
    DiaChi=@diachi,
    AnhDaiDien=@anh,
    
    DiemTichLuy=@diem
WHERE SoDienThoai=@sdt";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@ten",
                    txt_ten_khach_hang.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@mk",
                    txt_mk.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@email",
                    txt_email.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@diachi",
                    txt_dia_chi.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@anh",
                    duongDanAnh);

                cmd.Parameters.AddWithValue(
                    "@sdt",
                    sdtDangChon);

                cmd.Parameters.AddWithValue("@diem", txt_diem_tich_luy.Text.Trim());
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show(
                    "Cập nhật khách hàng thành công!");

                LoadKhachHang();

                XoaTrangThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadThongKeKhachHang(string sdt)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"

SELECT

ISNULL(
(
    SELECT COUNT(*)
    FROM DonHangOnline
    WHERE SoDienThoaiKhachHang=@sdt
    AND TrangThai =N'Đã giao'
),0)

+

ISNULL(
(
    SELECT COUNT(*)
    FROM HoaDon
    WHERE SoDienThoaiKhachHang=@sdt
    AND TrangThai=N'Đã thanh toán'
),0)

AS TongDon,

ISNULL(
(
    SELECT SUM(TongThanhToan)
    FROM DonHangOnline
    WHERE SoDienThoaiKhachHang=@sdt
    AND TrangThai = N'Đã giao'
),0)

+

ISNULL(
(
    SELECT SUM(TongTien)
    FROM HoaDon
    WHERE SoDienThoaiKhachHang=@sdt
    AND TrangThai=N'Đã thanh toán'
),0)

AS TongChiTieu
";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@sdt", sdt);

                    SqlDataReader rd =
                        cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        int tongDon =
                            Convert.ToInt32(rd["TongDon"]);

                        decimal tongTien =
                            Convert.ToDecimal(rd["TongChiTieu"]);

                        txt_sodon_hang.Text =
                            tongDon.ToString();

                        txt_sotien_datra.Text =
                            tongTien.ToString("N0") + " VNĐ";

                        string hang;

                        if (tongTien < 5000000)
                            hang = "Đồng";
                        else if (tongTien < 20000000)
                            hang = "Bạc";
                        else if (tongTien < 50000000)
                            hang = "Vàng";
                        else
                            hang = "Kim Cương";

                        txt_hang_thanh_vien.Text =
                            hang;
                    }

                    rd.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void datagrid_dl_khachhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex < 0) return;

                string sdt =
                    datagrid_dl_khachhang.Rows[e.RowIndex]
                    .Cells["Số điện thoại"].Value.ToString();

                try
                {
                    SqlConnection conn =
                        new SqlConnection(connectionString);

                    conn.Open();

                    string sql = @"
SELECT *
FROM KhachHang
WHERE SoDienThoai=@sdt";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@sdt", sdt);

                    SqlDataReader rd =
                        cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        sdtDangChon =
                            rd["SoDienThoai"].ToString();

                        txt_sdt.Text =
                            rd["SoDienThoai"].ToString();

                        txt_ten_khach_hang.Text =
                            rd["HoTen"].ToString();

                        txt_mk.Text =
                            rd["MatKhau"].ToString();

                        txt_email.Text =
                            rd["Email"].ToString();

                        txt_dia_chi.Text =
                            rd["DiaChi"].ToString();


                        txt_diem_tich_luy.Text =
                            rd["DiemTichLuy"].ToString();
                        LoadThongKeKhachHang(sdtDangChon);
                        string hang;

                        int diem = Convert.ToInt32(rd["DiemTichLuy"]);

                        if (diem < 500)
                            hang = "Thường";
                        else if (diem < 2000)
                            hang = "Bạc";
                        else if (diem < 5000)
                            hang = "Vàng";
                        else
                            hang = "Kim cương";




                        string thuMucAnh =
    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_dai_dien";

                        string tenFileAnh =
                            rd["AnhDaiDien"].ToString();

                        string duongDanDayDu =
                            Path.Combine(thuMucAnh, tenFileAnh);

                        if (File.Exists(duongDanDayDu))
                        {
                            CirclePictureBox_anh_daidien.Image =
                                Image.FromFile(duongDanDayDu);

                            CirclePictureBox_anh_daidien.SizeMode =
                                PictureBoxSizeMode.Zoom;
                        }
                    }

                    rd.Close();
                    conn.Close();
                    LoadDonHangOnline(sdtDangChon);

                    LoadHoaDonOffline(sdtDangChon);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void LoadDonHangOnline(string sdt)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    MaDonHang AS [Mã đơn hàng],
    NgayDat AS [Ngày đặt],
    TongThanhToan AS [Tổng tiền],
    PhuongThucThanhToan AS [Thanh toán],
    TrangThai AS [Trạng thái],
    DiaChiGiaoHang AS [Địa chỉ giao]
FROM DonHangOnline
WHERE SoDienThoaiKhachHang = @sdt
ORDER BY NgayDat DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@sdt", sdt);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dataGridView_dl_donhang_online.DataSource = dt;
                dataGridView_dl_donhang_online.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadHoaDonOffline(string sdt)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    MaHoaDon AS [Mã hóa đơn],
    NgayLap AS [Ngày lập],
    TongTien AS [Tổng tiền],
    PhuongThucThanhToan AS [Thanh toán],
    TrangThai AS [Trạng thái]
FROM HoaDon
WHERE SoDienThoaiKhachHang = @sdt
ORDER BY NgayLap DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@sdt", sdt);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dataGridView_dl_dh_offline.DataSource = dt;
                dataGridView_dl_dh_offline.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void XemChiTietDonHangOnline(string maDonHang)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    sp.TenSanPham,
    ct.SoLuong,
    ct.DonGia,
    ct.ThanhTien
FROM ChiTietDonHangOnline ct
INNER JOIN SanPham sp
    ON ct.MaSanPham = sp.MaSanPham
WHERE ct.MaDonHang = @ma";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ma", maDonHang);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                string noiDung =
                    "CHI TIẾT ĐƠN HÀNG ONLINE\n\n";

                decimal tongTien = 0;

                while (rd.Read())
                {
                    noiDung +=
                        "Sản phẩm: "
                        + rd["TenSanPham"].ToString()
                        + "\n";

                    noiDung +=
                        "Số lượng: "
                        + rd["SoLuong"].ToString()
                        + "\n";

                    noiDung +=
                        "Đơn giá: "
                        + Convert.ToDecimal(rd["DonGia"])
                            .ToString("N0")
                        + " VNĐ\n";

                    noiDung +=
                        "Thành tiền: "
                        + Convert.ToDecimal(rd["ThanhTien"])
                            .ToString("N0")
                        + " VNĐ\n";

                    noiDung +=
                        "-----------------------------\n";

                    tongTien +=
                        Convert.ToDecimal(rd["ThanhTien"]);
                }

                rd.Close();
                conn.Close();

                noiDung += "\nTỔNG TIỀN: "
                            + tongTien.ToString("N0")
                            + " VNĐ";

                MessageBox.Show(
                    noiDung,
                    maDonHang,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView_dl_donhang_online_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maDonHang =
                dataGridView_dl_donhang_online
                .Rows[e.RowIndex]
                .Cells["Mã đơn hàng"]
                .Value.ToString();

            XemChiTietDonHangOnline(maDonHang);
        }
        private void XemChiTietHoaDonOffline(int maHoaDon)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    sp.TenSanPham,
    ct.SoLuong,
    ct.DonGia,
    ct.ThanhTien
FROM ChiTietHoaDon ct
INNER JOIN SanPham sp
    ON ct.MaSanPham = sp.MaSanPham
WHERE ct.MaHoaDon = @ma";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ma", maHoaDon);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                string noiDung =
                    "CHI TIẾT HÓA ĐƠN OFFLINE\n\n";

                decimal tongTien = 0;

                while (rd.Read())
                {
                    noiDung +=
                        "Sản phẩm: "
                        + rd["TenSanPham"].ToString()
                        + "\n";

                    noiDung +=
                        "Số lượng: "
                        + rd["SoLuong"].ToString()
                        + "\n";

                    noiDung +=
                        "Đơn giá: "
                        + Convert.ToDecimal(rd["DonGia"])
                            .ToString("N0")
                        + " VNĐ\n";

                    noiDung +=
                        "Thành tiền: "
                        + Convert.ToDecimal(rd["ThanhTien"])
                            .ToString("N0")
                        + " VNĐ\n";

                    noiDung +=
                        "-----------------------------\n";

                    tongTien +=
                        Convert.ToDecimal(rd["ThanhTien"]);
                }

                rd.Close();
                conn.Close();

                noiDung += "\nTỔNG TIỀN: "
                            + tongTien.ToString("N0")
                            + " VNĐ";

                MessageBox.Show(
                    noiDung,
                    "Hóa đơn #" + maHoaDon,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView_dl_dh_offline_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int maHoaDon =
                Convert.ToInt32(
                dataGridView_dl_dh_offline
                .Rows[e.RowIndex]
                .Cells["Mã hóa đơn"]
                .Value);

            XemChiTietHoaDonOffline(maHoaDon);
        }

        private void dataGridView_dl_donhang_online_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

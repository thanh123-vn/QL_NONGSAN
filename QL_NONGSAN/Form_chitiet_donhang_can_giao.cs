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
using System.Data;
using System.Drawing.Imaging;

namespace QL_NONGSAN
{
    public partial class Form_chitiet_donhang_can_giao : Form
    {

        string hoTen;
        string vaiTro;
        string maDonHang;

        public Form_chitiet_donhang_can_giao(string ten, string vt, string madh)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
            maDonHang = madh;
        }
        // Chuỗi kết nối
        string connectionString =
            @"Data Source=ADMIN-PC\SQLEXPRESS;
        Initial Catalog=QLNONGSAN1;
        Integrated Security=True";


        private void Form_chitiet_donhang_can_giao_Load(object sender, EventArgs e)
        {
            LoadChiTietDonHang();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadChiTietDonHang()
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                // =========================
                // THÔNG TIN ĐƠN
                // =========================
                string sql = @"
SELECT
    dh.MaDonHang,
    kh.HoTen,
    kh.SoDienThoai,
    dh.DiaChiGiaoHang,
    dh.NgayGiao,

    ISNULL
    (
        (
            SELECT SUM(ct.ThanhTien)
            FROM ChiTietDonHangOnline ct
            WHERE ct.MaDonHang = dh.MaDonHang
        ),0
    ) AS TongGiaSP,

    dh.TongThanhToan

FROM DonHangOnline dh
INNER JOIN KhachHang kh
ON dh.SoDienThoaiKhachHang = kh.SoDienThoai

WHERE dh.MaDonHang = @madh";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@madh", maDonHang);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                if (rd.Read())
                {
                    lbl_ma_dh.Text =
                        rd["MaDonHang"].ToString();

                    label_tenKH.Text =
                        rd["HoTen"].ToString();

                    label_SDT.Text =
                        rd["SoDienThoai"].ToString();

                    label_dc.Text =
                        rd["DiaChiGiaoHang"].ToString();

                    lbl_tonggia_sp.Text =
     Convert.ToDecimal(
     rd["TongGiaSP"])
     .ToString("N0") + " đ";

                    lbl_tong_thanhtien.Text =
                        Convert.ToDecimal(
                        rd["TongThanhToan"])
                        .ToString("N0") + " đ";

                    if (rd["NgayGiao"] != DBNull.Value)
                    {
                        guna2DateTimePicker_tg_giaohang.Value =
                            Convert.ToDateTime(rd["NgayGiao"]);
                    }
                    else
                    {
                        guna2DateTimePicker_tg_giaohang.Value =
                            DateTime.Now;
                    }
                }

                rd.Close();

                // =========================
                // CHI TIẾT SẢN PHẨM
                // =========================
                string sqlSP = @"
SELECT
    sp.TenSanPham AS [Sản phẩm],
    ct.SoLuong AS [Số lượng],
    ct.DonGia AS [Đơn giá],
    ct.ThanhTien AS [Thành tiền]

FROM ChiTietDonHangOnline ct
INNER JOIN SanPham sp
ON ct.MaSanPham = sp.MaSanPham

WHERE ct.MaDonHang = @madh";

                SqlDataAdapter da =
                    new SqlDataAdapter(sqlSP, conn);

                da.SelectCommand.Parameters
                    .AddWithValue("@madh", maDonHang);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_SP_donhang.DataSource = dt;
                dataGridView_SP_donhang.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView_SP_donhang.RowTemplate.Height = 35;

                dataGridView_SP_donhang.Columns["Đơn giá"]
                    .DefaultCellStyle.Format = "N0";

                dataGridView_SP_donhang.Columns["Thành tiền"]
                    .DefaultCellStyle.Format = "N0";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_xacnhan_dagiao_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
UPDATE DonHangOnline
SET
    TrangThai = N'Đã giao',
    NgayGiao = @ngaygiao
WHERE MaDonHang = @madh";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@madh", maDonHang);

                cmd.Parameters.AddWithValue(
                    "@ngaygiao",
                    guna2DateTimePicker_tg_giaohang.Value);

                cmd.ExecuteNonQuery();

                string sqlLayThongTin = @"
SELECT
    SoDienThoaiKhachHang,
    TongThanhToan
FROM DonHangOnline
WHERE MaDonHang = @madh";

                SqlCommand cmdTT =
                    new SqlCommand(sqlLayThongTin, conn);

                cmdTT.Parameters.AddWithValue("@madh", maDonHang);

                SqlDataReader rd = cmdTT.ExecuteReader();

                string sdtKH = "";
                decimal tongTien = 0;

                if (rd.Read())
                {
                    sdtKH =
                        rd["SoDienThoaiKhachHang"].ToString();

                    tongTien =
                        Convert.ToDecimal(
                            rd["TongThanhToan"]);
                }

                rd.Close();
                int diemCong = (int)(tongTien / 10000);

                string sqlCongDiem = @"
UPDATE KhachHang
SET DiemTichLuy =
    ISNULL(DiemTichLuy,0) + @Diem
WHERE SoDienThoai = @SDT";

                SqlCommand cmdCong =
                    new SqlCommand(sqlCongDiem, conn);

                cmdCong.Parameters.AddWithValue(
                    "@Diem",
                    diemCong);

                cmdCong.Parameters.AddWithValue(
                    "@SDT",
                    sdtKH);

                cmdCong.ExecuteNonQuery();
                string sqlLS = @"
INSERT INTO LichSuTichDiem
(
    SoDienThoaiKhachHang,
    SoDiem,
    LyDo
)
VALUES
(
    @SDT,
    @SoDiem,
    @LyDo
)";

                SqlCommand cmdLS =
                    new SqlCommand(sqlLS, conn);

                cmdLS.Parameters.AddWithValue(
                    "@SDT",
                    sdtKH);

                cmdLS.Parameters.AddWithValue(
                    "@SoDiem",
                    diemCong);

                cmdLS.Parameters.AddWithValue(
                    "@LyDo",
                    "\n Cộng điểm từ đơn hàng online " + maDonHang);

                cmdLS.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Đã giao hàng thành công!");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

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
    public partial class Form_chitiet_donhang_online_ql : Form
    {
        string hoTen;
        string vaiTro;
        string maDonHang;

        public Form_chitiet_donhang_online_ql(string ten, string vt, string madh)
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

        private void LoadThongTinDonHang()
        {
            SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            string sql = @"
SELECT
    dh.MaDonHang,
    kh.HoTen,
    kh.SoDienThoai,
    dh.DiaChiGiaoHang,
    dh.TongTienHang,
    dh.PhiVanChuyen,
    dh.TongThanhToan
FROM DonHangOnline dh
INNER JOIN KhachHang kh
ON dh.SoDienThoaiKhachHang = kh.SoDienThoai
WHERE dh.MaDonHang = @ma";

            SqlCommand cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ma", maDonHang);

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                label_madh_online.Text =
                    dr["MaDonHang"].ToString();

                label_tenKH.Text =
                    dr["HoTen"].ToString();

                label_SDT.Text =
                    dr["SoDienThoai"].ToString();

                label_dc.Text =
                    dr["DiaChiGiaoHang"].ToString();

                lbl_tonggia_sp.Text =
                    Convert.ToDecimal(dr["TongTienHang"])
                    .ToString("N0") + " đ";

                lbl_phivanchuyen.Text =
                    Convert.ToDecimal(dr["PhiVanChuyen"])
                    .ToString("N0") + " đ";

                lbl_tong_thanhtien.Text =
                    Convert.ToDecimal(dr["TongThanhToan"])
                    .ToString("N0") + " đ";
            }

            dr.Close();

            conn.Close();
        }
        private void LoadSanPham()
        {
            SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            string sql = @"
SELECT
    sp.HinhAnh,
    sp.TenSanPham,
    ct.SoLuong,
    ct.DonGia,
    ct.ThanhTien
FROM ChiTietDonHangOnline ct
INNER JOIN SanPham sp
ON ct.MaSanPham = sp.MaSanPham
WHERE ct.MaDonHang = @ma";

            SqlDataAdapter da =
                new SqlDataAdapter(sql, conn);

            da.SelectCommand.Parameters.AddWithValue(
                "@ma",
                maDonHang);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView_SP_donhang.DataSource = dt;

            // STT
            if (!dataGridView_SP_donhang.Columns.Contains("STT"))
            {
                DataGridViewTextBoxColumn stt =
                    new DataGridViewTextBoxColumn();

                stt.Name = "STT";

                stt.HeaderText = "STT";

                dataGridView_SP_donhang.Columns.Insert(0, stt);
            }

            for (int i = 0;
                i < dataGridView_SP_donhang.Rows.Count;
                i++)
            {
                dataGridView_SP_donhang.Rows[i]
                    .Cells["STT"].Value = i + 1;
            }

            // ảnh
            DataGridViewImageColumn pic =
                new DataGridViewImageColumn();

            pic.Name = "AnhSP";

            pic.HeaderText = "Hình ảnh";

            pic.ImageLayout =
                DataGridViewImageCellLayout.Zoom;

            dataGridView_SP_donhang.Columns.Remove("HinhAnh");

            dataGridView_SP_donhang.Columns.Insert(1, pic);

            for (int i = 0;
                i < dt.Rows.Count;
                i++)
            {
                string tenAnh =
                    dt.Rows[i]["HinhAnh"].ToString();

                string path =
                    Path.Combine(
                        @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_sp\",
                        tenAnh);

                if (File.Exists(path))
                {
                    dataGridView_SP_donhang
                        .Rows[i]
                        .Cells["AnhSP"]
                        .Value =
                        Image.FromFile(path);
                }
            }

            // đổi header
            dataGridView_SP_donhang.Columns["TenSanPham"]
                .HeaderText = "Tên sản phẩm";

            dataGridView_SP_donhang.Columns["SoLuong"]
                .HeaderText = "Số lượng";

            dataGridView_SP_donhang.Columns["DonGia"]
                .HeaderText = "Đơn giá";

            dataGridView_SP_donhang.Columns["ThanhTien"]
                .HeaderText = "Thành tiền";

            // style đẹp
            dataGridView_SP_donhang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView_SP_donhang.RowTemplate.Height = 70;

            dataGridView_SP_donhang.ColumnHeadersHeight = 40;

            dataGridView_SP_donhang.EnableHeadersVisualStyles = false;

            dataGridView_SP_donhang.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(26, 122, 53);

            dataGridView_SP_donhang.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView_SP_donhang.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView_SP_donhang.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dataGridView_SP_donhang.Columns["DonGia"]
                .DefaultCellStyle.Format = "N0";

            dataGridView_SP_donhang.Columns["ThanhTien"]
                .DefaultCellStyle.Format = "N0";

            conn.Close();
        }

        private string LayTrangThaiDonHang()
        {
            string trangThai = "";

            SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            string sql =
                "SELECT TrangThai FROM DonHangOnline WHERE MaDonHang=@ma";

            SqlCommand cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ma", maDonHang);

            object kq = cmd.ExecuteScalar();

            if (kq != null)
            {
                trangThai = kq.ToString();
            }

            conn.Close();

            return trangThai;
        }



        private void Form_chitiet_donhang_online_ql_Load(object sender, EventArgs e)
        {
            LoadThongTinDonHang();

            LoadSanPham();
            // kiểm tra trạng thái
            string trangThai = LayTrangThaiDonHang();

            if (trangThai == "Đã hủy")
            {
                btn_indonhang_online.Enabled = false;

                btn_indonhang_online.FillColor =
                    Color.Gray;

                btn_indonhang_online.Text = "Đơn đã hủy";
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_indonhang_online_Click(object sender, EventArgs e)
        {
            try
            {
                // =========================
                // THƯ MỤC LƯU
                // =========================
                string folder =
                    @"D:\HoaDonNongSan_online";

                // nếu chưa có folder thì tạo
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                // tên file
                string tenFile =
                    maDonHang + "_" +
                    DateTime.Now.ToString("ddMMyyyy_HHmmss")
                    + ".png";

                string duongDan =
                    Path.Combine(folder, tenFile);

                // =========================
                // CHỤP FORM
                // =========================
                Bitmap bmp =
                    new Bitmap(this.Width, this.Height);

                this.DrawToBitmap(
                    bmp,
                    new Rectangle(0, 0, this.Width, this.Height));

                // lưu ảnh
                bmp.Save(duongDan, ImageFormat.Png);

                // =========================
                // LƯU DATABASE
                // =========================
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
UPDATE DonHangOnline
SET DuongDanAnhHoaDon = @duongdan
WHERE MaDonHang = @ma";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@duongdan",
                    duongDan);

                cmd.Parameters.AddWithValue(
                    "@ma",
                    maDonHang);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show(
                    "Đã in và lưu hóa đơn thành công!\n\n" +
                    duongDan,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

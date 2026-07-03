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
using System.Globalization;

namespace QL_NONGSAN
{
    public partial class Form_ql_hoadon : Form
    {
        string hoTen;
        string vaiTro;
        public Form_ql_hoadon(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";

        private void Pic_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadHoaDon()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    hd.MaHoaDon AS [Mã hóa đơn],
    ISNULL(kh.HoTen, N'Khách lẻ') AS [Tên khách hàng],
    hd.TongTien AS [Tổng tiền],
    hd.NgayLap AS [Thời gian in],
    hd.DuongDanAnhHoaDon
FROM HoaDon hd
LEFT JOIN KhachHang kh
ON hd.SoDienThoaiKhachHang = kh.SoDienThoai
ORDER BY hd.NgayLap DESC";
                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_ds_hoadon.DataSource = dt;

                    dataGridView_ds_hoadon.Columns["Tổng tiền"]
                        .DefaultCellStyle.Format = "N0";

                    dataGridView_ds_hoadon.Columns["Thời gian in"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    dataGridView_ds_hoadon.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Form_ql_hoadon_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
            pictureBox_hoadon.SizeMode =
                PictureBoxSizeMode.Zoom;
        }

        private void LoadChiTietHoaDon(int maHD)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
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
WHERE ct.MaHoaDon = @maHD";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@maHD", maHD);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void HienThiAnhHoaDon(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox_hoadon.Image = Image.FromStream(fs);
                    }

                    pictureBox_hoadon.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox_hoadon.Image = null;
                    MessageBox.Show("Không tìm thấy ảnh hóa đơn!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load ảnh: " + ex.Message);
            }
        }
        private void dataGridView_ds_hoadon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView_ds_hoadon.Rows[e.RowIndex];

            int maHD = Convert.ToInt32(row.Cells["Mã hóa đơn"].Value);

            string path = row.Cells["DuongDanAnhHoaDon"].Value?.ToString();

            LoadChiTietHoaDon(maHD);

            HienThiAnhHoaDon(path);
        }

        public void LoadHoaDon(string tukhoa = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    hd.MaHoaDon AS [Mã hóa đơn],
    ISNULL(kh.HoTen, N'Khách lẻ') AS [Tên khách hàng],
    kh.SoDienThoai AS [SĐT],
    hd.TongTien AS [Tổng tiền],
    hd.NgayLap AS [Thời gian in],
    hd.DuongDanAnhHoaDon
FROM HoaDon hd
LEFT JOIN KhachHang kh
ON hd.SoDienThoaiKhachHang = kh.SoDienThoai
WHERE 
    @tk = ''
    OR hd.MaHoaDon = TRY_CAST(@tk AS INT)
    OR kh.SoDienThoai LIKE @tk
ORDER BY hd.NgayLap DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@tk", tukhoa);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_ds_hoadon.DataSource = dt;

                    dataGridView_ds_hoadon.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
                    dataGridView_ds_hoadon.Columns["Thời gian in"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dataGridView_ds_hoadon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txt_timkiem_hoadon_TextChanged(object sender, EventArgs e)
        {
            LoadHoaDon(txt_timkiem_hoadon.Text.Trim());
        }

        private void btn_in_bn_sao_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra có ảnh chưa
                if (pictureBox_hoadon.Image == null)
                {
                    MessageBox.Show("Chưa có hóa đơn để in bản sao!");
                    return;
                }

                // 2. Tạo thư mục lưu bản sao
                string folderPath = Path.Combine(Application.StartupPath, "HoaDonNongSan");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // 3. Tạo tên file không trùng
                string fileName = "HoaDon_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

                string fullPath = Path.Combine(folderPath, fileName);

                // 4. Lưu ảnh từ PictureBox
                using (Bitmap bmp = new Bitmap(pictureBox_hoadon.Image))
                {
                    bmp.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);
                }

                // 5. Thông báo
                MessageBox.Show("In bản sao thành công!\nĐã lưu tại:\n" + fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in bản sao: " + ex.Message);
            }
        }

        private void btn_scroll_len_Click(object sender, EventArgs e)
        {
            if (dataGridView_ds_hoadon.Rows.Count == 0) return;

            dataGridView_ds_hoadon.FirstDisplayedScrollingRowIndex = 0;

            dataGridView_ds_hoadon.ClearSelection();
            dataGridView_ds_hoadon.Rows[0].Selected = true;
        }

        private void btn_scroll_xuong_Click(object sender, EventArgs e)
        {
            int count = dataGridView_ds_hoadon.Rows.Count;
            if (count == 0) return;

            int lastIndex = count - 1;

            dataGridView_ds_hoadon.FirstDisplayedScrollingRowIndex = lastIndex;

            dataGridView_ds_hoadon.ClearSelection();
            dataGridView_ds_hoadon.Rows[lastIndex].Selected = true;
        }
    }
}

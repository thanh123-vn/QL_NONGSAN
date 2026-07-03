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
    public partial class Form_ql_kho : Form
    {
        string hoTen;
        string vaiTro;

        public Form_ql_kho(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";

        public void TongSoSanPhamTrongKho()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                        "SELECT COUNT(*) FROM SanPham";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    int tongSP =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lbl_tongso_sptrongkho.Text =
                        tongSP.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void TongSoLuongTonKho()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                        "SELECT SUM(SoLuongTon) FROM SanPham";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    object result = cmd.ExecuteScalar();

                    int tongSoLuong = 0;

                    if (result != DBNull.Value)
                    {
                        tongSoLuong =
                            Convert.ToInt32(result);
                    }

                    lbl_tongsoluongtonkho.Text =
                        tongSoLuong.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void GiaTriKhoHang()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                  SELECT SUM(GiaBan * SoLuongTon) FROM SanPham";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    object result = cmd.ExecuteScalar();

                    decimal giaTriKho = 0;

                    if (result != DBNull.Value)
                    {
                        giaTriKho =
                            Convert.ToDecimal(result);
                    }

                    lbl_gtrikhohang.Text =
                        giaTriKho.ToString("N0") + " VNĐ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form_ql_kho_Load(object sender, EventArgs e)
        {
            TongSoSanPhamTrongKho();
            TongSoLuongTonKho();
            GiaTriKhoHang();
            LoadSanPhamKho();
            Loadphieunhapkho();
            LoadDuLieuKiemKe();
        }

        private void btn_taophieunhapkho_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM PHIẾU NHẬP
            Form_taophieu_nhapkho f =
     new Form_taophieu_nhapkho(this);

            f.StartPosition =
                FormStartPosition.CenterScreen;

            // FORM CHA
            f.Owner = blur;

            // HIỆN DIALOG
            f.ShowDialog();

            // ĐÓNG BLUR
            blur.Close();

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        public void LoadSanPhamKho()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT
              MaSanPham,
              TenSanPham,
              DonViTinh,
              SoLuongTon,
              GiaBan,
              TrangThai
              FROM SanPham";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_sanphamkho.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Loadphieunhapkho()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    sp.TenSanPham      AS [Tên nông sản],

    sp.DonViTinh       AS [Đơn vị tính],

    ct.SoLuong         AS [Số lượng nhập],

    ct.DonGiaNhap      AS [Đơn giá],

    ct.ThanhTien       AS [Thành tiền],

    ct.MaLoHang        AS [Mã lô hàng],

    ct.GhiChu          AS [Ghi chú],

    ct.ViTriKho        AS [Vị trí kho],

    pn.NgayNhap        AS [Ngày nhập]

FROM ChiTietPhieuNhapKho ct

INNER JOIN SanPham sp
ON ct.MaSanPham = sp.MaSanPham

INNER JOIN PhieuNhapKho pn
ON ct.MaPhieuNhap = pn.MaPhieuNhap

ORDER BY pn.NgayNhap DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_dl_nhapkho.DataSource = dt;

                    // FORMAT TIỀN
                    dataGridView_dl_nhapkho.Columns["Đơn giá"]
                        .DefaultCellStyle.Format = "N0";

                    dataGridView_dl_nhapkho.Columns["Thành tiền"]
                        .DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_kiemke_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM kiểm kê
            Form_taophieu_kiemke f = new Form_taophieu_kiemke(this);

            f.StartPosition =
                FormStartPosition.CenterScreen;

            // FORM CHA
            f.Owner = blur;

            // HIỆN DIALOG
            f.ShowDialog();

            // ĐÓNG BLUR
            blur.Close();
        }

        public void LoadDuLieuKiemKe()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    pk.MaPhieuKiemKe       AS [Mã phiếu kiểm kê],

    pk.NgayKiemKe          AS [Ngày kiểm kê],

    nd.HoTen               AS [Người kiểm kê],

    pk.TrangThai           AS [Trạng thái],

    SUM(ABS(ct.ChenhLech))
        AS [Tổng Chênh Lệch Số Lượng],

    SUM(ABS(ct.ChenhLech) * sp.GiaBan)
        AS [Tổng Giá Trị Chênh Lệch]

FROM PhieuKiemKeKho pk

INNER JOIN ChiTietPhieuKiemKe ct
ON pk.MaPhieuKiemKe = ct.MaPhieuKiemKe

INNER JOIN SanPham sp
ON ct.MaSanPham = sp.MaSanPham

INNER JOIN NguoiDung nd
ON pk.SoDienThoaiNhanVien = nd.SoDienThoai

GROUP BY
    pk.MaPhieuKiemKe,
    pk.NgayKiemKe,
    nd.HoTen,
    pk.TrangThai

ORDER BY pk.NgayKiemKe DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_dl_kiemke.DataSource = dt;

                    // =========================
                    // FORMAT
                    // =========================
                    dataGridView_dl_kiemke.Columns["Ngày kiểm kê"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    dataGridView_dl_kiemke.Columns["Tổng Giá Trị Chênh Lệch"]
                        .DefaultCellStyle.Format = "N0";

                    dataGridView_dl_kiemke.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dataGridView_dl_kiemke.RowTemplate.Height = 35;

                    dataGridView_dl_kiemke.ColumnHeadersHeight = 40;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView_dl_kiemke_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maPhieu =
                dataGridView_dl_kiemke.Rows[e.RowIndex]
                .Cells["Mã phiếu kiểm kê"]
                .Value.ToString();

            Form_taophieu_kiemke f =
                new Form_taophieu_kiemke(this);

            f.MaPhieuKiemKe = maPhieu;

            f.LaCheDoXem = true;

            f.ShowDialog();
        }
    }
}

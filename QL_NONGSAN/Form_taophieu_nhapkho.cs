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
    public partial class Form_taophieu_nhapkho : Form
    {
        Form_ql_kho formKho;

        public Form_taophieu_nhapkho()
        {
            InitializeComponent();
        }
        public Form_taophieu_nhapkho(Form_ql_kho f)
        {
            InitializeComponent();

            formKho = f;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";

        private void btn_themhang_Click(object sender, EventArgs e)
        {
            dataGridViewds_hangnhap.Rows.Add();
        }

        private void LoadComboBoxSanPham()
        {
            // CHƯA CHỌN NHÀ CUNG CẤP
            if (cbo_nhacc.SelectedValue == null)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT
    MaSanPham,
    TenSanPham,
    DonViTinh
FROM SanPham
WHERE MaNCC = @mancc";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@mancc",
                    cbo_nhacc.SelectedValue.ToString());

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                DataGridViewComboBoxColumn cbo =
                    (DataGridViewComboBoxColumn)
                    dataGridViewds_hangnhap.Columns["col_sanpham"];

                cbo.DataSource = dt;

                cbo.DisplayMember = "TenSanPham";

                cbo.ValueMember = "MaSanPham";
            }
        }
        private void TinhThanhTien(int rowIndex)
        {
            try
            {
                int soluong =
                    Convert.ToInt32(
                    dataGridViewds_hangnhap.Rows[rowIndex]
                    .Cells["col_soluong"].Value);

                decimal dongia =
                    Convert.ToDecimal(
                    dataGridViewds_hangnhap.Rows[rowIndex]
                    .Cells["col_dongia"].Value);

                decimal thanhtien =
                    soluong * dongia;

                dataGridViewds_hangnhap.Rows[rowIndex]
                    .Cells["col_thanhtien"].Value =
                    thanhtien;
            }
            catch
            {

            }
        }
        private void Form_taophieu_nhapkho_Load(object sender, EventArgs e)
        {
            LoadNhaCungCap();

            LoadComboBoxSanPham();

            dataGridViewds_hangnhap.AllowUserToAddRows = false;
            btn_themhang.PerformClick();
        }

        private void dataGridViewds_hangnhap_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dataGridViewds_hangnhap.Columns[e.ColumnIndex].Name
                == "col_sanpham")
            {
                string maSP =
                    dataGridViewds_hangnhap.Rows[e.RowIndex]
                    .Cells["col_sanpham"].Value.ToString();

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                        "SELECT DonViTinh FROM SanPham WHERE MaSanPham = @masp";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@masp", maSP);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        dataGridViewds_hangnhap.Rows[e.RowIndex]
                            .Cells["col_donvitinh"].Value =
                            result.ToString();
                    }
                }
            }
            // =====================================
            // TÍNH THÀNH TIỀN
            // =====================================
            if (
                dataGridViewds_hangnhap.Columns[e.ColumnIndex].Name
                    == "col_soluong"

                ||

                dataGridViewds_hangnhap.Columns[e.ColumnIndex].Name
                    == "col_dongia"
            )
            {
                TinhThanhTien(e.RowIndex);
            }
        }

        private void btn_xacnhannhapkho_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // =====================================
                    // TÍNH TỔNG TIỀN
                    // =====================================
                    decimal tongTien = 0;

                    foreach (DataGridViewRow row
                        in dataGridViewds_hangnhap.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        tongTien +=
                            Convert.ToDecimal(
                            row.Cells["col_thanhtien"].Value);
                    }

                    // =====================================
                    // THÊM PHIẾU NHẬP
                    // =====================================
                    string sqlPhieuNhap = @"
INSERT INTO PhieuNhapKho
(
    MaPhieuNhap,
    NgayNhap,
    MaNCC,
    SoDienThoaiNhanVien,
    TongTien,
    GhiChu,
    TrangThai
)
VALUES
(
    @maphieu,
    @ngaynhap,
    @mancc,
    @sdt,
    @tongtien,
    @ghichu,
    @trangthai
)";

                    SqlCommand cmdPhieuNhap =
                        new SqlCommand(sqlPhieuNhap, conn);

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@maphieu",
                        txt_maphieu.Text.Trim());

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@ngaynhap",
                        DateTimePicker_ngaynhap.Value);

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@mancc",
                        cbo_nhacc.SelectedValue);

                    
                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@sdt",
                        Form_Dang_Nhap.SoDienThoaiDangNhap);

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@tongtien",
                        tongTien);

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@ghichu",
                        "");

                    cmdPhieuNhap.Parameters.AddWithValue(
                        "@trangthai",
                        "Đã nhập");

                    cmdPhieuNhap.ExecuteNonQuery();

                    // =====================================
                    // THÊM CHI TIẾT PHIẾU NHẬP
                    // =====================================
                    foreach (DataGridViewRow row
                        in dataGridViewds_hangnhap.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string maSP =
                            row.Cells["col_sanpham"]
                            .Value.ToString();

                        int soLuong =
                            Convert.ToInt32(
                            row.Cells["col_soluong"].Value);

                        decimal donGia =
                            Convert.ToDecimal(
                            row.Cells["col_dongia"].Value);

                        decimal thanhTien =
                            Convert.ToDecimal(
                            row.Cells["col_thanhtien"].Value);

                        string maLoHang =
                            row.Cells["col_malohang"]
                            .Value.ToString();

                        string ghiChu = row.Cells["col_ghichu"].Value?.ToString() ?? "";

                        string viTriKho = row.Cells["col_vitrikho"].Value?.ToString() ?? "";

                        // =========================
                        // INSERT CHI TIẾT
                        // =========================
                        string sqlCT = @"
INSERT INTO ChiTietPhieuNhapKho
(
    MaPhieuNhap,
    MaSanPham,
    SoLuong,
    DonGiaNhap,
    ThanhTien,
    MaLoHang,
    ViTriKho,
    GhiChu
)
VALUES
(
    @maphieu,
    @masp,
    @soluong,
    @dongia,
    @thanhtien,
    @malohang,
    @vitrikho,
    @ghichu
)";

                        SqlCommand cmdCT =
                            new SqlCommand(sqlCT, conn);

                        cmdCT.Parameters.AddWithValue(
                            "@maphieu",
                            txt_maphieu.Text.Trim());

                        cmdCT.Parameters.AddWithValue(
                            "@masp",
                            maSP);

                        cmdCT.Parameters.AddWithValue(
                            "@soluong",
                            soLuong);

                        cmdCT.Parameters.AddWithValue(
                            "@dongia",
                            donGia);

                        cmdCT.Parameters.AddWithValue(
                            "@thanhtien",
                            thanhTien);

                        cmdCT.Parameters.AddWithValue(
                            "@malohang",
                            maLoHang);

                        cmdCT.Parameters.AddWithValue(
                            "@vitrikho",
                            viTriKho);

                        cmdCT.Parameters.AddWithValue(
                            "@ghichu",
                            ghiChu);

                        cmdCT.ExecuteNonQuery();

                        // =========================
                        // CỘNG TỒN KHO
                        // =========================
                        string sqlUpdate = @"
UPDATE SanPham
SET SoLuongTon = SoLuongTon + @soluong
WHERE MaSanPham = @masp";

                        SqlCommand cmdUpdate =
                            new SqlCommand(sqlUpdate, conn);

                        cmdUpdate.Parameters.AddWithValue(
                            "@soluong",
                            soLuong);

                        cmdUpdate.Parameters.AddWithValue(
                            "@masp",
                            maSP);

                        cmdUpdate.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Nhập kho thành công!");
                    formKho.LoadSanPhamKho();

                    formKho.TongSoSanPhamTrongKho();

                    formKho.TongSoLuongTonKho();

                    formKho.GiaTriKhoHang();
                }

                // =====================================
                // RESET FORM
                // =====================================
                txt_maphieu.Clear();

                cbo_nhacc.SelectedIndex = -1;

                dataGridViewds_hangnhap.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadNhaCungCap()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                    "SELECT MaNCC, TenNCC FROM NhaCungCap";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbo_nhacc.DataSource = dt;

                cbo_nhacc.DisplayMember = "TenNCC";

                cbo_nhacc.ValueMember = "MaNCC";

                cbo_nhacc.SelectedIndex = -1;
            }
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            // Ẩn form hiện tại
            this.Close();

        }

        private void cbo_nhacc_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridViewds_hangnhap.Rows.Clear();
            LoadComboBoxSanPham();
        }
    }
}

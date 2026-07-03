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
    public partial class Form_taophieu_kiemke : Form
    {
        Form_ql_kho kho;

        public Form_taophieu_kiemke(Form_ql_kho f)
        {
            InitializeComponent();

            kho = f;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";


        private void btn_huy_Click(object sender, EventArgs e)
        {
            // Ẩn form hiện tại
            this.Close();
        }

        private void DateTimePicker_ngaykiemke_ValueChanged(object sender, EventArgs e)
        {
            LoadSanPhamKiemKe();
        }

        private void dataGridView_sanphamkiemke_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView_sanphamkiemke.Columns["col_thucte"].Index)
            {
                int tonHeThong = 0;
                int thucTe = 0;

                DataGridViewRow row = dataGridView_sanphamkiemke.Rows[e.RowIndex];

                int.TryParse(row.Cells["col_tonhethong"].Value.ToString(), out tonHeThong);

                int.TryParse(row.Cells["col_thucte"].Value.ToString(), out thucTe);

                int chenhLech = thucTe - tonHeThong;

                row.Cells["col_chenhlech"].Value = chenhLech;
            }
        }

        private void btn_hoantatkiemke_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // ================================
                    // LƯU PHIẾU KIỂM KÊ
                    // ================================
                    string sqlPhieu = @"
INSERT INTO PhieuKiemKeKho
(
    NgayKiemKe,
    SoDienThoaiNhanVien,
    TrangThai,
    GhiChu
)
VALUES
(
    @ngaykiemke,
    @sdt,
    @trangthai,
    @ghichu
);

SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdPhieu =
                        new SqlCommand(sqlPhieu, conn);

                    // THÊM PARAMETER TRƯỚC
                    cmdPhieu.Parameters.AddWithValue(
                        "@ngaykiemke",
                        DateTimePicker_ngaykiemke.Value);

                    cmdPhieu.Parameters.AddWithValue(
                        "@sdt",
                        Form_Dang_Nhap.SoDienThoaiDangNhap);

                    cmdPhieu.Parameters.AddWithValue(
                        "@trangthai",
                        "Đã kiểm kê");

                    cmdPhieu.Parameters.AddWithValue(
                        "@ghichu",
                        "");

                    // LẤY IDENTITY SAU KHI INSERT
                    int maPhieu =
                        Convert.ToInt32(cmdPhieu.ExecuteScalar());
                    // ================================
                    // LƯU CHI TIẾT KIỂM KÊ
                    // ================================
                    foreach (DataGridViewRow row in dataGridView_sanphamkiemke.Rows)
                    {
                        if (row.IsNewRow) continue;

                        // Bỏ qua dòng trống
                        if (row.Cells["col_masanpham"].Value == null)
                            continue;

                        string maSP = row.Cells["col_masanpham"].Value.ToString();

                        int tonHeThong = 0;
                        int thucTe = 0;
                        int chenhLech = 0;

                        int.TryParse(row.Cells["col_tonhethong"].Value.ToString(), out tonHeThong);

                        int.TryParse(row.Cells["col_thucte"].Value.ToString(), out thucTe);

                        int.TryParse(row.Cells["col_chenhlech"].Value.ToString(), out chenhLech);

                        string lyDo = "";

                        if (row.Cells["col_lydo"].Value != null)
                        {
                            lyDo = row.Cells["col_lydo"].Value.ToString();
                        }

                        // ================================
                        // INSERT CHI TIẾT
                        // ================================
                        string sqlChiTiet = @"
                INSERT INTO ChiTietPhieuKiemKe
                (
                    MaPhieuKiemKe,
                    MaSanPham,
                    SoLuongHeThong,
                    SoLuongThucTe,
                    ChenhLech,
                    LyDoChenhLech
                )
                VALUES
                (
                    @maphieu,
                    @masp,
                    @hethong,
                    @thucte,
                    @chenhlech,
                    @lydo
                )";

                        SqlCommand cmdCT = new SqlCommand(sqlChiTiet, conn);

                        cmdCT.Parameters.AddWithValue("@maphieu", maPhieu);
                        cmdCT.Parameters.AddWithValue("@masp", maSP);
                        cmdCT.Parameters.AddWithValue("@hethong", tonHeThong);
                        cmdCT.Parameters.AddWithValue("@thucte", thucTe);
                        cmdCT.Parameters.AddWithValue("@chenhlech", chenhLech);
                        cmdCT.Parameters.AddWithValue("@lydo", lyDo);

                        cmdCT.ExecuteNonQuery();

                        // ================================
                        // CẬP NHẬT TỒN KHO
                        // ================================
                        string sqlUpdate = @"
                UPDATE SanPham
                SET SoLuongTon = @soluongmoi
                WHERE MaSanPham = @masp";

                        SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);

                        cmdUpdate.Parameters.AddWithValue("@soluongmoi", thucTe);
                        cmdUpdate.Parameters.AddWithValue("@masp", maSP);

                        cmdUpdate.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Hoàn tất kiểm kê kho thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    kho.LoadDuLieuKiemKe();

                    kho.LoadSanPhamKho();

                    kho.TongSoLuongTonKho();

                    kho.GiaTriKhoHang();

                    dataGridView_sanphamkiemke.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LoadSanPhamKiemKe()
        {
            try
            {
                dataGridView_sanphamkiemke.Rows.Clear();

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
        SELECT
            MaSanPham,
            TenSanPham,
            SoLuongTon
        FROM SanPham";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        dataGridView_sanphamkiemke.Rows.Add(
                            row["MaSanPham"],
                            row["TenSanPham"],
                            row["SoLuongTon"],
                            0,
                            0,
                            ""
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Form_taophieu_kiemke_Load(object sender, EventArgs e)
        {
            LoadSanPhamKiemKe();
           if (LaCheDoXem)
{
    LoadChiTietPhieuKiemKe();

    btn_hoantatkiemke.Enabled = false;

    DateTimePicker_ngaykiemke.Enabled = false;

    dataGridView_sanphamkiemke.ReadOnly = true;

    dataGridView_sanphamkiemke.AllowUserToAddRows = false;
}
        }
        public string MaPhieuKiemKe = "";
        public bool LaCheDoXem = false;
        private void LoadChiTietPhieuKiemKe()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ==============================
                    // LOAD THÔNG TIN PHIẾU
                    // ==============================
                    string sqlPhieu = @"
SELECT NgayKiemKe
FROM PhieuKiemKeKho
WHERE MaPhieuKiemKe = @maphieu";

                    SqlCommand cmdPhieu =
                        new SqlCommand(sqlPhieu, conn);

                    cmdPhieu.Parameters.AddWithValue(
                        "@maphieu",
                        MaPhieuKiemKe);

                    SqlDataReader reader =
                        cmdPhieu.ExecuteReader();

                    if (reader.Read())
                    {
                        DateTimePicker_ngaykiemke.Value =
                            Convert.ToDateTime(
                                reader["NgayKiemKe"]);
                    }

                    reader.Close();

                    // ==============================
                    // LOAD CHI TIẾT SẢN PHẨM
                    // ==============================
                    string sqlCT = @"
SELECT
    sp.MaSanPham,
    sp.TenSanPham,
    ct.SoLuongHeThong,
    ct.SoLuongThucTe,
    ct.ChenhLech
FROM ChiTietPhieuKiemKe ct
INNER JOIN SanPham sp
    ON ct.MaSanPham = sp.MaSanPham
WHERE ct.MaPhieuKiemKe = @maphieu";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sqlCT, conn);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@maphieu",
                        MaPhieuKiemKe);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_sanphamkiemke.Rows.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        dataGridView_sanphamkiemke.Rows.Add(
                            row["MaSanPham"],
                            row["TenSanPham"],
                            row["SoLuongHeThong"],
                            row["SoLuongThucTe"],
                            row["ChenhLech"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi load phiếu kiểm kê: " + ex.Message);
            }
        }
    }
}

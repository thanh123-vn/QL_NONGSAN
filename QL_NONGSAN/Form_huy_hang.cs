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
    public partial class Form_huy_hang : Form
    {
        string hoTen;
        string vaiTro;
        public Form_huy_hang(string ten, string vt)
        {
            InitializeComponent();


            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";

        DataTable dtPhieuHuyTam = new DataTable();
        string maSanPhamChon = "";
        private void LoadSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT MaSanPham,
                              TenSanPham,
                              SoLuongTon
                       FROM SanPham
                       ORDER BY TenSanPham";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView_sp.DataSource = dt;

                dataGridView_sp.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
        private void LoadPhieuHuy()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
        SELECT
            CONVERT(VARCHAR(10), PH.NgayHuy, 103) AS NgayHuy,

            SUM(CT.SoLuongHuy) AS TongSanPhamHuy

        FROM PhieuHuyHang PH

        INNER JOIN ChiTietPhieuHuy CT
            ON PH.MaPhieuHuy = CT.MaPhieuHuy

        GROUP BY CONVERT(VARCHAR(10), PH.NgayHuy, 103)

        ORDER BY
        MIN(PH.NgayHuy) DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_ngayhuy_sosp.DataSource = dt;

                dataGridView_ngayhuy_sosp.Columns["NgayHuy"].HeaderText =
                    "Ngày hủy";

                dataGridView_ngayhuy_sosp.Columns["TongSanPhamHuy"].HeaderText =
                    "Tổng sản phẩm hủy";

                dataGridView_ngayhuy_sosp.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void KhoiTaoBangTam()
        {
            dtPhieuHuyTam.Columns.Add("MaSanPham");
            dtPhieuHuyTam.Columns.Add("TenSanPham");
            dtPhieuHuyTam.Columns.Add("SoLuong");
            dtPhieuHuyTam.Columns.Add("LyDo");
            dtPhieuHuyTam.Columns.Add("GhiChu");

            dataGridView_dl_sp_huy.DataSource = dtPhieuHuyTam;

            dataGridView_dl_sp_huy.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }







        private void Form_huy_hang_Load(object sender, EventArgs e)
        {
            LoadSanPham();

            LoadPhieuHuy();

            KhoiTaoBangTam();

            cbo_lydo.Items.Clear();

            cbo_lydo.Items.Add("Hết hạn");
            cbo_lydo.Items.Add("Hư hỏng");
            cbo_lydo.Items.Add("Mốc");
            cbo_lydo.Items.Add("Dập nát");
            cbo_lydo.Items.Add("Khác");

            cbo_lydo.SelectedIndex = 0;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn =
         new SqlConnection(connectionString))
            {
                string sql = @"
        SELECT
            MaSanPham,
            TenSanPham,
            SoLuongTon
        FROM SanPham
        WHERE TenSanPham LIKE @tk
           OR MaSanPham LIKE @tk";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@tk",
                    "%" + txt_timkiem.Text.Trim() + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_sp.DataSource = dt;
            }
        }

        private void dataGridView_sp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row =
                dataGridView_sp.Rows[e.RowIndex];

            maSanPhamChon =
                row.Cells["MaSanPham"].Value.ToString();

            txt_ten_sp.Text =
                row.Cells["TenSanPham"].Value.ToString();
        }

        private void button_themsp_Click(object sender, EventArgs e)
        {
            if (maSanPhamChon == "")
            {
                MessageBox.Show("Chọn sản phẩm.");
                return;
            }

            DataRow row = dtPhieuHuyTam.NewRow();

            row["MaSanPham"] = maSanPhamChon;
            row["TenSanPham"] = txt_ten_sp.Text;
            row["SoLuong"] = NumericUpDown_soluong.Value;
            row["LyDo"] = cbo_lydo.Text;
            row["GhiChu"] = txt_ghichu.Text;

            dtPhieuHuyTam.Rows.Add(row);
            txt_ten_sp.Clear();

            txt_ghichu.Clear();

            txt_timkiem.Clear();

            NumericUpDown_soluong.Value = 1;

            cbo_lydo.SelectedIndex = 0;

            maSanPhamChon = "";
        }

        private void button_them_phieu_Click(object sender, EventArgs e)
        {
            if (dtPhieuHuyTam.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm hủy.");
                return;
            }

            SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            SqlTransaction tran =
                conn.BeginTransaction();

            try
            {
                string sdtNhanVien = "";

                SqlCommand cmdUser = new SqlCommand(
                @"SELECT SoDienThoai
          FROM NguoiDung
          WHERE HoTen=@ten",
                conn, tran);

                cmdUser.Parameters.AddWithValue(
                    "@ten",
                    hoTen);

                object kq = cmdUser.ExecuteScalar();

                if (kq != null)
                    sdtNhanVien = kq.ToString();

                //--------------------------------

                //--------------------------------

                // Tính tổng số lượng hủy
                int tongSoLuongHuy = 0;

                foreach (DataRow r in dtPhieuHuyTam.Rows)
                {
                    tongSoLuongHuy += Convert.ToInt32(r["SoLuong"]);
                }

                SqlCommand cmdPhieu =
                    new SqlCommand(
                    @"INSERT INTO PhieuHuyHang
    (
        SoDienThoaiNhanVien,
        TongSanPham
    )
    VALUES
    (
        @sdt,
        @tong
    );
    SELECT SCOPE_IDENTITY();",
                    conn, tran);

                cmdPhieu.Parameters.AddWithValue(
                    "@sdt",
                    sdtNhanVien);

                cmdPhieu.Parameters.AddWithValue(
                    "@tong",
                    tongSoLuongHuy);

                int maPhieu =
                    Convert.ToInt32(
                    cmdPhieu.ExecuteScalar());

                //--------------------------------

                foreach (DataRow r in dtPhieuHuyTam.Rows)
                {
                    SqlCommand cmdCT =
                        new SqlCommand(
                        @"INSERT INTO ChiTietPhieuHuy
                (
                    MaPhieuHuy,
                    MaSanPham,
                    SoLuongHuy,
                    LyDoHuy,
                    GhiChu
                )
                VALUES
                (
                    @maphieu,
                    @masp,
                    @sl,
                    @lydo,
                    @ghichu
                )",
                        conn, tran);

                    cmdCT.Parameters.AddWithValue(
                        "@maphieu",
                        maPhieu);

                    cmdCT.Parameters.AddWithValue(
                        "@masp",
                        r["MaSanPham"]);

                    cmdCT.Parameters.AddWithValue(
                        "@sl",
                        r["SoLuong"]);

                    cmdCT.Parameters.AddWithValue(
                        "@lydo",
                        r["LyDo"]);

                    cmdCT.Parameters.AddWithValue(
                        "@ghichu",
                        r["GhiChu"]);

                    cmdCT.ExecuteNonQuery();

                    //--------------------------------

                    SqlCommand cmdTon =
                        new SqlCommand(
                        @"UPDATE SanPham
                  SET SoLuongTon =
                      SoLuongTon - @sl
                  WHERE MaSanPham=@masp",
                        conn, tran);

                    cmdTon.Parameters.AddWithValue(
                        "@sl",
                        r["SoLuong"]);

                    cmdTon.Parameters.AddWithValue(
                        "@masp",
                        r["MaSanPham"]);

                    cmdTon.ExecuteNonQuery();
                }

                tran.Commit();

                MessageBox.Show("Thêm phiếu hủy thành công");

                dtPhieuHuyTam.Clear();

                LoadPhieuHuy();

                LoadSanPham();
                txt_ten_sp.Clear();

                txt_ghichu.Clear();

                txt_timkiem.Clear();

                NumericUpDown_soluong.Value = 1;

                cbo_lydo.SelectedIndex = 0;

                maSanPhamChon = "";
            }
            catch (Exception ex)
            {
                tran.Rollback();

                MessageBox.Show(ex.Message);
            }

            conn.Close();
        }

        private void dataGridView_dl_sp_huy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView_ngayhuy_sosp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string ngayHuy =
                dataGridView_ngayhuy_sosp
                .Rows[e.RowIndex]
                .Cells["NgayHuy"]
                .Value
                .ToString();

            using (SqlConnection conn =
                   new SqlConnection(connectionString))
            {
                string sql = @"
        SELECT
            SP.TenSanPham,
            CT.SoLuongHuy,
            CT.LyDoHuy,
            ISNULL(CT.GhiChu,'') AS GhiChu
        FROM ChiTietPhieuHuy CT

        INNER JOIN PhieuHuyHang PH
            ON CT.MaPhieuHuy = PH.MaPhieuHuy

        INNER JOIN SanPham SP
            ON CT.MaSanPham = SP.MaSanPham

        WHERE CONVERT(VARCHAR(10),
                      PH.NgayHuy,
                      103) = @NgayHuy";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@NgayHuy",
                    ngayHuy);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không có dữ liệu.");
                    return;
                }

                StringBuilder sb =
                    new StringBuilder();

                sb.AppendLine(
                    "CHI TIẾT HÀNG HỦY NGÀY "
                    + ngayHuy);

                sb.AppendLine(
                    "-----------------------------------");

                foreach (DataRow row in dt.Rows)
                {
                    sb.AppendLine(
                        "Tên SP: "
                        + row["TenSanPham"]);

                    sb.AppendLine(
                        "SL Hủy: "
                        + row["SoLuongHuy"]);

                    sb.AppendLine(
                        "Lý do: "
                        + row["LyDoHuy"]);

                    sb.AppendLine(
                        "Ghi chú: "
                        + row["GhiChu"]);

                    sb.AppendLine(
                        "-----------------------------------");
                }

                MessageBox.Show(
                    sb.ToString(),
                    "Chi tiết hàng hủy");
            }
        }
    }
}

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
using System.Net;
using System.Net.Mail;

namespace QL_NONGSAN
{
    public partial class Form_ql_nhacc : Form
    {
        string hoTen;
        string vaiTro;

        public Form_ql_nhacc(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";

        private void Form_ql_nhacc_Load(object sender, EventArgs e)
        {
            // combobox chỉ cho chọn
            cbo_ncc.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cbo_loai_sp.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cbo_sanpham.DropDownStyle =
                ComboBoxStyle.DropDownList;

            LoadNhaCungCap();
            DemNhaCungCapDangHopTac();
            DemDonDatHangThang();
            LoadDonHangGanDay();

            // load dữ liệu combobox
            LoadComboNCC();

            LoadLoaiSPTheoNCC();

            // setup datagridview sản phẩm đã chọn
            dataGridView_spdachon.Columns.Clear();

            dataGridView_spdachon.Columns.Add("col_masp", "Mã SP");

            dataGridView_spdachon.Columns.Add("col_tensp", "Tên sản phẩm");

            dataGridView_spdachon.Columns.Add("col_donvi", "Đơn vị");

            dataGridView_spdachon.Columns.Add("col_soluong", "Số lượng");

            dataGridView_spdachon.Columns.Add("col_dongia", "Đơn giá");

            dataGridView_spdachon.Columns.Add("col_thanhtien", "Thành tiền");

            DataGridViewButtonColumn btnXoa =
                new DataGridViewButtonColumn();

            btnXoa.Name = "Xoa";

            btnXoa.HeaderText = "Xóa";

            btnXoa.Text = "🗑";

            btnXoa.UseColumnTextForButtonValue = true;

            dataGridView_spdachon.Columns.Add(btnXoa);
            dataGridView_spdachon.AllowUserToAddRows = false;
        }

        private void Pic_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadNhaCungCap()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    MaNCC AS [Mã NCC],
    TenNCC AS [Tên nhà cung cấp],
    SoDienThoai AS [Số điện thoại],
    Email AS [Email],
    DiaChi AS [Địa chỉ],
    LoaiNongSan AS [Loại nông sản],
    TrangThai AS [Trạng thái]
FROM NhaCungCap
ORDER BY TenNCC ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_dl_ncc.DataSource = dt;

                    // giao diện bảng
                    dataGridView_dl_ncc.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dataGridView_dl_ncc.AllowUserToAddRows = false;

                    dataGridView_dl_ncc.ReadOnly = true;

                    dataGridView_dl_ncc.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;
                    dataGridView_dl_ncc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    dataGridView_dl_ncc.DefaultCellStyle.Font = new Font("Segoe UI", 10);

                    dataGridView_dl_ncc.RowTemplate.Height = 35;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load nhà cung cấp: " + ex.Message);
            }
        }

        public void DemNhaCungCapDangHopTac()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT COUNT(*)
FROM NhaCungCap
WHERE TrangThai = N'Đang hợp tác'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());

                    label_so_ncc.Text = soLuong.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đếm nhà cung cấp: " + ex.Message);
            }
        }

        public void DemDonDatHangThang()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT COUNT(*)
FROM DonDatHangNCC
WHERE MONTH(NgayDat) = MONTH(GETDATE())
AND YEAR(NgayDat) = YEAR(GETDATE())";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int soDon = Convert.ToInt32(cmd.ExecuteScalar());

                    lbl_sodh_datncc_thang.Text = soDon.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đếm đơn đặt NCC: " + ex.Message);
            }
        }

        public void LoadDonHangGanDay()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    ddh.MaDonNhap AS [Mã đơn hàng],
    ncc.TenNCC AS [Tên nhà cung cấp],
    ddh.NgayDat AS [Thời gian đặt],
    ddh.TongTien AS [Tổng tiền],
    nd.HoTen AS [Người đặt]
FROM DonDatHangNCC ddh
INNER JOIN NhaCungCap ncc
ON ddh.MaNCC = ncc.MaNCC
INNER JOIN NguoiDung nd
ON ddh.SoDienThoai = nd.SoDienThoai
ORDER BY ddh.NgayDat DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_donhangganday.DataSource = dt;

                    // giao diện bảng
                    dataGridView_donhangganday.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dataGridView_donhangganday.AllowUserToAddRows = false;

                    dataGridView_donhangganday.ReadOnly = true;

                    dataGridView_donhangganday.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    dataGridView_donhangganday.ColumnHeadersDefaultCellStyle.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);

                    dataGridView_donhangganday.DefaultCellStyle.Font =
                        new Font("Segoe UI", 10);

                    dataGridView_donhangganday.RowTemplate.Height = 35;

                    // format tiền
                    dataGridView_donhangganday.Columns["Tổng tiền"]
                        .DefaultCellStyle.Format = "N0";

                    // format ngày giờ
                    dataGridView_donhangganday.Columns["Thời gian đặt"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load đơn đặt hàng NCC: " + ex.Message);
            }
        }

        private void GuiEmailNCC(
    string emailNCC,
    string noiDung)
        {
            try
            {
                MailMessage mail =
                    new MailMessage();

                mail.From =
                    new MailAddress(
                        "le716961@gmail.com",
                        "Cửa hàng Nông Sản OCOP Thái Bình");

                mail.To.Add(emailNCC);

                mail.Subject =
                    "ĐƠN ĐẶT HÀNG NÔNG SẢN";

                mail.Body = noiDung;

                mail.IsBodyHtml = true;

                // hỗ trợ tiếng Việt
                mail.BodyEncoding = Encoding.UTF8;

                mail.SubjectEncoding = Encoding.UTF8;

                SmtpClient smtp =
                    new SmtpClient("smtp.gmail.com");

                smtp.Port = 587;

                smtp.Credentials =
                    new NetworkCredential(
                        "le716961@gmail.com",
                        "iqub quly qaft wbbk");

                smtp.EnableSsl = true;

                smtp.Send(mail);

                MessageBox.Show(
                    "Gửi email thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadComboNCC()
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

                cbo_ncc.DataSource = dt;

                cbo_ncc.DisplayMember = "TenNCC";

                cbo_ncc.ValueMember = "MaNCC";
            }
        }

        public void LoadLoaiSPTheoNCC()
        {
            if (cbo_ncc.SelectedValue == null)
                return;

            if (cbo_ncc.SelectedValue is DataRowView)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT DISTINCT
    pl.MaPhanLoai,
    pl.TenPhanLoai
FROM SanPham sp
INNER JOIN PhanLoaiSanPham pl
ON sp.MaPhanLoai = pl.MaPhanLoai
WHERE sp.MaNCC = @MaNCC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@MaNCC",
                    cbo_ncc.SelectedValue);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                cbo_loai_sp.DataSource = dt;

                cbo_loai_sp.DisplayMember = "TenPhanLoai";

                cbo_loai_sp.ValueMember = "MaPhanLoai";
            }
        }

        private void cbo_loai_sp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_loai_sp.SelectedValue == null)
                return;

            if (cbo_loai_sp.SelectedValue is DataRowView)
                return;

            if (cbo_ncc.SelectedValue == null)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT
    MaSanPham,
    TenSanPham
FROM SanPham
WHERE MaPhanLoai = @maLoai
AND MaNCC = @MaNCC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@maLoai",
                    cbo_loai_sp.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@MaNCC",
                    cbo_ncc.SelectedValue);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbo_sanpham.DataSource = dt;

                cbo_sanpham.DisplayMember = "TenSanPham";

                cbo_sanpham.ValueMember = "MaSanPham";
            }
        }

        private void cbo_sanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_sanpham.SelectedValue == null)
                return;
            // tránh lỗi DataRowView
            if (cbo_sanpham.SelectedValue is DataRowView)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT GiaBan, DonViTinh
FROM SanPham
WHERE MaSanPham = @maSP";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@maSP",
                    cbo_sanpham.SelectedValue);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                if (rd.Read())
                {
                    txt_dongia.Text =
                        Convert.ToDecimal(rd["GiaBan"])
                        .ToString();

                    txt_donvitinh.Text =
                rd["DonViTinh"].ToString();
                }
            }
        }

        private void btn_themds_Click(object sender, EventArgs e)
        {
            string maSP =
       cbo_sanpham.SelectedValue.ToString();

            string tenSP =
                cbo_sanpham.Text;

            string donVi =
                txt_donvitinh.Text;

            int soLuong =
                (int)NumericUpDown_soluong.Value;

            decimal donGia =
                Convert.ToDecimal(txt_dongia.Text);

            decimal thanhTien =
                soLuong * donGia;
            foreach (DataGridViewRow row in dataGridView_spdachon.Rows)
            {
                if (row.Cells["col_masp"].Value != null &&
                    row.Cells["col_masp"].Value.ToString() == maSP)
                {
                    MessageBox.Show("Sản phẩm đã tồn tại!");
                    return;
                }
            }
            dataGridView_spdachon.Rows.Add(
                maSP,
                tenSP,
                donVi,
                soLuong,
                donGia,
                thanhTien);

            TinhTongTien();
        }
        public void TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row
                in dataGridView_spdachon.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["col_thanhtien"].Value == null)
                    continue;
                tong +=
                    Convert.ToDecimal(
                        row.Cells["col_thanhtien"].Value);
            }

            lbl_tongtien.Text =
                tong.ToString("N0") + " VNĐ";
        }

        public void ResetFormDatHang()
        {
            // reset combobox sản phẩm
            if (cbo_sanpham.Items.Count > 0)
                cbo_sanpham.SelectedIndex = -1;

            // reset số lượng
            NumericUpDown_soluong.Value = 1;

            // reset textbox
            txt_donvitinh.Clear();

            txt_dongia.Clear();

            txt_ghichu.Clear();

            // xóa datagridview
            dataGridView_spdachon.Rows.Clear();

            // reset tổng tiền
            lbl_tongtien.Text = "0 VNĐ";
        }

        private void dataGridView_spdachon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex ==
        dataGridView_spdachon.Columns["Xoa"].Index
        && e.RowIndex >= 0)
            {
                dataGridView_spdachon.Rows.RemoveAt(e.RowIndex);

                TinhTongTien();
            }
        }
        public string TaoMaDonNhap()
        {
            return "DN" +
                DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void btn_guidonhang_Click(object sender, EventArgs e)
        {
            if (dataGridView_spdachon.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng thêm sản phẩm!");

                return;
            }
            try
            {
                string maDon =
                    TaoMaDonNhap();

                string maNCC =
                    cbo_ncc.SelectedValue.ToString();

                decimal tongTien = 0;

                foreach (DataGridViewRow row
                    in dataGridView_spdachon.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells["col_thanhtien"].Value == null)
                        continue;
                    tongTien += Convert.ToDecimal(
                        row.Cells["col_thanhtien"].Value);
                }

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlTransaction tran =
                        conn.BeginTransaction();

                    try
                    {
                        // lưu đơn
                        string sqlDon = @"
INSERT INTO DonDatHangNCC
(
    MaDonNhap,
    MaNCC,
    SoDienThoai,
    NgayDat,
    TongTien,
    GhiChu,
    TrangThai
)
VALUES
(
    @MaDon,
    @MaNCC,
    @SDT,
    GETDATE(),
    @TongTien,
    @GhiChu,
    N'Đã gửi'
)";

                        SqlCommand cmdDon =
                            new SqlCommand(
                                sqlDon,
                                conn,
                                tran);

                        cmdDon.Parameters.AddWithValue(
                            "@MaDon",
                            maDon);

                        cmdDon.Parameters.AddWithValue(
                            "@MaNCC",
                            maNCC);

                        cmdDon.Parameters.AddWithValue(
                            "@SDT",
                            "0902222222");

                        cmdDon.Parameters.AddWithValue(
                            "@TongTien",
                            tongTien);

                        cmdDon.Parameters.AddWithValue(
                            "@GhiChu",
                            txt_ghichu.Text);

                        cmdDon.ExecuteNonQuery();

                        // lưu chi tiết
                        foreach (DataGridViewRow row
                            in dataGridView_spdachon.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            if (row.Cells["col_thanhtien"].Value == null)
                                continue;
                            string sqlCT = @"
INSERT INTO ChiTietDonDatHangNCC
(
    MaDonNhap,
    MaSanPham,
    SoLuong,
    DonGia,
    ThanhTien
)
VALUES
(
    @MaDon,
    @MaSP,
    @SoLuong,
    @DonGia,
    @ThanhTien
)";

                            SqlCommand cmdCT =
                                new SqlCommand(
                                    sqlCT,
                                    conn,
                                    tran);

                            cmdCT.Parameters.AddWithValue(
                                "@MaDon",
                                maDon);

                            cmdCT.Parameters.AddWithValue(
                                "@MaSP",
                                row.Cells["col_masp"].Value);

                            cmdCT.Parameters.AddWithValue(
                                "@SoLuong",
                                row.Cells["col_soluong"].Value);

                            cmdCT.Parameters.AddWithValue(
                                "@DonGia",
                                row.Cells["col_dongia"].Value);

                            cmdCT.Parameters.AddWithValue(
                                "@ThanhTien",
                                row.Cells["col_thanhtien"].Value);

                            cmdCT.ExecuteNonQuery();
                        }

                        tran.Commit();

                        MessageBox.Show(
                            "Đã lưu đơn hàng thành công!");

                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                string emailNCC = "";

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                        "SELECT Email FROM NhaCungCap WHERE MaNCC=@MaNCC";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaNCC",
                        maNCC);

                    emailNCC =
                        cmd.ExecuteScalar().ToString();
                }
                StringBuilder sb = new StringBuilder();

                sb.Append(@"
<html>
<head>
<style>
body{
    font-family:Segoe UI;
    background:#f4f6f9;
    padding:20px;
}

.container{
    max-width:800px;
    margin:auto;
    background:white;
    border-radius:12px;
    overflow:hidden;
    box-shadow:0 0 10px rgba(0,0,0,0.1);
}

.header{
    background:#2e7d32;
    color:white;
    padding:25px;
    text-align:center;
}

.header h1{
    margin:0;
    font-size:28px;
}

.info{
    padding:20px 30px;
    line-height:1.8;
    color:#333;
}

.title{
    font-size:22px;
    font-weight:bold;
    margin-bottom:15px;
    color:#2e7d32;
}

table{
    width:100%;
    border-collapse:collapse;
    margin-top:15px;
}

table th{
    background:#2e7d32;
    color:white;
    padding:12px;
    border:1px solid #ddd;
}

table td{
    padding:10px;
    border:1px solid #ddd;
    text-align:center;
}

.total{
    text-align:right;
    font-size:22px;
    font-weight:bold;
    color:red;
    margin-top:20px;
}

.footer{
    background:#f1f1f1;
    padding:20px;
    text-align:center;
    font-size:14px;
    color:#555;
    margin-top:20px;
}
</style>
</head>

<body>

<div class='container'>

<div class='header'>
    <h1>CỬA HÀNG NÔNG SẢN OCOP THÁI BÌNH</h1>
    <div>
        Địa chỉ: 227 đường Lê Quý Đôn, phường Thái Bình, tỉnh Hưng Yên
        <br/>
        SĐT: 0156478325
    </div>
</div>

<div class='info'>

<div class='title'>
    ĐƠN ĐẶT HÀNG NHÀ CUNG CẤP
</div>

<p>
<b>Mã đơn:</b> " + maDon + @" <br/>

<b>Ngày đặt:</b> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + @" <br/>

<b>Người đặt:</b> " + hoTen + @" <br/>

<b>Ghi chú:</b> " + txt_ghichu.Text + @"
</p>

<table>

<tr>
    <th>STT</th>
    <th>Tên sản phẩm</th>
    <th>Đơn vị</th>
    <th>Số lượng</th>
    <th>Đơn giá</th>
    <th>Thành tiền</th>
</tr>
");
                int stt = 1;

                foreach (DataGridViewRow row in dataGridView_spdachon.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    sb.Append(@"
<tr>
    <td>" + stt + @"</td>

    <td>" + row.Cells["col_tensp"].Value + @"</td>

    <td>" + row.Cells["col_donvi"].Value + @"</td>

    <td>" + row.Cells["col_soluong"].Value + @"</td>

    <td>" + Convert.ToDecimal(row.Cells["col_dongia"].Value)
                                    .ToString("N0") + @" VNĐ</td>

    <td>" + Convert.ToDecimal(row.Cells["col_thanhtien"].Value)
                                    .ToString("N0") + @" VNĐ</td>
</tr>
");

                    stt++;
                }
                sb.Append(@"
</table>

<div class='total'>
    Tổng tiền: " + tongTien.ToString("N0") + @" VNĐ
</div>

</div>

<div class='footer'>
    Xin cảm ơn quý nhà cung cấp đã hợp tác cùng<br/>
    <b>Cửa hàng Nông Sản OCOP Thái Bình</b>
</div>

</div>

</body>
</html>
");
                GuiEmailNCC(emailNCC, sb.ToString());
                LoadDonHangGanDay();

                DemDonDatHangThang();

                ResetFormDatHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }

        private void cbo_ncc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLoaiSPTheoNCC();

        }

        private void txt_timkiem_ncc_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string tuKhoa =
                        txt_timkiem_ncc.Text.Trim();

                    string sql = @"
SELECT
    MaNCC AS [Mã NCC],
    TenNCC AS [Tên nhà cung cấp],
    SoDienThoai AS [Số điện thoại],
    Email AS [Email],
    DiaChi AS [Địa chỉ],
    LoaiNongSan AS [Loại nông sản],
    TrangThai AS [Trạng thái]
FROM NhaCungCap
WHERE
    MaNCC LIKE @TuKhoa
    OR TenNCC LIKE @TuKhoa
    OR LoaiNongSan LIKE @TuKhoa
ORDER BY TenNCC ASC";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@TuKhoa",
                        "%" + tuKhoa + "%");

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dataGridView_dl_ncc.DataSource = dt;

                    // giữ giao diện đẹp sau khi tìm
                    dataGridView_dl_ncc.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dataGridView_dl_ncc.AllowUserToAddRows = false;

                    dataGridView_dl_ncc.ReadOnly = true;

                    dataGridView_dl_ncc.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm NCC: " + ex.Message);
            }
        }
    }
}

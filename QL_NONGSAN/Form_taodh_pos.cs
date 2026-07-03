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

namespace QL_NONGSAN
{
    public partial class Form_taodh_pos : Form
    {
        public Form_taodh_pos()
        {
            InitializeComponent();
        }
        string hoTenThuNgan;

        public Form_taodh_pos(string tenThuNgan)
        {
            InitializeComponent();

            TenThuNgan = tenThuNgan;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";
        public string TenThuNgan = "";
        private Panel TaoCardPOS(
    string tenSP,
    decimal gia,
    int soLuongTon,
    string donViTinh,
    string hinhAnh,
    string trangThai)
        {
            RoundedPanel card = new RoundedPanel();

            card.Width = 145;
            card.Height = 165;
            card.Cursor = Cursors.Hand;

            // =====================================
            // MÀU KHI HẾT HÀNG
            // =====================================
            bool hetHang = soLuongTon <= 0;
            bool sapHet = soLuongTon > 0 && soLuongTon <= 10;

            if (hetHang)
            {
                card.BackColor = Color.FromArgb(255, 235, 235);
            }
            else if (sapHet)
            {
                card.BackColor = Color.FromArgb(255, 248, 220);
            }
            else
            {
                card.BackColor = Color.White;
            }

            // =====================================
            // ẢNH
            // =====================================
            PictureBox pic = new PictureBox();

            pic.Width = 90;
            pic.Height = 70;

            pic.Location = new Point(25, 8);

            pic.SizeMode = PictureBoxSizeMode.Zoom;

            try
            {
                string fullPath =
                    Path.Combine(
                    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\",
                    hinhAnh);

                if (File.Exists(fullPath))
                {
                    pic.Image = Image.FromFile(fullPath);
                }
            }
            catch { }

            // =====================================
            // TÊN SẢN PHẨM
            // =====================================
            Label lblTen = new Label();

            lblTen.Text = tenSP;

            lblTen.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            lblTen.AutoSize = false;

            lblTen.Width = 130;

            lblTen.Height = 35;

            lblTen.Location = new Point(8, 82);

            lblTen.TextAlign = ContentAlignment.MiddleCenter;

            // =====================================
            // GIÁ
            // =====================================
            Label lblGia = new Label();

            lblGia.Text =
                gia.ToString("N0") + "đ/" + donViTinh;

            lblGia.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            lblGia.ForeColor =
                Color.FromArgb(26, 122, 53);

            lblGia.AutoSize = false;

            lblGia.Width = 130;

            lblGia.Location = new Point(8, 118);

            lblGia.TextAlign = ContentAlignment.MiddleCenter;

            // =====================================
            // TỒN KHO
            // =====================================
            Label lblTon = new Label();

            lblTon.Text = "Kho: " + soLuongTon;

            lblTon.Font =
                new Font("Segoe UI", 8);

            lblTon.ForeColor = Color.Gray;

            lblTon.AutoSize = false;

            lblTon.Width = 130;

            lblTon.Location = new Point(8, 140);

            lblTon.TextAlign = ContentAlignment.MiddleCenter;

            // =====================================
            // SẮP HẾT HÀNG
            // =====================================
            if (hetHang || sapHet)
            {
                Label lblCanhBao = new Label();

                lblCanhBao.Text = hetHang ? "HẾT HÀNG" : "SẮP HẾT";

                lblCanhBao.BackColor =
                    hetHang ? Color.Red : Color.Orange;

                lblCanhBao.ForeColor = Color.White;

                lblCanhBao.Font =
                    new Font("Segoe UI", 8, FontStyle.Bold);

                lblCanhBao.Width = 70;

                lblCanhBao.Height = 22;

                lblCanhBao.TextAlign =
                    ContentAlignment.MiddleCenter;

                lblCanhBao.Location =
                    new Point(35, 5);

                card.Controls.Add(lblCanhBao);
            }

            // =====================================
            // THÊM CONTROL
            // =====================================
            card.Controls.Add(pic);

            card.Controls.Add(lblTen);

            card.Controls.Add(lblGia);

            card.Controls.Add(lblTon);

            // =====================================
            // VIỀN ĐỎ KHI HẾT HÀNG
            // =====================================
            if (hetHang || sapHet)
            {
                Color mauVien =
                    hetHang ? Color.Red : Color.Orange;

                card.Paint += (s, e) =>
                {
                    ControlPaint.DrawBorder(
                        e.Graphics,
                        card.ClientRectangle,
                        mauVien,
                        2,
                        ButtonBorderStyle.Solid,
                        mauVien,
                        2,
                        ButtonBorderStyle.Solid,
                        mauVien,
                        2,
                        ButtonBorderStyle.Solid,
                        mauVien,
                        2,
                        ButtonBorderStyle.Solid);
                };
            }

            // =====================================
            // HOVER
            // =====================================
            card.MouseEnter += (s, e) =>
            {
                card.Top -= 3;
            };

            card.MouseLeave += (s, e) =>
            {
                card.Top += 3;
            };

            // CLICK SẢN PHẨM
            // CLICK SẢN PHẨM
            if (hetHang)
            {
                card.Cursor = Cursors.No;

                foreach (Control ctl in card.Controls)
                {
                    ctl.Cursor = Cursors.No;
                }
            }
            else
            {
                card.Cursor = Cursors.Hand;

                card.Click += (s, e) =>
                {
                    ThemSanPhamVaoHoaDon(
                        tenSP,
                        gia);
                };

                foreach (Control ctl in card.Controls)
                {
                    ctl.Cursor = Cursors.Hand;

                    ctl.Click += (s, e) =>
                    {
                        ThemSanPhamVaoHoaDon(
                            tenSP,
                            gia);
                    };
                }
            }
            return card;
        }

        private void ThemSanPhamVaoHoaDon(
    string tenSP,
    decimal gia)
        {
            // KIỂM TRA ĐÃ CÓ CHƯA
            foreach (DataGridViewRow row
                in datagrid_dl_hoadon.Rows)
            {
                if (row.Cells["col_tensp"].Value != null
                    &&
                    row.Cells["col_tensp"].Value.ToString()
                    == tenSP)
                {
                    int sl = Convert.ToInt32(
                        row.Cells["col_soluong"].Value);

                    sl++;

                    row.Cells["col_soluong"].Value = sl;

                    row.Cells["col_thanhtien"].Value =
                        sl * gia;

                    TinhTongTien();

                    return;
                }
            }

            // NẾU CHƯA CÓ → THÊM DÒNG MỚI
            datagrid_dl_hoadon.Rows.Add(
                tenSP,
                gia,
                1,
                gia);

            TinhTongTien();
        }


        private void LoadSanPhamPOS(
    string tukhoa = "",
    string phanLoai = "")
        {
            flp_sanpham_pos.Controls.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
        SELECT
            sp.MaSanPham,
            sp.TenSanPham,
            sp.GiaBan,
            sp.SoLuongTon,
            sp.DonViTinh,
            sp.HinhAnh,
            sp.TrangThai,
            pl.TenPhanLoai
        FROM SanPham sp
        INNER JOIN PhanLoaiSanPham pl
            ON sp.MaPhanLoai = pl.MaPhanLoai
        WHERE
        (
            sp.TenSanPham LIKE @tk
            OR sp.MaSanPham LIKE @tk
            OR pl.TenPhanLoai LIKE @tk
        )
        AND
        (
            @pl = ''
            OR pl.TenPhanLoai = @pl
        )
        ORDER BY sp.TenSanPham";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@tk", "%" + tukhoa + "%");

                cmd.Parameters.AddWithValue("@pl", phanLoai);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Panel card = TaoCardPOS(
                        reader["TenSanPham"].ToString(),

                        Convert.ToDecimal(reader["GiaBan"]),

                        Convert.ToInt32(reader["SoLuongTon"]),

                        reader["DonViTinh"].ToString(),

                        reader["HinhAnh"].ToString(),

                        reader["TrangThai"].ToString());

                    flp_sanpham_pos.Controls.Add(card);
                }

                reader.Close();
            }
        }
        decimal giamVoucher = 0;
        string maVoucherDangDung = "";












        private void Form_taodh_pos_Load(object sender, EventArgs e)
        {
            LoadSanPhamPOS();
            datagrid_dl_hoadon.Columns["col_gia"]
    .DefaultCellStyle.Format = "N0";

            datagrid_dl_hoadon.Columns["col_thanhtien"]
                .DefaultCellStyle.Format = "N0";
            lbl_tb_dlkh.Visible = false;
            // ẨN PANEL THANH TOÁN
            panel_thanhtoan_tienmat.Visible = false;
        }

        // TÌM KIẾM KHÁCH HÀNG THEO SỐ ĐIỆN THOẠI
        private void TimKhachHang()
        {
            string sdt = txt_timkiem_kh.Text.Trim();

            // Ẩn thông báo
            lbl_tb_dlkh.Visible = false;

            // Nếu chưa nhập
            if (sdt == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập số điện thoại khách hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    HoTen,
    SoDienThoai,
    DiaChi
FROM KhachHang
WHERE SoDienThoai = @sdt";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@sdt", sdt);

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    // =====================================
                    // TÌM THẤY KHÁCH HÀNG
                    // =====================================
                    if (reader.Read())
                    {
                        lbl_TenKH.Text =
                            reader["HoTen"].ToString();

                        lbl_sdt.Text =
                            reader["SoDienThoai"].ToString();

                        lbl_diachi.Text =
                            reader["DiaChi"].ToString();

                        lbl_tb_dlkh.Visible = false;
                    }
                    else
                    {
                        // =====================================
                        // KHÔNG CÓ DỮ LIỆU
                        // =====================================
                        lbl_TenKH.Text = "...";
                        lbl_sdt.Text = "...";
                        lbl_diachi.Text = "...";

                        lbl_tb_dlkh.Visible = true;

                        lbl_tb_dlkh.Text =
                            "Không tìm thấy khách hàng!";
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm khách hàng: " + ex.Message);
            }
        }

        public class RoundedPanel : Panel
        {
            private int cornerRadius = 14;

            [Browsable(true)]
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
            public int CornerRadius
            {
                get { return cornerRadius; }
                set
                {
                    cornerRadius = value;
                    Invalidate();
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(
                    0,
                    0,
                    Width - 1,
                    Height - 1);

                using (GraphicsPath path = GetRoundedRect(rect, CornerRadius))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    // Nền trắng
                    e.Graphics.FillPath(brush, path);

                    // Viền
                    using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 2.2f))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }

                    // Bo góc thật
                    this.Region = new Region(path);
                }
            }

            private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
            {
                GraphicsPath path = new GraphicsPath();

                path.AddArc(bounds.X, bounds.Y,
                    radius * 2, radius * 2, 180, 90);

                path.AddArc(bounds.Right - radius * 2,
                    bounds.Y,
                    radius * 2, radius * 2, 270, 90);

                path.AddArc(bounds.Right - radius * 2,
                    bounds.Bottom - radius * 2,
                    radius * 2, radius * 2, 0, 90);

                path.AddArc(bounds.X,
                    bounds.Bottom - radius * 2,
                    radius * 2, radius * 2, 90, 90);

                path.CloseFigure();

                return path;
            }
        }

        private void txt_timkiem_sp_TextChanged(object sender, EventArgs e)
        {
            LoadSanPhamPOS(txt_timkiem_sp.Text.Trim());
        }

        private void btn_tat_ca_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS();
        }

        private void btn_gao_bun_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Gạo - Bún");
        }

        private void btn_rau_cu_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Rau củ");
        }

        private void btn_thucpham_kho_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Thực phẩm khô");
        }

        private void btn_thucpham_tuoi_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Thực phẩm tươi");
        }

        private void btn_traicay_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Trái cây");
        }

        private void btn_hat_coffee_Click(object sender, EventArgs e)
        {
            LoadSanPhamPOS("", "Hạt - Coffee");
        }

        private void flp_sanpham_pos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in datagrid_dl_hoadon.Rows)
            {
                if (row.Cells["col_thanhtien"].Value != null)
                {
                    tong += Convert.ToDecimal(row.Cells["col_thanhtien"].Value);
                }
            }

            decimal vat = tong * 0.08m;

            decimal thanhTien = tong + vat - giamVoucher;

            if (thanhTien < 0) thanhTien = 0;

            lbl_tongcong.Text = tong.ToString("N0") + " đ";
            lbl_vat.Text = vat.ToString("N0") + " đ";
            lbl_thanhtien.Text = thanhTien.ToString("N0") + " đ";
        }
        private void datagrid_dl_hoadon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                datagrid_dl_hoadon.Rows.RemoveAt(e.RowIndex);

                TinhTongTien();
            }
        }

        private void txt_timkiem_kh_IconLeftClick(object sender, EventArgs e)
        {
            TimKhachHang();
        }
        public void HienThiThongTinKhachHang(
    string ten,
    string sdt,
    string diaChi)
        {
            lbl_TenKH.Text = ten;

            lbl_sdt.Text = sdt;

            lbl_diachi.Text = diaChi;
        }

        private void btn_them_kh_moi_Click(object sender, EventArgs e)
        {
            // RESET TÌM KIẾM KHÁCH HÀNG
            txt_timkiem_kh.Clear();

            lbl_tb_dlkh.Visible = false;

            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM THÊM KHÁCH HÀNG
            Form_luu_tt_kh_moi f =
                new Form_luu_tt_kh_moi(this);

            f.StartPosition = FormStartPosition.CenterScreen;
            // QUAN TRỌNG
            f.Owner = blur;

            f.ShowDialog();

            // Đóng lớp phủ khi tắt form
            blur.Close();
        }

        private void btn_tienmat_Click(object sender, EventArgs e)
        {
            // HIỆN PANEL THANH TOÁN
            panel_thanhtoan_tienmat.Visible = true;

            panel_thanhtoan_tienmat.BringToFront();
            // GÁN TỔNG TIỀN
            lbl_thanhtien_sotien.Text =
                lbl_thanhtien.Text;

            // RESET
            txt_tienkhachdua.Clear();

            lbl_tienthua.Text = "0 đ";
        }
        private void NhapSo(string so)
        {
            txt_tienkhachdua.Text += so;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            NhapSo("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            NhapSo("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            NhapSo("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            NhapSo("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            NhapSo("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            NhapSo("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            NhapSo("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            NhapSo("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            NhapSo("9");
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            NhapSo("0");
        }

        private void btn_cach_Click(object sender, EventArgs e)
        {
            NhapSo("000");
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (txt_tienkhachdua.Text.Length > 0)
            {
                txt_tienkhachdua.Text =
                    txt_tienkhachdua.Text.Remove(
                        txt_tienkhachdua.Text.Length - 1);
            }
        }

        private void lbl_tienthua_Click(object sender, EventArgs e)
        {
            try
            {
                decimal tongTien =
                    Convert.ToDecimal(
                        lbl_thanhtien_sotien.Text
                        .Replace("đ", "")
                        .Replace(",", "")
                        .Trim());

                decimal tienKhach = 0;

                decimal.TryParse(
                    txt_tienkhachdua.Text,
                    out tienKhach);

                decimal tienThua =
                    tienKhach - tongTien;

                if (tienThua < 0)
                {
                    lbl_tienthua.ForeColor =
                        Color.Red;

                    lbl_tienthua.Text =
                        "Chưa đủ";
                }
                else
                {
                    lbl_tienthua.ForeColor =
                        Color.Green;

                    lbl_tienthua.Text =
                        tienThua.ToString("N0") + " đ";
                }
            }
            catch
            {
                lbl_tienthua.Text = "0 đ";
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            panel_thanhtoan_tienmat.Visible = false;

            txt_tienkhachdua.Clear();

            lbl_tienthua.Text = "0 đ";
        }

        string duongDanAnhHD = "";
        private void btn_hoantattt_inhd_Click(object sender, EventArgs e)
        {
            if (datagrid_dl_hoadon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm!");
                return;
            }



            decimal tongTien =
                Convert.ToDecimal(
                    lbl_thanhtien_sotien.Text
                    .Replace("đ", "")
                    .Replace(",", "")
                    .Trim());

            decimal tienKhachDua =
                Convert.ToDecimal(txt_tienkhachdua.Text);

            decimal tienThua =
                Convert.ToDecimal(lbl_tienthua.Text
                .Replace("đ", "")
                .Replace(",", "")
                .Trim());

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlTransaction tran =
                        conn.BeginTransaction();

                    try
                    {
                        // =====================================
                        // LƯU HÓA ĐƠN
                        // =====================================
                        string sqlHD = @"
INSERT INTO HoaDon
(
    SoDienThoaiKhachHang,
    TongTien,
    LoaiHoaDon,
    PhuongThucThanhToan,
    TrangThai,
    TienKhachDua,
    TienThua
)
VALUES
(
    @sdt,
    @tongtien,
    N'Offline',
    N'Tiền mặt',
    N'Đã thanh toán',
    @tienkhachdua,
    @tienthua
)

SELECT SCOPE_IDENTITY();
";
                        SqlCommand cmdHD =
    new SqlCommand(sqlHD, conn, tran);



                        cmdHD.Parameters.AddWithValue(
                            "@sdt",
                            lbl_sdt.Text == "..."
                            ? (object)DBNull.Value
                            : lbl_sdt.Text);

                        cmdHD.Parameters.AddWithValue(
                            "@tongtien",
                            tongTien);

                        cmdHD.Parameters.AddWithValue(
                            "@tienkhachdua",
                            tienKhachDua);

                        cmdHD.Parameters.AddWithValue(
                            "@tienthua",
                            tienThua);


                        int mahd = Convert.ToInt32(cmdHD.ExecuteScalar());
                        int diemCong = (int)(tongTien / 10000);

                        if (lbl_sdt.Text != "..." && !string.IsNullOrEmpty(lbl_sdt.Text))
                        {
                            string sql = @"
    UPDATE KhachHang
    SET DiemTichLuy = ISNULL(DiemTichLuy,0) + @DiemCong
    WHERE SoDienThoai = @SoDienThoai";

                            SqlCommand cmd = new SqlCommand(sql, conn, tran);

                            cmd.Parameters.AddWithValue("@DiemCong", diemCong);
                            cmd.Parameters.AddWithValue("@SoDienThoai", lbl_sdt.Text);

                            cmd.ExecuteNonQuery();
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
                                new SqlCommand(sqlLS, conn, tran);

                            cmdLS.Parameters.AddWithValue(
                                "@SDT",
                                lbl_sdt.Text);

                            cmdLS.Parameters.AddWithValue(
                                "@SoDiem",
                                diemCong);

                            cmdLS.Parameters.AddWithValue(
                                "@LyDo",
                                "\n Cộng điểm từ hóa đơn HD" + mahd);

                            cmdLS.ExecuteNonQuery();
                        }
                        // =====================================
                        // DATA TABLE CHO FORM HÓA ĐƠN
                        // =====================================
                        DataTable dt = new DataTable();

                        dt.Columns.Add("MaSP");
                        dt.Columns.Add("TenSP");
                        dt.Columns.Add("SoLuong");
                        dt.Columns.Add("DonGia");
                        dt.Columns.Add("ThanhTien");

                        // =====================================
                        // CHI TIẾT HÓA ĐƠN
                        // =====================================
                        foreach (DataGridViewRow row
                            in datagrid_dl_hoadon.Rows)
                        {
                            if (row.Cells["col_tensp"].Value == null)
                                continue;

                            string tenSP =
                                row.Cells["col_tensp"]
                                .Value.ToString();

                            int sl =
                                Convert.ToInt32(
                                    row.Cells["col_soluong"].Value);

                            decimal dongia =
                                Convert.ToDecimal(
                                    row.Cells["col_gia"].Value);

                            decimal thanhtien =
                                Convert.ToDecimal(
                                    row.Cells["col_thanhtien"].Value);

                            // LẤY MÃ SP
                            string sqlLayMa = @"
SELECT MaSanPham
FROM SanPham
WHERE TenSanPham = @ten";

                            SqlCommand cmdLayMa =
                                new SqlCommand(sqlLayMa, conn, tran);

                            cmdLayMa.Parameters.AddWithValue(
                                "@ten",
                                tenSP);

                            string maSP =
                                cmdLayMa.ExecuteScalar().ToString();

                            // INSERT CHI TIẾT
                            string sqlCT = @"
INSERT INTO ChiTietHoaDon
(
    MaHoaDon,
    MaSanPham,
    SoLuong,
    DonGia,
    ThanhTien
)
VALUES
(
    @mahd,
    @masp,
    @sl,
    @dongia,
    @thanhtien
)";

                            SqlCommand cmdCT =
                                new SqlCommand(sqlCT, conn, tran);

                            cmdCT.Parameters.AddWithValue("@mahd", mahd);

                            cmdCT.Parameters.AddWithValue("@masp", maSP);

                            cmdCT.Parameters.AddWithValue("@sl", sl);

                            cmdCT.Parameters.AddWithValue("@dongia", dongia);

                            cmdCT.Parameters.AddWithValue("@thanhtien", thanhtien);

                            cmdCT.ExecuteNonQuery();

                            // =====================================
                            // TRỪ TỒN KHO
                            // =====================================
                            string sqlTon = @"
UPDATE SanPham
SET SoLuongTon = SoLuongTon - @sl
WHERE MaSanPham = @masp";

                            SqlCommand cmdTon =
                                new SqlCommand(sqlTon, conn, tran);

                            cmdTon.Parameters.AddWithValue("@sl", sl);

                            cmdTon.Parameters.AddWithValue("@masp", maSP);

                            cmdTon.ExecuteNonQuery();

                            // thêm vào datatable
                            dt.Rows.Add(
                                maSP,
                                tenSP,
                                sl,
                                dongia,
                                thanhtien);
                        }

                        tran.Commit();

                        if (!string.IsNullOrEmpty(maVoucherDangDung))
                        {
                            string sqlVoucher = @"
UPDATE VoucherKhachHang
SET DaSuDung = 1
WHERE MaVoucherCaNhan = @MaVoucher";

                            SqlCommand cmdVoucher =
                                new SqlCommand(sqlVoucher, conn);

                            cmdVoucher.Parameters.AddWithValue(
                                "@MaVoucher",
                                maVoucherDangDung);

                            cmdVoucher.ExecuteNonQuery();
                        }
                        LoadSanPhamPOS();
                        // =====================================
                        // MỞ FORM HÓA ĐƠN
                        // =====================================


                        Form_hoadon_dc_in f =
                            new Form_hoadon_dc_in();
                        f.PhuongThucThanhToan = "TIENMAT";
                        f.MaHD = "HD" + mahd.ToString("0000");

                        f.TenThuNgan = TenThuNgan;
                        f.TenKH = lbl_TenKH.Text;

                        f.SDT = lbl_sdt.Text;

                        f.DiaChi = lbl_diachi.Text;

                        f.TongTienHang =
                            Convert.ToDecimal(
                                lbl_tongcong.Text
                                .Replace("đ", "")
                                .Replace(",", "")
                                .Trim());

                        f.TienThue =
                            Convert.ToDecimal(
                                lbl_vat.Text
                                .Replace("đ", "")
                                .Replace(",", "")
                                .Trim());

                        f.TongThanhToan = tongTien;

                        f.TienKhachDua = tienKhachDua;

                        f.TienThua = tienThua;

                        f.dtHoaDon = dt;
                        f.VoucherGiam = giamVoucher;
                        //// LOAD FORM ẨN
                        //f.Show();

                        //// CHỜ FORM RENDER
                        //Application.DoEvents();

                        //// LƯU ẢNH HÓA ĐƠN
                        //f.LuuAnhHoaDon();

                        //// ĐÓNG FORM NGAY
                        //f.Close();
                        f.Show();
                        Application.DoEvents();

                        // LƯU ẢNH VÀ LẤY ĐƯỜNG DẪN
                        string path = f.LuuAnhHoaDon();
                        f.Close();

                        if (!string.IsNullOrEmpty(path))
                        {
                            string sqlUpdate = "UPDATE HoaDon SET DuongDanAnhHoaDon = @path WHERE MaHoaDon = @mahd";
                            using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@path", path);
                                cmdUpdate.Parameters.AddWithValue("@mahd", mahd);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        // RESET KHÁCH HÀNG
                        txt_timkiem_kh.Clear();

                        lbl_TenKH.Text = "...";

                        lbl_sdt.Text = "...";

                        lbl_diachi.Text = "...";


                        MessageBox.Show(
     "Thanh toán thành công!",
     "Thông báo",
     MessageBoxButtons.OK,
     MessageBoxIcon.Information);

                        // RESET
                        datagrid_dl_hoadon.Rows.Clear();
                        giamVoucher = 0;
                        maVoucherDangDung = "";

                        txt_nhap_ma_voucher.Clear();

                        lbl_sotiengiam_cuavoucher.Text = "0 đ";
                        TinhTongTien();

                        panel_thanhtoan_tienmat.Visible = false;


                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();

                        MessageBox.Show(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_ck_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM QR
            Form_QR_VNPAY f =
                new Form_QR_VNPAY();

            f.StartPosition =
                FormStartPosition.CenterScreen;

            // QUAN TRỌNG
            f.Owner = blur;

            f.ShowDialog();

            // ĐÓNG NỀN MỜ
            blur.Close();
        }

        private void btn_inhoadon_Click(object sender, EventArgs e)
        {
            if (datagrid_dl_hoadon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm!");
                return;
            }

            decimal tongTien =
                Convert.ToDecimal(
                    lbl_thanhtien.Text
                    .Replace("đ", "")
                    .Replace(",", "")
                    .Trim());

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlTransaction tran =
                        conn.BeginTransaction();

                    try
                    {
                        // =====================================
                        // LƯU HÓA ĐƠN
                        // =====================================
                        string sqlHD = @"
INSERT INTO HoaDon
(
    SoDienThoaiKhachHang,
    TongTien,
    LoaiHoaDon,
    PhuongThucThanhToan,
    TrangThai
    
)
VALUES
(
    @sdt,
    @tongtien,
    N'Offline',
    N'Chuyển khoản',
    N'Đã thanh toán'
    
)

SELECT SCOPE_IDENTITY();
";

                        SqlCommand cmdHD =
                            new SqlCommand(sqlHD, conn, tran);

                        cmdHD.Parameters.AddWithValue(
                            "@sdt",
                            lbl_sdt.Text == "..."
                            ? (object)DBNull.Value
                            : lbl_sdt.Text);

                        cmdHD.Parameters.AddWithValue(
                            "@tongtien",
                            tongTien);

                        int mahd =
                            Convert.ToInt32(
                                cmdHD.ExecuteScalar());
                        // CỘNG ĐIỂM TÍCH LŨY
                        int diemCong = (int)(tongTien / 10000);

                        if (lbl_sdt.Text != "..." &&
                            !string.IsNullOrEmpty(lbl_sdt.Text))
                        {
                            string sqlDiem = @"
    UPDATE KhachHang
    SET DiemTichLuy = ISNULL(DiemTichLuy,0) + @DiemCong
    WHERE SoDienThoai = @SoDienThoai";

                            SqlCommand cmdDiem =
                                new SqlCommand(sqlDiem, conn, tran);

                            cmdDiem.Parameters.AddWithValue(
                                "@DiemCong",
                                diemCong);

                            cmdDiem.Parameters.AddWithValue(
                                "@SoDienThoai",
                                lbl_sdt.Text);

                            cmdDiem.ExecuteNonQuery();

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
                                new SqlCommand(sqlLS, conn, tran);

                            cmdLS.Parameters.AddWithValue(
                                "@SDT",
                                lbl_sdt.Text);

                            cmdLS.Parameters.AddWithValue(
                                "@SoDiem",
                                diemCong);

                            cmdLS.Parameters.AddWithValue(
                                "@LyDo",
                                " \n Cộng điểm từ hóa đơn HD" + mahd);

                            cmdLS.ExecuteNonQuery();
                        }
                        // =====================================
                        // DATA TABLE
                        // =====================================
                        DataTable dt = new DataTable();

                        dt.Columns.Add("MaSP");
                        dt.Columns.Add("TenSP");
                        dt.Columns.Add("SoLuong");
                        dt.Columns.Add("DonGia");
                        dt.Columns.Add("ThanhTien");

                        // =====================================
                        // CHI TIẾT HÓA ĐƠN
                        // =====================================
                        foreach (DataGridViewRow row
                            in datagrid_dl_hoadon.Rows)
                        {
                            if (row.Cells["col_tensp"].Value == null)
                                continue;

                            string tenSP =
                                row.Cells["col_tensp"]
                                .Value.ToString();

                            int sl =
                                Convert.ToInt32(
                                    row.Cells["col_soluong"].Value);

                            decimal dongia =
                                Convert.ToDecimal(
                                    row.Cells["col_gia"].Value);

                            decimal thanhtien =
                                Convert.ToDecimal(
                                    row.Cells["col_thanhtien"].Value);

                            // LẤY MÃ SP
                            string sqlLayMa = @"
SELECT MaSanPham
FROM SanPham
WHERE TenSanPham = @ten";

                            SqlCommand cmdLayMa =
                                new SqlCommand(sqlLayMa, conn, tran);

                            cmdLayMa.Parameters.AddWithValue(
                                "@ten",
                                tenSP);

                            string maSP =
                                cmdLayMa.ExecuteScalar().ToString();

                            // INSERT CHI TIẾT
                            string sqlCT = @"
INSERT INTO ChiTietHoaDon
(
    MaHoaDon,
    MaSanPham,
    SoLuong,
    DonGia,
    ThanhTien
)
VALUES
(
    @mahd,
    @masp,
    @sl,
    @dongia,
    @thanhtien
)";

                            SqlCommand cmdCT =
                                new SqlCommand(sqlCT, conn, tran);

                            cmdCT.Parameters.AddWithValue("@mahd", mahd);

                            cmdCT.Parameters.AddWithValue("@masp", maSP);

                            cmdCT.Parameters.AddWithValue("@sl", sl);

                            cmdCT.Parameters.AddWithValue("@dongia", dongia);

                            cmdCT.Parameters.AddWithValue("@thanhtien", thanhtien);

                            cmdCT.ExecuteNonQuery();

                            // =====================================
                            // TRỪ TỒN KHO
                            // =====================================
                            string sqlTon = @"
UPDATE SanPham
SET SoLuongTon = SoLuongTon - @sl
WHERE MaSanPham = @masp";

                            SqlCommand cmdTon =
                                new SqlCommand(sqlTon, conn, tran);

                            cmdTon.Parameters.AddWithValue("@sl", sl);

                            cmdTon.Parameters.AddWithValue("@masp", maSP);

                            cmdTon.ExecuteNonQuery();

                            // THÊM VÀO DATATABLE
                            dt.Rows.Add(
                                maSP,
                                tenSP,
                                sl,
                                dongia,
                                thanhtien);
                        }

                        tran.Commit();
                        if (!string.IsNullOrEmpty(maVoucherDangDung))
                        {
                            string sqlVoucher = @"
UPDATE VoucherKhachHang
SET DaSuDung = 1
WHERE MaVoucherCaNhan = @MaVoucher";

                            SqlCommand cmdVoucher =
                                new SqlCommand(sqlVoucher, conn);

                            cmdVoucher.Parameters.AddWithValue(
                                "@MaVoucher",
                                maVoucherDangDung);

                            cmdVoucher.ExecuteNonQuery();
                        }
                        LoadSanPhamPOS();
                        // =====================================
                        // FORM HÓA ĐƠN
                        // =====================================
                        Form_hoadon_dc_in f =
                            new Form_hoadon_dc_in();

                        f.MaHD = "HD" + mahd.ToString("0000");

                        f.TenThuNgan = TenThuNgan;

                        f.TenKH = lbl_TenKH.Text;

                        f.SDT = lbl_sdt.Text;

                        f.DiaChi = lbl_diachi.Text;

                        f.TongTienHang =
                            Convert.ToDecimal(
                                lbl_tongcong.Text
                                .Replace("đ", "")
                                .Replace(",", "")
                                .Trim());

                        f.TienThue =
                            Convert.ToDecimal(
                                lbl_vat.Text
                                .Replace("đ", "")
                                .Replace(",", "")
                                .Trim());
                        f.VoucherGiam = giamVoucher;
                        f.TongThanhToan = tongTien;

                        // QUAN TRỌNG
                        f.TienKhachDua = tongTien;

                        f.TienThua = 0;

                        f.TienChuyenKhoan = tongTien;

                        // GÁN KIỂU THANH TOÁN
                        f.LaChuyenKhoan = true;

                        f.dtHoaDon = dt;

                        f.Show();

                        Application.DoEvents();

                        f.LuuAnhHoaDon();

                        //f.Close();
                        // LƯU ẢNH VÀ LẤY ĐƯỜNG DẪN
                        string path = f.LuuAnhHoaDon();
                        f.Close();

                        if (!string.IsNullOrEmpty(path))
                        {
                            string sqlUpdate = "UPDATE HoaDon SET DuongDanAnhHoaDon = @path WHERE MaHoaDon = @mahd";
                            using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@path", path);
                                cmdUpdate.Parameters.AddWithValue("@mahd", mahd);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        // RESET
                        datagrid_dl_hoadon.Rows.Clear();
                        giamVoucher = 0;
                        maVoucherDangDung = "";

                        txt_nhap_ma_voucher.Clear();

                        lbl_sotiengiam_cuavoucher.Text = "0 đ";
                        txt_timkiem_kh.Clear();

                        lbl_TenKH.Text = "...";

                        lbl_sdt.Text = "...";

                        lbl_diachi.Text = "...";

                        TinhTongTien();

                        MessageBox.Show(
                            "Thanh toán chuyển khoản thành công!Đang in hóa đơn.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();

                        MessageBox.Show(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btn_thoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }



        private void TinhVoucher()
        {
            string ma = txt_nhap_ma_voucher.Text.Trim();

            giamVoucher = 0;
            lbl_sotiengiam_cuavoucher.Text = "0 đ";

            if (string.IsNullOrEmpty(ma))
            {
                TinhTongTien();
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    V.GiaTriGiam
FROM VoucherKhachHang VKH
INNER JOIN Voucher V
    ON VKH.MaVoucher = V.MaVoucher
WHERE
    VKH.MaVoucherCaNhan = @MaVoucher
    AND VKH.DaSuDung = 0
    AND V.TrangThai = N'Hoạt động'
    AND GETDATE() BETWEEN V.NgayBatDau AND V.NgayKetThuc";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaVoucher",
                        ma);

                    object result =
                        cmd.ExecuteScalar();

                    if (result != null)
                    {
                        giamVoucher =
                            Convert.ToDecimal(result);
                        maVoucherDangDung = ma; // lưu voucher đang dùng
                        lbl_sotiengiam_cuavoucher.Text =
                           "-" + giamVoucher.ToString("N0") + " đ";
                    }
                    else
                    {
                        maVoucherDangDung = "";
                        MessageBox.Show(
                            "Voucher không hợp lệ, đã sử dụng hoặc đã hết hạn!");

                        giamVoucher = 0;

                        lbl_sotiengiam_cuavoucher.Text =
                            "0 đ";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            TinhTongTien();
        }

        private void txt_nhap_ma_voucher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TinhVoucher();
            }
        }
    }
}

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
    public partial class Form_thanhtoan_donhang_online : Form
    {
        public Form_thanhtoan_donhang_online(string ten, string sdt, string anh)
        {
            InitializeComponent();

            tenKH = ten;
            sdtKH = sdt;
            anhDaiDien = anh;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";
        string sdtKH;
        string tenKH;
        string anhDaiDien;
        const decimal PHI_SHIP = 20000;

        class DonHangItem
        {
            public string MaSP { get; set; }

            public string TenSP { get; set; }

            public string HinhAnh { get; set; }

            public int SoLuong { get; set; }

            public decimal DonGia { get; set; }
        }
        private void LoadThongTinThanhToan()
        {
            flowLayoutPanel_tt_donhang.Controls.Clear();

            txt_hoten.Text = tenKH;
            txt_sdt.Text = sdtKH;

            decimal tongTien = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // lấy địa chỉ khách hàng
                SqlCommand cmdKH = new SqlCommand(@"
SELECT DiaChi
FROM KhachHang
WHERE SoDienThoai = @sdt", conn);

                cmdKH.Parameters.AddWithValue("@sdt", sdtKH);

                object dc = cmdKH.ExecuteScalar();

                if (dc != null)
                {
                    txt_dc.Text = dc.ToString();
                }

                // lấy giỏ hàng
                string sql = @"
SELECT sp.MaSanPham,
       sp.TenSanPham,
       sp.HinhAnh,
       ct.SoLuong,
       ct.DonGia
FROM ChiTietGioHang ct
JOIN GioHang gh ON ct.MaGioHang = gh.MaGioHang
JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
WHERE gh.SoDienThoaiKhachHang = @sdt
      AND sp.SoLuongTon > 0";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sdt", sdtKH);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DonHangItem item = new DonHangItem()
                    {
                        MaSP = dr["MaSanPham"].ToString(),
                        TenSP = dr["TenSanPham"].ToString(),
                        HinhAnh = dr["HinhAnh"].ToString(),
                        SoLuong = Convert.ToInt32(dr["SoLuong"]),
                        DonGia = Convert.ToDecimal(dr["DonGia"])
                    };

                    Panel pnl = new Panel();

                    pnl.Width = flowLayoutPanel_tt_donhang.Width - 30;
                    pnl.Height = 90;

                    pnl.BackColor = Color.White;
                    pnl.Margin = new Padding(5);

                    // ảnh
                    PictureBox pic = new PictureBox();

                    pic.Width = 70;
                    pic.Height = 70;

                    pic.Location = new Point(10, 10);

                    pic.SizeMode = PictureBoxSizeMode.StretchImage;

                    try
                    {
                        string fullPath = Path.Combine(
                            @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\",
                            item.HinhAnh);

                        if (File.Exists(fullPath))
                        {
                            pic.Image = Image.FromFile(fullPath);
                        }
                    }
                    catch { }

                    // tên
                    Label lblTen = new Label();

                    lblTen.Text = item.TenSP;

                    lblTen.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    lblTen.Location = new Point(95, 10);

                    lblTen.Width = 250;

                    // số lượng
                    Label lblSL = new Label();

                    lblSL.Text = "x" + item.SoLuong;

                    lblSL.Font = new Font("Segoe UI", 10);

                    lblSL.Location = new Point(95, 40);

                    lblSL.AutoSize = true;

                    // giá
                    Label lblGia = new Label();

                    lblGia.Text =
                        (item.DonGia * item.SoLuong).ToString("N0") + " đ";

                    lblGia.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);

                    lblGia.ForeColor = Color.Green;

                    lblGia.Location = new Point(350, 30);

                    lblGia.AutoSize = true;

                    pnl.Controls.Add(pic);
                    pnl.Controls.Add(lblTen);
                    pnl.Controls.Add(lblSL);
                    pnl.Controls.Add(lblGia);

                    flowLayoutPanel_tt_donhang.Controls.Add(pnl);

                    tongTien += item.DonGia * item.SoLuong;
                }
            }

            lbl_tonggia_sp.Text = tongTien.ToString("N0") + " đ";

            lbl_phivanchuyen.Text = PHI_SHIP.ToString("N0") + " đ";

            lbl_tong_thanhtien.Text =
                (tongTien + PHI_SHIP).ToString("N0") + " đ";
        }




        private void Form_thanhtoan_donhang_online_Load(object sender, EventArgs e)
        {
            LoadThongTinThanhToan();

            flowLayoutPanel_tt_donhang.WrapContents = false;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_dathang_ngay_thanhtoan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // tạo mã đơn hàng
                    // tạo mã đơn hàng không trùng
                    string maDH = "";

                    bool daTonTai = true;

                    while (daTonTai)
                    {
                        Random rd = new Random();

                        maDH = "DH" +
                               DateTime.Now.ToString("yyMMddHHmmssfff") +
                               rd.Next(10, 99).ToString();

                        SqlCommand cmdCheck = new SqlCommand(
                            "SELECT COUNT(*) FROM DonHangOnline WHERE MaDonHang = @ma",
                            conn, tran);

                        cmdCheck.Parameters.AddWithValue("@ma", maDH);

                        int count = (int)cmdCheck.ExecuteScalar();

                        daTonTai = count > 0;
                    }

                    decimal tongTienHang = 0;

                    // tính tổng tiền
                    SqlCommand cmdTong = new SqlCommand(@"
SELECT SUM(ct.SoLuong * ct.DonGia)
FROM ChiTietGioHang ct
JOIN GioHang gh ON ct.MaGioHang = gh.MaGioHang
JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
WHERE gh.SoDienThoaiKhachHang = @sdt
      AND sp.SoLuongTon > 0",
                        conn, tran);

                    cmdTong.Parameters.AddWithValue("@sdt", sdtKH);

                    object kq = cmdTong.ExecuteScalar();

                    tongTienHang = Convert.ToDecimal(kq);

                    decimal tongThanhToan =
                        tongTienHang + PHI_SHIP;

                    // insert đơn hàng
                    SqlCommand cmdDH = new SqlCommand(@"
INSERT INTO DonHangOnline
(
    MaDonHang,
    SoDienThoaiKhachHang,
    NgayDat,
    TongTienHang,
    PhiVanChuyen,
    TongThanhToan,
    DiaChiGiaoHang,
    PhuongThucThanhToan,
    TrangThai
)
VALUES
(
    @madon,
    @sdt,
    GETDATE(),
    @tonghang,
    @ship,
    @tongtt,
    @diachi,
    N'COD',
    N'Chờ xác nhận'
)", conn, tran);

                    cmdDH.Parameters.AddWithValue("@madon", maDH);
                    cmdDH.Parameters.AddWithValue("@sdt", sdtKH);
                    cmdDH.Parameters.AddWithValue("@tonghang", tongTienHang);
                    cmdDH.Parameters.AddWithValue("@ship", PHI_SHIP);
                    cmdDH.Parameters.AddWithValue("@tongtt", tongThanhToan);
                    cmdDH.Parameters.AddWithValue("@diachi", txt_dc.Text);

                    cmdDH.ExecuteNonQuery();

                    // lấy chi tiết giỏ hàng
                    SqlCommand cmdCT = new SqlCommand(@"
SELECT ct.MaSanPham,
       ct.SoLuong,
       ct.DonGia
FROM ChiTietGioHang ct
JOIN GioHang gh ON ct.MaGioHang = gh.MaGioHang
JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
WHERE gh.SoDienThoaiKhachHang = @sdt
      AND sp.SoLuongTon > 0",
                        conn, tran);

                    cmdCT.Parameters.AddWithValue("@sdt", sdtKH);

                    SqlDataReader dr = cmdCT.ExecuteReader();

                    DataTable dt = new DataTable();

                    dt.Load(dr);

                    foreach (DataRow row in dt.Rows)
                    {
                        string maSP = row["MaSanPham"].ToString();

                        int sl = Convert.ToInt32(row["SoLuong"]);

                        decimal dg =
                            Convert.ToDecimal(row["DonGia"]);

                        decimal thanhTien = sl * dg;

                        // insert chi tiết đơn
                        SqlCommand cmdInsertCT =
                            new SqlCommand(@"
INSERT INTO ChiTietDonHangOnline
(
    MaDonHang,
    MaSanPham,
    SoLuong,
    DonGia,
    ThanhTien
)
VALUES
(
    @madon,
    @masp,
    @sl,
    @dg,
    @tt
)", conn, tran);

                        cmdInsertCT.Parameters.AddWithValue("@madon", maDH);
                        cmdInsertCT.Parameters.AddWithValue("@masp", maSP);
                        cmdInsertCT.Parameters.AddWithValue("@sl", sl);
                        cmdInsertCT.Parameters.AddWithValue("@dg", dg);
                        cmdInsertCT.Parameters.AddWithValue("@tt", thanhTien);

                        cmdInsertCT.ExecuteNonQuery();

                        // trừ tồn kho
                        SqlCommand cmdKho =
                            new SqlCommand(@"
UPDATE SanPham
SET SoLuongTon = SoLuongTon - @sl
WHERE MaSanPham = @masp",
                            conn, tran);

                        cmdKho.Parameters.AddWithValue("@sl", sl);
                        cmdKho.Parameters.AddWithValue("@masp", maSP);

                        cmdKho.ExecuteNonQuery();
                    }

                    // xoá giỏ hàng
                    SqlCommand cmdXoa = new SqlCommand(@"
DELETE ct
FROM ChiTietGioHang ct
JOIN GioHang gh ON ct.MaGioHang = gh.MaGioHang
WHERE gh.SoDienThoaiKhachHang = @sdt",
                        conn, tran);

                    cmdXoa.Parameters.AddWithValue("@sdt", sdtKH);

                    cmdXoa.ExecuteNonQuery();

                    tran.Commit();

                    MessageBox.Show(
                        "Đặt hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // đóng toàn bộ form và về trang chủ
                    this.Close();

                    Form_giohang_kh giohang =
                        Application.OpenForms["Form_giohang_kh"]
                        as Form_giohang_kh;

                    if (giohang != null)
                    {
                        giohang.Close();
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();

                    MessageBox.Show(ex.Message);
                }
            }
            }
    }
}

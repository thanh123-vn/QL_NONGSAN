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
    public partial class Form_chitiet_donhang_kh : Form
    {
        public Form_chitiet_donhang_kh(string ten, string sdt, string anh, string madon)
        {
            InitializeComponent();

            tenKH = ten;
            sdtKH = sdt;
            anhDaiDien = anh;
            maDonHang = madon;

        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";
        string sdtKH;
        string tenKH;
        string anhDaiDien;
        string maDonHang;
        const decimal PHI_SHIP = 20000;
        class DonHangItem
        {
            public string TenSP { get; set; }

            public string HinhAnh { get; set; }

            public int SoLuong { get; set; }

            public decimal DonGia { get; set; }
        }

        private void LoadChiTietDonHang()
        {
            flowLayoutPanel_sanpham.Controls.Clear();

            decimal tongTien = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // =========================
                // THÔNG TIN ĐƠN HÀNG
                // =========================

                string sqlDonHang = @"
SELECT 
    kh.HoTen,
    kh.SoDienThoai,
    dh.DiaChiGiaoHang,
    dh.NgayDat,
    dh.NgayXacNhan,
    dh.NgayGiao,
    dh.TongTienHang,
    dh.PhiVanChuyen,
    dh.TongThanhToan,
dh.TrangThai
FROM DonHangOnline dh
JOIN KhachHang kh
    ON dh.SoDienThoaiKhachHang = kh.SoDienThoai
WHERE dh.MaDonHang = @ma";

                SqlCommand cmdDH =
                    new SqlCommand(sqlDonHang, conn);

                cmdDH.Parameters.AddWithValue("@ma", maDonHang);

                SqlDataReader drDH = cmdDH.ExecuteReader();

                if (drDH.Read())
                {
                    label_ten.Text =
                        drDH["HoTen"].ToString();

                    label_sdt.Text =
                        drDH["SoDienThoai"].ToString();

                    label_dc.Text =
                        drDH["DiaChiGiaoHang"].ToString();

                    label_ngaydat.Text =
                        Convert.ToDateTime(drDH["NgayDat"])
                        .ToString("dd/MM/yyyy HH:mm");

                    // ngày xác nhận
                    if (drDH["NgayXacNhan"] != DBNull.Value)
                    {
                        lbl_ngay_xacnhan.Text =
                            Convert.ToDateTime(drDH["NgayXacNhan"])
                            .ToString("dd/MM/yyyy HH:mm");
                    }
                    else
                    {
                        lbl_ngay_xacnhan.Text = "Chưa xác nhận";
                    }

                    // ngày giao
                    if (drDH["NgayGiao"] != DBNull.Value)
                    {
                        lbl_ngaygiao.Text =
                            Convert.ToDateTime(drDH["NgayGiao"])
                            .ToString("dd/MM/yyyy HH:mm");
                    }
                    else
                    {
                        lbl_ngaygiao.Text = "Chưa giao";
                    }

                    lbl_tonggia_sp.Text =
                        Convert.ToDecimal(drDH["TongTienHang"])
                        .ToString("N0") + " đ";

                    lbl_phivanchuyen.Text =
                        Convert.ToDecimal(drDH["PhiVanChuyen"])
                        .ToString("N0") + " đ";

                    lbl_tong_thanhtien.Text =
                        Convert.ToDecimal(drDH["TongThanhToan"])
                        .ToString("N0") + " đ";

                    string trangThai =
    drDH["TrangThai"].ToString();

                    if (trangThai == "Đã hủy")
                    {
                        lbl_ngay_xacnhan.Text = "Đơn hàng đã hủy";

                        lbl_ngaygiao.Text = "Đơn hàng đã hủy";

                        lbl_ngay_xacnhan.ForeColor = Color.Red;

                        lbl_ngaygiao.ForeColor = Color.Red;

                        btn_huydon.Enabled = false;

                        btn_huydon.Text = "Đã hủy";
                        btn_huydon.BackColor = Color.Gray;

                        btn_huydon.ForeColor = Color.White;

                        btn_huydon.Cursor = Cursors.No;
                    }
                    // ======================
                    // ĐƠN HÀNG ĐÃ GIAO
                    // ======================
                    else if (drDH["NgayGiao"] != DBNull.Value)
                    {
                        btn_huydon.Enabled = false;

                        btn_huydon.Text = " ✔ Đơn hàng đã giao thành công";

                        // chữ đen
                        btn_huydon.ForeColor = Color.Black;

                        // cursor
                        btn_huydon.Cursor = Cursors.Default;

                        // không cho click nữa
                        btn_huydon.Click -= btn_huydon_Click;
                    }

                }

                drDH.Close();

                // =========================
                // CHI TIẾT SẢN PHẨM
                // =========================

                string sqlSP = @"
SELECT 
    sp.TenSanPham,
    sp.HinhAnh,
    ct.SoLuong,
    ct.DonGia
FROM ChiTietDonHangOnline ct
JOIN SanPham sp
    ON ct.MaSanPham = sp.MaSanPham
WHERE ct.MaDonHang = @ma";

                SqlCommand cmdSP =
                    new SqlCommand(sqlSP, conn);

                cmdSP.Parameters.AddWithValue("@ma", maDonHang);

                SqlDataReader dr = cmdSP.ExecuteReader();

                while (dr.Read())
                {
                    DonHangItem item = new DonHangItem()
                    {
                        TenSP = dr["TenSanPham"].ToString(),

                        HinhAnh = dr["HinhAnh"].ToString(),

                        SoLuong = Convert.ToInt32(dr["SoLuong"]),

                        DonGia = Convert.ToDecimal(dr["DonGia"])
                    };

                    Panel pnl = new Panel();

                    pnl.Width = flowLayoutPanel_sanpham.Width - 30;

                    pnl.Height = 90;

                    pnl.BackColor = Color.White;

                    pnl.Margin = new Padding(5);

                    // ảnh
                    PictureBox pic = new PictureBox();

                    pic.Width = 70;

                    pic.Height = 70;

                    pic.Location = new Point(10, 10);

                    pic.SizeMode =
                        PictureBoxSizeMode.StretchImage;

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

                    // tên sản phẩm
                    Label lblTen = new Label();

                    lblTen.Text = item.TenSP;

                    lblTen.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);

                    lblTen.Location = new Point(95, 10);

                    lblTen.Width = 250;

                    // số lượng
                    Label lblSL = new Label();

                    lblSL.Text = "x" + item.SoLuong;

                    lblSL.Font =
                        new Font("Segoe UI", 10);

                    lblSL.Location = new Point(95, 40);

                    lblSL.AutoSize = true;

                    // giá
                    Label lblGia = new Label();

                    lblGia.Text =
                        (item.DonGia * item.SoLuong)
                        .ToString("N0") + " đ";

                    lblGia.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);

                    lblGia.ForeColor = Color.Green;

                    lblGia.Location = new Point(350, 30);

                    lblGia.AutoSize = true;

                    pnl.Controls.Add(pic);

                    pnl.Controls.Add(lblTen);

                    pnl.Controls.Add(lblSL);

                    pnl.Controls.Add(lblGia);

                    flowLayoutPanel_sanpham.Controls.Add(pnl);

                    tongTien += item.DonGia * item.SoLuong;
                }

                dr.Close();
            }
        }


        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_chitiet_donhang_kh_Load(object sender, EventArgs e)
        {
            LoadChiTietDonHang();

            flowLayoutPanel_sanpham.WrapContents = false;
        }

        private void btn_huydon_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
       "Bạn có chắc muốn hủy đơn hàng?",
       "Xác nhận",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (rs == DialogResult.No)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                // chỉ cho hủy khi chưa xác nhận
                string sqlCheck = @"
SELECT TrangThai
FROM DonHangOnline
WHERE MaDonHang = @ma";

                SqlCommand cmdCheck =
                    new SqlCommand(sqlCheck, conn);

                cmdCheck.Parameters.AddWithValue("@ma", maDonHang);

                string trangThai =
                    cmdCheck.ExecuteScalar().ToString();

                if (trangThai != "Chờ xác nhận")
                {
                    MessageBox.Show(
                        "Đơn hàng đã xác nhận, không thể hủy!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // cập nhật trạng thái
                string sqlUpdate = @"
UPDATE DonHangOnline
SET TrangThai = N'Đã hủy'
WHERE MaDonHang = @ma";

                SqlCommand cmdUpdate =
                    new SqlCommand(sqlUpdate, conn);

                cmdUpdate.Parameters.AddWithValue("@ma", maDonHang);

                // THỰC THI UPDATE
                cmdUpdate.ExecuteNonQuery();


                // hoàn kho
                string sqlKho = @"
UPDATE sp
SET sp.SoLuongTon = sp.SoLuongTon + ct.SoLuong
FROM SanPham sp
JOIN ChiTietDonHangOnline ct
    ON sp.MaSanPham = ct.MaSanPham
WHERE ct.MaDonHang = @ma";

                SqlCommand cmdKho =
                    new SqlCommand(sqlKho, conn);

                cmdKho.Parameters.AddWithValue("@ma", maDonHang);

                cmdKho.ExecuteNonQuery();

                MessageBox.Show(
                    "Hủy đơn hàng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ======================
                // cập nhật UI
                // ======================

                lbl_ngay_xacnhan.Text = "Đơn hàng đã hủy";

                lbl_ngaygiao.Text = "Đơn hàng đã hủy";

                lbl_ngay_xacnhan.ForeColor = Color.Red;

                lbl_ngaygiao.ForeColor = Color.Red;


                // button
                btn_huydon.Text = "Đơn hàng đã hủy";

                btn_huydon.Enabled = false;

                btn_huydon.BackColor = Color.Gray;

                btn_huydon.ForeColor = Color.White;

                btn_huydon.Cursor = Cursors.No;
            }
        }
    }
}

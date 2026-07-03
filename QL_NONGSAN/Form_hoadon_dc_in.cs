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
using System.Diagnostics;
using System.Drawing.Printing;

namespace QL_NONGSAN
{
    public partial class Form_hoadon_dc_in : Form
    {
        public string MaHD;
        public string TenThuNgan;

        public string TenKH;
        public string SDT;
        public string DiaChi;

        public decimal TongTienHang;
        public decimal TienThue;
        public decimal TongThanhToan;

        public decimal TienKhachDua;
        public decimal TienThua;

        public DataTable dtHoaDon = new DataTable();

        public string PhuongThucThanhToan = "";
        public decimal TienChuyenKhoan;
        public decimal VoucherGiam = 0;
        public Form_hoadon_dc_in()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";
        string duongDanAnh = "";
        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
        public string LuuAnhHoaDon()
        {
            //try
            //{
            //    // THƯ MỤC LƯU
            //    string folder = @"D:\HoaDonNongSan\";

            //    if (!Directory.Exists(folder))
            //    {
            //        Directory.CreateDirectory(folder);
            //    }

            //    // ĐƯỜNG DẪN FILE
            //    duongDanAnh = Path.Combine(
            //        folder,
            //        "HoaDon_" + MaHD + ".png");

            //    // CHỤP FORM
            //    Bitmap bmp = new Bitmap(
            //        this.Width,
            //        this.Height);

            //    this.DrawToBitmap(
            //        bmp,
            //        new Rectangle(0, 0, bmp.Width, bmp.Height));

            //    // LƯU PNG
            //    bmp.Save(duongDanAnh, ImageFormat.Png);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            try
            {
                string folder = @"D:\HoaDonNongSan\";

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = "HD_" + MaHD + ".png";

                duongDanAnh = Path.Combine(folder, fileName);

                Bitmap bmp = new Bitmap(this.Width, this.Height);

                this.DrawToBitmap(
                    bmp,
                    new Rectangle(0, 0, bmp.Width, bmp.Height));

                bmp.Save(duongDanAnh, ImageFormat.Png);

                return duongDanAnh; // OK
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        //private void InHoaDon()
        //{
        //    PrintDocument pd = new PrintDocument();

        //    pd.PrintPage += (s, e) =>
        //    {
        //        Image img = Image.FromFile(duongDanAnh);

        //        e.Graphics.DrawImage(
        //            img,
        //            0,
        //            0,
        //            img.Width,
        //            img.Height);
        //    };

        //    try
        //    {
        //        pd.Print();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi in: " + ex.Message);
        //    }
        //}

        private void Form_hoadon_dc_in_Load(object sender, EventArgs e)
        {
            dataGridView_hoadon_inhd.Columns["col_masp_in"].Visible = false;

            dataGridView_hoadon_inhd.Columns["col_dongia_in"]
                .DefaultCellStyle.Format = "N0";

            dataGridView_hoadon_inhd.Columns["col_thanhtien_in"]
                .DefaultCellStyle.Format = "N0";

            lbl_mahd_inhd.Text = MaHD;

            lbl_ngaygio_inhd.Text =
                DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            lbl_thungan_inhd.Text = TenThuNgan;

            lbl_tenkh_inhd.Text = TenKH;

            lbl_sdt_in_hd.Text = SDT;

            lbl_dc_inhd.Text = DiaChi;

            lbl_tongtienhang.Text =
                TongTienHang.ToString("N0") + " đ";

            lbl_tienthue.Text =
                TienThue.ToString("N0") + " đ";

            lbl_tongtt.Text =
                TongThanhToan.ToString("N0") + " đ";
            lbl_tien_tru_voucher_hd.Text = VoucherGiam.ToString("N0") + " đ";
            decimal tongSauVoucher = TongThanhToan - VoucherGiam;
            if (tongSauVoucher < 0) tongSauVoucher = 0;

            lbl_tien_tru_voucher_hd.Text = "-"+ VoucherGiam.ToString("N0") + " đ";
            lbl_tongtt.Text = tongSauVoucher.ToString("N0") + " đ";

            // TIỀN MẶT
            if (PhuongThucThanhToan == "TIENMAT")
            {
                lbl_tienkh_dua.Visible = true;
                lbl_tienthua.Visible = true;

                lbl_tienkh_ck.Visible = false;
                lbltienck.Visible = false;

                lbl_tienkh_dua.Text =
                    TienKhachDua.ToString("N0") + " đ";

                lbl_tienthua.Text =
                    TienThua.ToString("N0") + " đ";
            }
            // CHUYỂN KHOẢN
            else
            {
                lbl_tienkh_dua.Visible = false;
                lbltienkdua.Visible = false;
                lbl_tienthua.Visible = false;
                lbltienthuatrakh.Visible = false;

                lbl_tienkh_ck.Visible = true;

                lbl_tienkh_ck.Text =
                    TienChuyenKhoan.ToString("N0") + " đ";
            }

            // load sản phẩm
            foreach (DataRow row in dtHoaDon.Rows)
            {
                dataGridView_hoadon_inhd.Rows.Add(
                    row["MaSP"],
                    row["TenSP"],
                    row["SoLuong"],
                    row["DonGia"],
                    row["ThanhTien"]);
            }

            LuuAnhHoaDon();
            //InHoaDon();
        }
        public bool LaChuyenKhoan = false;
    }
}

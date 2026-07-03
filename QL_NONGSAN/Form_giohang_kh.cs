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
    public partial class Form_giohang_kh : Form
    {
        public Form_giohang_kh(string ten, string sdt, string anh)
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
        private CheckBox chkTatCa;
        private List<GioHangItem> dsGioHang =
            new List<GioHangItem>();

        const decimal PHI_SHIP = 20000;
        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void chkTatCa_CheckedChanged(
    object sender,
    EventArgs e)
        {
            foreach (Control c
                in flowLayoutPanel_sp_giohang.Controls)
            {
                foreach (Control child
                    in c.Controls)
                {
                    if (child is CheckBox chk
                       && chk.Enabled)
                    {
                        chk.Checked =
                            chkTatCa.Checked;
                    }
                }
            }
        }
        private void LoadGioHang()
        {
           
            dsGioHang.Clear();
            flowLayoutPanel_sp_giohang.Controls.Clear();

            decimal tongTien = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
        SELECT ct.MaChiTiet,
       sp.MaSanPham,
       sp.TenSanPham,
       sp.HinhAnh,
       ct.SoLuong,
       ct.DonGia,
       sp.SoSaoOCOP,
       sp.SoLuongTon
FROM ChiTietGioHang ct
JOIN GioHang gh ON ct.MaGioHang = gh.MaGioHang
JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
WHERE gh.SoDienThoaiKhachHang = @sdt";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sdt", sdtKH);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    GioHangItem item = new GioHangItem()
                    {
                        MaChiTiet = Convert.ToInt32(dr["MaChiTiet"]),
                        MaSP = dr["MaSanPham"].ToString(),
                        TenSP = dr["TenSanPham"].ToString(),
                        HinhAnh = dr["HinhAnh"].ToString(),
                        SoLuong = Convert.ToInt32(dr["SoLuong"]),
                        DonGia = Convert.ToDecimal(dr["DonGia"]),
                        SoSao = Convert.ToInt32(dr["SoSaoOCOP"]),
                        HetHang = Convert.ToInt32(dr["SoLuongTon"]) <= 0,
                        DuocChon = Convert.ToInt32(dr["SoLuongTon"]) > 0
                    };
                    dsGioHang.Add(item);
                    // ================= CARD =================
                    RoundedPanel pnl = new RoundedPanel();

                    pnl.Width = flowLayoutPanel_sp_giohang.Width - 30;
                    pnl.Height = 135;

                    pnl.BackColor = Color.White;
                    pnl.CornerRadius = 20;

                    pnl.Margin = new Padding(8);
                    pnl.Padding = new Padding(10);

                    if (item.HetHang)
                    {
                        pnl.BackColor = Color.Gainsboro;

                        Panel pnlHetHang = new Panel();

                        pnlHetHang.Size = new Size(95, 30);

                        pnlHetHang.Location =
                            new Point(45, 10);

                        pnlHetHang.BackColor =
                            Color.FromArgb(231, 76, 60);

                        // bo góc
                        pnlHetHang.Paint += (s, e) =>
                        {
                            GraphicsPath path = new GraphicsPath();

                            path.AddArc(0, 0, 14, 14, 180, 90);
                            path.AddArc(
                                pnlHetHang.Width - 14,
                                0,
                                14,
                                14,
                                270,
                                90);

                            path.AddArc(
                                pnlHetHang.Width - 14,
                                pnlHetHang.Height - 14,
                                14,
                                14,
                                0,
                                90);

                            path.AddArc(
                                0,
                                pnlHetHang.Height - 14,
                                14,
                                14,
                                90,
                                90);

                            path.CloseFigure();

                            pnlHetHang.Region =
                                new Region(path);
                        };

                        Label lblHetHang = new Label();

                        lblHetHang.Dock = DockStyle.Fill;

                        lblHetHang.Text = "HẾT HÀNG";

                        lblHetHang.ForeColor = Color.White;

                        lblHetHang.Font =
                            new Font(
                                "Segoe UI",
                                9,
                                FontStyle.Bold);

                        lblHetHang.TextAlign =
                            ContentAlignment.MiddleCenter;

                        lblHetHang.BackColor =
                            Color.Transparent;

                        pnlHetHang.Controls.Add(lblHetHang);

                        pnl.Controls.Add(pnlHetHang);
                    }

                    CheckBox chkChon = new CheckBox();

                    chkChon.Checked = !item.HetHang;

                    chkChon.Location = new Point(10, 52);

                    chkChon.Width = 25;
                    chkChon.Height = 25;

                    if (item.HetHang)
                    {
                        chkChon.Checked = false;
                        chkChon.Enabled = false;
                    }
                    chkChon.CheckedChanged += (s, e) =>
                    {
                        item.DuocChon = chkChon.Checked;
                        CapNhatTongTien();
                    };

                    // ================= ẢNH =================
                    PictureBox pic = new PictureBox();

                    pic.Width = 100;
                    pic.Height = 100;

                    pic.Location = new Point(45, 15);

                    pic.SizeMode = PictureBoxSizeMode.StretchImage;

                    try
                    {
                        string fullPath =
                            Path.Combine(
                            @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\",
                            item.HinhAnh);

                        if (File.Exists(fullPath))
                        {
                            pic.Image = Image.FromFile(fullPath);
                        }
                    }
                    catch { }

                    // bo góc ảnh
                    GraphicsPath gp = new GraphicsPath();

                    gp.AddArc(0, 0, 20, 20, 180, 90);
                    gp.AddArc(pic.Width - 20, 0, 20, 20, 270, 90);
                    gp.AddArc(pic.Width - 20, pic.Height - 20, 20, 20, 0, 90);
                    gp.AddArc(0, pic.Height - 20, 20, 20, 90, 90);

                    pic.Region = new Region(gp);

                    // ================= TÊN =================
                    Label lblTen = new Label();
                    if (item.HetHang)
                    {
                        lblTen.ForeColor =
     item.HetHang
     ? Color.Gray
     : Color.FromArgb(35, 35, 35);
                    }
                    lblTen.Text = item.TenSP;

                    lblTen.Font =
                        new Font("Segoe UI", 11, FontStyle.Bold);

                    lblTen.ForeColor =
                        Color.FromArgb(35, 35, 35);

                    lblTen.Location = new Point(160, 15);


                    lblTen.Width = 320;
                    lblTen.Height = 45;

                    // ================= SAO =================
                    Label lblSao = new Label();
                    if (item.HetHang)
                    {
                        lblTen.ForeColor =
      item.HetHang
      ? Color.Gray
      : Color.FromArgb(35, 35, 35);
                    }
                    string sao = "";

                    for (int i = 1; i <= 5; i++)
                    {
                        sao += i <= item.SoSao ? "★" : "☆";
                    }

                    lblSao.Text = sao;

                    lblSao.Font =
                        new Font("Segoe UI", 10);

                    lblSao.ForeColor =
                        Color.FromArgb(245, 166, 35);

                    lblSao.Location = new Point(160, 58);

                    lblSao.AutoSize = true;

                    // ================= GIÁ =================
                    Label lblGia = new Label();
                    if (item.HetHang)
                    {
                        lblTen.ForeColor =
      item.HetHang
      ? Color.Gray
      : Color.FromArgb(35, 35, 35);
                    }
                    lblGia.Text =
                        item.DonGia.ToString("N0") + " đ";

                    lblGia.Font =
                        new Font("Segoe UI", 13, FontStyle.Bold);

                    lblGia.ForeColor =
                        Color.FromArgb(26, 122, 53);

                    lblGia.Location = new Point(160, 85);

                    lblGia.AutoSize = true;

                    // ================= PANEL SỐ LƯỢNG =================
                    Panel pnlSL = new Panel();

                    pnlSL.Width = 120;
                    pnlSL.Height = 42;

                    pnlSL.BackColor =
                        Color.FromArgb(245, 245, 245);

                    pnlSL.Location = new Point(470, 45);

                    pnlSL.Paint += (s, e) =>
                    {
                        GraphicsPath path =
                            new GraphicsPath();

                        path.AddArc(0, 0, 20, 20, 180, 90);
                        path.AddArc(pnlSL.Width - 20, 0, 20, 20, 270, 90);
                        path.AddArc(pnlSL.Width - 20, pnlSL.Height - 20, 20, 20, 0, 90);
                        path.AddArc(0, pnlSL.Height - 20, 20, 20, 90, 90);

                        pnlSL.Region = new Region(path);
                    };

                    // ================= NUMERIC =================
                    NumericUpDown numSL =
                        new NumericUpDown();
                    if (item.HetHang)
                    {
                        numSL.Enabled = false;
                    }

                    numSL.Minimum = 1;
                    numSL.Maximum = 100;

                    numSL.Value = item.SoLuong;

                    numSL.BorderStyle = BorderStyle.None;

                    numSL.Font =
                        new Font("Segoe UI", 11, FontStyle.Bold);

                    numSL.TextAlign = HorizontalAlignment.Center;

                    numSL.Width = 70;

                    numSL.Location = new Point(20, 10);
                    numSL.Width = 80;
                    numSL.BorderStyle = BorderStyle.None;

                    pnlSL.Padding = new Padding(5);
                    if (item.HetHang)
                    {
                        pnlSL.BackColor =
                            Color.FromArgb(220, 220, 220);

                        numSL.BackColor =
                            Color.FromArgb(220, 220, 220);

                        numSL.ForeColor = Color.Gray;
                    }
                    numSL.BackColor =
                        Color.FromArgb(245, 245, 245);

                    numSL.ValueChanged += (s, e) =>
                    {
                        item.SoLuong = (int)numSL.Value;

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();

                            SqlCommand cmd = new SqlCommand(@"
        UPDATE ChiTietGioHang
        SET SoLuong = @sl
        WHERE MaChiTiet = @id", conn);

                            cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                            cmd.Parameters.AddWithValue("@id", item.MaChiTiet);

                            cmd.ExecuteNonQuery();
                        }

                        CapNhatTongTien();
                    };

                    pnlSL.Controls.Add(numSL);

                    // ================= NÚT XOÁ =================
                    Button btnXoa = new Button();

                    btnXoa.Text = "🗑";

                    btnXoa.Width = 42;
                    btnXoa.Height = 42;

                    btnXoa.Location = new Point(620, 45);

                    btnXoa.BackColor =
                        Color.FromArgb(255, 235, 235);

                    btnXoa.ForeColor =
                        Color.Red;

                    btnXoa.FlatStyle = FlatStyle.Flat;

                    btnXoa.FlatAppearance.BorderSize = 0;

                    btnXoa.Font =
                        new Font("Segoe UI Emoji", 12);

                    btnXoa.Cursor = Cursors.Hand;

                    btnXoa.Paint += (s, e) =>
                    {
                        GraphicsPath path =
                            new GraphicsPath();

                        path.AddArc(0, 0, 18, 18, 180, 90);
                        path.AddArc(btnXoa.Width - 18, 0, 18, 18, 270, 90);
                        path.AddArc(btnXoa.Width - 18, btnXoa.Height - 18, 18, 18, 0, 90);
                        path.AddArc(0, btnXoa.Height - 18, 18, 18, 90, 90);

                        btnXoa.Region = new Region(path);
                    };

                    btnXoa.Click += (s, e) =>
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();

                            SqlCommand cmd = new SqlCommand(@"
        DELETE FROM ChiTietGioHang
        WHERE MaChiTiet = @id", conn);

                            cmd.Parameters.AddWithValue("@id", item.MaChiTiet);
                            cmd.ExecuteNonQuery();
                        }

                        LoadGioHang();
                    };

                    // ================= ADD =================
                    pnl.Controls.Add(pic);
                    pnl.Controls.Add(lblTen);
                    pnl.Controls.Add(lblSao);
                    pnl.Controls.Add(lblGia);
                    pnl.Controls.Add(pnlSL);
                    pnl.Controls.Add(btnXoa);
                    pnl.Controls.Add(chkChon);
                    flowLayoutPanel_sp_giohang.Controls.Add(pnl);

                    if (!item.HetHang)
                    {
                        tongTien += item.DonGia * item.SoLuong;
                    }
                }
                dr.Close();
                CapNhatTongTien();

                //lbl_tongtien_sp.Text =
                //    tongTien.ToString("N0") + " đ";

                //lbl_phi_ship.Text =
                //    PHI_SHIP.ToString("N0") + " đ";

                //lbl_tongcong.Text =
                //    (tongTien + PHI_SHIP).ToString("N0") + " đ";
            }
        }
        private void CapNhatTongTien()
        {
            decimal tongTien = 0;

            foreach (var item in dsGioHang)
            {
                if (item.DuocChon && !item.HetHang)
                {
                    tongTien +=
                        item.DonGia * item.SoLuong;
                }
            }

            lbl_tongtien_sp.Text =
                tongTien.ToString("N0") + " đ";

            lbl_phi_ship.Text =
                tongTien > 0
                ? PHI_SHIP.ToString("N0") + " đ"
                : "0 đ";

            lbl_tongcong.Text =
                (tongTien > 0
                ? tongTien + PHI_SHIP
                : 0)
                .ToString("N0") + " đ";
        }
        private void Form_giohang_kh_Load(object sender, EventArgs e)
        {
            chkTatCa = new CheckBox();

            chkTatCa.Text = "Chọn tất cả";

            chkTatCa.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            chkTatCa.AutoSize = true;

            chkTatCa.Location = new Point(20, 15);

            chkTatCa.CheckedChanged +=
                chkTatCa_CheckedChanged;

            this.Controls.Add(chkTatCa);
            LoadGioHang();
            flowLayoutPanel_sp_giohang.WrapContents = false;
        }

        private void btn_dathang_ngay_Click(object sender, EventArgs e)
        {
            bool coHetHang =
    dsGioHang.Any(x =>
        x.DuocChon &&
        x.HetHang);

            if (coHetHang)
            {
                MessageBox.Show(
                    "Giỏ hàng đang chứa sản phẩm hết hàng.\nVui lòng bỏ chọn hoặc xoá sản phẩm này.",
                    "Không thể thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            bool coSanPhamChon =
    dsGioHang.Any(x =>
        x.DuocChon &&
        !x.HetHang);

            if (!coSanPhamChon)
            {
                MessageBox.Show(
                    "Vui lòng chọn ít nhất 1 sản phẩm.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }
            Form_thanhtoan_donhang_online f =
       new Form_thanhtoan_donhang_online(
           tenKH,
           sdtKH,
           anhDaiDien);

            f.ShowDialog();

            // load lại giỏ hàng sau khi thanh toán
            LoadGioHang();
        }
        
    }

}

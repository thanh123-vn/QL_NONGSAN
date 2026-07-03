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
    public partial class Form_trang_chu_KH : Form
    {
        public Form_trang_chu_KH(string ten, string sdt, string anh)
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
        public static List<GioHangItem> dsGioHang = new List<GioHangItem>();
        private void ThemVaoGioHang(string maSP, decimal gia)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. lấy MaGioHang
                string sqlGH = "SELECT MaGioHang FROM GioHang WHERE SoDienThoaiKhachHang = @sdt";
                SqlCommand cmdGH = new SqlCommand(sqlGH, conn);
                cmdGH.Parameters.AddWithValue("@sdt", sdtKH);
                object result = cmdGH.ExecuteScalar();

                int maGH;

                if (result == null)
                {
                    SqlCommand insertGH = new SqlCommand(@"
                INSERT INTO GioHang(SoDienThoaiKhachHang)
                VALUES(@sdt);
                SELECT SCOPE_IDENTITY();", conn);

                    insertGH.Parameters.AddWithValue("@sdt", sdtKH);
                    maGH = Convert.ToInt32(insertGH.ExecuteScalar());
                }
                else
                {
                    maGH = Convert.ToInt32(result);
                }

                // 2. kiểm tra SP đã có chưa
                string check = @"
        SELECT SoLuong FROM ChiTietGioHang
        WHERE MaGioHang = @gh AND MaSanPham = @sp";

                SqlCommand cmdCheck = new SqlCommand(check, conn);
                cmdCheck.Parameters.AddWithValue("@gh", maGH);
                cmdCheck.Parameters.AddWithValue("@sp", maSP);

                object sl = cmdCheck.ExecuteScalar();

                if (sl != null)
                {
                    // update số lượng
                    SqlCommand update = new SqlCommand(@"
                UPDATE ChiTietGioHang
                SET SoLuong = SoLuong + 1
                WHERE MaGioHang = @gh AND MaSanPham = @sp", conn);

                    update.Parameters.AddWithValue("@gh", maGH);
                    update.Parameters.AddWithValue("@sp", maSP);
                    update.ExecuteNonQuery();
                }
                else
                {
                    // insert mới
                    SqlCommand insert = new SqlCommand(@"
                INSERT INTO ChiTietGioHang(MaGioHang, MaSanPham, SoLuong, DonGia)
                VALUES(@gh, @sp, 1, @gia)", conn);

                    insert.Parameters.AddWithValue("@gh", maGH);
                    insert.Parameters.AddWithValue("@sp", maSP);
                    insert.Parameters.AddWithValue("@gia", gia);

                    insert.ExecuteNonQuery();
                }
            }
        }
        private Panel TaoCardSanPham(string maSP, string tenSP, decimal gia, string hinhAnh, string xuatXu, int sao, int soLuongTon)
        {
            RoundedPanel card = new RoundedPanel();
            bool hetHang = soLuongTon <= 0;
            bool sapHet = soLuongTon > 0 && soLuongTon <= 10;

            card.Width = 220;
            card.Height = 380;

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
            card.BorderStyle = BorderStyle.None; // Bỏ border cũ, dùng custom paint
            card.Margin = new Padding(10); // margin dưới lớn hơn để lộ shadow

            // Ảnh sản phẩm
            PictureBox pic = new PictureBox();
            pic.Width = 220;
            pic.Height = 170;
            pic.Location = new Point(0, 0);
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.BackColor = Color.FromArgb(235, 245, 235);
            try
            {
                string fullPath = Path.Combine(@"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\", hinhAnh);
                if (File.Exists(fullPath))
                    pic.Image = Image.FromFile(fullPath);
            }
            catch { }

            // Badge OCOP (góc trên phải trên ảnh)
            Label lblOCOP = new Label();
            lblOCOP.Text = "OCOP";
            lblOCOP.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblOCOP.BackColor = Color.FromArgb(26, 110, 49);
            lblOCOP.ForeColor = Color.White;
            lblOCOP.AutoSize = false;

            lblOCOP.Width = 60;
            lblOCOP.Height = 28;
            lblOCOP.Location = new Point(145, 14);
            lblOCOP.Padding = new Padding(0);
            lblOCOP.TextAlign = ContentAlignment.MiddleCenter;
            lblOCOP.BringToFront();
            if (hetHang || sapHet)
            {
                Label lblCanhBao = new Label();

                lblCanhBao.Text =
                    hetHang ? "HẾT HÀNG" : "SẮP HẾT";

                lblCanhBao.BackColor =
                    hetHang ? Color.Red : Color.Orange;

                lblCanhBao.ForeColor = Color.White;

                lblCanhBao.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);

                lblCanhBao.Width = 90;
                lblCanhBao.Height = 28;

                lblCanhBao.TextAlign =
                    ContentAlignment.MiddleCenter;

                lblCanhBao.Location =
                    new Point(10, 10);

                card.Controls.Add(lblCanhBao);

                lblCanhBao.BringToFront();
            }
            // Tên sản phẩm
            Label lblTen = new Label();
            lblTen.Text = tenSP;
            lblTen.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTen.Location = new Point(12, 200);
            lblTen.Width = 246;
            lblTen.Height = 42;

            // Xuất xứ
            Label lblXX = new Label();
            lblXX.Text = "📍 " + xuatXu;
            lblXX.ForeColor = Color.Gray;
            lblXX.Font = new Font("Segoe UI", 9);
            lblXX.Location = new Point(12, 244);
            lblXX.AutoSize = true;

         

            // Tồn kho
            Label lblTonKho = new Label();
            lblTonKho.Text = "Tồn kho: " + soLuongTon;
            lblTonKho.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            lblTonKho.ForeColor =
                soLuongTon > 0
                ? Color.FromArgb(26, 122, 53)
                : Color.Red;

            lblTonKho.Location = new Point(12, 265);
            lblTonKho.AutoSize = true;

            // ★ Sao OCOP - vẽ bằng label với ký tự sao
            Label lblSao = new Label();
            lblSao.AutoSize = true;
            lblSao.Font = new Font("Segoe UI", 13);
            lblSao.Location = new Point(12, 315);

            string starText = "";
            for (int i = 1; i <= 5; i++)
                starText += (i <= sao) ? "★" : "☆";

            // Dùng RichTextBox để tô màu từng sao
            RichTextBox rtbSao = new RichTextBox();
            rtbSao.ReadOnly = true;
            rtbSao.BorderStyle = BorderStyle.None;
            rtbSao.BackColor = card.BackColor;
            rtbSao.Font = new Font("Segoe UI", 13);
            rtbSao.Location = new Point(10, 285);
            rtbSao.Size = new Size(120, 28);
            rtbSao.ScrollBars = RichTextBoxScrollBars.None;
            rtbSao.Text = "";

            for (int i = 1; i <= 5; i++)
            {
                rtbSao.SelectionColor = (i <= sao) ? Color.FromArgb(245, 166, 35) : Color.LightGray;
                rtbSao.AppendText("★");
            }

            // Giá
            Label lblGia = new Label();
            lblGia.Text = gia.ToString("N0") + " đ";
            lblGia.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblGia.ForeColor = Color.FromArgb(26, 122, 53);
            lblGia.Location = new Point(12, 318);
            lblGia.AutoSize = true;

            // Nút thêm vào giỏ
            Button btnThem = new Button();
            btnThem.Text = "🛒";
            btnThem.Width = 38;
            btnThem.Height = 34;
            btnThem.BackColor = Color.FromArgb(26, 122, 53);
            btnThem.ForeColor = Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Location = new Point(170, 312);
            btnThem.Font = new Font("Segoe UI", 12);
            if (hetHang)
            {
                btnThem.BackColor = Color.LightGray;
                btnThem.ForeColor = Color.DarkGray;
                btnThem.Cursor = Cursors.No;

                btnThem.Text = "🛒";

                btnThem.Click += (s, e) =>
                {
                    MessageBox.Show(
                        "Sản phẩm hiện đã hết hàng",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                };
            }
            else
            {
                btnThem.Cursor = Cursors.Hand;

                btnThem.Click += (s, e) =>
                {
                    ThemVaoGioHang(maSP, gia);

                    MessageBox.Show(
                        "Đã thêm vào giỏ hàng",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                };
            }


            card.Controls.Add(pic);
            card.Controls.Add(lblOCOP);
            card.Controls.Add(lblTen);
            card.Controls.Add(lblXX);
            card.Controls.Add(lblTonKho);
            card.Controls.Add(rtbSao);
            card.Controls.Add(lblGia);
            card.Controls.Add(btnThem);


            // Đưa badge lên trên ảnh
            lblOCOP.BringToFront();
            Point original = card.Location;

            if (!hetHang)
            {
                card.MouseEnter += (s, e) =>
                {
                    card.Top -= 6;
                };

                card.MouseLeave += (s, e) =>
                {
                    card.Top += 6;
                };
            }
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

            return card;
        }
        private void LoadSanPham(string tukhoa = "", string loai = "")
        {
            flp_main.Controls.Clear();

            SqlConnection conn =
                new SqlConnection(connectionString);

            string query = @"
SELECT 
    sp.MaSanPham,
    sp.TenSanPham,
    sp.GiaBan,
    sp.HinhAnh,
    sp.XuatXu,
    sp.SoSaoOCOP,
    sp.SoLuongTon
FROM SanPham sp
INNER JOIN PhanLoaiSanPham pl
    ON sp.MaPhanLoai = pl.MaPhanLoai
WHERE
(
    sp.TenSanPham LIKE @tk
    OR pl.TenPhanLoai LIKE @tk
)
AND
(
    @loai = ''
    OR pl.TenPhanLoai = @loai
)";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@tk", "%" + tukhoa + "%");
            cmd.Parameters.AddWithValue("@loai", loai);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Panel card = TaoCardSanPham(
                row["MaSanPham"].ToString(),
                row["TenSanPham"].ToString(),
                Convert.ToDecimal(row["GiaBan"]),
                row["HinhAnh"].ToString(),
                row["XuatXu"].ToString(),
                 Convert.ToInt32(row["SoSaoOCOP"]),
                 Convert.ToInt32(row["SoLuongTon"])
                );

                flp_main.Controls.Add(card);
            }

            // Không có dữ liệu
            if (dt.Rows.Count == 0)
            {
                Label lbl = new Label();

                lbl.Text = "Không tìm thấy sản phẩm";
                lbl.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lbl.ForeColor = Color.Gray;
                lbl.AutoSize = true;

                flp_main.Controls.Add(lbl);
            }
        }


        private void Form_trang_chu_KH_Load(object sender, EventArgs e)
        {
            lbl_tenkh_trangchu.Text = tenKH;

            // =========================================
            // XÓA ẢNH MẶC ĐỊNH
            // =========================================
            pic_anh_dai_dien.Image = null;

            // =========================================
            // HIỂN THỊ ẢNH ĐẠI DIỆN
            // =========================================
            if (!string.IsNullOrEmpty(anhDaiDien))
            {
                try
                {
                    string duongDan =
                        Path.Combine(
                            @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_dai_dien",
                            anhDaiDien);

                    // Kiểm tra tồn tại
                    if (File.Exists(duongDan))
                    {
                        // Clone ảnh tránh lỗi bị lock file
                        using (FileStream fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read))
                        {
                            pic_anh_dai_dien.Image = Image.FromStream(fs);
                        }

                        pic_anh_dai_dien.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy ảnh:\n" + duongDan);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi ảnh: " + ex.Message);
                }
            }

            LoadSanPham();
            flp_main.FlowDirection = FlowDirection.LeftToRight;
            flp_main.WrapContents = true;
            flp_main.AutoScroll = true;
            flp_main.Padding = new Padding(20);
            flp_main.BackColor = Color.White;
            flp_main.AutoScroll = true;
            flp_main.WrapContents = true;
            flp_main.FlowDirection = FlowDirection.LeftToRight;
        }

        private void txt_timkiemsp_TextChanged(object sender, EventArgs e)
        {
            string tukhoa = txt_timkiemsp.Text.Trim();

            LoadSanPham(tukhoa);
        }

        private void btn_tat_ca_Click(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void btn_gao_bun_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Gạo - Bún");
        }

        private void btn_rau_cu_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Rau củ");
        }

        private void btn_thucpham_kho_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Thực phẩm khô");
        }

        private void btn_thucpham_tuoi_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Thực phẩm tươi");
        }

        private void btn_traicay_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Trái cây");
        }

        private void btn_hat_coffee_Click(object sender, EventArgs e)
        {
            LoadSanPham("", "Hạt - Coffee");
        }

        private void PictureBox_xem_sp_giohang_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM THÊM KHÁCH HÀNG
            Form_giohang_kh frm =
      new Form_giohang_kh(tenKH, sdtKH, anhDaiDien);

            frm.StartPosition = FormStartPosition.CenterScreen;
            // QUAN TRỌNG
            frm.Owner = blur;

            frm.ShowDialog();

            // Đóng lớp phủ khi tắt form
            blur.Close();
        }

        private void linkLabel_donhang_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // MỞ FORM ĐƠN HÀNG ONLINE
            Form_hienthi_donhon_online_kh frm =
                new Form_hienthi_donhon_online_kh(
                    tenKH,
                    sdtKH,
                    anhDaiDien);
            frm.ShowDialog();

        }

        private void linkLabel_taikhoan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // MỞ FORM tài khoản
            Form_tai_khoan_kh frm =
                new Form_tai_khoan_kh(
                    tenKH,
                    sdtKH,
                    anhDaiDien);
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void linkLabel_inbox_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkLabel_uudai_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // MỞ FORM ưu đãi
            Form_uudai_kh frm =
                new Form_uudai_kh(
                    tenKH,
                    sdtKH,
                    anhDaiDien);
            frm.Owner = this;
            frm.ShowDialog();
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
            using (SolidBrush brush = new SolidBrush(this.BackColor))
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

        private void HienThiThongTinSP(
    string maSP,
    string tenSP,
    decimal gia,
    string xuatXu,
    int sao,
    int soLuongTon)
        {
            string trangThai;

            if (soLuongTon <= 0)
                trangThai = "❌ Hết hàng";
            else if (soLuongTon <= 10)
                trangThai = "⚠️ Sắp hết";
            else
                trangThai = "✅ Còn hàng";

            string thongTin =
                "═══════════════════════\n" +
                "📦 THÔNG TIN SẢN PHẨM\n" +
                "═══════════════════════\n\n" +

                "🆔 Mã SP: " + maSP + "\n\n" +

                "🏷 Tên SP:\n" +
                tenSP + "\n\n" +

                "💰 Giá bán: " +
                gia.ToString("N0") + " đ\n\n" +

                "📍 Xuất xứ: " +
                xuatXu + "\n\n" +

                "⭐ OCOP: " +
                sao + "/5 sao\n\n" +

                "📦 Tồn kho: " +
                soLuongTon + "\n\n" +

                "🔔 Trạng thái: " +
                trangThai;

            MessageBox.Show(
                thongTin,
                "Chi tiết sản phẩm",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

    }
}

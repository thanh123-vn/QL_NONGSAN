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
    public partial class Form_trang_chu : Form
    {
        public Form_trang_chu(string ten, string vt, string sdt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
            sdtDangNhap = sdt;
        }

        // Chuỗi kết nối
        string connectionString =
            @"Data Source=ADMIN-PC\SQLEXPRESS;
        Initial Catalog=QLNONGSAN1;
        Integrated Security=True";

        string hoTen;
        string vaiTro;

        // lưu số điện thoại đăng nhập
        string sdtDangNhap;

        // =========================
        // HÀM KIỂM TRA QUYỀN
        // =========================
        bool KiemTraQuyen(string sdt, string maquyen)
        {
            SqlConnection conn = new SqlConnection(connectionString);

            conn.Open();

            string sql = @"SELECT COUNT(*)
               FROM PhanQuyenNguoiDung
               WHERE SoDienThoai=@sdt
               AND MaQuyen=@mq";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sdt", sdt);
            cmd.Parameters.AddWithValue("@mq", maquyen);

            int dem = (int)cmd.ExecuteScalar();

            conn.Close();

            return dem > 0;
        }


        // Hàm tải doanh thu ngày
        private void LoadDoanhThuNgay()
        {
            try
            {
                SqlConnection conn = new SqlConnection(
                    @"Data Source=ADMIN-PC\SQLEXPRESS;
            Initial Catalog=QLNONGSAN1;
            Integrated Security=True");

                conn.Open();

                // =========================================
                // DOANH THU OFFLINE HÔM NAY
                // =========================================
                string sqlOffline = @"
        SELECT ISNULL(SUM(TongTien),0)
        FROM HoaDon
        WHERE CONVERT(date, NgayLap) = CONVERT(date, GETDATE())
        AND TrangThai = N'Đã thanh toán'";

                SqlCommand cmdOffline =
                    new SqlCommand(sqlOffline, conn);

                decimal doanhThuOffline =
                    Convert.ToDecimal(cmdOffline.ExecuteScalar());

                // =========================================
                // DOANH THU ONLINE HÔM NAY
                // =========================================
                string sqlOnline = @"
SELECT ISNULL(SUM(TongThanhToan),0)
FROM DonHangOnline
WHERE CONVERT(date, NgayGiao) = CONVERT(date, GETDATE())
AND TrangThai = N'Đã giao'";

                SqlCommand cmdOnline =
                    new SqlCommand(sqlOnline, conn);

                decimal doanhThuOnline =
                    Convert.ToDecimal(cmdOnline.ExecuteScalar());

                // =========================================
                // TỔNG DOANH THU
                // =========================================
                decimal tongDoanhThu =
                    doanhThuOffline + doanhThuOnline;

                // Hiển thị
                lbl_doanh_thu_ngay.Text =
                    tongDoanhThu.ToString("N0") + " đ";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi doanh thu: " + ex.Message);
            }
        }
        // Hàm tải số đơn hàng online mới
        // Hàm tải số đơn hàng online mới
        private void LoadDonHangMoi()
        {
            try
            {
                SqlConnection conn = new SqlConnection(connectionString);

                conn.Open();

                // =========================================
                // ĐẾM ĐƠN ONLINE MỚI
                // Chờ xác nhận + Đã xác nhận
                // =========================================
                string sql = @"
        SELECT COUNT(*)
        FROM DonHangOnline
        WHERE TrangThai IN
        (N'Chờ xác nhận', N'Đã xác nhận')";

                SqlCommand cmd = new SqlCommand(sql, conn);

                int soDonMoi =
                    Convert.ToInt32(cmd.ExecuteScalar());

                // Hiển thị
                lbl_so_don_hang_moi.Text =
                    soDonMoi.ToString();

                // LinkLabel
                if (soDonMoi == 0)
                {
                    linkLabel_donhangmoi.Text =
                        "không có đơn hàng mới";
                }
                else if (soDonMoi == 1)
                {
                    linkLabel_donhangmoi.Text =
                        "1 đơn hàng mới";
                }
                else
                {
                    linkLabel_donhangmoi.Text =
                        soDonMoi + " đơn hàng mới";
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đơn hàng mới: " + ex.Message);
            }
        }

        // Hàm tải số đơn hàng cần giao
        private void LoadDonHangCanGiao()
        {
            try
            {
                SqlConnection conn = new SqlConnection(connectionString);

                conn.Open();

                // =========================================
                // ĐƠN HÀNG CẦN GIAO
                // Chỉ lấy trạng thái Đã xác nhận
                // =========================================
                string sql = @"
        SELECT COUNT(*)
        FROM DonHangOnline
        WHERE TrangThai = N'Đã xác nhận'";

                SqlCommand cmd = new SqlCommand(sql, conn);

                int soDonCanGiao =
                    Convert.ToInt32(cmd.ExecuteScalar());

                // Hiển thị
                lbl_so_dh_can_giao.Text =
                    soDonCanGiao.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đơn cần giao: " + ex.Message);
            }
        }

        // Hàm tải danh sách đơn hàng online mới
        private void LoadDonHangOnline()
        {
            try
            {
                SqlConnection conn = new SqlConnection(
                    @"Data Source=ADMIN-PC\SQLEXPRESS;
            Initial Catalog=QLNONGSAN1;
            Integrated Security=True");

                conn.Open();

                string sql = @"
        SELECT 
            dh.MaDonHang       AS [Mã đơn hàng],
            dh.NgayDat         AS [Ngày đặt],
            kh.HoTen           AS [Khách hàng],
            dh.TongThanhToan   AS [Tổng thanh toán],
            dh.TrangThai       AS [Trạng thái]
        FROM DonHangOnline dh
        INNER JOIN KhachHang kh
            ON dh.SoDienThoaiKhachHang = kh.SoDienThoai
        ORDER BY dh.NgayDat DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                datagrid_donhangonline.DataSource = dt;
                // Màu chữ cột mã đơn hàng
                datagrid_donhangonline.Columns["Mã đơn hàng"]
                    .DefaultCellStyle.ForeColor =
                    Color.FromArgb(26, 122, 53);

                datagrid_donhangonline.Columns["Mã đơn hàng"]
                    .DefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                // Format tiền
                datagrid_donhangonline.Columns["Tổng thanh toán"]
                    .DefaultCellStyle.Format = "N0";
                datagrid_donhangonline.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill;

                datagrid_donhangonline.RowTemplate.Height = 35;

                datagrid_donhangonline.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                datagrid_donhangonline.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                datagrid_donhangonline.ColumnHeadersHeight = 40;

                datagrid_donhangonline.EnableHeadersVisualStyles = false;

                datagrid_donhangonline.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(26, 122, 53);

                datagrid_donhangonline.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                datagrid_donhangonline.BorderStyle = BorderStyle.None;

                datagrid_donhangonline.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(245, 245, 245);

                datagrid_donhangonline.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                datagrid_donhangonline.ReadOnly = true;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load đơn hàng: " + ex.Message);
            }
        }
        private void Form_trang_chu_Load(object sender, EventArgs e)
        {
            LoadDoanhThuNgay();
            LoadDonHangMoi();
            LoadDonHangCanGiao();
            LoadDonHangOnline();

            lbl_ten_user.Text = hoTen;
            lbl_vaitro_user.Text = vaiTro;

            // Cho phép button có trạng thái checked
            btn_tao_don_hang.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;



            // Hover
            btn_tao_don_hang.HoverState.FillColor = Color.White;
            btn_tao_don_hang.HoverState.ForeColor = Color.Black;

            // Khi được click/chọn
            btn_tao_don_hang.CheckedState.FillColor = Color.White;
            btn_tao_don_hang.CheckedState.ForeColor = Color.Black;

            // Tắt màu xám khi nhấn
            btn_tao_don_hang.PressedColor = Color.White;

            // =========================
            // BTN ĐƠN HÀNG CẦN GIAO
            // =========================
            btn_don_hang_can_giao.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;

            btn_don_hang_can_giao.HoverState.FillColor = Color.White;
            btn_don_hang_can_giao.HoverState.ForeColor = Color.Black;

            btn_don_hang_can_giao.CheckedState.FillColor = Color.White;
            btn_don_hang_can_giao.CheckedState.ForeColor = Color.Black;

            btn_don_hang_can_giao.PressedColor = Color.White;
            // =========================
            // BTN QUẢN LÍ SẢN PHẨM
            // =========================
            btn_ql_sanpham.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;

            btn_ql_sanpham.HoverState.FillColor = Color.White;
            btn_ql_sanpham.HoverState.ForeColor = Color.Black;

            btn_ql_sanpham.CheckedState.FillColor = Color.White;
            btn_ql_sanpham.CheckedState.ForeColor = Color.Black;

            btn_ql_sanpham.PressedColor = Color.White;
            // =========================
            // BTN QUẢN LÍ HÓA ĐƠN
            // =========================
            btn_ql_hoadon.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;

            btn_ql_hoadon.HoverState.FillColor = Color.White;
            btn_ql_hoadon.HoverState.ForeColor = Color.Black;

            btn_ql_hoadon.CheckedState.FillColor = Color.White;
            btn_ql_hoadon.CheckedState.ForeColor = Color.Black;

            btn_ql_hoadon.PressedColor = Color.White;
            // =========================
            // BTN BÁO CÁO
            // =========================
            btn_baocao.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;

            btn_baocao.HoverState.FillColor = Color.White;
            btn_baocao.HoverState.ForeColor = Color.Black;

            btn_baocao.CheckedState.FillColor = Color.White;
            btn_baocao.CheckedState.ForeColor = Color.Black;

            btn_baocao.PressedColor = Color.White;
            // =========================
            // BTN NGƯỜI DÙNG
            // =========================
            btn_nguoidung.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;

            btn_nguoidung.HoverState.FillColor = Color.White;
            btn_nguoidung.HoverState.ForeColor = Color.Black;

            btn_nguoidung.CheckedState.FillColor = Color.White;
            btn_nguoidung.CheckedState.ForeColor = Color.Black;

            btn_nguoidung.PressedColor = Color.White;
        }



        private void btn_nguoidung_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q06"))
            {
                Form_ql_nguoidung f =
                    new Form_ql_nguoidung(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_tao_don_hang_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q01"))
            {
                Form_taodh_pos f =
                    new Form_taodh_pos(hoTen);


                this.Hide();

                f.ShowDialog(); // chờ form đóng

                this.Show();
                // =========================
                // LOAD LẠI DỮ LIỆU
                // =========================
                LoadDoanhThuNgay();
                LoadDonHangMoi();
                LoadDonHangOnline();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void Pic_close_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
        "Bạn có muốn thoát chương trình không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_taodh_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q01"))
            {
                Form_taodh_pos f =
                    new Form_taodh_pos(hoTen);


                this.Hide();

                f.ShowDialog(); // chờ form đóng

                this.Show();
                // =========================
                // LOAD LẠI DỮ LIỆU
                // =========================
                LoadDoanhThuNgay();
                LoadDonHangMoi();
                LoadDonHangOnline();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_ql_sanpham_Click(object sender, EventArgs e)
        {

            if (KiemTraQuyen(sdtDangNhap, "Q03"))
            {
                Form_ql_sanpham f =
                    new Form_ql_sanpham(hoTen, vaiTro);

                this.Hide();
                lbl_ten_user.Text = hoTen;
                lbl_vaitro_user.Text = vaiTro;
                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_sp_left_Click(object sender, EventArgs e)
        {
            Form_ql_sanpham f = new Form_ql_sanpham(hoTen, vaiTro);

            this.Hide();

            f.ShowDialog(); // Chờ form này đóng


            lbl_ten_user.Text = hoTen;
            lbl_vaitro_user.Text = vaiTro;

            this.Show();
        }

        private void btn_ql_hoadon_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q04"))
            {
                Form_ql_hoadon f =
                    new Form_ql_hoadon(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();
                lbl_ten_user.Text = hoTen;
                lbl_vaitro_user.Text = vaiTro;

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_ncc_left_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q07"))
            {
                Form_ql_nhacc f =
                    new Form_ql_nhacc(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_nguoidung_left_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q06"))
            {
                Form_ql_nguoidung f =
                    new Form_ql_nguoidung(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }



        private void btn_baocao_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q05"))
            {
                Form_baocao f =
                    new Form_baocao(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();
                lbl_ten_user.Text = hoTen;
                lbl_vaitro_user.Text = vaiTro;

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_ql_khachhang_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q09"))
            {
                Form_ql_khachhang f =
                    new Form_ql_khachhang(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_baocao_left_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q05"))
            {
                Form_baocao f =
                    new Form_baocao(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_donhangonline_left_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q02"))
            {
                Form_ql_dh_online f =
                    new Form_ql_dh_online(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();

                // =========================
                // LOAD LẠI DỮ LIỆU
                // =========================
                LoadDoanhThuNgay();
                LoadDonHangMoi();
                LoadDonHangCanGiao();
                LoadDonHangOnline();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void btn_dang_xuat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
        "Bạn có muốn đăng xuất không?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                // Xóa thông tin đăng nhập tạm
                Form_Dang_Nhap.SoDienThoaiDangNhap = "";
                Form_Dang_Nhap.HoTenDangNhap = "";
                Form_Dang_Nhap.VaiTroDangNhap = "";

                // Mở lại form đăng nhập
                Form_Dang_Nhap f = new Form_Dang_Nhap();

                f.Show();

                // Đóng form trang chủ
                this.Close();
            }
        }

        private void btn_don_hang_can_giao_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q02"))
            {
                Form_ql_donhang_cangiao f =
                    new Form_ql_donhang_cangiao(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();

                // =========================
                // LOAD LẠI DỮ LIỆU
                // =========================
                LoadDoanhThuNgay();
                LoadDonHangMoi();
                LoadDonHangCanGiao();
                LoadDonHangOnline();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

        private void PictureBox_phanhoikhachhang_Click(object sender, EventArgs e)
        {

        }

        private void btn_uudai_Click(object sender, EventArgs e)
        {
            if (KiemTraQuyen(sdtDangNhap, "Q02"))
            {
                Form_ql_uu_dai_voucher_gift f =
                    new Form_ql_uu_dai_voucher_gift(hoTen, vaiTro);

                this.Hide();

                f.ShowDialog();

                this.Show();

                // =========================
                // LOAD LẠI DỮ LIỆU
                // =========================
                LoadDoanhThuNgay();
                LoadDonHangMoi();
                LoadDonHangCanGiao();
                LoadDonHangOnline();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
            }
        }

       
    }
}

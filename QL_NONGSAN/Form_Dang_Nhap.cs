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
    public partial class Form_Dang_Nhap : Form
    {
        // =========================
        // LƯU THÔNG TIN ĐĂNG NHẬP
        // =========================
        public static string SoDienThoaiDangNhap = "";

        public static string HoTenDangNhap = "";

        public static string VaiTroDangNhap = "";


        public Form_Dang_Nhap()
        {
            InitializeComponent();
        }
        // Chuỗi kết nối SQL Server
        SqlConnection conn = new SqlConnection(
            @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True");

        bool hienMatKhau = false;

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string taikhoan = txt_sdt.Text.Trim(); // nhập SĐT hoặc Email
            string matkhau = txt_matkhau.Text.Trim();

            // Kiểm tra rỗng
            if (taikhoan == "" || matkhau == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();

                // =================================================
                // 1. KIỂM TRA NGƯỜI DÙNG (ADMIN / MANAGER)
                // =================================================
                string sqlND = @"SELECT * 
                                 FROM NguoiDung
                                 WHERE (SoDienThoai = @tk OR Email = @tk)
                                 AND MatKhau = @mk";

                SqlCommand cmdND = new SqlCommand(sqlND, conn);

                cmdND.Parameters.AddWithValue("@tk", taikhoan);
                cmdND.Parameters.AddWithValue("@mk", matkhau);

                SqlDataReader readerND = cmdND.ExecuteReader();

                if (readerND.Read())
                {
                    string hoten = readerND["HoTen"].ToString();
                    string vaitro = readerND["VaiTro"].ToString();
                    string sdt =
                     readerND["SoDienThoai"].ToString();

                    // =========================
                    // LƯU THÔNG TIN ĐĂNG NHẬP
                    // =========================
                    SoDienThoaiDangNhap = sdt;

                    HoTenDangNhap = hoten;

                    VaiTroDangNhap = vaitro;
                    readerND.Close();

                    MessageBox.Show("Đăng nhập thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Truyền dữ liệu qua form trang chủ
                    Form_trang_chu f = new Form_trang_chu(hoten, vaitro, sdt);

                    f.Show();

                    this.Hide();
                    return;
                }

                readerND.Close();

                // =================================================
                // 2. KIỂM TRA KHÁCH HÀNG
                // =================================================
                string sqlKH = @"SELECT * 
                                 FROM KhachHang
                                 WHERE (SoDienThoai = @tk OR Email = @tk)
                                 AND MatKhau = @mk";

                SqlCommand cmdKH = new SqlCommand(sqlKH, conn);

                cmdKH.Parameters.AddWithValue("@tk", taikhoan);
                cmdKH.Parameters.AddWithValue("@mk", matkhau);

                SqlDataReader readerKH = cmdKH.ExecuteReader();

                if (readerKH.Read())
                {
                    string tenkh = readerKH["HoTen"].ToString();
                    string sdtkh = readerKH["SoDienThoai"].ToString();   // ← Lấy SĐT

                    string anh = "";

                    if (readerKH["AnhDaiDien"] != DBNull.Value)
                    {
                        anh = readerKH["AnhDaiDien"].ToString();
                    }

                    readerKH.Close();

                    MessageBox.Show("Đăng nhập khách hàng thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Truyền dữ liệu sang form khách hàng
                    Form_trang_chu_KH fkh =
                        new Form_trang_chu_KH(tenkh, sdtkh, anh);

                    fkh.Show();

                    this.Hide();
                    return;
                }

                readerKH.Close();

                // =================================================
                // 3. SAI TÀI KHOẢN
                // =================================================
                MessageBox.Show("Sai số điện thoại/email hoặc mật khẩu!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        private void Form_Dang_Nhap_Load(object sender, EventArgs e)
        {
            // Mặc định ẩn mật khẩu
            txt_matkhau.PasswordChar = '*';

            // Icon mắt nhắm ban đầu
            txt_matkhau.IconRight = Properties.Resources.mat_nham;
        }

        private void txt_matkhau_IconRightClick(object sender, EventArgs e)
        {
            hienMatKhau = !hienMatKhau;

            if (hienMatKhau)
            {
                // Hiện mật khẩu
                txt_matkhau.PasswordChar = '\0';

                // Đổi icon mắt mở
                txt_matkhau.IconRight = Properties.Resources.mat_mo;
            }
            else
            {
                // Ẩn mật khẩu
                txt_matkhau.PasswordChar = '*';

                // Đổi icon mắt nhắm
                txt_matkhau.IconRight = Properties.Resources.mat_nham;
            }
        }

        private void checkbox_ghi_nho_dn_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbox_ghi_nho_dn.Checked)
            {
                MessageBox.Show("Đã bật ghi nhớ đăng nhập!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void linklabel_dang_ki_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng kí
            Form_dang_ki f = new Form_dang_ki();
            f.Show();

            // Ẩn form đăng nhập
            this.Hide();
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
    }
}

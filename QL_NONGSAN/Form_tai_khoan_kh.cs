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
    public partial class Form_tai_khoan_kh : Form
    {
        public Form_tai_khoan_kh(string ten, string sdt, string anh)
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



        private void LoadThongTinKhachHang()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
SELECT *
FROM KhachHang
WHERE SoDienThoai = @sdt";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@sdt", sdtKH);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txt_hoten.Text =
                        dr["HoTen"].ToString();

                    txt_sdt.Text =
                        dr["SoDienThoai"].ToString();

                    txt_email.Text =
                        dr["Email"].ToString();

                    txt_diachi.Text =
                        dr["DiaChi"].ToString();

                    txt_mk.Text =
                        dr["MatKhau"].ToString();

                    // không cho sửa
                    txt_mk.ReadOnly = true;

                    txt_sdt.ReadOnly = true;

                    // load ảnh
                    string tenAnh =
                        dr["AnhDaiDien"].ToString();

                    if (!string.IsNullOrEmpty(tenAnh))
                    {
                        string duongDan =
                            Path.Combine(
                            @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_KH\",
                            tenAnh);

                        if (File.Exists(duongDan))
                        {
                            CirclePictureBox_anhdaidien.Image =
                                Image.FromFile(duongDan);
                        }
                    }
                }

                dr.Close();
            }
        }

        private void Form_tai_khoan_kh_Load(object sender, EventArgs e)
        {
            LoadThongTinKhachHang();
        }

        string tenAnhMoi = "";

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_capnhat_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn =
        new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
UPDATE KhachHang
SET
    HoTen = @ten,
    Email = @email,
    DiaChi = @diachi,
    AnhDaiDien = @anh
WHERE SoDienThoai = @sdt";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ten",
                    txt_hoten.Text.Trim());

                cmd.Parameters.AddWithValue("@email",
                    txt_email.Text.Trim());

                cmd.Parameters.AddWithValue("@diachi",
                    txt_diachi.Text.Trim());

                cmd.Parameters.AddWithValue("@sdt",
                    txt_sdt.Text.Trim());

                // nếu chưa đổi ảnh
                if (string.IsNullOrEmpty(tenAnhMoi))
                {
                    tenAnhMoi = anhDaiDien;
                }

                cmd.Parameters.AddWithValue("@anh",
                    tenAnhMoi);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Cập nhật thông tin thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void CirclePictureBox_anhdaidien_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter =
                "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CirclePictureBox_anhdaidien.Image =
                    Image.FromFile(ofd.FileName);

                tenAnhMoi = Path.GetFileName(ofd.FileName);

                string thuMucLuu =
                    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_KH\";

                // tạo thư mục nếu chưa có
                if (!Directory.Exists(thuMucLuu))
                {
                    Directory.CreateDirectory(thuMucLuu);
                }

                string duongDanMoi =
                    Path.Combine(thuMucLuu, tenAnhMoi);

                File.Copy(ofd.FileName,
                    duongDanMoi,
                    true);
            }
        }

        private void btn_chinhsach_dathang_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM THÊM KHÁCH HÀNG
            Form_chinhsach_dathang frm =
      new Form_chinhsach_dathang();

            frm.StartPosition = FormStartPosition.CenterScreen;
            // QUAN TRỌNG
            frm.Owner = blur;

            frm.ShowDialog();

            // Đóng lớp phủ khi tắt form
            blur.Close();
        }

        private void btn_cs_thanhvien_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM THÊM KHÁCH HÀNG
            Form_chinhsach_tv frm =
      new Form_chinhsach_tv();

            frm.StartPosition = FormStartPosition.CenterScreen;
            // QUAN TRỌNG
            frm.Owner = blur;

            frm.ShowDialog();

            // Đóng lớp phủ khi tắt form
            blur.Close();
        }

        private void btn_cs_baomat_Click(object sender, EventArgs e)
        {
            // FORM NỀN MỜ
            Form_Blur_Background blur =
                new Form_Blur_Background();

            blur.Size = this.Size;

            blur.Location = this.Location;

            blur.Show();

            // FORM THÊM KHÁCH HÀNG
            Form_chinhsach_bm frm =
      new Form_chinhsach_bm();

            frm.StartPosition = FormStartPosition.CenterScreen;
            // QUAN TRỌNG
            frm.Owner = blur;

            frm.ShowDialog();

            // Đóng lớp phủ khi tắt form
            blur.Close();
        }

        private void btn_mk_moi_Click(object sender, EventArgs e)
        {
            string mkHienTai = txt_mk_hientai.Text.Trim();

            string mkMoi = txt_mk_moi.Text.Trim();

            if (mkHienTai == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu hiện tại!");

                txt_mk_hientai.Focus();

                return;
            }

            if (mkMoi == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu mới!");

                txt_mk_moi.Focus();

                return;
            }

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                // kiểm tra mật khẩu hiện tại
                string sqlCheck = @"
SELECT COUNT(*)
FROM KhachHang
WHERE SoDienThoai = @sdt
AND MatKhau = @mk";

                SqlCommand cmdCheck =
                    new SqlCommand(sqlCheck, conn);

                cmdCheck.Parameters.AddWithValue("@sdt", sdtKH);

                cmdCheck.Parameters.AddWithValue("@mk", mkHienTai);

                int count =
                    Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show(
                        "Mật khẩu hiện tại không đúng!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txt_mk_hientai.Clear();

                    txt_mk_hientai.Focus();

                    return;
                }

                // cập nhật mật khẩu mới
                string sqlUpdate = @"
UPDATE KhachHang
SET MatKhau = @mkmoi
WHERE SoDienThoai = @sdt";

                SqlCommand cmdUpdate =
                    new SqlCommand(sqlUpdate, conn);

                cmdUpdate.Parameters.AddWithValue("@mkmoi", mkMoi);

                cmdUpdate.Parameters.AddWithValue("@sdt", sdtKH);

                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show(
                    "Đổi mật khẩu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // cập nhật textbox hiển thị mật khẩu
                txt_mk.Text = mkMoi;

                txt_mk_hientai.Clear();

                txt_mk_moi.Clear();
            }
        }

        private void btn_xoa_mk_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
         "Bạn có chắc muốn xóa tài khoản?",
         "Xác nhận",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Warning);

            if (rs == DialogResult.No)
                return;

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
DELETE FROM KhachHang
WHERE SoDienThoai = @sdt";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sdt", sdtKH);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show(
                "Đã xóa tài khoản!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // reset thông tin đăng nhập
            Form_Dang_Nhap.SoDienThoaiDangNhap = "";
            Form_Dang_Nhap.HoTenDangNhap = "";
            Form_Dang_Nhap.VaiTroDangNhap = "";

            // đóng form chủ khách hàng
            if (this.Owner != null)
            {
                this.Owner.Close();
            }

            // mở đăng nhập
            Form_Dang_Nhap frm =
                new Form_Dang_Nhap();

            frm.Show();

            this.Close();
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
                // reset thông tin đăng nhập
                Form_Dang_Nhap.SoDienThoaiDangNhap = "";
                Form_Dang_Nhap.HoTenDangNhap = "";
                Form_Dang_Nhap.VaiTroDangNhap = "";

                // đóng form cha (trang chủ khách hàng)
                if (this.Owner != null)
                {
                    this.Owner.Hide();
                }

                // ẩn form hiện tại
                this.Hide();

                // mở form đăng nhập
                Form_Dang_Nhap frm = new Form_Dang_Nhap();

                frm.Show();

                // đóng form tài khoản
                this.Close();
            }
        }
    }
}

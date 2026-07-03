using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QL_NONGSAN
{
    public partial class Form_dang_ki : Form
    {
        public Form_dang_ki()
        {
            InitializeComponent();
        }
        // Chuỗi kết nối SQL Server
        SqlConnection conn = new SqlConnection(
            @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True");

        bool kichHoatTaiKhoan = false;

        private void Form_dang_ki_Load(object sender, EventArgs e)
        {
            // Ban đầu khóa nút đăng ký
            btn_dangkyngay.Enabled = false;
            txt_mk_dki.PasswordChar = '*';
            txt_xn_lai_mk.PasswordChar = '*';
        }

        // =====================================================
        // CHECKBOX ĐỒNG Ý
        // =====================================================
        private void checkbox_dong_y_dk_CheckedChanged(object sender, EventArgs e)
        {
            btn_dangkyngay.Enabled = checkbox_dong_y_dk.Checked;
        }

        // =====================================================
        // ĐĂNG KÝ
        // =====================================================
        private void btn_dangkyngay_Click(object sender, EventArgs e)
        {
            string hoten = txt_hoten_dangki.Text.Trim();
            string sdt = txt_sdt_dki.Text.Trim();
            string diachi = txt_diachi_dki.Text.Trim();
            string email = txt_email_dki.Text.Trim();
            string matkhau = txt_mk_dki.Text.Trim();
            string xacnhan = txt_xn_lai_mk.Text.Trim();



            // =====================================================
            // KIỂM TRA RỖNG
            // =====================================================
            if (hoten == "" || sdt == "" || diachi == "" ||
                email == "" || matkhau == "" || xacnhan == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // =====================================================
            // KIỂM TRA EMAIL
            // =====================================================
            string patternEmail = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";

            if (!Regex.IsMatch(email, patternEmail))
            {
                MessageBox.Show("Email không đúng định dạng!\nVí dụ: abc@gmail.com",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // =====================================================
            // KIỂM TRA MẬT KHẨU
            // ít nhất 8 ký tự
            // có chữ
            // có số
            // có ký tự đặc biệt
            // =====================================================
            string patternMK =
                @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$";

            if (!Regex.IsMatch(matkhau, patternMK))
            {
                MessageBox.Show(
                    "Mật khẩu phải:\n" +
                    "- Có ít nhất 8 ký tự\n" +
                    "- Có chữ cái\n" +
                    "- Có chữ số\n" +
                    "- Có ký tự đặc biệt",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // =====================================================
            // KIỂM TRA XÁC NHẬN MẬT KHẨU
            // =====================================================
            if (matkhau != xacnhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            try
            {
                conn.Open();

                // =====================================================
                // CASE 1: KÍCH HOẠT
                // =====================================================
                if (kichHoatTaiKhoan)
                {
                    string sqlUpdate = @"
        UPDATE KhachHang
        SET MatKhau = @mk,
            DaDangKyOnline = 1
        WHERE SoDienThoai = @sdt";

                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@mk", matkhau);
                    cmdUpdate.Parameters.AddWithValue("@sdt", sdt);

                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show("Kích hoạt tài khoản thành công!");

                    kichHoatTaiKhoan = false;
                    return;
                }

                // =====================================================
                // CASE 2: KIỂM TRA TỒN TẠI
                // =====================================================
                string sqlCheck = @"
    SELECT HoTen, DiaChi, Email, DaDangKyOnline
    FROM KhachHang
    WHERE SoDienThoai = @sdt";

                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                cmdCheck.Parameters.AddWithValue("@sdt", sdt);

                SqlDataReader reader = cmdCheck.ExecuteReader();

                if (reader.Read())
                {
                    bool daDangKy = Convert.ToBoolean(reader["DaDangKyOnline"]);

                    if (daDangKy)
                    {
                        reader.Close();
                        MessageBox.Show("Tài khoản đã tồn tại!");
                        return;
                    }

                    txt_hoten_dangki.Text = reader["HoTen"].ToString();
                    txt_diachi_dki.Text = reader["DiaChi"].ToString();
                    txt_email_dki.Text = reader["Email"].ToString();

                    reader.Close();

                    kichHoatTaiKhoan = true;

                    txt_hoten_dangki.Enabled = false;
                    txt_sdt_dki.Enabled = false;
                    txt_diachi_dki.Enabled = false;

                    MessageBox.Show
                        ("Thông tin của khách hàng đã có trên hệ thống.\n" 
                        + "Vui lòng tạo mật khẩu để kích hoạt tài khoản mua hàng online.",
                        "Kích hoạt tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                reader.Close();

                // =====================================================
                // CASE 3: ĐĂNG KÝ MỚI
                // =====================================================
                string sqlInsert = @"
    INSERT INTO KhachHang
    (SoDienThoai, HoTen, MatKhau, Email, DiaChi, DaDangKyOnline)
    VALUES
    (@sdt, @hoten, @mk, @email, @diachi, 1)";

                SqlCommand cmd = new SqlCommand(sqlInsert, conn);

                cmd.Parameters.AddWithValue("@sdt", sdt);
                cmd.Parameters.AddWithValue("@hoten", hoten);
                cmd.Parameters.AddWithValue("@mk", matkhau);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@diachi", diachi);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Đăng ký thành công!");
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }


        }

        private void ResetForm()
        {
            txt_hoten_dangki.Clear();
            txt_sdt_dki.Clear();
            txt_diachi_dki.Clear();
            txt_email_dki.Clear();
            txt_mk_dki.Clear();
            txt_xn_lai_mk.Clear();

            txt_hoten_dangki.Enabled = true;
            txt_sdt_dki.Enabled = true;
            txt_diachi_dki.Enabled = true;

            kichHoatTaiKhoan = false;
        }

        private void txt_sdt_dki_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void linkLabel_dangnhapngay_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng nhập
            Form_Dang_Nhap f = new Form_Dang_Nhap();
            f.Show();

            // Ẩn form đăng ký
            this.Hide();
        }
    }
}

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
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;
namespace QL_NONGSAN
{
    public partial class Form_ql_nguoidung : Form
    {

        string hoTen;
        string vaiTro;

        public Form_ql_nguoidung(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";


        private void Form_ql_nguoidung_Load(object sender, EventArgs e)
        {
            TimKiemNguoiDung();
            HienThiNguoiDung();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void TimKiemNguoiDung()
        {
            try
            {
                SqlConnection conn = new SqlConnection(connectionString);

                string sql = @"
        SELECT 
            SoDienThoai AS N'Số điện thoại',
            HoTen AS N'Họ tên',
            MatKhau AS N'Mật khẩu',
            Email AS N'Email',
            DiaChi AS N'Địa chỉ',
            VaiTro AS N'Vai trò'
        FROM NguoiDung
        WHERE 
            SoDienThoai LIKE @tk
            OR HoTen LIKE @tk
            OR VaiTro LIKE @tk";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue("@tk",
                    "%" + txt_timkiem_nguoidung.Text.Trim() + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                datagrid_nguoidung.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }
        private void txt_timkiem_nguoidung_TextChanged(object sender, EventArgs e)
        {
            if (txt_timkiem_nguoidung.Text.Trim() == "")
            {
                HienThiNguoiDung();
            }
            else
            {
                TimKiemNguoiDung();
            }
        }

        void HienThiNguoiDung()
        {
            try
            {
                SqlConnection conn = new SqlConnection(connectionString);

                string sql = @"
        SELECT 
            SoDienThoai AS N'Số điện thoại',
            HoTen AS N'Họ tên',
            MatKhau AS N'Mật khẩu',
            Email AS N'Email',
            DiaChi AS N'Địa chỉ',
            VaiTro AS N'Vai trò'
        FROM NguoiDung";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                datagrid_nguoidung.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message);
            }
        }



        void ThemQuyen(SqlConnection conn, string sdt, string maquyen)
        {
            string sql = @"INSERT INTO PhanQuyenNguoiDung
                   (SoDienThoai, MaQuyen)
                   VALUES
                   (@sdt, @mq)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sdt", sdt);
            cmd.Parameters.AddWithValue("@mq", maquyen);

            cmd.ExecuteNonQuery();
        }

        void LoadQuyenNguoiDung(string sdt)
        {
            // reset checkbox trước
            checkbox_taodonhangmoi.Checked = false;
            checkBox_ql_donhangonline.Checked = false;
            checkbox_ql_sp.Checked = false;
            checkbox_ql_hd.Checked = false;
            checkbox_baocao.Checked = false;
            checkbox_ql_user.Checked = false;
            checkbox_ql_ncc.Checked = false;
            checkbox_ql_kho.Checked = false;
            checkbox_ql_kh.Checked = false;

            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
        SELECT MaQuyen
        FROM PhanQuyenNguoiDung
        WHERE SoDienThoai = @sdt";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sdt", sdt);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string maquyen =
                        reader["MaQuyen"].ToString();

                    switch (maquyen)
                    {
                        case "Q01":
                            checkbox_taodonhangmoi.Checked = true;
                            break;

                        case "Q02":
                            checkBox_ql_donhangonline.Checked = true;
                            break;

                        case "Q03":
                            checkbox_ql_sp.Checked = true;
                            break;

                        case "Q04":
                            checkbox_ql_hd.Checked = true;
                            break;

                        case "Q05":
                            checkbox_baocao.Checked = true;
                            break;

                        case "Q06":
                            checkbox_ql_user.Checked = true;
                            break;

                        case "Q07":
                            checkbox_ql_ncc.Checked = true;
                            break;

                        case "Q08":
                            checkbox_ql_kho.Checked = true;
                            break;

                        case "Q09":
                            checkbox_ql_kh.Checked = true;
                            break;
                    }
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load quyền: " + ex.Message);
            }
        }

        void LamMoi()
        {
            txt_ten_nguoi_dung.Clear();
            txt_sdt.Clear();
            txt_mk.Clear();
            txt_email.Clear();
            txt_dia_chi.Clear();
            txt_vai_tro.Clear();

            checkbox_taodonhangmoi.Checked = false;
            checkBox_ql_donhangonline.Checked = false;
            checkbox_ql_sp.Checked = false;
            checkbox_ql_hd.Checked = false;
            checkbox_baocao.Checked = false;
            checkbox_ql_user.Checked = false;
            checkbox_ql_kho.Checked = false;
            checkbox_ql_ncc.Checked = false;
            checkbox_ql_kh.Checked = false;
            checkbox_tatca.Checked = false;
        }



        private void btn_them_user_Click(object sender, EventArgs e)
        {
            LamMoi();

            txt_ten_nguoi_dung.Focus();
        }

        private void checkbox_tatca_CheckedChanged(object sender, EventArgs e)
        {
            bool check = checkbox_tatca.Checked;

            checkbox_taodonhangmoi.Checked = check;
            checkBox_ql_donhangonline.Checked = check;
            checkbox_ql_sp.Checked = check;
            checkbox_ql_hd.Checked = check;
            checkbox_baocao.Checked = check;
            checkbox_ql_user.Checked = check;
            checkbox_ql_ncc.Checked = check;
            checkbox_ql_kho.Checked = check;
            checkbox_ql_kh.Checked = check;
        }

        private void btn_luu_tt_user_Click(object sender, EventArgs e)
        {
            try
            {
                // kiểm tra dữ liệu rỗng
                if (txt_ten_nguoi_dung.Text.Trim() == "" ||
                    txt_sdt.Text.Trim() == "" ||
                    txt_mk.Text.Trim() == "" ||
                    txt_vai_tro.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                SqlConnection conn = new SqlConnection(connectionString);

                conn.Open();

                // =========================
                // KIỂM TRA SĐT ĐÃ TỒN TẠI
                // =========================
                string checkSql =
                    "SELECT COUNT(*) FROM NguoiDung WHERE SoDienThoai=@sdt";

                SqlCommand checkCmd =
                    new SqlCommand(checkSql, conn);

                checkCmd.Parameters.AddWithValue("@sdt",
                    txt_sdt.Text.Trim());

                int dem = (int)checkCmd.ExecuteScalar();

                if (dem > 0)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại!");
                    conn.Close();
                    return;
                }

                // =========================
                // THÊM NGƯỜI DÙNG
                // =========================
                string sql = @"INSERT INTO NguoiDung
        (
            SoDienThoai,
            HoTen,
            MatKhau,
            Email,
            DiaChi,
            VaiTro
        )
        VALUES
        (
            @sdt,
            @ten,
            @mk,
            @email,
            @diachi,
            @vaitro
        )";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sdt",
                    txt_sdt.Text.Trim());

                cmd.Parameters.AddWithValue("@ten",
                    txt_ten_nguoi_dung.Text.Trim());

                cmd.Parameters.AddWithValue("@mk",
                    txt_mk.Text.Trim());

                cmd.Parameters.AddWithValue("@email",
                    txt_email.Text.Trim());

                cmd.Parameters.AddWithValue("@diachi",
                    txt_dia_chi.Text.Trim());

                cmd.Parameters.AddWithValue("@vaitro",
                    txt_vai_tro.Text.Trim());

                cmd.ExecuteNonQuery();

                // =========================
                // PHÂN QUYỀN
                // =========================

                if (checkbox_taodonhangmoi.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q01");
                }

                if (checkBox_ql_donhangonline.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q02");
                }

                if (checkbox_ql_sp.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q03");
                }

                if (checkbox_ql_hd.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q04");
                }

                if (checkbox_baocao.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q05");
                }

                if (checkbox_ql_user.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q06");
                }

                if (checkbox_ql_ncc.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q07");
                }

                if (checkbox_ql_kho.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q08");
                }

                if (checkbox_ql_kh.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q09");
                }

                conn.Close();

                MessageBox.Show("Thêm người dùng thành công!");

                HienThiNguoiDung();

                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_sua_tt_user_Click(object sender, EventArgs e)
        {
            try
            {
                // kiểm tra dữ liệu
                if (txt_sdt.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần sửa!");
                    return;
                }

                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                // =========================
                // UPDATE NGƯỜI DÙNG
                // =========================
                string sql = @"
        UPDATE NguoiDung
        SET
            HoTen = @ten,
            MatKhau = @mk,
            Email = @email,
            DiaChi = @diachi,
            VaiTro = @vaitro
        WHERE SoDienThoai = @sdt";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sdt",
                    txt_sdt.Text.Trim());

                cmd.Parameters.AddWithValue("@ten",
                    txt_ten_nguoi_dung.Text.Trim());

                cmd.Parameters.AddWithValue("@mk",
                    txt_mk.Text.Trim());

                cmd.Parameters.AddWithValue("@email",
                    txt_email.Text.Trim());

                cmd.Parameters.AddWithValue("@diachi",
                    txt_dia_chi.Text.Trim());

                cmd.Parameters.AddWithValue("@vaitro",
                    txt_vai_tro.Text.Trim());

                cmd.ExecuteNonQuery();

                // =========================
                // XÓA QUYỀN CŨ
                // =========================
                string sqlXoaQuyen =
                    "DELETE FROM PhanQuyenNguoiDung WHERE SoDienThoai=@sdt";

                SqlCommand cmdXoa =
                    new SqlCommand(sqlXoaQuyen, conn);

                cmdXoa.Parameters.AddWithValue("@sdt",
                    txt_sdt.Text.Trim());

                cmdXoa.ExecuteNonQuery();

                // =========================
                // THÊM QUYỀN MỚI
                // =========================

                if (checkbox_taodonhangmoi.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q01");
                }

                if (checkBox_ql_donhangonline.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q02");
                }

                if (checkbox_ql_sp.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q03");
                }

                if (checkbox_ql_hd.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q04");
                }

                if (checkbox_baocao.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q05");
                }

                if (checkbox_ql_user.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q06");
                }

                if (checkbox_ql_ncc.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q07");
                }

                if (checkbox_ql_kho.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q08");
                }

                if (checkbox_ql_kh.Checked)
                {
                    ThemQuyen(conn, txt_sdt.Text.Trim(), "Q09");
                }

                conn.Close();

                MessageBox.Show("Sửa thông tin thành công!");

                HienThiNguoiDung();

                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void datagrid_nguoidung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    datagrid_nguoidung.Rows[e.RowIndex];

                txt_sdt.Text =
                    row.Cells["Số điện thoại"].Value.ToString();

                txt_ten_nguoi_dung.Text =
                    row.Cells["Họ tên"].Value.ToString();

                txt_mk.Text =
                    row.Cells["Mật khẩu"].Value.ToString();

                txt_email.Text =
                    row.Cells["Email"].Value.ToString();

                txt_dia_chi.Text =
                    row.Cells["Địa chỉ"].Value.ToString();

                txt_vai_tro.Text =
                    row.Cells["Vai trò"].Value.ToString();
                // LOAD QUYỀN
                LoadQuyenNguoiDung(txt_sdt.Text.Trim());
            }
        }

        private void btn_xoa_user_Click(object sender, EventArgs e)
        {
            try
            {
                // kiểm tra đã chọn user chưa
                if (txt_sdt.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần xóa!");
                    return;
                }

                // xác nhận xóa
                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn xóa người dùng này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                {
                    return;
                }

                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                // =========================
                // XÓA PHÂN QUYỀN TRƯỚC
                // =========================
                string sqlXoaQuyen = @"
DELETE FROM PhanQuyenNguoiDung
WHERE SoDienThoai = @sdt";

                SqlCommand cmdXoaQuyen =
                    new SqlCommand(sqlXoaQuyen, conn);

                cmdXoaQuyen.Parameters.AddWithValue(
                    "@sdt",
                    txt_sdt.Text.Trim());

                cmdXoaQuyen.ExecuteNonQuery();

                // =========================
                // XÓA NGƯỜI DÙNG
                // =========================
                string sqlXoaNguoiDung = @"
DELETE FROM NguoiDung
WHERE SoDienThoai = @sdt";

                SqlCommand cmdXoaNguoiDung =
                    new SqlCommand(sqlXoaNguoiDung, conn);

                cmdXoaNguoiDung.Parameters.AddWithValue(
                    "@sdt",
                    txt_sdt.Text.Trim());

                cmdXoaNguoiDung.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Xóa người dùng thành công!");

                // load lại dữ liệu
                HienThiNguoiDung();

                // xóa trắng ô nhập
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}

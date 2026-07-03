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
    public partial class Form_luu_tt_kh_moi : Form
    {
        Form_taodh_pos formPOS;
        public Form_luu_tt_kh_moi(Form_taodh_pos f)
        {
            InitializeComponent();

            formPOS = f;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";


        private void Form_luu_tt_kh_moi_Load(object sender, EventArgs e)
        {

        }

        private void btn_luu_tt_Click(object sender, EventArgs e)
        {
            string tenKH =
      txt_luu_tenkh.Text.Trim();

            string sdt =
                txt_luu_sdt_kh.Text.Trim();

            string diaChi =
                txt_luu_dc_kh.Text.Trim();

            // =========================
            // KIỂM TRA RỖNG
            // =========================
            if (tenKH == "" || sdt == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập tên và số điện thoại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // =========================
                    // KIỂM TRA TRÙNG SĐT
                    // =========================
                    string checkSql = @"
SELECT COUNT(*)
FROM KhachHang
WHERE SoDienThoai = @sdt";

                    SqlCommand cmdCheck =
                        new SqlCommand(checkSql, conn);

                    cmdCheck.Parameters.AddWithValue("@sdt", sdt);

                    int dem =
                        Convert.ToInt32(
                            cmdCheck.ExecuteScalar());

                    if (dem > 0)
                    {
                        MessageBox.Show(
                            "Số điện thoại đã tồn tại!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    // =========================
                    // THÊM KHÁCH HÀNG POS
                    // =========================
                    string sql = @"
INSERT INTO KhachHang
(
    SoDienThoai,
    HoTen,
    DiaChi,
    DaDangKyOnline
)
VALUES
(
    @sdt,
    @ten,
    @dc,
    0
)";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@sdt", sdt);

                    cmd.Parameters.AddWithValue("@ten", tenKH);

                    cmd.Parameters.AddWithValue("@dc", diaChi);

                    cmd.ExecuteNonQuery();

                    // =========================
                    // GỬI DỮ LIỆU VỀ FORM POS
                    // =========================
                    formPOS.HienThiThongTinKhachHang(
                        tenKH,
                        sdt,
                        diaChi);

                    MessageBox.Show(
                        "Lưu khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message);
            }
        }

        private void btn_x_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

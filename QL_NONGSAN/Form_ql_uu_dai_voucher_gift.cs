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
using System.Globalization;

namespace QL_NONGSAN
{
    public partial class Form_ql_uu_dai_voucher_gift : Form
    {
        string hoTen;
        string vaiTro;

        public Form_ql_uu_dai_voucher_gift(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";


        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string maVoucherDangChon = "";
        bool dangThemMoi = false;

        private void LoadVoucher()
        {
            flowLayoutPanel_voucher.Controls.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM Voucher";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    Panel card = TaoCardVoucher(row);

                    flowLayoutPanel_voucher.Controls.Add(card);
                }
            }
        }

        private void Voucher_Click(object sender, EventArgs e)
        {
            string maVC = "";

            if (sender is Control)
            {
                maVC = ((Control)sender).Tag.ToString();
            }

            HienThiThongTinVoucher(maVC);
        }

        private void HienThiThongTinVoucher(string maVC)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT * FROM Voucher
                       WHERE MaVoucher=@MaVoucher";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaVoucher", maVC);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    maVoucherDangChon = maVC;

                    txt_ma_voucher.Text = rd["MaVoucher"].ToString();
                    txt_ten_voucher.Text = rd["TenVoucher"].ToString();

                    txt_gtri_giam.Text =
                        rd["GiaTriGiam"].ToString();

                    txt_diem_can_doi.Text =
                        rd["DiemCanDoi"].ToString();

                    txt_soluong.Text =
                        rd["SoLuong"].ToString();

                    datetime_ngaybatdau.Value =
                        Convert.ToDateTime(rd["NgayBatDau"]);

                    datetime_ngayket_thuc.Value =
                        Convert.ToDateTime(rd["NgayKetThuc"]);

                    txt_trangthai.Text =
                        rd["TrangThai"].ToString();

                    dangThemMoi = false;
                }
            }
        }

        private void ClearVoucher()
        {
            txt_ma_voucher.Clear();
            txt_ten_voucher.Clear();
            txt_gtri_giam.Clear();
            txt_diem_can_doi.Clear();
            txt_soluong.Clear();
            txt_trangthai.Clear();

            datetime_ngaybatdau.Value = DateTime.Now;
            datetime_ngayket_thuc.Value = DateTime.Now;

            maVoucherDangChon = "";
        }
        private Panel TaoCardVoucher(DataRow row)
        {
            Panel card = new Panel();

            card.Width = 330;
            card.Height = 180;

            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(10);

            // ===== Tiêu đề =====
            Label lblTen = new Label();
            lblTen.Text = row["TenVoucher"].ToString();
            lblTen.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTen.ForeColor = Color.FromArgb(34, 139, 34);
            lblTen.Location = new Point(15, 15);
            lblTen.AutoSize = true;

            // ===== Giá trị giảm =====
            Label lblGiam = new Label();
            lblGiam.Text = "💸 Giảm: "
                + Convert.ToDecimal(row["GiaTriGiam"])
                .ToString("N0") + "đ";

            lblGiam.Font = new Font("Segoe UI", 10);
            lblGiam.Location = new Point(15, 50);
            lblGiam.AutoSize = true;

            // ===== Điểm đổi =====
            Label lblDiem = new Label();
            lblDiem.Text = "⭐ Điểm đổi: "
                + row["DiemCanDoi"].ToString();

            lblDiem.Font = new Font("Segoe UI", 10);
            lblDiem.Location = new Point(15, 80);
            lblDiem.AutoSize = true;

            // ===== Số lượng =====
            int tong = Convert.ToInt32(row["SoLuong"]);

            Label lblSL = new Label();
            lblSL.Text = "Số lượng còn: " + tong;
            lblSL.Location = new Point(15, 110);
            lblSL.AutoSize = true;

            // ===== Progress =====
            ProgressBar progress = new ProgressBar();
            progress.Width = 280;
            progress.Height = 12;
            progress.Location = new Point(15, 135);

            progress.Maximum = tong;

            int daDung = 0;
            progress.Value = daDung;

            // ===== Trạng thái =====
            Label lblTrangThai = new Label();

            lblTrangThai.Text = row["TrangThai"].ToString();

            lblTrangThai.AutoSize = false;
            lblTrangThai.Size = new Size(90, 25);

            lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;

            lblTrangThai.Location = new Point(220, 15);

            if (row["TrangThai"].ToString() == "Hoạt động")
            {
                lblTrangThai.BackColor = Color.SeaGreen;
                lblTrangThai.ForeColor = Color.White;
            }
            else
            {
                lblTrangThai.BackColor = Color.Gray;
                lblTrangThai.ForeColor = Color.White;
            }

            // ===== Hover =====
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(240, 255, 240);
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            card.Controls.Add(lblTen);
            card.Controls.Add(lblGiam);
            card.Controls.Add(lblDiem);
            card.Controls.Add(lblSL);
            card.Controls.Add(progress);
            card.Controls.Add(lblTrangThai);

            // Click chọn voucher
            card.Tag = row["MaVoucher"].ToString();

            card.Click += Voucher_Click;

            foreach (Control c in card.Controls)
            {
                c.Tag = row["MaVoucher"].ToString();
                card.Click += Voucher_Click;
            }

            card.Paint += (s, e) =>
            {
                card.Region = new Region(
                    GetRoundRect(
                        new Rectangle(0, 0, card.Width, card.Height),
                        20));
            };

            return card;
        }
        private GraphicsPath GetRoundRect(Rectangle r, int d)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            
            path.CloseFigure();

            return path;
        }

        private void CardVoucher_Click(object sender, EventArgs e)
        {
            Control ctr = sender as Control;

            string maVoucher = "";

            if (ctr.Parent is Panel)
                maVoucher = ctr.Parent.Tag.ToString();
            else
                maVoucher = ctr.Tag.ToString();

            LoadThongTinVoucher(maVoucher);
        }

        private void LoadThongTinVoucher(string maVoucher)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                @"SELECT *
          FROM Voucher
          WHERE MaVoucher=@MaVoucher";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaVoucher", maVoucher);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txt_ma_voucher.Text = rd["MaVoucher"].ToString();
                    txt_ten_voucher.Text = rd["TenVoucher"].ToString();
                    txt_gtri_giam.Text = rd["GiaTriGiam"].ToString();
                    txt_diem_can_doi.Text = rd["DiemCanDoi"].ToString();
                    txt_soluong.Text = rd["SoLuong"].ToString();

                    datetime_ngaybatdau.Value =
                        Convert.ToDateTime(rd["NgayBatDau"]);

                    datetime_ngayket_thuc.Value =
                        Convert.ToDateTime(rd["NgayKetThuc"]);

                    txt_trangthai.Text = rd["TrangThai"].ToString();
                }

                rd.Close();
            }
        }








        private void Form_ql_uu_dai_voucher_gift_Load(object sender, EventArgs e)
        {
            LoadVoucher();

        }

        private void btn_themmoi_voucher_Click(object sender, EventArgs e)
        {
            ClearVoucher();

            dangThemMoi = true;

            txt_ma_voucher.Focus();
        }

        private void btn_luu_tt_Click(object sender, EventArgs e)
        {
            if (!dangThemMoi)
            {
                MessageBox.Show("Hãy bấm Thêm mới trước.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
        INSERT INTO Voucher
        (
            MaVoucher,
            TenVoucher,
            GiaTriGiam,
            DiemCanDoi,
            SoLuong,
            NgayBatDau,
            NgayKetThuc,
            TrangThai
        )
        VALUES
        (
            @MaVoucher,
            @TenVoucher,
            @GiaTriGiam,
            @DiemCanDoi,
            @SoLuong,
            @NgayBatDau,
            @NgayKetThuc,
            @TrangThai
        )";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaVoucher",
                    txt_ma_voucher.Text);

                cmd.Parameters.AddWithValue("@TenVoucher",
                    txt_ten_voucher.Text);

                cmd.Parameters.AddWithValue("@GiaTriGiam",
                    decimal.Parse(txt_gtri_giam.Text));

                cmd.Parameters.AddWithValue("@DiemCanDoi",
                    int.Parse(txt_diem_can_doi.Text));

                cmd.Parameters.AddWithValue("@SoLuong",
                    int.Parse(txt_soluong.Text));

                cmd.Parameters.AddWithValue("@NgayBatDau",
                    datetime_ngaybatdau.Value);

                cmd.Parameters.AddWithValue("@NgayKetThuc",
                    datetime_ngayket_thuc.Value);

                cmd.Parameters.AddWithValue("@TrangThai",
                    txt_trangthai.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm voucher thành công");

            LoadVoucher();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (maVoucherDangChon == "")
            {
                MessageBox.Show("Chọn voucher cần sửa.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
        UPDATE Voucher
        SET
            TenVoucher=@TenVoucher,
            GiaTriGiam=@GiaTriGiam,
            DiemCanDoi=@DiemCanDoi,
            SoLuong=@SoLuong,
            NgayBatDau=@NgayBatDau,
            NgayKetThuc=@NgayKetThuc,
            TrangThai=@TrangThai
        WHERE MaVoucher=@MaVoucher";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaVoucher",
                    maVoucherDangChon);

                cmd.Parameters.AddWithValue("@TenVoucher",
                    txt_ten_voucher.Text);

                cmd.Parameters.AddWithValue("@GiaTriGiam",
                    decimal.Parse(txt_gtri_giam.Text));

                cmd.Parameters.AddWithValue("@DiemCanDoi",
                    int.Parse(txt_diem_can_doi.Text));

                cmd.Parameters.AddWithValue("@SoLuong",
                    int.Parse(txt_soluong.Text));

                cmd.Parameters.AddWithValue("@NgayBatDau",
                    datetime_ngaybatdau.Value);

                cmd.Parameters.AddWithValue("@NgayKetThuc",
                    datetime_ngayket_thuc.Value);

                cmd.Parameters.AddWithValue("@TrangThai",
                    txt_trangthai.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cập nhật thành công");

            LoadVoucher();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (maVoucherDangChon == "")
            {
                MessageBox.Show("Chọn voucher cần xóa.");
                return;
            }

            if (MessageBox.Show(
                "Bạn có muốn xóa voucher này không ?",
                "Xác nhận",
                MessageBoxButtons.YesNo)
                == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                @"DELETE FROM Voucher
          WHERE MaVoucher=@MaVoucher";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@MaVoucher",
                    maVoucherDangChon);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Xóa thành công");

            ClearVoucher();
            LoadVoucher();
        }
    }
}

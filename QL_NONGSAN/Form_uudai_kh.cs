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
    public partial class Form_uudai_kh : Form
    {
        public Form_uudai_kh(string ten, string sdt, string anh)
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

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadThongTinThanhVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    ISNULL(KH.DiemTichLuy,0) AS DiemTichLuy,
    ISNULL(SUM(HD.TongTien),0) AS TongChiTieu
FROM KhachHang KH
LEFT JOIN HoaDon HD
    ON KH.SoDienThoai = HD.SoDienThoaiKhachHang
    AND HD.TrangThai = N'Đã thanh toán'
WHERE KH.SoDienThoai = @sdt
GROUP BY KH.DiemTichLuy";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@sdt", sdtKH);

                    SqlDataReader rd = cmd.ExecuteReader();

                    int diem = 0;
                    decimal tongChiTieu = 0;

                    if (rd.Read())
                    {
                        diem = Convert.ToInt32(rd["DiemTichLuy"]);

                        tongChiTieu =
                            Convert.ToDecimal(rd["TongChiTieu"]);
                    }

                    rd.Close();

                    // Hiển thị điểm
                    label_DIEM_KH.Text = diem.ToString();
                    LoadVoucher();
                    // Xác định hạng thành viên
                    if (tongChiTieu < 1000000)
                    {
                        lbl_hang_tv.Text = "Đồng";

                        label_diemcan_delenhang.Text =
                            "Cần chi thêm " +
                            (1000000 - tongChiTieu).ToString("N0")
                            + "đ để lên Bạc";
                    }
                    else if (tongChiTieu < 5000000)
                    {
                        lbl_hang_tv.Text = "Bạc";

                        label_diemcan_delenhang.Text =
                            "Cần chi thêm " +
                            (5000000 - tongChiTieu).ToString("N0")
                            + "đ để lên Vàng";
                    }
                    else if (tongChiTieu < 15000000)
                    {
                        lbl_hang_tv.Text = "Vàng";

                        label_diemcan_delenhang.Text =
                            "Cần chi thêm " +
                            (15000000 - tongChiTieu).ToString("N0")
                            + "đ để lên Kim Cương";
                    }
                    else
                    {
                        lbl_hang_tv.Text = "Kim Cương";

                        label_diemcan_delenhang.Text =
                            "Đã đạt hạng cao nhất";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private Panel TaoCardVoucher(
        string maVoucher,
        string tenVoucher,
        int giaTri,
        int diemCan,
        int soLuong,
        int diemHienTai)
        {
            bool khaDung = diemHienTai >= diemCan;

            RoundedPanel card = new RoundedPanel();

            card.Width = 290;
            card.Height = 240;
            card.BackColor = Color.White;
            card.Margin = new Padding(15);

            // =====================
            // ICON
            // =====================
            PictureBox pic = new PictureBox();

            pic.Size = new Size(45, 45);

            pic.Location = new Point(15, 15);

            pic.SizeMode = PictureBoxSizeMode.Zoom;

            pic.Image = Properties.Resources.voucher;

            card.Controls.Add(pic);

            // =====================
            // BADGE
            // =====================
            Label lblTrangThai = new Label();



            lblTrangThai.AutoSize = true;
            lblTrangThai.Padding = new Padding(10, 5, 10, 5);
            lblTrangThai.Location = new Point(165, 15);

            lblTrangThai.TextAlign =
                ContentAlignment.MiddleCenter;

            lblTrangThai.Font =
                new Font("Segoe UI", 8, FontStyle.Bold);

            lblTrangThai.Text =
                khaDung ? "Khả dụng" : "Chưa đủ điểm";

            lblTrangThai.BackColor =
                khaDung
                ? Color.FromArgb(216, 245, 220)
                : Color.FromArgb(235, 235, 235);

            lblTrangThai.ForeColor =
                khaDung
                ? Color.FromArgb(0, 128, 0)
                : Color.Gray;

            card.Controls.Add(lblTrangThai);

            // =====================
            // TÊN VOUCHER
            // =====================
            Label lblTen = new Label();

            lblTen.Text =
     tenVoucher +
     " (" +
     giaTri.ToString("N0") +
     "đ)";

            lblTen.Font =
                new Font("Segoe UI", 11,
                FontStyle.Bold);

            lblTen.Location = new Point(15, 70);
            lblTen.Size = new Size(255, 25);

            card.Controls.Add(lblTen);

            // =====================
            // MÔ TẢ
            // =====================
            Label lblMoTa = new Label();

            lblMoTa.Text =
                "Sử dụng cho tất cả hóa đơn thanh toán sản phẩm OCOP";

            lblMoTa.ForeColor = Color.Gray;

            lblMoTa.Font =
                new Font("Segoe UI", 8);

            lblMoTa.Location = new Point(15, 98);
            lblMoTa.Size = new Size(255, 40);

            card.Controls.Add(lblMoTa);

            Label lblSL = new Label();

            lblSL.Text = "Còn lại: " + soLuong + " voucher";

            lblSL.ForeColor =
                Color.DarkOrange;

            lblSL.Font =
                new Font("Segoe UI", 8,
                FontStyle.Bold);

            lblSL.Location = new Point(15, 145);


            lblSL.AutoSize = true;

            card.Controls.Add(lblSL);

            // =====================
            // ĐƯỜNG KẺ
            // =====================
            Panel line = new Panel();
            line.Size = new Size(255, 1);
            line.Location = new Point(15, 165);
            line.BackColor = Color.Gainsboro;

            card.Controls.Add(line);

            // =====================
            // CHI PHÍ
            // =====================
            Label lblChiPhi = new Label();

            lblChiPhi.Text = "Chi phí đổi";

            lblChiPhi.ForeColor = Color.Gray;

            lblChiPhi.Font =
                new Font("Segoe UI", 8);

            lblChiPhi.Location = new Point(15, 175);

            card.Controls.Add(lblChiPhi);

            Label lblDiem = new Label();

            lblDiem.Text = "⭐ " + diemCan.ToString("N0") + " điểm";

            lblDiem.Font =
                new Font("Segoe UI", 12,
                FontStyle.Bold);

            lblDiem.ForeColor =
                khaDung
                ? Color.ForestGreen
                : Color.Gray;

            lblDiem.Size = new Size(140, 30);
            lblDiem.Location = new Point(15, 195);

            lblDiem.AutoSize = true;

            card.Controls.Add(lblDiem);

            // =====================
            // BUTTON
            // =====================
            Button btnDoi = new Button();

            btnDoi.Text = "Đổi ngay";

            btnDoi.Size = new Size(105, 40);

            btnDoi.Location = new Point(165, 188);

            btnDoi.FlatStyle = FlatStyle.Flat;
            btnDoi.FlatAppearance.BorderSize = 0;

            GraphicsPath btnPath = new GraphicsPath();
            btnPath.AddArc(0, 0, 12, 12, 180, 90);
            btnPath.AddArc(btnDoi.Width - 12, 0, 12, 12, 270, 90);
            btnPath.AddArc(btnDoi.Width - 12, btnDoi.Height - 12, 12, 12, 0, 90);
            btnPath.AddArc(0, btnDoi.Height - 12, 12, 12, 90, 90);
            btnPath.CloseFigure();

            btnDoi.Region = new Region(btnPath);

            btnDoi.FlatAppearance.BorderSize = 0;

            btnDoi.BackColor =
                khaDung
                ? Color.ForestGreen
                : Color.Silver;

            btnDoi.ForeColor =
                Color.White;

            btnDoi.Enabled = khaDung;

            btnDoi.Click += (s, e) =>
            {
                DoiVoucher(
                    maVoucher,
                    tenVoucher,
                    giaTri,
                    diemCan);
            };

            card.Controls.Add(btnDoi);

            // =====================
            // HOVER
            // =====================
            card.MouseEnter += (s, e) =>
            {
                card.Top -= 3;
            };

            card.MouseLeave += (s, e) =>
            {
                card.Top += 3;
            };

            return card;
        }

        public class RoundedPanel : Panel
        {
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                e.Graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                Rectangle rect =
                    new Rectangle(
                        0, 0,
                        Width - 1,
                        Height - 1);

                GraphicsPath path =
                    new GraphicsPath();

                int radius = 16;

                path.AddArc(
                    rect.X,
                    rect.Y,
                    radius,
                    radius,
                    180,
                    90);

                path.AddArc(
                    rect.Right - radius,
                    rect.Y,
                    radius,
                    radius,
                    270,
                    90);

                path.AddArc(
                    rect.Right - radius,
                    rect.Bottom - radius,
                    radius,
                    radius,
                    0,
                    90);

                path.AddArc(
                    rect.X,
                    rect.Bottom - radius,
                    radius,
                    radius,
                    90,
                    90);

                path.CloseFigure();

                this.Region = new Region(path);

                using (Pen pen =
                    new Pen(Color.Gainsboro))
                {
                    e.Graphics.DrawPath(
                        pen,
                        path);
                }
            }
        }

        private void LoadVoucher()
        {
            flowLayoutPanel_voucher_kh.Controls.Clear();

            int diemKH = Convert.ToInt32(label_DIEM_KH.Text);

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
            SELECT *
            FROM Voucher
            WHERE TrangThai = N'Hoạt động'
            ORDER BY DiemCanDoi";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    SqlDataReader rd =
                        cmd.ExecuteReader();

                    while (rd.Read())
                    {
                        string maVoucher =
                            rd["MaVoucher"].ToString();

                        string tenVoucher =
                            rd["TenVoucher"].ToString();

                        int giaTri = rd["GiaTriGiam"] == DBNull.Value
     ? 0
     : Convert.ToInt32(rd["GiaTriGiam"]);

                        int diemCan = rd["DiemCanDoi"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(rd["DiemCanDoi"]);

                        int soLuong = rd["SoLuong"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(rd["SoLuong"]);

                        flowLayoutPanel_voucher_kh.Controls.Add(
                            TaoCardVoucher(
                                maVoucher,
                                tenVoucher,
                                giaTri,
                                diemCan,
                                soLuong,
                                diemKH));
                    }

                    rd.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DoiVoucher(
     string maVoucher,
     string tenVoucher,
     int giaTri,
     int diemCan)
        {
            DialogResult rs =
                MessageBox.Show(
                    "Đổi " + tenVoucher + "?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo);

            if (rs == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlTransaction tran =
                        conn.BeginTransaction();

                    try
                    {
                        // 1. Trừ điểm khách hàng
                        string sqlTruDiem = @"
UPDATE KhachHang
SET DiemTichLuy =
    ISNULL(DiemTichLuy,0) - @DiemCan
WHERE SoDienThoai = @SDT";

                        SqlCommand cmdTruDiem =
                            new SqlCommand(
                                sqlTruDiem,
                                conn,
                                tran);

                        cmdTruDiem.Parameters.AddWithValue(
                            "@DiemCan",
                            diemCan);

                        cmdTruDiem.Parameters.AddWithValue(
                            "@SDT",
                            sdtKH);

                        cmdTruDiem.ExecuteNonQuery();

                        // 2. Giảm số lượng voucher
                        string sqlVoucher = @"
UPDATE Voucher
SET SoLuong = SoLuong - 1
WHERE MaVoucher = @MaVoucher";

                        SqlCommand cmdVoucher =
                            new SqlCommand(
                                sqlVoucher,
                                conn,
                                tran);

                        cmdVoucher.Parameters.AddWithValue(
                            "@MaVoucher",
                            maVoucher);

                        cmdVoucher.ExecuteNonQuery();
                        // Tạo mã voucher riêng cho khách
                        string maCaNhan =
                            maVoucher + "-" +
                            Guid.NewGuid()
                            .ToString("N")
                            .Substring(0, 6)
                            .ToUpper();

                       

                        // Lưu voucher khách đã đổi
                        string sqlInsert = @"
INSERT INTO VoucherKhachHang
(
    SoDienThoaiKhachHang,
    MaVoucher,
    MaVoucherCaNhan,
    DaSuDung,
    NgayNhan
)
VALUES
(
    @SDT,
    @MaVoucher,
    @MaVoucherCaNhan,
    0,
    GETDATE()
)";

                        SqlCommand cmdInsert =
                            new SqlCommand(
                                sqlInsert,
                                conn,
                                tran);

                        cmdInsert.Parameters.AddWithValue(
                            "@SDT",
                            sdtKH);

                        cmdInsert.Parameters.AddWithValue(
                            "@MaVoucher",
                            maVoucher);

                        cmdInsert.Parameters.AddWithValue(
                            "@MaVoucherCaNhan",
                            maCaNhan);

                        cmdInsert.ExecuteNonQuery();
                      
                        string sqlLichSu = @"
INSERT INTO LichSuTichDiem
(
    SoDienThoaiKhachHang,
    SoDiem,
    LyDo
)
VALUES
(
    @SDT,
    @SoDiem,
    @LyDo
)";

                        SqlCommand cmdLS = new SqlCommand(
                            sqlLichSu,
                            conn,
                            tran);

                        cmdLS.Parameters.AddWithValue(
                            "@SDT",
                            sdtKH);

                        cmdLS.Parameters.AddWithValue(
                            "@SoDiem",
                            -diemCan);

                        cmdLS.Parameters.AddWithValue(
                            "@LyDo",
                            "\n Đổi voucher " + tenVoucher);

                        cmdLS.ExecuteNonQuery();
                        tran.Commit();

                        MessageBox.Show(
                            "Đổi voucher thành công!");
                        LoadLichSuDiem();
                        // Reload lại điểm và danh sách voucher
                        LoadThongTinThanhVien();
                        LoadVoucherCuaKhach();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadLichSuDiem()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
            SELECT
                SoDienThoaiKhachHang AS SDT,
                SoDiem,
                LyDo,
                NgayTao
            FROM LichSuTichDiem
            WHERE SoDienThoaiKhachHang = @SDT
            ORDER BY NgayTao DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@SDT",
                        sdtKH);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView_lich_su_diem.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FormatLichSuDiem()
        {
            dataGridView_lich_su_diem.BorderStyle =
                BorderStyle.None;

            dataGridView_lich_su_diem.BackgroundColor =
                Color.White;

            dataGridView_lich_su_diem.RowTemplate.Height = 45;

            dataGridView_lich_su_diem.EnableHeadersVisualStyles = false;

            dataGridView_lich_su_diem.ColumnHeadersDefaultCellStyle.BackColor =
                Color.ForestGreen;

            dataGridView_lich_su_diem.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView_lich_su_diem.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView_lich_su_diem.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dataGridView_lich_su_diem.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 250, 245);

            dataGridView_lich_su_diem.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView_lich_su_diem.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView_lich_su_diem.MultiSelect = false;

            dataGridView_lich_su_diem.ReadOnly = true;

            dataGridView_lich_su_diem.RowHeadersVisible = false;

            dataGridView_lich_su_diem.Columns["SDT"].HeaderText =
                "Số điện thoại";

            dataGridView_lich_su_diem.Columns["SoDiem"].HeaderText =
                "Điểm";

            dataGridView_lich_su_diem.Columns["LyDo"].HeaderText =
                "Hoạt động";

            dataGridView_lich_su_diem.Columns["NgayTao"].HeaderText =
                "Thời gian";



        }


        private void LoadVoucherCuaKhach()
        {
            flowLayoutPanel_voucher_cua_kh.Controls.Clear();

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    VKH.MaVoucherKH,
    VKH.MaVoucherCaNhan,
    VKH.DaSuDung,
    VKH.NgayNhan,

    V.TenVoucher,
    V.GiaTriGiam,
    V.NgayKetThuc
FROM VoucherKhachHang VKH
INNER JOIN Voucher V
ON VKH.MaVoucher = V.MaVoucher
WHERE VKH.SoDienThoaiKhachHang = @SDT
ORDER BY VKH.NgayNhan DESC";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@SDT",
                        sdtKH);

                    SqlDataReader rd =
                        cmd.ExecuteReader();

                    while (rd.Read())
                    {
                        flowLayoutPanel_voucher_cua_kh.Controls.Add(
                            TaoCardVoucherKhach(
                                rd["TenVoucher"].ToString(),
                                rd["MaVoucherCaNhan"].ToString(),
                                Convert.ToDecimal(rd["GiaTriGiam"]),
                                Convert.ToDateTime(rd["NgayNhan"]),
                                Convert.ToDateTime(rd["NgayKetThuc"]),
                                Convert.ToBoolean(rd["DaSuDung"])
                            ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private Panel TaoCardVoucherKhach(
    string tenVoucher,
    string maVoucher,
    decimal giaTri,
    DateTime ngayNhan,
    DateTime ngayHetHan,
    bool daSuDung)
        {
            RoundedPanel card = new RoundedPanel();

            card.Width = 320;
            card.Height = 180;
            card.BackColor = Color.White;
            card.Margin = new Padding(10);

            Label lblTen = new Label();
            lblTen.Text = tenVoucher;
            lblTen.Font =
                new Font("Segoe UI", 11,
                FontStyle.Bold);
            lblTen.Location = new Point(15, 15);
            lblTen.AutoSize = true;

            card.Controls.Add(lblTen);

            Label lblMa = new Label();
            lblMa.Text = "Mã: " + maVoucher;
            lblMa.Location = new Point(15, 45);
            lblMa.AutoSize = true;

            card.Controls.Add(lblMa);

            Label lblGiaTri = new Label();
            lblGiaTri.Text =
                "Giảm " +
                giaTri.ToString("N0") + "đ";

            lblGiaTri.Font =
                new Font("Segoe UI", 12,
                FontStyle.Bold);

            lblGiaTri.ForeColor =
                Color.ForestGreen;

            lblGiaTri.Location =
                new Point(15, 75);

            lblGiaTri.AutoSize = true;

            card.Controls.Add(lblGiaTri);

            Label lblNgay = new Label();

            lblNgay.Text =
                "HSD: " +
                ngayHetHan.ToString("dd/MM/yyyy");

            lblNgay.Location =
                new Point(15, 110);

            lblNgay.AutoSize = true;

            card.Controls.Add(lblNgay);

            Label lblTrangThai =
                new Label();

            lblTrangThai.Text =
                daSuDung
                ? "Đã sử dụng"
                : "Chưa sử dụng";

            lblTrangThai.BackColor =
                daSuDung
                ? Color.Silver
                : Color.LightGreen;

            lblTrangThai.AutoSize = true;

            lblTrangThai.Padding =
                new Padding(8, 4, 8, 4);

            lblTrangThai.Location =
                new Point(200, 15);

            card.Controls.Add(lblTrangThai);

            return card;
        }
        











        private void Form_uudai_kh_Load(object sender, EventArgs e)
        {
            LoadThongTinThanhVien();

            LoadLichSuDiem();

            FormatLichSuDiem();
            LoadVoucherCuaKhach();
        }

        private void dataGridView_lich_su_diem_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView_lich_su_diem.Columns[e.ColumnIndex].Name == "SoDiem")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    int diem = Convert.ToInt32(e.Value);

                    if (diem > 0)
                    {
                        e.Value = "🟢 +" + diem;
                        e.CellStyle.ForeColor = Color.ForestGreen;
                        e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else
                    {
                        e.Value = "🔴 " + diem;
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }

                    e.FormattingApplied = true;
                }
            }
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

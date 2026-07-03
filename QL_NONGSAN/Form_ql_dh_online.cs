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
    public partial class Form_ql_dh_online : Form
    {
        string hoTen;
        string vaiTro;
        public Form_ql_dh_online(string ten, string vt)
        {
            InitializeComponent();

            hoTen = ten;
            vaiTro = vt;

        }
        // Chuỗi kết nối
        string connectionString =
            @"Data Source=ADMIN-PC\SQLEXPRESS;
        Initial Catalog=QLNONGSAN1;
        Integrated Security=True";

        string duongDanAnh = @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_sp\";
        private void LoadDonHangOnline()
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    dh.MaDonHang                 AS [Mã đơn hàng],
    dh.NgayDat                   AS [Thời gian đặt],
    kh.HoTen                     AS [Tên khách hàng],
    kh.SoDienThoai               AS [Số điện thoại],
    dh.TongThanhToan             AS [Tổng tiền],
    dh.TrangThai                 AS [Tình trạng]
FROM DonHangOnline dh
INNER JOIN KhachHang kh
ON dh.SoDienThoaiKhachHang = kh.SoDienThoai
ORDER BY dh.NgayDat DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_donhang_online_ql.DataSource = dt;
                dataGridView_donhang_online_ql.AllowUserToAddRows = false;

                // =========================
                // STYLE
                // =========================
                dataGridView_donhang_online_ql.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView_donhang_online_ql.RowTemplate.Height = 45;

                dataGridView_donhang_online_ql.BorderStyle =
                    BorderStyle.None;

                dataGridView_donhang_online_ql.EnableHeadersVisualStyles =
                    false;

                dataGridView_donhang_online_ql.ColumnHeadersHeight = 45;

                dataGridView_donhang_online_ql.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(26, 122, 53);

                dataGridView_donhang_online_ql.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                dataGridView_donhang_online_ql.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dataGridView_donhang_online_ql.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                dataGridView_donhang_online_ql.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(245, 245, 245);

                dataGridView_donhang_online_ql.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                // format tiền
                dataGridView_donhang_online_ql.Columns["Tổng tiền"]
                    .DefaultCellStyle.Format = "N0";

                // =========================
                // CỘT XÁC NHẬN
                // =========================
                if (!dataGridView_donhang_online_ql.Columns.Contains("btnXacNhan"))
                {
                    DataGridViewButtonColumn btnXN =
                        new DataGridViewButtonColumn();

                    btnXN.Name = "btnXacNhan";

                    btnXN.HeaderText = "Xác nhận";

                    btnXN.Text = "Xác nhận";

                    btnXN.UseColumnTextForButtonValue = true;

                    dataGridView_donhang_online_ql.Columns.Add(btnXN);


                    dataGridView_donhang_online_ql.Columns["btnXacNhan"]
                        .DefaultCellStyle.ForeColor = Color.White;
                }

                // =========================
                // CỘT HÀNH ĐỘNG
                // =========================
                if (!dataGridView_donhang_online_ql.Columns.Contains("btnXem"))
                {
                    DataGridViewButtonColumn btnXem =
                        new DataGridViewButtonColumn();

                    btnXem.Name = "btnXem";

                    btnXem.HeaderText = "Hành động";

                    btnXem.Text = "👁 Xem";

                    btnXem.UseColumnTextForButtonValue = true;

                    dataGridView_donhang_online_ql.Columns.Add(btnXem);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form_ql_dh_online_Load(object sender, EventArgs e)
        {
            LoadDonHangOnline();
            dataGridView_donhang_online_ql.CellPainting +=
       dataGridView_donhang_online_ql_CellPainting;
        }

        private GraphicsPath BoGoc(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);

            path.CloseFigure();

            return path;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_donhang_online_ql_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maDH =
                dataGridView_donhang_online_ql
                .Rows[e.RowIndex]
                .Cells["Mã đơn hàng"]
                .Value.ToString();

            // =========================
            // XEM CHI TIẾT
            // =========================
            if (dataGridView_donhang_online_ql.Columns[e.ColumnIndex].Name
                == "btnXem")
            {
                Form_chitiet_donhang_online_ql f =
                    new Form_chitiet_donhang_online_ql(
                        hoTen,
                        vaiTro,
                        maDH);

                f.ShowDialog();
            }

            // =========================
            // XÁC NHẬN ĐƠN
            // =========================
            if (dataGridView_donhang_online_ql.Columns[e.ColumnIndex].Name
                == "btnXacNhan")
            {
                string tinhTrang =
                    dataGridView_donhang_online_ql
                    .Rows[e.RowIndex]
                    .Cells["Tình trạng"]
                    .Value.ToString();

                // Nếu đã xác nhận rồi thì không cho bấm nữa
                if (tinhTrang == "Đã xác nhận" ||
      tinhTrang == "Đã giao" ||
      tinhTrang == "Đã hủy")
                {
                    MessageBox.Show(
                        "Đơn hàng này không thể xác nhận nữa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Xác nhận đơn hàng này?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.Yes)
                {
                    SqlConnection conn =
                        new SqlConnection(connectionString);

                    conn.Open();

                    string sql = @"
UPDATE DonHangOnline
SET TrangThai = N'Đã xác nhận',
    NgayXacNhan = GETDATE()
WHERE MaDonHang = @ma";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@ma", maDH);

                    cmd.ExecuteNonQuery();

                    conn.Close();

                    MessageBox.Show("Đã xác nhận đơn hàng!");

                    LoadDonHangOnline();
                }
            }

        }

        private void dataGridView_donhang_online_ql_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 ||
    e.ColumnIndex < 0 ||
    dataGridView_donhang_online_ql.Rows[e.RowIndex].IsNewRow)
                return;

            string tenCot = dataGridView_donhang_online_ql.Columns[e.ColumnIndex].Name ?? "";

            // =========================
            // BUTTON XÁC NHẬN
            // =========================
            if (tenCot == "btnXacNhan")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);

                Rectangle rect = new Rectangle(
                    e.CellBounds.X + 8,
                    e.CellBounds.Y + 6,
                    e.CellBounds.Width - 16,
                    e.CellBounds.Height - 12);

                GraphicsPath path = BoGoc(rect, 7);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // nền xanh dương
                using (SolidBrush brush =
                    new SolidBrush(Color.FromArgb(33, 150, 243)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // chữ trắng
                TextRenderer.DrawText(
                    e.Graphics,
                    "Xác nhận",
                    new Font("Segoe UI", 9, FontStyle.Bold),
                    rect,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }

            // =========================
            // BUTTON XEM
            // =========================
            if (tenCot == "btnXem")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);

                Rectangle rect = new Rectangle(
                    e.CellBounds.X + 8,
                    e.CellBounds.Y + 6,
                    e.CellBounds.Width - 16,
                    e.CellBounds.Height - 12);

                GraphicsPath path = BoGoc(rect, 7);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // màu xanh lá đậm
                using (SolidBrush brush =
                    new SolidBrush(Color.FromArgb(26, 122, 53)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    "👁 Xem",
                    new Font("Segoe UI", 9, FontStyle.Bold),
                    rect,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
        }
        private void TimKiemDonHang(string tukhoa)
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    dh.MaDonHang                 AS [Mã đơn hàng],
    dh.NgayDat                   AS [Thời gian đặt],
    kh.HoTen                     AS [Tên khách hàng],
    kh.SoDienThoai               AS [Số điện thoại],
    dh.TongThanhToan             AS [Tổng tiền],
    dh.TrangThai                 AS [Tình trạng]
FROM DonHangOnline dh
INNER JOIN KhachHang kh
ON dh.SoDienThoaiKhachHang = kh.SoDienThoai
WHERE dh.MaDonHang LIKE @tk
OR kh.SoDienThoai LIKE @tk
ORDER BY dh.NgayDat DESC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@tk",
                    "%" + tukhoa + "%");

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_donhang_online_ql.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txt_timkiem_TextChanged(object sender, EventArgs e)
        {
            string tukhoa = txt_timkiem.Text.Trim();

            // nếu ô trống -> load lại toàn bộ
            if (tukhoa == "")
            {
                LoadDonHangOnline();
            }
            else
            {
                TimKiemDonHang(tukhoa);
            }
        }



    }
}

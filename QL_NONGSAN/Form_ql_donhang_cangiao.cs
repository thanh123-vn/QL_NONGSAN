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
using System.Linq;
namespace QL_NONGSAN
{
    public partial class Form_ql_donhang_cangiao : Form
    {

        string hoTen;
        string vaiTro;
        public Form_ql_donhang_cangiao(string ten, string vt)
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


        private void Form_ql_donhang_cangiao_Load(object sender, EventArgs e)
        {
            LoadDonHangCanGiao();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadDonHangCanGiao()
        {
            try
            {
                SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                string sql = @"
SELECT
    dh.MaDonHang AS [Mã đơn hàng],
    kh.HoTen AS [Khách hàng],
    dh.DiaChiGiaoHang AS [Địa chỉ giao],
    dh.TongThanhToan AS [Tổng tiền],

    STUFF(
    (
        SELECT ', ' + sp.TenSanPham
               + ' (x' +
               CAST(ct.SoLuong AS NVARCHAR) + ')'

        FROM ChiTietDonHangOnline ct
        INNER JOIN SanPham sp
            ON ct.MaSanPham = sp.MaSanPham

        WHERE ct.MaDonHang = dh.MaDonHang

        FOR XML PATH('')
    ),1,2,'') AS [Tóm tắt sản phẩm],

    dh.TrangThai

FROM DonHangOnline dh
INNER JOIN KhachHang kh
ON dh.SoDienThoaiKhachHang = kh.SoDienThoai

WHERE dh.TrangThai = N'Đã xác nhận'

ORDER BY dh.NgayDat DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_donhang_cangiao.DataSource = dt;
                // Dàn đều cột
                dataGridView_donhang_cangiao.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // Chiều cao dòng
                dataGridView_donhang_cangiao.RowTemplate.Height = 40;

                // Font chữ
                dataGridView_donhang_cangiao.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                // Header đẹp hơn
                dataGridView_donhang_cangiao.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dataGridView_donhang_cangiao.ColumnHeadersHeight = 45;

                // Màu header
                dataGridView_donhang_cangiao.EnableHeadersVisualStyles = false;

                dataGridView_donhang_cangiao.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(26, 122, 53);

                dataGridView_donhang_cangiao.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                // Xen kẽ màu dòng
                dataGridView_donhang_cangiao.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(245, 245, 245);

                // Full row
                dataGridView_donhang_cangiao.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                // Không cho sửa
                dataGridView_donhang_cangiao.ReadOnly = true;

                // Ẩn viền xấu
                dataGridView_donhang_cangiao.BorderStyle = BorderStyle.None;

                // Canh giữa header
                dataGridView_donhang_cangiao.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                // Canh giữa nội dung
                dataGridView_donhang_cangiao.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dataGridView_donhang_cangiao.Columns["Tóm tắt sản phẩm"]
    .FillWeight = 220;
                // Ẩn cột trạng thái
                dataGridView_donhang_cangiao
                    .Columns["TrangThai"].Visible = false;

                // =========================
                // BUTTON BẮT ĐẦU GIAO
                // =========================
                if (!dataGridView_donhang_cangiao.Columns
                    .Contains("btnBatDauGiao"))
                {
                    DataGridViewButtonColumn btnGiao =
                        new DataGridViewButtonColumn();

                    btnGiao.Name = "btnBatDauGiao";

                    btnGiao.HeaderText = "Hành động";

                    btnGiao.Text = "Bắt đầu giao";

                    btnGiao.UseColumnTextForButtonValue = true;

                    dataGridView_donhang_cangiao.Columns
                        .Add(btnGiao);
                }

                // =========================
                // BUTTON ĐÃ GIAO
                // =========================
                if (!dataGridView_donhang_cangiao.Columns
                    .Contains("btnDaGiao"))
                {
                    DataGridViewButtonColumn btnDaGiao =
                        new DataGridViewButtonColumn();

                    btnDaGiao.Name = "btnDaGiao";

                    btnDaGiao.HeaderText = "";

                    btnDaGiao.Text = "Đã giao hàng";

                    btnDaGiao.UseColumnTextForButtonValue = true;

                    dataGridView_donhang_cangiao.Columns
                        .Add(btnDaGiao);
                }

                dataGridView_donhang_cangiao.Columns["btnDaGiao"]
     .Visible = false;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView_donhang_cangiao_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maDH =
                dataGridView_donhang_cangiao
                .Rows[e.RowIndex]
                .Cells["Mã đơn hàng"]
                .Value.ToString();

            // =========================
            // BẮT ĐẦU GIAO
            // =========================
            if (dataGridView_donhang_cangiao.Columns[e.ColumnIndex]
                .Name == "btnBatDauGiao")
            {
                Form_chitiet_donhang_can_giao f =
                    new Form_chitiet_donhang_can_giao(
                        hoTen,
                        vaiTro,
                        maDH);

                f.ShowDialog();
                dataGridView_donhang_cangiao
    .Rows[e.RowIndex]
    .Cells["btnBatDauGiao"].Value = "";

                dataGridView_donhang_cangiao
                    .Columns["btnDaGiao"].Visible = true;
                // load lại
                LoadDonHangCanGiao();
            }
        }
    }
}


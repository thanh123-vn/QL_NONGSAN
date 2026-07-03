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
    public partial class Form_hienthi_donhon_online_kh : Form
    {
        public Form_hienthi_donhon_online_kh(string ten, string sdt, string anh)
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

        private void LoadDonHangDaDat()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
SELECT 
    dh.MaDonHang AS [Mã đơn hàng],

    dh.NgayDat AS [Thời gian đặt],

    dh.TongThanhToan AS [Tổng tiền],

    SUM(ct.SoLuong) AS [Tổng số lượng sản phẩm]

FROM DonHangOnline dh

JOIN ChiTietDonHangOnline ct
    ON dh.MaDonHang = ct.MaDonHang

WHERE dh.SoDienThoaiKhachHang = @sdt

GROUP BY
    dh.MaDonHang,
    dh.NgayDat,
    dh.TongThanhToan

ORDER BY dh.NgayDat DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@sdt", sdtKH);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView_donhang_da_dat.DataSource = dt;
                // style header
                dataGridView_donhang_da_dat.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 11, FontStyle.Bold);

                dataGridView_donhang_da_dat.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(34, 139, 34);

                dataGridView_donhang_da_dat.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                dataGridView_donhang_da_dat.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dataGridView_donhang_da_dat.ColumnHeadersHeight = 45;

                dataGridView_donhang_da_dat.EnableHeadersVisualStyles = false;
                // tránh tạo trùng cột
                if (!dataGridView_donhang_da_dat.Columns.Contains("Xem"))
                {
                    DataGridViewButtonColumn btnXem =
                        new DataGridViewButtonColumn();

                    btnXem.Name = "Xem";

                    btnXem.HeaderText = "Chi tiết";

                    btnXem.Text = "👁";

                    btnXem.UseColumnTextForButtonValue = true;

                    btnXem.Width = 70;

                    // màu nền xanh
                    btnXem.DefaultCellStyle.BackColor =
                        Color.FromArgb(0, 120, 215);

                    // màu chữ trắng
                    btnXem.DefaultCellStyle.ForeColor =
                        Color.White;

                    // font đẹp hơn
                    btnXem.DefaultCellStyle.Font =
                        new Font("Segoe UI Emoji", 12, FontStyle.Bold);

                    // căn giữa icon
                    btnXem.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    dataGridView_donhang_da_dat.Columns.Add(btnXem);

                    dataGridView_donhang_da_dat.EnableHeadersVisualStyles = false;
                }

                // format đẹp
                //dataGridView_donhang_da_dat.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0 'đ'";
                dataGridView_donhang_da_dat.Columns["Tổng tiền"]
    .DefaultCellStyle.ForeColor = Color.FromArgb(0, 153, 51);

                dataGridView_donhang_da_dat.Columns["Tổng tiền"]
                    .DefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);
                dataGridView_donhang_da_dat.Columns["Tổng tiền"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dataGridView_donhang_da_dat.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;   

                dataGridView_donhang_da_dat.RowTemplate.Height = 35;

                dataGridView_donhang_da_dat.AllowUserToAddRows = false;

                dataGridView_donhang_da_dat.ReadOnly = true;

                dataGridView_donhang_da_dat.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
            }
        }

        private void Form_hienthi_donhon_online_kh_Load(object sender, EventArgs e)
        {
            LoadDonHangDaDat();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_donhang_da_dat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // tránh click header
            if (e.RowIndex < 0)
                return;

            // click cột xem
            if (dataGridView_donhang_da_dat.Columns[e.ColumnIndex].Name == "Xem")
            {
                string maDonHang =
                    dataGridView_donhang_da_dat.Rows[e.RowIndex]
                    .Cells["Mã đơn hàng"].Value.ToString();

                Form_chitiet_donhang_kh frm = new Form_chitiet_donhang_kh(tenKH, sdtKH, anhDaiDien, maDonHang);

                frm.ShowDialog();


            }
        }

        private void dataGridView_donhang_da_dat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView_donhang_da_dat.Columns[e.ColumnIndex].Name == "Tổng tiền"
       && e.Value != null)
            {
                decimal tien = Convert.ToDecimal(e.Value);

                e.Value = string.Format("{0:#,##0} VNĐ", tien);

                e.FormattingApplied = true;
            }

        }
    }
}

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
    public partial class Form_ql_sanpham : Form
    {
        string hoTen;
        string vaiTro;
        public Form_ql_sanpham(string ten, string vt)
        {
            InitializeComponent();

            txt_nguon_anh.Click += txt_nguon_anh_Click;

            hoTen = ten;
            vaiTro = vt;
        }
        string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QLNONGSAN1;Integrated Security=True;TrustServerCertificate=True;";


        private void Form_ql_sanpham_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
            LoadNhaCungCap();
            HienThiSanPham();
        }
        private void HienThiSanPham(string tukhoa = "")
        {
            try
            {
                dataGridView_sanpham.Rows.Clear();

                // =====================================
                // CỘT ẢNH
                // =====================================
                if (dataGridView_sanpham.Columns["col_anh"] == null)
                {
                    DataGridViewImageColumn picCol =
                        new DataGridViewImageColumn();

                    picCol.Name = "col_anh";

                    picCol.HeaderText = "Ảnh";


                    picCol.ImageLayout =
                        DataGridViewImageCellLayout.Zoom;

                    dataGridView_sanpham.Columns.Insert(0, picCol);
                }

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
SELECT
    sp.MaSanPham,
    sp.TenSanPham,
    sp.GiaBan,
    sp.GiaVon,
    sp.SoLuongTon,
    sp.DonViTinh,
    sp.HinhAnh,
    sp.MoTa,
    sp.XuatXu,
    sp.SoSaoOCOP,
    sp.NgayNhap,
    sp.TrangThai,

    sp.MaPhanLoai,
    pl.TenPhanLoai,

    sp.MaNCC,
    ncc.TenNCC

FROM SanPham sp

LEFT JOIN PhanLoaiSanPham pl
    ON sp.MaPhanLoai = pl.MaPhanLoai

LEFT JOIN NhaCungCap ncc
    ON sp.MaNCC = ncc.MaNCC

WHERE
    sp.TenSanPham LIKE @tk
    OR sp.MaSanPham LIKE @tk";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tk", "%" + tukhoa + "%");
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        // =====================================
                        // LOAD ẢNH
                        // =====================================
                        Image img = null;

                        try
                        {
                            string tenAnh =
                                reader["HinhAnh"].ToString();

                            string duongDan =
                                Path.Combine(
                                @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\",
                                tenAnh);

                            if (File.Exists(duongDan))
                            {
                                using (Image originalImg = Image.FromFile(duongDan))
                                {
                                    Bitmap resizedImg = new Bitmap(60, 60);

                                    using (Graphics g = Graphics.FromImage(resizedImg))
                                    {
                                        g.InterpolationMode =
                                            InterpolationMode.HighQualityBicubic;

                                        g.DrawImage(originalImg, 0, 0, 60, 60);
                                    }

                                    img = resizedImg;
                                }
                            }
                        }
                        catch
                        {

                        }

                        // =====================================
                        // THÊM DỮ LIỆU
                        // =====================================
                        dataGridView_sanpham.Rows.Add(
                            img,

                            reader["MaSanPham"],
                            reader["TenSanPham"],
                            reader["GiaBan"],
                             reader["GiaVon"],
                            reader["SoLuongTon"],
                            reader["DonViTinh"],
                            reader["MoTa"],
                            reader["XuatXu"],
                            reader["SoSaoOCOP"],
                            Convert.ToDateTime(
                                reader["NgayNhap"])
                                .ToString("dd/MM/yyyy"),

                            reader["TrangThai"],
                            reader["MaPhanLoai"],
                            reader["TenPhanLoai"],
                            reader["MaNCC"],
                            reader["TenNCC"],
                            reader["HinhAnh"]);
                    }

                    reader.Close();
                }

                // =====================================
                // STYLE
                // =====================================
                dataGridView_sanpham.RowTemplate.Height = 65;

                dataGridView_sanpham.Columns["col_anh"].Width = 65;

                dataGridView_sanpham.Columns["col_anh"]
                    .DefaultCellStyle.Padding = new Padding(2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void txt_timkiem_sp_TextChanged(object sender, EventArgs e)
        {
            HienThiSanPham(txt_timkiem_sp.Text.Trim());
        }

        string tenAnh = "";
        private void txt_nguon_anh_Click(
    object sender,
    EventArgs e)
        {
            OpenFileDialog ofd =
                new OpenFileDialog();

            ofd.Filter =
                "Image Files|*.jpg;*.jpeg;*.png;*.jfif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // ĐƯỜNG DẪN ẢNH
                txt_nguon_anh.Text = ofd.FileName;

                // HIỂN THỊ ẢNH
                pictureBox_anh_sp.Image =
                    Image.FromFile(ofd.FileName);

                pictureBox_anh_sp.SizeMode =
                    PictureBoxSizeMode.Zoom;

                // LẤY TÊN FILE
                tenAnh = Path.GetFileName(ofd.FileName);
            }
        }
        private void LoadLoaiSanPham()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                    "SELECT * FROM PhanLoaiSanPham";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbo_loai_sp.DataSource = dt;

                cbo_loai_sp.DisplayMember =
                    "TenPhanLoai";

                cbo_loai_sp.ValueMember =
                    "MaPhanLoai";
            }
        }
        private void LoadNhaCungCap()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                    "SELECT * FROM NhaCungCap";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbo_nhacc.DataSource = dt;

                cbo_nhacc.DisplayMember =
                    "TenNCC";

                cbo_nhacc.ValueMember =
                    "MaNCC";
            }
        }

        private void btn_them_sp_Click(object sender, EventArgs e)
        {
            // =========================
            // XÓA TRẮNG CONTROL
            // =========================
            txt_masp.Clear();
            txt_tensp.Clear();
            txt_giaban.Clear();
            txt_donvitinh.Clear();
            txt_mota.Clear();
            txt_xuatsu.Clear();
            txt_saoocop.Clear();
            txt_nguon_anh.Clear();

            NumericUpDown1_soluongton.Value = 0;

            pictureBox_anh_sp.Image = null;

            cbo_loai_sp.SelectedIndex = -1;
            cbo_nhacc.SelectedIndex = -1;

            radioButton_trangthai_conhang.Checked = false;
            radioButton_trangthai_hethang.Checked = false;

            txt_masp.Focus();
            txt_masp.ReadOnly = false;
        }

        private void dataGridView_sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dataGridView_sanpham.Rows[e.RowIndex];

            // =====================================
            // HIỂN THỊ THÔNG TIN
            // =====================================
            txt_masp.Text =
                row.Cells["col_masp"].Value.ToString();
            txt_masp.ReadOnly = true;

            txt_tensp.Text =
                row.Cells["col_tensp"].Value.ToString();

            txt_giaban.Text =
                row.Cells["col_giaban"].Value.ToString();

            txt_giavon.Text =
             row.Cells["col_giavon"].Value.ToString();

            NumericUpDown1_soluongton.Value =
                Convert.ToDecimal(
                    row.Cells["col_soluong"].Value);

            txt_donvitinh.Text =
                row.Cells["col_donvitinh"].Value.ToString();

            txt_mota.Text =
                row.Cells["col_mota"].Value.ToString();

            txt_xuatsu.Text =
                row.Cells["col_xuatxu"].Value.ToString();

            txt_saoocop.Text =
                row.Cells["col_saoocop"].Value.ToString();

            dateTimePicker_ngaynhap.Value =
    DateTime.ParseExact(
        row.Cells["col_ngaynhap"].Value.ToString(),
        "dd/MM/yyyy",
        CultureInfo.InvariantCulture);

            // =====================================
            // TRẠNG THÁI
            // =====================================
            string trangThai =
                row.Cells["col_trangthai"].Value.ToString();

            if (trangThai == "Còn hàng")
            {
                radioButton_trangthai_conhang.Checked = true;
            }
            else
            {
                radioButton_trangthai_hethang.Checked = true;
            }

            // =====================================
            // COMBOBOX
            // =====================================
            cbo_loai_sp.SelectedValue =
                row.Cells["col_phanloai"].Value.ToString();

            cbo_nhacc.Text =
             row.Cells["col_tenncc"].Value.ToString();

            // =====================================
            // ẢNH
            // =====================================
            try
            {
                tenAnh =
    row.Cells["col_hinhanh"].Value.ToString();

                txt_nguon_anh.Text = tenAnh;

                string duongDan =
                    Path.Combine(
                    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\",
                    tenAnh);

                if (File.Exists(duongDan))
                {
                    pictureBox_anh_sp.Image =
                        new Bitmap(duongDan);

                    pictureBox_anh_sp.SizeMode =
                        PictureBoxSizeMode.Zoom;
                }
            }
            catch
            {

            }
        }

        private void btn_suasp_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_giaban.Text.Trim() == "" ||
    txt_giavon.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập giá bán và giá vốn!");

                    return;
                }
                decimal giaBan =
    Convert.ToDecimal(txt_giaban.Text);

                decimal giaVon =
                    Convert.ToDecimal(txt_giavon.Text);

                if (giaVon >= giaBan)
                {
                    MessageBox.Show(
                        "Giá vốn phải nhỏ hơn giá bán!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txt_giavon.Focus();
                    return;
                }

                string trangThai = "";

                if (radioButton_trangthai_conhang.Checked)
                {
                    trangThai = "Còn hàng";
                }
                else
                {
                    trangThai = "Hết hàng";
                }

                // =====================================
                // COPY ẢNH
                // =====================================
                string thuMucAnh =
                    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\";

                if (!Directory.Exists(thuMucAnh))
                {
                    Directory.CreateDirectory(thuMucAnh);
                }

                if (txt_nguon_anh.Text != "")
                {
                    string duongDanMoi =
                        Path.Combine(thuMucAnh, tenAnh);

                    if (!File.Exists(duongDanMoi))
                    {
                        File.Copy(
                            txt_nguon_anh.Text,
                            duongDanMoi);
                    }
                }

                // =====================================
                // UPDATE
                // =====================================
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
UPDATE SanPham
SET
    TenSanPham = @tensp,
    GiaBan = @giaban,
 GiaVon = @giavon,
    SoLuongTon = @soluong,
    DonViTinh = @donvitinh,
    HinhAnh = @hinhanh,
    MoTa = @mota,
    XuatXu = @xuatxu,
    SoSaoOCOP = @saoocop,
    NgayNhap = @ngaynhap,
    TrangThai = @trangthai,
    MaPhanLoai = @mapl,
    MaNCC = @mancc
WHERE MaSanPham = @masp";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@masp",
                        txt_masp.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@tensp",
                        txt_tensp.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@giaban",
                        Convert.ToDecimal(txt_giaban.Text));
                    cmd.Parameters.AddWithValue(
    "@giavon",
    Convert.ToDecimal(txt_giavon.Text));
                    cmd.Parameters.AddWithValue(
                        "@soluong",
                        NumericUpDown1_soluongton.Value);

                    cmd.Parameters.AddWithValue(
                        "@donvitinh",
                        txt_donvitinh.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@hinhanh",
                        tenAnh);

                    cmd.Parameters.AddWithValue(
                        "@mota",
                        txt_mota.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@xuatxu",
                        txt_xuatsu.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@saoocop",
                        Convert.ToInt32(txt_saoocop.Text));

                    cmd.Parameters.AddWithValue(
                        "@ngaynhap",
                        dateTimePicker_ngaynhap.Value);

                    cmd.Parameters.AddWithValue(
                        "@trangthai",
                        trangThai);

                    cmd.Parameters.AddWithValue(
                        "@mapl",
                        cbo_loai_sp.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@mancc",
                        cbo_nhacc.SelectedValue);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Sửa sản phẩm thành công!");

                    HienThiSanPham();
                    // =========================
                    // XÓA TRẮNG CONTROL
                    // =========================
                    txt_masp.Clear();
                    txt_tensp.Clear();
                    txt_giaban.Clear();
                    txt_donvitinh.Clear();
                    txt_mota.Clear();
                    txt_xuatsu.Clear();
                    txt_saoocop.Clear();
                    txt_nguon_anh.Clear();

                    NumericUpDown1_soluongton.Value = 0;

                    pictureBox_anh_sp.Image = null;

                    cbo_loai_sp.SelectedIndex = -1;
                    cbo_nhacc.SelectedIndex = -1;

                    radioButton_trangthai_conhang.Checked = false;
                    radioButton_trangthai_hethang.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btb_xoasp_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_masp.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn xóa sản phẩm này?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                    return;

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                        "DELETE FROM SanPham WHERE MaSanPham = @masp";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@masp",
                        txt_masp.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa sản phẩm thành công!");

                // LOAD LẠI GRID
                HienThiSanPham();

                // =========================
                // XÓA TRẮNG CONTROL
                // =========================
                txt_masp.Clear();
                txt_tensp.Clear();
                txt_giaban.Clear();
                txt_donvitinh.Clear();
                txt_mota.Clear();
                txt_xuatsu.Clear();
                txt_saoocop.Clear();
                txt_nguon_anh.Clear();

                NumericUpDown1_soluongton.Value = 0;

                pictureBox_anh_sp.Image = null;

                cbo_loai_sp.SelectedIndex = -1;
                cbo_nhacc.SelectedIndex = -1;

                radioButton_trangthai_conhang.Checked = false;
                radioButton_trangthai_hethang.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_luu_tt_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_giaban.Text.Trim() == "" ||
    txt_giavon.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập giá bán và giá vốn!");

                    return;
                }
                decimal giaBan =
    Convert.ToDecimal(txt_giaban.Text);

                decimal giaVon =
                    Convert.ToDecimal(txt_giavon.Text);

                if (giaVon >= giaBan)
                {
                    MessageBox.Show(
                        "Giá vốn phải nhỏ hơn giá bán!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txt_giavon.Focus();
                    return;
                }

                // =====================================
                // TRẠNG THÁI
                // =====================================
                string trangThai = "";

                if (radioButton_trangthai_conhang.Checked)
                {
                    trangThai = "Còn hàng";
                }
                else
                {
                    trangThai = "Hết hàng";
                }

                // =====================================
                // COPY ẢNH
                // =====================================
                string thuMucAnh =
                    @"D:\Khoa luan tot nghiep Le Quang Thanh - App quan li nong san\Anh_SP\";

                if (!Directory.Exists(thuMucAnh))
                {
                    Directory.CreateDirectory(thuMucAnh);
                }

                string duongDanMoi =
                    Path.Combine(thuMucAnh, tenAnh);

                if (!File.Exists(duongDanMoi))
                {
                    File.Copy(
                        txt_nguon_anh.Text,
                        duongDanMoi);
                }

                // =====================================
                // INSERT DATABASE
                // =====================================
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
INSERT INTO SanPham
(
    MaSanPham,
    TenSanPham,
    GiaBan,
GiaVon,
    SoLuongTon,
    DonViTinh,
    HinhAnh,
    MoTa,
    XuatXu,
    SoSaoOCOP,
    NgayNhap,
    TrangThai,
    MaPhanLoai,
    MaNCC
)
VALUES
(
    @masp,
    @tensp,
    @giaban,
  GiaVon,
    @soluong,
    @donvitinh,
    @hinhanh,
    @mota,
    @xuatxu,
    @saoocop,
    @ngaynhap,
    @trangthai,
    @mapl,
    @mancc
)";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@masp",
                        txt_masp.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@tensp",
                        txt_tensp.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@giaban",
                        Convert.ToDecimal(
                            txt_giaban.Text));

                    cmd.Parameters.AddWithValue(
    "@giavon",
    Convert.ToDecimal(txt_giavon.Text));

                    cmd.Parameters.AddWithValue(
                        "@soluong",
                        NumericUpDown1_soluongton.Value);

                    cmd.Parameters.AddWithValue(
                        "@donvitinh",
                        txt_donvitinh.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@hinhanh",
                        tenAnh);

                    cmd.Parameters.AddWithValue(
                        "@mota",
                        txt_mota.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@xuatxu",
                        txt_xuatsu.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@saoocop",
                        Convert.ToInt32(
                            txt_saoocop.Text));

                    cmd.Parameters.AddWithValue(
                        "@ngaynhap",
                        dateTimePicker_ngaynhap.Value);

                    cmd.Parameters.AddWithValue(
                        "@trangthai",
                        trangThai);

                    cmd.Parameters.AddWithValue(
                        "@mapl",
                        cbo_loai_sp.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@mancc",
                        cbo_nhacc.SelectedValue);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Thêm sản phẩm thành công!");

                    HienThiSanPham();
                    // =========================
                    // XÓA TRẮNG CONTROL
                    // =========================
                    txt_masp.Clear();
                    txt_tensp.Clear();
                    txt_giaban.Clear();
                    txt_donvitinh.Clear();
                    txt_mota.Clear();
                    txt_xuatsu.Clear();
                    txt_saoocop.Clear();
                    txt_nguon_anh.Clear();
                    txt_giavon.Clear();
                    NumericUpDown1_soluongton.Value = 0;

                    pictureBox_anh_sp.Image = null;

                    cbo_loai_sp.SelectedIndex = -1;
                    cbo_nhacc.SelectedIndex = -1;

                    radioButton_trangthai_conhang.Checked = false;
                    radioButton_trangthai_hethang.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_khohang_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form_ql_kho f =
                new Form_ql_kho(hoTen, vaiTro);

            f.ShowDialog();

            this.Show();


        }

        private void btn_huy_hang_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form_huy_hang f =
                new Form_huy_hang(hoTen, vaiTro);

            f.ShowDialog();

            this.Show();
        }
    }
}

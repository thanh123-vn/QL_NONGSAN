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
using System.Linq;
using System.Text;
namespace QL_NONGSAN
{
    public partial class Form_baocao : Form
    {
        string hoTen;
        string vaiTro;


        public Form_baocao(string ten, string vt)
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
        private ToolTip chartToolTip = new ToolTip();
        private List<PointF> revenuePoints = new List<PointF>();

        private List<RectangleF> barRects = new List<RectangleF>();
        private Rectangle pieRectOnlineOffline;
        private string cheDoLoc = "NGAY";
        private DateTime tuNgay;
        private DateTime denNgay;



        class PieSliceInfo
        {
            public string Label;
            public decimal Value;
            public float StartAngle;
            public float SweepAngle;
        }
        private List<PieSliceInfo> loaiSlices =
    new List<PieSliceInfo>();

        private List<PieSliceInfo> spSlices =
            new List<PieSliceInfo>();


        private void LoadDashboardCards(DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                //============================
                // 1. Tổng doanh thu
                //============================
                string sqlRevenue = @"
        SELECT
        ISNULL(
        (
           SELECT SUM(TongTien)
FROM HoaDon
WHERE TrangThai = N'Đã thanh toán'
AND NgayLap >= @FromDate
AND NgayLap < DATEADD(DAY,1,@ToDate)
        ),0)

        +

        ISNULL(
        (
            SELECT SUM(TongThanhToan)
FROM DonHangOnline
WHERE TrangThai = N'Đã giao'
AND NgayDat >= @FromDate
AND NgayDat < DATEADD(DAY,1,@ToDate)
        ),0)";

                SqlCommand cmdRevenue = new SqlCommand(sqlRevenue, conn);

                cmdRevenue.Parameters.AddWithValue("@FromDate", fromDate);
                cmdRevenue.Parameters.AddWithValue("@ToDate", toDate);

                decimal tongDoanhThu =
                    Convert.ToDecimal(cmdRevenue.ExecuteScalar());

                //============================
                // 2. Tổng đơn hàng
                //============================
                string sqlOrders = @"
        SELECT
        (
            SELECT COUNT(*)
FROM HoaDon
WHERE TrangThai = N'Đã thanh toán'
AND NgayLap >= @FromDate
AND NgayLap < DATEADD(DAY,1,@ToDate)
        )

        +

        (
          SELECT COUNT(*)
FROM DonHangOnline
WHERE TrangThai = N'Đã giao'
AND NgayDat >= @FromDate
AND NgayDat < DATEADD(DAY,1,@ToDate)
        )";

                SqlCommand cmdOrders = new SqlCommand(sqlOrders, conn);

                cmdOrders.Parameters.AddWithValue("@FromDate", fromDate);
                cmdOrders.Parameters.AddWithValue("@ToDate", toDate);

                int tongDonHang =
                    Convert.ToInt32(cmdOrders.ExecuteScalar());

                //============================
                // 3. Tổng nhập hàng
                //============================
                string sqlCost = @"
        SELECT ISNULL(SUM(TongTien),0)
        FROM DonDatHangNCC
       WHERE NgayDat >= @FromDate
AND NgayDat < DATEADD(DAY,1,@ToDate)";

                SqlCommand cmdCost = new SqlCommand(sqlCost, conn);

                cmdCost.Parameters.AddWithValue("@FromDate", fromDate);
                cmdCost.Parameters.AddWithValue("@ToDate", toDate);

                decimal tongNhap =
                    Convert.ToDecimal(cmdCost.ExecuteScalar());

                //============================
                // 4. Lợi nhuận
                //============================
                decimal loiNhuan = tongDoanhThu - tongNhap;

                //============================
                // 5. AOV
                //============================
                decimal aov = 0;

                if (tongDonHang > 0)
                {
                    aov = tongDoanhThu / tongDonHang;
                }
                // tổng sản phẩm đã bán
                string sqlTongSP = @"
SELECT COUNT(*)
FROM SanPham";

                SqlCommand cmdTongSP = new SqlCommand(sqlTongSP, conn);

                int tongSPDangKD =
                    Convert.ToInt32(cmdTongSP.ExecuteScalar());

                string sqlSPDaBan = @"
SELECT ISNULL(SUM(SoLuong),0)
FROM
(
    SELECT SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon = HD.MaHoaDon
WHERE HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)
    UNION ALL

    SELECT SoLuong
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang = DH.MaDonHang
WHERE DH.NgayDat >= @FromDate
AND DH.TrangThai = N'Đã giao') X";

                SqlCommand cmdSPDaBan =
                    new SqlCommand(sqlSPDaBan, conn);

                cmdSPDaBan.Parameters.AddWithValue("@FromDate", fromDate);
                cmdSPDaBan.Parameters.AddWithValue("@ToDate", toDate);

                int tongSPDaBan =
                    Convert.ToInt32(cmdSPDaBan.ExecuteScalar());


                //Sản phẩm bán chạy nhất
                string sqlBestProduct = @"

SELECT TOP 1
    SP.TenSanPham,
    SUM(X.SoLuong) AS TongSL,
    SUM(X.ThanhTien) AS TongTien
FROM
(
    SELECT MaSanPham,SoLuong,ThanhTien
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
    WHERE  HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)
    UNION ALL

    SELECT MaSanPham,SoLuong,ThanhTien
    FROM ChiTietHoaDon CT
INNER JOIN HoaDon HD
ON CT.MaHoaDon=HD.MaHoaDon
WHERE HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)
) X
INNER JOIN SanPham SP
ON X.MaSanPham = SP.MaSanPham

GROUP BY SP.TenSanPham
ORDER BY TongSL DESC";

                SqlCommand cmdBest =
                    new SqlCommand(sqlBestProduct, conn);

                cmdBest.Parameters.AddWithValue("@FromDate", fromDate);
                cmdBest.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataReader rdBest = cmdBest.ExecuteReader();

                if (rdBest.Read())
                {
                    lbl_sp_ban_chay_nhat.Text =
                        rdBest["TenSanPham"].ToString()
                        + " | SL: "
                        + rdBest["TongSL"].ToString()
                        + " | "
                        + Convert.ToDecimal(rdBest["TongTien"])
                            .ToString("N0") + " đ";
                }

                rdBest.Close();


                // Loại sản phẩm bán chạy nhất
                string sqlBestCategory = @"

SELECT TOP 1
PL.TenPhanLoai,
SUM(X.SoLuong) TongSL

FROM
(
    SELECT MaSanPham,SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
   WHERE HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)

    UNION ALL

   SELECT MaSanPham,SoLuong
FROM ChiTietDonHangOnline CT
INNER JOIN DonHangOnline DH
ON CT.MaDonHang=DH.MaDonHang
WHERE DH.TrangThai = N'Đã giao'
AND DH.NgayDat >= @FromDate
AND DH.NgayDat < DATEADD(DAY,1,@ToDate)
) X

INNER JOIN SanPham SP
ON X.MaSanPham=SP.MaSanPham

INNER JOIN PhanLoaiSanPham PL
ON SP.MaPhanLoai=PL.MaPhanLoai

GROUP BY PL.TenPhanLoai

ORDER BY TongSL DESC";

                SqlCommand cmdBestCate =
                    new SqlCommand(sqlBestCategory, conn);

                cmdBestCate.Parameters.AddWithValue("@FromDate", fromDate);
                cmdBestCate.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataReader rdCate =
                    cmdBestCate.ExecuteReader();

                if (rdCate.Read())
                {
                    lbl_loai_sp_ban_chay_nhat.Text =
                        rdCate["TenPhanLoai"].ToString()
                        + " | SL: "
                        + rdCate["TongSL"].ToString();
                }

                rdCate.Close();

                //Sản phẩm bán chậm nhất
                string sqlLowProduct = @"

SELECT TOP 1
    SP.TenSanPham,
    SUM(X.SoLuong) AS TongSL,
    SUM(X.ThanhTien) AS TongTien
FROM
(
    SELECT MaSanPham,SoLuong,ThanhTien
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)

    UNION ALL

    SELECT MaSanPham,SoLuong,ThanhTien
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang=DH.MaDonHang
   WHERE DH.NgayDat >= @FromDate
AND DH.NgayDat < DATEADD(DAY,1,@ToDate)
) X
INNER JOIN SanPham SP
ON X.MaSanPham = SP.MaSanPham

GROUP BY SP.TenSanPham
ORDER BY TongSL ASC";

                SqlCommand cmdLow =
                    new SqlCommand(sqlLowProduct, conn);

                cmdLow.Parameters.AddWithValue("@FromDate", fromDate);
                cmdLow.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataReader rdLow = cmdLow.ExecuteReader();

                if (rdLow.Read())
                {
                    lbl_sp_ban_cham_nhat.Text =
                        rdLow["TenSanPham"].ToString()
                        + " | SL: "
                        + rdLow["TongSL"].ToString()
                        + " | "
                        + Convert.ToDecimal(rdLow["TongTien"])
                            .ToString("N0") + " đ";
                }

                rdLow.Close();

                // Loại sản phẩm bán chạy nhất
                string sqlLowCategory = @"

SELECT TOP 1
PL.TenPhanLoai,
SUM(X.SoLuong) TongSL

FROM
(
    SELECT MaSanPham,SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.NgayLap >= @FromDate
AND HD.NgayLap < DATEADD(DAY,1,@ToDate)

    UNION ALL

    SELECT MaSanPham,SoLuong
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang=DH.MaDonHang
 WHERE DH.NgayDat >= @FromDate
AND DH.NgayDat < DATEADD(DAY,1,@ToDate)
) X

INNER JOIN SanPham SP
ON X.MaSanPham=SP.MaSanPham

INNER JOIN PhanLoaiSanPham PL
ON SP.MaPhanLoai=PL.MaPhanLoai

GROUP BY PL.TenPhanLoai

ORDER BY TongSL ASC";

                SqlCommand cmdLowCate =
                    new SqlCommand(sqlLowCategory, conn);

                cmdLowCate.Parameters.AddWithValue("@FromDate", fromDate);
                cmdLowCate.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataReader rdLowCate =
                    cmdLowCate.ExecuteReader();

                if (rdLowCate.Read())
                {
                    lbl_loai_sp_ban_cham_nhat.Text =
                        rdLowCate["TenPhanLoai"].ToString()
                        + " | SL: "
                        + rdLowCate["TongSL"].ToString();
                }

                rdLowCate.Close();




                //============================
                // HIỂN THỊ LABEL
                //============================

                lbl_tongdoanhthu.Text =
                    tongDoanhThu.ToString("N0") + " đ";

                lbl_tongdonhang.Text =
                    tongDonHang.ToString();

                int soMoc = 1;

                if (lbl_doanhthu_tb_title.Text.Contains("tháng"))
                {
                    soMoc =
                        ((toDate.Year - fromDate.Year) * 12)
                        + toDate.Month
                        - fromDate.Month + 1;
                }
                else
                {
                    soMoc =
                        (toDate.Date - fromDate.Date).Days + 1;
                }

                decimal doanhThuTB = 0;

                if (soMoc > 0)
                    doanhThuTB = tongDoanhThu / soMoc;

                lbl_doanhthu_tb_1ngay.Text =
                    doanhThuTB.ToString("N0") + " đ";

                lbl_aov.Text =
                    aov.ToString("N0") + " đ";

                lbl_tongsp_dangkinhdoanh.Text =
    tongSPDangKD.ToString();

                lbl_tongsp_daban.Text =
                    tongSPDaBan.ToString();
            }
        }

        private List<decimal> chartValues = new List<decimal>();
        private List<string> chartLabels = new List<string>();
        private string chartTitle = "";

        private void LoadRevenueChart(DateTime fromDate,
                              DateTime toDate,
                              bool groupByMonth)
        {
            chartValues.Clear();
            chartLabels.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                if (!groupByMonth)
                {
                    // doanh thu theo ngày

                    string sql = @"

SELECT
    Ngay,
    SUM(DoanhThu) TongTien
FROM
(
    SELECT
        CAST(NgayLap AS DATE) Ngay,
        TongTien DoanhThu
    FROM HoaDon
    WHERE TrangThai=N'Đã thanh toán'

    UNION ALL

   SELECT
    CAST(NgayDat AS DATE),
    TongThanhToan
FROM DonHangOnline
WHERE TrangThai = N'Đã giao'
) X

WHERE X.Ngay >= @FromDate
AND X.Ngay < DATEADD(DAY,1,@ToDate)

GROUP BY Ngay

ORDER BY Ngay";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate.Date;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate.Date;

                    Dictionary<DateTime, decimal> data =
                        new Dictionary<DateTime, decimal>();

                    SqlDataReader rd = cmd.ExecuteReader();

                    while (rd.Read())
                    {
                        data.Add(
                            Convert.ToDateTime(rd["Ngay"]),
                            Convert.ToDecimal(rd["TongTien"]));
                    }

                    rd.Close();

                    for (DateTime d = fromDate.Date;
                         d <= toDate.Date;
                         d = d.AddDays(1))
                    {
                        chartLabels.Add(d.Day.ToString());

                        if (data.ContainsKey(d))
                            chartValues.Add(data[d]);
                        else
                            chartValues.Add(0);
                    }
                }
                else
                {
                    // doanh thu theo tháng

                    string sql = @"

SELECT
    YEAR(Ngay) Nam,
    MONTH(Ngay) Thang,
    SUM(DoanhThu) TongTien
FROM
(
    SELECT NgayLap Ngay,
           TongTien DoanhThu
    FROM HoaDon
    WHERE TrangThai=N'Đã thanh toán'

    UNION ALL

    SELECT NgayDat,
           TongThanhToan
    FROM DonHangOnline
) X

WHERE Ngay BETWEEN @FromDate
               AND @ToDate

GROUP BY
    YEAR(Ngay),
    MONTH(Ngay)

ORDER BY
    YEAR(Ngay),
    MONTH(Ngay)";

                    SqlCommand cmd =
     new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.Date);

                    cmd.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.Date);

                    Dictionary<string, decimal> data =
    new Dictionary<string, decimal>();
                    SqlDataReader rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        string key =
                            Convert.ToInt32(rd["Thang"]).ToString("00")
                            + "/"
                            + rd["Nam"].ToString();

                        data[key] =
                            Convert.ToDecimal(rd["TongTien"]);
                    }

                    rd.Close();

                    DateTime month =
    new DateTime(
        fromDate.Year,
        fromDate.Month,
        1);

                    while (month <= toDate)
                    {
                        string key =
                            month.ToString("MM/yyyy");

                        chartLabels.Add(key);

                        if (data.ContainsKey(key))
                            chartValues.Add(data[key]);
                        else
                            chartValues.Add(0);

                        month = month.AddMonths(1);
                    }
                }
            }

            ShadowPanel_dt_theo_tg.Invalidate();
        }

        private void ShadowPanel_dt_theo_tg_Paint(
    object sender,
    PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            Rectangle rect =
                ShadowPanel_dt_theo_tg.ClientRectangle;

            int left = 60;
            int right = 30;
            int top = 40;
            int bottom = 50;

            Rectangle chartArea =
                new Rectangle(
                    left,
                    top,
                    rect.Width - left - right,
                    rect.Height - top - bottom);

            if (chartValues.Count == 0)
                return;

            decimal maxValue =
                chartValues.Max();

            if (maxValue <= 0)
                maxValue = 1;

            Pen axisPen =
    new Pen(Color.FromArgb(180, 200, 180), 1);
            for (int i = 0; i <= 5; i++)
            {
                float y =
                    chartArea.Top +
                    i * chartArea.Height / 5f;

                using (Pen gridPen =
                    new Pen(Color.FromArgb(230, 240, 230), 1))
                {
                    gridPen.DashStyle =
                        DashStyle.Dash;

                    g.DrawLine(
                        gridPen,
                        chartArea.Left,
                        y,
                        chartArea.Right,
                        y);
                }
            }
            g.DrawLine(
                axisPen,
                chartArea.Left,
                chartArea.Bottom,
                chartArea.Right,
                chartArea.Bottom);

            g.DrawLine(
                axisPen,
                chartArea.Left,
                chartArea.Top,
                chartArea.Left,
                chartArea.Bottom);

            int count = chartValues.Count;

            float stepX = 0;

            if (count > 1)
            {
                stepX = (float)chartArea.Width / (count - 1);
            }

            PointF[] points = new PointF[count];
            revenuePoints.Clear();

            for (int i = 0; i < count; i++)
            {
                float x =
                    chartArea.Left +
                    i * stepX;

                float y =
                    chartArea.Bottom -
                    (float)(chartValues[i]
                    / maxValue
                    * chartArea.Height);

                points[i] =
                    new PointF(x, y);
                revenuePoints.Add(points[i]);
            }

            using (Pen linePen =
    new Pen(
    Color.FromArgb(46, 125, 50),
    4))
            {
                if (points.Length >= 2)
                {
                    g.DrawCurve(linePen, points, 0.5f);
                    linePen.LineJoin =
    LineJoin.Round;
                }
            }

            for (int i = 0; i < points.Length; i++)
            {
                PointF p = points[i];

                g.FillEllipse(
                    Brushes.White,
                    p.X - 6,
                    p.Y - 6,
                    12,
                    12);

                g.DrawEllipse(
                    new Pen(
                        Color.FromArgb(76, 175, 80),
                        3),
                    p.X - 6,
                    p.Y - 6,
                    12,
                    12);

                string value =
                    chartValues[i].ToString("N0");

                SizeF sz =
                    g.MeasureString(
                        value,
                        Font);

                g.DrawString(
                    value,
                    new Font(
                        "Segoe UI",
                        8,
                        FontStyle.Bold),
                    Brushes.DarkGreen,
                    p.X - sz.Width / 2,
                    p.Y - 25);
            }

            for (int i = 0; i < count; i++)
            {
                SizeF sz =
                    g.MeasureString(
                        chartLabels[i],
                        Font);

                g.DrawString(
                    chartLabels[i],
                    Font,
                    Brushes.Black,
                    points[i].X - sz.Width / 2,
                    chartArea.Bottom + 5);
            }

            g.DrawString(
                chartTitle,
                new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold),
                Brushes.Black,
                chartArea.Left,
                10);
        }

        private DateTime GetFirstDataDate()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT MIN(NgayMin)
FROM
(
    SELECT MIN(NgayLap) NgayMin
    FROM HoaDon

    UNION ALL

    SELECT MIN(NgayDat)
    FROM DonHangOnline
) X";

                object result =
                    new SqlCommand(sql, conn)
                    .ExecuteScalar();

                if (result != DBNull.Value)
                    return Convert.ToDateTime(result);

                return DateTime.Now;
            }
        }

        private void LoadRevenueChartByYear(
    DateTime fromDate,
    DateTime toDate)
        {
            chartValues.Clear();
            chartLabels.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT
    YEAR(Ngay) Nam,
    SUM(DoanhThu) TongTien
FROM
(
    SELECT
        NgayLap Ngay,
        TongTien DoanhThu
    FROM HoaDon
    WHERE TrangThai=N'Đã thanh toán'

    UNION ALL

    SELECT
        NgayDat,
        TongThanhToan
    FROM DonHangOnline
) X

GROUP BY YEAR(Ngay)

ORDER BY YEAR(Ngay)";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                while (rd.Read())
                {
                    chartLabels.Add(
                        rd["Nam"].ToString());

                    chartValues.Add(
                        Convert.ToDecimal(
                            rd["TongTien"]));
                }

                rd.Close();
            }

            ShadowPanel_dt_theo_tg.Invalidate();
        }

        decimal doanhThuOffline = 0;
        decimal doanhThuOnline = 0;
        private void LoadOnlineOfflineRevenue(
    DateTime fromDate,
    DateTime toDate)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT
(
    SELECT ISNULL(SUM(TongTien),0)
    FROM HoaDon
    WHERE TrangThai=N'Đã thanh toán'
    AND NgayLap>=@FromDate
    AND NgayLap<DATEADD(DAY,1,@ToDate)
) AS OfflineRevenue,

(
   SELECT ISNULL(SUM(TongThanhToan),0)
FROM DonHangOnline
WHERE TrangThai = N'Đã giao'
AND NgayDat>=@FromDate
AND NgayDat<DATEADD(DAY,1,@ToDate)
) AS OnlineRevenue";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@FromDate",
                    fromDate);

                cmd.Parameters.AddWithValue(
                    "@ToDate",
                    toDate);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                if (rd.Read())
                {
                    doanhThuOffline =
                        Convert.ToDecimal(
                            rd["OfflineRevenue"]);

                    doanhThuOnline =
                        Convert.ToDecimal(
                            rd["OnlineRevenue"]);
                }

                rd.Close();
            }

            ShadowPanel_dt_online_offline.Invalidate();
        }

        private void ShadowPanel_dt_online_offline_Paint(
    object sender,
    PaintEventArgs e)
        {
            pieRectOnlineOffline =
    new Rectangle(
        20,
        50,
        220,
        220);

            Rectangle pieRect = pieRectOnlineOffline;
            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            Rectangle rect =
                ShadowPanel_dt_online_offline
                .ClientRectangle;

            decimal total =
                doanhThuOffline +
                doanhThuOnline;

            if (total <= 0)
                return;
            float offlinePercent =
                (float)
                (doanhThuOffline * 100 / total);

            float onlinePercent =
                100f - offlinePercent;

            float offlineAngle =
                offlinePercent * 3.6f;

            float onlineAngle =
                360 - offlineAngle;
            Color offlineColor =
    Color.FromArgb(
        46,
        125,
        50);

            Color onlineColor =
                Color.FromArgb(
                    129,
                    199,
                    132);
            using (SolidBrush shadow =
    new SolidBrush(
        Color.FromArgb(
            30,
            Color.Black)))
            {
                g.FillEllipse(
                    shadow,
                    pieRect.X + 6,
                    pieRect.Y + 6,
                    pieRect.Width,
                    pieRect.Height);
            }
            using (SolidBrush br1 =
    new SolidBrush(offlineColor))
            {
                g.FillPie(
                    br1,
                    pieRect,
                    -90,
                    offlineAngle);
            }

            using (SolidBrush br2 =
                new SolidBrush(onlineColor))
            {
                g.FillPie(
                    br2,
                    pieRect,
                    -90 + offlineAngle,
                    onlineAngle);
            }

            string totalText =
                total.ToString("N0") + " đ";

            SizeF sz =
                g.MeasureString(
                    totalText,
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold));

            g.DrawString(
                totalText,
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                Brushes.White,
                pieRect.X +
                pieRect.Width / 2 -
                sz.Width / 2,
                pieRect.Y +
                pieRect.Height / 2 -
                sz.Height / 2);
            int x = 280;
            int y = 90;
            g.FillRectangle(
    new SolidBrush(offlineColor),
    x,
    y,
    18,
    18);

            g.DrawString(
                "Tại cửa hàng",
                Font,
                Brushes.Black,
                x + 30,
                y - 2);

            g.DrawString(
                doanhThuOffline.ToString("N0") + " đ",
                Font,
                Brushes.DarkGreen,
                x + 30,
                y + 18);

            g.DrawString(
                offlinePercent.ToString("0.0") + "%",
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                Brushes.DarkGreen,
                x + 160,
                y + 5);
            y += 80;

            g.FillRectangle(
                new SolidBrush(onlineColor),
                x,
                y,
                18,
                18);

            g.DrawString(
                "Online",
                Font,
                Brushes.Black,
                x + 30,
                y - 2);

            g.DrawString(
                doanhThuOnline.ToString("N0") + " đ",
                Font,
                Brushes.DarkGreen,
                x + 30,
                y + 18);

            g.DrawString(
                onlinePercent.ToString("0.0") + "%",
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                Brushes.DarkGreen,
                x + 160,
                y + 5);
        }
        private List<string> top10Labels =
    new List<string>();

        private List<int> top10Values =
            new List<int>();
        private void LoadTop10BestProducts(
    DateTime fromDate,
    DateTime toDate)
        {
            top10Labels.Clear();
            top10Values.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT TOP 10
    SP.TenSanPham,
    SUM(X.SoLuong) TongSL

FROM
(
    SELECT MaSanPham,SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon = HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND HD.NgayLap>=@FromDate
    AND HD.NgayLap<DATEADD(DAY,1,@ToDate)

    UNION ALL

    SELECT MaSanPham,SoLuong
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang = DH.MaDonHang
    WHERE DH.NgayDat>=@FromDate
    AND DH.NgayDat<DATEADD(DAY,1,@ToDate)AND DH.TrangThai = N'Đã giao'

) X

INNER JOIN SanPham SP
ON X.MaSanPham = SP.MaSanPham

GROUP BY SP.TenSanPham

ORDER BY TongSL DESC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@FromDate",
                    fromDate);

                cmd.Parameters.AddWithValue(
                    "@ToDate",
                    toDate);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                while (rd.Read())
                {
                    top10Labels.Add(
                        rd["TenSanPham"].ToString());

                    top10Values.Add(
                        Convert.ToInt32(
                            rd["TongSL"]));
                }

                rd.Close();
            }

            ShadowPanel_top10_sp_best.Invalidate();
        }
        private void ShadowPanel_top10_sp_best_Paint(
    object sender,
    PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            if (top10Values.Count == 0)
                return;
            barRects.Clear();
            Rectangle rect =
                ShadowPanel_top10_sp_best
                .ClientRectangle;

            int left = 60;
            int right = 20;
            int top = 40;
            int bottom = 130;

            Rectangle chartArea =
                new Rectangle(
                    left,
                    top,
                    rect.Width - left - right,
                    rect.Height - top - bottom);

            int maxValue =
                top10Values.Max();

            if (maxValue <= 0)
                maxValue = 1;

            // Grid ngang
            for (int i = 0; i <= 5; i++)
            {
                float y =
                    chartArea.Top +
                    i * chartArea.Height / 5f;

                using (Pen pen =
                    new Pen(
                        Color.FromArgb(
                            230,
                            240,
                            230)))
                {
                    pen.DashStyle =
                        DashStyle.Dash;

                    g.DrawLine(
                        pen,
                        chartArea.Left,
                        y,
                        chartArea.Right,
                        y);
                }
            }

            int count =
                top10Values.Count;

            float barWidth =
                chartArea.Width /
                (float)count * 0.65f;

            float gap =
                chartArea.Width /
                (float)count;

            for (int i = 0; i < count; i++)
            {
                float x =
                    chartArea.Left +
                    i * gap +
                    (gap - barWidth) / 2;

                float height =
                    (float)
                    top10Values[i]
                    / maxValue
                    * chartArea.Height;

                float y =
                    chartArea.Bottom -
                    height;

                RectangleF bar =
                    new RectangleF(
                        x,
                        y,
                        barWidth,
                        height);
                barRects.Add(bar);
                // Bóng
                g.FillRectangle(
                    new SolidBrush(
                        Color.FromArgb(
                            20,
                            Color.Black)),
                    x + 4,
                    y + 4,
                    barWidth,
                    height);

                // Gradient xanh đậm -> nhạt
                using (LinearGradientBrush br =
                    new LinearGradientBrush(
                        bar,
                        Color.FromArgb(46, 125, 50),
                        Color.FromArgb(165, 214, 167),
                        LinearGradientMode.Vertical))
                {
                    GraphicsPath path =
                        RoundedRect(
                            bar,
                            8);

                    g.FillPath(br, path);
                }

                // Số lượng
                string value =
                    top10Values[i].ToString();

                SizeF sz =
                    g.MeasureString(
                        value,
                        Font);

                g.DrawString(
                    value,
                    new Font(
                        "Segoe UI",
                        8,
                        FontStyle.Bold),
                    Brushes.DarkGreen,
                    x + barWidth / 2 -
                    sz.Width / 2,
                    y - 22);

                // Tên SP
                string name =
                    top10Labels[i];

                if (name.Length > 12)
                    name =
                        name.Substring(0, 12)
                        + "...";

                SizeF lblSize =
                    g.MeasureString(
                        name,
                        Font);

                g.TranslateTransform(
     x + barWidth / 2,
     chartArea.Bottom + 15);

                g.RotateTransform(45);

                g.DrawString(
                    name,
                    new Font("Segoe UI", 8),
                    Brushes.Black,
                    0,
                    0);

                g.ResetTransform();
            }


        }
        private GraphicsPath RoundedRect(
    RectangleF bounds,
    int radius)
        {
            GraphicsPath path =
                new GraphicsPath();

            float d = radius * 2;

            path.AddArc(
                bounds.X,
                bounds.Y,
                d,
                d,
                180,
                90);

            path.AddArc(
                bounds.Right - d,
                bounds.Y,
                d,
                d,
                270,
                90);

            path.AddLine(
                bounds.Right,
                bounds.Bottom,
                bounds.X,
                bounds.Bottom);

            path.CloseFigure();

            return path;
        }

        private List<string> loaiLabels =
    new List<string>();

        private List<decimal> loaiValues =
            new List<decimal>();

        private void LoadRevenueByCategory(
    DateTime fromDate,
    DateTime toDate)
        {
            loaiLabels.Clear();
            loaiValues.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT
    PL.TenPhanLoai,
    SUM(X.ThanhTien) DoanhThu

FROM
(
    SELECT
        CT.MaSanPham,
        CT.ThanhTien
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon = HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND HD.NgayLap>=@FromDate
    AND HD.NgayLap<DATEADD(DAY,1,@ToDate)

    UNION ALL

    SELECT
        CT.MaSanPham,
        CT.ThanhTien
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang = DH.MaDonHang
    WHERE DH.NgayDat>=@FromDate
    AND DH.NgayDat<DATEADD(DAY,1,@ToDate)
AND DH.TrangThai = N'Đã giao'
) X

INNER JOIN SanPham SP
ON X.MaSanPham = SP.MaSanPham

INNER JOIN PhanLoaiSanPham PL
ON SP.MaPhanLoai = PL.MaPhanLoai

GROUP BY PL.TenPhanLoai

ORDER BY DoanhThu DESC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@FromDate",
                    fromDate);

                cmd.Parameters.AddWithValue(
                    "@ToDate",
                    toDate);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                while (rd.Read())
                {
                    loaiLabels.Add(
                        rd["TenPhanLoai"].ToString());

                    loaiValues.Add(
                        Convert.ToDecimal(
                            rd["DoanhThu"]));
                }

                rd.Close();
            }

            ShadowPanel_ti_trong_dt_LOAISP.Invalidate();
        }

        private void ShadowPanel_ti_trong_dt_LOAISP_Paint(
    object sender,
    PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            if (loaiValues.Count == 0)
                return;

            decimal total =
                loaiValues.Sum();

            Rectangle donutRect =
                new Rectangle(
                    20,
                    40,
                    220,
                    220);

            Color[] colors =
            {
        Color.FromArgb(46,125,50),
        Color.FromArgb(76,175,80),
        Color.FromArgb(129,199,132),
        Color.FromArgb(165,214,167),
        Color.FromArgb(200,230,201),
        Color.FromArgb(220,240,220)
    };

            float startAngle = -90;
            loaiSlices.Clear();
            for (int i = 0;
                 i < loaiValues.Count;
                 i++)
            {
                float sweep =
    (float)(loaiValues[i] / total * 360);

                loaiSlices.Add(
                    new PieSliceInfo()
                    {
                        Label = loaiLabels[i],
                        Value = loaiValues[i],
                        StartAngle = startAngle,
                        SweepAngle = sweep
                    });

                using (SolidBrush br =
                    new SolidBrush(
                        colors[i % colors.Length]))
                {
                    g.FillPie(
                        br,
                        donutRect,
                        startAngle,
                        sweep);
                }

                startAngle += sweep;
            }

            // Lỗ giữa
            Rectangle centerHole =
                new Rectangle(
                    donutRect.X + 45,
                    donutRect.Y + 45,
                    donutRect.Width - 90,
                    donutRect.Height - 90);

            g.FillEllipse(
                new SolidBrush(
                    Color.White),
                centerHole);

            // Tổng doanh thu giữa chart

            string txt =
                (total / 1000000m)
                .ToString("N1")
                + "M";

            SizeF sz =
                g.MeasureString(
                    txt,
                    new Font(
                        "Segoe UI",
                        14,
                        FontStyle.Bold));

            g.DrawString(
                txt,
                new Font(
                    "Segoe UI",
                    14,
                    FontStyle.Bold),
                Brushes.DarkGreen,
                donutRect.X +
                donutRect.Width / 2 -
                sz.Width / 2,
                donutRect.Y +
                donutRect.Height / 2 -
                sz.Height / 2);

            // Legend

            int x = 280;
            int y = 50;

            for (int i = 0;
                 i < loaiLabels.Count;
                 i++)
            {
                decimal percent =
                    loaiValues[i]
                    * 100
                    / total;

                g.FillRectangle(
                    new SolidBrush(
                        colors[i % colors.Length]),
                    x,
                    y,
                    18,
                    18);

                g.DrawString(
                    loaiLabels[i],
                    new Font(
                        "Segoe UI",
                        9,
                        FontStyle.Bold),
                    Brushes.Black,
                    x + 28,
                    y);

                g.DrawString(
                    percent.ToString("0.0")
                    + "%",
                    new Font(
                        "Segoe UI",
                        9),
                    Brushes.DarkGreen,
                    x + 150,
                    y);

                y += 35;
            }


        }
        private List<string> spLabels =
    new List<string>();

        private List<decimal> spValues =
            new List<decimal>();

        private void LoadRevenueByProduct(
    DateTime fromDate,
    DateTime toDate)
        {
            spLabels.Clear();
            spValues.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT TOP 6
    SP.TenSanPham,
    SUM(X.ThanhTien) DoanhThu

FROM
(
    SELECT
        CT.MaSanPham,
        CT.ThanhTien
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon = HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND HD.NgayLap>=@FromDate
    AND HD.NgayLap<DATEADD(DAY,1,@ToDate)

    UNION ALL

    SELECT
        CT.MaSanPham,
        CT.ThanhTien
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang = DH.MaDonHang
    WHERE DH.NgayDat>=@FromDate
    AND DH.NgayDat<DATEADD(DAY,1,@ToDate)
AND DH.TrangThai = N'Đã giao'
) X

INNER JOIN SanPham SP
ON X.MaSanPham = SP.MaSanPham

GROUP BY SP.TenSanPham

ORDER BY DoanhThu DESC";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@FromDate",
                    fromDate);

                cmd.Parameters.AddWithValue(
                    "@ToDate",
                    toDate);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                while (rd.Read())
                {
                    spLabels.Add(
                        rd["TenSanPham"].ToString());

                    spValues.Add(
                        Convert.ToDecimal(
                            rd["DoanhThu"]));
                }

                rd.Close();
            }

            ShadowPanel_ti_trong_dt_SP.Invalidate();
        }
        private void ShadowPanel_ti_trong_dt_SP_Paint(
    object sender,
    PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            if (spValues.Count == 0)
                return;

            decimal total =
                spValues.Sum();

            Rectangle donutRect =
                new Rectangle(
                    20,
                    30,
                    220,
                    220);

            Color[] colors =
            {
        Color.FromArgb(46,125,50),
        Color.FromArgb(76,175,80),
        Color.FromArgb(102,187,106),
        Color.FromArgb(129,199,132),
        Color.FromArgb(165,214,167),
        Color.FromArgb(200,230,201)
    };

            float startAngle = -90;
            spSlices.Clear();
            for (int i = 0;
                 i < spValues.Count;
                 i++)
            {
                float sweep =
                    (float)
                    (spValues[i]
                    / total
                    * 360);
                spSlices.Add(
    new PieSliceInfo()
    {
        Label = spLabels[i],
        Value = spValues[i],
        StartAngle = startAngle,
        SweepAngle = sweep
    });

                using (SolidBrush br =
                    new SolidBrush(
                        colors[i % colors.Length]))
                {
                    g.FillPie(
                        br,
                        donutRect,
                        startAngle,
                        sweep);
                }

                startAngle += sweep;
            }

            Rectangle centerHole =
                new Rectangle(
                    donutRect.X + 50,
                    donutRect.Y + 50,
                    donutRect.Width - 100,
                    donutRect.Height - 100);

            g.FillEllipse(
                Brushes.White,
                centerHole);

            string txt =
                (total / 1000000m)
                .ToString("N1") + "M";

            SizeF sz =
                g.MeasureString(
                    txt,
                    new Font(
                        "Segoe UI",
                        13,
                        FontStyle.Bold));

            g.DrawString(
                txt,
                new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Bold),
                Brushes.DarkGreen,
                donutRect.X +
                donutRect.Width / 2 -
                sz.Width / 2,
                donutRect.Y +
                donutRect.Height / 2 -
                sz.Height / 2);

            int x = 280;
            int y = 35;

            for (int i = 0;
                 i < spLabels.Count;
                 i++)
            {
                decimal percent =
                    spValues[i]
                    * 100
                    / total;

                g.FillRectangle(
                    new SolidBrush(
                        colors[i % colors.Length]),
                    x,
                    y,
                    18,
                    18);

                string tenSP =
                    spLabels[i];

                if (tenSP.Length > 18)
                    tenSP =
                        tenSP.Substring(0, 18)
                        + "...";

                g.DrawString(
                    tenSP,
                    new Font(
                        "Segoe UI",
                        9,
                        FontStyle.Bold),
                    Brushes.Black,
                    x + 28,
                    y);

                g.DrawString(
                    percent.ToString("0.0") + "%",
                    new Font(
                        "Segoe UI",
                        9),
                    Brushes.DarkGreen,
                    x + 170,
                    y);

                y += 32;
            }
        }

        private void LoadChiTietNgay(
    DateTime fromDate,
    DateTime toDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"

SELECT
    Ngay,

    SUM(TongSP) TongSP,

    SUM(DoanhThu) DoanhThu,

    SUM(DonHang) DonHang

FROM
(
    SELECT
        CAST(HD.NgayLap AS DATE) Ngay,

        (
            SELECT ISNULL(SUM(SoLuong),0)
            FROM ChiTietHoaDon
            WHERE MaHoaDon=HD.MaHoaDon
        ) TongSP,

        HD.TongTien DoanhThu,

        1 DonHang

    FROM HoaDon HD
    WHERE HD.TrangThai=N'Đã thanh toán'

    UNION ALL

    SELECT
        CAST(DH.NgayDat AS DATE),

        (
            SELECT ISNULL(SUM(SoLuong),0)
            FROM ChiTietDonHangOnline
            WHERE MaDonHang=DH.MaDonHang
        ),

        DH.TongThanhToan,

        1

    FROM DonHangOnline DH
WHERE DH.TrangThai = N'Đã giao'
) X

WHERE Ngay>=@FromDate
AND Ngay<DATEADD(DAY,1,@ToDate)

GROUP BY Ngay

ORDER BY Ngay DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@FromDate", fromDate);

                da.SelectCommand.Parameters.AddWithValue(
                    "@ToDate", toDate);

                da.Fill(dt);
            }

            dt.Columns.Add("AOV", typeof(decimal));

            foreach (DataRow row in dt.Rows)
            {
                decimal doanhThu =
                    Convert.ToDecimal(row["DoanhThu"]);

                int donHang =
                    Convert.ToInt32(row["DonHang"]);

                row["AOV"] =
                    donHang > 0
                    ? doanhThu / donHang
                    : 0;
            }

            dgv_chitiet.DataSource = dt;
            dgv_chitiet.Columns["Ngay"].HeaderText = "Ngày";
            dgv_chitiet.Columns["TongSP"].HeaderText = "SP đã bán";
            dgv_chitiet.Columns["DoanhThu"].HeaderText = "Doanh thu";
            dgv_chitiet.Columns["DonHang"].HeaderText = "Đơn hàng";
            dgv_chitiet.Columns["AOV"].HeaderText = "AOV";

            dgv_chitiet.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            dgv_chitiet.Columns["AOV"].DefaultCellStyle.Format = "N0";
        }












        private void Form_baocao_Load(object sender, EventArgs e)
        {
            cheDoLoc = "NGAY";

            LoadThongKe();
            DateTime fromDate = DateTime.Now.AddMonths(-1);
            DateTime toDate = DateTime.Now;

            LoadDashboardCards(fromDate, toDate);
            lbl_doanhthu_tb_title.Text =
      "Doanh thu TB mỗi ngày";
            ShadowPanel_dt_theo_tg.Paint += ShadowPanel_dt_theo_tg_Paint;
            DateTime from =
    DateTime.Now.AddDays(-29);
            ShadowPanel_dt_online_offline.Paint +=
    ShadowPanel_dt_online_offline_Paint;
            DateTime to =
                DateTime.Now;
            ShadowPanel_top10_sp_best.Paint +=
    ShadowPanel_top10_sp_best_Paint;
            ShadowPanel_ti_trong_dt_LOAISP.Paint +=
                ShadowPanel_ti_trong_dt_LOAISP_Paint;
            ShadowPanel_ti_trong_dt_SP.Paint +=
    ShadowPanel_ti_trong_dt_SP_Paint;

            LoadRevenueByProduct(from, to);
            LoadRevenueByCategory(from, to);
            LoadTop10BestProducts(
                from,
                to);
            LoadDashboardCards(from, to);
            LoadOnlineOfflineRevenue(from, to);
            chartTitle =
                "Doanh thu 30 ngày gần nhất";

            LoadRevenueChart(
                from,
                to,
                false);
            LoadChiTietNgay(from, to);

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void btn_ngay_Click(object sender, EventArgs e)
        {
            cheDoLoc = "NGAY";

            LoadThongKe();
            DateTime from = DateTime.Now.AddDays(-29);
            DateTime to = DateTime.Now;

            LoadDashboardCards(from, to);
            LoadOnlineOfflineRevenue(from, to);
            chartTitle = "Doanh thu 30 ngày gần nhất";

            LoadRevenueChart(from, to, false);

            lbl_doanhthu_tb_title.Text =
                "Doanh thu TB / ngày";
            LoadTop10BestProducts(from, to);
            LoadRevenueByCategory(from, to);
            LoadRevenueByProduct(from, to);
            LoadChiTietNgay(from, to);
        }

        private void btn_thang_Click(object sender, EventArgs e)
        {
            cheDoLoc = "THANG";

            LoadThongKe();
            DateTime now = DateTime.Now;

            DateTime from =
                new DateTime(
                    now.Year,
                    now.Month,
                    1).AddMonths(-11);

            DateTime to =
                new DateTime(
                    now.Year,
                    now.Month,
                    DateTime.DaysInMonth(now.Year, now.Month));

            LoadDashboardCards(from, to);
            LoadOnlineOfflineRevenue(from, to);
            chartTitle =
                "Doanh thu 12 tháng gần nhất";

            LoadRevenueChart(
                from,
                to,
                true);

            lbl_doanhthu_tb_title.Text =
                "Doanh thu TB / tháng";
            LoadTop10BestProducts(from, to);
            LoadRevenueByCategory(from, to);
            LoadRevenueByProduct(from, to);
            LoadChiTietNgay(from, to);
        }

        private void btn_nam_Click(object sender, EventArgs e)
        {
            cheDoLoc = "NAM";

            LoadThongKe();


            DateTime from =
        GetFirstDataDate();

            DateTime to =
                DateTime.Now;

            LoadDashboardCards(from, to);
            LoadOnlineOfflineRevenue(from, to);
            chartTitle =
                "Doanh thu theo năm";

            LoadRevenueChartByYear(
                from,
                to);

            lbl_doanhthu_tb_title.Text =
                "Doanh thu TB / năm";
            LoadTop10BestProducts(from, to);
            LoadRevenueByCategory(from, to);
            LoadRevenueByProduct(from, to);
            LoadChiTietNgay(from, to);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
        private void ShowDetailDay(DateTime ngay)
        {
            StringBuilder sb =
                new StringBuilder();

            sb.AppendLine(
                "CHI TIẾT NGÀY "
                + ngay.ToString("dd/MM/yyyy"));

            sb.AppendLine();
            sb.AppendLine(
                "===== THEO LOẠI SẢN PHẨM =====");
            string sqlLoai = @"

SELECT
    PL.TenPhanLoai,
    SUM(X.SoLuong) TongSL

FROM
(
    SELECT CT.MaSanPham,CT.SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
    WHERE CAST(HD.NgayLap AS DATE)=@Ngay

    UNION ALL

    SELECT CT.MaSanPham,CT.SoLuong
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang=DH.MaDonHang
    WHERE CAST(DH.NgayDat AS DATE)=@Ngay
AND DH.TrangThai = N'Đã giao'
) X

INNER JOIN SanPham SP
ON X.MaSanPham=SP.MaSanPham

INNER JOIN PhanLoaiSanPham PL
ON SP.MaPhanLoai=PL.MaPhanLoai

GROUP BY PL.TenPhanLoai

ORDER BY TongSL DESC";

            using (SqlConnection conn =
       new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmdLoai =
                    new SqlCommand(sqlLoai, conn);

                cmdLoai.Parameters.AddWithValue(
                    "@Ngay",
                    ngay.Date);

                SqlDataReader rd =
                    cmdLoai.ExecuteReader();

                while (rd.Read())
                {
                    sb.AppendLine(
                        rd["TenPhanLoai"].ToString()
                        + ": "
                        + rd["TongSL"].ToString());
                }

                rd.Close();

                sb.AppendLine();
                sb.AppendLine("===== THEO SẢN PHẨM =====");

                string sqlSP = @"

SELECT
    SP.TenSanPham,
    SUM(X.SoLuong) TongSL

FROM
(
    SELECT CT.MaSanPham,CT.SoLuong
    FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD
        ON CT.MaHoaDon=HD.MaHoaDon
    WHERE CAST(HD.NgayLap AS DATE)=@Ngay

    UNION ALL

    SELECT CT.MaSanPham,CT.SoLuong
    FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH
        ON CT.MaDonHang=DH.MaDonHang
    WHERE CAST(DH.NgayDat AS DATE)=@Ngay
) X

INNER JOIN SanPham SP
ON X.MaSanPham=SP.MaSanPham

GROUP BY SP.TenSanPham

ORDER BY TongSL DESC";
                SqlCommand cmdSP =
    new SqlCommand(sqlSP, conn);

                cmdSP.Parameters.AddWithValue(
                    "@Ngay",
                    ngay.Date);

                SqlDataReader rdSP =
                    cmdSP.ExecuteReader();

                while (rdSP.Read())
                {
                    sb.AppendLine(
                        rdSP["TenSanPham"].ToString()
                        + ": "
                        + rdSP["TongSL"].ToString());
                }

                rdSP.Close();
                DataGridViewRow row =
        dgv_chitiet.CurrentRow;

                sb.AppendLine();
                sb.AppendLine("------------------");
                sb.AppendLine();

                sb.AppendLine(
                    "Tổng SP đã bán: "
                    + row.Cells["TongSP"].Value);

                sb.AppendLine(
                    "Tổng doanh thu: "
                    + Convert.ToDecimal(
                        row.Cells["DoanhThu"].Value)
                        .ToString("N0")
                    + " đ");

                sb.AppendLine(
                    "Tổng đơn hàng: "
                    + row.Cells["DonHang"].Value);

                sb.AppendLine(
                    "AOV: "
                    + Convert.ToDecimal(
                        row.Cells["AOV"].Value)
                        .ToString("N0")
                    + " đ");

                MessageBox.Show(
                    sb.ToString(),
                    "Chi tiết doanh thu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }


        private void dgv_chitiet_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DateTime ngay =
                Convert.ToDateTime(
                    dgv_chitiet.Rows[e.RowIndex]
                    .Cells["Ngay"].Value);

            ShowDetailDay(ngay);
        }

        private void ShadowPanel_dt_theo_tg_MouseMove(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < revenuePoints.Count; i++)
            {
                RectangleF hit =
                    new RectangleF(
                        revenuePoints[i].X - 8,
                        revenuePoints[i].Y - 8,
                        16,
                        16);

                if (hit.Contains(e.Location))
                {
                    chartToolTip.SetToolTip(
                        ShadowPanel_dt_theo_tg,
                        chartLabels[i]
                        + "\nDoanh thu: "
                        + chartValues[i].ToString("N0")
                        + " đ");

                    return;
                }
            }

            chartToolTip.Hide(ShadowPanel_dt_theo_tg);
        }

        private void ShadowPanel_top10_sp_best_MouseMove(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < barRects.Count; i++)
            {
                if (barRects[i].Contains(e.Location))
                {
                    chartToolTip.SetToolTip(
                        ShadowPanel_top10_sp_best,
                        top10Labels[i]
                        + "\nĐã bán: "
                        + top10Values[i]
                        + " sản phẩm");

                    return;
                }
            }

            chartToolTip.Hide(
                ShadowPanel_top10_sp_best);
        }

        private void ShadowPanel_dt_online_offline_MouseMove(object sender, MouseEventArgs e)
        {
            Point center = new Point(
       pieRectOnlineOffline.X +
       pieRectOnlineOffline.Width / 2,
       pieRectOnlineOffline.Y +
       pieRectOnlineOffline.Height / 2);

            double dx = e.X - center.X;
            double dy = e.Y - center.Y;

            double distance =
                Math.Sqrt(dx * dx + dy * dy);

            if (distance >
                pieRectOnlineOffline.Width / 2)
                return;

            chartToolTip.SetToolTip(
                ShadowPanel_dt_online_offline,
                "Tại cửa hàng: "
                + doanhThuOffline.ToString("N0")
                + " đ\nOnline: "
                + doanhThuOnline.ToString("N0")
                + " đ");
        }

        private void ShadowPanel_ti_trong_dt_SP_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void ShadowPanel_ti_trong_dt_LOAISP_MouseMove(object sender, MouseEventArgs e)
        {
            Point center = new Point(130, 150);

            double dx = e.X - center.X;
            double dy = e.Y - center.Y;

            double distance =
                Math.Sqrt(dx * dx + dy * dy);

            if (distance < 65 || distance > 110)
                return;

            double angle =
                Math.Atan2(dy, dx) * 180 / Math.PI;

            angle += 90;

            if (angle < 0)
                angle += 360;

            decimal total = loaiValues.Sum();

            foreach (PieSliceInfo slice in loaiSlices)
            {
                if (angle >= slice.StartAngle + 90 &&
                    angle <= slice.StartAngle +
                    slice.SweepAngle + 90)
                {
                    decimal percent =
                        slice.Value * 100 / total;

                    chartToolTip.SetToolTip(
                        ShadowPanel_ti_trong_dt_LOAISP,
                        slice.Label
                        + "\nDoanh thu: "
                        + slice.Value.ToString("N0")
                        + " đ"
                        + "\nTỷ trọng: "
                        + percent.ToString("0.0")
                        + "%");

                    return;
                }
            }
        }

        private void ShadowPanel_ti_trong_dt_SP_MouseMove(object sender, MouseEventArgs e)
        {
            Point center = new Point(130, 140);

            double dx = e.X - center.X;
            double dy = e.Y - center.Y;

            double distance =
                Math.Sqrt(dx * dx + dy * dy);

            if (distance < 60 || distance > 110)
                return;

            double angle =
                Math.Atan2(dy, dx) * 180 / Math.PI;

            angle += 90;

            if (angle < 0)
                angle += 360;

            decimal total = spValues.Sum();

            foreach (PieSliceInfo slice in spSlices)
            {
                if (angle >= slice.StartAngle + 90 &&
                    angle <= slice.StartAngle +
                    slice.SweepAngle + 90)
                {
                    decimal percent =
                        slice.Value * 100 / total;

                    chartToolTip.SetToolTip(
                        ShadowPanel_ti_trong_dt_SP,
                        slice.Label
                        + "\nDoanh thu: "
                        + slice.Value.ToString("N0")
                        + " đ"
                        + "\nTỷ trọng: "
                        + percent.ToString("0.0")
                        + "%");

                    return;
                }

            }
        }

        private string TaoDieuKienThoiGian()
        {
            if (cheDoLoc == "NGAY")
            {
                return @"CAST(dh.NgayDatHang AS DATE) = CAST(GETDATE() AS DATE)";
            }

            if (cheDoLoc == "THANG")
            {
                return @"MONTH(dh.NgayDatHang)=MONTH(GETDATE())
                 AND YEAR(dh.NgayDatHang)=YEAR(GETDATE())";
            }

            if (cheDoLoc == "NAM")
            {
                return @"YEAR(dh.NgayDatHang)=YEAR(GETDATE())";
            }

            return string.Format(
                @"CAST(dh.NgayDatHang AS DATE)
          BETWEEN '{0:yyyy-MM-dd}'
          AND '{1:yyyy-MM-dd}'",
                tuNgay,
                denNgay);
        }
        private void LoadThongKe(DateTime? from = null, DateTime? to = null)
        {
            LoadTongDoanhThu(from, to);
            LoadLoiNhuan(from, to);
            LoadTongDonHang();
            LoadDoanhThuTB1Ngay();
            LoadAOV();
            LoadTongSPDangKinhDoanh();
            LoadTongSPDaBan();
            LoadSPBanChayNhat();
            LoadLoaiSPBanChayNhat();
            LoadSPBanChamNhat();
            LoadLoaiSPBanChamNhat();
        }
        private void LoadTongDoanhThu(DateTime? from = null, DateTime? to = null)
        {
            string dieuKienHD, dieuKienDH;

            if (cheDoLoc == "NGAY")
            {
                dieuKienHD = "AND CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
                dieuKienDH = "AND CAST(NgayDat AS DATE) = CAST(GETDATE() AS DATE)";
            }
            else if (cheDoLoc == "THANG")
            {
                dieuKienHD = "AND MONTH(NgayLap)=MONTH(GETDATE()) AND YEAR(NgayLap)=YEAR(GETDATE())";
                dieuKienDH = "AND MONTH(NgayDat)=MONTH(GETDATE()) AND YEAR(NgayDat)=YEAR(GETDATE())";
            }
            else if (cheDoLoc == "NAM")
            {
                dieuKienHD = "AND YEAR(NgayLap)=YEAR(GETDATE())";
                dieuKienDH = "AND YEAR(NgayDat)=YEAR(GETDATE())";
            }
            else if (cheDoLoc == "TUYCHON" && from.HasValue && to.HasValue)
            {
                dieuKienHD = $"AND CAST(NgayLap AS DATE) BETWEEN '{from.Value:yyyy-MM-dd}' AND '{to.Value:yyyy-MM-dd}'";
                dieuKienDH = $"AND CAST(NgayDat AS DATE) BETWEEN '{from.Value:yyyy-MM-dd}' AND '{to.Value:yyyy-MM-dd}'";
            }
            else
            {
                dieuKienHD = "AND CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
                dieuKienDH = "AND CAST(NgayDat AS DATE) = CAST(GETDATE() AS DATE)";
            }

            string sql = $@"
SELECT
ISNULL((
    SELECT SUM(TongTien) FROM HoaDon
    WHERE TrangThai=N'Đã thanh toán'
    {dieuKienHD}
),0)
+
ISNULL((
    SELECT SUM(TongThanhToan) FROM DonHangOnline
    WHERE TrangThai=N'Đã giao'
    {dieuKienDH}
),0)";

            lbl_tongdoanhthu.Text = LayGiaTriDecimal(sql).ToString("N0") + " đ";
        }

        private void LoadLoiNhuan(DateTime? from = null, DateTime? to = null)
        {
            string dieuKienHD, dieuKienDH;

            if (cheDoLoc == "NGAY")
            {
                dieuKienHD = "AND CAST(HD.NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
                dieuKienDH = "AND CAST(DH.NgayDat AS DATE) = CAST(GETDATE() AS DATE)";
            }
            else if (cheDoLoc == "THANG")
            {
                dieuKienHD = "AND MONTH(HD.NgayLap)=MONTH(GETDATE()) AND YEAR(HD.NgayLap)=YEAR(GETDATE())";
                dieuKienDH = "AND MONTH(DH.NgayDat)=MONTH(GETDATE()) AND YEAR(DH.NgayDat)=YEAR(GETDATE())";
            }
            else if (cheDoLoc == "NAM")
            {
                dieuKienHD = "AND YEAR(HD.NgayLap)=YEAR(GETDATE())";
                dieuKienDH = "AND YEAR(DH.NgayDat)=YEAR(GETDATE())";
            }
            else if (cheDoLoc == "TUYCHON" && from.HasValue && to.HasValue)
            {
                dieuKienHD = $"AND CAST(HD.NgayLap AS DATE) BETWEEN '{from.Value:yyyy-MM-dd}' AND '{to.Value:yyyy-MM-dd}'";
                dieuKienDH = $"AND CAST(DH.NgayDat AS DATE) BETWEEN '{from.Value:yyyy-MM-dd}' AND '{to.Value:yyyy-MM-dd}'";
            }
            else
            {
                dieuKienHD = "AND CAST(HD.NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
                dieuKienDH = "AND CAST(DH.NgayDat AS DATE) = CAST(GETDATE() AS DATE)";
            }

            string sql = $@"
SELECT
ISNULL((
    SELECT SUM((CT.DonGia - SP.GiaVon)*CT.SoLuong)
    FROM ChiTietHoaDon CT
    INNER JOIN SanPham SP ON CT.MaSanPham=SP.MaSanPham
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    {dieuKienHD}
),0)
+
ISNULL((
    SELECT SUM((CT.DonGia - SP.GiaVon)*CT.SoLuong)
    FROM ChiTietDonHangOnline CT
    INNER JOIN SanPham SP ON CT.MaSanPham=SP.MaSanPham
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    {dieuKienDH}
),0)";

            lbl_loinhuan.Text = LayGiaTriDecimal(sql).ToString("N0") + " đ";
        }

        private void LoadTongDonHang()
        {
            string sql = @"
SELECT
(SELECT COUNT(*) FROM HoaDon
 WHERE TrangThai=N'Đã thanh toán'
 AND CAST(NgayLap AS DATE) >= CAST(GETDATE() AS DATE))
+
(SELECT COUNT(*) FROM DonHangOnline
 WHERE TrangThai=N'Đã giao'
 AND CAST(NgayDat AS DATE) >= CAST(GETDATE() AS DATE))";
            lbl_tongdonhang.Text = LayGiaTriInt(sql).ToString();
        }
        private void LoadDoanhThuTB1Ngay()
        {
            string sql = @"
SELECT ISNULL(
    (
        SELECT SUM(TongTien) FROM HoaDon WHERE TrangThai=N'Đã thanh toán'
        AND CAST(NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    ) + (
        SELECT SUM(TongThanhToan) FROM DonHangOnline WHERE TrangThai=N'Đã giao'
        AND CAST(NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
    )
,0)";
            lbl_doanhthu_tb_1ngay.Text = LayGiaTriDecimal(sql).ToString("N0") + " đ";
        }

        private void LoadAOV()
        {
            // Tổng doanh thu / tổng đơn hàng
            decimal tongDT = LayGiaTriDecimal(@"
SELECT
ISNULL((SELECT SUM(TongTien) FROM HoaDon
        WHERE TrangThai=N'Đã thanh toán'
        AND CAST(NgayLap AS DATE) >= CAST(GETDATE() AS DATE)),0)
+
ISNULL((SELECT SUM(TongThanhToan) FROM DonHangOnline
        WHERE TrangThai=N'Đã giao'
        AND CAST(NgayDat AS DATE) >= CAST(GETDATE() AS DATE)),0)");

            int tongDon = LayGiaTriInt(@"
SELECT
(SELECT COUNT(*) FROM HoaDon
 WHERE TrangThai=N'Đã thanh toán'
 AND CAST(NgayLap AS DATE) >= CAST(GETDATE() AS DATE))
+
(SELECT COUNT(*) FROM DonHangOnline
 WHERE TrangThai=N'Đã giao'
 AND CAST(NgayDat AS DATE) >= CAST(GETDATE() AS DATE))");

            decimal aov = tongDon > 0 ? tongDT / tongDon : 0;
            lbl_aov.Text = aov.ToString("N0") + " đ";
        }

        private void LoadTongSPDangKinhDoanh()
        {
            string sql = "SELECT COUNT(*) FROM SanPham WHERE TrangThai=N'Còn hàng'";
            lbl_tongsp_dangkinhdoanh.Text = LayGiaTriInt(sql).ToString();
        }

        private void LoadTongSPDaBan()
        {
            string sql = @"
SELECT ISNULL(SUM(SoLuong),0)
FROM (
    SELECT CT.SoLuong FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND CAST(HD.NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    UNION ALL
    SELECT CT.SoLuong FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    AND CAST(DH.NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
) X";
            lbl_tongsp_daban.Text = LayGiaTriInt(sql).ToString();
        }
        private void LoadSPBanChayNhat()
        {
            string sql = @"
SELECT TOP 1 SP.TenSanPham
FROM (
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND CAST(HD.NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    UNION ALL
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    AND CAST(DH.NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
) X
INNER JOIN SanPham SP ON X.MaSanPham=SP.MaSanPham
GROUP BY SP.TenSanPham
ORDER BY SUM(X.SoLuong) DESC";
            lbl_sp_ban_chay_nhat.Text = LayGiaTriString(sql);
        }

        private void LoadSPBanChamNhat()
        {
            string sql = @"
SELECT TOP 1 SP.TenSanPham
FROM (
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND CAST(HD.NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    UNION ALL
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    AND CAST(DH.NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
) X
INNER JOIN SanPham SP ON X.MaSanPham=SP.MaSanPham
GROUP BY SP.TenSanPham
ORDER BY SUM(X.SoLuong) ASC";
            lbl_sp_ban_cham_nhat.Text = LayGiaTriString(sql);
        }

        private void LoadLoaiSPBanChayNhat()
        {
            string sql = @"
SELECT TOP 1 PL.TenPhanLoai
FROM (
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND CAST(HD.NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    UNION ALL
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    AND CAST(DH.NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
) X
INNER JOIN SanPham SP ON X.MaSanPham=SP.MaSanPham
INNER JOIN PhanLoaiSanPham PL ON SP.MaPhanLoai=PL.MaPhanLoai
GROUP BY PL.TenPhanLoai
ORDER BY SUM(X.SoLuong) DESC";
            lbl_loai_sp_ban_chay_nhat.Text = LayGiaTriString(sql);
        }

        private void LoadLoaiSPBanChamNhat()
        {
            string sql = @"
SELECT TOP 1 PL.TenPhanLoai
FROM (
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietHoaDon CT
    INNER JOIN HoaDon HD ON CT.MaHoaDon=HD.MaHoaDon
    WHERE HD.TrangThai=N'Đã thanh toán'
    AND CAST(HD.NgayLap AS DATE) >= CAST(GETDATE() AS DATE)
    UNION ALL
    SELECT CT.MaSanPham, CT.SoLuong FROM ChiTietDonHangOnline CT
    INNER JOIN DonHangOnline DH ON CT.MaDonHang=DH.MaDonHang
    WHERE DH.TrangThai=N'Đã giao'
    AND CAST(DH.NgayDat AS DATE) >= CAST(GETDATE() AS DATE)
) X
INNER JOIN SanPham SP ON X.MaSanPham=SP.MaSanPham
INNER JOIN PhanLoaiSanPham PL ON SP.MaPhanLoai=PL.MaPhanLoai
GROUP BY PL.TenPhanLoai
ORDER BY SUM(X.SoLuong) ASC";
            lbl_loai_sp_ban_cham_nhat.Text = LayGiaTriString(sql);
        }

        private decimal LayGiaTriDecimal(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return 0;
                return Convert.ToDecimal(result);
            }
        }

        private int LayGiaTriInt(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return 0;
                return Convert.ToInt32(result);
            }
        }

        private string LayGiaTriString(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return "";
                return result.ToString();
            }
        }

        private void btn_loc_Click(object sender, EventArgs e)
        {
            DateTime ngayBD;
            DateTime ngayKT;

            string[] formats = { "dd/MM/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };

            if (!DateTime.TryParseExact(txt_ngaybatdau.Text.Trim(), formats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out ngayBD))
            {
                MessageBox.Show("Ngày bắt đầu không hợp lệ!\nNhập theo định dạng: dd/MM/yyyy");
                return;
            }

            if (!DateTime.TryParseExact(txt_ngayketthuc.Text.Trim(), formats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out ngayKT))
            {
                MessageBox.Show("Ngày kết thúc không hợp lệ!\nNhập theo định dạng: dd/MM/yyyy");
                return;
            }

            if (ngayBD > ngayKT)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!");
                return;
            }

            tuNgay = ngayBD;
            denNgay = ngayKT;
            cheDoLoc = "TUYCHON";

            // Truyền ngày vào LoadThongKe
            LoadThongKe(tuNgay, denNgay);

            LoadDashboardCards(tuNgay, denNgay);
            LoadOnlineOfflineRevenue(tuNgay, denNgay);
            LoadTop10BestProducts(tuNgay, denNgay);
            LoadRevenueByCategory(tuNgay, denNgay);
            LoadRevenueByProduct(tuNgay, denNgay);
            LoadChiTietNgay(tuNgay, denNgay);

            chartTitle = "Doanh thu từ "
                + tuNgay.ToString("dd/MM/yyyy")
                + " đến "
                + denNgay.ToString("dd/MM/yyyy");

            LoadRevenueChart(tuNgay, denNgay, false);

            lbl_doanhthu_tb_title.Text = "Doanh thu TB / ngày";
        }
    }


}

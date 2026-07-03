using System;
using System.Collections.Generic;
using System.Text;



namespace QL_NONGSAN
{
    public class GioHangItem
    {
        public int MaChiTiet { get; set; }

        public string MaSP { get; set; }

        public string TenSP { get; set; }

        public decimal DonGia { get; set; }

        public string HinhAnh { get; set; }

        public int SoSao { get; set; }

        public int SoLuong { get; set; }
        public bool DuocChon { get; set; } = true;
        public bool HetHang { get; set; }
    }
}

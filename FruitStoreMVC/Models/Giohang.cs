using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FruitStoreMVC.Models
{
    public class GioHang
    {
        DataClasses1DataContext data = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");

        public int iMaSP { get; set; }
        public string sTenSP { get; set; }
        public string sAnhBia { get; set; }
        public double dDonGia { get; set; }
        public double iSoLuong { get; set; }
        public string sDonVi { get; set; }

        // Thành tiền tự tính
        public double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // Constructor — khởi tạo giỏ hàng từ MaSP
        public GioHang(int MaSP)
        {
            iMaSP = MaSP;
            SANPHAM sp = data.SANPHAMs.Single(n => n.MaSP == MaSP);
            sTenSP = sp.TenSP;
            sAnhBia = sp.AnhBia;
            dDonGia = double.Parse(sp.GiaKM.HasValue && sp.GiaKM > 0
                        ? sp.GiaKM.ToString()
                        : sp.GiaBan.ToString());
            iSoLuong = 0.5; // mặc định 0.5 kg
            sDonVi = sp.DonVi;
        }
    }
}
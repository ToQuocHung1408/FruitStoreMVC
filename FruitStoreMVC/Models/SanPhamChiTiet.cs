using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FruitStoreMVC.Models
{
    public class SanPhamChiTiet
    {
        // Thông tin sản phẩm (từ bảng SANPHAM)
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public decimal? GiaKM { get; set; }
        public string DonVi { get; set; }
        public string MoTa { get; set; }
        public string AnhBia { get; set; }
        public int SoLuongTon { get; set; }
        public bool ConHang { get; set; }

        // Join từ DANHMUC
        public string TenDM { get; set; }

        // Join từ NHAUNG
        public string TenNhaUng { get; set; }
        public string DiaChiNhaUng { get; set; }

        // Đánh giá (từ bảng DANHGIA join KHACHHANG)
        public List<DanhGiaVM> DanhSachDanhGia { get; set; }
        public double DiemTrungBinh { get; set; }
        public int TongSoDanhGia { get; set; }

        // Sản phẩm liên quan (cùng danh mục)
        public List<SanPhamLienQuanVM> SanPhamLienQuan { get; set; }
    }

    public class DanhGiaVM
    {
        public string HoTenKH { get; set; }
        public byte SoSao { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayDG { get; set; }
    }

    public class SanPhamLienQuanVM
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public decimal? GiaKM { get; set; }
        public string AnhBia { get; set; }
        public string DonVi { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// Models/ChiTietDonHangVM.cs
namespace FruitStoreMVC.Models
{
    public class ChiTietDonHangVM
    {
        public CHITIETDATHANG ChiTiet { get; set; }
        public SANPHAM SanPham { get; set; }
    }
}
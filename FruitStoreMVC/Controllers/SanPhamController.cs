using FruitStoreMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FruitStoreMVC.Controllers
{
    public class SanPhamController : Controller
    {
        // GET: SanPham
        DataClasses1DataContext db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");
        public ActionResult Index()
        {
            // Redirect về trang chủ (Home/Index) vì chưa có SanPham/Index view
            return RedirectToAction("Index", "Home");
        }
        public ActionResult ChiTiet(int id)
        {
            using (var db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True"))
            {
                var sp = db.SANPHAMs.FirstOrDefault(x => x.MaSP == id);

                if (sp == null) return HttpNotFound();

                var danhGias = db.DANHGIAs
                                 .Where(d => d.MaSP == id)
                                 .Select(d => new DanhGiaVM
                                 {
                                     HoTenKH = d.KHACHHANG.HoTen,
                                     SoSao = d.SoSao ?? 0,
                                     NoiDung = d.NoiDung,
                                     NgayDG = d.NgayDG ?? DateTime.Now
                                 }).ToList();

                var lienQuan = db.SANPHAMs
                                 .Where(x => x.MaDM == sp.MaDM
                                          && x.MaSP != id
                                          && x.ConHang == true)
                                 .Take(4)
                                 .Select(x => new SanPhamLienQuanVM
                                 {
                                     MaSP = x.MaSP,
                                     TenSP = x.TenSP,
                                     GiaBan = x.GiaBan ?? 0,
                                     GiaKM = x.GiaKM,
                                     AnhBia = x.AnhBia,
                                     DonVi = x.DonVi
                                 }).ToList();

                var vm = new SanPhamChiTiet
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    GiaBan = sp.GiaBan ?? 0,
                    GiaKM = sp.GiaKM,
                    DonVi = sp.DonVi,
                    MoTa = sp.MoTa,
                    AnhBia = sp.AnhBia,
                    SoLuongTon = sp.SoLuongTon ?? 0,
                    ConHang = sp.ConHang ?? false,

                    // Truy cập trực tiếp navigation property — không cần Include
                    TenDM = sp.DANHMUC != null ? sp.DANHMUC.TenDM : "",
                    TenNhaUng = sp.NHAUNG != null ? sp.NHAUNG.TenNhaUng : "",
                    DiaChiNhaUng = sp.NHAUNG != null ? sp.NHAUNG.DiaChi : "",

                    DanhSachDanhGia = danhGias,
                    DiemTrungBinh = danhGias.Any()
                                 ? danhGias.Average(d => (double)d.SoSao)
                                 : 0,
                    TongSoDanhGia = danhGias.Count,
                    SanPhamLienQuan = lienQuan
                };

                return View(vm);
            }
        }
    }
}
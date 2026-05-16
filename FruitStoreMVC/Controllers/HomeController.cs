using FruitStoreMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FruitStoreMVC.Controllers
{
    public class HomeController : Controller
    {
        DataClasses1DataContext db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");
        public ActionResult Index()
        {
            ViewBag.Categories = db.DANHMUCs.OrderBy(d => d.ThuTu).ToList();

            var danhsachSP = db.SANPHAMs.OrderByDescending(s => s.NgayCapNhat).Take(4).ToList();
            return View(danhsachSP);
        }
        public ActionResult Danhmuc(int? id)
        {
            ViewBag.Categories = db.DANHMUCs.OrderBy(d => d.ThuTu).ToList();
            var dsDANHMUC = db.DANHMUCs.OrderBy(d => d.ThuTu).ToList();
            var dsSanPham = db.SANPHAMs.AsQueryable();
            if (id != null)
            {
                dsSanPham = dsSanPham.Where(s => s.MaDM == id);
            }
            return View(dsSanPham.ToList());
        }
        public ActionResult Details(int id)
        {
            var sanpham = db.SANPHAMs.SingleOrDefault(n => n.MaSP == id);
            if (sanpham == null)
            {
                return HttpNotFound();
            }
            return View(sanpham);
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult TatcaSP(int? page)
        {
            ViewBag.Categories = db.DANHMUCs.OrderBy(d => d.ThuTu).ToList();

            int pageSize = 8; // Số sản phẩm mỗi trang
            int pageNumber = page ?? 1; // Nếu không có page thì mặc định là trang 1

            var dsSanPham = db.SANPHAMs
                              .OrderBy(s => s.MaSP)
                              .Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize)
                              .ToList();

            int totalItems = db.SANPHAMs.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(dsSanPham);
        }
        public ActionResult SanPham(string search = "", int maDM = 0, int trang = 1)
        {
            int soSpMoiTrang = 12;

            var dsSP = db.SANPHAMs.Where(s => s.ConHang == true);

            // Lọc theo danh mục
            if (maDM > 0)
                dsSP = dsSP.Where(s => s.MaDM == maDM);

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
                dsSP = dsSP.Where(s => s.TenSP.Contains(search));

            // Tổng số trang
            int tongSP = dsSP.Count();
            int tongTrang = (int)Math.Ceiling((double)tongSP / soSpMoiTrang);

            // Phân trang
            var dsSPPhanTrang = dsSP
                .OrderBy(s => s.MaSP)
                .Skip((trang - 1) * soSpMoiTrang)
                .Take(soSpMoiTrang)
                .ToList();

            // Danh mục để lọc
            ViewBag.DanhMuc = db.DANHMUCs.OrderBy(d => d.ThuTu).ToList();
            ViewBag.Search = search;
            ViewBag.MaDM = maDM;
            ViewBag.Trang = trang;
            ViewBag.TongTrang = tongTrang;

            return View(dsSPPhanTrang);
        }
    }
}
using FruitStoreMVC.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public class AdminController : Controller
{
    private DataClasses1DataContext db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");

    public ActionResult Index()
    {
        // Thống kê
        ViewBag.TongSP = db.SANPHAMs.Count();
        ViewBag.TongDonHang = db.DONDATHANGs.Count();
        ViewBag.TongKH = db.KHACHHANGs.Count();
        ViewBag.DoanhThu = db.DONDATHANGs
                             .Where(d => d.TinhTrangGiao == true)
                             .Sum(d => (decimal?)d.TongTien) ?? 0;

        // 5 sản phẩm đầu
        ViewBag.SanPham = db.SANPHAMs.Take(5).ToList();

        // 4 đơn hàng mới nhất
        ViewBag.DonHang = db.DONDATHANGs
                            .OrderByDescending(d => d.NgayDat)
                            .Take(4)
                            .ToList();

        return View();
    }
    // GET: /Admin/Login
    [HttpGet]
    public ActionResult Login()
    {
        return View();
    }
    // POST: Xử lý đăng nhập
    [HttpPost]
    public ActionResult Login(string taikhoan, string matkhau)
    {
        if (string.IsNullOrEmpty(taikhoan))
            ViewData["Loi1"] = "Vui lòng nhập tài khoản!";
        if (string.IsNullOrEmpty(matkhau))
            ViewData["Loi2"] = "Vui lòng nhập mật khẩu!";
        if (ViewData["Loi1"] != null || ViewData["Loi2"] != null)
            return View();

        var admin = db.ADMINs.FirstOrDefault(a => a.TenTK == taikhoan && a.MatKhau == matkhau);
        if (admin == null)
        {
            ViewBag.ThongBao = "Tài khoản hoặc mật khẩu không đúng!";
            return View();
        }
        Session["AdminLogin"] = admin;
        return RedirectToAction("Index");
    }

}

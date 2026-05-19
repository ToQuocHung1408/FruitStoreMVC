using FruitStoreMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FruitStoreMVC.Controllers
{
    public class NguoidungController : Controller
    {
        DataClasses1DataContext db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");
        // GET: Nguoidung
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Dangky()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Dangky(FormCollection collection, KHACHHANG kh)
        {
            var hoten = collection["HoTen"];
            var tendn = collection["TaiKhoan"];
            var matkhau = collection["MatKhau"];
            var email = collection["Email"];
            var diachi = collection["DiaChiKH"];
            var dienthoai = collection["DienThoaiKH"];

            // Debug — xem Output window trong Visual Studio
            System.Diagnostics.Debug.WriteLine($"=== DANGKY === HoTen={hoten} | TaiKhoan={tendn} | Email={email}");

            if (string.IsNullOrEmpty(hoten))
                ViewData["Loi1"] = "Họ tên không được để trống";
            else if (string.IsNullOrEmpty(tendn))
                ViewData["Loi2"] = "Tên đăng nhập không được để trống";
            else if (string.IsNullOrEmpty(matkhau))
                ViewData["Loi3"] = "Mật khẩu không được để trống";
            else if (string.IsNullOrEmpty(email))
                ViewData["Loi5"] = "Email không được để trống";
            else if (string.IsNullOrEmpty(diachi))
                ViewData["Loi6"] = "Địa chỉ không được để trống";
            else if (string.IsNullOrEmpty(dienthoai))
                ViewData["Loi7"] = "Điện thoại không được để trống";
            else
            {
                // Kiểm tra trùng tài khoản
                if (db.KHACHHANGs.Any(k => k.TaiKhoan == tendn))
                {
                    ViewData["Loi2"] = "Tên đăng nhập đã tồn tại";
                    return View();
                }
                // Kiểm tra trùng email
                if (db.KHACHHANGs.Any(k => k.Email == email))
                {
                    ViewData["Loi5"] = "Email đã được sử dụng";
                    return View();
                }

                try
                {
                    var khMoi = new KHACHHANG();
                    khMoi.HoTen = hoten;
                    khMoi.TaiKhoan = tendn;
                    khMoi.MatKhau = matkhau;
                    khMoi.Email = email;
                    khMoi.DiaChiKH = diachi;
                    khMoi.DienThoaiKH = dienthoai;

                    db.KHACHHANGs.InsertOnSubmit(khMoi);
                    db.SubmitChanges();

                    System.Diagnostics.Debug.WriteLine("=== DANGKY THANH CONG ===");
                    return RedirectToAction("Dangnhap", "Nguoidung");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("=== LOI SQL: " + ex.Message);
                    ViewData["LoiDB"] = "Lỗi khi lưu: " + ex.Message;
                }
            }

            return View();
        }
        [HttpGet]
        public ActionResult Dangnhap()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Dangnhap(FormCollection collection)
        {
            var tendn = collection["TaiKhoan"];
            var matkhau = collection["MatKhau"];

            // THÊM DEBUG
            System.Diagnostics.Debug.WriteLine($"=== DANGNHAP === TaiKhoan={tendn} | MatKhau={matkhau}");

            var tatcaKH = db.KHACHHANGs.ToList();
            System.Diagnostics.Debug.WriteLine($"=== TONG SO KH TRONG DB: {tatcaKH.Count}");
            foreach (var item in tatcaKH)
            {
                System.Diagnostics.Debug.WriteLine($"DB: TaiKhoan=[{item.TaiKhoan}] MatKhau=[{item.MatKhau}]");
            }

            var kh = db.KHACHHANGs
                       .FirstOrDefault(k => k.TaiKhoan == tendn && k.MatKhau == matkhau);

            System.Diagnostics.Debug.WriteLine($"=== KET QUA TIM KIEM: {(kh == null ? "KHONG TIM THAY" : "TIM THAY - " + kh.HoTen)}");

            if (kh == null)
            {
                ViewData["LoiDN"] = "Tên đăng nhập hoặc mật khẩu không đúng";
                return View();
            }

            Session["MaKH"] = kh.MaKH;
            Session["HoTen"] = kh.HoTen;
            Session["TaiKhoan"] = kh;

            System.Diagnostics.Debug.WriteLine($"=== SESSION DA LUU: HoTen={Session["HoTen"]}");

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Dangxuat()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
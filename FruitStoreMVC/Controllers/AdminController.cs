using FruitStoreMVC.Models;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList.Mvc;
using PagedList;
using System.Web.UI.WebControls;

public class AdminController : Controller
{
    private DataClasses1DataContext db = new DataClasses1DataContext("Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");

    // ==================== TRANG CHỦ ====================
    public ActionResult Index()
    {
        ViewBag.TongSP = db.SANPHAMs.Count();
        ViewBag.TongDonHang = db.DONDATHANGs.Count();
        ViewBag.TongKH = db.KHACHHANGs.Count();
        ViewBag.DoanhThu = db.DONDATHANGs
                             .Where(d => d.TinhTrangGiao == true)
                             .Sum(d => (decimal?)d.TongTien) ?? 0;
        ViewBag.SanPham = db.SANPHAMs.Take(5).ToList();
        ViewBag.DonHang = db.DONDATHANGs
                            .OrderByDescending(d => d.NgayDat)
                            .Take(4)
                            .ToList();
        return View();
    }

    // ==================== ĐĂNG NHẬP ====================
    [HttpGet]
    public ActionResult Login()
    {
        return View();
    }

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

    // ==================== ĐĂNG XUẤT ====================
    public ActionResult Logout()
    {
        Session["AdminLogin"] = null;
        return RedirectToAction("Login");
    }

    // ==================== DANH SÁCH SẢN PHẨM ====================
    [HttpGet]
    public ActionResult SanPham(int? page)
    {
        // Đặt số lượng sản phẩm trên mỗi trang là 7
        int pageSize = 7;

        // Lấy số trang hiện tại, nếu null (trang đầu tiên) thì mặc định là 1
        int pageNumber = (page ?? 1);

        // Sắp xếp danh sách sản phẩm theo mã và thực hiện phân trang bằng thư viện PagedList
        // Lưu ý: Bạn kiểm tra lại project đang dùng biến kết nối là "db" hay "data" để chỉnh cho đúng nhé
        return View(db.SANPHAMs.OrderBy(s => s.MaSP).ToPagedList(pageNumber, pageSize));
    }
    // ==================== THÊM MỚI ====================
    [HttpGet]
    public ActionResult ThemMoi()
    {
        ViewBag.DanhMuc = new SelectList(db.DANHMUCs, "MaDM", "TenDM");
        ViewBag.NhaCungCap = new SelectList(db.NHAUNGs, "MaNhaUng", "TenNhaUng");
        return View();
    }
    [HttpPost]
    [ValidateInput(false)]
    public ActionResult ThemMoi(SANPHAM sp, HttpPostedFileBase fileAnh)
    {
        // Phải gán lại ViewBag trước khi return View()
        // Thay ViewBag.DanhMuc thành:
        ViewBag.DanhMuc = new SelectList(db.DANHMUCs.ToList().OrderBy(n => n.TenDM), "MaDM", "TenDM");
        ViewBag.NhaCungCap = new SelectList(db.NHAUNGs.ToList().OrderBy(n => n.TenNhaUng), "MaNhaUng", "TenNhaUng");

        if (!ModelState.IsValid)
        {
            return View(sp);
        }

        // Xử lý ảnh
        if (fileAnh == null)
        {
            ViewBag.ThongBao = "Vui lòng chọn ảnh cho sản phẩm!";
            return View();
        }
        else
        {
            if (ModelState.IsValid)
            {
                //lưu tên file 
                var fileName = Path.GetFileName(fileAnh.FileName);
                // luuw đường dẫn của file
                var path = Path.Combine(Server.MapPath("~/Content/images/"), fileName);
                //kiểm ttra nếu đã tồn tại file thì thông báo
                if (System.IO.File.Exists(path))
                {
                    ViewBag.ThongBao = "Hình ảnh đã tồn tại!";
                    return View();
                }
                else
                {
                    //lưu file vào đường dẫn
                    fileAnh.SaveAs(path);
                }
                sp.AnhBia = fileName;
                db.SANPHAMs.InsertOnSubmit(sp);
                db.SubmitChanges();
                TempData["ThongBao"] = "Thêm sản phẩm thành công!";
            }
            return RedirectToAction("SanPham");

        }
    }

    // ==================== CHI TIẾT ====================
    public ActionResult ChiTiet(int id)
    {
        SANPHAM sp = db.SANPHAMs.FirstOrDefault(s => s.MaSP == id);
        ViewBag.MaSP = sp.MaSP;
        if (sp == null)
        {
            Response.StatusCode = 404;
            return null;
        }
        return View(sp);
    }

    // ==================== XÓA ====================
    [HttpGet]
    public ActionResult Xoa(int id)
    {
        SANPHAM sp = db.SANPHAMs.FirstOrDefault(s => s.MaSP == id);
        ViewBag.MaSP = sp.MaSP;
        if (sp == null)
        {
            Response.StatusCode = 404;
            return null;
        }
        return View(sp);
    }

    [HttpPost, ActionName("Xoa")]
    public ActionResult XacNhanXoa(int id)
    {
        //lay sản phẩm cần xóa
        SANPHAM sp = db.SANPHAMs.FirstOrDefault(s => s.MaSP == id);
        ViewBag.MaSP = sp.MaSP;
        if (sp == null)
        {
            Response.StatusCode = 404;
            return null;
        }
        db.SANPHAMs.DeleteOnSubmit(sp);
        db.SubmitChanges();
        TempData["ThongBao"] = "Đã xóa sản phẩm thành công!";
        return RedirectToAction("SanPham");
    }

    // ==================== SỬA ====================
    [HttpGet]
    public ActionResult Sua(int id)
    {
        // Lấy sản phẩm cần sửa
        SANPHAM sp = db.SANPHAMs.FirstOrDefault(s => s.MaSP == id);
        if (sp == null)
        {
            Response.StatusCode = 404;
            return null;
        }
        ViewBag.DanhMuc = new SelectList(db.DANHMUCs.ToList().OrderBy(n => n.TenDM), "MaDM", "TenDM", sp.MaDM);
        ViewBag.NhaCungCap = new SelectList(db.NHAUNGs.ToList().OrderBy(n => n.TenNhaUng), "MaNhaUng", "TenNhaUng", sp.MaNhaUng);
        return View(sp);
    }

    [HttpPost]
    [ValidateInput(false)]
    public ActionResult Sua(int id, HttpPostedFileBase fileAnh)
    {
        SANPHAM sp = db.SANPHAMs.FirstOrDefault(s => s.MaSP == id);
        if (sp == null)
        {
            Response.StatusCode = 404; return null;
        }
        ViewBag.DanhMuc = new SelectList(db.DANHMUCs.ToList().OrderBy(n => n.TenDM), "MaDM", "TenDM", sp.MaDM);
        ViewBag.NhaCungCap = new SelectList(db.NHAUNGs.ToList().OrderBy(n => n.TenNhaUng), "MaNhaUng", "TenNhaUng", sp.MaNhaUng);
        if (fileAnh == null)
        {
            ViewBag.ThongBao = "Vui lòng chọn ảnh cho sản phẩm!";
            return View();
        }    
        else
        {
            if (ModelState.IsValid)
            {
                var fileName = Path.GetFileName(fileAnh.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/images/"), fileName);
                if (System.IO.File.Exists(path))
                {
                    ViewBag.ThongBao = "Hình ảnh đã tồn tại!";
                }
                else { 
                fileAnh.SaveAs(path);
                }
                sp.AnhBia = fileName;
                UpdateModel(sp);
                db.SubmitChanges();
            }
            return RedirectToAction("Index");
}
    }
}

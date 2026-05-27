using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using FruitStoreMVC.Models;

namespace FruitStoreMVC.Controllers
{
    public class GioHangController : Controller
    {
        // ─── Kết nối CSDL ────────────────────────────────────────────────────────
        DataClasses1DataContext db = new DataClasses1DataContext(
            "Data Source=(localdb)\\ProjectModels;Initial Catalog=BAN_TRAI_CAY;Integrated Security=True");

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 1: QUẢN LÝ GIỎ HÀNG (SESSION)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Lấy giỏ hàng từ Session, tạo mới nếu chưa có.</summary>
        private List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        /// <summary>Tổng số lượng sản phẩm trong giỏ.</summary>
        private double TongSoLuong()
        {
            List<GioHang> lst = Session["GioHang"] as List<GioHang>;
            return lst != null ? lst.Sum(n => n.iSoLuong) : 0;
        }

        /// <summary>Tổng tiền hàng (chưa tính phí vận chuyển).</summary>
        private double TongTienHang()
        {
            List<GioHang> lst = Session["GioHang"] as List<GioHang>;
            return lst != null ? lst.Sum(n => n.dThanhTien) : 0;
        }

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 2: CÁC ACTION GIỎ HÀNG
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Thêm sản phẩm vào giỏ hàng.</summary>
        public ActionResult ThemGioHang(int iMaSP, double? soLuong, string strURL)
        {
            List<GioHang> lstGioHang = LayGioHang();
            double sl = soLuong.HasValue && soLuong.Value > 0 ? soLuong.Value : 0.5;

            GioHang sanpham = lstGioHang.Find(n => n.iMaSP == iMaSP);
            if (sanpham == null)
            {
                sanpham = new GioHang(iMaSP);
                sanpham.iSoLuong = sl;
                lstGioHang.Add(sanpham);
            }
            else
            {
                sanpham.iSoLuong += sl;
            }

            return Redirect(strURL);
        }

        /// <summary>Hiển thị trang giỏ hàng.</summary>
        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            if (lstGioHang.Count == 0)
                return RedirectToAction("Index", "Home");

            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTienHang();
            return View(lstGioHang);
        }

        /// <summary>Xóa một sản phẩm khỏi giỏ hàng.</summary>
        public ActionResult XoaGioHang(int iMaSP)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.Find(n => n.iMaSP == iMaSP);
            if (sp != null)
                lstGioHang.Remove(sp);
            return RedirectToAction("GioHang");
        }

        /// <summary>Cập nhật số lượng từng sản phẩm trong giỏ.</summary>
        [HttpPost]
        public ActionResult CapNhatGioHang(FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang();
            foreach (var sp in lstGioHang)
            {
                string key = "soLuong_" + sp.iMaSP;
                if (f[key] != null)
                {
                    double sl;
                    if (double.TryParse(f[key], out sl) && sl > 0)
                        sp.iSoLuong = sl;
                }
            }
            return RedirectToAction("GioHang");
        }

        /// <summary>Xóa toàn bộ giỏ hàng.</summary>
        public ActionResult XoaTatCaGioHang()
        {
            Session["GioHang"] = null;
            return RedirectToAction("Index", "Home");
        }

        /// <summary>Partial view hiển thị số lượng & tổng tiền trên menu/header.</summary>
        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTienHang();
            return PartialView();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 3: ĐẶT HÀNG
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: Hiển thị trang đặt hàng.
        /// </summary>
        [HttpGet]
        public ActionResult Dathang()
        {
            if (Session["TaiKhoan"] == null || !(Session["TaiKhoan"] is KHACHHANG))
                return RedirectToAction("Dangnhap", "Nguoidung");

            List<GioHang> lstGioHang = LayGioHang();
            if (lstGioHang == null || lstGioHang.Count == 0)
                return RedirectToAction("Index", "Home");

            var dsPTVC = db.PHUONGTHUCVANCHUYENs.ToList();
            ViewBag.DanhSachVC = new SelectList(dsPTVC, "MaVC", "TenPTVC");
            ViewBag.DanhSachVCFull = dsPTVC;

            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];
            ViewBag.KhachHang = kh;

            bool isFreeShip = !string.IsNullOrEmpty(kh.DiaChiKH)
                              && kh.DiaChiKH.IndexOf("Cần Thơ", StringComparison.OrdinalIgnoreCase) >= 0;
            ViewBag.IsFreeShip = isFreeShip;
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTienHang = TongTienHang();

            return View(lstGioHang);
        }

        /// <summary>
        /// POST: Xử lý đặt hàng.
        /// ► Trừ SoLuongTon của từng sản phẩm sau khi đặt thành công.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Dathang(FormCollection collection)
        {
            // ── Kiểm tra đăng nhập ──────────────────────────────────────────────
            if (Session["TaiKhoan"] == null || !(Session["TaiKhoan"] is KHACHHANG))
                return RedirectToAction("Dangnhap", "Nguoidung");

            // ── Kiểm tra giỏ hàng ───────────────────────────────────────────────
            List<GioHang> gh = LayGioHang();
            if (gh == null || gh.Count == 0)
                return RedirectToAction("Index", "Home");

            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];

            // ── Lấy phương thức vận chuyển ──────────────────────────────────────
            int maVC;
            if (!int.TryParse(collection["MaVC"], out maVC))
            {
                ViewBag.ThongBao = "Vui lòng chọn phương thức vận chuyển.";
                return DatHangThatBai(gh);
            }

            PHUONGTHUCVANCHUYEN ptvc = db.PHUONGTHUCVANCHUYENs
                                         .FirstOrDefault(p => p.MaVC == maVC);
            if (ptvc == null)
            {
                ViewBag.ThongBao = "Phương thức vận chuyển không hợp lệ.";
                return DatHangThatBai(gh);
            }

            // ── Kiểm tra tồn kho trước khi đặt ─────────────────────────────────
            foreach (var item in gh)
            {
                var sp = db.SANPHAMs.FirstOrDefault(p => p.MaSP == item.iMaSP);
                if (sp != null && sp.SoLuongTon.HasValue && sp.SoLuongTon.Value < (int)item.iSoLuong)
                {
                    ViewBag.ThongBao = $"Sản phẩm \"{sp.TenSP}\" chỉ còn {sp.SoLuongTon} {sp.DonVi} trong kho. Vui lòng điều chỉnh số lượng.";
                    return DatHangThatBai(gh);
                }
                if (sp != null && sp.ConHang == false)
                {
                    ViewBag.ThongBao = $"Sản phẩm \"{sp.TenSP}\" hiện đã hết hàng.";
                    return DatHangThatBai(gh);
                }
            }

            // ── Lấy ngày giao ───────────────────────────────────────────────────
            DateTime ngayGiao;
            string ngayGiaoStr = collection["NgayGiao"];
            if (!string.IsNullOrEmpty(ngayGiaoStr))
            {
                if (!DateTime.TryParse(ngayGiaoStr, out ngayGiao))
                    ngayGiao = DateTime.Now.AddDays(ptvc.ThoiGianDK ?? 1);
            }
            else
            {
                ngayGiao = DateTime.Now.AddDays(ptvc.ThoiGianDK ?? 1);
            }

            // ── Tính tiền ────────────────────────────────────────────────────────
            decimal tongTienHang = (decimal)TongTienHang();
            bool isFreeShip = !string.IsNullOrEmpty(kh.DiaChiKH)
                              && kh.DiaChiKH.IndexOf("Cần Thơ", StringComparison.OrdinalIgnoreCase) >= 0;
            decimal phiVC = isFreeShip ? 0 : (ptvc.PhiCoBan ?? 0);
            decimal tongTien = tongTienHang + phiVC;

            // ── Tạo đơn đặt hàng ────────────────────────────────────────────────
            DONDATHANG ddh = new DONDATHANG
            {
                MaKH = kh.MaKH,
                MaVC = maVC,
                NgayDat = DateTime.Now,
                NgayGiao = ngayGiao,
                DiaChiGiao = kh.DiaChiKH,
                TinhTrangGiao = false,
                DaThanhToan = false,
                PhiVC = phiVC,
                TongTien = tongTien
            };

            try
            {
                db.DONDATHANGs.InsertOnSubmit(ddh);
                db.SubmitChanges(); // lấy MaDonHang vừa tạo

                // ── Lưu chi tiết & TRỪ TỒN KHO ─────────────────────────────────
                foreach (var item in gh)
                {
                    CHITIETDATHANG ctdh = new CHITIETDATHANG
                    {
                        MaDonHang = ddh.MaDonHang,
                        MaSP = item.iMaSP,
                        SoLuong = (decimal)item.iSoLuong,
                        DonGia = (decimal)item.dDonGia
                    };
                    db.CHITIETDATHANGs.InsertOnSubmit(ctdh);

                    // ▼▼▼ TRỪ SỐ LƯỢNG TỒN KHO ▼▼▼
                    var sanPham = db.SANPHAMs.FirstOrDefault(p => p.MaSP == item.iMaSP);
                    if (sanPham != null)
                    {
                        int soLuongDat = (int)Math.Ceiling(item.iSoLuong);
                        sanPham.SoLuongTon = (sanPham.SoLuongTon ?? 0) - soLuongDat;
                        if (sanPham.SoLuongTon < 0) sanPham.SoLuongTon = 0;

                        // Tự động đánh dấu hết hàng nếu tồn kho về 0
                        if (sanPham.SoLuongTon <= 0)
                            sanPham.ConHang = false;

                        sanPham.NgayCapNhat = DateTime.Now;
                    }
                    // ▲▲▲ KẾT THÚC TRỪ TỒN KHO ▲▲▲
                }
                db.SubmitChanges();

                // ── Xóa giỏ hàng ────────────────────────────────────────────────
                Session["GioHang"] = null;

                // ── Lưu thông tin xác nhận vào TempData ─────────────────────────
                TempData["MaDonHang"] = ddh.MaDonHang;
                TempData["TongTienHang"] = tongTienHang;
                TempData["PhiVC"] = phiVC;
                TempData["TongTien"] = tongTien;
                TempData["TenPTVC"] = ptvc.TenPTVC;
                TempData["NgayGiao"] = ngayGiao.ToString("dd/MM/yyyy");
                TempData["DiaChiGiao"] = kh.DiaChiKH;
                TempData["IsFreeShip"] = isFreeShip;

                return RedirectToAction("Xacnhandonhang");
            }
            catch (Exception ex)
            {
                ViewBag.ThongBao = "Đã xảy ra lỗi khi đặt hàng. Vui lòng thử lại.";
                System.Diagnostics.Debug.WriteLine("=== LOI DAT HANG: " + ex.Message);
                return DatHangThatBai(gh);
            }
        }

        /// <summary>Helper: Trả về View Dathang kèm dữ liệu khi thất bại.</summary>
        private ActionResult DatHangThatBai(List<GioHang> gh)
        {
            var dsPTVC = db.PHUONGTHUCVANCHUYENs.ToList();
            ViewBag.DanhSachVC = new SelectList(dsPTVC, "MaVC", "TenPTVC");
            ViewBag.DanhSachVCFull = dsPTVC;
            KHACHHANG kh2 = Session["TaiKhoan"] as KHACHHANG;
            ViewBag.KhachHang = kh2;
            ViewBag.IsFreeShip = kh2 != null
                                  && !string.IsNullOrEmpty(kh2.DiaChiKH)
                                  && kh2.DiaChiKH.IndexOf("Cần Thơ", StringComparison.OrdinalIgnoreCase) >= 0;
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTienHang = TongTienHang();
            return View("Dathang", gh);
        }

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 4: XÁC NHẬN ĐƠN HÀNG
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Hiển thị trang xác nhận sau khi đặt hàng thành công.</summary>
        public ActionResult Xacnhandonhang()
        {
            if (TempData["MaDonHang"] == null)
                return RedirectToAction("Index", "Home");

            ViewBag.MaDonHang = TempData["MaDonHang"];
            ViewBag.TongTienHang = TempData["TongTienHang"];
            ViewBag.PhiVC = TempData["PhiVC"];
            ViewBag.TongTien = TempData["TongTien"];
            ViewBag.TenPTVC = TempData["TenPTVC"];
            ViewBag.NgayGiao = TempData["NgayGiao"];
            ViewBag.DiaChiGiao = TempData["DiaChiGiao"];
            ViewBag.IsFreeShip = TempData["IsFreeShip"];

            return View();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 5: LỊCH SỬ ĐƠN HÀNG
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Hiển thị danh sách tất cả đơn hàng của khách hàng đang đăng nhập.</summary>
        public ActionResult LichSuDonHang()
        {
            if (Session["TaiKhoan"] == null || !(Session["TaiKhoan"] is KHACHHANG))
                return RedirectToAction("Dangnhap", "Nguoidung");

            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];

            var dsDonHang = db.DONDATHANGs
                              .Where(d => d.MaKH == kh.MaKH)
                              .OrderByDescending(d => d.NgayDat)
                              .ToList();

            return View(dsDonHang);
        }

        // ════════════════════════════════════════════════════════════════════════
        //  PHẦN 6: CHI TIẾT HÓA ĐƠN
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Hiển thị chi tiết một đơn hàng theo MaDonHang.</summary>
        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["TaiKhoan"] == null || !(Session["TaiKhoan"] is KHACHHANG))
                return RedirectToAction("Dangnhap", "Nguoidung");

            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];

            // Lấy đơn hàng — chỉ cho phép xem đơn của chính mình
            DONDATHANG donHang = db.DONDATHANGs
                                   .FirstOrDefault(d => d.MaDonHang == id && d.MaKH == kh.MaKH);

            if (donHang == null)
                return RedirectToAction("LichSuDonHang");

            // Lấy chi tiết đơn hàng kèm thông tin sản phẩm
            var chiTiet = db.CHITIETDATHANGs
                .Where(c => c.MaDonHang == id)
                .Select(c => new ChiTietDonHangVM   // ← dùng ViewModel
                {
                    ChiTiet = c,
                    SanPham = db.SANPHAMs.FirstOrDefault(sp => sp.MaSP == c.MaSP)
                })
                .ToList();

            ViewBag.ChiTiet = chiTiet;

            // Lấy phương thức vận chuyển
            var ptvc = db.PHUONGTHUCVANCHUYENs
                         .FirstOrDefault(p => p.MaVC == donHang.MaVC);

            ViewBag.DonHang = donHang;
            ViewBag.ChiTiet = chiTiet;
            ViewBag.KhachHang = kh;
            ViewBag.TenPTVC = ptvc != null ? ptvc.TenPTVC : "Không rõ";

            return View();
        }
    }
}
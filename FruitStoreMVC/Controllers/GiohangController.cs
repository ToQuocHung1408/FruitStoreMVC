using FruitStoreMVC.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using FruitStoreMVC.Models; // thay bằng namespace thực tế

namespace FruitStoreMVC.Controllers
{
    public class GioHangController : Controller
    {
        // ① Lấy giỏ hàng từ Session, nếu chưa có thì tạo mới
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        // ② Thêm sản phẩm vào giỏ
        public ActionResult ThemGioHang(int iMaSP, double? soLuong, string strURL)
        {
            List<GioHang> lstGioHang = LayGioHang();
            double sl = soLuong.HasValue ? soLuong.Value : 0.5; // mặc định 0.5 nếu không có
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
        // ③ Tổng số lượng
        private double TongSoLuong()
        {
            List<GioHang> lst = Session["GioHang"] as List<GioHang>;
            return lst != null ? lst.Sum(n => n.iSoLuong) : 0;
        }

        // ④ Tổng tiền
        private double TongTien()
        {
            List<GioHang> lst = Session["GioHang"] as List<GioHang>;
            return lst != null ? lst.Sum(n => n.dThanhTien) : 0;
        }

        // ⑤ Hiển thị trang giỏ hàng
        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            if (lstGioHang.Count == 0)
                return RedirectToAction("Index", "Home");

            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }

        // ⑥ Xóa 1 sản phẩm
        public ActionResult XoaGioHang(int iMaSP)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.Find(n => n.iMaSP == iMaSP);
            if (sp != null) lstGioHang.Remove(sp);
            return RedirectToAction("GioHang");
        }

        // ⑦ Cập nhật số lượng
        [HttpPost]
        public ActionResult CapNhatGioHang(FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang();
            foreach (var sp in lstGioHang)
            {
                string key = "soLuong_" + sp.iMaSP;
                if (f[key] != null)
                    sp.iSoLuong = double.Parse(f[key]);
            }
            return RedirectToAction("GioHang");
        }

        // ⑧ Xóa toàn bộ giỏ hàng
        public ActionResult XoaTatCaGioHang()
        {
            Session["GioHang"] = null;
            return RedirectToAction("Index", "Home");
        }

        // ⑨ Partial view hiển thị trên menu
        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return PartialView();
        }
    }
}
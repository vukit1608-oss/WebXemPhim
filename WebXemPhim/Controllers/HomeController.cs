using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebXemPhim.Models;

namespace WebXemPhim.Controllers
{
    public class HomeController : Controller
    {
        WebXemPhimEntities PhimModel = new WebXemPhimEntities();
        public ActionResult Index()
        {
            var model = new HomeViewModel();

            // 1. Phim Đề cử (Slide)
            model.PhimDeCu = PhimModel.Phim.Where(p => p.LaPhimDeCu == true && p.TrangThai == true).Take(5).ToList();

            // 2. Phim Mới Cập Nhật (Lấy 12 phim mới nhất)
            model.PhimMoiCapNhat = PhimModel.Phim.OrderByDescending(p => p.ID).Take(12).ToList();

            // 3. Phim Hay (Lấy ngẫu nhiên hoặc theo lượt xem cao)
            model.PhimHay = PhimModel.Phim.OrderByDescending(p => p.LuotXem).Take(6).ToList();

            // 4. Phim Lẻ Hot (Giả sử ID Thể loại phim lẻ là 1, bạn cần check lại ID trong DB)
            // Cách lấy phim thuộc thể loại cụ thể:
            // model.PhimLeHot = db.Phim.Where(p => p.Phim_TheLoai.Any(t => t.TheLoaiID == 1)).Take(6).ToList();

            // Tạm thời lấy theo ID chẵn/lẻ để demo nếu chưa rõ ID thể loại
            model.PhimLeHot = PhimModel.Phim.Where(p => p.ID % 2 == 0).Take(6).ToList();
            model.PhimBoHot = PhimModel.Phim.Where(p => p.ID % 2 != 0).Take(6).ToList();

            return View(model);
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


        // Đổi ngôn ngữ và quay lại trang cũ
        // Action để đổi ngôn ngữ
        public ActionResult ChangeLanguage(string lang)
        {
            // Lưu ngôn ngữ được chọn vào Session (Ví dụ: "vi" hoặc "en")
            Session["Lang"] = lang;

            // Quay lại trang mà người dùng đang đứng
            return Redirect(Request.UrlReferrer.ToString());
        }

        // URL: /Home/GioiThieu
        public ActionResult GioiThieu()
        {
            ViewBag.Title = "Giới thiệu";
            return View();
        }

        // URL: /Home/QuangCao
        public ActionResult QuangCao()
        {
            ViewBag.Title = "Quảng cáo";
            return View();
        }

        // URL: /Home/QuyenRiengTu
        public ActionResult QuyenRiengTu()
        {
            ViewBag.Title = "Chính sách quyền riêng tư";
            return View();
        }

        // URL: /Home/DieuKhoanSuDung
        public ActionResult DieuKhoanSuDung()
        {
            ViewBag.Title = "Điều khoản sử dụng";
            return View();
        }

        // URL: /Home/HuongDanSuDung
        public ActionResult HuongDanSuDung()
        {
            ViewBag.Title = "Hướng dẫn sử dụng";
            return View();
        }
    }
}
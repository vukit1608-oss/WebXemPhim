using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebXemPhim.Models;

namespace WebXemPhim.Controllers
{
    public class AuthController : Controller
    {
        // Khởi tạo kết nối CSDL (Tên biến là PhimModel như bạn đang dùng)
        WebXemPhimEntities PhimModel = new WebXemPhimEntities();

        // GET: /Auth/DangNhap
        // GET: /Auth/DangNhap (ĐÃ CẬP NHẬT KIỂM TRA COOKIE)
        [HttpGet]
        public ActionResult DangNhap()
        {
            // --- [CODE MỚI]: KIỂM TRA COOKIE ĐỂ TỰ ĐĂNG NHẬP ---
            // Nếu trong máy người dùng có lưu Cookie "UserLogin"
            if (Request.Cookies["UserLogin"] != null)
            {
                // Lấy tên đăng nhập từ Cookie
                string username = Request.Cookies["UserLogin"].Value;

                // Tìm user trong DB
                var user = PhimModel.NguoiDung.FirstOrDefault(u => u.TenDangNhap == username && u.TrangThai == true);

                if (user != null)
                {
                    // Tự động gán Session và cho vào trang chủ luôn (Không cần nhập pass lại)
                    Session["TaiKhoan"] = user;
                    return Redirect("/");
                }
            }
            // ----------------------------------------------------

            return View();
        }

        // POST: /Auth/DangNhap (Xử lý khi nhấn nút Đăng nhập)
        [HttpPost]
        public ActionResult DangNhap(string user, string pass, bool remember = false) // [MỚI] Thêm tham số remember
        {
            // 1. Tìm trong bảng Khách hàng (NguoiDung)
            var khach = PhimModel.NguoiDung.FirstOrDefault(u => u.TenDangNhap == user && u.MatKhau == pass && u.TrangThai == true);

            if (khach != null)
            {
                Session["TaiKhoan"] = khach; // Lưu session khách hàng

                // [MỚI] Xử lý Ghi nhớ đăng nhập
                if (remember)
                {
                    HttpCookie cookie = new HttpCookie("UserLogin", user);
                    cookie.Expires = DateTime.Now.AddDays(30); // Nhớ 30 ngày
                    Response.Cookies.Add(cookie);
                }

                return Redirect("/"); // Về trang chủ
            }


            // 2. Tìm trong bảng Admin (QuanTriVien)
            var admin = PhimModel.QuanTriVien.FirstOrDefault(a => a.TaiKhoan == user && a.MatKhau == pass);
            if (admin != null)
            {
                Session["Admin"] = admin; // Lưu session Admin

                // Admin thường không cần ghi nhớ cookie lâu dài vì lý do bảo mật, 
                // nhưng nếu muốn bạn có thể thêm logic tương tự ở đây.

                // Chuyển hướng sang trang Admin
                return RedirectToAction("Index", "Home2", new { area = "Admin" });
            }

            // 3. Đăng nhập thất bại
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        // GET: Hiển thị trang nhập Email
        public ActionResult QuenMatKhau()
        {
            return View();
        }

        // POST: Xử lý khi người dùng bấm "Gửi Yêu Cầu"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XuLyQuenMatKhau(string email)
        {
            // 1. Kiểm tra xem Email có tồn tại trong hệ thống không
            var user = PhimModel.NguoiDung.FirstOrDefault(u => u.Email == email);

            if (user != null)
            {
                // --- CÁCH 1: Gửi Email thật (Phức tạp, cần cấu hình SMTP Google) ---
                // GuiEmailResetPass(user.Email); 

                // --- CÁCH 2: Reset nhanh về mật khẩu mặc định (Dễ làm cho đồ án) ---
                user.MatKhau = "3012"; // Đặt lại pass mặc định
                PhimModel.SaveChanges();

                ViewBag.Message = "Mật khẩu mới đã được gửi về Email (Demo: Đã reset thành 3012). Vui lòng đăng nhập lại.";
            }
            else
            {
                ViewBag.Message = "Email này chưa được đăng ký trong hệ thống!";
            }

            return View("QuenMatKhau");
        }

        // GET: /Auth/DangXuat
        public ActionResult DangXuat()
        {
            // Xóa Session
            Session.Clear();
            Session.Abandon();

            // Xóa Cookie ghi nhớ (Bằng cách đặt hạn sử dụng về quá khứ)
            if (Request.Cookies["UserLogin"] != null)
            {
                HttpCookie cookie = new HttpCookie("UserLogin");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            return Redirect("/");
        }

        // GET: /Auth/DangKy
        public ActionResult DangKy()
        {
            return View();
        }

        // POST: /Auth/DangKy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(NguoiDung model, string XacNhanMatKhau)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra Mật khẩu nhập lại
                if (model.MatKhau != XacNhanMatKhau)
                {
                    ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                    return View();
                }

                // Kiểm tra Tên đăng nhập đã tồn tại chưa
                var checkUser = PhimModel.NguoiDung.FirstOrDefault(u => u.TenDangNhap == model.TenDangNhap);
                if (checkUser != null)
                {
                    ViewBag.Error = "Tên đăng nhập này đã có người dùng!";
                    return View();
                }

                // Kiểm tra Email đã tồn tại chưa
                var checkEmail = PhimModel.NguoiDung.FirstOrDefault(u => u.Email == model.Email);
                if (checkEmail != null)
                {
                    ViewBag.Error = "Email này đã được đăng ký!";
                    return View();
                }

                // Nếu mọi thứ OK -> Lưu vào CSDL
                model.TrangThai = true; // Mặc định là Hoạt động (Active)

                if (model.NgaySinh == null) model.NgaySinh = DateTime.Now;

                PhimModel.NguoiDung.Add(model);
                PhimModel.SaveChanges();

                // Đăng ký xong -> Chuyển sang trang Đăng nhập
                return RedirectToAction("DangNhap");
            }

            return View();
        }
    }
}
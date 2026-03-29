using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebXemPhim.Areas.Admin.Controllers
{
    // THÊM ": Controller" VÀO ĐÂY
    public class BaseController : Controller
    {
        // Hàm này sẽ chạy trước mọi Action của các Controller con
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Kiểm tra Session Admin có tồn tại không
            // Lưu ý: Session["Admin"] được tạo lúc đăng nhập thành công
            if (Session["Admin"] == null)
            {
                // Nếu chưa đăng nhập -> Đá về trang đăng nhập (ở Area gốc)
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Auth", action = "DangNhap", area = "" })
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
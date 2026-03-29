using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebXemPhim.Areas.Admin.Controllers
{
    // Kế thừa BaseController để bảo mật
    public class Home2Controller : BaseController
    {
        // URL: /Admin/Home
        public ActionResult Index()
        {
            return View();
        }
    }
}
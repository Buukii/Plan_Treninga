using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Plan_Treninga.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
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

        public ActionResult Video()
        {
            if (Session["User"] == null)
            {
                
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Video", "Home") });
            }
            return View();
        }
    }
}
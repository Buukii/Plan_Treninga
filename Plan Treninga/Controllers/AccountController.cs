using Plan_Treninga.Models;
using Plan_Treninga.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Plan_Treninga.Controllers
{
    public class AccountController : Controller
    {
        private XmlService _service = new XmlService();

        public ActionResult Login() => View();

        [HttpPost]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            if (_service.ProveriKorisnika(username, password))
            {
                Session["User"] = username;

                
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Pogrešni podaci";
            return View();
        }

        public ActionResult Register() => View();

        [HttpPost]
        public ActionResult Register(Korisnik k)
        {
            if (ModelState.IsValid)
            {
                _service.RegistrujKorisnika(k);
                return RedirectToAction("Login");
            }
            return View(k);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
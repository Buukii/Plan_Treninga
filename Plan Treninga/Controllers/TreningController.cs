using Plan_Treninga.Models;
using Plan_Treninga.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Plan_Treninga.Controllers
{
    public class TreningController : Controller
    {
        
        private XmlService _service = new XmlService();

       
        public ActionResult Index(string search, string sortOrder, int page = 1)
        {
            
            if (Session["User"] == null) return RedirectToAction("Login", "Account");

            var lista = _service.UcitajSve();

            
            if (!string.IsNullOrEmpty(search))
            {
                lista = lista.Where(x => x.NazivVezbe.ToLower().Contains(search.ToLower())).ToList();
            }

            
            ViewBag.NameSort = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            switch (sortOrder)
            {
                case "name_desc":
                    lista = lista.OrderByDescending(s => s.NazivVezbe).ToList();
                    break;
                default:
                    lista = lista.OrderBy(s => s.NazivVezbe).ToList();
                    break;
            }

            
            int pageSize = 5; 
            int totalItems = lista.Count;
            var straničenaLista = lista.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(straničenaLista);
        }

       
        public ActionResult Create()
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Trening t)
        {
            if (ModelState.IsValid)
            {
                _service.Dodaj(t);
                return RedirectToAction("Index");
            }
            return View(t);
        }

        
        public ActionResult Delete(int id)
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");

            _service.Obrisi(id);
            return RedirectToAction("Index");
        }

        
        public ActionResult ExportJson()
        {
            var podaci = _service.UcitajSve();
            return Json(podaci, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult Edit(int id)
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            var model = _service.UcitajPoId(id);
            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Trening t)
        {
            if (ModelState.IsValid)
            {
                _service.Izmeni(t);
                return RedirectToAction("Index");
            }
            return View(t);
        }

    }
}
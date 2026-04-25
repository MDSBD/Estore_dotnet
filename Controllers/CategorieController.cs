using G2web.EF;
using G2web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace G2web.Controllers
{
    public class CategorieController : Controller
    {
        DaoImpl dao = new DaoImpl();

        // GET: CategorieController
        public ActionResult Index(string? search)
        {
            if (!string.IsNullOrEmpty(search))
            {
                var listSearch = dao.searchcat(search);
                return View(listSearch);
            }
            else
            {
                var list = dao.findallcat();
                return View(list);
            }

            
        }

        // GET: CategorieController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CategorieController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategorieController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Categorie categorie)
        {

            try
            {
               dao.addCategorie(categorie);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategorieController/Edit/5
        public ActionResult Edit(int id)
        {
            Categorie? cat = dao.findcat(id);
            return View(cat);
        }

        // POST: CategorieController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Categorie categorie)
        {
            try
            {
                Categorie? c = dao.findcat(id);
                if (c != null)
                {
                    c.Nom = categorie.Nom;
                    c.Description = categorie.Description;
                    c.Image = categorie.Image;
                    dao.updatecat(c);

                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategorieController/Delete/5
        public ActionResult Delete(int id)
        {
            
            dao.deletecat(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: CategorieController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

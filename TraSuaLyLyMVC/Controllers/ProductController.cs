using System;
using System.Linq;
using System.Web.Mvc;
using TraSuaLyLyMVC.Filters;
using TraSuaLyLyMVC.Models;

namespace TraSuaLyLyMVC.Controllers
{
    [SessionAuthorize]
    public class ProductController : Controller
    {
        private readonly TraSuaLyLyContext db = new TraSuaLyLyContext();

        // GET: /Product
        public ActionResult Index(string category = null)
        {
            var allProducts = db.Products.OrderBy(p => p.ProductID).ToList();
            ViewBag.TotalProducts = allProducts.Count;
            ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "all" : category;

            if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
            {
                allProducts = allProducts
                    .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(allProducts);
        }

        // GET: /Product/Details/1
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }

            var product = db.Products.Find(id.Value);
            if (product == null)
            {
                return HttpNotFound("Không tìm thấy sản phẩm trà sữa này.");
            }

            return View(product);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

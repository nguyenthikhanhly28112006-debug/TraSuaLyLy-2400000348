using System.Web.Mvc;

namespace TraSuaLyLyMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return RedirectToAction("Index", "Product");
        }
    }
}

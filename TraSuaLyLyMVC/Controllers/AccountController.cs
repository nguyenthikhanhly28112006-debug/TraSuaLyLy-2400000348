using System.Linq;
using System.Web.Mvc;
using TraSuaLyLyMVC.Models;

namespace TraSuaLyLyMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly TraSuaLyLyContext db = new TraSuaLyLyContext();

        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login(string returnUrl = null)
        {
            if (Session["UserID"] != null)
            {
                return RedirectToAction("Index", "Product");
            }

            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl
            };
            return View(model);
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
                return View(model);
            }

            string username = (model.Username ?? string.Empty).Trim();
            string password = (model.Password ?? string.Empty).Trim();

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu chưa đúng!";
                return View(model);
            }

            Session["UserID"] = user.UserID;
            Session["Username"] = user.Username;
            Session["FullName"] = string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName;
            Session["Role"] = user.Role;

            TempData["ToastMessage"] = string.Format("Chào mừng {0} đến với Trà Sữa LyLy!", user.Username);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Product");
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            TempData["ToastMessage"] = "Đã đăng xuất tài khoản thành công.";
            return RedirectToAction("Login", "Account");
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

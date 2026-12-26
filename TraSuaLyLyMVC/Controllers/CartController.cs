using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TraSuaLyLyMVC.Filters;
using TraSuaLyLyMVC.Models;

namespace TraSuaLyLyMVC.Controllers
{
    [SessionAuthorize]
    public class CartController : Controller
    {
        private readonly TraSuaLyLyContext db = new TraSuaLyLyContext();

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // GET: /Cart
        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TotalAmount = cart.Sum(item => item.SubTotal);
            ViewBag.TotalQuantity = cart.Sum(item => item.Quantity);
            return View(cart);
        }

        // GET: /Cart/AddToCart/1
        public ActionResult AddToCart(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại." }, JsonRequestBehavior.AllowGet);
                }
                return HttpNotFound("Sản phẩm không tồn tại.");
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(item => item.ProductID == id);
            if (existing != null)
            {
                existing.Quantity += 1;
            }
            else
            {
                existing = new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                };
                cart.Add(existing);
            }

            Session["Cart"] = cart;

            if (Request.IsAjaxRequest())
            {
                int totalCount = cart.Sum(c => c.Quantity);
                decimal totalAmount = cart.Sum(c => c.SubTotal);
                return Json(new
                {
                    success = true,
                    cartCount = totalCount,
                    cartTotal = string.Format("{0:N0} VNĐ", totalAmount),
                    productId = product.ProductID,
                    productName = product.Name,
                    productPrice = string.Format("{0:N0} VNĐ", product.Price),
                    productImage = product.ImageUrl,
                    itemQuantity = existing.Quantity
                }, JsonRequestBehavior.AllowGet);
            }

            TempData["ToastMessage"] = string.Format("Đã thêm \"{0}\" vào giỏ hàng!", product.Name);
            return RedirectToAction("Index");
        }

        // GET: /Cart/UpdateQuantity?id=1&delta=1
        public ActionResult UpdateQuantity(int id, int delta)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                item.Quantity += delta;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                    TempData["ToastMessage"] = string.Format("Đã gỡ \"{0}\" khỏi giỏ hàng.", item.ProductName);
                }
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        // GET: /Cart/RemoveFromCart/1
        public ActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                cart.Remove(item);
                Session["Cart"] = cart;
                TempData["ToastMessage"] = string.Format("Đã gỡ \"{0}\" khỏi giỏ hàng.", item.ProductName);
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (cart.Count == 0)
            {
                TempData["ToastMessage"] = "Giỏ hàng đang trống, vui lòng chọn món trước khi thanh toán!";
                return RedirectToAction("Index");
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            decimal totalAmount = cart.Sum(c => c.SubTotal);

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var order = new Order
                    {
                        UserID = userId,
                        OrderDate = DateTime.Now,
                        TotalAmount = totalAmount
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var item in cart)
                    {
                        var detail = new OrderDetail
                        {
                            OrderID = order.OrderID,
                            ProductID = item.ProductID,
                            Quantity = item.Quantity,
                            Price = item.Price
                        };
                        db.OrderDetails.Add(detail);
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    Session["Cart"] = new List<CartItem>();
                    TempData["ToastMessage"] = string.Format("Thanh toán thành công! Mã đơn hàng #{0}.", order.OrderID);

                    return RedirectToAction("Invoice", new { id = order.OrderID });
                }
                catch
                {
                    transaction.Rollback();
                    TempData["ToastMessage"] = "Có lỗi xảy ra khi lưu đơn hàng, vui lòng thử lại.";
                    return RedirectToAction("Index");
                }
            }
        }

        // GET: /Cart/Invoice/6
        public ActionResult Invoice(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index", "Product");
            }

            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .FirstOrDefault(o => o.OrderID == id.Value);

            if (order == null)
            {
                return HttpNotFound("Không tìm thấy hóa đơn thanh toán này.");
            }

            int currentUserId = Convert.ToInt32(Session["UserID"]);
            string currentRole = Session["Role"] as string;
            if (order.UserID != currentUserId && !string.Equals(currentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Product");
            }

            return View(order);
        }

        // GET: /Cart/OrderHistory
        public ActionResult OrderHistory()
        {
            int currentUserId = Convert.ToInt32(Session["UserID"]);
            string currentRole = Session["Role"] as string;

            IQueryable<Order> query = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails);

            if (!string.Equals(currentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => o.UserID == currentUserId);
            }

            var orders = query.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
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

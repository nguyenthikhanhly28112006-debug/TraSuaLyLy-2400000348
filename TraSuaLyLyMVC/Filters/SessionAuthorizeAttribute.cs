using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace TraSuaLyLyMVC.Filters
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session == null || session["UserID"] == null)
            {
                string returnUrl = null;
                var request = filterContext.HttpContext.Request;
                if (request != null && string.Equals(request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
                {
                    returnUrl = request.RawUrl;
                }

                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "Login",
                        returnUrl = returnUrl
                    })
                );
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}

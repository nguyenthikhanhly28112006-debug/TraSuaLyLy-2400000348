using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using TraSuaLyLyMVC.Models;

namespace TraSuaLyLyMVC
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer<TraSuaLyLyContext>(null);

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}

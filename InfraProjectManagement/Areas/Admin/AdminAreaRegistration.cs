using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration 
    {
        public override string AreaName
        {
            get
            {
                return "Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            // Register Admin Area Routes
            context.MapRoute(
                name: "Admin_default",
                url: "Admin/{controller}/{action}/{id}",
                new { controller = "Login", action = "Login", id = UrlParameter.Optional }
            );

           
        }
    }
}
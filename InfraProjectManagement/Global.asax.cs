using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Unity.AspNet.Mvc;
using Unity;
using System.Web.Services.Description;
using Unity.Lifetime;
using InfraProjectManagement.Areas.Admin.Services;

namespace InfraProjectManagement
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Register all areas
            AreaRegistration.RegisterAllAreas();

            // Register routes
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            var container = new UnityContainer();

            // Register services with Unity
            RegisterTypes(container);

            // Set MVC DI Resolver to Unity
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }

        public static void RegisterTypes(IUnityContainer container)
        {
            // Register services or classes with Unity
            container.RegisterType<IUserService, UserService>(new ContainerControlledLifetimeManager());
            container.RegisterType<IProjectService,ProjectService>(new ContainerControlledLifetimeManager());
            container.RegisterType<IVendorService, VendorService>(new ContainerControlledLifetimeManager());
            container.RegisterType<IDashboardService, DashboardService>(new ContainerControlledLifetimeManager());
        }
    }
}

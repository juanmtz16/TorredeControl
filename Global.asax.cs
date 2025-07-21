using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Unity;
using System.Web.Optimization;
using System.Web.Routing;
using Unity.AspNet.Mvc;
using TorreControl.Services;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;

namespace TorreControl
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            var container = new UnityContainer();

            container.RegisterType<EOMNotifyEntities>();
            container.RegisterType<CRMEntities>();
            container.RegisterType<iPickEntities>();
            container.RegisterType<iRouteEntities>();
            container.RegisterType<VentasService>();
            container.RegisterType<ConfigurationService>();

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ConfigureJsonSettings();
        }

        private void ConfigureJsonSettings()
        {
            // Configuración global para JsonConvert (MVC Controllers)
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                DateTimeZoneHandling = DateTimeZoneHandling.Local,
                Converters = new List<JsonConverter>
                {
                    new IsoDateTimeConverter
                    {
                        DateTimeFormat = "yyyy-MM-ddTHH:mm:ss"
                    }
                }
            };
        }
    }
}

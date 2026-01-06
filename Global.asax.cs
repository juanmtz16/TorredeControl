using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using TorreControl.Services;
using Unity;
using Unity.AspNet.Mvc;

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
            container.RegisterType<TorreControlService>();
            container.RegisterType<InventarioService>();
            container.RegisterType<ConfigurationService>();

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                // Ignorar propiedades null
                NullValueHandling = NullValueHandling.Ignore,

                // Formato de fechas
                DateFormatHandling = DateFormatHandling.IsoDateFormat,

                // Manejo de errores
                MissingMemberHandling = MissingMemberHandling.Ignore,

                // Case insensitive para nombres de propiedades
                ContractResolver = new CamelCasePropertyNamesContractResolver(),

                // Formateo indentado para debugging
                Formatting = Formatting.Indented
            };

            ConfigureJsonSettings();

            // Instancia logger
            Log.Logger = new LoggerConfiguration()
                //.ReadFrom.AppSettings() // Opcional
                .WriteTo.File(
                    path: @"C:\inetpub\wwwroot\TorreControl\Logs\LogTC.txt",
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    shared: true // Enable shared access for multiple processes/AppDomains if needed
                )
                .CreateLogger();

            //AreaRegistration.RegisterAllAreas();
            //RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Log an application start event
            Log.Information("Inicio de aplicación ...");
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

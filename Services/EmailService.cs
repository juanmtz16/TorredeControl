using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using TorreControl.Models;

namespace TorreControl.Services
{
    public class EmailService
    {
        public async Task<bool> SendEmail(EmailModel model)
        {
            var Environment = ConfigurationManager.AppSettings["Environment"].ToString();
            var Email = ConfigurationManager.AppSettings["EmailUsername"].ToString();
            var pass = ConfigurationManager.AppSettings["EmailPassword"].ToString();
            var port = ConfigurationManager.AppSettings["Email_Port"].ToString();
            var host = ConfigurationManager.AppSettings["Email_Host"].ToString();
            var ssl = ConfigurationManager.AppSettings["Email_EnableSsl"].ToString();

            var fromaddres = new MailAddress(Email, "GNC Torre de Control");
            var TemplatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmailTemplates\\RetrasoAsignacion.html");
            string body = File.ReadAllText(TemplatePath);

            body = body.Replace("_nopedido_", model.no_pedido);
            body = body.Replace("_ClienteName_", model.cliente);
            body = body.Replace("_Origen_", model.origen);
            body = body.Replace("_Destino_", model.destino);
            body = body.Replace("_StartDate_", model.startdate.ToString());
            body = body.Replace("_EndDate_", model.enddate.ToString());
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            var smtp = new SmtpClient
            {
                Host = host,
                Port = Convert.ToInt32(port),
                EnableSsl = Convert.ToBoolean(ssl),
                UseDefaultCredentials = false,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(fromaddres.Address, pass)
            };

            if (Environment == "Test")
            {
                //var toaddres = new MailAddress("daniel.gonzalez@daltum.mx");
                var toaddres = new MailAddress("jturrubiates@gnc.com.mx");

                using (var msg = new MailMessage(fromaddres, toaddres)
                {
                    Subject = model.motivo,
                    IsBodyHtml = true
                })
                {
                    msg.AlternateViews.Add(htmlView);
                    smtp.Send(msg);
                }
            }
            else
            {
                var toaddres = new MailAddress("torredecontrolgnc@gnc.com.mx");

                using (var msg = new MailMessage(fromaddres, toaddres)
                {
                    Subject = model.motivo,
                    IsBodyHtml = true
                })
                {
                    msg.AlternateViews.Add(htmlView);
                    smtp.Send(msg);
                }
            }
            return true;
        }
    }
}
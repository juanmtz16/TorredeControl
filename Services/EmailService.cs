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


        public async void SendErrorLogNotificationV(string bodyTemplate)
        {
            try
            {
                var Email_Name = ConfigurationManager.AppSettings["Email_Name"].ToString();
                var Email_Pass = ConfigurationManager.AppSettings["Email_Pass"].ToString();
                var Environment = ConfigurationManager.AppSettings["Environment"].ToString();
                var Email_Host = ConfigurationManager.AppSettings["Email_Host"].ToString();
                var Email_Dest_Log = ConfigurationManager.AppSettings["Email_Name_Dest_Log"].ToString();


                var Email_Port = ConfigurationManager.AppSettings["Email_Port"].ToString();
                var intEmail_Port = int.Parse(Email_Port);
                var Email_EnableSsl = ConfigurationManager.AppSettings["Email_EnableSsl"].ToString();
                var boolEmail_EnableSsl = bool.Parse(Email_EnableSsl);
                var Email_UseDefaultCredentials = ConfigurationManager.AppSettings["Email_UseDefaultCredentials"].ToString();
                var boolEmail_UseDefaultCredentials = bool.Parse(Email_UseDefaultCredentials);
                var fromAddress = new MailAddress(Email_Name, "GNC iDelivery");
                string fromPassword = Email_Pass;

                System.Net.Mail.AlternateView htmlView = System.Net.Mail.AlternateView.CreateAlternateViewFromString(bodyTemplate, null, "text/html");
                var smtp = new SmtpClient
                {
                    Host = Email_Host,
                    Port = intEmail_Port,
                    EnableSsl = boolEmail_EnableSsl,
                    UseDefaultCredentials = boolEmail_UseDefaultCredentials,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };

                var toAddress = new MailAddress(Email_Dest_Log);
                using (var msg = new MailMessage(fromAddress, toAddress)
                {
                    Subject = "Notificación GNC IDelivery",
                    IsBodyHtml = true
                })
                {
                    msg.AlternateViews.Add(htmlView);
                    smtp.Send(msg);
                }

                //}
                // return false;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    Loggs.File_errors(e.InnerException.Message, 1);
                }
                else
                {
                    Loggs.File_errors(e.Message, 1);
                }
            }
        }

        public string ErrorLogNotificationTemplate(string ExternalOrderId, string message, string innermessage)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    var TemplatePath = Path.Combine(baseDir, "EmailTemplates", "ErrorLogsTemplate.html");
                    string body = File.ReadAllText(TemplatePath);
                    body = body.Replace("_RequestId_", ExternalOrderId.ToString());
                    body = body.Replace("_Message_", message);
                    body = body.Replace("_InnerMessage_", innermessage);
                    body = body.Replace("_ActualDate_", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    return body;
                }
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    Loggs.File_errors(e.InnerException.Message, 1);
                    return "";
                }
                else
                {
                    Loggs.File_errors(e.Message, 1);
                    return "";
                }
            }
        }

    }
}
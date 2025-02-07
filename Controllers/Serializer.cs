using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using TorreControl.Models;
using TorreControl.Services;
using Orders = TorreControl.Models.Orders;

namespace TorreControl.Controllers
{
    public class Serializer
    {
        public Orders SerializeXMLtoObject(string xmlText)
        {
            try
            {
                Orders result = new Orders();
                var serializer = new XmlSerializer(typeof(Orders));
                using (TextReader reader = new StringReader(xmlText))
                {
                    result = (Orders)serializer.Deserialize(reader);
                }

                return result;
            }
            catch (Exception e)
            {
                Loggs.File_errors(e.Message, 2);
                return null;
            }
        }
    }
}
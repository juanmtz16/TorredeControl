using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Services.Carriers
{
    public class Dbsp
    {
        public static string _CarrierId = "CarrierId";
        public static string sp_getTokenRequest = "dbo.getGenericTokenRequest_sp";


        public static DataSet getDataCarrierRequest(string CarrierId)
        {
            DataSet ds = new DataSet();
            SqlServer conexion = new SqlServer();
            Dictionary<string, string> parametros = new Dictionary<string, string>();

            try
            {
                parametros.Add("@" + _CarrierId, CarrierId);

                ds = conexion.Obtener_DataSet(parametros, sp_getTokenRequest);
            }

            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }


    }


}
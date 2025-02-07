using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace TorreControl.Services
{
    public class GetData
    {
        public GetData() { }
        public SqlConnection conn = null;

        public string GetConfiguration(string Configuration)
        {
            try
            {
                string query = String.Format(@"select value from ConfigRappi where campo = '{0}'", Configuration);
                conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
                DataTable dt = new DataTable();
                SqlDataAdapter cmd = null;

                //List<Customer> customerUpdate = null;
                try
                {
                    cmd = new SqlDataAdapter(query, conn);
                    cmd.SelectCommand.CommandType = CommandType.Text;
                    conn.Open();
                    cmd.SelectCommand.ExecuteNonQuery();
                    cmd.Fill(dt);
                }
                catch (Exception ex)
                {
                    //fileError(1, ex.Message);
                    throw ex;
                }
                finally
                {
                    conn.Close();
                    conn.Dispose();
                    cmd.Dispose();
                }
                //customerUpdate = new List<Customer>();

                string result = dt.Rows[0]["value"].ToString();
                return result;
            }
            catch (Exception ex)
            {
                //fileError(2, ex.Message);
                return null;
            }
        }
    }
}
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
    public class DBHelper
    {
        public static iPickEntities GetDatabase()
        {
            var db = new iPickEntities();
            db.Configuration.LazyLoadingEnabled = false;
            return db;
        }
    }

    public class SqlServer
    {
        public SqlConnection conn = null;

        public static string DefaultConnection = "DefaultConnection";

        public SqlServer()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[DefaultConnection].ConnectionString);
        }

        public SqlServer(string ConnectionStrings)
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[ConnectionStrings].ConnectionString);
        }

        public void ExecuteNonQuery(Dictionary<string, string> parametros, string SP_Name)
        {
            SqlTransaction oTrans = null;
            SqlCommand cmd = null;
            try
            {
                cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (KeyValuePair<string, string> parameter in parametros)
                {
                    cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);

                }
                conn.Open();
                oTrans = conn.BeginTransaction();
                cmd.Transaction = oTrans;
                cmd.ExecuteNonQuery();
                oTrans.Commit();
            }
            catch (Exception ex)
            {
                oTrans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
                oTrans.Dispose();
            }
        }

        public string ExecuteScalar(Dictionary<string, string> parametros, string SP_Name)
        {
            String Value = "";
            SqlTransaction oTrans = null;
            SqlCommand cmd = null;
            try
            {
                cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (KeyValuePair<string, string> parameter in parametros)
                {
                    cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);

                }
                conn.Open();
                oTrans = conn.BeginTransaction();
                cmd.Transaction = oTrans;
                Value = cmd.ExecuteScalar().ToString();
                oTrans.Commit();
            }
            catch (Exception ex)
            {
                oTrans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
                cmd.Dispose();
                oTrans.Dispose();
            }

            return Value;
        }

        public DataSet Obtener_DataSet(Dictionary<string, string> parametros, string SP_Name)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter cmd = null;
            try
            {
                cmd = new SqlDataAdapter(SP_Name, conn);
                cmd.SelectCommand.CommandType = CommandType.StoredProcedure;
                foreach (KeyValuePair<string, string> parameter in parametros)
                {
                    cmd.SelectCommand.Parameters.AddWithValue(parameter.Key, parameter.Value);

                }
                conn.Open();
                cmd.SelectCommand.ExecuteNonQuery();
                cmd.Fill(ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
                cmd.Dispose();
            }

            return ds;
        }

        public DataSet Obtener_DataSet(string SP_Name)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter cmd = null;
            try
            {
                cmd = new SqlDataAdapter(SP_Name, conn);
                cmd.SelectCommand.CommandType = CommandType.StoredProcedure;
                conn.Open();
                cmd.SelectCommand.ExecuteNonQuery();
                cmd.Fill(ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
                cmd.Dispose();
            }

            return ds;
        }

        public DataSet Obtener_DataSetText(string SP_Name)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter cmd = null;
            try
            {
                cmd = new SqlDataAdapter(SP_Name, conn);
                cmd.SelectCommand.CommandType = CommandType.Text;
                conn.Open();
                cmd.SelectCommand.ExecuteNonQuery();
                cmd.Fill(ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
                cmd.Dispose();
            }

            return ds;
        }
    }

}
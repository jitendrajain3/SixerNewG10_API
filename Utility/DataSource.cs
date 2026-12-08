using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Utility
{
    public static class DataSource
    {
        public static string ConnectionString;

        #region "Public Methods"
        public static SqlConnection GetConnection()
        {
            SqlConnection cn = null;
            try
            {
                cn = new SqlConnection(ConnectionString);
                cn.Open();
                return cn;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                //cn.Close();
            }
        }

        public static void CloseConnection(SqlConnection cn)
        {

            if (cn != null)
            {
                if (cn.State != ConnectionState.Closed)
                {
                    cn.Close();
                }

                cn.Dispose();
            }
            
        }

        #endregion
    }
}
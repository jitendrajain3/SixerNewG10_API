using BigBossClone.Models;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public class AuthenticationServices
    {
        public static DataSet Login(LoginModel login)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetUserDetailsByUserName";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UName", login.UserName);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
            return outDS;
        }

        public static string InsertLoginDetailsAtLogin(string UserId, string Session, string IpAddress, string geoplugin_countryName, string geoplugin_region, string geoplugin_city)
        {

            SqlConnection connection = null;
            try
            {
                string rowcount = string.Empty;
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {

                    command.CommandText = "SetLoginDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@Session", Session);
                    command.Parameters.AddWithValue("@IpAddress", IpAddress);
                    command.Parameters.AddWithValue("@IpCountry", geoplugin_countryName);
                    command.Parameters.AddWithValue("@Ipregion", geoplugin_region);
                    command.Parameters.AddWithValue("@City", geoplugin_city);
                    SqlParameter outPutVal = new SqlParameter("@msg", SqlDbType.VarChar, 500);
                    outPutVal.Direction = ParameterDirection.Output;
                    command.Parameters.Add(outPutVal);
                    command.ExecuteNonQuery();
                    if (outPutVal.Value != DBNull.Value)
                    {
                        rowcount = outPutVal.Value.ToString();
                    }
                    return rowcount;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                string msg = "Scaler Error:";
                msg += ex.Message;
                throw new System.Exception(msg);

            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public static DataSet GetDemoLoginUser()
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetDemoUserDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
            return outDS;
        }
    }
}

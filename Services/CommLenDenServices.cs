using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class CommLenDenServices : ICommLenDenServices
    {
        public string SetCommLenDenReset(string MasterId, SetResetCommReqModel ResetModel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_ResetCommLenDen";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MasterId", ResetModel.MasterId);
                    command.Parameters.AddWithValue("@ReqUserType", ResetModel.ReqUserType);
                    command.Parameters.AddWithValue("@UserId", ResetModel.UserId);

                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;

                    if (Result > 0)
                    {
                        Msg = "Reset Comm Created Successfully";
                    }
                    else if (Result == -1)
                    {
                        Msg = "No commission data found";
                    }
                    else if (Result == -2)
                    {
                        Msg = "commission is zero. Reset not allowed";
                    }
                    else
                    {
                        Msg = "Something Went Wrong !";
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

            return Msg;
        }

        public DataSet GetCommLenDenForALL(string MasteId, GetCommLenDenReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_CommLenDenForALL]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Action", model.Action);
                    command.Parameters.AddWithValue("@MasterId", MasteId);
                    command.Parameters.AddWithValue("@ReqUserType", model.ReqUserType);
                    command.Parameters.AddWithValue("@UserId", model.UserId);
                    command.Parameters.AddWithValue("@SDate", model.SDate);
                    command.Parameters.AddWithValue("@EDate", model.EDate);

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

        public DataSet GetCommLenDen_History(string MasteId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetCommLenDenRpt]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId);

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

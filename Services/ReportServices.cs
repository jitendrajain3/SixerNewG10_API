using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class ReportServices : IReportServices
    {
        public DataSet GetClientReport(string MasterId, GetClientReportReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[SP_UserUpdationHistory]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Action","1");
                    command.Parameters.AddWithValue("@MasterID",MasterId);
                    command.Parameters.AddWithValue("@UserId",model.UserId);
                    command.Parameters.AddWithValue("@UpdType",model.ReportType);
                    command.Parameters.AddWithValue("@DateFrom",model.DateFrom);
                    command.Parameters.AddWithValue("@DateTo", model.DateTo);
                    command.Parameters.AddWithValue("@GetUserType", model.UserType);
                    command.Parameters.AddWithValue("@PageIndex", model.PageIndex);
                    command.Parameters.AddWithValue("@PageSize", model.PageSize);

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

        public DataSet GetClientLoginReport(string MasterId, GetClientLReportReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[Sp_UseripDetails]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@Userid", model.UserId);
                    command.Parameters.AddWithValue("@FromDate", model.DateFrom);
                    command.Parameters.AddWithValue("@ToDate", model.DateTo);
                    command.Parameters.AddWithValue("@GetUserType", model.UserType);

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
        
        public DataSet GetSiteBKLink(string PanelId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[Sp_GetBKLink]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PanelId", PanelId);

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

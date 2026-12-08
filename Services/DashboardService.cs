using BigBossClone.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class DashboardService : IDashboardService 
    {
        public DataSet GetDashboardByUserId(int UserId, string SportId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetUnBlockSport";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UId", UserId.ToString());
                    command.Parameters.AddWithValue("@SportID", SportId);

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

        public DataSet GetPanelUserList(int PanelUserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPanelUserCountList";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", PanelUserId.ToString());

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

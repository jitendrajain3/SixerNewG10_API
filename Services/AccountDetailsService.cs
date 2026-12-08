using BigBossClone.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class AccountDetailsService : IAccountDetailService
    {
        public DataSet GetAccountStatement(string UserId, string FromDate, string ToDate, string Type)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAccountStatement";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Type", Type.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());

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

        public DataSet GetAccountStatementDetails(string UserId, string Id, string Type)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAccountStatementDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Id", Id.ToString());
                    command.Parameters.AddWithValue("@Type", Type.ToString());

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

        public DataSet GetBetHistory(string UserId, string FromDate, string ToDate, string Type, string SportId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "BetHistory";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@SportId", SportId.ToString());
                    command.Parameters.AddWithValue("@Type", Type.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());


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

        public DataSet GetUnsetteledBet(string UserId, string FromDate, string ToDate, string Type)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "UnsetteledBet";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Type", Type.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());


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

        public DataSet GetProfitLossReport(string UserId, string FromDate, string ToDate)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "ProfitLossReport";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());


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

        public DataSet GetAccountStatementRpt(string UserId, string FromDate, string ToDate, string Type)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_UsrStatement";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Action", Type.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());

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

        public DataSet GetUserLedgerInfoWithSportID(string UserId, string SportID)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_MyLedger";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@SportID", SportID.ToString());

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

        public DataSet GetCasinoMatchList(string UserId, string Competition, string Date)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_LedgerCasinoMatches";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Competition", Competition.ToString());
                    command.Parameters.AddWithValue("@Date", Date.ToString());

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

        public DataSet GetLedgerMatchDetail(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_LedgerMatchDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchID", MatchId);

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

        public DataSet GetCasinoMatchDetail(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_CasinoMatchDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchID", MatchId);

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

        public DataSet GetGetUserProfitLossRpt(string UserId, string FromDate, string ToDate, string Market)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "UserProfitLoss";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@FromDate", FromDate.ToString());
                    command.Parameters.AddWithValue("@ToDate", ToDate.ToString());
                    command.Parameters.AddWithValue("@Market", Market.ToString());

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

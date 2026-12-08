using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class GamesService : IGamesService
    {
        public DataSet GetGamesDetails(int UserId, string matchStatus, string PageIndex, string PageSize, string FromDate, string ToDate)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string MStatus = "";
                if (matchStatus.ToUpper() == "INPLAY")
                    MStatus = "1";
                else if (matchStatus.ToUpper() == "COMPLETED")
                    MStatus = "0";

                string QryText = "[API_SportsDetails]";

                connection = DataSource.GetConnection();

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = QryText;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchStatus", MStatus);
                    command.Parameters.AddWithValue("@PageIndex", PageIndex.ToString());
                    command.Parameters.AddWithValue("@PageSize", PageSize.ToString());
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

        public DataSet GetOddsBetsNBook(string MasterId, string MatchId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_OddsBetsNBook]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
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

        public DataSet GetOddsBetsNBookFilter(string MasterId, GetOddsBetsNBookFilterReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetOddsBetsNBookFilter";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", model.MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserId", model.PLId);
                    command.Parameters.AddWithValue("@DLId", model.DLId);
                    command.Parameters.AddWithValue("@MDLId", model.MDLId);
                    command.Parameters.AddWithValue("@ADLId", model.ADLId);
                    command.Parameters.AddWithValue("@SBAId", model.SBAId);
                    command.Parameters.AddWithValue("@ADMId", model.ADMId);
                    command.Parameters.AddWithValue("@OwnerId", model.OwnerId);
                    command.Parameters.AddWithValue("@SOwnerId", model.SOwnerId);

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

        public DataSet GetSessionBets(string MasterId, string MatchId, string SessionId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                if (string.IsNullOrEmpty(UserId))
                    UserId = "0";

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_SessionBets]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);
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

        public DataSet GetSessionBetsNew(string MasterId, string MatchId, string SessionId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                if (string.IsNullOrEmpty(UserId))
                    UserId = "0";

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_SessionBetsNew";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);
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

        public DataSet GetSesPreBookData(int UserId, int MatchId, string SessionId, string Userid)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetSesPreBookData_UP";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MasterId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);
                    command.Parameters.AddWithValue("@UserId", Userid);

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

        public Decimal GetprofitUser(string sessionId, long userId, int r, string ClientId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            decimal Profit = 0;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "SP_SessionBook";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MasterId", userId.ToString());
                    command.Parameters.AddWithValue("@SessionId", sessionId);
                    command.Parameters.AddWithValue("@Rate", r);
                    command.Parameters.AddWithValue("@ClientId", ClientId);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                        if (outDS.Tables[0].Rows.Count > 0)
                            Profit = Convert.ToDecimal(outDS.Tables[0].Rows[0][0].ToString());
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

            return Profit;
        }

        public DataSet GetMSPMDData(string UserType, int UserId, string MatchId, string RptBy, string SessionList, string UserList)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string QryText = "";
                switch (UserType)
                {
                    case "DL":
                        QryText = "MSPMD_DLNew";
                        break;
                    case "MDL":
                        QryText = "MSPMD_MDLNew";
                        break;
                    case "ADMIN":
                        QryText = "MSPMD_ADLNew";
                        break;
                    case "SBA":
                        QryText = "MSPMD_SBANew"; 
                        break;
                    case "ADM":
                        QryText = "MSPMD_ADMNew";
                        break;
                    case "OWNER":
                        QryText = "MSPMD_OWNERNew";
                        break;
                    case "SOWNER":
                        QryText = "MSPMD_SOWNERNew";
                        break;
                }
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = QryText;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@RptBy", RptBy.ToUpper());
                    command.Parameters.AddWithValue("@SessionList", SessionList);
                    command.Parameters.AddWithValue("@UserList", UserList);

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

        public DataSet GetUserListByBetOdds(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserListByBetOdds]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetAllTypeUserListByMatchBetOdds(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetAllTypeUserListByMatchBetOdds]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetUserListByBetSession(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserListByBetSession]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetUserListByBetOddsSession(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserListByBetOddsSession]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetUserList_MSPMD(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserList_MSPMD]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetSessionListWithResult(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_SessionListWithResult]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetMatchPL(string matchId, string userId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_ProfitLossByClient_Match]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@UserId", userId);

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

        public DataSet GetSessionPL(string matchId, string userId, string sessionId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_ProfitLossByClient_Session]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@SessionId", sessionId);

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

        public DataSet SessionListByMatchNUser(string masterId, string matchId, string userId, string CompletedStatus)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_SessionListByMatchNUser]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@matchid", matchId);
                    command.Parameters.AddWithValue("@MasterId", masterId);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@CompletedStatus", CompletedStatus);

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

        public DataSet GetUserListDS(int MasterId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_AllUsersByParentId";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ParentId", MasterId);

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

        public string GetName(string Userid)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string Name = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetUserDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", Userid.ToString());

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                        if (outDS != null)
                        {
                            if (outDS.Tables.Count > 0)
                            {
                                if (outDS.Tables[0].Rows.Count > 0)
                                {
                                    Name = outDS.Tables[0].Rows[0]["Name"].ToString();
                                }
                            }
                        }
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
            return Name;
        }

        public DataSet GetSessionTotalProfit(string MasterId, string matchId, string userId, string sessionId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[Sp_SessionPlusMinus_UP]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@SessionId", sessionId);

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

        public DataSet GetTossBetsNBook(string MasterId, string MatchId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetTossBetsNBook";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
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

        public DataSet GetUserListByBetToss(int MasterId, string matchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserListByBetToss]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", matchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetCompletedFancy(string MasterId, string MatchId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string QryText = "GetCompletedFancy";
               
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = QryText;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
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

        public DataSet GetRejectedBets(string MasterId, GetOddsBetsNBookFilterReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_RejectedBets]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", model.MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserId", model.PLId);
                    command.Parameters.AddWithValue("@DLId", model.DLId);
                    command.Parameters.AddWithValue("@MDLId", model.MDLId);
                    command.Parameters.AddWithValue("@ADLId", model.ADLId);
                    command.Parameters.AddWithValue("@SBAId", model.SBAId);
                    command.Parameters.AddWithValue("@ADMId", model.ADMId);
                    command.Parameters.AddWithValue("@OwnerId", model.OwnerId);
                    command.Parameters.AddWithValue("@SOwnerId", model.SOwnerId);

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

        public DataSet GetMSPMDNewData(string MasterId, GetMSPMDNewReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_Get_MSPMDNew]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", model.MasterId);
                    command.Parameters.AddWithValue("@MatchId", model.Matchid);
                    command.Parameters.AddWithValue("@CasinoDate", model.CasinoDate);
                    command.Parameters.AddWithValue("@CasinoType", model.CasinoType);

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

        public DataSet GetClientSessionPL(string MasterId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetClientSessionPL";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@MatchId", MatchId);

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

        public DataSet GetClientPL(string MasterId, string MatchId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetClientPL";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@MatchId", MatchId);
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

        public DataSet GetUserListByMatch(int PnlUserId, GetUserListByMatchReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetUserListByMatch]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", model.MatchId);
                    command.Parameters.AddWithValue("@PanelUserId", PnlUserId);
                    command.Parameters.AddWithValue("@BetType", model.BetTypes);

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

        public DataSet GetMatchBets(string MasterId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_MatchBets]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public DataSet GetCompletedFancyTotalPL(string MasterId, string MatchId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetCompletedFancyTotalPL";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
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

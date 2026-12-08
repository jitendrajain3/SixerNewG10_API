using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BigBossClone.Services
{
    public class UserLoginService : IUserLoginService
    {
        public WalletInfo GetUserByUserId(int UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetWalletInfo";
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

            WalletInfo info = new WalletInfo();
            if (outDS != null)
            {
                if (outDS.Tables[0] != null && outDS.Tables[0].Rows.Count > 0)
                {
                    info.UserName = outDS.Tables[0].Rows[0]["UserName"].ToString();
                    info.Name = outDS.Tables[0].Rows[0]["Name"].ToString();
                    info.SessionId = outDS.Tables[0].Rows[0]["SessionId"].ToString();
                    info.Status = Convert.ToBoolean(outDS.Tables[0].Rows[0]["Status"].ToString());
                    info.Exposure = outDS.Tables[0].Rows[0]["Exposure"].ToString();
                    info.Wallet = outDS.Tables[0].Rows[0]["wallet"].ToString();
                    info.Limit = outDS.Tables[0].Rows[0]["limit"].ToString();
                    info.Credit = outDS.Tables[0].Rows[0]["credit"].ToString();
                }

                if (outDS.Tables[1] != null && outDS.Tables[1].Rows.Count > 0)
                {
                    string News = string.Join(",", outDS.Tables[1].AsEnumerable().Select(r => new { newstxt = r.Field<string>("Newstxt") }.newstxt).ToList());
                    info.News = News;
                }
                else
                {
                    info.News = "";
                }

                if (outDS.Tables[2] != null && outDS.Tables[2].Rows.Count > 0)
                {
                    info.Liability = outDS.Tables[2].Rows[0]["Liability"].ToString();
                }
            }
            return info;
        }

        public string UserLogout(string UserId, string Session)
        {
            SqlConnection connection = null;
            try
            {
                string rowcount = string.Empty;
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "SetUserLogOut";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@Session", Session);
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

        public string ChangePassword(string UserId, string SessionId, string NewSessionId, string OldPassword, string NewPassword)
        {
            SqlConnection connection = null;
            try
            {
                string rowcount = string.Empty;
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "ChangePassword";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);
                    command.Parameters.AddWithValue("@NewSessionId", NewSessionId);
                    command.Parameters.AddWithValue("@OldPassword", OldPassword);
                    command.Parameters.AddWithValue("@NewPassword", NewPassword);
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

        public string GetBetSlips(string UserId)
        {
            string BetSlips = "";
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetBetSlips";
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

            if (outDS != null)
            {
                if (outDS.Tables[0] != null && outDS.Tables[0].Rows.Count > 0)
                {
                    BetSlips = outDS.Tables[0].Rows[0]["BetSlip"].ToString();
                }
            }
            return BetSlips;
        }

        public string SetBetSlips(string UserId, string BetSlips)
        {
            SqlConnection connection = null;
            try
            {
                string rowcount = string.Empty;
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "SetBetSlips";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@BetSlip", BetSlips);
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

        public DataSet GetUserProfileInfo(int UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAPIUserDetails";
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


        public DataSet GetUserProfileInfoWithPanel(int PanelUserId, int MasterId) 
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAPIUserDetailsByPanelUser";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", MasterId);
                    command.Parameters.AddWithValue("@PanelId", PanelUserId);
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

        public DataSet GetMyCommisionInfo(string UserId, string FromDate, string Todate)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Sp_CommisionlistNew";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@fromDate", FromDate);
                    command.Parameters.AddWithValue("@todate", Todate);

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

        public DataSet GetUserBetHistoryInfo(string UserId, string Status, string action, string FromDate, string Todate)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "UserBetHistory";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@status", Status);
                    command.Parameters.AddWithValue("@action", action);
                    command.Parameters.AddWithValue("@fromdate", FromDate);
                    command.Parameters.AddWithValue("@todate", Todate);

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

        public DataSet GetUserExpo(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "UserExpo";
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

        public DataSet GetLiveBetHistoryInfo(string UserId, string FromDate, string Todate, string GameType, string Status, string Action)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "UserBetLiveHistory";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId);
                    command.Parameters.AddWithValue("@fromdate", FromDate);

                    command.Parameters.AddWithValue("@todate", Todate);
                    command.Parameters.AddWithValue("@Gametype", GameType);
                    command.Parameters.AddWithValue("@status", Status);

                    command.Parameters.AddWithValue("@action", Action);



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


        public DataSet GetMatchNotification(string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_MatchNotification";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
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

        public DataSet GetNotification()
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_Notification";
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


        public bool CheckParent(string ClientId,string MasterId)
        {
            bool IsValidChild = false;
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "APICheckParent";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientId", ClientId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                    }
                }
                if(outDS!=null)
                {
                    if (outDS.Tables.Count > 0 && outDS.Tables[0] != null && outDS.Tables[0].Rows.Count > 0)
                    {
                        IsValidChild = true;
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
            return IsValidChild;
        }

    }
}

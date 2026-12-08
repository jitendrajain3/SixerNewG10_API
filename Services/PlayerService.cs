using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class PlayerService : IPlayerService
    {
        public DataSet CheckMatchStatus(int UserId, int MatchId, string MarketId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "CheckSportAndMatchStatus";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@MarketId", MarketId);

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

        public DataSet CheckCasinoStatus(int UserId, string Competition)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "CheckCasinoStatus";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Competition", Competition);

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

        public DataSet GetDataForBet(int UserId, int MatchId, string SessionId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetDataForBet";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);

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

        public string SetFancy(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "USPFancyNew";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Rate", obj.Rate);
                    command.Parameters.AddWithValue("@Line", obj.Line);
                    command.Parameters.AddWithValue("@SessionId", obj.SessionId);
                    command.Parameters.AddWithValue("@SessionName", obj.SessionName);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@MaxLib", obj.MaxLiability);
                    command.Parameters.AddWithValue("@SessionBetCount", obj.SessionBetCount);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string CasinoSetFancy(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "CasinoUSPFancy";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@SessionId", obj.SessionId);
                    command.Parameters.AddWithValue("@Rate", obj.Rate);
                    command.Parameters.AddWithValue("@Line", obj.Line);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@RoundId", obj.RoundId);
                    command.Parameters.AddWithValue("@Competition", obj.Competition);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@SessionType", obj.SessionType);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetToss(TossObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "TOWINTOSS";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Rate", obj.Rate);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetTossRunner1(TossObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Toss_Runner1_New";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Rate", obj.Rate);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetTossRunner2(TossObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Toss_Runner2_New";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Rate", obj.Rate);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string OddsRunner1(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "ODDS_Runner1";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string OddsRunner2(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "ODDS_Runner2";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetRunner1(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "USP_Runner1";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetRunner2(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "USP_Runner2";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string SetRunner3(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "USP_Runner3";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string CasinoOddsRunner1(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Casino_ODDS_Runner1";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Team", obj.Team);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@RoundId", obj.RoundId);
                    command.Parameters.AddWithValue("@Competition", obj.Competition);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@OddsType", obj.OddsType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public string CasinoOddsRunner2(BussinessObject obj)
        {
            SqlConnection connection = null;
            string rowcount = string.Empty;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "Casino_ODDS_Runner2";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@UserId", obj.UserId);
                    command.Parameters.AddWithValue("@Team", obj.Team);
                    command.Parameters.AddWithValue("@KHAI", obj.KHAI);
                    command.Parameters.AddWithValue("@LAGAI", obj.LAGAI);
                    command.Parameters.AddWithValue("@Amount", obj.Amount);
                    command.Parameters.AddWithValue("@MatchId", obj.MatchId);
                    command.Parameters.AddWithValue("@RoundId", obj.RoundId);
                    command.Parameters.AddWithValue("@Competition", obj.Competition);
                    command.Parameters.AddWithValue("@BetType", obj.BetType);
                    command.Parameters.AddWithValue("@OddsType", obj.OddsType);
                    command.Parameters.AddWithValue("@Runner", obj.Runner);
                    command.Parameters.AddWithValue("@BetPlaceTime", obj.BetPlaceTime);
                    command.Parameters.AddWithValue("@OddsRecheckTime", obj.OddsRecheckTime);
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DataSource.CloseConnection(connection);
            }
        }

        public DataSet GetSesPreBookData(int UserId, int MatchId, string SessionId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetSesPreBookData";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId);
                    command.Parameters.AddWithValue("@SessionId", SessionId);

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

        public DataSet GetCricketTossOdds(string EventId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetTossOdds";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EventId", EventId);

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

        public DataSet GetActiveSession(string MarketId, string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetActiveSessionList";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MarketId", MarketId);
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());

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

        public DataSet GetTeenPattiOddsBets(string UserId, string RoundId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLOddsDetailsT";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", RoundId);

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

        public string CreateMatch(string EventId, string Competition)
        {
            Competition = Competition.ToUpper();
            string MatchId = "0";
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "CreateMatch";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EventId", EventId);
                    command.Parameters.AddWithValue("@Competition", Competition);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                    }
                }

                if (outDS != null)
                {
                    if (outDS.Tables.Count > 0)
                    {
                        if (outDS.Tables[0] != null)
                        {
                            if (outDS.Tables[0].Rows.Count > 0)
                            {
                                MatchId = outDS.Tables[0].Rows[0]["MatchId"].ToString();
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

            return MatchId;
        }

        public DataSet GetTossBetList(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLTossDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId.ToString());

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

        public DataSet GetOddsBetList(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLOddsDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId.ToString());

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

        public DataSet GetBookBetList(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLBookDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId.ToString());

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

        public DataSet GetSessionBetList(string UserId, string MatchId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLSessionDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@MatchId", MatchId.ToString());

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

        public DataSet GetCasinoBetList(string UserId, string RoundId, string Competition)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetPLCasinoDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@RoundId", RoundId.ToString());
                    command.Parameters.AddWithValue("@Competition", Competition.ToString());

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

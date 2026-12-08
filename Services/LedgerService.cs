using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class LedgerService : ILedgerService
    {
        public DataSet GetMyLedger(string UserId, string UserType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string QryText = "GetMyLedger";
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = QryText;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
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

        public DataSet AllClientLedger(string MasterId, string MasterUserType, string ClientUserType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string Qrytext = "";
                string Action = "";

                switch (MasterUserType)
                {
                    case "DL":
                        switch (ClientUserType)
                        {
                            case "pl":
                                Action = "1";
                                Qrytext = "ClientChipSummery";
                                break;
                            default:
                                break;
                        }
                        break;
                    case "MDL":
                        switch (ClientUserType)
                        {
                            case "pl":
                                Action = "1";
                                Qrytext = "ClientChipSummery_MDL";
                                break;
                            case "dl":
                                Action = "2";
                                Qrytext = "ClientChipSummery";
                                break;
                            default:
                                break;
                        }
                        break;
                    case "ADMIN":
                        switch (ClientUserType)
                        {
                            case "pl":
                                Action = "1";
                                Qrytext = "ClientChipSummery_ADL";
                                break;
                            case "dl":
                                Action = "2";
                                Qrytext = "ClientChipSummery_ADL";
                                break;
                            case "mdl":
                                Action = "3";
                                Qrytext = "ClientChipSummery";
                                break;
                            default:
                                break;
                        }
                        break;
                    case "SBA":
                        switch (ClientUserType)
                        {
                            case "pl":
                                Action = "1";
                                Qrytext = "ClientChipSummery_SBA";
                                break;
                            case "dl":
                                Action = "2";
                                Qrytext = "ClientChipSummery_SBA";
                                break;
                            case "mdl":
                                Action = "3";
                                Qrytext = "ClientChipSummery_SBA";
                                break;
                            case "admin":
                                Action = "4";
                                Qrytext = "ClientChipSummery";
                                break;
                            default:
                                break;
                        }
                        break;
                    case "ADM":
                        switch (ClientUserType)
                        {
                            case "pl":
                                Action = "1";
                                Qrytext = "ClientChipSummery_ADM";
                                break;
                            case "dl":
                                Action = "2";
                                Qrytext = "ClientChipSummery_ADM";
                                break;
                            case "mdl":
                                Action = "3";
                                Qrytext = "ClientChipSummery_ADM";
                                break;
                            case "admin":
                                Action = "4";
                                Qrytext = "ClientChipSummery_ADM";
                                break;
                            case "sba":
                                Action = "5";
                                Qrytext = "ClientChipSummery";
                                break;
                            default:
                                break;
                        }
                        break;
                    default:
                        break;
                }

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = Qrytext;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Action", Action);
                    command.Parameters.AddWithValue("@MasterId", MasterId.ToString());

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

        public DataSet AllClientLedgerPlusMinus(string MasterId, string UserId, string ClientUserType, string PageIndex, string PageSize)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                string Qrytext = "AllClientLedgerPlusMinus";

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = Qrytext;
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserType", ClientUserType);
                    command.Parameters.AddWithValue("@MasterId", MasterId.ToString());
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@PageIndex", PageIndex.ToString());
                    command.Parameters.AddWithValue("@PageSize", PageSize.ToString());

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

        public DataSet GetClientPlusMinus(string MasterId, GetClientLReportReqModel model)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[Sp_ClientplusminusNew]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Action", 1);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@userid", model.UserId);
                    command.Parameters.AddWithValue("@from", model.DateFrom);
                    command.Parameters.AddWithValue("@to", model.DateTo);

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

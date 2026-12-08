using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class CashTransationService : ICashTransationService
    {
        public DataSet GetUserListByUserType(int MasterId, string UserType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserListByUserType]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserType", UserType);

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

        public DataSet DebitCreditEntry_Client(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetDebitCreditEntry_Client";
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

        public int InsertDebitCreditEntry(int MasterId, DebitCreditReqModel model)
        {
            SqlConnection connection = null;
            int Result = 0;
            try
            {
                string TransType = "", Description = "", BetType = "";
                if (model.PaymentType.ToUpper() == "PAYMENT - DENA")
                {
                    TransType = "credit-CR";
                    Description = "Payment Paid";
                    BetType = "Cash";
                }
                if (model.PaymentType.ToUpper() == "RECEIPT - LENA")
                {
                    TransType = "debit-DR";
                    Description = "Payment Received";
                    BetType = "CashOut";
                }
                string MasterName = GetUserName(MasterId);

                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "ins_Wallet";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@trans_type", TransType);
                    command.Parameters.AddWithValue("@amount", model.Amount);
                    command.Parameters.AddWithValue("@UserId", model.UserId);
                    command.Parameters.AddWithValue("@Description", Description);
                    command.Parameters.AddWithValue("@BetType", BetType);
                    command.Parameters.AddWithValue("@betId", MasterId);
                    command.Parameters.AddWithValue("@session", MasterName);
                    command.Parameters.AddWithValue("@Remark", model.Remark);
                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;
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

            return Result;
        }

        private string GetUserName(int masterId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string UserName = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[GetAPIUserDetails]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", masterId);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                        if (outDS.Tables.Count > 0)
                        {
                            if (outDS.Tables[0].Rows.Count > 0)
                            {
                                UserName = outDS.Tables[0].Rows[0]["UserName"].ToString();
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

            return UserName;
        }
    }
}

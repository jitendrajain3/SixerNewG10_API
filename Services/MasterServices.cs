using BigBossClone.Utility;
using BigBossClone.ViewModels;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BigBossClone.Services
{
    public class MasterServices : IMasterServices
    {
        public DataSet GetUsersDetails(string MasterId, string UserType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserDetails]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId.ToString());
                    command.Parameters.AddWithValue("@GetUserType", UserType.ToString());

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

        public DataSet GetUsersDetailsFilterOpt(string MasterId, string UserType, string itemsPerPage, string currentPage,
            string searchString, string SortColumn, string SortDirection, string ParentId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                if (string.IsNullOrEmpty(ParentId))
                {
                    connection = DataSource.GetConnection();
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.CommandText = "[API_UserDetailsFilterOpt]";
                        command.Connection = connection;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@MasterId", MasterId.ToString());
                        command.Parameters.AddWithValue("@GetUserType", UserType.ToString());
                        command.Parameters.AddWithValue("@PageIndex", currentPage.ToString());
                        command.Parameters.AddWithValue("@PageSize", itemsPerPage.ToString());
                        command.Parameters.AddWithValue("@SearchString", searchString.ToString());
                        command.Parameters.AddWithValue("@SortColumn", SortColumn.ToString());
                        command.Parameters.AddWithValue("@SortDirection", SortDirection.ToString());

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            outDS = new DataSet();
                            da.Fill(outDS);
                        }
                    }

                }
                else
                {
                    connection = DataSource.GetConnection();
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.CommandText = "[API_DownLineUserDetailsFilterOpt]";
                        command.Connection = connection;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@MasterId", ParentId.ToString());
                        command.Parameters.AddWithValue("@PageIndex", currentPage.ToString());
                        command.Parameters.AddWithValue("@PageSize", itemsPerPage.ToString());
                        command.Parameters.AddWithValue("@SearchString", searchString.ToString());
                        command.Parameters.AddWithValue("@SortColumn", SortColumn.ToString());
                        command.Parameters.AddWithValue("@SortDirection", SortDirection.ToString());

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            outDS = new DataSet();
                            da.Fill(outDS);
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

            return outDS;
        }

        public DataSet GetUsersDetailsById(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[GetAPIUserDetails]";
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

        public CreateUserResponseModel CreateUser(CreateUserRequestModel CRmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            int WalletResult = 0;
            string Msg = "";
            CreateUserResponseModel objResponseModel = new CreateUserResponseModel();
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {

                    string Password = HelperMethods.Encrypt(CRmodel.Password);
                    string UserName = GenerateUserCode(CRmodel.UserType);

                    command.CommandText = "SP_UserInsert";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@Name", CRmodel.Name);
                    command.Parameters.AddWithValue("@UserType", CRmodel.UserType);
                    command.Parameters.AddWithValue("@wallet", CRmodel.Wallet);
                    command.Parameters.AddWithValue("@Auth", CRmodel.Auth);
                    command.Parameters.AddWithValue("@MasterId", CRmodel.MasterId);
                    command.Parameters.AddWithValue("@Commision", CRmodel.Commission);
                    command.Parameters.AddWithValue("@Exposure", "0");
                    command.Parameters.AddWithValue("@MCO", CRmodel.MCO);
                    command.Parameters.AddWithValue("@SCO", CRmodel.SCO);
                    command.Parameters.AddWithValue("@PCommision", CRmodel.PCommission);
                    command.Parameters.AddWithValue("@ShareStatus", CRmodel.ShareStatus);
                    command.Parameters.AddWithValue("@Casino_Comm", CRmodel.Casino_Comm);
                    command.Parameters.AddWithValue("@Casino_PComm", CRmodel.Casino_PComm);
                    command.Parameters.AddWithValue("@Casino_MCO", CRmodel.Casino_MCO);
                    command.Parameters.AddWithValue("@UpdatedBy", CRmodel.MasterId);
                    command.Parameters.AddWithValue("@Reference", CRmodel.Reference);
                    command.Parameters.AddWithValue("@CommType", CRmodel.CommType);
                    command.Parameters.AddWithValue("@CasinoPlayStatus", CRmodel.CasinoPlayStatus);
                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;

                    string TypeOfUser = GetTypeOfUser(CRmodel.UserType);

                    if (Result > 0)
                    {
                        string Usercode = GetUserCode(Result);
                        if (Convert.ToDecimal(CRmodel.Wallet) > 0) 
                        {
                            WalletResult = SetUserWallet(CRmodel, Result);
                        }
                        if (WalletResult == 2)
                        {
                            Msg = TypeOfUser +" "+ Usercode + " Created But Limit Exceed";
                        }
                        else
                        {
                            Msg = TypeOfUser + " " + Usercode + " Created";
                        }
                        objResponseModel.Message = Msg;
                        objResponseModel.UserName = UserName;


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

            return objResponseModel;
        }
        
        public string UpdateUser(string MasterId,UpdateUserRequestModal UPmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {


                    command.CommandText = "SP_UserUpdate";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", UPmodel.Name);
                    command.Parameters.AddWithValue("@Commision", UPmodel.Commission);
                    command.Parameters.AddWithValue("@MCO", UPmodel.MCO);
                    command.Parameters.AddWithValue("@SCO", UPmodel.SCO);
                    command.Parameters.AddWithValue("@Status", UPmodel.Status);
                    command.Parameters.AddWithValue("@id", UPmodel.UserId);
                    command.Parameters.AddWithValue("@PCommision", UPmodel.PCommission);
                    command.Parameters.AddWithValue("@ShareStatus", UPmodel.ShareStatus);
                    command.Parameters.AddWithValue("@Casino_Comm", UPmodel.Casino_Comm);
                    command.Parameters.AddWithValue("@Casino_PComm", UPmodel.Casino_PComm);
                    command.Parameters.AddWithValue("@Casino_MCO", UPmodel.Casino_MCO);
                    command.Parameters.AddWithValue("@Reference", UPmodel.Reference);
                    command.Parameters.AddWithValue("@UpdatedBy", MasterId);
                    command.Parameters.AddWithValue("@CommType", UPmodel.CommType);
                    command.Parameters.AddWithValue("@CasinoPlayStatus", UPmodel.CasinoPlayStatus);

                    command.Parameters.Add("@UpdateStatus", SqlDbType.Int);
                    command.Parameters["@UpdateStatus"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@UpdateStatus"].Value;


                    string TypeOfUser = GetTypeOfUser(GetUserType(Int32.Parse(UPmodel.UserId)));

                    if (Result > 0)
                    {
                        string Usercode = GetUserCode(Int32.Parse(UPmodel.UserId));
                        Msg = TypeOfUser + " " + Usercode + " Updated";
                    }
                    else
                    {
                        Msg = TypeOfUser + " Not Updated";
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

        public DataSet GetUserLimit(string MasterId, string UserType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserLimits]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", MasterId.ToString());
                    command.Parameters.AddWithValue("@UserType", UserType.ToString());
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

        public int UpdateUserStatus(string MasterId,string userid,string Status)
        {
            string UserIP = GetUserIP(MasterId);
            SqlConnection connection = null;
            int Result = 0;

            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserUpdate_Status]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", userid);
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserStatus", Status);
                    command.Parameters.AddWithValue("@UserIP", UserIP);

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

        public int SetCasinoPlayStatus(string MasterId,string userId, string CasioPlayStatus)
        {
            SqlConnection connection = null;
            int Result = 0;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "BlockUnblockCasinoStatus";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Status", CasioPlayStatus);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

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

        public int SetUserLimit(SetUserLimitReqModal model)
        {
            SqlConnection connection = null;
            int Result = 0;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "InsertWallet";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    string TransType = "";
                    string BetType = "";

                    if (model.LimitMode.ToUpper() == "ADD")
                    {
                        if (model.LimitType.ToUpper() == "CASH")
                            TransType = "credit";
                        else
                            TransType = "credit-B";
                        BetType = "COINTRANSFER";
                    }
                    
                    if (model.LimitMode.ToUpper() == "MINUS")
                    {
                        if (model.LimitType.ToUpper() == "CASH")
                            TransType = "debit";
                        else
                            TransType = "debit-B";
                        BetType = "SETTLEMENT";
                    }

                    command.Parameters.AddWithValue("@trans_type", TransType);
                    command.Parameters.AddWithValue("@amount", model.LimitAmount);
                    command.Parameters.AddWithValue("@UserId", model.UserId);
                    command.Parameters.AddWithValue("@Description", "Current Limit Changed");
                    command.Parameters.AddWithValue("@BetType", BetType);
                    command.Parameters.AddWithValue("@Remark", "");
                    command.Parameters.AddWithValue("@CreatedBy", model.MasterId);
                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;
                    if (Result > 0)
                    {
                        SetUserLimitHistory(model.MasterId, model.UserId, model.LimitAmount, model.LimitMode.ToUpper());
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

            return Result;
        }

        public bool checkShareCondition(string userId, string commission)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            bool RtnStatus=false;
            try
            {

                connection = DataSource.GetConnection();

                if (GetUserType(Convert.ToInt32(userId)) == "pl")
                    RtnStatus = true;
                else
                {
                    decimal MinParentShare = 0, MaxChildShare = 0,UserShare;
                    UserShare= Convert.ToDecimal(commission);

                    using (SqlCommand command = new SqlCommand())
                    {
                        command.CommandText = "[API_MinMaxShare]";
                        command.Connection = connection;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserId", userId.ToString());

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            outDS = new DataSet();
                            da.Fill(outDS);

                            if (outDS.Tables[0].Rows.Count > 0)
                            {
                                MinParentShare = Convert.ToDecimal(outDS.Tables[0].Rows[0]["MinParentShare"].ToString());
                                MaxChildShare = Convert.ToDecimal(outDS.Tables[0].Rows[0]["MaxChildShare"].ToString());
                            }
                        }
                    }

                    if (UserShare >= MaxChildShare && UserShare <= MinParentShare)
                        RtnStatus = true;
                    else
                        RtnStatus = false;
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
            return RtnStatus;
        }

        public string CheckFlatShare(string userId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string FlatShareStatus = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetFlatShareStatus]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MasterId", userId.ToString());

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);

                        if (outDS.Tables[0].Rows.Count > 0)
                        {
                            FlatShareStatus = outDS.Tables[0].Rows[0][0].ToString();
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
            return FlatShareStatus;
        }

        private int SetUserLimitHistory(string masterId, string userId, decimal limitAmount, string LimitMode)
        {
            SqlConnection connection = null;
            int Result = 0;
            try
            {

                decimal NewValue = GetUserLimitByID(userId);
                decimal Oldvalue = 0;
                if (LimitMode == "ADD")
                    Oldvalue = NewValue - limitAmount;
                else if (LimitMode == "MINUS")
                    Oldvalue = NewValue + limitAmount;


                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "InsertUser_UpdationHistory";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@OldValue", Oldvalue);
                    command.Parameters.AddWithValue("@NewValue", NewValue);
                    command.Parameters.AddWithValue("@UpdateBy", masterId);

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

        public decimal GetUserLimitByID(string userId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            decimal UserLimit = 0;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[GetWalletInfo]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", userId.ToString());

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);
                        if (outDS.Tables.Count > 0)
                        {
                            if (outDS.Tables[0].Rows.Count > 0)
                            {
                                UserLimit = Convert.ToDecimal(outDS.Tables[0].Rows[0]["wallet"].ToString());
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

            return UserLimit;
        }

        public string GetCollectionCode()
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string CollectionCode = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_CollectionCode]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);

                        if (outDS.Tables[0].Rows.Count > 0)
                        {
                            CollectionCode = outDS.Tables[0].Rows[0][0].ToString();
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
            return CollectionCode;
        }

        public DataSet GetCollectionDetails(string MasterId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_CollectionDetails]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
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

        public string SetCollectionDetails(string MasterId, CollectionInsert CRmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_CollectionInsert";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MasterID", MasterId);
                    command.Parameters.AddWithValue("@Code", CRmodel.Code);
                    command.Parameters.AddWithValue("@Name", CRmodel.Name);
                    command.Parameters.AddWithValue("@Reference", CRmodel.Reference);
                    command.Parameters.AddWithValue("@ContactNo", CRmodel.ContactNo);
                    command.Parameters.AddWithValue("@AccountNo", CRmodel.AccountNo);
                    command.Parameters.AddWithValue("@CollectionType", CRmodel.CollectionType);
                    command.Parameters.AddWithValue("@Status", "1");

                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;

                    if (Result > 0)
                    {
                        Msg = "Collection " + CRmodel.Code + " Created";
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

        public string ModifyCollectionDetails(string MasterId, CollectionUpdate UPmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_CollectionUpdate";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CollectionId", UPmodel.CollectionId);
                    command.Parameters.AddWithValue("@Reference", UPmodel.Reference);
                    command.Parameters.AddWithValue("@ContactNo", UPmodel.ContactNo);
                    command.Parameters.AddWithValue("@AccountNo", UPmodel.AccountNo);
                    command.Parameters.AddWithValue("@CollectionType", UPmodel.CollectionType);
                    command.Parameters.Add("@UpdateStatus", SqlDbType.Int);
                    command.Parameters["@UpdateStatus"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@UpdateStatus"].Value;

                    if (Result > 0)
                    {
                        string Collectioncode = GetCollectionCode(UPmodel.CollectionId);
                        Msg = "Collection " + Collectioncode + " Updated";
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

        public string ModifyCollectionStatus(string MasterId, CollectionStatusUpdate UPmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_CollectionUpdateStatus";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CollectionId", UPmodel.CollectionId);
                    command.Parameters.AddWithValue("@Status", UPmodel.Status);
                    command.Parameters.Add("@UpdateStatus", SqlDbType.Int);
                    command.Parameters["@UpdateStatus"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@UpdateStatus"].Value;

                    if (Result > 0)
                    {
                        string Collectioncode = GetCollectionCode(UPmodel.CollectionId);
                        Msg = "Collection " + Collectioncode + " Status Change";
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

        public DataSet GetCollectionDetailsById(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_CollectionDetailsID]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CollectionId", UserId.ToString());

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

        public bool ValidMasterId(int MasterId, string UserType)
        {
            bool RtnStatus = false;
            try
            {
                string MUserType = GetUserType(MasterId);
                switch (UserType)
                {
                    case "pl":
                        if (MUserType == "dl")
                            RtnStatus = true;
                        else
                            RtnStatus = false;
                        break;
                    case "dl":
                        if (MUserType == "mdl")
                            RtnStatus = true;
                        else
                            RtnStatus = false;
                        break;
                    case "mdl":
                        if (MUserType == "admin") 
                            RtnStatus = true;
                        else 
                            RtnStatus = false;
                        break;
                    case "admin":
                        if (MUserType == "sba") 
                            RtnStatus = true;
                        else 
                            RtnStatus = false;
                        break;
                    case "sba":
                        if (MUserType == "adm") 
                            RtnStatus = true;
                        else 
                            RtnStatus = false;
                        break;
                    case "adm":
                        if (MUserType == "owner")
                            RtnStatus = true;
                        else
                            RtnStatus = false;
                        break;
                    case "owner":
                        if (MUserType == "sowner")
                            RtnStatus = true;
                        else
                            RtnStatus = false;
                        break;
                    default:
                        RtnStatus = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RtnStatus;
        }

        public DataSet GetUserPartnershipDetails(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetPartnershipDetails]";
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

        public DataSet GetUserAccountOperation(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetUserUpdationHistory]";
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

        public DataSet GetBlockUnblockSportsStatus(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetBlockUnBlockSports]";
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

        public string SetBlockUnblockSportsStatus(string MasterId, SetBlockUnblockSportsReqModel CRmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_SetBlockUnBlockSports]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", CRmodel.UserId);
                    command.Parameters.AddWithValue("@Status", CRmodel.Status);
                    command.Parameters.AddWithValue("@SportId",CRmodel.SportsId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;

                    if (Result > 0)
                    {
                        Msg = "Successfully Blocked";
                    }
                    else
                    {
                        Msg = "Already Blocked !";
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

        public DataSet GetBlockUnblockMatchStatus(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetBlockUnBlockMatch]";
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

        public string SetBlockUnblockMatchStatus(string MasterId, SetBlockUnblockMatchReqModel CRmodel)
        {
            SqlConnection connection = null;
            int Result = 0;
            string Msg = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_SetBlockUnBlockMatch]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", CRmodel.UserId);
                    command.Parameters.AddWithValue("@Status", CRmodel.Status);
                    command.Parameters.AddWithValue("@MatchId", CRmodel.MatchId);
                    command.Parameters.AddWithValue("@MasterId", MasterId);

                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    Result = (int)command.Parameters["@id"].Value;

                    if (Result > 0)
                    {
                        Msg = "Successfully Blocked";
                    }
                    else
                    {
                        Msg = "Already Blocked !";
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

        public int SetUserPass(string MasterId, string userid, string EncPass)
        {
            string UserIP = GetUserIP(MasterId);
            SqlConnection connection = null;
            int Result = 0;

            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_UserUpdate_Pass]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@MasterId", MasterId);
                    command.Parameters.AddWithValue("@UserId", userid);                    
                    command.Parameters.AddWithValue("@EncPass", EncPass);
                    command.Parameters.AddWithValue("@UserIP", UserIP);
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

        public DataSet GetUserStatement(string UserId, string StatementType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[API_GetAccountStatement_Upper]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Type", StatementType.ToString());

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

        public DataSet GetUserExposure(string UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[Exposoure]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@userId", UserId.ToString());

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


        public string GetUserCode(int result)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string UserCode = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAPIUserDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", result.ToString());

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
                                    UserCode = outDS.Tables[0].Rows[0]["UserName"].ToString();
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
            return UserCode;
        }

        public string GetUserType(int UserId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string UserType = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "GetAPIUserDetails";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", UserId.ToString());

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
                                    UserType = outDS.Tables[0].Rows[0]["UserType"].ToString();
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
            return UserType;
        }

        public string GetTypeOfUser(string userType)
        {
            string TypeOfUser = "";
            switch (userType)
            {
                case "pl":
                    TypeOfUser = "Client";
                    break;
                case "dl":
                    TypeOfUser = "Agent";
                    break;
                case "mdl":
                    TypeOfUser = "SuperAgent";
                    break;
                case "admin":
                    TypeOfUser = "MasterAgent";
                    break;
                case "sba":
                    TypeOfUser = "SubAdmin";
                    break;
                case "adm":
                    TypeOfUser = "ADM";
                    break;
                default:
                    TypeOfUser = "";
                    break;
            }
            return TypeOfUser;
        }


        public string GetCollectionCode(string CollectionId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string CollectionCode = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "API_CollectionDetailsById";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CollectionId", CollectionId.ToString());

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
                                    CollectionCode = outDS.Tables[0].Rows[0]["Code"].ToString();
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
            return CollectionCode;
        }

        #region Private Methods
        private string GenerateUserCode(string userType)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string RtnData = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "getAuto";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@action", 1);
                    command.Parameters.AddWithValue("@UserType", userType);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        outDS = new DataSet();
                        da.Fill(outDS);

                        if (outDS.Tables[0].Rows.Count > 0)
                        {
                            RtnData = outDS.Tables[0].Rows[0][0].ToString();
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
            return RtnData;
        }

        private int SetUserWallet(CreateUserRequestModel cRmodel, int UserId)
        {
            SqlConnection connection = null;
            int WalletResult = 0;
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    // Insert Wallet Data
                    command.CommandText = "InsertWallet";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@trans_type", "credit");
                    command.Parameters.AddWithValue("@amount", cRmodel.Wallet);
                    command.Parameters.AddWithValue("@UserId", UserId.ToString());
                    command.Parameters.AddWithValue("@Description", "Current Limit Changed");
                    command.Parameters.AddWithValue("@BetType", "COINTRANSFER");
                    command.Parameters.AddWithValue("@Remark", "");
                    command.Parameters.AddWithValue("@CreatedBy", cRmodel.MasterId);

                    command.Parameters.Add("@id", SqlDbType.Int);
                    command.Parameters["@id"].Direction = ParameterDirection.Output;
                    command.ExecuteScalar();
                    connection.Close();
                    WalletResult = (int)command.Parameters["@id"].Value;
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
            return WalletResult;
        }

        private string GetUserIP(string masterId)
        {
            SqlConnection connection = null;
            DataSet outDS = null;
            string IPAdd = "";
            try
            {
                connection = DataSource.GetConnection();
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "[SP_GetUserIP]";
                    command.Connection = connection;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", masterId.ToString());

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
                                    IPAdd = outDS.Tables[0].Rows[0]["UserIP"].ToString();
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
            return IPAdd;
        }

        #endregion
    }
}

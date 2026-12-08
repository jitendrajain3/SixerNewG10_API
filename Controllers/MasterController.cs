using BigBossClone.Models;
using BigBossClone.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity.Infrastructure;
using BigBossClone.Services;
using Microsoft.Extensions.Logging;
using BigBossClone.JWT;
using BigBossClone.ViewModels;
using System.Text.Json;
using BigBossClone.Enums;

namespace BigBossClone.Controllers
{
    public class MasterController : BaseController
    {
        private readonly IUserLoginService _userLoginService;
        //private readonly ITokenService _tokenService;
        private readonly IMasterServices _masterService;
        private readonly ILogger<MasterController> _logger;

        public MasterController(IUserLoginService userLoginService, IMasterServices masterService, ILogger<MasterController> logger)
        {
            _userLoginService = userLoginService;
            _masterService = masterService;
            _logger = logger;
        }


        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUsersDetails")]
        public async Task<IActionResult> GetUsersDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            UserDetailsDataList userDetailsDataList = new UserDetailsDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByUserTypeRequestModel model = new GetDataByUserTypeRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByUserTypeRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.UserType))
                    {
                        var masterData = _masterService.GetUsersDetails(User.GetUserIdOfLoginUser(), model.UserType);
                        if (masterData != null)
                        {
                            if (masterData.Tables.Count > 0)
                            {
                                if (masterData.Tables[0] != null)
                                {
                                    if (masterData.Tables[0].Rows.Count > 0)
                                    {
                                        UserDetailsData objUserDetailsData = new UserDetailsData();
                                        for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                        {
                                            objUserDetailsData = new UserDetailsData();

                                            objUserDetailsData.ID = Convert.ToInt32(masterData.Tables[0].Rows[i]["UserId"].ToString());
                                            objUserDetailsData.Code = masterData.Tables[0].Rows[i]["UserName"].ToString();
                                            objUserDetailsData.Name = masterData.Tables[0].Rows[i]["Name"].ToString();
                                            objUserDetailsData.Password = HelperMethods.Decrypt(masterData.Tables[0].Rows[i]["Password"].ToString());
                                            objUserDetailsData.Limit = Convert.ToDecimal(masterData.Tables[0].Rows[i]["limit"].ToString());
                                            objUserDetailsData.MCO = Convert.ToDecimal(masterData.Tables[0].Rows[i]["MCO"].ToString());
                                            objUserDetailsData.SCO = Convert.ToDecimal(masterData.Tables[0].Rows[i]["SCO"].ToString());
                                            // objUserDetailsData.CasinoShare = masterData.Tables[0].Rows[0]["Casino_Comm"].ToString();
                                            // objUserDetailsData.CasinoCommission = masterData.Tables[0].Rows[0]["Casino_MCO"].ToString();
                                            objUserDetailsData.Status = Convert.ToBoolean(masterData.Tables[0].Rows[i]["Status"].ToString());
                                            objUserDetailsData.ParentName = masterData.Tables[0].Rows[i]["MUName"].ToString();
                                            objUserDetailsData.ParentShare = masterData.Tables[0].Rows[i]["Commision"].ToString();
                                            objUserDetailsData.MasterId = masterData.Tables[0].Rows[i]["MasterId"].ToString();
                                            objUserDetailsData.DOJ = masterData.Tables[0].Rows[i]["Date"].ToString();
                                            objUserDetailsData.CommType = masterData.Tables[0].Rows[i]["CommType"].ToString();

                                            userDetailsDataList.UserDetailsDataLists.Add(objUserDetailsData);
                                        }

                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = userDetailsDataList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUsersDetailsFilter")]
        public async Task<IActionResult> GetUsersDetailsFilter([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            UserDetailsDataListFilter userDetailsDataListFilter = new UserDetailsDataListFilter();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByUserTypeRequestModelFilter model = new GetDataByUserTypeRequestModelFilter();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByUserTypeRequestModelFilter>(data);

                    if (!string.IsNullOrEmpty(model.UserType) && !string.IsNullOrEmpty(model.itemsPerPage) && !string.IsNullOrEmpty(model.currentPage))
                    {
                        var masterDataFilter = _masterService.GetUsersDetailsFilterOpt(User.GetUserIdOfLoginUser(), model.UserType, model.itemsPerPage, model.currentPage, model.searchString, model.SortColumn, model.SortDirection, model.ParentId);
                        if (masterDataFilter != null)
                        {
                            if (masterDataFilter.Tables.Count > 0)
                            {
                                if (masterDataFilter.Tables[0] != null)
                                {
                                    if (masterDataFilter.Tables[0].Rows.Count > 0)
                                    {
                                        UserDetailsData objUserDetailsData = new UserDetailsData();
                                        for (int i = 0; i < masterDataFilter.Tables[0].Rows.Count; i++)
                                        {
                                            objUserDetailsData = new UserDetailsData();

                                            string UrlLink = "";
                                            switch (masterDataFilter.Tables[0].Rows[i]["UserType"].ToString())
                                            {
                                                case "pl":
                                                    UrlLink = "https://backuprcb98.com/";
                                                    break;
                                                case "dl":
                                                    UrlLink = "https://bakagent.rcb98.co/";
                                                    break;
                                                case "mdl":
                                                    UrlLink = "https://baksuper.rcb98.co/";
                                                    break;
                                                case "admin":
                                                    UrlLink = "http://bakmaster.rcb98.co/";
                                                    break;
                                                case "sba":
                                                    UrlLink = "https://baksub.rcb98.co/";
                                                    break;
                                                case "adm":
                                                    UrlLink = "https://bakadm.rcb98.co/";
                                                    break;
                                                case "owner":
                                                    UrlLink = "https://bakadm.rcb98.co/";
                                                    break;
                                                case "sowner":
                                                    UrlLink = "https://bakadm.rcb98.co/";
                                                    break;
                                                default:
                                                    break;

                                            }

                                            objUserDetailsData.ID = Convert.ToInt32(masterDataFilter.Tables[0].Rows[i]["UserId"].ToString());
                                            objUserDetailsData.Code = masterDataFilter.Tables[0].Rows[i]["UserName"].ToString();
                                            objUserDetailsData.Name = masterDataFilter.Tables[0].Rows[i]["Name"].ToString();
                                            objUserDetailsData.Password = HelperMethods.Decrypt(masterDataFilter.Tables[0].Rows[i]["Password"].ToString());
                                            objUserDetailsData.Status = Convert.ToBoolean(masterDataFilter.Tables[0].Rows[i]["Status"].ToString());
                                            objUserDetailsData.UserType = masterDataFilter.Tables[0].Rows[i]["UserType"].ToString();
                                            objUserDetailsData.ParentShare = masterDataFilter.Tables[0].Rows[i]["Commision"].ToString();
                                            objUserDetailsData.MCO = Convert.ToDecimal(masterDataFilter.Tables[0].Rows[i]["MCO"].ToString());
                                            objUserDetailsData.SCO = Convert.ToDecimal(masterDataFilter.Tables[0].Rows[i]["SCO"].ToString());
                                            objUserDetailsData.CasinoShare = masterDataFilter.Tables[0].Rows[0]["CasinoShare"].ToString();
                                            objUserDetailsData.CasinoCommission = masterDataFilter.Tables[0].Rows[0]["CasinoCommission"].ToString();
                                            objUserDetailsData.MasterId = masterDataFilter.Tables[0].Rows[i]["MasterId"].ToString();
                                            objUserDetailsData.ParentName = masterDataFilter.Tables[0].Rows[i]["MUName"].ToString();
                                            objUserDetailsData.LoginLink = UrlLink.ToString();
                                            objUserDetailsData.DOJ = masterDataFilter.Tables[0].Rows[i]["Date"].ToString();
                                            objUserDetailsData.CommType = masterDataFilter.Tables[0].Rows[i]["CommType"].ToString();
                                            objUserDetailsData.Limit = Convert.ToDecimal(masterDataFilter.Tables[0].Rows[i]["limit"].ToString());
                                            objUserDetailsData.Expo = masterDataFilter.Tables[0].Rows[i]["Exposure"].ToString();
                                            objUserDetailsData.ShareStatus = masterDataFilter.Tables[0].Rows[0]["ShareStatus"].ToString();
                                            objUserDetailsData.CasinoPlayStatus = masterDataFilter.Tables[0].Rows[0]["CasinoPlayStatus"].ToString();

                                            userDetailsDataListFilter.UserDetailsDataLists.Add(objUserDetailsData);
                                        }
                                    }
                                }
                                if (masterDataFilter.Tables[1] != null)
                                {
                                    if (masterDataFilter.Tables[1].Rows.Count > 0)
                                    {
                                        userDetailsDataListFilter.RecCount = masterDataFilter.Tables[1].Rows[0]["RecordCount"].ToString();
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = userDetailsDataListFilter, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUsersDetailsById")]
        public async Task<IActionResult> GetUsersDetailsById([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {

                        if (!_userLoginService.CheckParent(model.Id, User.GetUserIdOfLoginUser()))
                        {
                            response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                            return response;
                        }

                        var UsersDetails = _masterService.GetUsersDetailsById(model.Id);

                        UserDetailsDataById objuserDetailsDataById = new UserDetailsDataById();

                        if (UsersDetails != null)
                        {
                            if (UsersDetails.Tables.Count > 0)
                            {
                                if (UsersDetails.Tables[0] != null)
                                {
                                    if (UsersDetails.Tables[0].Rows.Count > 0)
                                    {
                                        objuserDetailsDataById.UserID = Convert.ToInt32(UsersDetails.Tables[0].Rows[0]["UserId"].ToString());
                                        objuserDetailsDataById.UserCode = UsersDetails.Tables[0].Rows[0]["UserName"].ToString();
                                        objuserDetailsDataById.Name = UsersDetails.Tables[0].Rows[0]["Name"].ToString();
                                        objuserDetailsDataById.Password = HelperMethods.Decrypt(UsersDetails.Tables[0].Rows[0]["Password"].ToString());
                                        objuserDetailsDataById.AgentShareOnClient = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["Commision"].ToString());
                                        objuserDetailsDataById.AgentCasinoShareOnClient = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["Casino_Comm"].ToString());
                                        objuserDetailsDataById.MCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["MCO"].ToString());
                                        objuserDetailsDataById.SCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["SCO"].ToString());
                                        objuserDetailsDataById.CasinoMCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["Casino_MCO"].ToString());
                                        objuserDetailsDataById.AgentShareStatus = Convert.ToBoolean(UsersDetails.Tables[0].Rows[0]["MShareStatus"].ToString());
                                        objuserDetailsDataById.Status = Convert.ToBoolean(UsersDetails.Tables[0].Rows[0]["Status"].ToString());
                                        objuserDetailsDataById.Reference = UsersDetails.Tables[0].Rows[0]["Reference"].ToString();
                                        objuserDetailsDataById.ShareStatus = UsersDetails.Tables[0].Rows[0]["ShareStatus"].ToString();


                                        objuserDetailsDataById.MasterId = UsersDetails.Tables[0].Rows[0]["MasterId"].ToString();
                                        objuserDetailsDataById.ParentUserName = UsersDetails.Tables[0].Rows[0]["MUserName"].ToString();
                                        objuserDetailsDataById.AgentShare = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["PCommision"].ToString());
                                        objuserDetailsDataById.AgentCasinoShare = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["Casino_PComm"].ToString());

                                        objuserDetailsDataById.DOJ = UsersDetails.Tables[0].Rows[0]["Date"].ToString();
                                        objuserDetailsDataById.CommType = UsersDetails.Tables[0].Rows[0]["CommType"].ToString();
                                        //objuserDetailsDataById.ParentMCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["MCO"].ToString());
                                        //objuserDetailsDataById.ParentSCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["SCO"].ToString());
                                        //objuserDetailsDataById.ParentCasinoMCO = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["Casino_MCO"].ToString());
                                        //objuserDetailsDataById.ParentAppCharge = Convert.ToDecimal(UsersDetails.Tables[0].Rows[0]["AppCharge"].ToString());

                                        var MasterDetails = _masterService.GetUsersDetailsById(UsersDetails.Tables[0].Rows[0]["MasterId"].ToString());
                                        if (MasterDetails != null)
                                        {
                                            if (MasterDetails.Tables.Count > 0)
                                            {
                                                if (MasterDetails.Tables[0] != null)
                                                {
                                                    if (MasterDetails.Tables[0].Rows.Count > 0)
                                                    {
                                                        //objuserDetailsDataById.MasterId = MasterDetails.Tables[0].Rows[0]["UserId"].ToString();
                                                        //objuserDetailsDataById.ParentUserName = MasterDetails.Tables[0].Rows[0]["MUserName"].ToString();
                                                        //objuserDetailsDataById.AgentShare = Convert.ToDecimal(MasterDetails.Tables[0].Rows[0]["Commision"].ToString());
                                                        //objuserDetailsDataById.AgentCasinoShare = Convert.ToDecimal(MasterDetails.Tables[0].Rows[0]["Casino_Comm"].ToString());
                                                        objuserDetailsDataById.ParentMCO = Convert.ToDecimal(MasterDetails.Tables[0].Rows[0]["MCO"].ToString());
                                                        objuserDetailsDataById.ParentSCO = Convert.ToDecimal(MasterDetails.Tables[0].Rows[0]["SCO"].ToString());
                                                        objuserDetailsDataById.ParentCasinoMCO = Convert.ToDecimal(MasterDetails.Tables[0].Rows[0]["Casino_MCO"].ToString());
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                if (UsersDetails.Tables[1] != null)
                                {
                                    if (UsersDetails.Tables[1].Rows.Count > 0)
                                    {
                                        objuserDetailsDataById.CasinoPlayStatus = Convert.ToBoolean(UsersDetails.Tables[1].Rows[0]["CasinoPlayStatus"].ToString());
                                    }
                                }
                                response = Ok(new { Data = objuserDetailsDataById, Status = ResponseStatus.Success });
                            }
                        }

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("InsertUserData")]
        public async Task<IActionResult> InsertUserData([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";
                    CreateUserRequestModel model = new CreateUserRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<CreateUserRequestModel>(data);

                    if (!_masterService.ValidMasterId(Convert.ToInt32(model.MasterId), model.UserType))
                    {
                        response = Ok(new { Message = "Invalid User Insertion....", Status = ResponseStatus.Failed });
                        return response;
                    }

                    if (!string.IsNullOrEmpty(model.Commission) &&
                        !string.IsNullOrEmpty(model.Casino_Comm))
                    {
                        if (Convert.ToDecimal(model.Commission) > 100 || Convert.ToDecimal(model.Commission) < 0)
                        {
                            response = Ok(new { Message = "The commission must be between 0 and 100.", Status = ResponseStatus.Failed });
                            return response;
                        }

                        if (Convert.ToDecimal(model.Casino_Comm) > 100 || Convert.ToDecimal(model.Casino_Comm) < 0)
                        {
                            response = Ok(new { Message = "The casino share must be between 0 and 100.", Status = ResponseStatus.Failed });
                            return response;
                        }

                        CreateUserResponseModel objResponseModel = new CreateUserResponseModel();

                        objResponseModel = _masterService.CreateUser(model);

                        response = Ok(new { Message = objResponseModel, Status = ResponseStatus.Success });
                        return response;
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("UpdateUserData")]
        public async Task<IActionResult> UpdateUserData([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";
                    UpdateUserRequestModal model = new UpdateUserRequestModal();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<UpdateUserRequestModal>(data);

                    if (!string.IsNullOrEmpty(model.Commission) &&
                        !string.IsNullOrEmpty(model.UserId))
                    {


                        if (!_masterService.checkShareCondition(model.UserId, model.Commission))
                        {
                            response = Ok(new { Message = "User Share must be Between Child And Parent Share", Status = ResponseStatus.Failed });
                            return response;
                        }

                        if (Convert.ToDecimal(model.Commission) > 100 || Convert.ToDecimal(model.Commission) < 0)
                        {
                            response = Ok(new { Message = "The commission must be between 0 and 100.", Status = ResponseStatus.Failed });
                            return response;
                        }


                        if (model.ShareStatus == "1" && _masterService.CheckFlatShare(model.UserId) != "0")
                        {
                            string Child = "", Self = "";

                            string Self_UserType = _masterService.GetUserType(Convert.ToInt32(model.UserId));
                            Self = _masterService.GetTypeOfUser(Self_UserType);
                            switch (Self_UserType)
                            {
                                case "sowner":
                                    Child = "Owner";
                                    break;
                                case "owner":
                                    Child = "ADM";
                                    break;
                                case "adm":
                                    Child = "SubAdmin";
                                    break;
                                case "sba":
                                    Child = "MasterAgent";
                                    break;
                                case "admin":
                                    Child = "SuperAgent";
                                    break;
                                case "mdl":
                                    Child = "Agent";
                                    break;
                                case "dl":
                                    Child = "Client";
                                    break;
                                default:
                                    break;
                            }

                            string Msg = "Share " + Self + " Share on All " + Child + " Not Same !";
                            response = Ok(new { Message = Msg, Status = ResponseStatus.Failed });
                            return response;
                        }

                        string ds = _masterService.UpdateUser(User.GetUserIdOfLoginUser(), model);

                        if (!string.IsNullOrEmpty(ds))
                        {
                            //int rslt = _masterService.SetCasinoPlayStatus(User.GetUserIdOfLoginUser(), model.UserId, model.CasinoPlayStatus.ToString());
                            message = ds;
                        }
                        else
                        {
                            message = "Something Went Wrong !";
                        }

                        response = Ok(new { Message = message, Status = ResponseStatus.Success });
                        return response;
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }




        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("UserStatusUpdate")]
        public async Task<IActionResult> UserStatusUpdate([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";

                    UserStatus model = new UserStatus();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<UserStatus>(data);

                    int ds = 0;
                    List<string> MsgList = new List<string>();
                    string UserStatus = (model.Status == "0") ? "InActivate" : "Activate";

                    foreach (var userid in model.UserId)
                    {
                        ds = _masterService.UpdateUserStatus(User.GetUserIdOfLoginUser(), userid, model.Status);
                        if (ds > 0)
                        {
                            string ClientCode = _masterService.GetUserCode(Convert.ToInt32(userid));
                            string UserType = _masterService.GetUserType(Convert.ToInt32(userid));
                            string TypeOfUser = _masterService.GetTypeOfUser(UserType);

                            MsgList.Add(TypeOfUser + " " + ClientCode + " " + UserStatus);
                        }
                    }

                    response = Ok(new { Message = MsgList, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserLimits")]
        public async Task<IActionResult> GetUserLimits([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            UserLimitDataList userLimitDataList = new UserLimitDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByUserTypeRequestModel model = new GetDataByUserTypeRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByUserTypeRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.UserType))
                    {
                        var masterData = _masterService.GetUserLimit(User.GetUserIdOfLoginUser(), model.UserType);
                        if (masterData != null)
                        {
                            if (masterData.Tables.Count > 0)
                            {
                                if (masterData.Tables[0] != null)
                                {
                                    if (masterData.Tables[0].Rows.Count > 0)
                                    {
                                        UserLimitData objUserLimitData = new UserLimitData();
                                        for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                        {
                                            objUserLimitData = new UserLimitData();

                                            objUserLimitData.UserId = Convert.ToInt32(masterData.Tables[0].Rows[i]["UserId"].ToString());
                                            objUserLimitData.UserName = masterData.Tables[0].Rows[i]["UserName"].ToString();
                                            objUserLimitData.Name = masterData.Tables[0].Rows[i]["Name"].ToString();
                                            objUserLimitData.Limit = Convert.ToDecimal(masterData.Tables[0].Rows[i]["Wallet"].ToString());

                                            userLimitDataList.UserLimitDataLists.Add(objUserLimitData);
                                        }
                                    }
                                    if (masterData.Tables[1].Rows.Count > 0)
                                    {
                                        userLimitDataList.MasterLimit = Convert.ToDecimal(masterData.Tables[1].Rows[0]["Wallet"].ToString());
                                        userLimitDataList.UsedLimit = Convert.ToDecimal(masterData.Tables[1].Rows[0]["ChildTotalLimit"].ToString());

                                    }
                                }
                            }

                            response = Ok(new { Data = userLimitDataList, Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }




        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetUserLimit")]
        public async Task<IActionResult> SetUserLimit([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";

                    SetUserLimitReqModal model = new SetUserLimitReqModal();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<SetUserLimitReqModal>(data);

                    int LimitResult = 0;

                    LimitResult = _masterService.SetUserLimit(model);
                    if (LimitResult == 1)
                    {
                        decimal ClientFinalLimit = _masterService.GetUserLimitByID(model.UserId);

                        string UserType = _masterService.GetUserType(Convert.ToInt32(model.UserId));

                        string TypeOfUser = _masterService.GetTypeOfUser(UserType);

                        message = TypeOfUser + " Limit Update " + ClientFinalLimit.ToString("0.0");
                        response = Ok(new { Message = message, Status = ResponseStatus.Success });
                    }
                    else if (LimitResult == 2)
                    {
                        string Parent = "", Self = "";

                        string Parent_UserType = _masterService.GetUserType(Convert.ToInt32(model.MasterId));
                        Parent = _masterService.GetTypeOfUser(Parent_UserType);

                        string Self_UserType = _masterService.GetUserType(Convert.ToInt32(model.UserId));
                        Self = _masterService.GetTypeOfUser(Self_UserType);

                        if (model.LimitMode.ToUpper() == "ADD")
                            message = "InSufficient " + Parent + " Limit";

                        if (model.LimitMode.ToUpper() == "MINUS")
                            message = "InSufficient " + Self + " Limit";

                        response = Ok(new { Message = message, Type = "0", Status = ResponseStatus.Error });
                    }
                    else
                    {
                        response = Ok(new { Message = "Something Went Wrong !", Type = "0", Status = ResponseStatus.Error });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCollectionCode")]
        public async Task<IActionResult> GetCollectionCode()
        {
            IActionResult response = Unauthorized();
            UserLimitDataList userLimitDataList = new UserLimitDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var masterData = _masterService.GetCollectionCode();
                    if (masterData != null)
                    {
                        response = Ok(new { Data = masterData, Status = ResponseStatus.Success });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }



        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCollectionDetails")]
        public async Task<IActionResult> GetCollectionDetails()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var masterData = _masterService.GetCollectionDetails(User.GetUserIdOfLoginUser());

                    CollectionDetailsList objCollectionDetailsList = new CollectionDetailsList();
                    CollectionDetails objCollectionDetails = new CollectionDetails();

                    if (masterData != null)
                    {
                        if (masterData.Tables.Count > 0)
                        {
                            if (masterData.Tables[0] != null)
                            {
                                if (masterData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                    {
                                        objCollectionDetails = new CollectionDetails();
                                        objCollectionDetails.CollectionId = masterData.Tables[0].Rows[i]["CollectionId"].ToString();
                                        objCollectionDetails.MasterId = masterData.Tables[0].Rows[i]["MasterId"].ToString();
                                        objCollectionDetails.Code = masterData.Tables[0].Rows[i]["Code"].ToString();
                                        objCollectionDetails.Name = masterData.Tables[0].Rows[i]["Name"].ToString();
                                        objCollectionDetails.Reference = masterData.Tables[0].Rows[i]["Reference"].ToString();
                                        objCollectionDetails.ContactNo = masterData.Tables[0].Rows[i]["ContactNo"].ToString();
                                        objCollectionDetails.AccountNo = masterData.Tables[0].Rows[i]["AccountNo"].ToString();
                                        objCollectionDetails.CollectionType = masterData.Tables[0].Rows[i]["CollectionType"].ToString();
                                        objCollectionDetails.Status = masterData.Tables[0].Rows[i]["Status"].ToString();

                                        objCollectionDetailsList.collectionDetails.Add(objCollectionDetails);
                                    }

                                }
                            }
                        }

                    }

                    response = Ok(new { Data = objCollectionDetailsList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetCollectionDetails")]
        public async Task<IActionResult> SetCollectionDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";
                    CollectionInsert model = new CollectionInsert();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<CollectionInsert>(data);

                    string ds = _masterService.SetCollectionDetails(User.GetUserIdOfLoginUser(), model);


                    response = Ok(new { Message = ds, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("ModifyCollectionDetails")]
        public async Task<IActionResult> ModifyCollectionDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";
                    CollectionUpdate model = new CollectionUpdate();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<CollectionUpdate>(data);


                    string ds = _masterService.ModifyCollectionDetails(User.GetUserIdOfLoginUser(), model);

                    response = Ok(new { Message = ds, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("ModifyCollectionStatus")]
        public async Task<IActionResult> ModifyCollectionStatus([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";
                    CollectionStatusUpdate model = new CollectionStatusUpdate();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<CollectionStatusUpdate>(data);


                    string ds = _masterService.ModifyCollectionStatus(User.GetUserIdOfLoginUser(), model);

                    response = Ok(new { Message = ds, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }



        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCollectionDetailsById")]
        public async Task<IActionResult> GetCollectionDetailsById([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByCollectionId model = new GetDataByCollectionId();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByCollectionId>(data);

                    if (!string.IsNullOrEmpty(model.CollectionId))
                    {

                        var CollectionDetails = _masterService.GetCollectionDetailsById(model.CollectionId);

                        CollectionDetails objCollectionDetails = new CollectionDetails();

                        if (CollectionDetails != null)
                        {
                            if (CollectionDetails.Tables.Count > 0)
                            {
                                if (CollectionDetails.Tables[0] != null)
                                {
                                    if (CollectionDetails.Tables[0].Rows.Count > 0)
                                    {
                                        objCollectionDetails.CollectionId = CollectionDetails.Tables[0].Rows[0]["CollectionId"].ToString();
                                        objCollectionDetails.MasterId = CollectionDetails.Tables[0].Rows[0]["MasterId"].ToString();
                                        objCollectionDetails.Code = CollectionDetails.Tables[0].Rows[0]["Code"].ToString();
                                        objCollectionDetails.Name = CollectionDetails.Tables[0].Rows[0]["Name"].ToString();
                                        objCollectionDetails.Reference = CollectionDetails.Tables[0].Rows[0]["Reference"].ToString();
                                        objCollectionDetails.ContactNo = CollectionDetails.Tables[0].Rows[0]["ContactNo"].ToString();
                                        objCollectionDetails.AccountNo = CollectionDetails.Tables[0].Rows[0]["AccountNo"].ToString();
                                        objCollectionDetails.CollectionType = CollectionDetails.Tables[0].Rows[0]["CollectionType"].ToString();
                                        objCollectionDetails.Status = CollectionDetails.Tables[0].Rows[0]["Status"].ToString();
                                    }
                                    response = Ok(new { Data = objCollectionDetails, Status = ResponseStatus.Success });
                                }
                            }
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Get Selected User Commission And Share Details;


        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserPartnershipDetails")]
        public async Task<IActionResult> GetUserPartnershipDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var CommNShareDetails = _masterService.GetUserPartnershipDetails(model.Id);

                        PartnershipDetailsList objPartnershipDetailsList = new PartnershipDetailsList();
                        PartnershipDetails objPartnershipDetails = new PartnershipDetails();

                        if (CommNShareDetails != null)
                        {
                            if (CommNShareDetails.Tables.Count > 0)
                            {
                                if (CommNShareDetails.Tables[0] != null)
                                {
                                    if (CommNShareDetails.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < CommNShareDetails.Tables[0].Rows.Count; i++)
                                        {
                                            objPartnershipDetails = new PartnershipDetails();
                                            objPartnershipDetails.Type = CommNShareDetails.Tables[0].Rows[i]["Type"].ToString();
                                            objPartnershipDetails.PL = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["PL"].ToString());
                                            objPartnershipDetails.DL = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["DL"].ToString());
                                            objPartnershipDetails.MDL = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["MDL"].ToString());
                                            objPartnershipDetails.ADMIN = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["ADMIN"].ToString());
                                            objPartnershipDetails.SBA = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["SBA"].ToString());
                                            objPartnershipDetails.ADM = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["ADM"].ToString());
                                            objPartnershipDetails.OWNER = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["OWNER"].ToString());
                                            objPartnershipDetails.SOWNER = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["SOWNER"].ToString());
                                            objPartnershipDetails.SUPER = decimal.Parse(CommNShareDetails.Tables[0].Rows[i]["SUPER"].ToString());

                                            objPartnershipDetailsList.partnershipDetails.Add(objPartnershipDetails);
                                        }
                                    }
                                    response = Ok(new { Data = objPartnershipDetailsList, Status = ResponseStatus.Success });
                                }
                            }
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Get Selected User Account Operations Details;

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserAccountOperation")]
        public async Task<IActionResult> GetUserAccountOperation([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var AccOperationDetails = _masterService.GetUserAccountOperation(model.Id);

                        UserUpdationHistoryDetailsList objUserUpdationHistoryDetailsList = new UserUpdationHistoryDetailsList();
                        UserUpdationHistoryDetails objUserUpdationHistoryDetails = new UserUpdationHistoryDetails();

                        if (AccOperationDetails != null)
                        {
                            if (AccOperationDetails.Tables.Count > 0)
                            {
                                if (AccOperationDetails.Tables[0] != null)
                                {
                                    if (AccOperationDetails.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < AccOperationDetails.Tables[0].Rows.Count; i++)
                                        {
                                            objUserUpdationHistoryDetails = new UserUpdationHistoryDetails();
                                            objUserUpdationHistoryDetails.Date = AccOperationDetails.Tables[0].Rows[i]["Date"].ToString();
                                            objUserUpdationHistoryDetails.Operation = AccOperationDetails.Tables[0].Rows[i]["Operations"].ToString();
                                            objUserUpdationHistoryDetails.Description = AccOperationDetails.Tables[0].Rows[i]["Description"].ToString();

                                            objUserUpdationHistoryDetailsList.userUpdationHistoryDetails.Add(objUserUpdationHistoryDetails);
                                        }
                                    }
                                    response = Ok(new { Data = objUserUpdationHistoryDetailsList, Status = ResponseStatus.Success });
                                }
                            }
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Get Block Unblock Sports

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetBlockUnblockSport")]
        public async Task<IActionResult> GetBlockUnblockSport([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var BlockUnblockSportStatus = _masterService.GetBlockUnblockSportsStatus(model.Id);

                        BlockUnblockSportsDetailsList objBlockUnblockSportsDetailsList = new BlockUnblockSportsDetailsList();
                        BlockUnblockSportsDetails objBlockUnblockSportsDetails = new BlockUnblockSportsDetails();

                        if (BlockUnblockSportStatus != null)
                        {
                            if (BlockUnblockSportStatus.Tables.Count > 0)
                            {
                                if (BlockUnblockSportStatus.Tables[0] != null)
                                {
                                    if (BlockUnblockSportStatus.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BlockUnblockSportStatus.Tables[0].Rows.Count; i++)
                                        {
                                            objBlockUnblockSportsDetails = new BlockUnblockSportsDetails();
                                            objBlockUnblockSportsDetails.SportId = BlockUnblockSportStatus.Tables[0].Rows[i]["SportId"].ToString();
                                            objBlockUnblockSportsDetails.Sport = BlockUnblockSportStatus.Tables[0].Rows[i]["Sport"].ToString();
                                            objBlockUnblockSportsDetails.Status = BlockUnblockSportStatus.Tables[0].Rows[i]["Status"].ToString();

                                            objBlockUnblockSportsDetailsList.blockUnblockSportsDetails.Add(objBlockUnblockSportsDetails);
                                        }
                                    }
                                    response = Ok(new { Data = objBlockUnblockSportsDetailsList, Status = ResponseStatus.Success });
                                }
                            }
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Set Block Unblock Sports

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetBlockUnblockSport")]
        public async Task<IActionResult> SetBlockUnblockSport([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";

                    SetBlockUnblockSportsReqModel model = new SetBlockUnblockSportsReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<SetBlockUnblockSportsReqModel>(data);

                    string ds = _masterService.SetBlockUnblockSportsStatus(User.GetUserIdOfLoginUser(), model);


                    response = Ok(new { Message = ds, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }


        // API For Get Block Unblock Sports

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetBlockUnblockMatch")]
        public async Task<IActionResult> GetBlockUnblockMatch([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var BlockUnblockMatchStatus = _masterService.GetBlockUnblockMatchStatus(model.Id);

                        BlockUnblockMatchDetailsList objBlockUnblockMatchDetailsList = new BlockUnblockMatchDetailsList();
                        BlockUnblockMatchDetails objBlockUnblockMatchDetails = new BlockUnblockMatchDetails();

                        if (BlockUnblockMatchStatus != null)
                        {
                            if (BlockUnblockMatchStatus.Tables.Count > 0)
                            {
                                if (BlockUnblockMatchStatus.Tables[0] != null)
                                {
                                    if (BlockUnblockMatchStatus.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BlockUnblockMatchStatus.Tables[0].Rows.Count; i++)
                                        {
                                            objBlockUnblockMatchDetails = new BlockUnblockMatchDetails();
                                            objBlockUnblockMatchDetails.MatchId = BlockUnblockMatchStatus.Tables[0].Rows[i]["MatchId"].ToString();
                                            objBlockUnblockMatchDetails.Match = BlockUnblockMatchStatus.Tables[0].Rows[i]["Match"].ToString();
                                            objBlockUnblockMatchDetails.Status = BlockUnblockMatchStatus.Tables[0].Rows[i]["Status"].ToString();

                                            objBlockUnblockMatchDetailsList.blockUnblockMatchDetails.Add(objBlockUnblockMatchDetails);
                                        }
                                    }
                                    response = Ok(new { Data = objBlockUnblockMatchDetailsList, Status = ResponseStatus.Success });
                                }
                            }
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Set Block Unblock Sports

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetBlockUnblockMatch")]
        public async Task<IActionResult> SetBlockUnblockMatch([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";

                    SetBlockUnblockMatchReqModel model = new SetBlockUnblockMatchReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<SetBlockUnblockMatchReqModel>(data);

                    string ds = _masterService.SetBlockUnblockMatchStatus(User.GetUserIdOfLoginUser(), model);


                    response = Ok(new { Message = ds, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }

        // API User Password Update

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetUserPassword")]
        public async Task<IActionResult> SetUserPassword([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string message = "Something Went Wrong.";

                    SetUserPassReqModel model = new SetUserPassReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<SetUserPassReqModel>(data);

                    string EncPass = HelperMethods.Encrypt(model.Password);

                    int ds = _masterService.SetUserPass(User.GetUserIdOfLoginUser(), model.UserId, EncPass);
                    if (ds > 0)
                    {
                        message = "Password Successfully Updated";
                    }

                    response = Ok(new { Message = message, Status = ResponseStatus.Success });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Error });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Error });
            }
            return response;
        }

        // API For Get Selected User Statements Details;

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserStatement")]
        public async Task<IActionResult> GetUserStatement([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetUserStatementReqModel model = new GetUserStatementReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetUserStatementReqModel>(data);

                    if (!string.IsNullOrEmpty(model.UserId) && !string.IsNullOrEmpty(model.StatementType))
                    {
                        var UserStatement = _masterService.GetUserStatement(model.UserId, model.StatementType);

                        UserStatementDetailsList objUserStatementDetailsList = new UserStatementDetailsList();
                        UserStatementDetails objUserStatementDetails = new UserStatementDetails();

                        if (UserStatement != null)
                        {
                            if (UserStatement.Tables.Count > 0)
                            {
                                if (UserStatement.Tables[0] != null)
                                {
                                    if (UserStatement.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                        {
                                            objUserStatementDetails = new UserStatementDetails();
                                            objUserStatementDetails.Date = UserStatement.Tables[0].Rows[i]["Date"].ToString();
                                            objUserStatementDetails.Type = UserStatement.Tables[0].Rows[i]["Type"].ToString();
                                            objUserStatementDetails.Description = UserStatement.Tables[0].Rows[i]["Description"].ToString();
                                            objUserStatementDetails.PrevBalance = UserStatement.Tables[0].Rows[i]["PrevBalance"].ToString();
                                            objUserStatementDetails.CR = UserStatement.Tables[0].Rows[i]["CR"].ToString();
                                            objUserStatementDetails.DR = UserStatement.Tables[0].Rows[i]["DR"].ToString();
                                            objUserStatementDetails.Comm_CR = UserStatement.Tables[0].Rows[i]["Comm_CR"].ToString();
                                            objUserStatementDetails.Comm_DR = UserStatement.Tables[0].Rows[i]["Comm_DR"].ToString();
                                            objUserStatementDetails.Balance = UserStatement.Tables[0].Rows[i]["Balance"].ToString();

                                            objUserStatementDetailsList.userStatementDetails.Add(objUserStatementDetails);
                                        }
                                    }

                                }

                                if ((UserStatement.Tables[1] != null) && (UserStatement.Tables[1].Rows.Count > 0))
                                {
                                    objUserStatementDetailsList.Total_CR = UserStatement.Tables[1].Rows[0]["Total_CR"].ToString();
                                    objUserStatementDetailsList.Total_DR = UserStatement.Tables[1].Rows[0]["Total_DR"].ToString();
                                }

                                response = Ok(new { Data = objUserStatementDetailsList, Status = ResponseStatus.Success });
                            }
                            else
                            {
                                response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                            }
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        // API For Get Selected User Exposure Details;

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserExposure")]
        public async Task<IActionResult> GetUserExposure([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var UserStatement = _masterService.GetUserExposure(model.Id);

                        UserExposureList objUserExposureList = new UserExposureList();
                        UserCricketBet objUserCricketBet = new UserCricketBet();
                        UserCasinoBets objUserCasinoBets = new UserCasinoBets();

                        if (UserStatement != null)
                        {
                            if (UserStatement.Tables.Count > 0)
                            {
                                if (UserStatement.Tables[0] != null)
                                {
                                    if (UserStatement.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                        {
                                            objUserCricketBet = new UserCricketBet();
                                            objUserCricketBet.Client = UserStatement.Tables[0].Rows[i]["Client"].ToString();
                                            objUserCricketBet.Description = UserStatement.Tables[0].Rows[i]["Description"].ToString();
                                            objUserCricketBet.Selection = UserStatement.Tables[0].Rows[i]["Selection"].ToString();
                                            objUserCricketBet.Type = UserStatement.Tables[0].Rows[i]["Type"].ToString();
                                            objUserCricketBet.Rate = UserStatement.Tables[0].Rows[i]["Rate"].ToString();
                                            objUserCricketBet.Stack = UserStatement.Tables[0].Rows[i]["Stack"].ToString();
                                            objUserCricketBet.DateCreation = UserStatement.Tables[0].Rows[i]["DateCreation"].ToString();
                                            objUserCricketBet.BetType = UserStatement.Tables[0].Rows[i]["BetType"].ToString();
                                            objUserCricketBet.Liability = UserStatement.Tables[0].Rows[i]["liability"].ToString();

                                            objUserExposureList.userCricketBet.Add(objUserCricketBet);
                                        }
                                    }
                                }

                                if (UserStatement.Tables[1] != null)
                                {
                                    if (UserStatement.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < UserStatement.Tables[1].Rows.Count; i++)
                                        {
                                            objUserCasinoBets = new UserCasinoBets();
                                            objUserCasinoBets.Date = UserStatement.Tables[1].Rows[i]["Date"].ToString();
                                            objUserCasinoBets.UserName = UserStatement.Tables[1].Rows[i]["UserName"].ToString();
                                            objUserCasinoBets.Competition = UserStatement.Tables[1].Rows[i]["Competition"].ToString();
                                            objUserCasinoBets.RoundId = UserStatement.Tables[1].Rows[i]["RoundId"].ToString();
                                            objUserCasinoBets.Rate = UserStatement.Tables[1].Rows[i]["Rate"].ToString();
                                            objUserCasinoBets.Mode = UserStatement.Tables[1].Rows[i]["Mode"].ToString();
                                            objUserCasinoBets.Player = UserStatement.Tables[1].Rows[i]["Player"].ToString();
                                            objUserCasinoBets.Stake = UserStatement.Tables[1].Rows[i]["Stake"].ToString();

                                            objUserExposureList.userCasinoBets.Add(objUserCasinoBets);
                                        }
                                    }
                                }

                                response = Ok(new { Data = objUserExposureList, Status = ResponseStatus.Success });
                            }
                            else
                            {
                                response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                            }
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


    }
}

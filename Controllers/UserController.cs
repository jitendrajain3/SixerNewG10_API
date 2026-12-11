using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Services;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUserLoginService _userService;
        private readonly ILogger<UserController> _logger;
        public UserController(IUserLoginService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var responseModel = _userService.UserLogout(User.GetUserIdOfLoginUser(), "");
                    if (responseModel == "1")
                    {
                        response = Ok(new { Message = "Logout Done", Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "Something Went Wrong", Status = ResponseStatus.Failed });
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
        [Route("GetBalance")]
        public async Task<IActionResult> GetBalance([FromBody] GetBalanceRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var userData = _userService.GetUserByUserId(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                    BalanceModel BalanceModel = new BalanceModel();

                    if (userData.SessionId == model.sessionId && userData.Status == true)
                    {
                        BalanceModel.UserName = userData.UserName;
                        BalanceModel.Name = userData.Name;
                        BalanceModel.Exposure = userData.Exposure;
                        BalanceModel.Wallet = userData.Wallet;
                        BalanceModel.Limit = userData.Limit;
                        BalanceModel.Credit = userData.Credit;
                        BalanceModel.Liability = userData.Liability;
                        BalanceModel.News = userData.News;

                        response = Ok(new { Data = BalanceModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "Please Login Again", Status = ResponseStatus.Failed });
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
        [Route("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetChangePasswordRequestModel model = new GetChangePasswordRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetChangePasswordRequestModel>(data);
                    if (!string.IsNullOrEmpty(model.SessionId) && !string.IsNullOrEmpty(model.OldPassword) && !string.IsNullOrEmpty(model.NewPassword))
                    {
                        string NewSessionId = Guid.NewGuid().ToString();
                        var responseModel = _userService.ChangePassword(User.GetUserIdOfLoginUser(), model.SessionId, NewSessionId, HelperMethods.Encrypt(model.OldPassword), HelperMethods.Encrypt(model.NewPassword));

                        if (responseModel == "1")
                        {
                            response = Ok(new { Message = "Password Changed Successfully", Status = ResponseStatus.Success });
                        }
                        else if (responseModel == "2")
                        {
                            response = Ok(new { Message = "Invalid Current Password", Status = ResponseStatus.Failed });
                        }
                        else if (responseModel == "3")
                        {
                            response = Ok(new { Message = "New Password connot be your previous password", Status = ResponseStatus.Failed });
                        }
                        else if (responseModel == "4")
                        {
                            response = Ok(new { Message = "Please Login Again", Status = ResponseStatus.Failed });
                        }
                        else
                        {
                            response = Ok(new { Message = "Something Went Wrong", Status = ResponseStatus.Failed });
                        }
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
        [Route("ChangePasswordForClient")]
        public async Task<IActionResult> ChangePasswordForClient([FromBody] GetChangePasswordRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.SessionId) && !string.IsNullOrEmpty(model.OldPassword) && !string.IsNullOrEmpty(model.NewPassword))
                    {
                        string NewSessionId = Guid.NewGuid().ToString();
                        var responseModel = _userService.ChangePassword(User.GetUserIdOfLoginUser(), model.SessionId, NewSessionId, HelperMethods.Encrypt(model.OldPassword), HelperMethods.Encrypt(model.NewPassword));

                        if (responseModel == "1")
                        {
                            response = Ok(new { Message = "Password Changed Successfully", Status = ResponseStatus.Success });
                        }
                        else if (responseModel == "2")
                        {
                            response = Ok(new { Message = "Old Password not match", Status = ResponseStatus.Failed });
                        }
                        else if (responseModel == "3")
                        {
                            response = Ok(new { Message = "New Password connot be your previous password", Status = ResponseStatus.Failed });
                        }
                        else if (responseModel == "4")
                        {
                            response = Ok(new { Message = "Please Login Again", Status = ResponseStatus.Failed });
                        }
                        else
                        {
                            response = Ok(new { Message = "Something Went Wrong", Status = ResponseStatus.Failed });
                        }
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
        [Route("GetBetSlips")]
        public async Task<IActionResult> GetBetSlips()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var responseModel = _userService.GetBetSlips(User.GetUserIdOfLoginUser());

                    if (string.IsNullOrEmpty(responseModel))
                    {
                        string BetSlips = "10,20,50,100,500,1000";
                        response = Ok(new { Message = BetSlips, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = responseModel, Status = ResponseStatus.Success });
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
        [Route("SetBetSlips")]
        public async Task<IActionResult> SetBetSlips([FromBody] GetBetSlipsRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var responseModel = _userService.SetBetSlips(User.GetUserIdOfLoginUser(), model.BetSlips);
                    if (responseModel == "1")
                    {
                        response = Ok(new { Message = "BetSlips Changed Successfully", Status = ResponseStatus.Success });
                    }

                    else
                    {
                        response = Ok(new { Message = "Something Went Wrong", Status = ResponseStatus.Failed });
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
        [Route("GetUserProfile")]
        public async Task<IActionResult> GetUserProfile()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var userData = _userService.GetUserProfileInfo(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                    UserProfileData objUserProfileData = new UserProfileData();
                    if (userData != null)
                    {
                        if (userData.Tables.Count > 0)
                        {
                            if (userData.Tables[0] != null)
                            {
                                if (userData.Tables[0].Rows.Count > 0)
                                {
                                    objUserProfileData.RateDifference = Convert.ToInt32(userData.Tables[0].Rows[0]["RateDifference"].ToString());
                                    objUserProfileData.ClientName = userData.Tables[0].Rows[0]["Name"].ToString();
                                    objUserProfileData.ClientCode = userData.Tables[0].Rows[0]["UserName"].ToString();
                                    objUserProfileData.Chips = userData.Tables[0].Rows[0]["UserLimit"].ToString();
                                    objUserProfileData.DOJ = userData.Tables[0].Rows[0]["Date"].ToString();
                                    objUserProfileData.Address = userData.Tables[0].Rows[0]["Address"].ToString();
                                    objUserProfileData.HelpLineNo = userData.Tables[0].Rows[0]["HelpLineNo"].ToString();
                                    objUserProfileData.share = userData.Tables[0].Rows[0]["Commision"].ToString();
                                    objUserProfileData.MCO = userData.Tables[0].Rows[0]["MCO"].ToString();
                                    objUserProfileData.SCO = userData.Tables[0].Rows[0]["SCO"].ToString();
                                    objUserProfileData.CasinoShare = userData.Tables[0].Rows[0]["Casino_Comm"].ToString();
                                    objUserProfileData.CasinoCommission = userData.Tables[0].Rows[0]["Casino_MCO"].ToString();
                                    objUserProfileData.ShareStatus = userData.Tables[0].Rows[0]["ShareStatus"].ToString();
                                    objUserProfileData.UserId = userData.Tables[0].Rows[0]["UserId"].ToString();
                                    objUserProfileData.SessionId = userData.Tables[0].Rows[0]["SessionId"].ToString();
                                    objUserProfileData.CompanyShare = userData.Tables[0].Rows[0]["CompanyShare"].ToString();
                                    objUserProfileData.CommType = userData.Tables[0].Rows[0]["CommType"].ToString();
                                    objUserProfileData.UserType = userData.Tables[0].Rows[0]["UserType"].ToString();
                                    response = Ok(new { Data = objUserProfileData, Status = ResponseStatus.Success });
                                }
                            }

                            if (userData.Tables[1] != null)
                            {
                                if (userData.Tables[1].Rows.Count > 0)
                                {
                                    objUserProfileData.CasinoPlayStatus = userData.Tables[1].Rows[0]["CasinoPlayStatus"].ToString();
                                }
                            }
                        }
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
        [Route("GetUserProfileByMasterId")]
        public async Task<IActionResult> GetUserProfileByMasterId([FromBody] RequestModel requestModel)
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
                    GetDataByMasterIdRequestModel model = new GetDataByMasterIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByMasterIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MasterId))
                    {

                        var userData = _userService.GetUserProfileInfo(Convert.ToInt32(model.MasterId));

                        UserProfileData objUserProfileData = new UserProfileData();
                        if (userData != null)
                        {
                            if (userData.Tables.Count > 0)
                            {
                                if (userData.Tables[0] != null)
                                {
                                    if (userData.Tables[0].Rows.Count > 0)
                                    {
                                        objUserProfileData.RateDifference = Convert.ToInt32(userData.Tables[0].Rows[0]["RateDifference"].ToString());
                                        objUserProfileData.ClientName = userData.Tables[0].Rows[0]["Name"].ToString();
                                        objUserProfileData.ClientCode = userData.Tables[0].Rows[0]["UserName"].ToString();
                                        objUserProfileData.Chips = userData.Tables[0].Rows[0]["UserLimit"].ToString();
                                        objUserProfileData.DOJ = userData.Tables[0].Rows[0]["Date"].ToString();
                                        objUserProfileData.Address = userData.Tables[0].Rows[0]["Address"].ToString();
                                        objUserProfileData.HelpLineNo = userData.Tables[0].Rows[0]["HelpLineNo"].ToString();
                                        objUserProfileData.share = userData.Tables[0].Rows[0]["Commision"].ToString();
                                        objUserProfileData.MCO = userData.Tables[0].Rows[0]["MCO"].ToString();
                                        objUserProfileData.SCO = userData.Tables[0].Rows[0]["SCO"].ToString();
                                        objUserProfileData.CasinoShare = userData.Tables[0].Rows[0]["Casino_Comm"].ToString();
                                        objUserProfileData.CasinoCommission = userData.Tables[0].Rows[0]["Casino_MCO"].ToString();
                                        objUserProfileData.ShareStatus = userData.Tables[0].Rows[0]["ShareStatus"].ToString();
                                        objUserProfileData.UserId = userData.Tables[0].Rows[0]["UserId"].ToString();
                                        objUserProfileData.SessionId = userData.Tables[0].Rows[0]["SessionId"].ToString();
                                        objUserProfileData.CompanyShare = userData.Tables[0].Rows[0]["CompanyShare"].ToString();
                                        objUserProfileData.CommType = userData.Tables[0].Rows[0]["CommType"].ToString();
                                        objUserProfileData.UserType = userData.Tables[0].Rows[0]["UserType"].ToString();

                                        response = Ok(new { Data = objUserProfileData, Status = ResponseStatus.Success });
                                    }
                                }
                            }

                            if (userData.Tables[1] != null)
                            {
                                if (userData.Tables[1].Rows.Count > 0)
                                {
                                    objUserProfileData.CasinoPlayStatus = userData.Tables[1].Rows[0]["CasinoPlayStatus"].ToString();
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

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserProfileByMasterIdWithPanelUser")]
        public async Task<IActionResult> GetUserProfileByMasterIdWithPanelUser([FromBody] RequestModel requestModel)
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
                    GetDataByMasterIdRequestModel model = new GetDataByMasterIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByMasterIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MasterId))
                    {
                        var userData = _userService.GetUserProfileInfoWithPanel(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MasterId));

                        UserProfileDataWithPanelId objUserProfileDataWithPanelId = new UserProfileDataWithPanelId();
                        if (userData != null)
                        {
                            if (userData.Tables.Count > 0)
                            {
                                if (userData.Tables[0] != null)
                                {
                                    if (userData.Tables[0].Rows.Count > 0)
                                    {
                                        objUserProfileDataWithPanelId.RateDifference = Convert.ToInt32(userData.Tables[0].Rows[0]["RateDifference"].ToString());
                                        objUserProfileDataWithPanelId.ClientName = userData.Tables[0].Rows[0]["Name"].ToString();
                                        objUserProfileDataWithPanelId.ClientCode = userData.Tables[0].Rows[0]["UserName"].ToString();
                                        objUserProfileDataWithPanelId.Chips = userData.Tables[0].Rows[0]["UserLimit"].ToString();
                                        objUserProfileDataWithPanelId.ContactNo = userData.Tables[0].Rows[0]["PhoneNo"].ToString();
                                        objUserProfileDataWithPanelId.DOJ = userData.Tables[0].Rows[0]["Date"].ToString();
                                        objUserProfileDataWithPanelId.Address = userData.Tables[0].Rows[0]["Address"].ToString();
                                        objUserProfileDataWithPanelId.HelpLineNo = userData.Tables[0].Rows[0]["HelpLineNo"].ToString();
                                        objUserProfileDataWithPanelId.share = userData.Tables[0].Rows[0]["Commision"].ToString();
                                        objUserProfileDataWithPanelId.MCO = userData.Tables[0].Rows[0]["MCO"].ToString();
                                        objUserProfileDataWithPanelId.SCO = userData.Tables[0].Rows[0]["SCO"].ToString();
                                        objUserProfileDataWithPanelId.AppCharge = userData.Tables[0].Rows[0]["AppCharge"].ToString();
                                        objUserProfileDataWithPanelId.CasinoShare = userData.Tables[0].Rows[0]["Casino_Comm"].ToString();
                                        objUserProfileDataWithPanelId.CasinoCommission = userData.Tables[0].Rows[0]["Casino_MCO"].ToString();
                                        objUserProfileDataWithPanelId.ShareStatus = userData.Tables[0].Rows[0]["ShareStatus"].ToString();
                                        objUserProfileDataWithPanelId.UserId = userData.Tables[0].Rows[0]["UserId"].ToString();
                                    }
                                }

                                if (userData.Tables[1] != null)
                                {
                                    if (userData.Tables[1].Rows.Count > 0)
                                    {
                                        objUserProfileDataWithPanelId.Panel_share = userData.Tables[1].Rows[0]["Commision"].ToString();
                                        objUserProfileDataWithPanelId.Panel_MCO = userData.Tables[1].Rows[0]["MCO"].ToString();
                                        objUserProfileDataWithPanelId.Panel_SCO = userData.Tables[1].Rows[0]["SCO"].ToString();
                                        objUserProfileDataWithPanelId.Panel_AppCharge = userData.Tables[1].Rows[0]["AppCharge"].ToString();
                                        objUserProfileDataWithPanelId.Panel_CasinoShare = userData.Tables[1].Rows[0]["Casino_Comm"].ToString();
                                        objUserProfileDataWithPanelId.Panel_CasinoCommission = userData.Tables[1].Rows[0]["Casino_MCO"].ToString();
                                        objUserProfileDataWithPanelId.Panel_ShareStatus = userData.Tables[1].Rows[0]["ShareStatus"].ToString();
                                        objUserProfileDataWithPanelId.Panel_UserId = userData.Tables[1].Rows[0]["UserId"].ToString();
                                        objUserProfileDataWithPanelId.CasinoPlayStatus = userData.Tables[1].Rows[0]["CasinoPlayStatus"].ToString();
                                    }
                                }

                                response = Ok(new { Data = objUserProfileDataWithPanelId, Status = ResponseStatus.Success });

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
        [Route("GetMyCommision")]
        public async Task<IActionResult> GetMyCommision([FromBody] GetMyCommisionRequestModel model)
        {
            IActionResult response = Unauthorized();

            MyCommisionDataList MyCommisionDataList = new MyCommisionDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var MyCommisiondata = _userService.GetMyCommisionInfo(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate);
                    if (MyCommisiondata != null)
                    {
                        if (MyCommisiondata.Tables.Count > 0)
                        {
                            if (MyCommisiondata.Tables[0] != null)
                            {
                                if (MyCommisiondata.Tables[0].Rows.Count > 0)
                                {
                                    MyCommisionData objMycommisiondata = new MyCommisionData();
                                    for (int i = 0; i < MyCommisiondata.Tables[0].Rows.Count; i++)
                                    {
                                        objMycommisiondata = new MyCommisionData();
                                        objMycommisiondata.Date = MyCommisiondata.Tables[0].Rows[i]["Date"].ToString();
                                        objMycommisiondata.MComm = MyCommisiondata.Tables[0].Rows[i]["Mcom"].ToString();
                                        objMycommisiondata.SComm = MyCommisiondata.Tables[0].Rows[i]["SCom"].ToString();
                                        objMycommisiondata.TComm = MyCommisiondata.Tables[0].Rows[i]["Tcom"].ToString();
                                        objMycommisiondata.CComm = MyCommisiondata.Tables[0].Rows[i]["Ccom"].ToString();
                                        objMycommisiondata.Name = MyCommisiondata.Tables[0].Rows[i]["Match"].ToString();
                                        MyCommisionDataList.MyCommisionDataLists.Add(objMycommisiondata);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Message = MyCommisionDataList, Status = ResponseStatus.Success });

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
        [Route("UserBetHistory")]
        public async Task<IActionResult> UserBetHistory([FromBody] GetUserBetHistoryModel model)
        {
            IActionResult response = Unauthorized();

            MyUserBetHistoryDataList MyUserBetHistoryDataList = new MyUserBetHistoryDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var MyUserbetHistory = _userService.GetUserBetHistoryInfo(User.GetUserIdOfLoginUser(), model.Status, model.Action, model.FromDate, model.ToDate);
                    if (MyUserbetHistory != null)
                    {
                        if (MyUserbetHistory.Tables.Count > 0)
                        {
                            if (MyUserbetHistory.Tables[0] != null)
                            {
                                if (MyUserbetHistory.Tables[0].Rows.Count > 0)
                                {
                                    MyUserBetHistoryData objMyUserBetHistoryData = new MyUserBetHistoryData();
                                    for (int i = 0; i < MyUserbetHistory.Tables[0].Rows.Count; i++)
                                    {
                                        objMyUserBetHistoryData = new MyUserBetHistoryData();
                                        objMyUserBetHistoryData.Client = MyUserbetHistory.Tables[0].Rows[i]["Client"].ToString();
                                        objMyUserBetHistoryData.Description = MyUserbetHistory.Tables[0].Rows[i]["Description"].ToString();
                                        objMyUserBetHistoryData.Selection = MyUserbetHistory.Tables[0].Rows[i]["Selection"].ToString();
                                        objMyUserBetHistoryData.Type = MyUserbetHistory.Tables[0].Rows[i]["Type"].ToString();
                                        objMyUserBetHistoryData.odds = MyUserbetHistory.Tables[0].Rows[i]["odds"].ToString();
                                        objMyUserBetHistoryData.Stack = MyUserbetHistory.Tables[0].Rows[i]["Stack"].ToString();
                                        objMyUserBetHistoryData.DateCreation = MyUserbetHistory.Tables[0].Rows[i]["DateCreation"].ToString();
                                        objMyUserBetHistoryData.pl = MyUserbetHistory.Tables[0].Rows[i]["pl"].ToString();
                                        objMyUserBetHistoryData.Liability = MyUserbetHistory.Tables[0].Rows[i]["liability"].ToString();
                                        objMyUserBetHistoryData.BetType = MyUserbetHistory.Tables[0].Rows[i]["BetType"].ToString();
                                        objMyUserBetHistoryData.Status = MyUserbetHistory.Tables[0].Rows[i]["Status"].ToString();
                                        MyUserBetHistoryDataList.MyUserBetHistoryDataLists.Add(objMyUserBetHistoryData);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Message = MyUserBetHistoryDataList, Status = ResponseStatus.Success });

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
        [Route("UserLiveBetHistory")]
        public async Task<IActionResult> UserLiveBetHistory([FromBody] GetLiveBetHistoryModel model)
        {
            IActionResult response = Unauthorized();

            MyLiveBetHistoryDataList MyLiveBetHistoryDataList = new MyLiveBetHistoryDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var MyUserLivebetHistory = _userService.GetLiveBetHistoryInfo(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.GameType, model.Status, model.Action);
                    if (MyUserLivebetHistory != null)
                    {
                        if (MyUserLivebetHistory.Tables.Count > 0)
                        {
                            if (MyUserLivebetHistory.Tables[0] != null)
                            {
                                if (MyUserLivebetHistory.Tables[0].Rows.Count > 0)
                                {
                                    MyLiveBetHistoryData objMyUserLiveBetHistoryData = new MyLiveBetHistoryData();
                                    for (int i = 0; i < MyUserLivebetHistory.Tables[0].Rows.Count; i++)
                                    {
                                        objMyUserLiveBetHistoryData = new MyLiveBetHistoryData();
                                        objMyUserLiveBetHistoryData.Client = MyUserLivebetHistory.Tables[0].Rows[i]["Client"].ToString();
                                        objMyUserLiveBetHistoryData.Description = MyUserLivebetHistory.Tables[0].Rows[i]["Description"].ToString();
                                        objMyUserLiveBetHistoryData.Selection = MyUserLivebetHistory.Tables[0].Rows[i]["Selection"].ToString();
                                        objMyUserLiveBetHistoryData.Type = MyUserLivebetHistory.Tables[0].Rows[i]["Type"].ToString();
                                        objMyUserLiveBetHistoryData.odds = MyUserLivebetHistory.Tables[0].Rows[i]["odds"].ToString();
                                        objMyUserLiveBetHistoryData.Stack = MyUserLivebetHistory.Tables[0].Rows[i]["Stack"].ToString();
                                        objMyUserLiveBetHistoryData.DateCreation = MyUserLivebetHistory.Tables[0].Rows[i]["DateCreation"].ToString();
                                        objMyUserLiveBetHistoryData.pl = MyUserLivebetHistory.Tables[0].Rows[i]["pl"].ToString();
                                        objMyUserLiveBetHistoryData.Liability = MyUserLivebetHistory.Tables[0].Rows[i]["liability"].ToString();
                                        objMyUserLiveBetHistoryData.BetType = MyUserLivebetHistory.Tables[0].Rows[i]["BetType"].ToString();
                                        objMyUserLiveBetHistoryData.Status = MyUserLivebetHistory.Tables[0].Rows[i]["Status"].ToString();
                                        MyLiveBetHistoryDataList.MyLiveBetHistoryDataLists.Add(objMyUserLiveBetHistoryData);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Message = MyLiveBetHistoryDataList, Status = ResponseStatus.Success });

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
        [Route("GetUserExpo")]
        public async Task<IActionResult> GetUserExpo()
        {
            IActionResult response = Unauthorized();

            MyUserBetHistoryDataList MyUserBetHistoryDataList = new MyUserBetHistoryDataList();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var MyUserbetHistory = _userService.GetUserExpo(User.GetUserIdOfLoginUser());
                    if (MyUserbetHistory != null)
                    {
                        if (MyUserbetHistory.Tables.Count > 0)
                        {
                            if (MyUserbetHistory.Tables[0] != null)
                            {
                                if (MyUserbetHistory.Tables[0].Rows.Count > 0)
                                {
                                    MyUserBetHistoryData objMyUserBetHistoryData = new MyUserBetHistoryData();
                                    for (int i = 0; i < MyUserbetHistory.Tables[0].Rows.Count; i++)
                                    {
                                        objMyUserBetHistoryData = new MyUserBetHistoryData();
                                        objMyUserBetHistoryData.Client = MyUserbetHistory.Tables[0].Rows[i]["Client"].ToString();
                                        objMyUserBetHistoryData.Description = MyUserbetHistory.Tables[0].Rows[i]["Description"].ToString();
                                        objMyUserBetHistoryData.Selection = MyUserbetHistory.Tables[0].Rows[i]["Selection"].ToString();
                                        objMyUserBetHistoryData.Type = MyUserbetHistory.Tables[0].Rows[i]["Type"].ToString();
                                        objMyUserBetHistoryData.odds = MyUserbetHistory.Tables[0].Rows[i]["odds"].ToString();
                                        objMyUserBetHistoryData.Stack = MyUserbetHistory.Tables[0].Rows[i]["Stack"].ToString();
                                        objMyUserBetHistoryData.DateCreation = MyUserbetHistory.Tables[0].Rows[i]["DateCreation"].ToString();
                                        objMyUserBetHistoryData.pl = MyUserbetHistory.Tables[0].Rows[i]["pl"].ToString();
                                        objMyUserBetHistoryData.Liability = MyUserbetHistory.Tables[0].Rows[i]["liability"].ToString();
                                        objMyUserBetHistoryData.BetType = MyUserbetHistory.Tables[0].Rows[i]["BetType"].ToString();
                                        objMyUserBetHistoryData.Status = MyUserbetHistory.Tables[0].Rows[i]["Status"].ToString();
                                        MyUserBetHistoryDataList.MyUserBetHistoryDataLists.Add(objMyUserBetHistoryData);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Message = MyUserBetHistoryDataList, Status = ResponseStatus.Success });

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
        [Route("GetMatchNotification")]
        public async Task<IActionResult> GetMatchNotification([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdRequestModel model = new GetRecByMatchIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId))
                    {

                        var UserListData = _userService.GetMatchNotification(model.MatchId);

                        MatchNotificationDataList ObjMatchNotificationDataList = new MatchNotificationDataList();
                        MatchNotificationData ObjMatchNotificationData = new MatchNotificationData();

                        if (UserListData != null)
                        {
                            if (UserListData.Tables.Count > 0)
                            {
                                if (UserListData.Tables[0] != null)
                                {
                                    if (UserListData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < UserListData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjMatchNotificationData = new MatchNotificationData();
                                            ObjMatchNotificationData.NewsId = UserListData.Tables[0].Rows[i]["NewsId"].ToString();
                                            ObjMatchNotificationData.MatchId = UserListData.Tables[0].Rows[i]["MatchId"].ToString();
                                            ObjMatchNotificationData.NewsText = UserListData.Tables[0].Rows[i]["NewsText"].ToString();
                                            ObjMatchNotificationData.Status = UserListData.Tables[0].Rows[i]["Status"].ToString();
                                            ObjMatchNotificationData.Datetime = UserListData.Tables[0].Rows[i]["Date"].ToString();

                                            ObjMatchNotificationDataList.MatchNotificationDataLists.Add(ObjMatchNotificationData);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjMatchNotificationDataList, Status = ResponseStatus.Success });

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


        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetNotification")]
        public async Task<IActionResult> GetNotification()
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
                    var UserListData = _userService.GetNotification();

                    NotificationDataList ObjNotificationDataList = new NotificationDataList();
                    NotificationData ObjNotificationData = new NotificationData();

                    if (UserListData != null)
                    {
                        if (UserListData.Tables.Count > 0)
                        {
                            if (UserListData.Tables[0] != null)
                            {
                                if (UserListData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < UserListData.Tables[0].Rows.Count; i++)
                                    {
                                        ObjNotificationData = new NotificationData();
                                        ObjNotificationData.NewsId = UserListData.Tables[0].Rows[i]["NewsId"].ToString();
                                        ObjNotificationData.News_type = UserListData.Tables[0].Rows[i]["News_type"].ToString();
                                        ObjNotificationData.NewsTxt = UserListData.Tables[0].Rows[i]["Newstxt"].ToString();
                                        ObjNotificationData.Status = UserListData.Tables[0].Rows[i]["Status"].ToString();
                                        ObjNotificationData.Date = UserListData.Tables[0].Rows[i]["Date"].ToString();

                                        ObjNotificationDataList.NotificationDataLists.Add(ObjNotificationData);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = ObjNotificationDataList, Status = ResponseStatus.Success });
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

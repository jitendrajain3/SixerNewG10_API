using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Services;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class AuthenticateController : BaseController
    {
        private readonly ILogger<AuthenticateController> _logger;

        public AuthenticateController(ILogger<AuthenticateController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                LoginModel login = new LoginModel();
                var data = ClsCrypto.Decrypt(requestModel.data);
                login = JsonSerializer.Deserialize<LoginModel>(data);

                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password)
                    && !string.IsNullOrEmpty(login.IpAddress))
                {
                    var user = await AuthenticateUser(login);
                    if (user != null)
                    {
                        if (user.Status == ResponseStatus.Success)
                        {
                            var tokenString = JWTTokenManager.GenerateJSONWebToken(user);
                            if (!string.IsNullOrEmpty(tokenString))
                            {
                                response = Ok(new { Token = tokenString, Message = "Success", Status = user.Status, Name = user.Name, UserType = user.UserType, SessionId = user.SessionId });
                            }
                            else
                            {
                                response = Ok(new { Token = "", Message = "Something Went Wrong", Status = ResponseStatus.Failed });
                            }
                        }
                        else
                        {
                            response = Ok(new { Token = "", Message = user.Message, Status = user.Status });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Unauthorized(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("LoginForClient")]
        public async Task<IActionResult> LoginForClient([FromBody] LoginModel login)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password) 
                    && !string.IsNullOrEmpty(login.IpAddress))
                {
                    var user = await AuthenticateUser(login);
                    if (user != null)
                    {
                        if (user.Status == ResponseStatus.Success)
                        {
                            var tokenString = JWTTokenManager.GenerateJSONWebToken(user);
                            if (!string.IsNullOrEmpty(tokenString))
                            {
                                response = Ok(new { Token = tokenString, Message = "Success", Status = user.Status, Name = user.Name, UserType = user.UserType, SessionId = user.SessionId });
                            }
                            else
                            {
                                response = Ok(new { Token = "", Message = "Something Went Wrong", Status = ResponseStatus.Failed });
                            }
                        }
                        else
                        {
                            response = Ok(new { Token = "", Message = user.Message, Status = user.Status });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Unauthorized(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("LoginWithDemo")]
        public async Task<IActionResult> LoginWithDemo()
        {
            IActionResult response = Unauthorized();

            LoginModel login = new LoginModel();
            try
            {
                DataSet ds = AuthenticationServices.GetDemoLoginUser();
                if (ds != null)
                {
                    if (ds.Tables[0] != null)
                    {
                        DataTable dt = ds.Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            login.UserName = dt.Rows[0]["UserName"].ToString();
                            login.Password = HelperMethods.Decrypt(dt.Rows[0]["Password"].ToString());
                            login.IpAddress = "1.1.1.1";
                        }
                        else
                        {
                            login.UserName = "";
                            login.Password = "";
                            login.IpAddress = "";
                        }
                    }
                    else
                    {
                        login.UserName = "";
                        login.Password = "";
                        login.IpAddress = "";
                    }
                }
                else
                {
                    login.UserName = "";
                    login.Password = "";
                    login.IpAddress = "";
                }


                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password) && !string.IsNullOrEmpty(login.IpAddress))
                {
                    var user = await AuthenticateUser(login);
                    if (user != null)
                    {
                        if (user.Status == ResponseStatus.Success)
                        {
                            var tokenString = JWTTokenManager.GenerateJSONWebToken(user);
                            if (!string.IsNullOrEmpty(tokenString))
                            {
                                response = Ok(new { Token = tokenString, Message = "Success", Status = user.Status, Name = user.Name, UserType = user.UserType, SessionId = user.SessionId });
                            }
                            else
                            {
                                response = Ok(new { Token = "", Message = "Something Went Wrong", Status = ResponseStatus.Failed });
                            }
                        }
                        else
                        {
                            response = Ok(new { Token = "", Message = user.Message, Status = user.Status });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Unauthorized(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        #region Private Method
        private async Task<UserModel> AuthenticateUser(LoginModel login)
        {
            UserModel user = new UserModel();
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            try
            {
                ds = AuthenticationServices.Login(login);
                if (ds != null)
                {
                    if (ds.Tables[0] != null)
                    {
                        dt = ds.Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            //if (dt.Rows[0]["UserType"].ToString() == login.UserType)
                            if(true)
                            {
                                string IsActive = dt.Rows[0]["IsActive"].ToString();
                                if (IsActive != "1")
                                {
                                    string UserName = "";
                                    switch (dt.Rows[0]["UserType"].ToString().ToUpper())
                                    {
                                        case "PL":
                                            UserName = "Client ";
                                            break;
                                        case "DL":
                                            UserName = "Agent ";
                                            break;
                                        case "MDL":
                                            UserName = "SuperAgent ";
                                            break;
                                        case "ADMIN":
                                            UserName = "Master ";
                                            break;
                                        case "SBA":
                                            UserName = "Sub ";
                                            break;
                                        case "ADM":
                                            UserName = "ADM ";
                                            break;
                                        case "OWNER":
                                            UserName = "Owner ";
                                            break;
                                        case "SOWNER":
                                            UserName = "SOwner ";
                                            break;
                                        default:
                                            UserName = dt.Rows[0]["UserType"].ToString();
                                            break;
                                    }
                                    user.Status = ResponseStatus.Failed;
                                    user.Message = UserName + "is InActive !!";
                                    return user;
                                }

                                string IsParentActive = dt.Rows[0]["IsParentActive"].ToString();
                                if (IsParentActive != "1")
                                {
                                    user.Status = ResponseStatus.Failed;
                                    user.Message = "Something went wrong please contact your upline";
                                    return user;
                                }

                                string Pass = dt.Rows[0]["Password"].ToString();
                                if (Pass == HelperMethods.Encrypt(login.Password))
                                {
                                    var wallet = dt.Rows[0]["Wallet"].ToString();
                                    var exp = dt.Rows[0]["Liability"].ToString();
                                    if (true)
                                    {
                                        string UId = dt.Rows[0]["UserId"].ToString();
                                        string UType = dt.Rows[0]["UserType"].ToString();
                                        string Name = dt.Rows[0]["Name"].ToString();
                                        string SessionId = Guid.NewGuid().ToString();

                                        //string m = AuthenticationServices.InsertLoginDetailsAtLogin(UId, SessionId, login.IpAddress, dynObj.geoplugin_countryName, dynObj.geoplugin_region, dynObj.geoplugin_city);
                                        //string m = AuthenticationServices.InsertLoginDetailsAtLogin(UId, SessionId, dynObj.geoplugin_request, dynObj.geoplugin_countryName, dynObj.geoplugin_region, dynObj.geoplugin_city);
                                        string m = AuthenticationServices.InsertLoginDetailsAtLogin(UId, SessionId, "", "", "", "");
                                        if (m == "1")
                                        {
                                            user.UserId = UId;
                                            user.UserName = login.UserName;
                                            user.Name = Name;
                                            user.UserType = UType;
                                            user.SessionId = SessionId;
                                            user.Status = ResponseStatus.Success;
                                            user.Message = "Success";
                                        }
                                    }
                                    else
                                    {
                                        user.Status = ResponseStatus.Failed;
                                        user.Message = "Limit is not available";
                                    }
                                }
                                else
                                {
                                    user.Status = ResponseStatus.Failed;
                                    user.Message = "Username or Password is incorrect !!";
                                }
                            }
                            else
                            {
                                user.Status = ResponseStatus.Failed;
                                user.Message = "Username or Password is incorrect !!";
                            }
                        }
                        else
                        {
                            user.Status = ResponseStatus.Failed;
                            user.Message = "Username or Password is incorrect !!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                user.Status = ResponseStatus.Error;
                user.Message = ex.Message.ToString();
                _logger.LogError(ex.ToString());
            }
            return user;
        }

        #endregion
    }
}

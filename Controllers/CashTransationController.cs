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
    public class CashTransationController : BaseController
    {
        private readonly ICashTransationService _cashTransactionService;
        private readonly ILogger<CashTransationController> _logger;
        public CashTransationController(ICashTransationService cashTransactionService, ILogger<CashTransationController> logger)
        {
            _cashTransactionService = cashTransactionService;
            _logger = logger;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserListByUserType")]
        public async Task<IActionResult> GetUserListByUserType([FromBody] RequestModel requestModel)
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
                    GetRecByUserTypeRequestModel model = new GetRecByUserTypeRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByUserTypeRequestModel>(data);
                    if (!string.IsNullOrEmpty(model.UserType))
                    {
                        var UserListData = _cashTransactionService.GetUserListByUserType(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.UserType.ToUpper());

                        UserList ObjUserList = new UserList();
                        UserListDetails ObjUserListDetails = new UserListDetails();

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
                                            ObjUserListDetails = new UserListDetails();
                                            ObjUserListDetails.UserId = UserListData.Tables[0].Rows[i]["UserId"].ToString();
                                            ObjUserListDetails.UserName = UserListData.Tables[0].Rows[i]["UserName"].ToString();

                                            ObjUserList.userListDetails.Add(ObjUserListDetails);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjUserList, Status = ResponseStatus.Success });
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
        [Route("GetDebitCreditEntry_Client")]
        public async Task<IActionResult> GetDebitCreditEntry_Client([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            DebitCreditplList debitCreditplLists = new DebitCreditplList();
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
                        var masterData = _cashTransactionService.DebitCreditEntry_Client(model.Id);

                        UserDetailsDataById objuserDetailsDataById = new UserDetailsDataById();

                        if (masterData != null)
                        {
                            if (masterData.Tables.Count > 0)
                            {
                                if (masterData.Tables[0] != null)
                                {
                                    if (masterData.Tables[0].Rows.Count > 0)
                                    {
                                        DebitCreditplData objDebitCreditplData = new DebitCreditplData();
                                        for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                        {
                                            objDebitCreditplData = new DebitCreditplData();
                                            objDebitCreditplData.Date = masterData.Tables[0].Rows[i]["Date"].ToString();
                                            objDebitCreditplData.Description = masterData.Tables[0].Rows[i]["Description"].ToString();
                                            objDebitCreditplData.DR = masterData.Tables[0].Rows[i]["DR"].ToString();
                                            objDebitCreditplData.CR = masterData.Tables[0].Rows[i]["CR"].ToString();
                                            objDebitCreditplData.Balance = masterData.Tables[0].Rows[i]["Balance"].ToString();
                                            objDebitCreditplData.PaymentType = masterData.Tables[0].Rows[i]["PaymentType"].ToString();
                                            objDebitCreditplData.Remark = masterData.Tables[0].Rows[i]["Remark"].ToString();
                                            objDebitCreditplData.DoneBy = masterData.Tables[0].Rows[i]["DoneBy"].ToString();
                                            debitCreditplLists.DebitCreditplLists.Add(objDebitCreditplData);
                                        }
                                    }
                                }

                                if (masterData.Tables[1] != null)
                                {
                                    if (masterData.Tables[1].Rows.Count > 0)
                                    {
                                        debitCreditplLists.RecordCount = masterData.Tables[1].Rows[0]["RecordCount"].ToString();
                                        debitCreditplLists.CR = masterData.Tables[1].Rows[0]["CR"].ToString();
                                        debitCreditplLists.DR = masterData.Tables[1].Rows[0]["DR"].ToString();
                                        debitCreditplLists.BALANCE = masterData.Tables[1].Rows[0]["BALANCE"].ToString();
                                    }
                                }

                                response = Ok(new { Data = debitCreditplLists, Status = ResponseStatus.Success });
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
        [Route("SetDebitCreditEntry")]
        public async Task<IActionResult> SetDebitCreditEntry([FromBody] RequestModel requestModel)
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
                    DebitCreditReqModel model = new DebitCreditReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<DebitCreditReqModel>(data);

                    int DCEntryStatus = _cashTransactionService.InsertDebitCreditEntry(Convert.ToInt32(User.GetUserIdOfLoginUser()), model);
                    if (DCEntryStatus > 0)
                    {
                        message = "Receipt Payment created Successfully";
                        response = Ok(new { Message = message, Status = ResponseStatus.Success });
                    }
                    else
                        response = Ok(new { Message = "Something Went Wrong !", Type = "0", Status = ResponseStatus.Error });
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
    }
}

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
using System.Data;

namespace BigBossClone.Controllers
{
    public class ReportController : BaseController
    {
        private readonly IReportServices _reportService;
        private readonly ILogger<ReportController> _logger;

        public ReportController(IReportServices reportService, ILogger<ReportController> logger)
        {
            _reportService = reportService;
            _logger = logger;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetClientReport")]
        public async Task<IActionResult> GetClientReport([FromBody] RequestModel requestModel)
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
                    GetClientReportReqModel model = new GetClientReportReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetClientReportReqModel>(data);

                    var CRData = _reportService.GetClientReport(User.GetUserIdOfLoginUser(), model);

                    ClientReportList objClientReportList = new ClientReportList();
                    ClientReportDetails objClientReportDetails = new ClientReportDetails();

                    if (CRData != null)
                    {
                        if (CRData.Tables.Count > 0)
                        {
                            if (CRData.Tables[0] != null)
                            {
                                if (CRData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < CRData.Tables[0].Rows.Count; i++)
                                    {
                                        objClientReportDetails = new ClientReportDetails();
                                        objClientReportDetails.UserName = CRData.Tables[0].Rows[i]["UserName"].ToString();
                                        objClientReportDetails.Type = CRData.Tables[0].Rows[i]["Type"].ToString();
                                        objClientReportDetails.OldValue = CRData.Tables[0].Rows[i]["OldValue"].ToString();
                                        objClientReportDetails.NewValue = CRData.Tables[0].Rows[i]["NewValue"].ToString();
                                        objClientReportDetails.UpdatedBy = CRData.Tables[0].Rows[i]["DoneBy"].ToString();
                                        objClientReportDetails.Date = CRData.Tables[0].Rows[i]["UpdateOn"].ToString();
                                        objClientReportDetails.UserIP = CRData.Tables[0].Rows[i]["UserIP"].ToString();

                                        objClientReportList.clientReportDetails.Add(objClientReportDetails);
                                    }
                                }
                            }

                            if (CRData.Tables[1] != null)
                            {
                                if (CRData.Tables[1].Rows.Count > 0)
                                {
                                    objClientReportList.TotalRecords = CRData.Tables[1].Rows[0]["TotalRecords"].ToString();
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objClientReportList, Status = ResponseStatus.Success });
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
        [Route("GetClientLoginReport")]
        public async Task<IActionResult> GetClientLoginReport([FromBody] RequestModel requestModel)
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
                    GetClientLReportReqModel model = new GetClientLReportReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetClientLReportReqModel>(data);

                    var CLRData = _reportService.GetClientLoginReport(User.GetUserIdOfLoginUser(), model);

                    ClientLoginReportList objClientReportList = new ClientLoginReportList();
                    ClientLoginReportDetails objClientLoginReportDetails = new ClientLoginReportDetails();

                    if (CLRData != null)
                    {
                        if (CLRData.Tables.Count > 0)
                        {
                            if (CLRData.Tables[0] != null)
                            {
                                if (CLRData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < CLRData.Tables[0].Rows.Count; i++)
                                    {
                                        objClientLoginReportDetails = new ClientLoginReportDetails();
                                        objClientLoginReportDetails.UserName = CLRData.Tables[0].Rows[i]["UserName"].ToString();
                                        objClientLoginReportDetails.Name = CLRData.Tables[0].Rows[i]["Name"].ToString();
                                        objClientLoginReportDetails.IPAddress = CLRData.Tables[0].Rows[i]["UserIP"].ToString();
                                        objClientLoginReportDetails.Date = CLRData.Tables[0].Rows[i]["LoginTime"].ToString();
                                        objClientLoginReportDetails.LastActivity = CLRData.Tables[0].Rows[i]["LoginTime"].ToString();

                                        objClientReportList.clientLoginReportDetails.Add(objClientLoginReportDetails);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objClientReportList, Status = ResponseStatus.Success });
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
        [Route("GetBKLink")]
        public async Task<IActionResult> GetBKLink()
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
                    var masterData = _reportService.GetSiteBKLink(User.GetUserTypeOfLoginUser().ToUpper());
                    if (masterData != null)
                    {
                        string res = masterData.Tables[0].Rows[0]["PanelBKUrl"].ToString();
                        response = Ok(new { Data = res, Status = ResponseStatus.Success });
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

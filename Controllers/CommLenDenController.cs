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
using System.Linq;

namespace BigBossClone.Controllers
{
    public class CommLenDenController : BaseController
    {
        private readonly ICommLenDenServices _commLenDenService;
        private readonly ILogger<CommLenDenController> _logger;
        public CommLenDenController(ICommLenDenServices commLenDenService, ILogger<CommLenDenController> logger)
        {
            _commLenDenService = commLenDenService;
            _logger = logger;
        }
        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SetCommLenDenReset")]
        public async Task<IActionResult> SetCommLenDenReset([FromBody] RequestModel requestModel)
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
                    SetResetCommReqModel model = new SetResetCommReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<SetResetCommReqModel>(data);

                    string ds = _commLenDenService.SetCommLenDenReset(User.GetUserIdOfLoginUser(), model);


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
        [Route("GetCommLenDenForALL")]
        public async Task<IActionResult> GetCommLenDenForALL([FromBody] RequestModel requestModel)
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
                    GetCommLenDenReqModel model = new GetCommLenDenReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCommLenDenReqModel>(data);

                    var ReportData = _commLenDenService.GetCommLenDenForALL(User.GetUserIdOfLoginUser(), model);

                    CommLenDenDetailsList objCommLenDenDetailsList = new CommLenDenDetailsList();
                    CommLenDenDetails objCommLenDenDetails = new CommLenDenDetails();

                    if (ReportData != null)
                    {

                        if (ReportData.Tables.Count > 0 && ReportData.Tables[0] != null && ReportData.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ReportData.Tables[0].Rows)
                            {
                                objCommLenDenDetails = new CommLenDenDetails();

                                objCommLenDenDetails.ClientId = row["ClientId"].ToString();
                                objCommLenDenDetails.ClientName = row["CName"].ToString();
                                objCommLenDenDetails.MCO = row["MCO"].ToString();
                                objCommLenDenDetails.SCO = row["SCO"].ToString();
                                objCommLenDenDetails.CasinoMCO = row["Casino_MCO"].ToString();
                                objCommLenDenDetails.ComTotal = row["COMTOTAL1"].ToString();
                                objCommLenDenDetails.MCOP = row["MCOP"].ToString();
                                objCommLenDenDetails.SCOP = row["SCOP"].ToString();
                                objCommLenDenDetails.CasinoMCOP = row["Casino_MCOP"].ToString();
                                objCommLenDenDetails.ComTotalP = row["COMTOTAL"].ToString();
                                objCommLenDenDetails.Date = row["Date"].ToString();
                                objCommLenDenDetails.Match = row["Match"].ToString();

                                objCommLenDenDetailsList.commLenDenDetails.Add(objCommLenDenDetails);
                            }

                            objCommLenDenDetailsList.TotalMCO = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.MCO)).ToString(); 
                            objCommLenDenDetailsList.TotalSCO = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.SCO)).ToString(); 
                            objCommLenDenDetailsList.TotalCasinoMCO = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.CasinoMCO)).ToString(); 
                            objCommLenDenDetailsList.TotalComm = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.ComTotal)).ToString(); 
                            objCommLenDenDetailsList.TotalMCOP = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.MCOP)).ToString(); 
                            objCommLenDenDetailsList.TotalSCOP = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.SCOP)).ToString(); 
                            objCommLenDenDetailsList.TotalCasinoMCOP = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.CasinoMCOP)).ToString(); 
                            objCommLenDenDetailsList.TotalCommP = objCommLenDenDetailsList.commLenDenDetails.Sum(x => Convert.ToDecimal(x.ComTotalP)).ToString();
                        }
                    }
                    response = Ok(new { Data = objCommLenDenDetailsList, Status = ResponseStatus.Success });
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
        [Route("GetCommLenDen_History")]
        public async Task<IActionResult> GetCommLenDen_History([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM")
                {
                    GetCommLenDenHistoryReqModel model = new GetCommLenDenHistoryReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCommLenDenHistoryReqModel>(data);

                    var ReportData = _commLenDenService.GetCommLenDen_History(User.GetUserIdOfLoginUser(), model.UserId);

                    CommLenDenHistoryList objCommLenDenHistoryList = new CommLenDenHistoryList();
                    CommLenDenHistory objCommLenDenHistory = new CommLenDenHistory();

                    if (ReportData != null)
                    {
                        if (ReportData.Tables.Count > 0)
                        {
                            if (ReportData.Tables[0] != null)
                            {
                                if (ReportData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < ReportData.Tables[0].Rows.Count; i++)
                                    {
                                        objCommLenDenHistory = new CommLenDenHistory();
                                        objCommLenDenHistory.UserId = ReportData.Tables[0].Rows[i]["UserId"].ToString();
                                        objCommLenDenHistory.MCO = ReportData.Tables[0].Rows[i]["DMCO"].ToString();
                                        objCommLenDenHistory.SCO = ReportData.Tables[0].Rows[i]["DSCO"].ToString();
                                        objCommLenDenHistory.CasinoMCO = ReportData.Tables[0].Rows[i]["DCasinoMCO"].ToString();
                                        objCommLenDenHistory.MCOP = ReportData.Tables[0].Rows[i]["MMCO"].ToString();
                                        objCommLenDenHistory.SCOP = ReportData.Tables[0].Rows[i]["MSCO"].ToString();
                                        objCommLenDenHistory.CasinoMCOP = ReportData.Tables[0].Rows[i]["MCasinoMCO"].ToString();
                                        objCommLenDenHistory.ResetDate = ReportData.Tables[0].Rows[i]["ResetDate"].ToString();
                                        objCommLenDenHistory.CommMsg = ReportData.Tables[0].Rows[i]["CommMsg"].ToString();

                                        objCommLenDenHistoryList.commLenDenHistory.Add(objCommLenDenHistory);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objCommLenDenHistoryList, Status = ResponseStatus.Success });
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

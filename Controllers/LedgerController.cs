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
    public class LedgerController : BaseController
    {
        private readonly ILedgerService _ledgerService;
        private readonly ILogger<LedgerController> _logger;
        public LedgerController(ILedgerService ledgerService, ILogger<LedgerController> logger)
        {
            _ledgerService = ledgerService;
            _logger = logger;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMyLedger")]
        public async Task<IActionResult> GetMyLedger()
        {
            IActionResult response = Unauthorized();
            DLMyLederList DLMyLederList = new DLMyLederList();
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
                    var masterData = _ledgerService.GetMyLedger(User.GetUserIdOfLoginUser(), User.GetUserTypeOfLoginUser().ToUpper());
                    if (masterData != null)
                    {
                        if (masterData.Tables.Count > 0)
                        {
                            if (masterData.Tables[0] != null)
                            {
                                if (masterData.Tables[0].Rows.Count > 0)
                                {
                                    DLMyLederData objMyLedger = new DLMyLederData();
                                    for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                    {
                                        objMyLedger = new DLMyLederData();
                                        objMyLedger.Date = masterData.Tables[0].Rows[i]["Date"].ToString();
                                        objMyLedger.Description = masterData.Tables[0].Rows[i]["Description"].ToString();
                                        objMyLedger.CR = masterData.Tables[0].Rows[i]["CR"].ToString();
                                        objMyLedger.DR = masterData.Tables[0].Rows[i]["DR"].ToString();
                                        objMyLedger.BALANCE = masterData.Tables[0].Rows[i]["Balance"].ToString();
                                        objMyLedger.Remark = masterData.Tables[0].Rows[i]["Remark"].ToString();
                                        DLMyLederList.DLMyLederLists.Add(objMyLedger);
                                    }
                                }
                            }

                            if (masterData.Tables[1] != null)
                            {
                                if (masterData.Tables[1].Rows.Count > 0)
                                {
                                    DLMyLederList.RecordCount = masterData.Tables[1].Rows[0]["RecordCount"].ToString();
                                    DLMyLederList.CR = masterData.Tables[1].Rows[0]["CR"].ToString();
                                    DLMyLederList.DR = masterData.Tables[1].Rows[0]["DR"].ToString();
                                    DLMyLederList.BALANCE = masterData.Tables[1].Rows[0]["BALANCE"].ToString();

                                }
                            }
                        }

                        response = Ok(new { Data = DLMyLederList, Status = ResponseStatus.Success });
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
        [Route("AllClientLedger")]
        public async Task<IActionResult> AllClientLedger([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            DLAllClientLedgerList DLAllClientLedgerList = new DLAllClientLedgerList();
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
                        var masterData = _ledgerService.AllClientLedger(User.GetUserIdOfLoginUser(), User.GetUserTypeOfLoginUser().ToUpper(), model.UserType);
                        if (masterData != null)
                        {
                            if (masterData.Tables.Count > 0)
                            {
                                if (masterData.Tables[0] != null)
                                {
                                    if (masterData.Tables[0].Rows.Count > 0)
                                    {
                                        DLAllClientLedgerData ObjAllClientLedger = new DLAllClientLedgerData();
                                        for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjAllClientLedger = new DLAllClientLedgerData();
                                            ObjAllClientLedger.Username = masterData.Tables[0].Rows[i]["Username"].ToString();
                                            ObjAllClientLedger.Phoneno = masterData.Tables[0].Rows[i]["Phoneno"].ToString();
                                            ObjAllClientLedger.PreviousBal = masterData.Tables[0].Rows[i]["PreviousBal"].ToString();
                                            ObjAllClientLedger.FINALAMOUNT = masterData.Tables[0].Rows[i]["MDLPF"].ToString();
                                            ObjAllClientLedger.ClosingBal = masterData.Tables[0].Rows[i]["ClosingBal"].ToString();

                                            decimal ClosingBalance = Convert.ToDecimal(masterData.Tables[0].Rows[i]["ClosingBal"].ToString());
                                            if (ClosingBalance <= 0)
                                            {
                                                ObjAllClientLedger.PreviousBal = (decimal.Parse(ObjAllClientLedger.PreviousBal) * (-1)).ToString("0.00");
                                                ObjAllClientLedger.FINALAMOUNT = (decimal.Parse(ObjAllClientLedger.FINALAMOUNT) * (-1)).ToString("0.00");
                                                ObjAllClientLedger.ClosingBal = (decimal.Parse(ObjAllClientLedger.ClosingBal) * (-1)).ToString("0.00");
                                                DLAllClientLedgerList.DLAllClientLedgerListsMinus.Add(ObjAllClientLedger);

                                            }
                                            if (ClosingBalance > 0)
                                            {
                                                DLAllClientLedgerList.DLAllClientLedgerListsPlus.Add(ObjAllClientLedger);
                                            }
                                        }
                                    }
                                }
                            }
                            response = Ok(new { Data = DLAllClientLedgerList, Status = ResponseStatus.Success });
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
        [Route("AllClientLedgerPlusMinus_Paging")]
        public async Task<IActionResult> AllClientLedgerPlusMinus_Paging([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            AllClientLedgerPlusMinusListWithPaging AllClientLedgerList = new AllClientLedgerPlusMinusListWithPaging();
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
                    AllClientLedgerPlusMinusWithPageing model = new AllClientLedgerPlusMinusWithPageing();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<AllClientLedgerPlusMinusWithPageing>(data);

                    var masterData = _ledgerService.AllClientLedgerPlusMinus(User.GetUserIdOfLoginUser(), model.UserId, model.UserType, model.PageIndex, model.PageSize);
                    if (masterData != null)
                    {
                        if (masterData.Tables.Count > 0)
                        {
                            if (masterData.Tables[0] != null)
                            {
                                if (masterData.Tables[0].Rows.Count > 0)
                                {
                                    AllClientLedgerData ObjAllClientLedgerPlus = new AllClientLedgerData();
                                    for (int i = 0; i < masterData.Tables[0].Rows.Count; i++)
                                    {
                                        ObjAllClientLedgerPlus = new AllClientLedgerData();
                                        ObjAllClientLedgerPlus.UserId = masterData.Tables[0].Rows[i]["UserId"].ToString();
                                        ObjAllClientLedgerPlus.UserName = masterData.Tables[0].Rows[i]["UserName"].ToString();
                                        ObjAllClientLedgerPlus.UserType = masterData.Tables[0].Rows[i]["UserType"].ToString();
                                        ObjAllClientLedgerPlus.PL = masterData.Tables[0].Rows[i]["PL"].ToString();

                                        AllClientLedgerList.AllClientLedgerDataPlus.Add(ObjAllClientLedgerPlus);
                                    }
                                }
                            }

                            if (masterData.Tables[1] != null)
                            {
                                if (masterData.Tables[1].Rows.Count > 0)
                                {
                                    AllClientLedgerData ObjAllClientLedgerMinus = new AllClientLedgerData();
                                    for (int i = 0; i < masterData.Tables[1].Rows.Count; i++)
                                    {
                                        ObjAllClientLedgerMinus = new AllClientLedgerData();
                                        ObjAllClientLedgerMinus.UserId = masterData.Tables[1].Rows[i]["UserId"].ToString();
                                        ObjAllClientLedgerMinus.UserName = masterData.Tables[1].Rows[i]["UserName"].ToString();
                                        ObjAllClientLedgerMinus.UserType = masterData.Tables[1].Rows[i]["UserType"].ToString();
                                        ObjAllClientLedgerMinus.PL = masterData.Tables[1].Rows[i]["PL"].ToString();

                                        AllClientLedgerList.AllClientLedgerDataMinus.Add(ObjAllClientLedgerMinus);
                                    }
                                }
                            }

                            if (masterData.Tables[2] != null)
                            {
                                if (masterData.Tables[2].Rows.Count > 0)
                                {
                                    AllClientLedgerList.TotalPlus = masterData.Tables[2].Rows[0]["Total"].ToString();
                                }
                            }

                            if (masterData.Tables[3] != null)
                            {
                                if (masterData.Tables[3].Rows.Count > 0)
                                {
                                    AllClientLedgerList.TotalMinus = masterData.Tables[3].Rows[0]["Total"].ToString();
                                }
                            }
                        }
                        response = Ok(new { Data = AllClientLedgerList, Status = ResponseStatus.Success });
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
        [Route("GetClientPlusMinus")]
        public async Task<IActionResult> GetClientPlusMinus([FromBody] RequestModel requestModel)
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

                    var ReportData = _ledgerService.GetClientPlusMinus(User.GetUserIdOfLoginUser(), model);

                    ClientPlusMinusList objClientPlusMinusList = new ClientPlusMinusList();
                    ClientPlusMinusDetails objClientPlusMinusDetails = new ClientPlusMinusDetails();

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
                                        objClientPlusMinusDetails = new ClientPlusMinusDetails();
                                        objClientPlusMinusDetails.Date = ReportData.Tables[0].Rows[i]["Date"].ToString();
                                        objClientPlusMinusDetails.MatchName = ReportData.Tables[0].Rows[i]["Match"].ToString();
                                        objClientPlusMinusDetails.MPF = ReportData.Tables[0].Rows[i]["MPF"].ToString();
                                        objClientPlusMinusDetails.SPF = ReportData.Tables[0].Rows[i]["SPF"].ToString();
                                        objClientPlusMinusDetails.Total = ReportData.Tables[0].Rows[i]["total2"].ToString();
                                        objClientPlusMinusDetails.SessionMPF = ReportData.Tables[0].Rows[i]["MCO"].ToString();
                                        objClientPlusMinusDetails.SessionSPF = ReportData.Tables[0].Rows[i]["SCO"].ToString();
                                        objClientPlusMinusDetails.SessionTotal = ReportData.Tables[0].Rows[i]["COMTOTAL1"].ToString();
                                        objClientPlusMinusDetails.Mob = ReportData.Tables[0].Rows[i]["AppCharge"].ToString();
                                        objClientPlusMinusDetails.Final = ReportData.Tables[0].Rows[i]["Total1"].ToString();
                                        objClientPlusMinusDetails.Balance = ReportData.Tables[0].Rows[i]["Total1"].ToString();

                                        objClientPlusMinusList.clientPlusMinusDetails.Add(objClientPlusMinusDetails);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objClientPlusMinusList, Status = ResponseStatus.Success });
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

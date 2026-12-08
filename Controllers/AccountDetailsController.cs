using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Services;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class AccountDetailsController : BaseController
    {
        private readonly IAccountDetailService _accountDetailService;
        private readonly ILogger<AccountDetailsController> _logger;
        public AccountDetailsController(IAccountDetailService accountDetailService, ILogger<AccountDetailsController> logger)
        {
            _accountDetailService = accountDetailService;
            _logger = logger;
        }


        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetAccountStatement")]
        public async Task<IActionResult> GetAccountStatement([FromBody] GetAccountStatementRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Type))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var accountData = _accountDetailService.GetAccountStatement(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.Type);

                    AccountStatementReponseModel AccResponseModel = new AccountStatementReponseModel();

                    AccountStatementDetail obj = new AccountStatementDetail();
                    if (accountData != null)
                    {
                        if (accountData.Tables.Count > 0)
                        {
                            if (accountData.Tables[0] != null)
                            {
                                if (accountData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < accountData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new AccountStatementDetail();
                                        obj.Date = accountData.Tables[0].Rows[i]["Date"].ToString();
                                        obj.Credit = accountData.Tables[0].Rows[i]["CR"].ToString();
                                        obj.Debit = accountData.Tables[0].Rows[i]["DR"].ToString();
                                        obj.Balance = accountData.Tables[0].Rows[i]["Balance"].ToString();
                                        obj.Remark = accountData.Tables[0].Rows[i]["Description"].ToString();
                                        obj.TransactionId = accountData.Tables[0].Rows[i]["TransactionId"].ToString();
                                        AccResponseModel.AccountStDetails.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = AccResponseModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetAccountStatementDetails")]
        public async Task<IActionResult> GetAccountStatementDetails([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    string Id = "";
                    string Type = "";
                    if (!string.IsNullOrEmpty(model.Id.Split('_')[0]))
                    {
                        Id = model.Id.Split('_')[0].ToString();
                    }
                    if (!string.IsNullOrEmpty(model.Id.Split('_')[1]))
                    {
                        Type = model.Id.Split('_')[1].ToString();
                    }
                    var accountData = _accountDetailService.GetAccountStatementDetails(User.GetUserIdOfLoginUser(), Id, Type);

                    AccountDetailsReponseModel AccResponseModel = new AccountDetailsReponseModel();

                    AccountDetails obj = new AccountDetails();
                    if (accountData != null)
                    {
                        if (accountData.Tables.Count > 0)
                        {
                            if (accountData.Tables[0] != null)
                            {
                                if (accountData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < accountData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new AccountDetails();
                                        obj.UserName = accountData.Tables[0].Rows[i]["UserName"].ToString();
                                        obj.Nation = accountData.Tables[0].Rows[i]["Nation"].ToString();
                                        obj.Side = accountData.Tables[0].Rows[i]["Side"].ToString();
                                        obj.Rate = accountData.Tables[0].Rows[i]["Rate"].ToString();
                                        obj.Amount = accountData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.WinLoss = accountData.Tables[0].Rows[i]["WinLoss"].ToString();
                                        obj.PlaceDate = accountData.Tables[0].Rows[i]["PlaceDate"].ToString();
                                        obj.MatchDate = accountData.Tables[0].Rows[i]["MatchDate"].ToString();
                                        obj.IPAddress = accountData.Tables[0].Rows[i]["IPAddress"].ToString();
                                        obj.BrowserDetails = accountData.Tables[0].Rows[i]["BrowserDetails"].ToString();
                                        AccResponseModel.AccountDetails.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = AccResponseModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetBetHistory")]
        public async Task<IActionResult> GetBetHistory([FromBody] GetBetHistoryRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.SportId) || string.IsNullOrEmpty(model.Type))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var BetHistoryData = _accountDetailService.GetBetHistory(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.Type, model.SportId);

                    BetHistoryReponseModel BetHistoryResponseModel = new BetHistoryReponseModel();

                    BetHistoryDetail obj = new BetHistoryDetail();
                    if (BetHistoryData != null)
                    {
                        if (BetHistoryData.Tables.Count > 0)
                        {
                            if (BetHistoryData.Tables[0] != null)
                            {
                                if (BetHistoryData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new BetHistoryDetail();
                                        obj.EventName = BetHistoryData.Tables[0].Rows[i]["EventName"].ToString();
                                        obj.Nation = BetHistoryData.Tables[0].Rows[i]["Nation"].ToString();
                                        obj.BetType = BetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                        obj.UserRate = BetHistoryData.Tables[0].Rows[i]["UserRate"].ToString();
                                        obj.OddsType = BetHistoryData.Tables[0].Rows[i]["OddsType"].ToString();
                                        obj.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.ProfitLoss = BetHistoryData.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                        obj.PlaceDate = BetHistoryData.Tables[0].Rows[i]["PlaceDate"].ToString();
                                        obj.MatchDate = BetHistoryData.Tables[0].Rows[i]["MatchDate"].ToString();
                                        BetHistoryResponseModel.BetHistoryDetail.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = BetHistoryResponseModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetUnsetteledBet")]
        public async Task<IActionResult> GetUnsetteledBet([FromBody] GetUnsetteledBetRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Type))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var UnsetteledData = _accountDetailService.GetUnsetteledBet(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.Type);

                    UnsetteledReponseModel UnsetteledResponseModel = new UnsetteledReponseModel();

                    UnsetteledDetail obj = new UnsetteledDetail();
                    if (UnsetteledData != null)
                    {
                        if (UnsetteledData.Tables.Count > 0)
                        {
                            if (UnsetteledData.Tables[0] != null)
                            {
                                if (UnsetteledData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < UnsetteledData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new UnsetteledDetail();
                                        obj.SRNO = UnsetteledData.Tables[0].Rows[i]["SRNO"].ToString();
                                        obj.EventName = UnsetteledData.Tables[0].Rows[i]["EventName"].ToString();
                                        obj.Nation = UnsetteledData.Tables[0].Rows[i]["Nation"].ToString();
                                        obj.EventType = UnsetteledData.Tables[0].Rows[i]["EventType"].ToString();
                                        obj.MarketName = UnsetteledData.Tables[0].Rows[i]["MarketName"].ToString();
                                        obj.Side = UnsetteledData.Tables[0].Rows[i]["Side"].ToString();
                                        obj.Rate = UnsetteledData.Tables[0].Rows[i]["Rate"].ToString();
                                        obj.Amount = UnsetteledData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.PlaceDate = UnsetteledData.Tables[0].Rows[i]["PlaceDate"].ToString();
                                        obj.MatchDate = UnsetteledData.Tables[0].Rows[i]["MatchDate"].ToString();
                                        UnsetteledResponseModel.UnsetteledDetail.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = UnsetteledResponseModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetProfitLossReport")]
        public async Task<IActionResult> GetProfitLossReport([FromBody] GetProfitLossRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var ProfitLossData = _accountDetailService.GetProfitLossReport(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate);

                    ProfitLossReponseModel ProfitLossResponseModel = new ProfitLossReponseModel();

                    ProfitLossDetail obj = new ProfitLossDetail();
                    if (ProfitLossData != null)
                    {
                        if (ProfitLossData.Tables.Count > 0)
                        {
                            if (ProfitLossData.Tables[0] != null)
                            {
                                if (ProfitLossData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < ProfitLossData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new ProfitLossDetail();
                                        obj.EventName = ProfitLossData.Tables[0].Rows[i]["EventName"].ToString();
                                        obj.EventType = ProfitLossData.Tables[0].Rows[i]["EventType"].ToString();
                                        obj.Description = ProfitLossData.Tables[0].Rows[i]["Description"].ToString();
                                        obj.DR = ProfitLossData.Tables[0].Rows[i]["DR"].ToString();
                                        obj.CR = ProfitLossData.Tables[0].Rows[i]["CR"].ToString();
                                        obj.Amount = ProfitLossData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.Balance = ProfitLossData.Tables[0].Rows[i]["Balance"].ToString();
                                        obj.Date = ProfitLossData.Tables[0].Rows[i]["Date"].ToString();
                                        ProfitLossResponseModel.ProfitLossDetail.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = ProfitLossResponseModel, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetAccountStatementRpt")]
        public async Task<IActionResult> GetAccountStatementRpt([FromBody] GetAccountStatementRptRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Type))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var accountData = _accountDetailService.GetAccountStatementRpt(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.Type);

                    AccountStatementRptDataList accountStatementRptDataList = new AccountStatementRptDataList();

                    AccountStatementRptData obj = new AccountStatementRptData();
                    if (accountData != null)
                    {
                        if (accountData.Tables.Count > 0)
                        {
                            if (accountData.Tables[0] != null)
                            {
                                if (accountData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < accountData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new AccountStatementRptData();
                                        obj.Date = accountData.Tables[0].Rows[i]["DATE"].ToString();
                                        obj.Description = accountData.Tables[0].Rows[i]["Description"].ToString();
                                        obj.PreBalance = accountData.Tables[0].Rows[i]["PreBal"].ToString();
                                        obj.CR = accountData.Tables[0].Rows[i]["CR"].ToString();
                                        obj.DR = accountData.Tables[0].Rows[i]["DR"].ToString();
                                        obj.CommPlus = accountData.Tables[0].Rows[i]["Commision"].ToString();
                                        obj.Balance = accountData.Tables[0].Rows[i]["Balance"].ToString();
                                        accountStatementRptDataList.AccountStatementRptDataLists.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = accountStatementRptDataList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetUserLedger")]
        public async Task<IActionResult> GetUserLedger([FromBody] GetUserLedgerRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.SportID))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var ledgerData = _accountDetailService.GetUserLedgerInfoWithSportID(User.GetUserIdOfLoginUser(), model.SportID);

                    UserLedgerDataList userLedgerDataList = new UserLedgerDataList();

                    UserLedgerData objLedgerData = new UserLedgerData();
                    if (ledgerData != null)
                    {
                        if (ledgerData.Tables.Count > 0)
                        {
                            if (ledgerData.Tables[0] != null)
                            {
                                if (ledgerData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < ledgerData.Tables[0].Rows.Count; i++)
                                    {
                                        objLedgerData = new UserLedgerData();
                                        objLedgerData.Description = ledgerData.Tables[0].Rows[i]["Description"].ToString();
                                        objLedgerData.WonBy = ledgerData.Tables[0].Rows[i]["WinTeam"].ToString();
                                        objLedgerData.WON = ledgerData.Tables[0].Rows[i]["CR"].ToString();
                                        objLedgerData.LOST = ledgerData.Tables[0].Rows[i]["DR"].ToString();
                                        objLedgerData.HISAB = ledgerData.Tables[0].Rows[i]["Balance"].ToString();
                                        objLedgerData.MatchId = ledgerData.Tables[0].Rows[i]["MatchId"].ToString();
                                        objLedgerData.SportId = ledgerData.Tables[0].Rows[i]["SportId"].ToString();
                                        objLedgerData.Match = ledgerData.Tables[0].Rows[i]["MatchType"].ToString();
                                        objLedgerData.Date = ledgerData.Tables[0].Rows[i]["Date"].ToString();
                                        objLedgerData.Time = ledgerData.Tables[0].Rows[i]["Time"].ToString();
                                        userLedgerDataList.UserLedgerDataLists.Add(objLedgerData);
                                    }
                                    userLedgerDataList.Total_CR = userLedgerDataList.UserLedgerDataLists.Sum(x => Convert.ToDecimal(x.WON)).ToString();
                                    userLedgerDataList.Total_DR = userLedgerDataList.UserLedgerDataLists.Sum(x => Convert.ToDecimal(x.LOST)).ToString();
                                    userLedgerDataList.Total_Balance = userLedgerDataList.UserLedgerDataLists.Sum(x => Convert.ToDecimal(x.WON) - Convert.ToDecimal(x.LOST)).ToString();
                                }
                            }
                        }

                        response = Ok(new { Data = userLedgerDataList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetLedgerCasinoMatchList")]
        public async Task<IActionResult> GetLedgerCasinoMatchList([FromBody] GetCasinoMatchListRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Competition))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var CasinoMatchData = _accountDetailService.GetCasinoMatchList(User.GetUserIdOfLoginUser(), model.Competition, model.Date);

                    LedgerCasinoMatchDataList ledgerCasinoMatchDataList = new LedgerCasinoMatchDataList();

                    LedgerCasinoMatchData obj = new LedgerCasinoMatchData();
                    if (CasinoMatchData != null)
                    {
                        if (CasinoMatchData.Tables.Count > 0)
                        {
                            if (CasinoMatchData.Tables[0] != null)
                            {
                                if (CasinoMatchData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < CasinoMatchData.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new LedgerCasinoMatchData();
                                        obj.Description = CasinoMatchData.Tables[0].Rows[i]["Description"].ToString();
                                        obj.WonBy = CasinoMatchData.Tables[0].Rows[i]["WinTeam"].ToString();
                                        obj.Won = CasinoMatchData.Tables[0].Rows[i]["CR"].ToString();
                                        obj.Lost = CasinoMatchData.Tables[0].Rows[i]["DR"].ToString();
                                        obj.MatchId = CasinoMatchData.Tables[0].Rows[i]["MatchId"].ToString();
                                        ledgerCasinoMatchDataList.LedgerCasinoMatchDatasLists.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = ledgerCasinoMatchDataList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetLedgerMatchDetails")]
        public async Task<IActionResult> GetLedgerMatchDetails([FromBody] LedgerMatchDetailsRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.MatchId))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var LedgerMatchDetail = _accountDetailService.GetLedgerMatchDetail(User.GetUserIdOfLoginUser(), model.MatchId);

                    LedgerMatchDetailsList ledgerMatchDetailsList = new LedgerMatchDetailsList();

                    BookBetsData objBookBetsData = new BookBetsData();
                    SessionBetsData objSessionBetsData = new SessionBetsData();
                    TossBetsData objTossBetsData = new TossBetsData();

                    if (LedgerMatchDetail != null)
                    {
                        if (LedgerMatchDetail.Tables.Count > 0)
                        {
                            if (LedgerMatchDetail.Tables[0] != null)
                            {
                                if (LedgerMatchDetail.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < LedgerMatchDetail.Tables[0].Rows.Count; i++)
                                    {
                                        objBookBetsData = new BookBetsData();
                                        objBookBetsData.SR = LedgerMatchDetail.Tables[0].Rows[i]["SR"].ToString();
                                        objBookBetsData.Rate = LedgerMatchDetail.Tables[0].Rows[i]["Rate"].ToString();
                                        objBookBetsData.NewRate = LedgerMatchDetail.Tables[0].Rows[i]["NewRate"].ToString();
                                        objBookBetsData.Team = LedgerMatchDetail.Tables[0].Rows[i]["Team"].ToString();
                                        objBookBetsData.Amount = LedgerMatchDetail.Tables[0].Rows[i]["Amount"].ToString();
                                        objBookBetsData.Type = LedgerMatchDetail.Tables[0].Rows[i]["Type"].ToString();
                                        objBookBetsData.BetType = LedgerMatchDetail.Tables[0].Rows[i]["BetType"].ToString();
                                        objBookBetsData.Date = LedgerMatchDetail.Tables[0].Rows[i]["Date"].ToString();
                                        objBookBetsData.Winner = LedgerMatchDetail.Tables[0].Rows[i]["Winner"].ToString();
                                        objBookBetsData.PL = LedgerMatchDetail.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                        ledgerMatchDetailsList.BookBetsDataList.Add(objBookBetsData);
                                    }
                                }
                            }

                            if (LedgerMatchDetail.Tables[1] != null)
                            {
                                if (LedgerMatchDetail.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < LedgerMatchDetail.Tables[1].Rows.Count; i++)
                                    {
                                        objSessionBetsData = new SessionBetsData();
                                        objSessionBetsData.SR = LedgerMatchDetail.Tables[1].Rows[i]["SR"].ToString();
                                        objSessionBetsData.Match = LedgerMatchDetail.Tables[1].Rows[i]["Match"].ToString();
                                        objSessionBetsData.Rate = LedgerMatchDetail.Tables[1].Rows[i]["Rate"].ToString();
                                        objSessionBetsData.Line = LedgerMatchDetail.Tables[1].Rows[i]["Line"].ToString();
                                        objSessionBetsData.Amount = LedgerMatchDetail.Tables[1].Rows[i]["Amount"].ToString();
                                        objSessionBetsData.BetType = LedgerMatchDetail.Tables[1].Rows[i]["BetType"].ToString();
                                        objSessionBetsData.ResultScore = LedgerMatchDetail.Tables[1].Rows[i]["resultscore"].ToString();
                                        objSessionBetsData.Date = LedgerMatchDetail.Tables[1].Rows[i]["Date"].ToString();
                                        objSessionBetsData.PL = LedgerMatchDetail.Tables[1].Rows[i]["ProfitLoss"].ToString();
                                        ledgerMatchDetailsList.SessionBetsDataList.Add(objSessionBetsData);
                                    }
                                }
                            }

                            if (LedgerMatchDetail.Tables[2] != null)
                            {
                                if (LedgerMatchDetail.Tables[2].Rows.Count > 0)
                                {
                                    for (int i = 0; i < LedgerMatchDetail.Tables[2].Rows.Count; i++)
                                    {
                                        ledgerMatchDetailsList.MatchPM = Convert.ToDecimal(LedgerMatchDetail.Tables[2].Rows[i]["MatchProfitLoss"].ToString());
                                        ledgerMatchDetailsList.SessionPlusMinus = Convert.ToDecimal(LedgerMatchDetail.Tables[2].Rows[i]["SessionProfitLoss"].ToString());
                                        ledgerMatchDetailsList.TotalCommission = Convert.ToDecimal(LedgerMatchDetail.Tables[2].Rows[i]["TotalCommission"].ToString());
                                        ledgerMatchDetailsList.MobileCharge = Convert.ToDecimal(LedgerMatchDetail.Tables[2].Rows[i]["MobileCharge"].ToString());
                                        ledgerMatchDetailsList.NetPlusMinus = Convert.ToDecimal(LedgerMatchDetail.Tables[2].Rows[i]["NetPlusMinus"].ToString());
                                    }
                                }
                            }

                            if (LedgerMatchDetail.Tables[3] != null)
                            {
                                if (LedgerMatchDetail.Tables[3].Rows.Count > 0)
                                {
                                    for (int i = 0; i < LedgerMatchDetail.Tables[3].Rows.Count; i++)
                                    {
                                        objTossBetsData = new TossBetsData();
                                        objTossBetsData.SR = LedgerMatchDetail.Tables[3].Rows[i]["SR"].ToString();
                                        objTossBetsData.Rate = LedgerMatchDetail.Tables[3].Rows[i]["Rate"].ToString();
                                        objTossBetsData.NewRate = LedgerMatchDetail.Tables[3].Rows[i]["NewRate"].ToString();
                                        objTossBetsData.Team = LedgerMatchDetail.Tables[3].Rows[i]["Team"].ToString();
                                        objTossBetsData.Amount = LedgerMatchDetail.Tables[3].Rows[i]["Amount"].ToString();
                                        objTossBetsData.Type = LedgerMatchDetail.Tables[3].Rows[i]["Type"].ToString();
                                        objTossBetsData.BetType = LedgerMatchDetail.Tables[3].Rows[i]["BetType"].ToString();
                                        objTossBetsData.Date = LedgerMatchDetail.Tables[3].Rows[i]["Date"].ToString();
                                        objTossBetsData.Winner = LedgerMatchDetail.Tables[3].Rows[i]["Winner"].ToString();
                                        objTossBetsData.PL = LedgerMatchDetail.Tables[3].Rows[i]["ProfitLoss"].ToString();
                                        ledgerMatchDetailsList.TossBetsDataList.Add(objTossBetsData);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = ledgerMatchDetailsList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetCasinoMatchDetails")]
        public async Task<IActionResult> GetCasinoMatchDetails([FromBody] CasinoMatchDetailsRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.MatchId))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var CasinoMatchDetail = _accountDetailService.GetCasinoMatchDetail(User.GetUserIdOfLoginUser(), model.MatchId);

                    CasinoMatchDetailsList casinoMatchDetailsList = new CasinoMatchDetailsList();

                    CasinoBetsData objCasinoBetsData = new CasinoBetsData();

                    if (CasinoMatchDetail != null)
                    {
                        if (CasinoMatchDetail.Tables.Count > 0)
                        {
                            if (CasinoMatchDetail.Tables[0] != null)
                            {
                                if (CasinoMatchDetail.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < CasinoMatchDetail.Tables[0].Rows.Count; i++)
                                    {
                                        objCasinoBetsData = new CasinoBetsData();
                                        objCasinoBetsData.Date = CasinoMatchDetail.Tables[0].Rows[i]["Date"].ToString();
                                        objCasinoBetsData.MatchID = CasinoMatchDetail.Tables[0].Rows[i]["MatchId"].ToString();
                                        objCasinoBetsData.Type = CasinoMatchDetail.Tables[0].Rows[i]["Type"].ToString();
                                        objCasinoBetsData.BetPlaced = CasinoMatchDetail.Tables[0].Rows[i]["BetPlaced"].ToString();
                                        objCasinoBetsData.Amount = CasinoMatchDetail.Tables[0].Rows[i]["Amount"].ToString();
                                        objCasinoBetsData.Rate = CasinoMatchDetail.Tables[0].Rows[i]["Rate"].ToString();
                                        objCasinoBetsData.Result = CasinoMatchDetail.Tables[0].Rows[i]["Result"].ToString();
                                        objCasinoBetsData.Mode = CasinoMatchDetail.Tables[0].Rows[i]["Mode"].ToString();
                                        objCasinoBetsData.WinLoss = CasinoMatchDetail.Tables[0].Rows[i]["WinLoss"].ToString();
                                        objCasinoBetsData.PL = CasinoMatchDetail.Tables[0].Rows[i]["PL"].ToString();
                                        casinoMatchDetailsList.CasinoBetsDataLists.Add(objCasinoBetsData);
                                    }
                                }
                            }

                            if (CasinoMatchDetail.Tables[1] != null)
                            {
                                if (CasinoMatchDetail.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < CasinoMatchDetail.Tables[1].Rows.Count; i++)
                                    {
                                        casinoMatchDetailsList.MatchProfitLoss = CasinoMatchDetail.Tables[1].Rows[i]["MatchProfitLoss"].ToString();
                                        casinoMatchDetailsList.TotalCommission = CasinoMatchDetail.Tables[1].Rows[i]["TotalCommission"].ToString();
                                        casinoMatchDetailsList.MobileCharge = CasinoMatchDetail.Tables[1].Rows[i]["MobileCharge"].ToString();
                                        casinoMatchDetailsList.NetPlusMinus = CasinoMatchDetail.Tables[1].Rows[i]["NetPlusMinus"].ToString();
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = casinoMatchDetailsList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetUserProfitLoss")]
        public async Task<IActionResult> GetUserProfitLoss([FromBody] GetUserProfitLossRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Market))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    var UserPF = _accountDetailService.GetGetUserProfitLossRpt(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate, model.Market);

                    UserProfitLossDataList userProfitLossDataList = new UserProfitLossDataList();

                    UserProfitLossData obj = new UserProfitLossData();
                    if (UserPF != null)
                    {
                        if (UserPF.Tables.Count > 0)
                        {
                            if (UserPF.Tables[0] != null)
                            {
                                if (UserPF.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < UserPF.Tables[0].Rows.Count; i++)
                                    {
                                        obj = new UserProfitLossData();
                                        obj.ID = int.Parse(UserPF.Tables[0].Rows[i]["ID"].ToString());
                                        obj.MatchId = UserPF.Tables[0].Rows[i]["MatchId"].ToString();
                                        obj.Date = UserPF.Tables[0].Rows[i]["Date"].ToString();
                                        obj.Description = UserPF.Tables[0].Rows[i]["Description"].ToString();
                                        obj.DR = UserPF.Tables[0].Rows[i]["DR"].ToString();
                                        obj.CR = UserPF.Tables[0].Rows[i]["CR"].ToString();
                                        obj.Balance = UserPF.Tables[0].Rows[i]["Balance"].ToString();
                                        obj.Market = UserPF.Tables[0].Rows[i]["Market"].ToString();
                                        obj.ProfitLoss = UserPF.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                        obj.Commission = UserPF.Tables[0].Rows[i]["Commission"].ToString();
                                        userProfitLossDataList.UserProfitLossDataLists.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = userProfitLossDataList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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

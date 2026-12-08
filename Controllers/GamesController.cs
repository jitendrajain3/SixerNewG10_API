using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Services;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class GamesController : BaseController
    {
        private readonly IGamesService _gamesService;
        private readonly ILogger<GamesController> _logger;
        public GamesController(IGamesService gamesService, ILogger<GamesController> logger)
        {
            _gamesService = gamesService;
            _logger = logger;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetGamesDetails")]
        public async Task<IActionResult> GetGamesDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();

            var timings = new List<string>();
            var sw = Stopwatch.StartNew();
            timings.Add($"Start: {DateTime.Now:HH:mm:ss.fff}");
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
                    timings.Add($"UpdateActionTime: {DateTime.Now:HH:mm:ss.fff}");

                    GetGamesRequest model = new GetGamesRequest();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetGamesRequest>(data);

                    timings.Add($"Decrypt Or Deserialize: {DateTime.Now:HH:mm:ss.fff}");

                    if (!string.IsNullOrEmpty(model.MatchStatus))
                    {
                        var GamesData = _gamesService.GetGamesDetails(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchStatus, model.PageIndex, model.PageSize, model.FromDate, model.ToDate);
                        timings.Add($"DB call: {DateTime.Now:HH:mm:ss.fff}");

                        MatchDataList matchDataList = new MatchDataList();
                        MatchData matchData = new MatchData();

                        if (GamesData != null)
                        {
                            if (GamesData.Tables.Count > 0)
                            {
                                if (GamesData.Tables[0] != null)
                                {
                                    if (GamesData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < GamesData.Tables[0].Rows.Count; i++)
                                        {
                                            matchData = new MatchData();
                                            matchData.MatchId = GamesData.Tables[0].Rows[i]["MatchID"].ToString();
                                            matchData.Match = GamesData.Tables[0].Rows[i]["Match"].ToString();
                                            matchData.Date = GamesData.Tables[0].Rows[i]["Date"].ToString();
                                            matchData.Time = GamesData.Tables[0].Rows[i]["Time"].ToString();
                                            matchData.MatchType = GamesData.Tables[0].Rows[i]["MatchType"].ToString();
                                            matchData.Declare = GamesData.Tables[0].Rows[i]["Declarre"].ToString();
                                            matchData.Winner = GamesData.Tables[0].Rows[i]["Winner"].ToString();
                                            matchData.Total = GamesData.Tables[0].Rows[i]["Total"].ToString();
                                            matchData.EventId = GamesData.Tables[0].Rows[i]["EventId"].ToString();
                                            matchData.MarketId = GamesData.Tables[0].Rows[i]["MarketId"].ToString();
                                            matchData.CommPlus = GamesData.Tables[0].Rows[i]["CommPlus"].ToString();
                                            matchData.CommMinus = GamesData.Tables[0].Rows[i]["CommMinus"].ToString();

                                            matchDataList.MatchData.Add(matchData);
                                        }
                                    }
                                }
                                if (GamesData.Tables[1] != null)
                                {
                                    if (GamesData.Tables[1].Rows.Count > 0)
                                    {
                                        matchDataList.TotalRecords = GamesData.Tables[1].Rows[0]["TotalRecords"].ToString();
                                        matchDataList.Total = GamesData.Tables[1].Rows[0]["Total"].ToString();
                                        matchDataList.TotalCommPlus = GamesData.Tables[1].Rows[0]["TotalCommPuls"].ToString();
                                        matchDataList.TotalCommMinus = GamesData.Tables[1].Rows[0]["TotalCommMinus"].ToString();
                                    }
                                }
                            }
                        }
                        timings.Add($"TOTAL: {DateTime.Now:HH:mm:ss.fff}");
                        response = Ok(new { Data = matchDataList, Status = ResponseStatus.Success, DebugTimings = timings });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed, DebugTimings = timings });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed, DebugTimings = timings });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed, DebugTimings = timings });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetOddsBetsNBook")]
        public async Task<IActionResult> GetOddsBetsNBook([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdUserIdRequestModel model = new GetRecByMatchIdUserIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdUserIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {
                        var BetHistoryData = _gamesService.GetOddsBetsNBook(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        OddsBetListReponseModel oddsBetListReponseModel = new OddsBetListReponseModel();
                        OddsBetsListDetail oddsBetsListDetail = new OddsBetsListDetail();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Team1 = BetHistoryData.Tables[0].Rows[0]["R1"].ToString();
                                        oddsBetListReponseModel.Team2 = BetHistoryData.Tables[0].Rows[0]["R2"].ToString();
                                        oddsBetListReponseModel.Team3 = BetHistoryData.Tables[0].Rows[0]["R3"].ToString();
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                        {
                                            oddsBetsListDetail = new OddsBetsListDetail();
                                            oddsBetsListDetail.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                            oddsBetsListDetail.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                            oddsBetsListDetail.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                            oddsBetsListDetail.Mode = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                            oddsBetsListDetail.Team = BetHistoryData.Tables[1].Rows[i]["team"].ToString();
                                            oddsBetsListDetail.Client = BetHistoryData.Tables[1].Rows[i]["UserName"].ToString();
                                            oddsBetsListDetail.Date = BetHistoryData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            oddsBetsListDetail.Winner = BetHistoryData.Tables[1].Rows[i]["Winner"].ToString();
                                            oddsBetsListDetail.Status = BetHistoryData.Tables[1].Rows[i]["Status"].ToString();
                                            oddsBetsListDetail.Runner1 = BetHistoryData.Tables[1].Rows[i]["Runner1"].ToString();
                                            oddsBetsListDetail.Runner2 = BetHistoryData.Tables[1].Rows[i]["Runner2"].ToString();
                                            oddsBetsListDetail.Runner3 = BetHistoryData.Tables[1].Rows[i]["Runner3"].ToString();
                                            oddsBetListReponseModel.oddsBetsListDetail.Add(oddsBetsListDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[2] != null)
                                {
                                    if (BetHistoryData.Tables[2].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Runner1 = BetHistoryData.Tables[2].Rows[0]["Runner1"].ToString();
                                        oddsBetListReponseModel.Runner2 = BetHistoryData.Tables[2].Rows[0]["Runner2"].ToString();
                                        oddsBetListReponseModel.Runner3 = BetHistoryData.Tables[2].Rows[0]["Runner3"].ToString();

                                        oddsBetListReponseModel.SumRunner1 = BetHistoryData.Tables[2].Rows[0]["SumRunner1"].ToString();
                                        oddsBetListReponseModel.SumRunner2 = BetHistoryData.Tables[2].Rows[0]["SumRunner2"].ToString();
                                        oddsBetListReponseModel.SumRunner3 = BetHistoryData.Tables[2].Rows[0]["SumRunner3"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = oddsBetListReponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetOddsBetsNBookFilter")]
        public async Task<IActionResult> GetOddsBetsNBookFilter([FromBody] RequestModel requestModel)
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
                    GetOddsBetsNBookFilterReqModel model = new GetOddsBetsNBookFilterReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetOddsBetsNBookFilterReqModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId))
                    {
                        var BetHistoryData = _gamesService.GetOddsBetsNBookFilter(User.GetUserIdOfLoginUser(), model);

                        OddsBetListReponseModel oddsBetListReponseModel = new OddsBetListReponseModel();
                        OddsBetsListDetail oddsBetsListDetail = new OddsBetsListDetail();
                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Team1 = BetHistoryData.Tables[0].Rows[0]["R1"].ToString();
                                        oddsBetListReponseModel.Team2 = BetHistoryData.Tables[0].Rows[0]["R2"].ToString();
                                        oddsBetListReponseModel.Team3 = BetHistoryData.Tables[0].Rows[0]["R3"].ToString();
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                        {
                                            oddsBetsListDetail = new OddsBetsListDetail();
                                            oddsBetsListDetail.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                            oddsBetsListDetail.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                            oddsBetsListDetail.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                            oddsBetsListDetail.Mode = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                            oddsBetsListDetail.Team = BetHistoryData.Tables[1].Rows[i]["team"].ToString();
                                            oddsBetsListDetail.Client = BetHistoryData.Tables[1].Rows[i]["UserName"].ToString();
                                            oddsBetsListDetail.Date = BetHistoryData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            oddsBetsListDetail.Winner = BetHistoryData.Tables[1].Rows[i]["Winner"].ToString();
                                            oddsBetsListDetail.Status = BetHistoryData.Tables[1].Rows[i]["Status"].ToString();
                                            oddsBetsListDetail.Runner1 = BetHistoryData.Tables[1].Rows[i]["Runner1"].ToString();
                                            oddsBetsListDetail.Runner2 = BetHistoryData.Tables[1].Rows[i]["Runner2"].ToString();
                                            oddsBetsListDetail.Runner3 = BetHistoryData.Tables[1].Rows[i]["Runner3"].ToString();
                                            oddsBetListReponseModel.oddsBetsListDetail.Add(oddsBetsListDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[2] != null)
                                {
                                    if (BetHistoryData.Tables[2].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Runner1 = BetHistoryData.Tables[2].Rows[0]["Runner1"].ToString();
                                        oddsBetListReponseModel.Runner2 = BetHistoryData.Tables[2].Rows[0]["Runner2"].ToString();
                                        oddsBetListReponseModel.Runner3 = BetHistoryData.Tables[2].Rows[0]["Runner3"].ToString();

                                        oddsBetListReponseModel.SumRunner1 = BetHistoryData.Tables[2].Rows[0]["SumRunner1"].ToString();
                                        oddsBetListReponseModel.SumRunner2 = BetHistoryData.Tables[2].Rows[0]["SumRunner2"].ToString();
                                        oddsBetListReponseModel.SumRunner3 = BetHistoryData.Tables[2].Rows[0]["SumRunner3"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = oddsBetListReponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetOddsBetsNBookForClient")]
        public async Task<IActionResult> GetOddsBetsNBookForClient([FromBody] GetRecByMatchIdUserIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {
                        var BetHistoryData = _gamesService.GetOddsBetsNBook(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        OddsBetListReponseModel oddsBetListReponseModel = new OddsBetListReponseModel();
                        OddsBetsListDetail oddsBetsListDetail = new OddsBetsListDetail();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Team1 = BetHistoryData.Tables[0].Rows[0]["R1"].ToString();
                                        oddsBetListReponseModel.Team2 = BetHistoryData.Tables[0].Rows[0]["R2"].ToString();
                                        oddsBetListReponseModel.Team3 = BetHistoryData.Tables[0].Rows[0]["R3"].ToString();
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                        {
                                            oddsBetsListDetail = new OddsBetsListDetail();
                                            oddsBetsListDetail.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                            oddsBetsListDetail.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                            oddsBetsListDetail.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                            oddsBetsListDetail.Mode = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                            oddsBetsListDetail.Team = BetHistoryData.Tables[1].Rows[i]["team"].ToString();
                                            oddsBetsListDetail.Client = BetHistoryData.Tables[1].Rows[i]["UserName"].ToString();
                                            oddsBetsListDetail.Date = BetHistoryData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            oddsBetsListDetail.Winner = BetHistoryData.Tables[1].Rows[i]["Winner"].ToString();
                                            oddsBetsListDetail.Status = BetHistoryData.Tables[1].Rows[i]["Status"].ToString();
                                            oddsBetsListDetail.Runner1 = BetHistoryData.Tables[1].Rows[i]["Runner1"].ToString();
                                            oddsBetsListDetail.Runner2 = BetHistoryData.Tables[1].Rows[i]["Runner2"].ToString();
                                            oddsBetsListDetail.Runner3 = BetHistoryData.Tables[1].Rows[i]["Runner3"].ToString();
                                            oddsBetListReponseModel.oddsBetsListDetail.Add(oddsBetsListDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[2] != null)
                                {
                                    if (BetHistoryData.Tables[2].Rows.Count > 0)
                                    {
                                        oddsBetListReponseModel.Runner1 = BetHistoryData.Tables[2].Rows[0]["Runner1"].ToString();
                                        oddsBetListReponseModel.Runner2 = BetHistoryData.Tables[2].Rows[0]["Runner2"].ToString();
                                        oddsBetListReponseModel.Runner3 = BetHistoryData.Tables[2].Rows[0]["Runner3"].ToString();

                                        oddsBetListReponseModel.SumRunner1 = BetHistoryData.Tables[2].Rows[0]["SumRunner1"].ToString();
                                        oddsBetListReponseModel.SumRunner2 = BetHistoryData.Tables[2].Rows[0]["SumRunner2"].ToString();
                                        oddsBetListReponseModel.SumRunner3 = BetHistoryData.Tables[2].Rows[0]["SumRunner3"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = oddsBetListReponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetSessionBetsNBook")]
        public async Task<IActionResult> GetSessionBetsNBook([FromBody] RequestModel requestModel)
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
                    GetSesPreBookRequestModel model = new GetSesPreBookRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetSesPreBookRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.SessionId))
                    {
                        var SessionBetHistoryData = _gamesService.GetSessionBets(User.GetUserIdOfLoginUser(), model.MatchId, model.SessionId, model.UserId);

                        var SessionPLData = _gamesService.GetSessionPL(model.MatchId, model.UserId, model.SessionId);

                        var SessionTotalProfitData = _gamesService.GetSessionTotalProfit(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId, model.SessionId);

                        SessionBetsNBookList sessionBetsNBookList = new SessionBetsNBookList();
                        sessionBetsNBookList.SessionPF = "0.00";
                        sessionBetsNBookList.SessionTotalProfitLoss = "0.00";

                        SessionBetsListDetail sessionBetsListDetail = new SessionBetsListDetail();

                        if (SessionPLData != null)
                        {
                            if (SessionPLData.Tables.Count > 0)
                            {
                                if (SessionPLData.Tables[0] != null)
                                {
                                    if (SessionPLData.Tables[0].Rows.Count > 0)
                                    {
                                        sessionBetsNBookList.SessionPF = SessionPLData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        if (SessionTotalProfitData != null)
                        {
                            if (SessionTotalProfitData.Tables.Count > 0)
                            {
                                if (SessionTotalProfitData.Tables[0] != null)
                                {
                                    if (SessionTotalProfitData.Tables[0].Rows.Count > 0)
                                    {
                                        sessionBetsNBookList.SessionTotalProfitLoss = SessionTotalProfitData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        decimal SessionTotalAmount = 0;

                        if (SessionBetHistoryData != null)
                        {
                            if (SessionBetHistoryData.Tables.Count > 0)
                            {
                                if (SessionBetHistoryData.Tables[0] != null)
                                {
                                    if (SessionBetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionBetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            sessionBetsListDetail = new SessionBetsListDetail();
                                            sessionBetsListDetail.SR = SessionBetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                            sessionBetsListDetail.Session = SessionBetHistoryData.Tables[0].Rows[i]["Match"].ToString();
                                            sessionBetsListDetail.Run = SessionBetHistoryData.Tables[0].Rows[i]["Run"].ToString();
                                            sessionBetsListDetail.Rate = SessionBetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            sessionBetsListDetail.Mode = SessionBetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                            sessionBetsListDetail.Amount = SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            sessionBetsListDetail.Client = SessionBetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            sessionBetsListDetail.Date = SessionBetHistoryData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            sessionBetsListDetail.Yes = SessionBetHistoryData.Tables[0].Rows[i]["Yes"].ToString();
                                            sessionBetsListDetail.No = SessionBetHistoryData.Tables[0].Rows[i]["No"].ToString();
                                            sessionBetsListDetail.DecResult = SessionBetHistoryData.Tables[0].Rows[i]["Result"].ToString();
                                            sessionBetsListDetail.Status = SessionBetHistoryData.Tables[0].Rows[i]["Status"].ToString();
                                            sessionBetsListDetail.ProfitLoss = SessionBetHistoryData.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                            SessionTotalAmount += Convert.ToDecimal(SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString());

                                            sessionBetsNBookList.sessionBetsListDetail.Add(sessionBetsListDetail);
                                        }

                                        if (model.SessionId != "0")
                                        {
                                            sessionBetsNBookList.SessionResult = SessionBetHistoryData.Tables[0].Rows[0]["Result"].ToString();
                                        }
                                    }
                                }
                            }

                            sessionBetsNBookList.SessionTotalAmount = SessionTotalAmount.ToString();

                            if (!string.IsNullOrEmpty(sessionBetsNBookList.SessionResult))
                            {
                                sessionBetsNBookList.SessionPF = _gamesService.GetprofitUser(model.SessionId, long.Parse(User.GetUserIdOfLoginUser()), Int32.Parse(sessionBetsNBookList.SessionResult), model.UserId).ToString();
                            }

                            if (model.SessionId != "0")
                            {
                                long UserId = long.Parse(User.GetUserIdOfLoginUser());
                                List<AdminBetSession> session = new List<AdminBetSession>();
                                List<AdminBetSessionNew> sessionNew = new List<AdminBetSessionNew>();
                                List<AdminBetSessionIdName> sss = new List<AdminBetSessionIdName>();

                                var getSesPreBookData = _gamesService.GetSesPreBookData(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId, model.UserId);
                                DataTable sessionBets = new DataTable();
                                if (getSesPreBookData != null)
                                {
                                    if (getSesPreBookData.Tables.Count > 0)
                                    {
                                        if (getSesPreBookData.Tables[0] != null)
                                        {
                                            if (getSesPreBookData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBets = getSesPreBookData.Tables[0];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSession obj = new AdminBetSession();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    session.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[1] != null)
                                        {
                                            if (getSesPreBookData.Tables[1].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[1];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionIdName obj = new AdminBetSessionIdName();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.SessionName = sessionBets.Rows[i]["SessionName"].ToString();
                                                    sss.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[2] != null)
                                        {
                                            if (getSesPreBookData.Tables[2].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[2];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionNew obj = new AdminBetSessionNew();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    obj.MasterChildShare = Convert.ToDecimal(sessionBets.Rows[i]["MasterChildShare"].ToString());
                                                    sessionNew.Add(obj);
                                                }
                                            }
                                        }

                                        foreach (var item in sss)
                                        {
                                            PriSession obj = new PriSession();
                                            obj.id = item.SessionId;
                                            obj.session = item.SessionName;
                                            var Rate = session.Where(s => s.SessionId == item.SessionId).OrderBy(o => o.Rate).Select(d => d.Rate).Distinct().ToList();
                                            List<int> mystack = new List<int>();
                                            foreach (var rt in Rate)
                                            {
                                                for (int i = rt - 5; i < rt + 5; i++)
                                                {
                                                    if (i > 0)
                                                    {
                                                        mystack.Add(i);
                                                    }
                                                }
                                            }
                                            mystack = mystack.Distinct().ToList();
                                            List<stack> slst = new List<stack>();
                                            foreach (var r in mystack)
                                            {
                                                stack os = new stack();
                                                os.Rate = r;
                                                var profit = GetProfitLoss(sessionNew, r);
                                                os.Stake = profit;
                                                slst.Add(os);
                                            }
                                            obj.list = slst;
                                            sessionBetsNBookList.sessionBook.Add(obj);
                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = sessionBetsNBookList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetSessionBetsNBookForClient")]
        public async Task<IActionResult> GetSessionBetsNBookForClient([FromBody] GetSesPreBookRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.SessionId))
                    {
                        var SessionBetHistoryData = _gamesService.GetSessionBets(User.GetUserIdOfLoginUser(), model.MatchId, model.SessionId, model.UserId);

                        var SessionPLData = _gamesService.GetSessionPL(model.MatchId, model.UserId, model.SessionId);

                        var SessionTotalProfitData = _gamesService.GetSessionTotalProfit(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId, model.SessionId);

                        SessionBetsNBookList sessionBetsNBookList = new SessionBetsNBookList();
                        sessionBetsNBookList.SessionPF = "0.00";
                        sessionBetsNBookList.SessionTotalProfitLoss = "0.00";

                        SessionBetsListDetail sessionBetsListDetail = new SessionBetsListDetail();

                        if (SessionPLData != null)
                        {
                            if (SessionPLData.Tables.Count > 0)
                            {
                                if (SessionPLData.Tables[0] != null)
                                {
                                    if (SessionPLData.Tables[0].Rows.Count > 0)
                                    {
                                        sessionBetsNBookList.SessionPF = SessionPLData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        if (SessionTotalProfitData != null)
                        {
                            if (SessionTotalProfitData.Tables.Count > 0)
                            {
                                if (SessionTotalProfitData.Tables[0] != null)
                                {
                                    if (SessionTotalProfitData.Tables[0].Rows.Count > 0)
                                    {
                                        sessionBetsNBookList.SessionTotalProfitLoss = SessionTotalProfitData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        decimal SessionTotalAmount = 0;

                        if (SessionBetHistoryData != null)
                        {
                            if (SessionBetHistoryData.Tables.Count > 0)
                            {
                                if (SessionBetHistoryData.Tables[0] != null)
                                {
                                    if (SessionBetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionBetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            sessionBetsListDetail = new SessionBetsListDetail();
                                            sessionBetsListDetail.SR = SessionBetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                            sessionBetsListDetail.Session = SessionBetHistoryData.Tables[0].Rows[i]["Match"].ToString();
                                            sessionBetsListDetail.Run = SessionBetHistoryData.Tables[0].Rows[i]["Run"].ToString();
                                            sessionBetsListDetail.Rate = SessionBetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            sessionBetsListDetail.Mode = SessionBetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                            sessionBetsListDetail.Amount = SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            sessionBetsListDetail.Client = SessionBetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            sessionBetsListDetail.Date = SessionBetHistoryData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            sessionBetsListDetail.Yes = SessionBetHistoryData.Tables[0].Rows[i]["Yes"].ToString();
                                            sessionBetsListDetail.No = SessionBetHistoryData.Tables[0].Rows[i]["No"].ToString();
                                            sessionBetsListDetail.DecResult = SessionBetHistoryData.Tables[0].Rows[i]["Result"].ToString();

                                            SessionTotalAmount += Convert.ToDecimal(SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString());

                                            sessionBetsNBookList.sessionBetsListDetail.Add(sessionBetsListDetail);
                                        }

                                        if (model.SessionId != "0")
                                        {
                                            sessionBetsNBookList.SessionResult = SessionBetHistoryData.Tables[0].Rows[0]["Result"].ToString();
                                        }
                                    }
                                }
                            }

                            sessionBetsNBookList.SessionTotalAmount = SessionTotalAmount.ToString();

                            if (!string.IsNullOrEmpty(sessionBetsNBookList.SessionResult))
                            {
                                sessionBetsNBookList.SessionPF = _gamesService.GetprofitUser(model.SessionId, long.Parse(User.GetUserIdOfLoginUser()), Int32.Parse(sessionBetsNBookList.SessionResult), model.UserId).ToString();
                            }

                            if (model.SessionId != "0")
                            {
                                long UserId = long.Parse(User.GetUserIdOfLoginUser());
                                List<AdminBetSession> session = new List<AdminBetSession>();
                                List<AdminBetSessionNew> sessionNew = new List<AdminBetSessionNew>();
                                List<AdminBetSessionIdName> sss = new List<AdminBetSessionIdName>();

                                var getSesPreBookData = _gamesService.GetSesPreBookData(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId, model.UserId);
                                DataTable sessionBets = new DataTable();
                                if (getSesPreBookData != null)
                                {
                                    if (getSesPreBookData.Tables.Count > 0)
                                    {
                                        if (getSesPreBookData.Tables[0] != null)
                                        {
                                            if (getSesPreBookData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBets = getSesPreBookData.Tables[0];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSession obj = new AdminBetSession();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    session.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[1] != null)
                                        {
                                            if (getSesPreBookData.Tables[1].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[1];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionIdName obj = new AdminBetSessionIdName();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.SessionName = sessionBets.Rows[i]["SessionName"].ToString();
                                                    sss.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[2] != null)
                                        {
                                            if (getSesPreBookData.Tables[2].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[2];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionNew obj = new AdminBetSessionNew();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    obj.MasterChildShare = Convert.ToDecimal(sessionBets.Rows[i]["MasterChildShare"].ToString());
                                                    sessionNew.Add(obj);
                                                }
                                            }
                                        }

                                        foreach (var item in sss)
                                        {
                                            PriSession obj = new PriSession();
                                            obj.id = item.SessionId;
                                            obj.session = item.SessionName;
                                            var Rate = session.Where(s => s.SessionId == item.SessionId).OrderBy(o => o.Rate).Select(d => d.Rate).Distinct().ToList();
                                            List<int> mystack = new List<int>();
                                            foreach (var rt in Rate)
                                            {
                                                for (int i = rt - 5; i < rt + 5; i++)
                                                {
                                                    if (i > 0)
                                                    {
                                                        mystack.Add(i);
                                                    }
                                                }
                                            }
                                            mystack = mystack.Distinct().ToList();
                                            List<stack> slst = new List<stack>();
                                            foreach (var r in mystack)
                                            {
                                                stack os = new stack();
                                                os.Rate = r;
                                                var profit = GetProfitLoss(sessionNew, r);
                                                os.Stake = profit;
                                                slst.Add(os);
                                            }
                                            obj.list = slst;
                                            sessionBetsNBookList.sessionBook.Add(obj);
                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = sessionBetsNBookList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetSessionBetsNBookNew")]
        public async Task<IActionResult> GetSessionBetsNBookNew([FromBody] RequestModel requestModel)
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
                    GetSesPreBookRequestModel model = new GetSesPreBookRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetSesPreBookRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.SessionId))
                    {

                        SessionBetsNBookList sessionBetsNBookList = new SessionBetsNBookList();
                        sessionBetsNBookList.SessionPF = "0.00";
                        sessionBetsNBookList.SessionTotalProfitLoss = "0.00";

                        SessionBetsListDetail sessionBetsListDetail = new SessionBetsListDetail();

                        if (model.UserId != "" && model.UserId != "0")
                        {
                            var SessionPLData = _gamesService.GetSessionPL(model.MatchId, model.UserId, model.SessionId);

                            if (SessionPLData != null)
                            {
                                if (SessionPLData.Tables.Count > 0)
                                {
                                    if (SessionPLData.Tables[0] != null)
                                    {
                                        if (SessionPLData.Tables[0].Rows.Count > 0)
                                        {
                                            sessionBetsNBookList.SessionPF = SessionPLData.Tables[0].Rows[0][0].ToString();
                                        }
                                    }
                                }
                            }
                        }

                        decimal SessionTotalAmount = 0;
                        string SessionResult = "";

                        var SessionBetHistoryData = _gamesService.GetSessionBetsNew(User.GetUserIdOfLoginUser(), model.MatchId, model.SessionId, model.UserId);

                        if (SessionBetHistoryData != null)
                        {
                            if (SessionBetHistoryData.Tables.Count > 0)
                            {
                                if (SessionBetHistoryData.Tables[1] != null)
                                {
                                    if (SessionBetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        SessionResult = SessionBetHistoryData.Tables[1].Rows[0]["Result"].ToString();
                                    }
                                }

                                if (SessionBetHistoryData.Tables[0] != null)
                                {
                                    if (SessionBetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionBetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            sessionBetsListDetail = new SessionBetsListDetail();
                                            sessionBetsListDetail.SR = SessionBetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                            sessionBetsListDetail.Session = SessionBetHistoryData.Tables[0].Rows[i]["Match"].ToString();
                                            sessionBetsListDetail.Run = SessionBetHistoryData.Tables[0].Rows[i]["Run"].ToString();
                                            sessionBetsListDetail.Rate = SessionBetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            sessionBetsListDetail.Mode = SessionBetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                            sessionBetsListDetail.Amount = SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            sessionBetsListDetail.Client = SessionBetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            sessionBetsListDetail.Date = SessionBetHistoryData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            sessionBetsListDetail.Yes = SessionBetHistoryData.Tables[0].Rows[i]["Yes"].ToString();
                                            sessionBetsListDetail.No = SessionBetHistoryData.Tables[0].Rows[i]["No"].ToString();
                                            sessionBetsListDetail.DecResult = SessionResult;

                                            SessionTotalAmount += Convert.ToDecimal(SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString());

                                            sessionBetsNBookList.sessionBetsListDetail.Add(sessionBetsListDetail);
                                        }

                                        if (model.SessionId != "0")
                                        {
                                            sessionBetsNBookList.SessionResult = SessionResult;
                                        }
                                    }
                                }
                            }

                            sessionBetsNBookList.SessionTotalAmount = SessionTotalAmount.ToString();

                            if (SessionResult != "")
                            {
                                var SessionTotalProfitData = _gamesService.GetSessionTotalProfit(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId, model.SessionId);

                                if (SessionTotalProfitData != null)
                                {
                                    if (SessionTotalProfitData.Tables.Count > 0)
                                    {
                                        if (SessionTotalProfitData.Tables[0] != null)
                                        {
                                            if (SessionTotalProfitData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBetsNBookList.SessionTotalProfitLoss = SessionTotalProfitData.Tables[0].Rows[0][0].ToString();
                                            }
                                        }
                                    }
                                }
                            }


                            if (SessionResult != "")
                            {
                                sessionBetsNBookList.SessionPF = _gamesService.GetprofitUser(model.SessionId, long.Parse(User.GetUserIdOfLoginUser()), Int32.Parse(sessionBetsNBookList.SessionResult), model.UserId).ToString();
                            }

                            if (model.SessionId != "0")
                            {
                                long UserId = long.Parse(User.GetUserIdOfLoginUser());
                                List<AdminBetSession> session = new List<AdminBetSession>();
                                List<AdminBetSessionNew> sessionNew = new List<AdminBetSessionNew>();
                                List<AdminBetSessionIdName> sss = new List<AdminBetSessionIdName>();

                                var getSesPreBookData = _gamesService.GetSesPreBookData(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId, model.UserId);
                                DataTable sessionBets = new DataTable();
                                if (getSesPreBookData != null)
                                {
                                    if (getSesPreBookData.Tables.Count > 0)
                                    {
                                        if (getSesPreBookData.Tables[0] != null)
                                        {
                                            if (getSesPreBookData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBets = getSesPreBookData.Tables[0];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSession obj = new AdminBetSession();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    session.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[1] != null)
                                        {
                                            if (getSesPreBookData.Tables[1].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[1];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionIdName obj = new AdminBetSessionIdName();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.SessionName = sessionBets.Rows[i]["SessionName"].ToString();
                                                    sss.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[2] != null)
                                        {
                                            if (getSesPreBookData.Tables[2].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[2];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionNew obj = new AdminBetSessionNew();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    obj.MasterChildShare = Convert.ToDecimal(sessionBets.Rows[i]["MasterChildShare"].ToString());
                                                    sessionNew.Add(obj);
                                                }
                                            }
                                        }

                                        foreach (var item in sss)
                                        {
                                            PriSession obj = new PriSession();
                                            obj.id = item.SessionId;
                                            obj.session = item.SessionName;
                                            var Rate = session.Where(s => s.SessionId == item.SessionId).OrderBy(o => o.Rate).Select(d => d.Rate).Distinct().ToList();
                                            List<int> mystack = new List<int>();
                                            foreach (var rt in Rate)
                                            {
                                                for (int i = rt - 5; i < rt + 5; i++)
                                                {
                                                    if (i > 0)
                                                    {
                                                        mystack.Add(i);
                                                    }
                                                }
                                            }
                                            mystack = mystack.Distinct().ToList();
                                            List<stack> slst = new List<stack>();
                                            foreach (var r in mystack)
                                            {
                                                stack os = new stack();
                                                os.Rate = r;
                                                var profit = GetProfitLoss(sessionNew, r);
                                                os.Stake = profit;
                                                slst.Add(os);
                                            }
                                            obj.list = slst;
                                            sessionBetsNBookList.sessionBook.Add(obj);
                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = sessionBetsNBookList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetSessionBetsNBookNewForClient")]
        public async Task<IActionResult> GetSessionBetsNBookNewForClient([FromBody] GetSesPreBookRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.SessionId))
                    {

                        SessionBetsNBookList sessionBetsNBookList = new SessionBetsNBookList();
                        sessionBetsNBookList.SessionPF = "0.00";
                        sessionBetsNBookList.SessionTotalProfitLoss = "0.00";

                        SessionBetsListDetail sessionBetsListDetail = new SessionBetsListDetail();

                        if (model.UserId != "" && model.UserId != "0")
                        {
                            var SessionPLData = _gamesService.GetSessionPL(model.MatchId, model.UserId, model.SessionId);

                            if (SessionPLData != null)
                            {
                                if (SessionPLData.Tables.Count > 0)
                                {
                                    if (SessionPLData.Tables[0] != null)
                                    {
                                        if (SessionPLData.Tables[0].Rows.Count > 0)
                                        {
                                            sessionBetsNBookList.SessionPF = SessionPLData.Tables[0].Rows[0][0].ToString();
                                        }
                                    }
                                }
                            }
                        }

                        decimal SessionTotalAmount = 0;
                        string SessionResult = "";

                        var SessionBetHistoryData = _gamesService.GetSessionBetsNew(User.GetUserIdOfLoginUser(), model.MatchId, model.SessionId, model.UserId);

                        if (SessionBetHistoryData != null)
                        {
                            if (SessionBetHistoryData.Tables.Count > 0)
                            {
                                if (SessionBetHistoryData.Tables[1] != null)
                                {
                                    if (SessionBetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        SessionResult = SessionBetHistoryData.Tables[1].Rows[0]["Result"].ToString();
                                    }
                                }

                                if (SessionBetHistoryData.Tables[0] != null)
                                {
                                    if (SessionBetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionBetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            sessionBetsListDetail = new SessionBetsListDetail();
                                            sessionBetsListDetail.SR = SessionBetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                            sessionBetsListDetail.Session = SessionBetHistoryData.Tables[0].Rows[i]["Match"].ToString();
                                            sessionBetsListDetail.Run = SessionBetHistoryData.Tables[0].Rows[i]["Run"].ToString();
                                            sessionBetsListDetail.Rate = SessionBetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            sessionBetsListDetail.Mode = SessionBetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                            sessionBetsListDetail.Amount = SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            sessionBetsListDetail.Client = SessionBetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            sessionBetsListDetail.Date = SessionBetHistoryData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            sessionBetsListDetail.Yes = SessionBetHistoryData.Tables[0].Rows[i]["Yes"].ToString();
                                            sessionBetsListDetail.No = SessionBetHistoryData.Tables[0].Rows[i]["No"].ToString();
                                            sessionBetsListDetail.DecResult = SessionResult;

                                            SessionTotalAmount += Convert.ToDecimal(SessionBetHistoryData.Tables[0].Rows[i]["Amount"].ToString());

                                            sessionBetsNBookList.sessionBetsListDetail.Add(sessionBetsListDetail);
                                        }

                                        if (model.SessionId != "0")
                                        {
                                            sessionBetsNBookList.SessionResult = SessionResult;
                                        }
                                    }
                                }
                            }

                            sessionBetsNBookList.SessionTotalAmount = SessionTotalAmount.ToString();

                            if (SessionResult != "")
                            {
                                var SessionTotalProfitData = _gamesService.GetSessionTotalProfit(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId, model.SessionId);

                                if (SessionTotalProfitData != null)
                                {
                                    if (SessionTotalProfitData.Tables.Count > 0)
                                    {
                                        if (SessionTotalProfitData.Tables[0] != null)
                                        {
                                            if (SessionTotalProfitData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBetsNBookList.SessionTotalProfitLoss = SessionTotalProfitData.Tables[0].Rows[0][0].ToString();
                                            }
                                        }
                                    }
                                }
                            }


                            if (SessionResult != "")
                            {
                                sessionBetsNBookList.SessionPF = _gamesService.GetprofitUser(model.SessionId, long.Parse(User.GetUserIdOfLoginUser()), Int32.Parse(sessionBetsNBookList.SessionResult), model.UserId).ToString();
                            }

                            if (model.SessionId != "0")
                            {
                                long UserId = long.Parse(User.GetUserIdOfLoginUser());
                                List<AdminBetSession> session = new List<AdminBetSession>();
                                List<AdminBetSessionNew> sessionNew = new List<AdminBetSessionNew>();
                                List<AdminBetSessionIdName> sss = new List<AdminBetSessionIdName>();

                                var getSesPreBookData = _gamesService.GetSesPreBookData(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId, model.UserId);
                                DataTable sessionBets = new DataTable();
                                if (getSesPreBookData != null)
                                {
                                    if (getSesPreBookData.Tables.Count > 0)
                                    {
                                        if (getSesPreBookData.Tables[0] != null)
                                        {
                                            if (getSesPreBookData.Tables[0].Rows.Count > 0)
                                            {
                                                sessionBets = getSesPreBookData.Tables[0];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSession obj = new AdminBetSession();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    session.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[1] != null)
                                        {
                                            if (getSesPreBookData.Tables[1].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[1];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionIdName obj = new AdminBetSessionIdName();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.SessionName = sessionBets.Rows[i]["SessionName"].ToString();
                                                    sss.Add(obj);
                                                }
                                            }
                                        }

                                        if (getSesPreBookData.Tables[2] != null)
                                        {
                                            if (getSesPreBookData.Tables[2].Rows.Count > 0)
                                            {
                                                sessionBets = new DataTable();
                                                sessionBets = getSesPreBookData.Tables[2];
                                                for (int i = 0; i < sessionBets.Rows.Count; i++)
                                                {
                                                    AdminBetSessionNew obj = new AdminBetSessionNew();
                                                    obj.Line = Convert.ToInt64(sessionBets.Rows[i]["Line"].ToString());
                                                    obj.Rate = Convert.ToInt32(sessionBets.Rows[i]["Rate"].ToString());
                                                    obj.Amount = Convert.ToDecimal(sessionBets.Rows[i]["Amount"].ToString());
                                                    obj.ActAmount = Convert.ToDecimal(sessionBets.Rows[i]["ActAmount"].ToString());
                                                    obj.UserId = Convert.ToInt64(sessionBets.Rows[i]["UserId"].ToString());
                                                    obj.MatchId = sessionBets.Rows[i]["MatchId"].ToString();
                                                    obj.SessionId = sessionBets.Rows[i]["SessionId"].ToString();
                                                    obj.BetType = sessionBets.Rows[i]["BetType"].ToString();
                                                    obj.MasterChildShare = Convert.ToDecimal(sessionBets.Rows[i]["MasterChildShare"].ToString());
                                                    sessionNew.Add(obj);
                                                }
                                            }
                                        }

                                        foreach (var item in sss)
                                        {
                                            PriSession obj = new PriSession();
                                            obj.id = item.SessionId;
                                            obj.session = item.SessionName;
                                            var Rate = session.Where(s => s.SessionId == item.SessionId).OrderBy(o => o.Rate).Select(d => d.Rate).Distinct().ToList();
                                            List<int> mystack = new List<int>();
                                            foreach (var rt in Rate)
                                            {
                                                for (int i = rt - 5; i < rt + 5; i++)
                                                {
                                                    if (i > 0)
                                                    {
                                                        mystack.Add(i);
                                                    }
                                                }
                                            }
                                            mystack = mystack.Distinct().ToList();
                                            List<stack> slst = new List<stack>();
                                            foreach (var r in mystack)
                                            {
                                                stack os = new stack();
                                                os.Rate = r;
                                                var profit = GetProfitLoss(sessionNew, r);
                                                os.Stake = profit;
                                                slst.Add(os);
                                            }
                                            obj.list = slst;
                                            sessionBetsNBookList.sessionBook.Add(obj);
                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = sessionBetsNBookList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetMSPMD_SOWNER")]
        public async Task<IActionResult> GetMSPMD_SOWNER([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {

                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();
                        MSPMDList_ADL ObjMSPMDList_ADL = new MSPMDList_ADL();
                        MSPMDList_SBA ObjMSPMDList_SBA = new MSPMDList_SBA();
                        MSPMDList_ADM ObjMSPMDList_ADM = new MSPMDList_ADM();
                        MSPMDList_OWNER ObjMSPMDList_OWNER = new MSPMDList_OWNER();
                        MSPMDList_SOWNER ObjMSPMDList_SOWNER = new MSPMDList_SOWNER();


                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();
                        List<MSPMDList_ADL> MSPMDList_ADL = new List<MSPMDList_ADL>();
                        List<MSPMDList_SBA> MSPMDList_SBA = new List<MSPMDList_SBA>();
                        List<MSPMDList_ADM> MSPMDList_ADM = new List<MSPMDList_ADM>();
                        List<MSPMDList_OWNER> MSPMDList_OWNER = new List<MSPMDList_OWNER>();
                        List<MSPMDList_SOWNER> MSPMDList_SOWNER = new List<MSPMDList_SOWNER>();

                        foreach (DataRow row00 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_OWNER = new MSPMDList_OWNER();
                            MSPMDList_ADM = new List<MSPMDList_ADM>();

                            DataRow[] DRAdm = UserListDS.Tables[1].Select("MasterId = '" + row00["UserId"] + "'");

                            foreach (DataRow row0 in DRAdm)
                            {
                                ObjMSPMDList_ADM = new MSPMDList_ADM();
                                MSPMDList_SBA = new List<MSPMDList_SBA>();

                                DataRow[] DRSba = UserListDS.Tables[2].Select("MasterId = '" + row0["UserId"] + "'");

                                foreach (DataRow row in DRSba)
                                {
                                    ObjMSPMDList_SBA = new MSPMDList_SBA();
                                    MSPMDList_ADL = new List<MSPMDList_ADL>();

                                    DataRow[] DRAdl = UserListDS.Tables[3].Select("MasterId = '" + row["UserId"] + "'");

                                    foreach (DataRow row1 in DRAdl)
                                    {
                                        ObjMSPMDList_ADL = new MSPMDList_ADL();
                                        MSPMDList_MDL = new List<MSPMDList_MDL>();
                                        DataRow[] DRMdl = UserListDS.Tables[4].Select("MasterId = '" + row1["UserId"] + "'");

                                        foreach (DataRow row2 in DRMdl)
                                        {
                                            ObjMSPMDList_MDL = new MSPMDList_MDL();
                                            MSPMDList_DL = new List<MSPMDList_DL>();
                                            DataRow[] DRDl = UserListDS.Tables[5].Select("MasterId = '" + row2["UserId"] + "'");

                                            foreach (DataRow row3 in DRDl)
                                            {
                                                ObjMSPMDList_DL = new MSPMDList_DL();

                                                MSPMDList_PL = new List<MSPMDList_PL>();
                                                DataTable dt = new DataTable();
                                                dt = PLMSPMDData.Tables[0].Clone();
                                                DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                                foreach (DataRow dr in result)
                                                {
                                                    object[] rowClient = dr.ItemArray;
                                                    dt.Rows.Add(rowClient);
                                                }

                                                if (dt.Rows.Count > 0)
                                                {
                                                    for (int i = 0; i < dt.Rows.Count; i++)
                                                    {
                                                        ObjMSPMDList_PL = new MSPMDList_PL();

                                                        // PL Section
                                                        ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                                        ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                                        ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                                        ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                                        ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                                        // DL Section
                                                        ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                                        ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                                        ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                                        ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                                        ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                                        ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                                        ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                                        // MDL Section
                                                        ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                                        ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                                        ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                                        ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                                        ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                                        ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                                        ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                                        // ADL Section
                                                        ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                                        ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                                        ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                                        ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                                        ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                                        ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                                        ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                                        // SBA Section
                                                        ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                                        ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                                        ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                                        ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                                        ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                                        ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                                        ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                                        // ADM Section
                                                        ObjMSPMDList_PL.ADMMatchComm = dt.Rows[i]["ADMMatchComm"].ToString();
                                                        ObjMSPMDList_PL.ADMSessionComm = dt.Rows[i]["ADMSessionComm"].ToString();
                                                        ObjMSPMDList_PL.ADMTossComm = dt.Rows[i]["ADMTossComm"].ToString();
                                                        ObjMSPMDList_PL.ADMTotalComm = dt.Rows[i]["ADMTotalComm"].ToString();
                                                        ObjMSPMDList_PL.ADMNetAmount = dt.Rows[i]["ADMNetAmount"].ToString();
                                                        ObjMSPMDList_PL.ADMShareAmount = dt.Rows[i]["ADMShareAmount"].ToString();
                                                        ObjMSPMDList_PL.ADMFinalAmount = dt.Rows[i]["ADMFinalAmount"].ToString();

                                                        // OWNER Section
                                                        ObjMSPMDList_PL.OWNERMatchComm = dt.Rows[i]["OWNERMatchComm"].ToString();
                                                        ObjMSPMDList_PL.OWNERSessionComm = dt.Rows[i]["OWNERSessionComm"].ToString();
                                                        ObjMSPMDList_PL.OWNERTossComm = dt.Rows[i]["OWNERTossComm"].ToString();
                                                        ObjMSPMDList_PL.OWNERTotalComm = dt.Rows[i]["OWNERTotalComm"].ToString();
                                                        ObjMSPMDList_PL.OWNERNetAmount = dt.Rows[i]["OWNERNetAmount"].ToString();
                                                        ObjMSPMDList_PL.OWNERShareAmount = dt.Rows[i]["OWNERShareAmount"].ToString();
                                                        ObjMSPMDList_PL.OWNERFinalAmount = dt.Rows[i]["OWNERFinalAmount"].ToString();

                                                        // SOWNER Section
                                                        ObjMSPMDList_PL.SOWNERMatchComm = dt.Rows[i]["SOWNERMatchComm"].ToString();
                                                        ObjMSPMDList_PL.SOWNERSessionComm = dt.Rows[i]["SOWNERSessionComm"].ToString();
                                                        ObjMSPMDList_PL.SOWNERTossComm = dt.Rows[i]["SOWNERTossComm"].ToString();
                                                        ObjMSPMDList_PL.SOWNERTotalComm = dt.Rows[i]["SOWNERTotalComm"].ToString();
                                                        ObjMSPMDList_PL.SOWNERNetAmount = dt.Rows[i]["SOWNERNetAmount"].ToString();
                                                        ObjMSPMDList_PL.SOWNERShareAmount = dt.Rows[i]["SOWNERShareAmount"].ToString();
                                                        ObjMSPMDList_PL.SOWNERFinalAmount = dt.Rows[i]["SOWNERFinalAmount"].ToString();

                                                        MSPMDList_PL.Add(ObjMSPMDList_PL);
                                                    }

                                                    if (MSPMDList_PL.Count > 0)
                                                    {
                                                        ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                                        ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                                        MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                                        TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                                        TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                                        TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                                        TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                                        TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                                        TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                                        TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                                        TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                                        TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                                        TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                                        TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                                        TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalADMMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalADMSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalADMTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTossComm)).ToString();
                                                        TotalDLSumInfo.TotalADMTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalADMNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalADMShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalADMFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalOWNERMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalOWNERSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalOWNERTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERTossComm)).ToString();
                                                        TotalDLSumInfo.TotalOWNERTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalOWNERNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalOWNERShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalOWNERFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERFinalAmount)).ToString();

                                                        TotalDLSumInfo.TotalSOWNERMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERMatchComm)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERSessionComm)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERTossComm)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERTotalComm)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERNetAmount)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERShareAmount)).ToString();
                                                        TotalDLSumInfo.TotalSOWNERFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SOWNERFinalAmount)).ToString();


                                                        ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                                        ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                                        MSPMDList_DL.Add(ObjMSPMDList_DL);
                                                    }
                                                }
                                            }
                                            if (MSPMDList_DL.Count > 0)
                                            {
                                                ObjMSPMDList_MDL.SAgentCode = row2["UserName"].ToString();
                                                ObjMSPMDList_MDL.SAgentName = row2["Name"].ToString();

                                                MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                                                TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                                                TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                                                TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                                                TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                                                TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                                                TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                                                TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                                                TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                                                TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                                                TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                                                TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                                                TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalADMMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalADMSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalADMTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTossComm)).ToString();
                                                TotalMDLSumInfo.TotalADMTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalADMNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalADMShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalADMFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalOWNERMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalOWNERSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalOWNERTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERTossComm)).ToString();
                                                TotalMDLSumInfo.TotalOWNERTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalOWNERNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalOWNERShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalOWNERFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERFinalAmount)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERMatchComm)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERSessionComm)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERTossComm)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERTotalComm)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERNetAmount)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERShareAmount)).ToString();
                                                TotalMDLSumInfo.TotalSOWNERFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSOWNERFinalAmount)).ToString();


                                                ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                                                ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                                                MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                                            }
                                        }
                                        if (MSPMDList_MDL.Count > 0)
                                        {
                                            ObjMSPMDList_ADL.AdminCode = row1["UserName"].ToString();
                                            ObjMSPMDList_ADL.AdminName = row1["Name"].ToString();

                                            MSPMDTotalSum TotalADLSumInfo = new MSPMDTotalSum();

                                            TotalADLSumInfo.TotalMatchPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMatchPF)).ToString();
                                            TotalADLSumInfo.TotalSessionPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSessionPF)).ToString();
                                            TotalADLSumInfo.TotalTossPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTossPF)).ToString();
                                            TotalADLSumInfo.TotalTotalPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTotalPF)).ToString();
                                            TotalADLSumInfo.TotalDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLMatchComm)).ToString();
                                            TotalADLSumInfo.TotalDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLSessionComm)).ToString();
                                            TotalADLSumInfo.TotalDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTossComm)).ToString();
                                            TotalADLSumInfo.TotalDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTotalComm)).ToString();
                                            TotalADLSumInfo.TotalDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLNetAmount)).ToString();
                                            TotalADLSumInfo.TotalDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLShareAmount)).ToString();
                                            TotalADLSumInfo.TotalDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalMDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLMatchComm)).ToString();
                                            TotalADLSumInfo.TotalMDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLSessionComm)).ToString();
                                            TotalADLSumInfo.TotalMDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTossComm)).ToString();
                                            TotalADLSumInfo.TotalMDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTotalComm)).ToString();
                                            TotalADLSumInfo.TotalMDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLNetAmount)).ToString();
                                            TotalADLSumInfo.TotalMDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLShareAmount)).ToString();
                                            TotalADLSumInfo.TotalMDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalADLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLMatchComm)).ToString();
                                            TotalADLSumInfo.TotalADLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLSessionComm)).ToString();
                                            TotalADLSumInfo.TotalADLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTossComm)).ToString();
                                            TotalADLSumInfo.TotalADLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTotalComm)).ToString();
                                            TotalADLSumInfo.TotalADLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLNetAmount)).ToString();
                                            TotalADLSumInfo.TotalADLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLShareAmount)).ToString();
                                            TotalADLSumInfo.TotalADLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalSBAMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAMatchComm)).ToString();
                                            TotalADLSumInfo.TotalSBASessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBASessionComm)).ToString();
                                            TotalADLSumInfo.TotalSBATossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATossComm)).ToString();
                                            TotalADLSumInfo.TotalSBATotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATotalComm)).ToString();
                                            TotalADLSumInfo.TotalSBANetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBANetAmount)).ToString();
                                            TotalADLSumInfo.TotalSBAShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAShareAmount)).ToString();
                                            TotalADLSumInfo.TotalSBAFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalADMMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMMatchComm)).ToString();
                                            TotalADLSumInfo.TotalADMSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMSessionComm)).ToString();
                                            TotalADLSumInfo.TotalADMTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTossComm)).ToString();
                                            TotalADLSumInfo.TotalADMTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTotalComm)).ToString();
                                            TotalADLSumInfo.TotalADMNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMNetAmount)).ToString();
                                            TotalADLSumInfo.TotalADMShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMShareAmount)).ToString();
                                            TotalADLSumInfo.TotalADMFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalOWNERMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERMatchComm)).ToString();
                                            TotalADLSumInfo.TotalOWNERSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERSessionComm)).ToString();
                                            TotalADLSumInfo.TotalOWNERTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERTossComm)).ToString();
                                            TotalADLSumInfo.TotalOWNERTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERTotalComm)).ToString();
                                            TotalADLSumInfo.TotalOWNERNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERNetAmount)).ToString();
                                            TotalADLSumInfo.TotalOWNERShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERShareAmount)).ToString();
                                            TotalADLSumInfo.TotalOWNERFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERFinalAmount)).ToString();
                                            TotalADLSumInfo.TotalSOWNERMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERMatchComm)).ToString();
                                            TotalADLSumInfo.TotalSOWNERSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERSessionComm)).ToString();
                                            TotalADLSumInfo.TotalSOWNERTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERTossComm)).ToString();
                                            TotalADLSumInfo.TotalSOWNERTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERTotalComm)).ToString();
                                            TotalADLSumInfo.TotalSOWNERNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERNetAmount)).ToString();
                                            TotalADLSumInfo.TotalSOWNERShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERShareAmount)).ToString();
                                            TotalADLSumInfo.TotalSOWNERFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSOWNERFinalAmount)).ToString();

                                            ObjMSPMDList_ADL.MSPMD_MDL = MSPMDList_MDL;
                                            ObjMSPMDList_ADL.TotalADLSumInfo = TotalADLSumInfo;
                                            MSPMDList_ADL.Add(ObjMSPMDList_ADL);
                                        }
                                    }
                                    if (MSPMDList_ADL.Count > 0)
                                    {
                                        ObjMSPMDList_SBA.SBACode = row["UserName"].ToString();
                                        ObjMSPMDList_SBA.SBAName = row["Name"].ToString();

                                        MSPMDTotalSum TotalSBASumInfo = new MSPMDTotalSum();

                                        TotalSBASumInfo.TotalMatchPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMatchPF)).ToString();
                                        TotalSBASumInfo.TotalSessionPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSessionPF)).ToString();
                                        TotalSBASumInfo.TotalTossPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTossPF)).ToString();
                                        TotalSBASumInfo.TotalTotalPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTotalPF)).ToString();
                                        TotalSBASumInfo.TotalDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLMatchComm)).ToString();
                                        TotalSBASumInfo.TotalDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLSessionComm)).ToString();
                                        TotalSBASumInfo.TotalDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTossComm)).ToString();
                                        TotalSBASumInfo.TotalDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTotalComm)).ToString();
                                        TotalSBASumInfo.TotalDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLNetAmount)).ToString();
                                        TotalSBASumInfo.TotalDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLShareAmount)).ToString();
                                        TotalSBASumInfo.TotalDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalMDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLMatchComm)).ToString();
                                        TotalSBASumInfo.TotalMDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLSessionComm)).ToString();
                                        TotalSBASumInfo.TotalMDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTossComm)).ToString();
                                        TotalSBASumInfo.TotalMDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTotalComm)).ToString();
                                        TotalSBASumInfo.TotalMDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLNetAmount)).ToString();
                                        TotalSBASumInfo.TotalMDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLShareAmount)).ToString();
                                        TotalSBASumInfo.TotalMDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalADLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLMatchComm)).ToString();
                                        TotalSBASumInfo.TotalADLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLSessionComm)).ToString();
                                        TotalSBASumInfo.TotalADLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTossComm)).ToString();
                                        TotalSBASumInfo.TotalADLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTotalComm)).ToString();
                                        TotalSBASumInfo.TotalADLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLNetAmount)).ToString();
                                        TotalSBASumInfo.TotalADLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLShareAmount)).ToString();
                                        TotalSBASumInfo.TotalADLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalSBAMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAMatchComm)).ToString();
                                        TotalSBASumInfo.TotalSBASessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBASessionComm)).ToString();
                                        TotalSBASumInfo.TotalSBATossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATossComm)).ToString();
                                        TotalSBASumInfo.TotalSBATotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATotalComm)).ToString();
                                        TotalSBASumInfo.TotalSBANetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBANetAmount)).ToString();
                                        TotalSBASumInfo.TotalSBAShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAShareAmount)).ToString();
                                        TotalSBASumInfo.TotalSBAFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalADMMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMMatchComm)).ToString();
                                        TotalSBASumInfo.TotalADMSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMSessionComm)).ToString();
                                        TotalSBASumInfo.TotalADMTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTossComm)).ToString();
                                        TotalSBASumInfo.TotalADMTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTotalComm)).ToString();
                                        TotalSBASumInfo.TotalADMNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMNetAmount)).ToString();
                                        TotalSBASumInfo.TotalADMShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMShareAmount)).ToString();
                                        TotalSBASumInfo.TotalADMFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalOWNERMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERMatchComm)).ToString();
                                        TotalSBASumInfo.TotalOWNERSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERSessionComm)).ToString();
                                        TotalSBASumInfo.TotalOWNERTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERTossComm)).ToString();
                                        TotalSBASumInfo.TotalOWNERTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERTotalComm)).ToString();
                                        TotalSBASumInfo.TotalOWNERNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERNetAmount)).ToString();
                                        TotalSBASumInfo.TotalOWNERShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERShareAmount)).ToString();
                                        TotalSBASumInfo.TotalOWNERFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERFinalAmount)).ToString();
                                        TotalSBASumInfo.TotalSOWNERMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERMatchComm)).ToString();
                                        TotalSBASumInfo.TotalSOWNERSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERSessionComm)).ToString();
                                        TotalSBASumInfo.TotalSOWNERTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERTossComm)).ToString();
                                        TotalSBASumInfo.TotalSOWNERTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERTotalComm)).ToString();
                                        TotalSBASumInfo.TotalSOWNERNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERNetAmount)).ToString();
                                        TotalSBASumInfo.TotalSOWNERShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERShareAmount)).ToString();
                                        TotalSBASumInfo.TotalSOWNERFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSOWNERFinalAmount)).ToString();

                                        ObjMSPMDList_SBA.MSPMD_ADL = MSPMDList_ADL;
                                        ObjMSPMDList_SBA.TotalSBASumInfo = TotalSBASumInfo;
                                        MSPMDList_SBA.Add(ObjMSPMDList_SBA);
                                    }
                                }
                                if (MSPMDList_SBA.Count > 0)
                                {
                                    ObjMSPMDList_ADM.ADMCode = row0["UserName"].ToString();
                                    ObjMSPMDList_ADM.ADMName = row0["Name"].ToString();

                                    MSPMDTotalSum TotalADMSumInfo = new MSPMDTotalSum();

                                    TotalADMSumInfo.TotalMatchPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMatchPF)).ToString();
                                    TotalADMSumInfo.TotalSessionPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSessionPF)).ToString();
                                    TotalADMSumInfo.TotalTossPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTossPF)).ToString();
                                    TotalADMSumInfo.TotalTotalPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTotalPF)).ToString();
                                    TotalADMSumInfo.TotalDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLMatchComm)).ToString();
                                    TotalADMSumInfo.TotalDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLSessionComm)).ToString();
                                    TotalADMSumInfo.TotalDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTossComm)).ToString();
                                    TotalADMSumInfo.TotalDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTotalComm)).ToString();
                                    TotalADMSumInfo.TotalDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLNetAmount)).ToString();
                                    TotalADMSumInfo.TotalDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLShareAmount)).ToString();
                                    TotalADMSumInfo.TotalDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalMDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLMatchComm)).ToString();
                                    TotalADMSumInfo.TotalMDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLSessionComm)).ToString();
                                    TotalADMSumInfo.TotalMDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTossComm)).ToString();
                                    TotalADMSumInfo.TotalMDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTotalComm)).ToString();
                                    TotalADMSumInfo.TotalMDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLNetAmount)).ToString();
                                    TotalADMSumInfo.TotalMDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLShareAmount)).ToString();
                                    TotalADMSumInfo.TotalMDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalADLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLMatchComm)).ToString();
                                    TotalADMSumInfo.TotalADLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLSessionComm)).ToString();
                                    TotalADMSumInfo.TotalADLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTossComm)).ToString();
                                    TotalADMSumInfo.TotalADLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTotalComm)).ToString();
                                    TotalADMSumInfo.TotalADLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLNetAmount)).ToString();
                                    TotalADMSumInfo.TotalADLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLShareAmount)).ToString();
                                    TotalADMSumInfo.TotalADLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalSBAMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAMatchComm)).ToString();
                                    TotalADMSumInfo.TotalSBASessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBASessionComm)).ToString();
                                    TotalADMSumInfo.TotalSBATossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATossComm)).ToString();
                                    TotalADMSumInfo.TotalSBATotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATotalComm)).ToString();
                                    TotalADMSumInfo.TotalSBANetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBANetAmount)).ToString();
                                    TotalADMSumInfo.TotalSBAShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAShareAmount)).ToString();
                                    TotalADMSumInfo.TotalSBAFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalADMMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMMatchComm)).ToString();
                                    TotalADMSumInfo.TotalADMSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMSessionComm)).ToString();
                                    TotalADMSumInfo.TotalADMTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTossComm)).ToString();
                                    TotalADMSumInfo.TotalADMTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTotalComm)).ToString();
                                    TotalADMSumInfo.TotalADMNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMNetAmount)).ToString();
                                    TotalADMSumInfo.TotalADMShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMShareAmount)).ToString();
                                    TotalADMSumInfo.TotalADMFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalOWNERMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERMatchComm)).ToString();
                                    TotalADMSumInfo.TotalOWNERSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERSessionComm)).ToString();
                                    TotalADMSumInfo.TotalOWNERTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERTossComm)).ToString();
                                    TotalADMSumInfo.TotalOWNERTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERTotalComm)).ToString();
                                    TotalADMSumInfo.TotalOWNERNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERNetAmount)).ToString();
                                    TotalADMSumInfo.TotalOWNERShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERShareAmount)).ToString();
                                    TotalADMSumInfo.TotalOWNERFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERFinalAmount)).ToString();
                                    TotalADMSumInfo.TotalSOWNERMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERMatchComm)).ToString();
                                    TotalADMSumInfo.TotalSOWNERSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERSessionComm)).ToString();
                                    TotalADMSumInfo.TotalSOWNERTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERTossComm)).ToString();
                                    TotalADMSumInfo.TotalSOWNERTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERTotalComm)).ToString();
                                    TotalADMSumInfo.TotalSOWNERNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERNetAmount)).ToString();
                                    TotalADMSumInfo.TotalSOWNERShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERShareAmount)).ToString();
                                    TotalADMSumInfo.TotalSOWNERFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSOWNERFinalAmount)).ToString();

                                    ObjMSPMDList_ADM.MSPMD_SBA = MSPMDList_SBA;
                                    ObjMSPMDList_ADM.TotalADMSumInfo = TotalADMSumInfo;
                                    MSPMDList_ADM.Add(ObjMSPMDList_ADM);

                                }
                            }
                            if (MSPMDList_ADM.Count > 0)
                            {
                                ObjMSPMDList_OWNER.OWNERCode = row00["UserName"].ToString();
                                ObjMSPMDList_OWNER.OWNERName = row00["Name"].ToString();

                                MSPMDTotalSum TotalOWNERSumInfo = new MSPMDTotalSum();

                                TotalOWNERSumInfo.TotalMatchPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMatchPF)).ToString();
                                TotalOWNERSumInfo.TotalSessionPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSessionPF)).ToString();
                                TotalOWNERSumInfo.TotalTossPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalTossPF)).ToString();
                                TotalOWNERSumInfo.TotalTotalPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalTotalPF)).ToString();
                                TotalOWNERSumInfo.TotalDLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalDLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalDLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLTossComm)).ToString();
                                TotalOWNERSumInfo.TotalDLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalDLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalDLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalDLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalMDLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalMDLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalMDLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLTossComm)).ToString();
                                TotalOWNERSumInfo.TotalMDLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalMDLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalMDLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalMDLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalADLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalADLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalADLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLTossComm)).ToString();
                                TotalOWNERSumInfo.TotalADLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalADLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalADLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalADLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalSBAMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalSBASessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBASessionComm)).ToString();
                                TotalOWNERSumInfo.TotalSBATossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBATossComm)).ToString();
                                TotalOWNERSumInfo.TotalSBATotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBATotalComm)).ToString();
                                TotalOWNERSumInfo.TotalSBANetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBANetAmount)).ToString();
                                TotalOWNERSumInfo.TotalSBAShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalSBAFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalADMMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalADMSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalADMTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMTossComm)).ToString();
                                TotalOWNERSumInfo.TotalADMTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalADMNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalADMShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalADMFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalOWNERMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalOWNERSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalOWNERTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERTossComm)).ToString();
                                TotalOWNERSumInfo.TotalOWNERTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalOWNERNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalOWNERShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalOWNERFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERFinalAmount)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERMatchComm)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERSessionComm)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERTossComm)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERTotalComm)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERNetAmount)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERShareAmount)).ToString();
                                TotalOWNERSumInfo.TotalSOWNERFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSOWNERFinalAmount)).ToString();

                                ObjMSPMDList_OWNER.MSPMD_ADM = MSPMDList_ADM;
                                ObjMSPMDList_OWNER.TotalOWNERSumInfo = TotalOWNERSumInfo;
                                MSPMDList_OWNER.Add(ObjMSPMDList_OWNER);

                            }
                        }
                        if (MSPMDList_OWNER.Count > 0)
                        {
                            ObjMSPMDList_SOWNER.SOWNERCode = User.GetUserNameOfLoginUser().ToString();
                            ObjMSPMDList_SOWNER.SOWNERName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalSOWNERSumInfo = new MSPMDTotalSum();

                            TotalSOWNERSumInfo.TotalMatchPF = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMatchPF)).ToString();
                            TotalSOWNERSumInfo.TotalSessionPF = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSessionPF)).ToString();
                            TotalSOWNERSumInfo.TotalTossPF = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalTossPF)).ToString();
                            TotalSOWNERSumInfo.TotalTotalPF = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalTotalPF)).ToString();
                            TotalSOWNERSumInfo.TotalDLMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalDLSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalDLTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalDLTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalDLNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalDLShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalDLFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalDLFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalMDLMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalMDLSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalMDLTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalMDLTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalMDLNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalMDLShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalMDLFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalMDLFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADLMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalADLSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalADLTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalADLTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalADLNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADLShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADLFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADLFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSBAMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBAMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalSBASessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBASessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalSBATossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBATossComm)).ToString();
                            TotalSOWNERSumInfo.TotalSBATotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBATotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalSBANetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBANetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSBAShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBAShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSBAFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSBAFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADMMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalADMSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalADMTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalADMTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalADMNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADMShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalADMFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalADMFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalOWNERFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalOWNERFinalAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERMatchComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERMatchComm)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERSessionComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERSessionComm)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERTossComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERTossComm)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERTotalComm = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERTotalComm)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERNetAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERNetAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERShareAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERShareAmount)).ToString();
                            TotalSOWNERSumInfo.TotalSOWNERFinalAmount = MSPMDList_OWNER.Sum(x => Convert.ToDecimal(x.TotalOWNERSumInfo.TotalSOWNERFinalAmount)).ToString();

                            ObjMSPMDList_SOWNER.MSPMD_OWNER = MSPMDList_OWNER;
                            ObjMSPMDList_SOWNER.TotalSOWNERSumInfo = TotalSOWNERSumInfo;
                            MSPMDList_SOWNER.Add(ObjMSPMDList_SOWNER);

                        }

                        response = Ok(new { Data = MSPMDList_SOWNER, Status = ResponseStatus.Success });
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
        [Route("GetMSPMD_OWNER")]
        public async Task<IActionResult> GetMSPMD_OWNER([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "OWNER")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {

                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();
                        MSPMDList_ADL ObjMSPMDList_ADL = new MSPMDList_ADL();
                        MSPMDList_SBA ObjMSPMDList_SBA = new MSPMDList_SBA();
                        MSPMDList_ADM ObjMSPMDList_ADM = new MSPMDList_ADM();
                        MSPMDList_OWNER ObjMSPMDList_OWNER = new MSPMDList_OWNER();

                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();
                        List<MSPMDList_ADL> MSPMDList_ADL = new List<MSPMDList_ADL>();
                        List<MSPMDList_SBA> MSPMDList_SBA = new List<MSPMDList_SBA>();
                        List<MSPMDList_ADM> MSPMDList_ADM = new List<MSPMDList_ADM>();
                        List<MSPMDList_OWNER> MSPMDList_OWNER = new List<MSPMDList_OWNER>();

                        foreach (DataRow row0 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_ADM = new MSPMDList_ADM();
                            MSPMDList_SBA = new List<MSPMDList_SBA>();

                            DataRow[] DRSba = UserListDS.Tables[1].Select("MasterId = '" + row0["UserId"] + "'");

                            foreach (DataRow row in DRSba)
                            {
                                ObjMSPMDList_SBA = new MSPMDList_SBA();
                                MSPMDList_ADL = new List<MSPMDList_ADL>();

                                DataRow[] DRAdl = UserListDS.Tables[2].Select("MasterId = '" + row["UserId"] + "'");

                                foreach (DataRow row1 in DRAdl)
                                {
                                    ObjMSPMDList_ADL = new MSPMDList_ADL();
                                    MSPMDList_MDL = new List<MSPMDList_MDL>();
                                    DataRow[] DRMdl = UserListDS.Tables[3].Select("MasterId = '" + row1["UserId"] + "'");

                                    foreach (DataRow row2 in DRMdl)
                                    {
                                        ObjMSPMDList_MDL = new MSPMDList_MDL();
                                        MSPMDList_DL = new List<MSPMDList_DL>();
                                        DataRow[] DRDl = UserListDS.Tables[4].Select("MasterId = '" + row2["UserId"] + "'");

                                        foreach (DataRow row3 in DRDl)
                                        {
                                            ObjMSPMDList_DL = new MSPMDList_DL();

                                            MSPMDList_PL = new List<MSPMDList_PL>();
                                            DataTable dt = new DataTable();
                                            dt = PLMSPMDData.Tables[0].Clone();
                                            DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                            foreach (DataRow dr in result)
                                            {
                                                object[] rowClient = dr.ItemArray;
                                                dt.Rows.Add(rowClient);
                                            }

                                            if (dt.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < dt.Rows.Count; i++)
                                                {
                                                    ObjMSPMDList_PL = new MSPMDList_PL();

                                                    // PL Section
                                                    ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                                    ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                                    ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                                    ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                                    ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                                    // DL Section
                                                    ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                                    ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                                    ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                                    ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                                    ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                                    ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                                    ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                                    // MDL Section
                                                    ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                                    ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                                    ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                                    ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                                    ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                                    ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                                    ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                                    // ADL Section
                                                    ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                                    ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                                    ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                                    ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                                    ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                                    ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                                    ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                                    // SBA Section
                                                    ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                                    ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                                    ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                                    ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                                    ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                                    ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                                    ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                                    // ADM Section
                                                    ObjMSPMDList_PL.ADMMatchComm = dt.Rows[i]["ADMMatchComm"].ToString();
                                                    ObjMSPMDList_PL.ADMSessionComm = dt.Rows[i]["ADMSessionComm"].ToString();
                                                    ObjMSPMDList_PL.ADMTossComm = dt.Rows[i]["ADMTossComm"].ToString();
                                                    ObjMSPMDList_PL.ADMTotalComm = dt.Rows[i]["ADMTotalComm"].ToString();
                                                    ObjMSPMDList_PL.ADMNetAmount = dt.Rows[i]["ADMNetAmount"].ToString();
                                                    ObjMSPMDList_PL.ADMShareAmount = dt.Rows[i]["ADMShareAmount"].ToString();
                                                    ObjMSPMDList_PL.ADMFinalAmount = dt.Rows[i]["ADMFinalAmount"].ToString();

                                                    // OWNER Section
                                                    ObjMSPMDList_PL.OWNERMatchComm = dt.Rows[i]["OWNERMatchComm"].ToString();
                                                    ObjMSPMDList_PL.OWNERSessionComm = dt.Rows[i]["OWNERSessionComm"].ToString();
                                                    ObjMSPMDList_PL.OWNERTossComm = dt.Rows[i]["OWNERTossComm"].ToString();
                                                    ObjMSPMDList_PL.OWNERTotalComm = dt.Rows[i]["OWNERTotalComm"].ToString();
                                                    ObjMSPMDList_PL.OWNERNetAmount = dt.Rows[i]["OWNERNetAmount"].ToString();
                                                    ObjMSPMDList_PL.OWNERShareAmount = dt.Rows[i]["OWNERShareAmount"].ToString();
                                                    ObjMSPMDList_PL.OWNERFinalAmount = dt.Rows[i]["OWNERFinalAmount"].ToString();

                                                    MSPMDList_PL.Add(ObjMSPMDList_PL);
                                                }

                                                if (MSPMDList_PL.Count > 0)
                                                {
                                                    ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                                    ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                                    MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                                    TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                                    TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                                    TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                                    TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                                    TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                                    TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                                    TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                                    TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                                    TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                                    TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                                    TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                                    TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                                    TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                                    TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                                    TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                                    TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                                    TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                                    TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                                    TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                                    TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                                    TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                                    TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                                    TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                                    TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                                    TotalDLSumInfo.TotalADMMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalADMSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMSessionComm)).ToString();
                                                    TotalDLSumInfo.TotalADMTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTossComm)).ToString();
                                                    TotalDLSumInfo.TotalADMTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTotalComm)).ToString();
                                                    TotalDLSumInfo.TotalADMNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMNetAmount)).ToString();
                                                    TotalDLSumInfo.TotalADMShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalADMFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMFinalAmount)).ToString();

                                                    TotalDLSumInfo.TotalOWNERMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERMatchComm)).ToString();
                                                    TotalDLSumInfo.TotalOWNERSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERSessionComm)).ToString();
                                                    TotalDLSumInfo.TotalOWNERTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERTossComm)).ToString();
                                                    TotalDLSumInfo.TotalOWNERTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERTotalComm)).ToString();
                                                    TotalDLSumInfo.TotalOWNERNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERNetAmount)).ToString();
                                                    TotalDLSumInfo.TotalOWNERShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERShareAmount)).ToString();
                                                    TotalDLSumInfo.TotalOWNERFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.OWNERFinalAmount)).ToString();

                                                    ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                                    ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                                    MSPMDList_DL.Add(ObjMSPMDList_DL);
                                                }
                                            }
                                        }
                                        if (MSPMDList_DL.Count > 0)
                                        {
                                            ObjMSPMDList_MDL.SAgentCode = row2["UserName"].ToString();
                                            ObjMSPMDList_MDL.SAgentName = row2["Name"].ToString();

                                            MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                                            TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                                            TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                                            TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                                            TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                                            TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                                            TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                                            TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                                            TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                                            TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                                            TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                                            TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                                            TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                                            TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                                            TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                                            TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                                            TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                                            TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                                            TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                                            TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                                            TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                                            TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                                            TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                                            TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                                            TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();
                                            TotalMDLSumInfo.TotalADMMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalADMSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMSessionComm)).ToString();
                                            TotalMDLSumInfo.TotalADMTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTossComm)).ToString();
                                            TotalMDLSumInfo.TotalADMTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTotalComm)).ToString();
                                            TotalMDLSumInfo.TotalADMNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMNetAmount)).ToString();
                                            TotalMDLSumInfo.TotalADMShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalADMFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMFinalAmount)).ToString();
                                            TotalMDLSumInfo.TotalOWNERMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERMatchComm)).ToString();
                                            TotalMDLSumInfo.TotalOWNERSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERSessionComm)).ToString();
                                            TotalMDLSumInfo.TotalOWNERTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERTossComm)).ToString();
                                            TotalMDLSumInfo.TotalOWNERTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERTotalComm)).ToString();
                                            TotalMDLSumInfo.TotalOWNERNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERNetAmount)).ToString();
                                            TotalMDLSumInfo.TotalOWNERShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERShareAmount)).ToString();
                                            TotalMDLSumInfo.TotalOWNERFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalOWNERFinalAmount)).ToString();

                                            ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                                            ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                                            MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                                        }
                                    }
                                    if (MSPMDList_MDL.Count > 0)
                                    {
                                        ObjMSPMDList_ADL.AdminCode = row1["UserName"].ToString();
                                        ObjMSPMDList_ADL.AdminName = row1["Name"].ToString();

                                        MSPMDTotalSum TotalADLSumInfo = new MSPMDTotalSum();

                                        TotalADLSumInfo.TotalMatchPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMatchPF)).ToString();
                                        TotalADLSumInfo.TotalSessionPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSessionPF)).ToString();
                                        TotalADLSumInfo.TotalTossPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTossPF)).ToString();
                                        TotalADLSumInfo.TotalTotalPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTotalPF)).ToString();
                                        TotalADLSumInfo.TotalDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLMatchComm)).ToString();
                                        TotalADLSumInfo.TotalDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLSessionComm)).ToString();
                                        TotalADLSumInfo.TotalDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTossComm)).ToString();
                                        TotalADLSumInfo.TotalDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTotalComm)).ToString();
                                        TotalADLSumInfo.TotalDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLNetAmount)).ToString();
                                        TotalADLSumInfo.TotalDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLShareAmount)).ToString();
                                        TotalADLSumInfo.TotalDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLFinalAmount)).ToString();
                                        TotalADLSumInfo.TotalMDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLMatchComm)).ToString();
                                        TotalADLSumInfo.TotalMDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLSessionComm)).ToString();
                                        TotalADLSumInfo.TotalMDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTossComm)).ToString();
                                        TotalADLSumInfo.TotalMDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTotalComm)).ToString();
                                        TotalADLSumInfo.TotalMDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLNetAmount)).ToString();
                                        TotalADLSumInfo.TotalMDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLShareAmount)).ToString();
                                        TotalADLSumInfo.TotalMDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLFinalAmount)).ToString();
                                        TotalADLSumInfo.TotalADLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLMatchComm)).ToString();
                                        TotalADLSumInfo.TotalADLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLSessionComm)).ToString();
                                        TotalADLSumInfo.TotalADLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTossComm)).ToString();
                                        TotalADLSumInfo.TotalADLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTotalComm)).ToString();
                                        TotalADLSumInfo.TotalADLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLNetAmount)).ToString();
                                        TotalADLSumInfo.TotalADLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLShareAmount)).ToString();
                                        TotalADLSumInfo.TotalADLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLFinalAmount)).ToString();
                                        TotalADLSumInfo.TotalSBAMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAMatchComm)).ToString();
                                        TotalADLSumInfo.TotalSBASessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBASessionComm)).ToString();
                                        TotalADLSumInfo.TotalSBATossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATossComm)).ToString();
                                        TotalADLSumInfo.TotalSBATotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATotalComm)).ToString();
                                        TotalADLSumInfo.TotalSBANetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBANetAmount)).ToString();
                                        TotalADLSumInfo.TotalSBAShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAShareAmount)).ToString();
                                        TotalADLSumInfo.TotalSBAFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAFinalAmount)).ToString();
                                        TotalADLSumInfo.TotalADMMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMMatchComm)).ToString();
                                        TotalADLSumInfo.TotalADMSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMSessionComm)).ToString();
                                        TotalADLSumInfo.TotalADMTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTossComm)).ToString();
                                        TotalADLSumInfo.TotalADMTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTotalComm)).ToString();
                                        TotalADLSumInfo.TotalADMNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMNetAmount)).ToString();
                                        TotalADLSumInfo.TotalADMShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMShareAmount)).ToString();
                                        TotalADLSumInfo.TotalADMFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMFinalAmount)).ToString();
                                        TotalADLSumInfo.TotalOWNERMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERMatchComm)).ToString();
                                        TotalADLSumInfo.TotalOWNERSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERSessionComm)).ToString();
                                        TotalADLSumInfo.TotalOWNERTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERTossComm)).ToString();
                                        TotalADLSumInfo.TotalOWNERTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERTotalComm)).ToString();
                                        TotalADLSumInfo.TotalOWNERNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERNetAmount)).ToString();
                                        TotalADLSumInfo.TotalOWNERShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERShareAmount)).ToString();
                                        TotalADLSumInfo.TotalOWNERFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalOWNERFinalAmount)).ToString();

                                        ObjMSPMDList_ADL.MSPMD_MDL = MSPMDList_MDL;
                                        ObjMSPMDList_ADL.TotalADLSumInfo = TotalADLSumInfo;
                                        MSPMDList_ADL.Add(ObjMSPMDList_ADL);
                                    }
                                }
                                if (MSPMDList_ADL.Count > 0)
                                {
                                    ObjMSPMDList_SBA.SBACode = row["UserName"].ToString();
                                    ObjMSPMDList_SBA.SBAName = row["Name"].ToString();

                                    MSPMDTotalSum TotalSBASumInfo = new MSPMDTotalSum();

                                    TotalSBASumInfo.TotalMatchPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMatchPF)).ToString();
                                    TotalSBASumInfo.TotalSessionPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSessionPF)).ToString();
                                    TotalSBASumInfo.TotalTossPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTossPF)).ToString();
                                    TotalSBASumInfo.TotalTotalPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTotalPF)).ToString();
                                    TotalSBASumInfo.TotalDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLMatchComm)).ToString();
                                    TotalSBASumInfo.TotalDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLSessionComm)).ToString();
                                    TotalSBASumInfo.TotalDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTossComm)).ToString();
                                    TotalSBASumInfo.TotalDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTotalComm)).ToString();
                                    TotalSBASumInfo.TotalDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLNetAmount)).ToString();
                                    TotalSBASumInfo.TotalDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLShareAmount)).ToString();
                                    TotalSBASumInfo.TotalDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLFinalAmount)).ToString();
                                    TotalSBASumInfo.TotalMDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLMatchComm)).ToString();
                                    TotalSBASumInfo.TotalMDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLSessionComm)).ToString();
                                    TotalSBASumInfo.TotalMDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTossComm)).ToString();
                                    TotalSBASumInfo.TotalMDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTotalComm)).ToString();
                                    TotalSBASumInfo.TotalMDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLNetAmount)).ToString();
                                    TotalSBASumInfo.TotalMDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLShareAmount)).ToString();
                                    TotalSBASumInfo.TotalMDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLFinalAmount)).ToString();
                                    TotalSBASumInfo.TotalADLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLMatchComm)).ToString();
                                    TotalSBASumInfo.TotalADLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLSessionComm)).ToString();
                                    TotalSBASumInfo.TotalADLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTossComm)).ToString();
                                    TotalSBASumInfo.TotalADLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTotalComm)).ToString();
                                    TotalSBASumInfo.TotalADLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLNetAmount)).ToString();
                                    TotalSBASumInfo.TotalADLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLShareAmount)).ToString();
                                    TotalSBASumInfo.TotalADLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLFinalAmount)).ToString();
                                    TotalSBASumInfo.TotalSBAMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAMatchComm)).ToString();
                                    TotalSBASumInfo.TotalSBASessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBASessionComm)).ToString();
                                    TotalSBASumInfo.TotalSBATossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATossComm)).ToString();
                                    TotalSBASumInfo.TotalSBATotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATotalComm)).ToString();
                                    TotalSBASumInfo.TotalSBANetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBANetAmount)).ToString();
                                    TotalSBASumInfo.TotalSBAShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAShareAmount)).ToString();
                                    TotalSBASumInfo.TotalSBAFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAFinalAmount)).ToString();
                                    TotalSBASumInfo.TotalADMMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMMatchComm)).ToString();
                                    TotalSBASumInfo.TotalADMSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMSessionComm)).ToString();
                                    TotalSBASumInfo.TotalADMTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTossComm)).ToString();
                                    TotalSBASumInfo.TotalADMTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTotalComm)).ToString();
                                    TotalSBASumInfo.TotalADMNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMNetAmount)).ToString();
                                    TotalSBASumInfo.TotalADMShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMShareAmount)).ToString();
                                    TotalSBASumInfo.TotalADMFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMFinalAmount)).ToString();
                                    TotalSBASumInfo.TotalOWNERMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERMatchComm)).ToString();
                                    TotalSBASumInfo.TotalOWNERSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERSessionComm)).ToString();
                                    TotalSBASumInfo.TotalOWNERTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERTossComm)).ToString();
                                    TotalSBASumInfo.TotalOWNERTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERTotalComm)).ToString();
                                    TotalSBASumInfo.TotalOWNERNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERNetAmount)).ToString();
                                    TotalSBASumInfo.TotalOWNERShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERShareAmount)).ToString();
                                    TotalSBASumInfo.TotalOWNERFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalOWNERFinalAmount)).ToString();

                                    ObjMSPMDList_SBA.MSPMD_ADL = MSPMDList_ADL;
                                    ObjMSPMDList_SBA.TotalSBASumInfo = TotalSBASumInfo;
                                    MSPMDList_SBA.Add(ObjMSPMDList_SBA);
                                }
                            }
                            if (MSPMDList_SBA.Count > 0)
                            {
                                ObjMSPMDList_ADM.ADMCode = row0["UserName"].ToString();
                                ObjMSPMDList_ADM.ADMName = row0["Name"].ToString();

                                MSPMDTotalSum TotalADMSumInfo = new MSPMDTotalSum();

                                TotalADMSumInfo.TotalMatchPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMatchPF)).ToString();
                                TotalADMSumInfo.TotalSessionPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSessionPF)).ToString();
                                TotalADMSumInfo.TotalTossPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTossPF)).ToString();
                                TotalADMSumInfo.TotalTotalPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTotalPF)).ToString();
                                TotalADMSumInfo.TotalDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLMatchComm)).ToString();
                                TotalADMSumInfo.TotalDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLSessionComm)).ToString();
                                TotalADMSumInfo.TotalDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTossComm)).ToString();
                                TotalADMSumInfo.TotalDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTotalComm)).ToString();
                                TotalADMSumInfo.TotalDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLNetAmount)).ToString();
                                TotalADMSumInfo.TotalDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLShareAmount)).ToString();
                                TotalADMSumInfo.TotalDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLFinalAmount)).ToString();
                                TotalADMSumInfo.TotalMDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLMatchComm)).ToString();
                                TotalADMSumInfo.TotalMDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLSessionComm)).ToString();
                                TotalADMSumInfo.TotalMDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTossComm)).ToString();
                                TotalADMSumInfo.TotalMDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTotalComm)).ToString();
                                TotalADMSumInfo.TotalMDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLNetAmount)).ToString();
                                TotalADMSumInfo.TotalMDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLShareAmount)).ToString();
                                TotalADMSumInfo.TotalMDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLFinalAmount)).ToString();
                                TotalADMSumInfo.TotalADLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLMatchComm)).ToString();
                                TotalADMSumInfo.TotalADLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLSessionComm)).ToString();
                                TotalADMSumInfo.TotalADLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTossComm)).ToString();
                                TotalADMSumInfo.TotalADLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTotalComm)).ToString();
                                TotalADMSumInfo.TotalADLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLNetAmount)).ToString();
                                TotalADMSumInfo.TotalADLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLShareAmount)).ToString();
                                TotalADMSumInfo.TotalADLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLFinalAmount)).ToString();
                                TotalADMSumInfo.TotalSBAMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAMatchComm)).ToString();
                                TotalADMSumInfo.TotalSBASessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBASessionComm)).ToString();
                                TotalADMSumInfo.TotalSBATossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATossComm)).ToString();
                                TotalADMSumInfo.TotalSBATotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATotalComm)).ToString();
                                TotalADMSumInfo.TotalSBANetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBANetAmount)).ToString();
                                TotalADMSumInfo.TotalSBAShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAShareAmount)).ToString();
                                TotalADMSumInfo.TotalSBAFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAFinalAmount)).ToString();
                                TotalADMSumInfo.TotalADMMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMMatchComm)).ToString();
                                TotalADMSumInfo.TotalADMSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMSessionComm)).ToString();
                                TotalADMSumInfo.TotalADMTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTossComm)).ToString();
                                TotalADMSumInfo.TotalADMTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTotalComm)).ToString();
                                TotalADMSumInfo.TotalADMNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMNetAmount)).ToString();
                                TotalADMSumInfo.TotalADMShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMShareAmount)).ToString();
                                TotalADMSumInfo.TotalADMFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMFinalAmount)).ToString();
                                TotalADMSumInfo.TotalOWNERMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERMatchComm)).ToString();
                                TotalADMSumInfo.TotalOWNERSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERSessionComm)).ToString();
                                TotalADMSumInfo.TotalOWNERTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERTossComm)).ToString();
                                TotalADMSumInfo.TotalOWNERTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERTotalComm)).ToString();
                                TotalADMSumInfo.TotalOWNERNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERNetAmount)).ToString();
                                TotalADMSumInfo.TotalOWNERShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERShareAmount)).ToString();
                                TotalADMSumInfo.TotalOWNERFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalOWNERFinalAmount)).ToString();

                                ObjMSPMDList_ADM.MSPMD_SBA = MSPMDList_SBA;
                                ObjMSPMDList_ADM.TotalADMSumInfo = TotalADMSumInfo;
                                MSPMDList_ADM.Add(ObjMSPMDList_ADM);

                            }
                        }
                        if (MSPMDList_ADM.Count > 0)
                        {
                            ObjMSPMDList_OWNER.OWNERName = User.GetUserNameOfLoginUser().ToString();
                            ObjMSPMDList_OWNER.OWNERName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalOWNERSumInfo = new MSPMDTotalSum();

                            TotalOWNERSumInfo.TotalMatchPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMatchPF)).ToString();
                            TotalOWNERSumInfo.TotalSessionPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSessionPF)).ToString();
                            TotalOWNERSumInfo.TotalTossPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalTossPF)).ToString();
                            TotalOWNERSumInfo.TotalTotalPF = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalTotalPF)).ToString();
                            TotalOWNERSumInfo.TotalDLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalDLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLSessionComm)).ToString();
                            TotalOWNERSumInfo.TotalDLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLTossComm)).ToString();
                            TotalOWNERSumInfo.TotalDLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLTotalComm)).ToString();
                            TotalOWNERSumInfo.TotalDLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLNetAmount)).ToString();
                            TotalOWNERSumInfo.TotalDLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalDLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalDLFinalAmount)).ToString();
                            TotalOWNERSumInfo.TotalMDLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalMDLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLSessionComm)).ToString();
                            TotalOWNERSumInfo.TotalMDLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLTossComm)).ToString();
                            TotalOWNERSumInfo.TotalMDLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLTotalComm)).ToString();
                            TotalOWNERSumInfo.TotalMDLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLNetAmount)).ToString();
                            TotalOWNERSumInfo.TotalMDLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalMDLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalMDLFinalAmount)).ToString();
                            TotalOWNERSumInfo.TotalADLMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalADLSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLSessionComm)).ToString();
                            TotalOWNERSumInfo.TotalADLTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLTossComm)).ToString();
                            TotalOWNERSumInfo.TotalADLTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLTotalComm)).ToString();
                            TotalOWNERSumInfo.TotalADLNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLNetAmount)).ToString();
                            TotalOWNERSumInfo.TotalADLShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalADLFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADLFinalAmount)).ToString();
                            TotalOWNERSumInfo.TotalSBAMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalSBASessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBASessionComm)).ToString();
                            TotalOWNERSumInfo.TotalSBATossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBATossComm)).ToString();
                            TotalOWNERSumInfo.TotalSBATotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBATotalComm)).ToString();
                            TotalOWNERSumInfo.TotalSBANetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBANetAmount)).ToString();
                            TotalOWNERSumInfo.TotalSBAShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalSBAFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalSBAFinalAmount)).ToString();
                            TotalOWNERSumInfo.TotalADMMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalADMSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMSessionComm)).ToString();
                            TotalOWNERSumInfo.TotalADMTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMTossComm)).ToString();
                            TotalOWNERSumInfo.TotalADMTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMTotalComm)).ToString();
                            TotalOWNERSumInfo.TotalADMNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMNetAmount)).ToString();
                            TotalOWNERSumInfo.TotalADMShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalADMFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalADMFinalAmount)).ToString();
                            TotalOWNERSumInfo.TotalOWNERMatchComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERMatchComm)).ToString();
                            TotalOWNERSumInfo.TotalOWNERSessionComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERSessionComm)).ToString();
                            TotalOWNERSumInfo.TotalOWNERTossComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERTossComm)).ToString();
                            TotalOWNERSumInfo.TotalOWNERTotalComm = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERTotalComm)).ToString();
                            TotalOWNERSumInfo.TotalOWNERNetAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERNetAmount)).ToString();
                            TotalOWNERSumInfo.TotalOWNERShareAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERShareAmount)).ToString();
                            TotalOWNERSumInfo.TotalOWNERFinalAmount = MSPMDList_ADM.Sum(x => Convert.ToDecimal(x.TotalADMSumInfo.TotalOWNERFinalAmount)).ToString();

                            ObjMSPMDList_OWNER.MSPMD_ADM = MSPMDList_ADM;
                            ObjMSPMDList_OWNER.TotalOWNERSumInfo = TotalOWNERSumInfo;
                            MSPMDList_OWNER.Add(ObjMSPMDList_OWNER);

                        }

                        response = Ok(new { Data = MSPMDList_OWNER, Status = ResponseStatus.Success });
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
        [Route("GetMSPMD_ADM")]
        public async Task<IActionResult> GetMSPMD_ADM([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "ADM")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {

                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();
                        MSPMDList_ADL ObjMSPMDList_ADL = new MSPMDList_ADL();
                        MSPMDList_SBA ObjMSPMDList_SBA = new MSPMDList_SBA();
                        MSPMDList_ADM ObjMSPMDList_ADM = new MSPMDList_ADM();


                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();
                        List<MSPMDList_ADL> MSPMDList_ADL = new List<MSPMDList_ADL>();
                        List<MSPMDList_SBA> MSPMDList_SBA = new List<MSPMDList_SBA>();
                        List<MSPMDList_ADM> MSPMDList_ADM = new List<MSPMDList_ADM>();

                        foreach (DataRow row in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_SBA = new MSPMDList_SBA();
                            MSPMDList_ADL = new List<MSPMDList_ADL>();

                            DataRow[] DRAdl = UserListDS.Tables[1].Select("MasterId = '" + row["UserId"] + "'");

                            foreach (DataRow row1 in DRAdl)
                            {
                                ObjMSPMDList_ADL = new MSPMDList_ADL();
                                MSPMDList_MDL = new List<MSPMDList_MDL>();
                                DataRow[] DRMdl = UserListDS.Tables[2].Select("MasterId = '" + row1["UserId"] + "'");

                                foreach (DataRow row2 in DRMdl)
                                {
                                    ObjMSPMDList_MDL = new MSPMDList_MDL();
                                    MSPMDList_DL = new List<MSPMDList_DL>();
                                    DataRow[] DRDl = UserListDS.Tables[3].Select("MasterId = '" + row2["UserId"] + "'");

                                    foreach (DataRow row3 in DRDl)
                                    {
                                        ObjMSPMDList_DL = new MSPMDList_DL();

                                        MSPMDList_PL = new List<MSPMDList_PL>();
                                        DataTable dt = new DataTable();
                                        dt = PLMSPMDData.Tables[0].Clone();
                                        DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                        foreach (DataRow dr in result)
                                        {
                                            object[] rowClient = dr.ItemArray;
                                            dt.Rows.Add(rowClient);
                                        }

                                        if (dt.Rows.Count > 0)
                                        {
                                            for (int i = 0; i < dt.Rows.Count; i++)
                                            {
                                                ObjMSPMDList_PL = new MSPMDList_PL();

                                                // PL Section
                                                ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                                ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                                ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                                ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                                ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                                // DL Section
                                                ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                                ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                                ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                                ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                                ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                                ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                                ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                                // MDL Section
                                                ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                                ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                                ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                                ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                                ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                                ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                                ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                                // ADL Section
                                                ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                                ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                                ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                                ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                                ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                                ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                                ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                                // SBA Section
                                                ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                                ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                                ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                                ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                                ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                                ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                                ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                                // ADM Section
                                                ObjMSPMDList_PL.ADMMatchComm = dt.Rows[i]["ADMMatchComm"].ToString();
                                                ObjMSPMDList_PL.ADMSessionComm = dt.Rows[i]["ADMSessionComm"].ToString();
                                                ObjMSPMDList_PL.ADMTossComm = dt.Rows[i]["ADMTossComm"].ToString();
                                                ObjMSPMDList_PL.ADMTotalComm = dt.Rows[i]["ADMTotalComm"].ToString();
                                                ObjMSPMDList_PL.ADMNetAmount = dt.Rows[i]["ADMNetAmount"].ToString();
                                                ObjMSPMDList_PL.ADMShareAmount = dt.Rows[i]["ADMShareAmount"].ToString();
                                                ObjMSPMDList_PL.ADMFinalAmount = dt.Rows[i]["ADMFinalAmount"].ToString();

                                                MSPMDList_PL.Add(ObjMSPMDList_PL);
                                            }

                                            if (MSPMDList_PL.Count > 0)
                                            {
                                                ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                                ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                                MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                                TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                                TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                                TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                                TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                                TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                                TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                                TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                                TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                                TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                                TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                                TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                                TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                                TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                                TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                                TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                                TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                                TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                                TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                                TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                                TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                                TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                                TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                                TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                                TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                                TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                                TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                                TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                                TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                                TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                                TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                                TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                                TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                                TotalDLSumInfo.TotalADMMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMMatchComm)).ToString();
                                                TotalDLSumInfo.TotalADMSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMSessionComm)).ToString();
                                                TotalDLSumInfo.TotalADMTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTossComm)).ToString();
                                                TotalDLSumInfo.TotalADMTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMTotalComm)).ToString();
                                                TotalDLSumInfo.TotalADMNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMNetAmount)).ToString();
                                                TotalDLSumInfo.TotalADMShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMShareAmount)).ToString();
                                                TotalDLSumInfo.TotalADMFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADMFinalAmount)).ToString();

                                                ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                                ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                                MSPMDList_DL.Add(ObjMSPMDList_DL);
                                            }
                                        }

                                    }
                                    if (MSPMDList_DL.Count > 0)
                                    {
                                        ObjMSPMDList_MDL.SAgentCode = row2["UserName"].ToString();
                                        ObjMSPMDList_MDL.SAgentName = row2["Name"].ToString();

                                        MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                                        TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                                        TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                                        TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                                        TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                                        TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                                        TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                                        TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                                        TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                                        TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                                        TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                                        TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                                        TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                                        TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                                        TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                                        TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                                        TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                                        TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                                        TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                                        TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                                        TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                                        TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                                        TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                                        TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                                        TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                                        TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                                        TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                                        TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                                        TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                                        TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                                        TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                                        TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                                        TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();
                                        TotalMDLSumInfo.TotalADMMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMMatchComm)).ToString();
                                        TotalMDLSumInfo.TotalADMSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMSessionComm)).ToString();
                                        TotalMDLSumInfo.TotalADMTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTossComm)).ToString();
                                        TotalMDLSumInfo.TotalADMTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMTotalComm)).ToString();
                                        TotalMDLSumInfo.TotalADMNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMNetAmount)).ToString();
                                        TotalMDLSumInfo.TotalADMShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMShareAmount)).ToString();
                                        TotalMDLSumInfo.TotalADMFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADMFinalAmount)).ToString();


                                        ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                                        ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                                        MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                                    }
                                }
                                if (MSPMDList_MDL.Count > 0)
                                {
                                    ObjMSPMDList_ADL.AdminCode = row1["UserName"].ToString();
                                    ObjMSPMDList_ADL.AdminName = row1["Name"].ToString();

                                    MSPMDTotalSum TotalADLSumInfo = new MSPMDTotalSum();

                                    TotalADLSumInfo.TotalMatchPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMatchPF)).ToString();
                                    TotalADLSumInfo.TotalSessionPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSessionPF)).ToString();
                                    TotalADLSumInfo.TotalTossPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTossPF)).ToString();
                                    TotalADLSumInfo.TotalTotalPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTotalPF)).ToString();
                                    TotalADLSumInfo.TotalDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLMatchComm)).ToString();
                                    TotalADLSumInfo.TotalDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLSessionComm)).ToString();
                                    TotalADLSumInfo.TotalDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTossComm)).ToString();
                                    TotalADLSumInfo.TotalDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTotalComm)).ToString();
                                    TotalADLSumInfo.TotalDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLNetAmount)).ToString();
                                    TotalADLSumInfo.TotalDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLShareAmount)).ToString();
                                    TotalADLSumInfo.TotalDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLFinalAmount)).ToString();
                                    TotalADLSumInfo.TotalMDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLMatchComm)).ToString();
                                    TotalADLSumInfo.TotalMDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLSessionComm)).ToString();
                                    TotalADLSumInfo.TotalMDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTossComm)).ToString();
                                    TotalADLSumInfo.TotalMDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTotalComm)).ToString();
                                    TotalADLSumInfo.TotalMDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLNetAmount)).ToString();
                                    TotalADLSumInfo.TotalMDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLShareAmount)).ToString();
                                    TotalADLSumInfo.TotalMDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLFinalAmount)).ToString();
                                    TotalADLSumInfo.TotalADLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLMatchComm)).ToString();
                                    TotalADLSumInfo.TotalADLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLSessionComm)).ToString();
                                    TotalADLSumInfo.TotalADLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTossComm)).ToString();
                                    TotalADLSumInfo.TotalADLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTotalComm)).ToString();
                                    TotalADLSumInfo.TotalADLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLNetAmount)).ToString();
                                    TotalADLSumInfo.TotalADLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLShareAmount)).ToString();
                                    TotalADLSumInfo.TotalADLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLFinalAmount)).ToString();
                                    TotalADLSumInfo.TotalSBAMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAMatchComm)).ToString();
                                    TotalADLSumInfo.TotalSBASessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBASessionComm)).ToString();
                                    TotalADLSumInfo.TotalSBATossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATossComm)).ToString();
                                    TotalADLSumInfo.TotalSBATotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATotalComm)).ToString();
                                    TotalADLSumInfo.TotalSBANetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBANetAmount)).ToString();
                                    TotalADLSumInfo.TotalSBAShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAShareAmount)).ToString();
                                    TotalADLSumInfo.TotalSBAFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAFinalAmount)).ToString();
                                    TotalADLSumInfo.TotalADMMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMMatchComm)).ToString();
                                    TotalADLSumInfo.TotalADMSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMSessionComm)).ToString();
                                    TotalADLSumInfo.TotalADMTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTossComm)).ToString();
                                    TotalADLSumInfo.TotalADMTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMTotalComm)).ToString();
                                    TotalADLSumInfo.TotalADMNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMNetAmount)).ToString();
                                    TotalADLSumInfo.TotalADMShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMShareAmount)).ToString();
                                    TotalADLSumInfo.TotalADMFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADMFinalAmount)).ToString();

                                    ObjMSPMDList_ADL.MSPMD_MDL = MSPMDList_MDL;
                                    ObjMSPMDList_ADL.TotalADLSumInfo = TotalADLSumInfo;
                                    MSPMDList_ADL.Add(ObjMSPMDList_ADL);
                                }
                            }
                            if (MSPMDList_ADL.Count > 0)
                            {
                                ObjMSPMDList_SBA.SBACode = row["UserName"].ToString();
                                ObjMSPMDList_SBA.SBAName = row["Name"].ToString();

                                MSPMDTotalSum TotalSBASumInfo = new MSPMDTotalSum();

                                TotalSBASumInfo.TotalMatchPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMatchPF)).ToString();
                                TotalSBASumInfo.TotalSessionPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSessionPF)).ToString();
                                TotalSBASumInfo.TotalTossPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTossPF)).ToString();
                                TotalSBASumInfo.TotalTotalPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTotalPF)).ToString();
                                TotalSBASumInfo.TotalDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLMatchComm)).ToString();
                                TotalSBASumInfo.TotalDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLSessionComm)).ToString();
                                TotalSBASumInfo.TotalDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTossComm)).ToString();
                                TotalSBASumInfo.TotalDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTotalComm)).ToString();
                                TotalSBASumInfo.TotalDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLNetAmount)).ToString();
                                TotalSBASumInfo.TotalDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLShareAmount)).ToString();
                                TotalSBASumInfo.TotalDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLFinalAmount)).ToString();
                                TotalSBASumInfo.TotalMDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLMatchComm)).ToString();
                                TotalSBASumInfo.TotalMDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLSessionComm)).ToString();
                                TotalSBASumInfo.TotalMDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTossComm)).ToString();
                                TotalSBASumInfo.TotalMDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTotalComm)).ToString();
                                TotalSBASumInfo.TotalMDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLNetAmount)).ToString();
                                TotalSBASumInfo.TotalMDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLShareAmount)).ToString();
                                TotalSBASumInfo.TotalMDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLFinalAmount)).ToString();
                                TotalSBASumInfo.TotalADLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLMatchComm)).ToString();
                                TotalSBASumInfo.TotalADLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLSessionComm)).ToString();
                                TotalSBASumInfo.TotalADLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTossComm)).ToString();
                                TotalSBASumInfo.TotalADLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTotalComm)).ToString();
                                TotalSBASumInfo.TotalADLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLNetAmount)).ToString();
                                TotalSBASumInfo.TotalADLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLShareAmount)).ToString();
                                TotalSBASumInfo.TotalADLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLFinalAmount)).ToString();
                                TotalSBASumInfo.TotalSBAMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAMatchComm)).ToString();
                                TotalSBASumInfo.TotalSBASessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBASessionComm)).ToString();
                                TotalSBASumInfo.TotalSBATossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATossComm)).ToString();
                                TotalSBASumInfo.TotalSBATotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATotalComm)).ToString();
                                TotalSBASumInfo.TotalSBANetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBANetAmount)).ToString();
                                TotalSBASumInfo.TotalSBAShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAShareAmount)).ToString();
                                TotalSBASumInfo.TotalSBAFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAFinalAmount)).ToString();
                                TotalSBASumInfo.TotalADMMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMMatchComm)).ToString();
                                TotalSBASumInfo.TotalADMSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMSessionComm)).ToString();
                                TotalSBASumInfo.TotalADMTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTossComm)).ToString();
                                TotalSBASumInfo.TotalADMTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMTotalComm)).ToString();
                                TotalSBASumInfo.TotalADMNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMNetAmount)).ToString();
                                TotalSBASumInfo.TotalADMShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMShareAmount)).ToString();
                                TotalSBASumInfo.TotalADMFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADMFinalAmount)).ToString();

                                ObjMSPMDList_SBA.MSPMD_ADL = MSPMDList_ADL;
                                ObjMSPMDList_SBA.TotalSBASumInfo = TotalSBASumInfo;
                                MSPMDList_SBA.Add(ObjMSPMDList_SBA);
                            }

                        }
                        if (MSPMDList_SBA.Count > 0)
                        {
                            ObjMSPMDList_ADM.ADMName = User.GetUserNameOfLoginUser().ToString();
                            ObjMSPMDList_ADM.ADMName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalADMSumInfo = new MSPMDTotalSum();

                            TotalADMSumInfo.TotalMatchPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMatchPF)).ToString();
                            TotalADMSumInfo.TotalSessionPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSessionPF)).ToString();
                            TotalADMSumInfo.TotalTossPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTossPF)).ToString();
                            TotalADMSumInfo.TotalTotalPF = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalTotalPF)).ToString();
                            TotalADMSumInfo.TotalDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLMatchComm)).ToString();
                            TotalADMSumInfo.TotalDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLSessionComm)).ToString();
                            TotalADMSumInfo.TotalDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTossComm)).ToString();
                            TotalADMSumInfo.TotalDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLTotalComm)).ToString();
                            TotalADMSumInfo.TotalDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLNetAmount)).ToString();
                            TotalADMSumInfo.TotalDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLShareAmount)).ToString();
                            TotalADMSumInfo.TotalDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalDLFinalAmount)).ToString();
                            TotalADMSumInfo.TotalMDLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLMatchComm)).ToString();
                            TotalADMSumInfo.TotalMDLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLSessionComm)).ToString();
                            TotalADMSumInfo.TotalMDLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTossComm)).ToString();
                            TotalADMSumInfo.TotalMDLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLTotalComm)).ToString();
                            TotalADMSumInfo.TotalMDLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLNetAmount)).ToString();
                            TotalADMSumInfo.TotalMDLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLShareAmount)).ToString();
                            TotalADMSumInfo.TotalMDLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalMDLFinalAmount)).ToString();
                            TotalADMSumInfo.TotalADLMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLMatchComm)).ToString();
                            TotalADMSumInfo.TotalADLSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLSessionComm)).ToString();
                            TotalADMSumInfo.TotalADLTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTossComm)).ToString();
                            TotalADMSumInfo.TotalADLTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLTotalComm)).ToString();
                            TotalADMSumInfo.TotalADLNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLNetAmount)).ToString();
                            TotalADMSumInfo.TotalADLShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLShareAmount)).ToString();
                            TotalADMSumInfo.TotalADLFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADLFinalAmount)).ToString();
                            TotalADMSumInfo.TotalSBAMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAMatchComm)).ToString();
                            TotalADMSumInfo.TotalSBASessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBASessionComm)).ToString();
                            TotalADMSumInfo.TotalSBATossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATossComm)).ToString();
                            TotalADMSumInfo.TotalSBATotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBATotalComm)).ToString();
                            TotalADMSumInfo.TotalSBANetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBANetAmount)).ToString();
                            TotalADMSumInfo.TotalSBAShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAShareAmount)).ToString();
                            TotalADMSumInfo.TotalSBAFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalSBAFinalAmount)).ToString();
                            TotalADMSumInfo.TotalADMMatchComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMMatchComm)).ToString();
                            TotalADMSumInfo.TotalADMSessionComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMSessionComm)).ToString();
                            TotalADMSumInfo.TotalADMTossComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTossComm)).ToString();
                            TotalADMSumInfo.TotalADMTotalComm = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMTotalComm)).ToString();
                            TotalADMSumInfo.TotalADMNetAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMNetAmount)).ToString();
                            TotalADMSumInfo.TotalADMShareAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMShareAmount)).ToString();
                            TotalADMSumInfo.TotalADMFinalAmount = MSPMDList_SBA.Sum(x => Convert.ToDecimal(x.TotalSBASumInfo.TotalADMFinalAmount)).ToString();

                            ObjMSPMDList_ADM.MSPMD_SBA = MSPMDList_SBA;
                            ObjMSPMDList_ADM.TotalADMSumInfo = TotalADMSumInfo;
                            MSPMDList_ADM.Add(ObjMSPMDList_ADM);

                        }
                        response = Ok(new { Data = MSPMDList_ADM, Status = ResponseStatus.Success });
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
        [Route("GetMSPMD_SBA")]
        public async Task<IActionResult> GetMSPMD_SBA([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "SBA")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {
                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();
                        MSPMDList_ADL ObjMSPMDList_ADL = new MSPMDList_ADL();
                        MSPMDList_SBA ObjMSPMDList_SBA = new MSPMDList_SBA();


                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();
                        List<MSPMDList_ADL> MSPMDList_ADL = new List<MSPMDList_ADL>();
                        List<MSPMDList_SBA> MSPMDList_SBA = new List<MSPMDList_SBA>();

                        foreach (DataRow row1 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_ADL = new MSPMDList_ADL();
                            MSPMDList_MDL = new List<MSPMDList_MDL>();
                            DataRow[] DRMdl = UserListDS.Tables[1].Select("MasterId = '" + row1["UserId"] + "'");
                            foreach (DataRow row2 in DRMdl)
                            {
                                ObjMSPMDList_MDL = new MSPMDList_MDL();
                                MSPMDList_DL = new List<MSPMDList_DL>();
                                DataRow[] DRDl = UserListDS.Tables[2].Select("MasterId = '" + row2["UserId"] + "'");

                                foreach (DataRow row3 in DRDl)
                                {
                                    ObjMSPMDList_DL = new MSPMDList_DL();

                                    MSPMDList_PL = new List<MSPMDList_PL>();

                                    DataTable dt = new DataTable();
                                    dt = PLMSPMDData.Tables[0].Clone();
                                    DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                    foreach (DataRow dr in result)
                                    {
                                        object[] rowClient = dr.ItemArray;
                                        dt.Rows.Add(rowClient);
                                    }

                                    if (dt.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dt.Rows.Count; i++)
                                        {
                                            ObjMSPMDList_PL = new MSPMDList_PL();

                                            // PL Section
                                            ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                            ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                            ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                            ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                            ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                            // DL Section
                                            ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                            ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                            ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                            ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                            ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                            ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                            ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                            // MDL Section
                                            ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                            ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                            ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                            ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                            ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                            ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                            ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                            // ADL Section
                                            ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                            ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                            ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                            ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                            ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                            ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                            ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                            // SBA Section
                                            ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                            ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                            ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                            ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                            ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                            ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                            ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                            MSPMDList_PL.Add(ObjMSPMDList_PL);
                                        }

                                        if (MSPMDList_PL.Count > 0)
                                        {
                                            ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                            ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                            MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                            TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                            TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                            TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                            TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                            TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                            TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                            TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                            TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                            TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                            TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                            TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                            TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                            TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                            TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                            TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                            TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                            TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                            TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                            TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                            TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                            TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                            TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                            TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                            TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                            TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                            TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                            TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                            TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                            TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                            TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                            TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                            TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                            ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                            ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                            MSPMDList_DL.Add(ObjMSPMDList_DL);
                                        }

                                    }
                                }

                                if (MSPMDList_DL.Count > 0)
                                {
                                    ObjMSPMDList_MDL.SAgentCode = row2["UserName"].ToString();
                                    ObjMSPMDList_MDL.SAgentName = row2["Name"].ToString();

                                    MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                                    TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                                    TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                                    TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                                    TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                                    TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                                    TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                                    TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                                    TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                                    TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                                    TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                                    TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                                    TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                                    TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                                    TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                                    TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                                    TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                                    TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                                    TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                                    TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                                    TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                                    TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                                    TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                                    TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                                    TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                                    TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                                    TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                                    TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                                    TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                                    TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                                    TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                                    TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                                    TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();

                                    ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                                    ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                                    MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                                }
                            }
                            if (MSPMDList_MDL.Count > 0)
                            {
                                ObjMSPMDList_ADL.AdminCode = row1["UserName"].ToString();
                                ObjMSPMDList_ADL.AdminName = row1["Name"].ToString();

                                MSPMDTotalSum TotalADLSumInfo = new MSPMDTotalSum();

                                TotalADLSumInfo.TotalMatchPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMatchPF)).ToString();
                                TotalADLSumInfo.TotalSessionPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSessionPF)).ToString();
                                TotalADLSumInfo.TotalTossPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTossPF)).ToString();
                                TotalADLSumInfo.TotalTotalPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTotalPF)).ToString();
                                TotalADLSumInfo.TotalDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLMatchComm)).ToString();
                                TotalADLSumInfo.TotalDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLSessionComm)).ToString();
                                TotalADLSumInfo.TotalDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTossComm)).ToString();
                                TotalADLSumInfo.TotalDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTotalComm)).ToString();
                                TotalADLSumInfo.TotalDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLNetAmount)).ToString();
                                TotalADLSumInfo.TotalDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLShareAmount)).ToString();
                                TotalADLSumInfo.TotalDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLFinalAmount)).ToString();
                                TotalADLSumInfo.TotalMDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLMatchComm)).ToString();
                                TotalADLSumInfo.TotalMDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLSessionComm)).ToString();
                                TotalADLSumInfo.TotalMDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTossComm)).ToString();
                                TotalADLSumInfo.TotalMDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTotalComm)).ToString();
                                TotalADLSumInfo.TotalMDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLNetAmount)).ToString();
                                TotalADLSumInfo.TotalMDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLShareAmount)).ToString();
                                TotalADLSumInfo.TotalMDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLFinalAmount)).ToString();
                                TotalADLSumInfo.TotalADLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLMatchComm)).ToString();
                                TotalADLSumInfo.TotalADLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLSessionComm)).ToString();
                                TotalADLSumInfo.TotalADLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTossComm)).ToString();
                                TotalADLSumInfo.TotalADLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTotalComm)).ToString();
                                TotalADLSumInfo.TotalADLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLNetAmount)).ToString();
                                TotalADLSumInfo.TotalADLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLShareAmount)).ToString();
                                TotalADLSumInfo.TotalADLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLFinalAmount)).ToString();
                                TotalADLSumInfo.TotalSBAMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAMatchComm)).ToString();
                                TotalADLSumInfo.TotalSBASessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBASessionComm)).ToString();
                                TotalADLSumInfo.TotalSBATossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATossComm)).ToString();
                                TotalADLSumInfo.TotalSBATotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATotalComm)).ToString();
                                TotalADLSumInfo.TotalSBANetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBANetAmount)).ToString();
                                TotalADLSumInfo.TotalSBAShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAShareAmount)).ToString();
                                TotalADLSumInfo.TotalSBAFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAFinalAmount)).ToString();

                                ObjMSPMDList_ADL.MSPMD_MDL = MSPMDList_MDL;
                                ObjMSPMDList_ADL.TotalADLSumInfo = TotalADLSumInfo;
                                MSPMDList_ADL.Add(ObjMSPMDList_ADL);
                            }
                        }
                        if (MSPMDList_ADL.Count > 0)
                        {

                            ObjMSPMDList_SBA.SBACode = User.GetUserNameOfLoginUser().ToString();
                            ObjMSPMDList_SBA.SBAName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalSBASumInfo = new MSPMDTotalSum();

                            TotalSBASumInfo.TotalMatchPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMatchPF)).ToString();
                            TotalSBASumInfo.TotalSessionPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSessionPF)).ToString();
                            TotalSBASumInfo.TotalTossPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTossPF)).ToString();
                            TotalSBASumInfo.TotalTotalPF = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalTotalPF)).ToString();
                            TotalSBASumInfo.TotalDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLMatchComm)).ToString();
                            TotalSBASumInfo.TotalDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLSessionComm)).ToString();
                            TotalSBASumInfo.TotalDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTossComm)).ToString();
                            TotalSBASumInfo.TotalDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLTotalComm)).ToString();
                            TotalSBASumInfo.TotalDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLNetAmount)).ToString();
                            TotalSBASumInfo.TotalDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLShareAmount)).ToString();
                            TotalSBASumInfo.TotalDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalDLFinalAmount)).ToString();
                            TotalSBASumInfo.TotalMDLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLMatchComm)).ToString();
                            TotalSBASumInfo.TotalMDLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLSessionComm)).ToString();
                            TotalSBASumInfo.TotalMDLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTossComm)).ToString();
                            TotalSBASumInfo.TotalMDLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLTotalComm)).ToString();
                            TotalSBASumInfo.TotalMDLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLNetAmount)).ToString();
                            TotalSBASumInfo.TotalMDLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLShareAmount)).ToString();
                            TotalSBASumInfo.TotalMDLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalMDLFinalAmount)).ToString();
                            TotalSBASumInfo.TotalADLMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLMatchComm)).ToString();
                            TotalSBASumInfo.TotalADLSessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLSessionComm)).ToString();
                            TotalSBASumInfo.TotalADLTossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTossComm)).ToString();
                            TotalSBASumInfo.TotalADLTotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLTotalComm)).ToString();
                            TotalSBASumInfo.TotalADLNetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLNetAmount)).ToString();
                            TotalSBASumInfo.TotalADLShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLShareAmount)).ToString();
                            TotalSBASumInfo.TotalADLFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalADLFinalAmount)).ToString();
                            TotalSBASumInfo.TotalSBAMatchComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAMatchComm)).ToString();
                            TotalSBASumInfo.TotalSBASessionComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBASessionComm)).ToString();
                            TotalSBASumInfo.TotalSBATossComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATossComm)).ToString();
                            TotalSBASumInfo.TotalSBATotalComm = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBATotalComm)).ToString();
                            TotalSBASumInfo.TotalSBANetAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBANetAmount)).ToString();
                            TotalSBASumInfo.TotalSBAShareAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAShareAmount)).ToString();
                            TotalSBASumInfo.TotalSBAFinalAmount = MSPMDList_ADL.Sum(x => Convert.ToDecimal(x.TotalADLSumInfo.TotalSBAFinalAmount)).ToString();

                            ObjMSPMDList_SBA.MSPMD_ADL = MSPMDList_ADL;
                            ObjMSPMDList_SBA.TotalSBASumInfo = TotalSBASumInfo;
                            MSPMDList_SBA.Add(ObjMSPMDList_SBA);
                        }


                        response = Ok(new { Data = MSPMDList_SBA, Status = ResponseStatus.Success });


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
        [Route("GetMSPMD_ADL")]
        public async Task<IActionResult> GetMSPMD_ADL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {
                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();
                        MSPMDList_ADL ObjMSPMDList_ADL = new MSPMDList_ADL();


                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();
                        List<MSPMDList_ADL> MSPMDList_ADL = new List<MSPMDList_ADL>();



                        foreach (DataRow row2 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_MDL = new MSPMDList_MDL();
                            MSPMDList_DL = new List<MSPMDList_DL>();
                            DataRow[] DRDl = UserListDS.Tables[1].Select("MasterId = '" + row2["UserId"] + "'");

                            foreach (DataRow row3 in DRDl)
                            {
                                ObjMSPMDList_DL = new MSPMDList_DL();

                                MSPMDList_PL = new List<MSPMDList_PL>();

                                DataTable dt = new DataTable();
                                dt = PLMSPMDData.Tables[0].Clone();
                                DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                foreach (DataRow dr in result)
                                {
                                    object[] rowClient = dr.ItemArray;
                                    dt.Rows.Add(rowClient);
                                }

                                if (dt.Rows.Count > 0)
                                {

                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        // PL Section
                                        ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                        ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                        ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                        ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                        ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                        // DL Section
                                        ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                        ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                        ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                        ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                        ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                        ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                        ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                        // MDL Section
                                        ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                        ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                        ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                        ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                        ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                        ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                        ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                        // ADL Section
                                        ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                        ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                        ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                        ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                        ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                        ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                        ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                        // SBA Section
                                        ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                        ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                        ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                        ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                        ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                        ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                        ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                        MSPMDList_PL.Add(ObjMSPMDList_PL);
                                    }

                                    if (MSPMDList_PL.Count > 0)
                                    {
                                        ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                        ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                        MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                        TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                        TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                        TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                        TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                        TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                        TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                        TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                        TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                        TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                        TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                        TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                        TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                        TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                        TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                        TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                        TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                        TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                        TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                        TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                        TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                        TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                        TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                        TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                        TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                        TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                        TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                        TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                        TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                        TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                        TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                        TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                        TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                        ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                        ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                        MSPMDList_DL.Add(ObjMSPMDList_DL);
                                    }


                                }

                            }
                            if (MSPMDList_DL.Count > 0)
                            {
                                ObjMSPMDList_MDL.SAgentCode = row2["UserName"].ToString();
                                ObjMSPMDList_MDL.SAgentName = row2["Name"].ToString();

                                MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                                TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                                TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                                TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                                TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                                TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                                TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                                TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                                TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                                TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                                TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                                TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                                TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                                TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                                TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                                TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                                TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                                TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                                TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                                TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                                TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                                TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                                TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                                TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                                TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                                TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                                TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                                TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                                TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                                TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                                TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                                TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                                TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();

                                ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                                ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                                MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                            }

                        }
                        if (MSPMDList_MDL.Count > 0)
                        {

                            ObjMSPMDList_ADL.AdminCode = User.GetUserNameOfLoginUser();
                            ObjMSPMDList_ADL.AdminName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalADLSumInfo = new MSPMDTotalSum();

                            TotalADLSumInfo.TotalMatchPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMatchPF)).ToString();
                            TotalADLSumInfo.TotalSessionPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSessionPF)).ToString();
                            TotalADLSumInfo.TotalTossPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTossPF)).ToString();
                            TotalADLSumInfo.TotalTotalPF = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalTotalPF)).ToString();
                            TotalADLSumInfo.TotalDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLMatchComm)).ToString();
                            TotalADLSumInfo.TotalDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLSessionComm)).ToString();
                            TotalADLSumInfo.TotalDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTossComm)).ToString();
                            TotalADLSumInfo.TotalDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLTotalComm)).ToString();
                            TotalADLSumInfo.TotalDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLNetAmount)).ToString();
                            TotalADLSumInfo.TotalDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLShareAmount)).ToString();
                            TotalADLSumInfo.TotalDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalDLFinalAmount)).ToString();
                            TotalADLSumInfo.TotalMDLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLMatchComm)).ToString();
                            TotalADLSumInfo.TotalMDLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLSessionComm)).ToString();
                            TotalADLSumInfo.TotalMDLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTossComm)).ToString();
                            TotalADLSumInfo.TotalMDLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLTotalComm)).ToString();
                            TotalADLSumInfo.TotalMDLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLNetAmount)).ToString();
                            TotalADLSumInfo.TotalMDLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLShareAmount)).ToString();
                            TotalADLSumInfo.TotalMDLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalMDLFinalAmount)).ToString();
                            TotalADLSumInfo.TotalADLMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLMatchComm)).ToString();
                            TotalADLSumInfo.TotalADLSessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLSessionComm)).ToString();
                            TotalADLSumInfo.TotalADLTossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTossComm)).ToString();
                            TotalADLSumInfo.TotalADLTotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLTotalComm)).ToString();
                            TotalADLSumInfo.TotalADLNetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLNetAmount)).ToString();
                            TotalADLSumInfo.TotalADLShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLShareAmount)).ToString();
                            TotalADLSumInfo.TotalADLFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalADLFinalAmount)).ToString();
                            TotalADLSumInfo.TotalSBAMatchComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAMatchComm)).ToString();
                            TotalADLSumInfo.TotalSBASessionComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBASessionComm)).ToString();
                            TotalADLSumInfo.TotalSBATossComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATossComm)).ToString();
                            TotalADLSumInfo.TotalSBATotalComm = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBATotalComm)).ToString();
                            TotalADLSumInfo.TotalSBANetAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBANetAmount)).ToString();
                            TotalADLSumInfo.TotalSBAShareAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAShareAmount)).ToString();
                            TotalADLSumInfo.TotalSBAFinalAmount = MSPMDList_MDL.Sum(x => Convert.ToDecimal(x.TotalMDLSumInfo.TotalSBAFinalAmount)).ToString();

                            ObjMSPMDList_ADL.MSPMD_MDL = MSPMDList_MDL;
                            ObjMSPMDList_ADL.TotalADLSumInfo = TotalADLSumInfo;
                            MSPMDList_ADL.Add(ObjMSPMDList_ADL);
                        }
                        response = Ok(new { Data = ObjMSPMDList_ADL, Status = ResponseStatus.Success });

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
        [Route("GetMSPMD_MDL")]
        public async Task<IActionResult> GetMSPMD_MDL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "MDL")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {
                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        var UserListDS = _gamesService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();
                        MSPMDList_MDL ObjMSPMDList_MDL = new MSPMDList_MDL();


                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        List<MSPMDList_MDL> MSPMDList_MDL = new List<MSPMDList_MDL>();

                        foreach (DataRow row3 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDList_DL = new MSPMDList_DL();

                            MSPMDList_PL = new List<MSPMDList_PL>();

                            DataTable dt = new DataTable();
                            dt = PLMSPMDData.Tables[0].Clone();
                            DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                            foreach (DataRow dr in result)
                            {
                                object[] rowClient = dr.ItemArray;
                                dt.Rows.Add(rowClient);
                            }

                            if (dt.Rows.Count > 0)
                            {
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    ObjMSPMDList_PL = new MSPMDList_PL();

                                    // PL Section
                                    ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                    ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                    ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                    ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                    ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                    // DL Section
                                    ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                    ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                    ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                    ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                    ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                    ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                    ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                    // MDL Section
                                    ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                    ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                    ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                    ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                    ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                    ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                    ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                    // ADL Section
                                    ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                    ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                    ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                    ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                    ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                    ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                    ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                    // SBA Section
                                    ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                    ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                    ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                    ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                    ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                    ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                    ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                    MSPMDList_PL.Add(ObjMSPMDList_PL);
                                }

                                if (MSPMDList_PL.Count > 0)
                                {
                                    ObjMSPMDList_DL.AgentCode = row3["UserName"].ToString();
                                    ObjMSPMDList_DL.AgentName = row3["Name"].ToString();

                                    MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                    TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                    TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                    TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                    TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                    TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                    TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                    TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                    TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                    TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                    TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                    TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                    TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                    TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                    TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                    TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                    TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                    TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                    TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                    TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                    TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                    TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                    TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                    TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                    TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                    TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                    TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                    TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                    TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                    TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                    TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                    TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                    TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                    ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                    ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                    MSPMDList_DL.Add(ObjMSPMDList_DL);
                                }
                            }

                        }
                        if (MSPMDList_DL.Count > 0)
                        {
                            ObjMSPMDList_MDL.SAgentCode = User.GetUserNameOfLoginUser();
                            ObjMSPMDList_MDL.SAgentName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                            MSPMDTotalSum TotalMDLSumInfo = new MSPMDTotalSum();

                            TotalMDLSumInfo.TotalMatchPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMatchPF)).ToString();
                            TotalMDLSumInfo.TotalSessionPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSessionPF)).ToString();
                            TotalMDLSumInfo.TotalTossPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTossPF)).ToString();
                            TotalMDLSumInfo.TotalTotalPF = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalTotalPF)).ToString();
                            TotalMDLSumInfo.TotalDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLMatchComm)).ToString();
                            TotalMDLSumInfo.TotalDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLSessionComm)).ToString();
                            TotalMDLSumInfo.TotalDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTossComm)).ToString();
                            TotalMDLSumInfo.TotalDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLTotalComm)).ToString();
                            TotalMDLSumInfo.TotalDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLNetAmount)).ToString();
                            TotalMDLSumInfo.TotalDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLShareAmount)).ToString();
                            TotalMDLSumInfo.TotalDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalDLFinalAmount)).ToString();
                            TotalMDLSumInfo.TotalMDLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLMatchComm)).ToString();
                            TotalMDLSumInfo.TotalMDLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLSessionComm)).ToString();
                            TotalMDLSumInfo.TotalMDLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTossComm)).ToString();
                            TotalMDLSumInfo.TotalMDLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLTotalComm)).ToString();
                            TotalMDLSumInfo.TotalMDLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLNetAmount)).ToString();
                            TotalMDLSumInfo.TotalMDLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLShareAmount)).ToString();
                            TotalMDLSumInfo.TotalMDLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalMDLFinalAmount)).ToString();
                            TotalMDLSumInfo.TotalADLMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLMatchComm)).ToString();
                            TotalMDLSumInfo.TotalADLSessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLSessionComm)).ToString();
                            TotalMDLSumInfo.TotalADLTossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTossComm)).ToString();
                            TotalMDLSumInfo.TotalADLTotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLTotalComm)).ToString();
                            TotalMDLSumInfo.TotalADLNetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLNetAmount)).ToString();
                            TotalMDLSumInfo.TotalADLShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLShareAmount)).ToString();
                            TotalMDLSumInfo.TotalADLFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalADLFinalAmount)).ToString();
                            TotalMDLSumInfo.TotalSBAMatchComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAMatchComm)).ToString();
                            TotalMDLSumInfo.TotalSBASessionComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBASessionComm)).ToString();
                            TotalMDLSumInfo.TotalSBATossComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATossComm)).ToString();
                            TotalMDLSumInfo.TotalSBATotalComm = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBATotalComm)).ToString();
                            TotalMDLSumInfo.TotalSBANetAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBANetAmount)).ToString();
                            TotalMDLSumInfo.TotalSBAShareAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAShareAmount)).ToString();
                            TotalMDLSumInfo.TotalSBAFinalAmount = MSPMDList_DL.Sum(x => Convert.ToDecimal(x.TotalDLSumInfo.TotalSBAFinalAmount)).ToString();

                            ObjMSPMDList_MDL.MSPMD_DL = MSPMDList_DL;
                            ObjMSPMDList_MDL.TotalMDLSumInfo = TotalMDLSumInfo;
                            MSPMDList_MDL.Add(ObjMSPMDList_MDL);
                        }
                        response = Ok(new { Data = ObjMSPMDList_MDL, Status = ResponseStatus.Success });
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
        [Route("GetMSPMD_DL")]
        public async Task<IActionResult> GetMSPMD_DL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL")
                {
                    GetMSPMDRequestModel model = new GetMSPMDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.RptBy))
                    {
                        var PLMSPMDData = _gamesService.GetMSPMDData(User.GetUserTypeOfLoginUser().ToUpper(), Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId, model.RptBy, model.SessionList, model.UserList);

                        MSPMDList_PL ObjMSPMDList_PL = new MSPMDList_PL();
                        MSPMDList_DL ObjMSPMDList_DL = new MSPMDList_DL();

                        List<MSPMDList_PL> MSPMDList_PL = new List<MSPMDList_PL>();
                        List<MSPMDList_DL> MSPMDList_DL = new List<MSPMDList_DL>();
                        MSPMDList_PL = new List<MSPMDList_PL>();

                        DataTable dt = new DataTable();
                        dt = PLMSPMDData.Tables[0];

                        if (dt.Rows.Count > 0)
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                ObjMSPMDList_PL = new MSPMDList_PL();

                                ObjMSPMDList_PL = new MSPMDList_PL();

                                // PL Section
                                ObjMSPMDList_PL.ClientName = dt.Rows[i]["ClientName"].ToString();
                                ObjMSPMDList_PL.MatchPF = dt.Rows[i]["MatchPF"].ToString();
                                ObjMSPMDList_PL.SessionPF = dt.Rows[i]["SessionPF"].ToString();
                                ObjMSPMDList_PL.TossPF = dt.Rows[i]["TossPF"].ToString();
                                ObjMSPMDList_PL.TotalPF = dt.Rows[i]["TotalPF"].ToString();

                                // DL Section
                                ObjMSPMDList_PL.DLMatchComm = dt.Rows[i]["DLMatchComm"].ToString();
                                ObjMSPMDList_PL.DLSessionComm = dt.Rows[i]["DLSessionComm"].ToString();
                                ObjMSPMDList_PL.DLTossComm = dt.Rows[i]["DLTossComm"].ToString();
                                ObjMSPMDList_PL.DLTotalComm = dt.Rows[i]["DLTotalComm"].ToString();
                                ObjMSPMDList_PL.DLNetAmount = dt.Rows[i]["DLNetAmount"].ToString();
                                ObjMSPMDList_PL.DLShareAmount = dt.Rows[i]["DLShareAmount"].ToString();
                                ObjMSPMDList_PL.DLFinalAmount = dt.Rows[i]["DLFinalAmount"].ToString();

                                // MDL Section
                                ObjMSPMDList_PL.MDLMatchComm = dt.Rows[i]["MDLMatchComm"].ToString();
                                ObjMSPMDList_PL.MDLSessionComm = dt.Rows[i]["MDLSessionComm"].ToString();
                                ObjMSPMDList_PL.MDLTossComm = dt.Rows[i]["MDLTossComm"].ToString();
                                ObjMSPMDList_PL.MDLTotalComm = dt.Rows[i]["MDLTotalComm"].ToString();
                                ObjMSPMDList_PL.MDLNetAmount = dt.Rows[i]["MDLNetAmount"].ToString();
                                ObjMSPMDList_PL.MDLShareAmount = dt.Rows[i]["MDLShareAmount"].ToString();
                                ObjMSPMDList_PL.MDLFinalAmount = dt.Rows[i]["MDLFinalAmount"].ToString();

                                // ADL Section
                                ObjMSPMDList_PL.ADLMatchComm = dt.Rows[i]["ADLMatchComm"].ToString();
                                ObjMSPMDList_PL.ADLSessionComm = dt.Rows[i]["ADLSessionComm"].ToString();
                                ObjMSPMDList_PL.ADLTossComm = dt.Rows[i]["ADLTossComm"].ToString();
                                ObjMSPMDList_PL.ADLTotalComm = dt.Rows[i]["ADLTotalComm"].ToString();
                                ObjMSPMDList_PL.ADLNetAmount = dt.Rows[i]["ADLNetAmount"].ToString();
                                ObjMSPMDList_PL.ADLShareAmount = dt.Rows[i]["ADLShareAmount"].ToString();
                                ObjMSPMDList_PL.ADLFinalAmount = dt.Rows[i]["ADLFinalAmount"].ToString();

                                // SBA Section
                                ObjMSPMDList_PL.SBAMatchComm = dt.Rows[i]["SBAMatchComm"].ToString();
                                ObjMSPMDList_PL.SBASessionComm = dt.Rows[i]["SBASessionComm"].ToString();
                                ObjMSPMDList_PL.SBATossComm = dt.Rows[i]["SBATossComm"].ToString();
                                ObjMSPMDList_PL.SBATotalComm = dt.Rows[i]["SBATotalComm"].ToString();
                                ObjMSPMDList_PL.SBANetAmount = dt.Rows[i]["SBANetAmount"].ToString();
                                ObjMSPMDList_PL.SBAShareAmount = dt.Rows[i]["SBAShareAmount"].ToString();
                                ObjMSPMDList_PL.SBAFinalAmount = dt.Rows[i]["SBAFinalAmount"].ToString();

                                MSPMDList_PL.Add(ObjMSPMDList_PL);
                            }

                            if (MSPMDList_PL.Count > 0)
                            {
                                ObjMSPMDList_DL.AgentCode = User.GetUserNameOfLoginUser();
                                ObjMSPMDList_DL.AgentName = _gamesService.GetName(User.GetUserIdOfLoginUser());

                                MSPMDTotalSum TotalDLSumInfo = new MSPMDTotalSum();

                                TotalDLSumInfo.TotalMatchPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MatchPF)).ToString();
                                TotalDLSumInfo.TotalSessionPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SessionPF)).ToString();
                                TotalDLSumInfo.TotalTossPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TossPF)).ToString();
                                TotalDLSumInfo.TotalTotalPF = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.TotalPF)).ToString();

                                TotalDLSumInfo.TotalDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLMatchComm)).ToString();
                                TotalDLSumInfo.TotalDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLSessionComm)).ToString();
                                TotalDLSumInfo.TotalDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTossComm)).ToString();
                                TotalDLSumInfo.TotalDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLTotalComm)).ToString();
                                TotalDLSumInfo.TotalDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLNetAmount)).ToString();
                                TotalDLSumInfo.TotalDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLShareAmount)).ToString();
                                TotalDLSumInfo.TotalDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.DLFinalAmount)).ToString();

                                TotalDLSumInfo.TotalMDLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLMatchComm)).ToString();
                                TotalDLSumInfo.TotalMDLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLSessionComm)).ToString();
                                TotalDLSumInfo.TotalMDLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTossComm)).ToString();
                                TotalDLSumInfo.TotalMDLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLTotalComm)).ToString();
                                TotalDLSumInfo.TotalMDLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLNetAmount)).ToString();
                                TotalDLSumInfo.TotalMDLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLShareAmount)).ToString();
                                TotalDLSumInfo.TotalMDLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.MDLFinalAmount)).ToString();

                                TotalDLSumInfo.TotalADLMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLMatchComm)).ToString();
                                TotalDLSumInfo.TotalADLSessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLSessionComm)).ToString();
                                TotalDLSumInfo.TotalADLTossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTossComm)).ToString();
                                TotalDLSumInfo.TotalADLTotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLTotalComm)).ToString();
                                TotalDLSumInfo.TotalADLNetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLNetAmount)).ToString();
                                TotalDLSumInfo.TotalADLShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLShareAmount)).ToString();
                                TotalDLSumInfo.TotalADLFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.ADLFinalAmount)).ToString();

                                TotalDLSumInfo.TotalSBAMatchComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAMatchComm)).ToString();
                                TotalDLSumInfo.TotalSBASessionComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBASessionComm)).ToString();
                                TotalDLSumInfo.TotalSBATossComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATossComm)).ToString();
                                TotalDLSumInfo.TotalSBATotalComm = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBATotalComm)).ToString();
                                TotalDLSumInfo.TotalSBANetAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBANetAmount)).ToString();
                                TotalDLSumInfo.TotalSBAShareAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAShareAmount)).ToString();
                                TotalDLSumInfo.TotalSBAFinalAmount = MSPMDList_PL.Sum(x => Convert.ToDecimal(x.SBAFinalAmount)).ToString();

                                ObjMSPMDList_DL.MSPMD_PL = MSPMDList_PL;
                                ObjMSPMDList_DL.TotalDLSumInfo = TotalDLSumInfo;

                                MSPMDList_DL.Add(ObjMSPMDList_DL);
                            }

                        }
                        response = Ok(new { Data = ObjMSPMDList_DL, Status = ResponseStatus.Success });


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
        [Route("GetUserListByBetOdds")]
        public async Task<IActionResult> GetUserListByBetOdds([FromBody] RequestModel requestModel)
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
                        var UserListData = _gamesService.GetUserListByBetOdds(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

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
        [Route("GetUserListByBetSession")]
        public async Task<IActionResult> GetUserListByBetSession([FromBody] RequestModel requestModel)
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

                        var UserListData = _gamesService.GetUserListByBetSession(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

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
        [Route("GetUserListByBetOddsSession")]
        public async Task<IActionResult> GetUserListByBetOddsSession([FromBody] RequestModel requestModel)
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

                        var UserListData = _gamesService.GetUserListByBetOddsSession(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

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
        [Route("GetUserList_MSPMD")]
        public async Task<IActionResult> GetUserList_MSPMD([FromBody] RequestModel requestModel)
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

                        var UserListData = _gamesService.GetUserList_MSPMD(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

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
        [Route("GetSessionListWithResult")]
        public async Task<IActionResult> GetSessionListWithResult([FromBody] RequestModel requestModel)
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

                        var SessionListData = _gamesService.GetSessionListWithResult(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

                        SessionList ObjSessionList = new SessionList();
                        SessionListDetails ObjSessionListDetails = new SessionListDetails();

                        if (SessionListData != null)
                        {
                            if (SessionListData.Tables.Count > 0)
                            {
                                if (SessionListData.Tables[0] != null)
                                {
                                    if (SessionListData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionListData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjSessionListDetails = new SessionListDetails();
                                            ObjSessionListDetails.SessionName = SessionListData.Tables[0].Rows[i]["Match"].ToString();
                                            ObjSessionListDetails.SessionId = SessionListData.Tables[0].Rows[i]["SessionId"].ToString();
                                            ObjSessionListDetails.Result = SessionListData.Tables[0].Rows[i]["resultScore"].ToString();

                                            ObjSessionList.sessionListDetails.Add(ObjSessionListDetails);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjSessionList, Status = ResponseStatus.Success });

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
        [Route("GetMatchSessionBetDisplay")]
        public async Task<IActionResult> GetMatchSessionBetDisplay([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdUserIdRequestModel model = new GetRecByMatchIdUserIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdUserIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {

                        var OddsBetsData = _gamesService.GetOddsBetsNBook(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);
                        var SessionBetsData = _gamesService.GetSessionBets(User.GetUserIdOfLoginUser(), model.MatchId, "0", model.UserId);
                        var MatchPLData = _gamesService.GetMatchPL(model.MatchId, model.UserId);
                        var SessionPLData = _gamesService.GetSessionPL(model.MatchId, model.UserId, "");

                        decimal sumRunner1 = 0, sumRunner2 = 0, sumRunner3 = 0;

                        MatchNSesionBetList objMatchNSesionBetList = new MatchNSesionBetList();
                        OddsBetsListDetail objOddsBetsListDetail = new OddsBetsListDetail();
                        SessionBetsListDetail objSessionBetsListDetail = new SessionBetsListDetail();

                        decimal SessionTAmount = 0;

                        if (OddsBetsData != null)
                        {
                            if (OddsBetsData.Tables.Count > 0)
                            {
                                if (OddsBetsData.Tables[0] != null)
                                {
                                    objMatchNSesionBetList.Team1 = OddsBetsData.Tables[0].Rows[0]["R1"].ToString();
                                    objMatchNSesionBetList.Team2 = OddsBetsData.Tables[0].Rows[0]["R2"].ToString();
                                    objMatchNSesionBetList.Team3 = OddsBetsData.Tables[0].Rows[0]["R3"].ToString();
                                    objMatchNSesionBetList.MatchType = OddsBetsData.Tables[0].Rows[0]["MType"].ToString();
                                    objMatchNSesionBetList.MatchStatus = OddsBetsData.Tables[0].Rows[0]["Status"].ToString();
                                }
                                if (OddsBetsData.Tables[1] != null)
                                {
                                    if (OddsBetsData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < OddsBetsData.Tables[1].Rows.Count; i++)
                                        {
                                            objOddsBetsListDetail = new OddsBetsListDetail();
                                            objOddsBetsListDetail.SR = OddsBetsData.Tables[1].Rows[i]["SR"].ToString();
                                            objOddsBetsListDetail.Rate = OddsBetsData.Tables[1].Rows[i]["Rate"].ToString();
                                            objOddsBetsListDetail.Amount = OddsBetsData.Tables[1].Rows[i]["Amount"].ToString();
                                            objOddsBetsListDetail.Mode = OddsBetsData.Tables[1].Rows[i]["BetType"].ToString();
                                            objOddsBetsListDetail.Team = OddsBetsData.Tables[1].Rows[i]["team"].ToString();
                                            objOddsBetsListDetail.Client = OddsBetsData.Tables[1].Rows[i]["UserName"].ToString();
                                            objOddsBetsListDetail.Date = OddsBetsData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            objOddsBetsListDetail.Winner = OddsBetsData.Tables[1].Rows[i]["Winner"].ToString();
                                            objOddsBetsListDetail.Status = OddsBetsData.Tables[1].Rows[i]["Status"].ToString();
                                            objOddsBetsListDetail.Runner1 = OddsBetsData.Tables[1].Rows[i]["Runner1"].ToString();
                                            objOddsBetsListDetail.Runner2 = OddsBetsData.Tables[1].Rows[i]["Runner2"].ToString();
                                            objOddsBetsListDetail.Runner3 = OddsBetsData.Tables[1].Rows[i]["Runner3"].ToString();
                                            objMatchNSesionBetList.oddsBetsListDetail.Add(objOddsBetsListDetail);
                                        }
                                    }
                                }
                            }
                        }

                        if (SessionBetsData != null)
                        {
                            if (SessionBetsData.Tables.Count > 0)
                            {
                                if (SessionBetsData.Tables[0] != null)
                                {
                                    if (SessionBetsData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionBetsData.Tables[0].Rows.Count; i++)
                                        {
                                            objSessionBetsListDetail = new SessionBetsListDetail();
                                            objSessionBetsListDetail.SR = SessionBetsData.Tables[0].Rows[i]["SR"].ToString();
                                            objSessionBetsListDetail.Session = SessionBetsData.Tables[0].Rows[i]["Match"].ToString();
                                            objSessionBetsListDetail.Run = SessionBetsData.Tables[0].Rows[i]["Run"].ToString();
                                            objSessionBetsListDetail.Rate = SessionBetsData.Tables[0].Rows[i]["Rate"].ToString();
                                            objSessionBetsListDetail.Mode = SessionBetsData.Tables[0].Rows[i]["BetType"].ToString();
                                            objSessionBetsListDetail.Amount = SessionBetsData.Tables[0].Rows[i]["Amount"].ToString();
                                            objSessionBetsListDetail.Client = SessionBetsData.Tables[0].Rows[i]["UserName"].ToString();
                                            objSessionBetsListDetail.Date = SessionBetsData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            objSessionBetsListDetail.DecResult = SessionBetsData.Tables[0].Rows[i]["Result"].ToString();
                                            objSessionBetsListDetail.Yes = SessionBetsData.Tables[0].Rows[i]["Yes"].ToString();
                                            objSessionBetsListDetail.No = SessionBetsData.Tables[0].Rows[i]["No"].ToString();
                                            objMatchNSesionBetList.sessionBetsListDetail.Add(objSessionBetsListDetail);

                                            SessionTAmount += Convert.ToDecimal(SessionBetsData.Tables[0].Rows[i]["Amount"].ToString());
                                        }
                                    }
                                }
                            }
                        }

                        if (MatchPLData != null)
                        {
                            if (MatchPLData.Tables.Count > 0)
                            {
                                if (MatchPLData.Tables[0] != null)
                                {
                                    if (MatchPLData.Tables[0].Rows.Count > 0)
                                    {
                                        objMatchNSesionBetList.MatchProfitLoss = MatchPLData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        if (SessionPLData != null)
                        {
                            if (SessionPLData.Tables.Count > 0)
                            {
                                if (SessionPLData.Tables[0] != null)
                                {
                                    if (SessionPLData.Tables[0].Rows.Count > 0)
                                    {
                                        objMatchNSesionBetList.SessionProfitLoss = SessionPLData.Tables[0].Rows[0][0].ToString();
                                    }
                                }
                            }
                        }

                        objMatchNSesionBetList.SessionTotalAmount = SessionTAmount.ToString();

                        response = Ok(new { Data = objMatchNSesionBetList, Status = ResponseStatus.Success });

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
        [Route("GetSessionListByMatchNUser")]
        public async Task<IActionResult> GetSessionListByMatchNUser([FromBody] RequestModel requestModel)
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
                    GetSessionByMatchNUserReqModel model = new GetSessionByMatchNUserReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetSessionByMatchNUserReqModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {

                        var SessionListData = _gamesService.SessionListByMatchNUser(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId, model.CompletedStatus);

                        SessionListByMNU ObjSessionListByMNU = new SessionListByMNU();
                        SessionListByMNUDetails ObjSessionListByMNUDetails = new SessionListByMNUDetails();

                        if (SessionListData != null)
                        {
                            if (SessionListData.Tables.Count > 0)
                            {
                                if (SessionListData.Tables[0] != null)
                                {
                                    if (SessionListData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < SessionListData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjSessionListByMNUDetails = new SessionListByMNUDetails();
                                            ObjSessionListByMNUDetails.SessionName = SessionListData.Tables[0].Rows[i]["Match"].ToString();
                                            ObjSessionListByMNUDetails.SessionId = SessionListData.Tables[0].Rows[i]["SessionId"].ToString();

                                            ObjSessionListByMNU.sessionListByMNUDetails.Add(ObjSessionListByMNUDetails);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjSessionListByMNU, Status = ResponseStatus.Success });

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
        [Route("GetTossBetsNBook")]
        public async Task<IActionResult> GetTossBetsNBook([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdUserIdRequestModel model = new GetRecByMatchIdUserIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdUserIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {
                        var BetHistoryData = _gamesService.GetTossBetsNBook(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        TossBetNBookList tossBetListReponseModel = new TossBetNBookList();
                        TossBetsListDetail tossBetsListDetail = new TossBetsListDetail();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        tossBetListReponseModel.Team1 = BetHistoryData.Tables[0].Rows[0]["R1"].ToString();
                                        tossBetListReponseModel.Team2 = BetHistoryData.Tables[0].Rows[0]["R2"].ToString();
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                        {
                                            tossBetsListDetail = new TossBetsListDetail();
                                            tossBetsListDetail.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                            tossBetsListDetail.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                            tossBetsListDetail.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                            tossBetsListDetail.Mode = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                            tossBetsListDetail.Team = BetHistoryData.Tables[1].Rows[i]["team"].ToString();
                                            tossBetsListDetail.Client = BetHistoryData.Tables[1].Rows[i]["UserName"].ToString();
                                            tossBetsListDetail.Date = BetHistoryData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            tossBetsListDetail.Runner1 = BetHistoryData.Tables[1].Rows[i]["Runner1"].ToString();
                                            tossBetsListDetail.Runner2 = BetHistoryData.Tables[1].Rows[i]["Runner2"].ToString();
                                            tossBetListReponseModel.tossBetsListDetail.Add(tossBetsListDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[2] != null)
                                {
                                    if (BetHistoryData.Tables[2].Rows.Count > 0)
                                    {
                                        tossBetListReponseModel.Runner1 = BetHistoryData.Tables[2].Rows[0]["Runner1"].ToString();
                                        tossBetListReponseModel.Runner2 = BetHistoryData.Tables[2].Rows[0]["Runner2"].ToString();
                                        tossBetListReponseModel.SumRunner1 = BetHistoryData.Tables[2].Rows[0]["SumRunner1"].ToString();
                                        tossBetListReponseModel.SumRunner2 = BetHistoryData.Tables[2].Rows[0]["SumRunner2"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = tossBetListReponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetUserListByBetToss")]
        public async Task<IActionResult> GetUserListByBetToss([FromBody] RequestModel requestModel)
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
                        var UserListData = _gamesService.GetUserListByBetToss(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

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
        [Route("GetCompletedFancy")]
        public async Task<IActionResult> GetCompletedFancy([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdUserIdRequestModel model = new GetRecByMatchIdUserIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdUserIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {
                        var CompletedFancyData = _gamesService.GetCompletedFancy(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        CompletedFancyList objCompletedFancyList = new CompletedFancyList();
                        CompletedFancyDetails objCompletedFancyDetails = new CompletedFancyDetails();

                        if (CompletedFancyData != null)
                        {
                            if (CompletedFancyData.Tables.Count > 0)
                            {
                                if (CompletedFancyData.Tables[0] != null)
                                {
                                    if (CompletedFancyData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < CompletedFancyData.Tables[0].Rows.Count; i++)
                                        {
                                            objCompletedFancyDetails = new CompletedFancyDetails();
                                            objCompletedFancyDetails.SessionName = CompletedFancyData.Tables[0].Rows[i]["SessionName"].ToString();
                                            objCompletedFancyDetails.SessionResult = CompletedFancyData.Tables[0].Rows[i]["SessionResult"].ToString();
                                            objCompletedFancyDetails.CommissionPlus = CompletedFancyData.Tables[0].Rows[i]["CommissionPlus"].ToString();
                                            objCompletedFancyDetails.CommissionMinus = CompletedFancyData.Tables[0].Rows[i]["CommissionMinus"].ToString();
                                            objCompletedFancyDetails.ProfitLoss = CompletedFancyData.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                            objCompletedFancyDetails.Total = CompletedFancyData.Tables[0].Rows[i]["Total"].ToString();
                                            objCompletedFancyList.completedFancyDetails.Add(objCompletedFancyDetails);
                                        }

                                        objCompletedFancyList.Total_CommissionPlus = objCompletedFancyList.completedFancyDetails.Sum(x => Convert.ToDecimal(x.CommissionPlus)).ToString();
                                        objCompletedFancyList.Total_CommissionMinus = objCompletedFancyList.completedFancyDetails.Sum(x => Convert.ToDecimal(x.CommissionMinus)).ToString();
                                        objCompletedFancyList.Total_ProfitLoss = objCompletedFancyList.completedFancyDetails.Sum(x => Convert.ToDecimal(x.ProfitLoss)).ToString();
                                        objCompletedFancyList.Total_Total = objCompletedFancyList.completedFancyDetails.Sum(x => Convert.ToDecimal(x.Total)).ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objCompletedFancyList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetCompletedFancyTotalPL")]
        public async Task<IActionResult> GetCompletedFancyTotalPL([FromBody] RequestModel requestModel)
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
                    GetRecByMatchIdUserIdRequestModel model = new GetRecByMatchIdUserIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchIdUserIdRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId))
                    {
                        var ComFancyTotalPIData = _gamesService.GetCompletedFancyTotalPL(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        ComFancyTotaPLList objComFancyTotaPLList = new ComFancyTotaPLList();
                        ComFancyTotalPLDetails objComFancyTotalPLDetails = new ComFancyTotalPLDetails();


                        if (ComFancyTotalPIData != null
                            && ComFancyTotalPIData.Tables.Count > 0
                            && ComFancyTotalPIData.Tables[0] != null
                            && ComFancyTotalPIData.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ComFancyTotalPIData.Tables[0].Rows.Count; i++)
                            {
                                objComFancyTotalPLDetails = new ComFancyTotalPLDetails();

                                objComFancyTotalPLDetails.UserId = ComFancyTotalPIData.Tables[0].Rows[i]["UserId"].ToString();
                                objComFancyTotalPLDetails.UserType = ComFancyTotalPIData.Tables[0].Rows[i]["UserType"].ToString();
                                objComFancyTotalPLDetails.UserName = ComFancyTotalPIData.Tables[0].Rows[i]["UserName"].ToString();
                                objComFancyTotalPLDetails.PLValue = ComFancyTotalPIData.Tables[0].Rows[i]["Total"].ToString();

                                objComFancyTotaPLList.comFancyTotalPLDetails.Add(objComFancyTotalPLDetails);
                            }

                            response = Ok(new { Data = objComFancyTotaPLList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetAllTypeUserListByMatchBetOdds")]
        public async Task<IActionResult> GetAllTypeUserListByMatchBetOdds([FromBody] RequestModel requestModel)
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
                        var UserListData = _gamesService.GetAllTypeUserListByMatchBetOdds(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchId);

                        UserListAllType ObjUserList = new UserListAllType();

                        // PL List
                        if (UserListData != null && UserListData.Tables.Count > 0 && UserListData.Tables[0] != null && UserListData.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[0].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[0].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[0].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_PL.Add(ObjUserListDetails);
                            }
                        }
                        // DL List
                        if (UserListData != null && UserListData.Tables.Count > 1 && UserListData.Tables[1] != null && UserListData.Tables[1].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[1].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[1].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[1].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_DL.Add(ObjUserListDetails);
                            }
                        }
                        // MDL List
                        if (UserListData != null && UserListData.Tables.Count > 2 && UserListData.Tables[2] != null && UserListData.Tables[2].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[2].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[2].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[2].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_MDL.Add(ObjUserListDetails);
                            }
                        }
                        // ADL List
                        if (UserListData != null && UserListData.Tables.Count > 3 && UserListData.Tables[3] != null && UserListData.Tables[3].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[3].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[3].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[3].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_ADL.Add(ObjUserListDetails);
                            }
                        }


                        // SBA List
                        if (UserListData != null && UserListData.Tables.Count > 4 && UserListData.Tables[4] != null && UserListData.Tables[4].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[4].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[4].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[4].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_SBA.Add(ObjUserListDetails);
                            }
                        }

                        response = Ok(new
                        {
                            Data = ObjUserList,
                            Status = ResponseStatus.Success
                        });
                    }
                    else
                    {
                        response = Ok(new
                        {
                            Message = "Parameters Should not be blank....",
                            Status = ResponseStatus.Failed
                        });
                    }
                }
                else
                {
                    response = Ok(new
                    {
                        Message = "You are not authorized user for this.",
                        Status = ResponseStatus.Failed
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new
                {
                    Message = ex.Message.ToString(),
                    Status = ResponseStatus.Failed
                });
            }

            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserListByMatch")]
        public async Task<IActionResult> GetUserListByMatch([FromBody] RequestModel requestModel)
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

                    GetUserListByMatchReqModel model = new GetUserListByMatchReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetUserListByMatchReqModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId))
                    {
                        var UserListData = _gamesService.GetUserListByMatch(Convert.ToInt32(User.GetUserIdOfLoginUser()), model);

                        UserListAllType ObjUserList = new UserListAllType();

                        // PL List
                        if (UserListData != null && UserListData.Tables.Count > 0 && UserListData.Tables[0] != null && UserListData.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[0].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[0].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[0].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_PL.Add(ObjUserListDetails);
                            }
                        }

                        // DL List
                        if (UserListData != null && UserListData.Tables.Count > 1 && UserListData.Tables[1] != null && UserListData.Tables[1].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[1].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[1].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[1].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_DL.Add(ObjUserListDetails);
                            }
                        }

                        // MDL List
                        if (UserListData != null && UserListData.Tables.Count > 2 && UserListData.Tables[2] != null && UserListData.Tables[2].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[2].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[2].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[2].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_MDL.Add(ObjUserListDetails);
                            }
                        }

                        // ADL List
                        if (UserListData != null && UserListData.Tables.Count > 3 && UserListData.Tables[3] != null && UserListData.Tables[3].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[3].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[3].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[3].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_ADL.Add(ObjUserListDetails);
                            }
                        }

                        // SBA List
                        if (UserListData != null && UserListData.Tables.Count > 4 && UserListData.Tables[4] != null && UserListData.Tables[4].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[4].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[4].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[4].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_SBA.Add(ObjUserListDetails);
                            }
                        }

                        // ADM List
                        if (UserListData != null && UserListData.Tables.Count > 5 && UserListData.Tables[5] != null && UserListData.Tables[5].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[5].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[5].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[5].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_ADM.Add(ObjUserListDetails);
                            }
                        }
                        // OWNER List
                        if (UserListData != null && UserListData.Tables.Count > 6 && UserListData.Tables[6] != null && UserListData.Tables[6].Rows.Count > 0)
                        {
                            for (int i = 0; i < UserListData.Tables[6].Rows.Count; i++)
                            {
                                UserListDetails ObjUserListDetails = new UserListDetails();
                                ObjUserListDetails.UserId = UserListData.Tables[6].Rows[i]["UserId"].ToString();
                                ObjUserListDetails.UserName = UserListData.Tables[6].Rows[i]["UserName"].ToString();
                                ObjUserList.userList_OWNER.Add(ObjUserListDetails);
                            }
                        }

                        response = Ok(new
                        {
                            Data = ObjUserList,
                            Status = ResponseStatus.Success
                        });
                    }
                    else
                    {
                        response = Ok(new
                        {
                            Message = "Parameters Should not be blank....",
                            Status = ResponseStatus.Failed
                        });
                    }
                }
                else
                {
                    response = Ok(new
                    {
                        Message = "You are not authorized user for this.",
                        Status = ResponseStatus.Failed
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new
                {
                    Message = ex.Message.ToString(),
                    Status = ResponseStatus.Failed
                });
            }

            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetRejectedBets")]
        public async Task<IActionResult> GetRejectedBets([FromBody] RequestModel requestModel)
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
                    GetOddsBetsNBookFilterReqModel model = new GetOddsBetsNBookFilterReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetOddsBetsNBookFilterReqModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId))
                    {
                        var RejectedBetsData = _gamesService.GetRejectedBets(User.GetUserIdOfLoginUser(), model);

                        RejectedBetsDetaList objRejectedBetsDetaList = new RejectedBetsDetaList();
                        RejectedBetsDetails objRejectedBetsDetails = new RejectedBetsDetails();

                        if (RejectedBetsData != null)
                        {
                            if (RejectedBetsData.Tables.Count > 0)
                            {
                                if (RejectedBetsData.Tables[0] != null)
                                {
                                    if (RejectedBetsData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < RejectedBetsData.Tables[0].Rows.Count; i++)
                                        {
                                            objRejectedBetsDetails = new RejectedBetsDetails();

                                            objRejectedBetsDetails.UserName = RejectedBetsData.Tables[0].Rows[i]["UserName"].ToString();
                                            objRejectedBetsDetails.RunnerName = RejectedBetsData.Tables[0].Rows[i]["RunnerName"].ToString();
                                            objRejectedBetsDetails.BetType = RejectedBetsData.Tables[0].Rows[i]["BetType"].ToString();
                                            objRejectedBetsDetails.BetPrice = RejectedBetsData.Tables[0].Rows[i]["BetPrice"].ToString();
                                            objRejectedBetsDetails.BetAmount = RejectedBetsData.Tables[0].Rows[i]["BetAmount"].ToString();
                                            objRejectedBetsDetails.Status = RejectedBetsData.Tables[0].Rows[i]["Status"].ToString();
                                            objRejectedBetsDetails.PlaceTime = RejectedBetsData.Tables[0].Rows[i]["PlaceTime"].ToString();

                                            objRejectedBetsDetaList.rejectedBetsDetails.Add(objRejectedBetsDetails);
                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = objRejectedBetsDetaList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetMSPMDNew")]
        public async Task<IActionResult> GetMSPMDNew([FromBody] RequestModel requestModel)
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
                    GetMSPMDNewReqModel model = new GetMSPMDNewReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetMSPMDNewReqModel>(data);

                    if (!string.IsNullOrEmpty(model.MasterId) && !string.IsNullOrEmpty(model.Matchid))
                    {
                        var MSPMDNewData = _gamesService.GetMSPMDNewData(User.GetUserIdOfLoginUser(), model);

                        MSPMDNewDataList objMSPMDNewDataList = new MSPMDNewDataList();
                        MSPMDNewData objMSPMDNewData = new MSPMDNewData();


                        if (MSPMDNewData != null)
                        {
                            if (MSPMDNewData.Tables.Count > 0)
                            {
                                if (MSPMDNewData.Tables[0] != null)
                                {
                                    if (MSPMDNewData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MSPMDNewData.Tables[0].Rows.Count; i++)
                                        {
                                            objMSPMDNewData.UserName = MSPMDNewData.Tables[0].Rows[i]["UserName"].ToString();
                                            objMSPMDNewData.MatchAmt = MSPMDNewData.Tables[0].Rows[i]["MatchAmt"].ToString();
                                            objMSPMDNewData.SessAmt = MSPMDNewData.Tables[0].Rows[i]["SessAmt"].ToString();
                                            objMSPMDNewData.Total = MSPMDNewData.Tables[0].Rows[i]["Total"].ToString();
                                            objMSPMDNewData.MatchComm = MSPMDNewData.Tables[0].Rows[i]["MatchComm"].ToString();
                                            objMSPMDNewData.SessComm = MSPMDNewData.Tables[0].Rows[i]["SessComm"].ToString();
                                            objMSPMDNewData.TotalComm = MSPMDNewData.Tables[0].Rows[i]["TotalComm"].ToString();
                                            objMSPMDNewData.TotalAmt = MSPMDNewData.Tables[0].Rows[i]["TotalAmt"].ToString();
                                            objMSPMDNewData.MyShare = MSPMDNewData.Tables[0].Rows[i]["MyShare"].ToString();
                                            objMSPMDNewData.NetPL = MSPMDNewData.Tables[0].Rows[i]["NetPL"].ToString();

                                            objMSPMDNewDataList.mspmdNewData.Add(objMSPMDNewData);
                                        }

                                        objMSPMDNewDataList.SUM_MatchAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MatchAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MatchAmt"].ToString();
                                        objMSPMDNewDataList.SUM_SessAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.SessAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_SessAmt"].ToString();
                                        objMSPMDNewDataList.SUM_Total = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.Total)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_Total"].ToString();
                                        objMSPMDNewDataList.SUM_MatchComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MatchComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MatchComm"].ToString();
                                        objMSPMDNewDataList.SUM_SessComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.SessComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_SessComm"].ToString();
                                        objMSPMDNewDataList.SUM_TotalComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.TotalComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_TotalComm"].ToString();
                                        objMSPMDNewDataList.SUM_TotalAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.TotalAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_TotalAmt"].ToString();
                                        objMSPMDNewDataList.SUM_MyShare = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MyShare)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MyShare"].ToString();
                                        objMSPMDNewDataList.SUM_NetPL = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.NetPL)).ToString();  //MSPMDNewData.Tables[1].Rows[0]["SUM_NetPL"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objMSPMDNewDataList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetClientSessionPL")]
        public async Task<IActionResult> GetClientSessionPL([FromBody] RequestModel requestModel)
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
                        var MSPMDNewData = _gamesService.GetClientSessionPL(User.GetUserIdOfLoginUser(), model.Id);

                        MSPMDNewDataList objMSPMDNewDataList = new MSPMDNewDataList();
                        MSPMDNewData objMSPMDNewData = new MSPMDNewData();


                        if (MSPMDNewData != null)
                        {
                            if (MSPMDNewData.Tables.Count > 0)
                            {
                                if (MSPMDNewData.Tables[0] != null)
                                {
                                    if (MSPMDNewData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MSPMDNewData.Tables[0].Rows.Count; i++)
                                        {
                                            objMSPMDNewData = new MSPMDNewData();
                                            objMSPMDNewData.UserName = MSPMDNewData.Tables[0].Rows[i]["UserName"].ToString();
                                            objMSPMDNewData.MatchAmt = MSPMDNewData.Tables[0].Rows[i]["MatchAmt"].ToString();
                                            objMSPMDNewData.SessAmt = MSPMDNewData.Tables[0].Rows[i]["SessAmt"].ToString();
                                            objMSPMDNewData.Total = MSPMDNewData.Tables[0].Rows[i]["Total"].ToString();
                                            objMSPMDNewData.MatchComm = MSPMDNewData.Tables[0].Rows[i]["MatchComm"].ToString();
                                            objMSPMDNewData.SessComm = MSPMDNewData.Tables[0].Rows[i]["SessComm"].ToString();
                                            objMSPMDNewData.TotalComm = MSPMDNewData.Tables[0].Rows[i]["TotalComm"].ToString();
                                            objMSPMDNewData.TotalAmt = MSPMDNewData.Tables[0].Rows[i]["TotalAmt"].ToString();
                                            objMSPMDNewData.MyShare = MSPMDNewData.Tables[0].Rows[i]["MyShare"].ToString();
                                            objMSPMDNewData.NetPL = MSPMDNewData.Tables[0].Rows[i]["NetPL"].ToString();

                                            objMSPMDNewDataList.mspmdNewData.Add(objMSPMDNewData);
                                        }

                                        objMSPMDNewDataList.SUM_MatchAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MatchAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MatchAmt"].ToString();
                                        objMSPMDNewDataList.SUM_SessAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.SessAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_SessAmt"].ToString();
                                        objMSPMDNewDataList.SUM_Total = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.Total)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_Total"].ToString();
                                        objMSPMDNewDataList.SUM_MatchComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MatchComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MatchComm"].ToString();
                                        objMSPMDNewDataList.SUM_SessComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.SessComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_SessComm"].ToString();
                                        objMSPMDNewDataList.SUM_TotalComm = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.TotalComm)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_TotalComm"].ToString();
                                        objMSPMDNewDataList.SUM_TotalAmt = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.TotalAmt)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_TotalAmt"].ToString();
                                        objMSPMDNewDataList.SUM_MyShare = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.MyShare)).ToString(); //MSPMDNewData.Tables[1].Rows[0]["SUM_MyShare"].ToString();
                                        objMSPMDNewDataList.SUM_NetPL = objMSPMDNewDataList.mspmdNewData.Sum(x => Convert.ToDecimal(x.NetPL)).ToString();  //MSPMDNewData.Tables[1].Rows[0]["SUM_NetPL"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objMSPMDNewDataList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetClientPL")]
        public async Task<IActionResult> GetClientPL([FromBody] RequestModel requestModel)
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
                    GetClientPLRequestModel model = new GetClientPLRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetClientPLRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchId) && !string.IsNullOrEmpty(model.UserId))
                    {
                        var MSPMDNewData = _gamesService.GetClientPL(User.GetUserIdOfLoginUser(), model.MatchId, model.UserId);

                        ClientPLNewDataList objClientPLNewDataList = new ClientPLNewDataList();
                        ClientPLNewData objClientPLNewData = new ClientPLNewData();


                        if (MSPMDNewData != null)
                        {
                            if (MSPMDNewData.Tables.Count > 0)
                            {
                                if (MSPMDNewData.Tables[0] != null)
                                {
                                    if (MSPMDNewData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MSPMDNewData.Tables[0].Rows.Count; i++)
                                        {
                                            objClientPLNewData = new ClientPLNewData();
                                            objClientPLNewData.UserId = MSPMDNewData.Tables[0].Rows[i]["UserId"].ToString();
                                            objClientPLNewData.UserType = MSPMDNewData.Tables[0].Rows[i]["UserType"].ToString();
                                            objClientPLNewData.UserName = MSPMDNewData.Tables[0].Rows[i]["UserName"].ToString();
                                            objClientPLNewData.MatchAmt = MSPMDNewData.Tables[0].Rows[i]["MatchAmt"].ToString();
                                            objClientPLNewData.SessAmt = MSPMDNewData.Tables[0].Rows[i]["SessAmt"].ToString();
                                            objClientPLNewData.TossAmt = MSPMDNewData.Tables[0].Rows[i]["TossAmt"].ToString();
                                            objClientPLNewData.Total = MSPMDNewData.Tables[0].Rows[i]["Total"].ToString();
                                            objClientPLNewData.MatchComm = MSPMDNewData.Tables[0].Rows[i]["MatchComm"].ToString();
                                            objClientPLNewData.SessComm = MSPMDNewData.Tables[0].Rows[i]["SessComm"].ToString();
                                            objClientPLNewData.TossComm = MSPMDNewData.Tables[0].Rows[i]["TossComm"].ToString();
                                            objClientPLNewData.TotalComm = MSPMDNewData.Tables[0].Rows[i]["TotalComm"].ToString();
                                            objClientPLNewData.TotalAmt = MSPMDNewData.Tables[0].Rows[i]["TotalAmt"].ToString();
                                            objClientPLNewData.MyShare = MSPMDNewData.Tables[0].Rows[i]["MyShare"].ToString();
                                            objClientPLNewData.NetPL = MSPMDNewData.Tables[0].Rows[i]["NetPL"].ToString();

                                            objClientPLNewDataList.clientPLNewData.Add(objClientPLNewData);
                                        }

                                        objClientPLNewDataList.SUM_MatchAmt = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.MatchAmt)).ToString();
                                        objClientPLNewDataList.SUM_SessAmt = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.SessAmt)).ToString();
                                        objClientPLNewDataList.SUM_TossAmt = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.TossAmt)).ToString();
                                        objClientPLNewDataList.SUM_Total = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.Total)).ToString();
                                        objClientPLNewDataList.SUM_MatchComm = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.MatchComm)).ToString();
                                        objClientPLNewDataList.SUM_SessComm = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.SessComm)).ToString();
                                        objClientPLNewDataList.SUM_TossComm = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.TossComm)).ToString();
                                        objClientPLNewDataList.SUM_TotalComm = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.TotalComm)).ToString();
                                        objClientPLNewDataList.SUM_TotalAmt = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.TotalAmt)).ToString();
                                        objClientPLNewDataList.SUM_MyShare = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.MyShare)).ToString();
                                        objClientPLNewDataList.SUM_NetPL = objClientPLNewDataList.clientPLNewData.Sum(x => Convert.ToDecimal(x.NetPL)).ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objClientPLNewDataList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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
        [Route("GetMatchBets")]
        public async Task<IActionResult> GetMatchBets([FromBody] RequestModel requestModel)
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
                        var MatchBetsData = _gamesService.GetMatchBets(User.GetUserIdOfLoginUser(), model.MatchId);

                        MatchBetsList objMatchBetsList = new MatchBetsList();

                        OddsBetsListDetail objOddsBetsListDetail = new OddsBetsListDetail();
                        SessionBetsListDetail objSessionBetsListDetail = new SessionBetsListDetail();
                        TossBetsListDetail objTossBetsListDetail = new TossBetsListDetail();


                        if (MatchBetsData != null)
                        {
                            if (MatchBetsData.Tables.Count > 0)
                            {
                                if (MatchBetsData.Tables[0] != null)
                                {
                                    if (MatchBetsData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MatchBetsData.Tables[0].Rows.Count; i++)
                                        {
                                            objOddsBetsListDetail = new OddsBetsListDetail();
                                            objOddsBetsListDetail.SR = MatchBetsData.Tables[0].Rows[i]["SR"].ToString();
                                            objOddsBetsListDetail.Rate = MatchBetsData.Tables[0].Rows[i]["Rate"].ToString();
                                            objOddsBetsListDetail.Amount = MatchBetsData.Tables[0].Rows[i]["Amount"].ToString();
                                            objOddsBetsListDetail.Mode = MatchBetsData.Tables[0].Rows[i]["BetType"].ToString();
                                            objOddsBetsListDetail.Team = MatchBetsData.Tables[0].Rows[i]["team"].ToString();
                                            objOddsBetsListDetail.Client = MatchBetsData.Tables[0].Rows[i]["UserName"].ToString();
                                            objOddsBetsListDetail.Date = MatchBetsData.Tables[0].Rows[i]["DateCreation"].ToString();
                                            //objOddsBetsListDetail.Winner = MatchBetsData.Tables[1].Rows[i]["Winner"].ToString();
                                            //objOddsBetsListDetail.Status = MatchBetsData.Tables[1].Rows[i]["Status"].ToString();
                                            //objOddsBetsListDetail.Runner1 = MatchBetsData.Tables[1].Rows[i]["Runner1"].ToString();
                                            //objOddsBetsListDetail.Runner2 = MatchBetsData.Tables[1].Rows[i]["Runner2"].ToString();
                                            //objOddsBetsListDetail.Runner3 = MatchBetsData.Tables[1].Rows[i]["Runner3"].ToString();
                                            objMatchBetsList.oddsBetsListDetail.Add(objOddsBetsListDetail);
                                        }
                                    }
                                }

                                if (MatchBetsData.Tables[1] != null)
                                {
                                    if (MatchBetsData.Tables[1].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MatchBetsData.Tables[1].Rows.Count; i++)
                                        {
                                            objSessionBetsListDetail = new SessionBetsListDetail();

                                            objSessionBetsListDetail.SR = MatchBetsData.Tables[1].Rows[i]["SR"].ToString();
                                            objSessionBetsListDetail.Session = MatchBetsData.Tables[1].Rows[i]["Match"].ToString();
                                            objSessionBetsListDetail.Run = MatchBetsData.Tables[1].Rows[i]["Run"].ToString();
                                            objSessionBetsListDetail.Rate = MatchBetsData.Tables[1].Rows[i]["Rate"].ToString();
                                            objSessionBetsListDetail.Mode = MatchBetsData.Tables[1].Rows[i]["BetType"].ToString();
                                            objSessionBetsListDetail.Amount = MatchBetsData.Tables[1].Rows[i]["Amount"].ToString();
                                            objSessionBetsListDetail.Client = MatchBetsData.Tables[1].Rows[i]["UserName"].ToString();
                                            objSessionBetsListDetail.Date = MatchBetsData.Tables[1].Rows[i]["DateCreation"].ToString();
                                            objSessionBetsListDetail.Yes = MatchBetsData.Tables[1].Rows[i]["Yes"].ToString();
                                            objSessionBetsListDetail.No = MatchBetsData.Tables[1].Rows[i]["No"].ToString();
                                            objSessionBetsListDetail.DecResult = MatchBetsData.Tables[1].Rows[i]["No"].ToString(); ;

                                            objMatchBetsList.sessionBetsListDetail.Add(objSessionBetsListDetail);

                                        }
                                    }
                                }

                                if (MatchBetsData.Tables[2] != null)
                                {
                                    if (MatchBetsData.Tables[2].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < MatchBetsData.Tables[2].Rows.Count; i++)
                                        {

                                            objTossBetsListDetail = new TossBetsListDetail();

                                            objTossBetsListDetail.SR = MatchBetsData.Tables[2].Rows[i]["SR"].ToString();
                                            objTossBetsListDetail.Rate = MatchBetsData.Tables[2].Rows[i]["Rate"].ToString();
                                            objTossBetsListDetail.Amount = MatchBetsData.Tables[2].Rows[i]["Amount"].ToString();
                                            objTossBetsListDetail.Mode = MatchBetsData.Tables[2].Rows[i]["BetType"].ToString();
                                            objTossBetsListDetail.Team = MatchBetsData.Tables[2].Rows[i]["team"].ToString();
                                            objTossBetsListDetail.Client = MatchBetsData.Tables[2].Rows[i]["UserName"].ToString();
                                            objTossBetsListDetail.Date = MatchBetsData.Tables[2].Rows[i]["DateCreation"].ToString();

                                            objMatchBetsList.tossBetsListDetail.Add(objTossBetsListDetail);

                                        }
                                    }
                                }
                            }

                            response = Ok(new { Data = objMatchBetsList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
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

        #region Private Method
        private decimal GetProfitLoss(List<AdminBetSessionNew> ss, int stack)
        {
            var p1 = (from s in ss
                      where s.BetType == "NOT" && s.Rate > stack
                      select s.Amount * s.MasterChildShare / 100
                      ).Sum();
            var p2 = (from s in ss
                      where s.BetType == "YES" && s.Rate <= stack
                      select (s.Amount * s.Line / 100) * s.MasterChildShare / 100
                  ).Sum();

            var l1 = (from s in ss
                      where s.BetType == "NOT" && s.Rate <= stack
                      select s.ActAmount * s.MasterChildShare / 100
                ).Sum();
            var l2 = (from s in ss
                      where s.BetType == "YES" && s.Rate > stack
                      select s.Amount * s.MasterChildShare / 100
                  ).Sum();
            var loss = l1 + l2;
            var profit = p1 + p2;
            return loss - profit;
        }
        #endregion
    }
}

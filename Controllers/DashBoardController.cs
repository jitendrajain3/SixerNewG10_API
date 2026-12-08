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
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class DashBoardController : BaseController
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<DashBoardController> _logger;
        public DashBoardController(IDashboardService dashboardService, ILogger<DashBoardController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetDashboard")]
        public async Task<IActionResult> GetDashboard([FromBody] RequestModel requestModel)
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
                    GetDashboardDataBySportIdRequestModel model = new GetDashboardDataBySportIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDashboardDataBySportIdRequestModel>(data);

                    DashboardData DashboardData = new DashboardData();
                    List<SportMatches> SportMatchesList = new List<SportMatches>();
                    SportMatches SportMatchesObj = new SportMatches();

                    List<DashboardMatches> list = new List<DashboardMatches>();
                    DashboardMatches obj = new DashboardMatches();

                    if (!string.IsNullOrEmpty(model.SportId))
                    {
                        var dashboardData = _dashboardService.GetDashboardByUserId(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.SportId);

                        if (dashboardData != null)
                        {
                            if (dashboardData.Tables.Count > 0)
                            {
                                if (dashboardData.Tables[0] != null)
                                {
                                    if (dashboardData.Tables[0].Rows.Count > 0)
                                    {
                                        string allMarketIds = string.Join(",", dashboardData.Tables[0].AsEnumerable().Select(r => new { marketid = r.Field<string>("MarketId") }.marketid).ToList());
                                        var currencyRates = CommonServices.getMatchOddsAndInPlay(allMarketIds).Result;

                                        for (int i = 0; i < dashboardData.Tables[0].Rows.Count; i++)
                                        {
                                            obj = new DashboardMatches();
                                            obj.MatchID = dashboardData.Tables[0].Rows[i]["MatchID"].ToString();
                                            obj.SportID = dashboardData.Tables[0].Rows[i]["SportID"].ToString();
                                            obj.Sport = dashboardData.Tables[0].Rows[i]["Sport"].ToString();
                                            obj.Competition = dashboardData.Tables[0].Rows[i]["Competition"].ToString();
                                            obj.Match = dashboardData.Tables[0].Rows[i]["Match"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.MarketType = dashboardData.Tables[0].Rows[i]["MarketType"].ToString();
                                            obj.EventId = dashboardData.Tables[0].Rows[i]["EventId"].ToString();
                                            obj.MarketId = dashboardData.Tables[0].Rows[i]["MarketId"].ToString();
                                            obj.Team1 = dashboardData.Tables[0].Rows[i]["Team1"].ToString();
                                            obj.Team2 = dashboardData.Tables[0].Rows[i]["Team2"].ToString();
                                            obj.OddsStatus = dashboardData.Tables[0].Rows[i]["OddsStatus"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.SessionStatus = dashboardData.Tables[0].Rows[i]["SessionStatus"].ToString();
                                            obj.BookMakerStatus = dashboardData.Tables[0].Rows[i]["BookMakerStatus"].ToString();
                                            obj.date = dashboardData.Tables[0].Rows[i]["date"].ToString();
                                            obj.TVURL = dashboardData.Tables[0].Rows[i]["TVURL"].ToString();
                                            obj.InPlay = "";
                                            obj.Back0 = "";
                                            obj.Back1 = "";
                                            obj.Back2 = "";
                                            obj.Lay0 = "";
                                            obj.Lay1 = "";
                                            obj.Lay2 = "";

                                            int SportID = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["SportID"].ToString());
                                            int eventid = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["EventId"].ToString());
                                            string MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();

                                            if (currencyRates != null)
                                            {
                                                if (currencyRates.eventTypes != null)
                                                {
                                                    if (currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID) != null)
                                                    {
                                                        EventTypes evntype = currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID);
                                                        if (evntype != null)
                                                        {
                                                            var evntNode = evntype.eventNodes.FirstOrDefault(x => x.eventId == eventid);
                                                            if (evntNode != null)
                                                            {
                                                                if (currencyRates.eventTypes != null && currencyRates.eventTypes.Count != 0)
                                                                {
                                                                    var inplayNode = evntNode.marketNodes[0].state.inplay;
                                                                    var status = evntNode.marketNodes[0].state.status;

                                                                    var runner1 = evntNode.marketNodes[0].runners[0].exchange;
                                                                    var runner2 = evntNode.marketNodes[0].runners[1].exchange;
                                                                    double back1 = 0.0, back2 = 0.0, back0 = 0.0, lay1 = 0.0, lay2 = 0.0, lay0 = 0.0;


                                                                    if (inplayNode == true)
                                                                    {
                                                                        obj.InPlay = "InPlay";
                                                                    }

                                                                    if (runner1.availableToBack != null)
                                                                    {
                                                                        back1 = runner1.availableToBack[0].price;
                                                                    }


                                                                    if (runner1.availableToLay != null)
                                                                    {
                                                                        lay1 = runner1.availableToLay[0].price;
                                                                    }

                                                                    if (runner2.availableToBack != null)
                                                                    {
                                                                        back2 = runner2.availableToBack[0].price;

                                                                    }

                                                                    if (runner2.availableToLay != null)
                                                                    {
                                                                        lay2 = runner2.availableToLay[0].price;
                                                                    }

                                                                    obj.Back1 = back1.ToString();
                                                                    obj.Lay1 = lay1.ToString();

                                                                    obj.Back2 = back2.ToString();
                                                                    obj.Lay2 = lay2.ToString();

                                                                    if (MType == "3")
                                                                    {
                                                                        var runner3 = evntNode.marketNodes[0].runners[2].exchange;
                                                                        if (runner3.availableToBack == null)
                                                                        {
                                                                            back0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            back0 = runner3.availableToBack[0].price;
                                                                        }

                                                                        if (runner3.availableToLay == null)
                                                                        {
                                                                            lay0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            lay0 = runner3.availableToLay[0].price;
                                                                        }

                                                                        obj.Back0 = back0.ToString();
                                                                        obj.Lay0 = lay0.ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        obj.Back0 = "-";
                                                                        obj.Lay0 = "-";
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            list.Add(obj);
                                        }

                                    }
                                }
                            }
                        }

                        var sportsList = list.Select(x => x.Sport).Distinct().ToList();
                        foreach (var sport in sportsList)
                        {
                            SportMatchesObj = new SportMatches();
                            SportMatchesObj.Sport = sport;
                            SportMatchesObj.Mathes = list.Where(x => x.Sport == sport).ToList();
                            SportMatchesList.Add(SportMatchesObj);
                        }
                        DashboardData.SportMathes = SportMatchesList;

                        response = Ok(new { Data = DashboardData, Status = ResponseStatus.Success });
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
        [Route("GetDashboardForClient")]
        public async Task<IActionResult> GetDashboardForClient([FromBody] GetDashboardDataBySportIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.SportId))
                    {
                        DashboardData DashboardData = new DashboardData();
                        List<SportMatches> SportMatchesList = new List<SportMatches>();
                        SportMatches SportMatchesObj = new SportMatches();

                        List<DashboardMatches> list = new List<DashboardMatches>();
                        DashboardMatches obj = new DashboardMatches();

                        var dashboardData = _dashboardService.GetDashboardByUserId(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.SportId);

                        if (dashboardData != null)
                        {
                            if (dashboardData.Tables.Count > 0)
                            {
                                if (dashboardData.Tables[0] != null)
                                {
                                    if (dashboardData.Tables[0].Rows.Count > 0)
                                    {
                                        string allMarketIds = string.Join(",", dashboardData.Tables[0].AsEnumerable().Select(r => new { marketid = r.Field<string>("MarketId") }.marketid).ToList());
                                        var currencyRates = CommonServices.getMatchOddsAndInPlay(allMarketIds).Result;

                                        for (int i = 0; i < dashboardData.Tables[0].Rows.Count; i++)
                                        {
                                            obj = new DashboardMatches();
                                            obj.MatchID = dashboardData.Tables[0].Rows[i]["MatchID"].ToString();
                                            obj.SportID = dashboardData.Tables[0].Rows[i]["SportID"].ToString();
                                            obj.Sport = dashboardData.Tables[0].Rows[i]["Sport"].ToString();
                                            obj.Competition = dashboardData.Tables[0].Rows[i]["Competition"].ToString();
                                            obj.Match = dashboardData.Tables[0].Rows[i]["Match"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.MarketType = dashboardData.Tables[0].Rows[i]["MarketType"].ToString();
                                            obj.EventId = dashboardData.Tables[0].Rows[i]["EventId"].ToString();
                                            obj.MarketId = dashboardData.Tables[0].Rows[i]["MarketId"].ToString();
                                            obj.Team1 = dashboardData.Tables[0].Rows[i]["Team1"].ToString();
                                            obj.Team2 = dashboardData.Tables[0].Rows[i]["Team2"].ToString();
                                            obj.OddsStatus = dashboardData.Tables[0].Rows[i]["OddsStatus"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.SessionStatus = dashboardData.Tables[0].Rows[i]["SessionStatus"].ToString();
                                            obj.BookMakerStatus = dashboardData.Tables[0].Rows[i]["BookMakerStatus"].ToString();
                                            obj.date = dashboardData.Tables[0].Rows[i]["date"].ToString();
                                            obj.TVURL = dashboardData.Tables[0].Rows[i]["TVURL"].ToString();
                                            obj.InPlay = "";
                                            obj.Back0 = "";
                                            obj.Back1 = "";
                                            obj.Back2 = "";
                                            obj.Lay0 = "";
                                            obj.Lay1 = "";
                                            obj.Lay2 = "";
                                            obj.MatchType = dashboardData.Tables[0].Rows[i]["MatchType"].ToString();

                                            int SportID = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["SportID"].ToString());
                                            int eventid = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["EventId"].ToString());
                                            string MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();

                                            if (currencyRates != null)
                                            {
                                                if (currencyRates.eventTypes != null)
                                                {
                                                    if (currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID) != null)
                                                    {
                                                        EventTypes evntype = currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID);
                                                        if (evntype != null)
                                                        {
                                                            var evntNode = evntype.eventNodes.FirstOrDefault(x => x.eventId == eventid);
                                                            if (evntNode != null)
                                                            {
                                                                if (currencyRates.eventTypes != null && currencyRates.eventTypes.Count != 0)
                                                                {
                                                                    var inplayNode = evntNode.marketNodes[0].state.inplay;
                                                                    var status = evntNode.marketNodes[0].state.status;

                                                                    var runner1 = evntNode.marketNodes[0].runners[0].exchange;
                                                                    var runner2 = evntNode.marketNodes[0].runners[1].exchange;
                                                                    double back1 = 0.0, back2 = 0.0, back0 = 0.0, lay1 = 0.0, lay2 = 0.0, lay0 = 0.0;


                                                                    if (inplayNode == true)
                                                                    {
                                                                        obj.InPlay = "InPlay";
                                                                    }

                                                                    if (runner1.availableToBack != null)
                                                                    {
                                                                        back1 = runner1.availableToBack[0].price;
                                                                    }


                                                                    if (runner1.availableToLay != null)
                                                                    {
                                                                        lay1 = runner1.availableToLay[0].price;
                                                                    }

                                                                    if (runner2.availableToBack != null)
                                                                    {
                                                                        back2 = runner2.availableToBack[0].price;

                                                                    }

                                                                    if (runner2.availableToLay != null)
                                                                    {
                                                                        lay2 = runner2.availableToLay[0].price;
                                                                    }

                                                                    obj.Back1 = back1.ToString();
                                                                    obj.Lay1 = lay1.ToString();

                                                                    obj.Back2 = back2.ToString();
                                                                    obj.Lay2 = lay2.ToString();

                                                                    if (MType == "3")
                                                                    {
                                                                        var runner3 = evntNode.marketNodes[0].runners[2].exchange;
                                                                        if (runner3.availableToBack == null)
                                                                        {
                                                                            back0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            back0 = runner3.availableToBack[0].price;
                                                                        }

                                                                        if (runner3.availableToLay == null)
                                                                        {
                                                                            lay0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            lay0 = runner3.availableToLay[0].price;
                                                                        }

                                                                        obj.Back0 = back0.ToString();
                                                                        obj.Lay0 = lay0.ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        obj.Back0 = "-";
                                                                        obj.Lay0 = "-";
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            list.Add(obj);
                                        }

                                    }
                                }
                            }
                        }

                        var sportsList = list.Select(x => x.Sport).Distinct().ToList();
                        foreach (var sport in sportsList)
                        {
                            SportMatchesObj = new SportMatches();
                            SportMatchesObj.Sport = sport;
                            SportMatchesObj.Mathes = list.Where(x => x.Sport == sport).ToList();
                            SportMatchesList.Add(SportMatchesObj);
                        }
                        DashboardData.SportMathes = SportMatchesList;

                        response = Ok(new { Data = DashboardData, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "SportId is mandatory.", Status = ResponseStatus.Failed });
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
        [Route("GetInplayMatch")]
        public async Task<IActionResult> GetInplayMatch([FromBody] RequestModel requestModel)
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
                    GetDashboardDataBySportIdRequestModel model = new GetDashboardDataBySportIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDashboardDataBySportIdRequestModel>(data);

                    DashboardData DashboardData = new DashboardData();
                    List<SportMatches> SportMatchesList = new List<SportMatches>();
                    SportMatches SportMatchesObj = new SportMatches();

                    List<DashboardMatches> list = new List<DashboardMatches>();
                    DashboardMatches obj = new DashboardMatches();

                    if (!string.IsNullOrEmpty(model.SportId))
                    {
                        var dashboardData = _dashboardService.GetDashboardByUserId(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.SportId);

                        if (dashboardData != null)
                        {
                            if (dashboardData.Tables.Count > 0)
                            {
                                if (dashboardData.Tables[0] != null)
                                {
                                    if (dashboardData.Tables[0].Rows.Count > 0)
                                    {
                                        string allMarketIds = string.Join(",", dashboardData.Tables[0].AsEnumerable().Select(r => new { marketid = r.Field<string>("MarketId") }.marketid).ToList());
                                        var currencyRates = CommonServices.getMatchOddsAndInPlay(allMarketIds).Result;

                                        for (int i = 0; i < dashboardData.Tables[0].Rows.Count; i++)
                                        {
                                            obj = new DashboardMatches();
                                            obj.MatchID = dashboardData.Tables[0].Rows[i]["MatchID"].ToString();
                                            obj.SportID = dashboardData.Tables[0].Rows[i]["SportID"].ToString();
                                            obj.Sport = dashboardData.Tables[0].Rows[i]["Sport"].ToString();
                                            obj.Competition = dashboardData.Tables[0].Rows[i]["Competition"].ToString();
                                            obj.Match = dashboardData.Tables[0].Rows[i]["Match"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.MarketType = dashboardData.Tables[0].Rows[i]["MarketType"].ToString();
                                            obj.EventId = dashboardData.Tables[0].Rows[i]["EventId"].ToString();
                                            obj.MarketId = dashboardData.Tables[0].Rows[i]["MarketId"].ToString();
                                            obj.Team1 = dashboardData.Tables[0].Rows[i]["Team1"].ToString();
                                            obj.Team2 = dashboardData.Tables[0].Rows[i]["Team2"].ToString();
                                            obj.OddsStatus = dashboardData.Tables[0].Rows[i]["OddsStatus"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.SessionStatus = dashboardData.Tables[0].Rows[i]["SessionStatus"].ToString();
                                            obj.BookMakerStatus = dashboardData.Tables[0].Rows[i]["BookMakerStatus"].ToString();
                                            obj.date = dashboardData.Tables[0].Rows[i]["date"].ToString();
                                            obj.TVURL = dashboardData.Tables[0].Rows[i]["TVURL"].ToString();
                                            obj.InPlay = "";
                                            obj.Back0 = "";
                                            obj.Back1 = "";
                                            obj.Back2 = "";
                                            obj.Lay0 = "";
                                            obj.Lay1 = "";
                                            obj.Lay2 = "";

                                            int SportID = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["SportID"].ToString());
                                            int eventid = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["EventId"].ToString());
                                            string MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();

                                            if (currencyRates != null)
                                            {
                                                if (currencyRates.eventTypes != null)
                                                {
                                                    if (currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID) != null)
                                                    {
                                                        EventTypes evntype = currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID);
                                                        if (evntype != null)
                                                        {
                                                            var evntNode = evntype.eventNodes.FirstOrDefault(x => x.eventId == eventid);
                                                            if (evntNode != null)
                                                            {
                                                                if (currencyRates.eventTypes != null && currencyRates.eventTypes.Count != 0)
                                                                {
                                                                    var inplayNode = evntNode.marketNodes[0].state.inplay;
                                                                    var status = evntNode.marketNodes[0].state.status;

                                                                    var runner1 = evntNode.marketNodes[0].runners[0].exchange;
                                                                    var runner2 = evntNode.marketNodes[0].runners[1].exchange;
                                                                    double back1 = 0.0, back2 = 0.0, back0 = 0.0, lay1 = 0.0, lay2 = 0.0, lay0 = 0.0;


                                                                    if (inplayNode == true)
                                                                    {
                                                                        obj.InPlay = "InPlay";
                                                                    }
                                                                    else
                                                                    {
                                                                        continue;
                                                                    }

                                                                    if (runner1.availableToBack != null)
                                                                    {
                                                                        back1 = runner1.availableToBack[0].price;
                                                                    }


                                                                    if (runner1.availableToLay != null)
                                                                    {
                                                                        lay1 = runner1.availableToLay[0].price;
                                                                    }

                                                                    if (runner2.availableToBack != null)
                                                                    {
                                                                        back2 = runner2.availableToBack[0].price;

                                                                    }

                                                                    if (runner2.availableToLay != null)
                                                                    {
                                                                        lay2 = runner2.availableToLay[0].price;
                                                                    }

                                                                    obj.Back1 = back1.ToString();
                                                                    obj.Lay1 = lay1.ToString();

                                                                    obj.Back2 = back2.ToString();
                                                                    obj.Lay2 = lay2.ToString();

                                                                    if (MType == "3")
                                                                    {
                                                                        var runner3 = evntNode.marketNodes[0].runners[2].exchange;
                                                                        if (runner3.availableToBack == null)
                                                                        {
                                                                            back0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            back0 = runner3.availableToBack[0].price;
                                                                        }

                                                                        if (runner3.availableToLay == null)
                                                                        {
                                                                            lay0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            lay0 = runner3.availableToLay[0].price;
                                                                        }

                                                                        obj.Back0 = back0.ToString();
                                                                        obj.Lay0 = lay0.ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        obj.Back0 = "-";
                                                                        obj.Lay0 = "-";
                                                                    }

                                                                    list.Add(obj);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }

                                        }

                                    }
                                }
                            }
                        }

                        var sportsList = list.Select(x => x.Sport).Distinct().ToList();
                        foreach (var sport in sportsList)
                        {
                            SportMatchesObj = new SportMatches();
                            SportMatchesObj.Sport = sport;
                            SportMatchesObj.Mathes = list.Where(x => x.Sport == sport).ToList();
                            SportMatchesList.Add(SportMatchesObj);
                        }
                        DashboardData.SportMathes = SportMatchesList;

                        response = Ok(new { Data = DashboardData, Status = ResponseStatus.Success });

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
        [Route("GetInplayMatchForClient")]
        public async Task<IActionResult> GetInplayMatchForClient([FromBody] GetDashboardDataBySportIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.SportId))
                    {
                        DashboardData DashboardData = new DashboardData();
                        List<SportMatches> SportMatchesList = new List<SportMatches>();
                        SportMatches SportMatchesObj = new SportMatches();

                        List<DashboardMatches> list = new List<DashboardMatches>();
                        DashboardMatches obj = new DashboardMatches();

                        var dashboardData = _dashboardService.GetDashboardByUserId(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.SportId);

                        if (dashboardData != null)
                        {
                            if (dashboardData.Tables.Count > 0)
                            {
                                if (dashboardData.Tables[0] != null)
                                {
                                    if (dashboardData.Tables[0].Rows.Count > 0)
                                    {
                                        string allMarketIds = string.Join(",", dashboardData.Tables[0].AsEnumerable().Select(r => new { marketid = r.Field<string>("MarketId") }.marketid).ToList());
                                        var currencyRates = CommonServices.getMatchOddsAndInPlay(allMarketIds).Result;

                                        for (int i = 0; i < dashboardData.Tables[0].Rows.Count; i++)
                                        {
                                            obj = new DashboardMatches();
                                            obj.MatchID = dashboardData.Tables[0].Rows[i]["MatchID"].ToString();
                                            obj.SportID = dashboardData.Tables[0].Rows[i]["SportID"].ToString();
                                            obj.Sport = dashboardData.Tables[0].Rows[i]["Sport"].ToString();
                                            obj.Competition = dashboardData.Tables[0].Rows[i]["Competition"].ToString();
                                            obj.Match = dashboardData.Tables[0].Rows[i]["Match"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.MarketType = dashboardData.Tables[0].Rows[i]["MarketType"].ToString();
                                            obj.EventId = dashboardData.Tables[0].Rows[i]["EventId"].ToString();
                                            obj.MarketId = dashboardData.Tables[0].Rows[i]["MarketId"].ToString();
                                            obj.Team1 = dashboardData.Tables[0].Rows[i]["Team1"].ToString();
                                            obj.Team2 = dashboardData.Tables[0].Rows[i]["Team2"].ToString();
                                            obj.OddsStatus = dashboardData.Tables[0].Rows[i]["OddsStatus"].ToString();
                                            obj.MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();
                                            obj.SessionStatus = dashboardData.Tables[0].Rows[i]["SessionStatus"].ToString();
                                            obj.BookMakerStatus = dashboardData.Tables[0].Rows[i]["BookMakerStatus"].ToString();
                                            obj.date = dashboardData.Tables[0].Rows[i]["date"].ToString();
                                            obj.TVURL = dashboardData.Tables[0].Rows[i]["TVURL"].ToString();
                                            obj.InPlay = "";
                                            obj.Back0 = "";
                                            obj.Back1 = "";
                                            obj.Back2 = "";
                                            obj.Lay0 = "";
                                            obj.Lay1 = "";
                                            obj.Lay2 = "";

                                            int SportID = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["SportID"].ToString());
                                            int eventid = Convert.ToInt32(dashboardData.Tables[0].Rows[i]["EventId"].ToString());
                                            string MType = dashboardData.Tables[0].Rows[i]["MType"].ToString();

                                            if (currencyRates != null)
                                            {
                                                if (currencyRates.eventTypes != null)
                                                {
                                                    if (currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID) != null)
                                                    {
                                                        EventTypes evntype = currencyRates.eventTypes.FirstOrDefault(x => x.eventTypeId == SportID);
                                                        if (evntype != null)
                                                        {
                                                            var evntNode = evntype.eventNodes.FirstOrDefault(x => x.eventId == eventid);
                                                            if (evntNode != null)
                                                            {
                                                                if (currencyRates.eventTypes != null && currencyRates.eventTypes.Count != 0)
                                                                {
                                                                    var inplayNode = evntNode.marketNodes[0].state.inplay;
                                                                    var status = evntNode.marketNodes[0].state.status;

                                                                    var runner1 = evntNode.marketNodes[0].runners[0].exchange;
                                                                    var runner2 = evntNode.marketNodes[0].runners[1].exchange;
                                                                    double back1 = 0.0, back2 = 0.0, back0 = 0.0, lay1 = 0.0, lay2 = 0.0, lay0 = 0.0;


                                                                    if (inplayNode == true)
                                                                    {
                                                                        obj.InPlay = "InPlay";
                                                                    }
                                                                    else
                                                                    {
                                                                        continue;
                                                                    }

                                                                    if (runner1.availableToBack != null)
                                                                    {
                                                                        back1 = runner1.availableToBack[0].price;
                                                                    }


                                                                    if (runner1.availableToLay != null)
                                                                    {
                                                                        lay1 = runner1.availableToLay[0].price;
                                                                    }

                                                                    if (runner2.availableToBack != null)
                                                                    {
                                                                        back2 = runner2.availableToBack[0].price;

                                                                    }

                                                                    if (runner2.availableToLay != null)
                                                                    {
                                                                        lay2 = runner2.availableToLay[0].price;
                                                                    }

                                                                    obj.Back1 = back1.ToString();
                                                                    obj.Lay1 = lay1.ToString();

                                                                    obj.Back2 = back2.ToString();
                                                                    obj.Lay2 = lay2.ToString();

                                                                    if (MType == "3")
                                                                    {
                                                                        var runner3 = evntNode.marketNodes[0].runners[2].exchange;
                                                                        if (runner3.availableToBack == null)
                                                                        {
                                                                            back0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            back0 = runner3.availableToBack[0].price;
                                                                        }

                                                                        if (runner3.availableToLay == null)
                                                                        {
                                                                            lay0 = 0.0;
                                                                        }
                                                                        else
                                                                        {
                                                                            lay0 = runner3.availableToLay[0].price;
                                                                        }

                                                                        obj.Back0 = back0.ToString();
                                                                        obj.Lay0 = lay0.ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        obj.Back0 = "-";
                                                                        obj.Lay0 = "-";
                                                                    }

                                                                    list.Add(obj);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }

                                        }

                                    }
                                }
                            }
                        }

                        var sportsList = list.Select(x => x.Sport).Distinct().ToList();
                        foreach (var sport in sportsList)
                        {
                            SportMatchesObj = new SportMatches();
                            SportMatchesObj.Sport = sport;
                            SportMatchesObj.Mathes = list.Where(x => x.Sport == sport).ToList();
                            SportMatchesList.Add(SportMatchesObj);
                        }
                        DashboardData.SportMathes = SportMatchesList;

                        response = Ok(new { Data = DashboardData, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "SportId is mandatory.", Status = ResponseStatus.Failed });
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
        [Route("GetCupRateTeamDetails")]
        public async Task<IActionResult> GetCupRateTeamDetails()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.T20.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    MatchData = CommonServices.GetTeenPattiOddsT20().Result;
                    response = Ok(new { Data = MatchData, Status = ResponseStatus.Success });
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
        [Route("GetPanelUserList")]
        public async Task<IActionResult> GetPanelUserList()
        {
            IActionResult response = Unauthorized();
            UserCountList userCountList = new UserCountList();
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
                    var userData = _dashboardService.GetPanelUserList(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                    if (userData != null)
                    {
                        if (userData.Tables.Count > 0)
                        {
                            if (userData.Tables[0] != null)
                            {
                                if (userData.Tables[0].Rows.Count > 0)
                                {
                                    UserCount objUserCount = new UserCount();
                                    for (int i = 0; i < userData.Tables[0].Rows.Count; i++)
                                    {
                                        objUserCount = new UserCount();

                                        objUserCount.UserType = userData.Tables[0].Rows[i]["UserType"].ToString();
                                        objUserCount.NoOfCount = userData.Tables[0].Rows[i]["NoOfCount"].ToString();

                                        userCountList.UserCountLists.Add(objUserCount);
                                    }
                                }
                            }
                        }
                    }

                    response = Ok(new { Data = userCountList, Status = ResponseStatus.Success });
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

using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Models;
using BigBossClone.Services;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using BigBossClone.ViewModels.Casino;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class PlayerController : BaseController
    {
        private readonly IPlayerService _playerService;
        private readonly ILogger<PlayerController> _logger;
        public PlayerController(IPlayerService playerService, ILogger<PlayerController> logger)
        {
            _playerService = playerService;
            _logger = logger;
        }

 
        //Test
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("CheckMatchStatus")]
        public async Task<IActionResult> CheckMatchStatus([FromBody] RequestModel requestModel)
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
                        int MatchId = 0;
                        string MarketId = "";
                        if (model.Id.Contains('.'))
                        {
                            MatchId = 0;
                            MarketId = model.Id.ToString();
                        }
                        else
                        {
                            MatchId = Convert.ToInt32(model.Id);
                            MarketId = "";
                        }
                        var playerData = _playerService.CheckMatchStatus(Convert.ToInt32(User.GetUserIdOfLoginUser()), MatchId, MarketId);

                        PlayerStatus playerStatus = new PlayerStatus();
                        if (playerData != null)
                        {
                            if (playerData.Tables.Count > 0)
                            {
                                if (playerData.Tables[0] != null)
                                {
                                    if (playerData.Tables[0].Rows.Count > 0)
                                    {
                                        playerStatus.SportStatus = playerData.Tables[0].Rows[0]["SportStatus"].ToString();
                                        playerStatus.MatchStatus = playerData.Tables[0].Rows[0]["MatchStatus"].ToString();
                                        playerStatus.OddsStatus = playerData.Tables[0].Rows[0]["OddsStatus"].ToString();
                                        playerStatus.SessionStatus = playerData.Tables[0].Rows[0]["SessionStatus"].ToString();
                                        playerStatus.BookMakerStatus = playerData.Tables[0].Rows[0]["BookMakerStatus"].ToString();
                                        playerStatus.MDelay = playerData.Tables[0].Rows[0]["MDelay"].ToString();
                                        playerStatus.SDelay = playerData.Tables[0].Rows[0]["SDelay"].ToString();
                                        playerStatus.BDelay = playerData.Tables[0].Rows[0]["BDelay"].ToString();
                                        playerStatus.TDelay = playerData.Tables[0].Rows[0]["TDelay"].ToString();
                                    }
                                }
                                if (playerData.Tables[1] != null)
                                {
                                    if (playerData.Tables[1].Rows.Count > 0)
                                    {
                                        playerStatus.Team1 = playerData.Tables[1].Rows[0]["Team1"].ToString();
                                        playerStatus.Team2 = playerData.Tables[1].Rows[0]["Team2"].ToString();
                                        playerStatus.Team3 = "The Draw";
                                        playerStatus.MarketId = playerData.Tables[1].Rows[0]["MarketId"].ToString();
                                        playerStatus.EventId = playerData.Tables[1].Rows[0]["EventId"].ToString();
                                        playerStatus.SportID = playerData.Tables[1].Rows[0]["SportID"].ToString();
                                        playerStatus.Dates = playerData.Tables[1].Rows[0]["Dates"].ToString();
                                        playerStatus.MarketType = playerData.Tables[1].Rows[0]["MarketType"].ToString();
                                        playerStatus.MatchName = playerData.Tables[1].Rows[0]["Match"].ToString();
                                        playerStatus.TossMinStake = playerData.Tables[1].Rows[0]["MinStakeToss"].ToString();
                                        playerStatus.TossMaxStake = playerData.Tables[1].Rows[0]["MaxStakeToss"].ToString();
                                        playerStatus.TossMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitToss"].ToString();
                                        playerStatus.OddsMinStake = playerData.Tables[1].Rows[0]["MinStake"].ToString();
                                        playerStatus.OddsMaxStake = playerData.Tables[1].Rows[0]["MaxStake"].ToString();
                                        playerStatus.OddsMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitOdds"].ToString();
                                        playerStatus.BookMinStake = playerData.Tables[1].Rows[0]["MinStakeBook"].ToString();
                                        playerStatus.BookMaxStake = playerData.Tables[1].Rows[0]["MaxStakeBook"].ToString();
                                        playerStatus.BookMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitBook"].ToString();
                                        playerStatus.SessionMinStake = playerData.Tables[1].Rows[0]["MinStakeSession"].ToString();
                                        playerStatus.SessionMaxStake = playerData.Tables[1].Rows[0]["MaxStakeSession"].ToString();
                                        playerStatus.SessionMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitSessn"].ToString();
                                        playerStatus.Competition = playerData.Tables[1].Rows[0]["Competition"].ToString();
                                        playerStatus.ScoreId = playerData.Tables[1].Rows[0]["ScoreId"].ToString();
                                        playerStatus.TVURL = playerData.Tables[1].Rows[0]["TVURL"].ToString();
                                        playerStatus.MType = playerData.Tables[1].Rows[0]["MType"].ToString();
                                    }
                                }
                                if (playerData.Tables[2] != null)
                                {
                                    if (playerData.Tables[2].Rows.Count > 0)
                                    {
                                        playerStatus.BetSlips = playerData.Tables[2].Rows[0]["BetSlips"].ToString();
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = playerStatus, Status = ResponseStatus.Success });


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
        [Route("CheckMatchStatusForClient")]
        public async Task<IActionResult> CheckMatchStatusForClient([FromBody] GetDataByIdRequestModel model)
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
                    //GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    int MatchId = 0;
                    string MarketId = "";
                    if (model.Id.Contains('.'))
                    {
                        MatchId = 0;
                        MarketId = model.Id.ToString();
                    }
                    else
                    {
                        MatchId = Convert.ToInt32(model.Id);
                        MarketId = "";
                    }
                    var playerData = _playerService.CheckMatchStatus(Convert.ToInt32(User.GetUserIdOfLoginUser()), MatchId, MarketId);

                    PlayerStatus playerStatus = new PlayerStatus();
                    if (playerData != null)
                    {
                        if (playerData.Tables.Count > 0)
                        {
                            if (playerData.Tables[0] != null)
                            {
                                if (playerData.Tables[0].Rows.Count > 0)
                                {
                                    playerStatus.SportStatus = playerData.Tables[0].Rows[0]["SportStatus"].ToString();
                                    playerStatus.MatchStatus = playerData.Tables[0].Rows[0]["MatchStatus"].ToString();
                                    playerStatus.OddsStatus = playerData.Tables[0].Rows[0]["OddsStatus"].ToString();
                                    playerStatus.SessionStatus = playerData.Tables[0].Rows[0]["SessionStatus"].ToString();
                                    playerStatus.BookMakerStatus = playerData.Tables[0].Rows[0]["BookMakerStatus"].ToString();
                                    playerStatus.MDelay = playerData.Tables[0].Rows[0]["MDelay"].ToString();
                                    playerStatus.SDelay = playerData.Tables[0].Rows[0]["SDelay"].ToString();
                                    playerStatus.BDelay = playerData.Tables[0].Rows[0]["BDelay"].ToString();
                                    playerStatus.TDelay = playerData.Tables[0].Rows[0]["TDelay"].ToString();
                                }
                            }
                            if (playerData.Tables[1] != null)
                            {
                                if (playerData.Tables[1].Rows.Count > 0)
                                {
                                    playerStatus.Team1 = playerData.Tables[1].Rows[0]["Team1"].ToString();
                                    playerStatus.Team2 = playerData.Tables[1].Rows[0]["Team2"].ToString();
                                    playerStatus.MarketId = playerData.Tables[1].Rows[0]["MarketId"].ToString();
                                    playerStatus.EventId = playerData.Tables[1].Rows[0]["EventId"].ToString();
                                    playerStatus.SportID = playerData.Tables[1].Rows[0]["SportID"].ToString();
                                    playerStatus.Dates = playerData.Tables[1].Rows[0]["Dates"].ToString();
                                    playerStatus.MarketType = playerData.Tables[1].Rows[0]["MarketType"].ToString();
                                    playerStatus.MatchName = playerData.Tables[1].Rows[0]["Match"].ToString();
                                    playerStatus.TossMinStake = playerData.Tables[1].Rows[0]["MinStakeToss"].ToString();
                                    playerStatus.TossMaxStake = playerData.Tables[1].Rows[0]["MaxStakeToss"].ToString();
                                    playerStatus.TossMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitToss"].ToString();
                                    playerStatus.OddsMinStake = playerData.Tables[1].Rows[0]["MinStake"].ToString();
                                    playerStatus.OddsMaxStake = playerData.Tables[1].Rows[0]["MaxStake"].ToString();
                                    playerStatus.OddsMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitOdds"].ToString();
                                    playerStatus.BookMinStake = playerData.Tables[1].Rows[0]["MinStakeBook"].ToString();
                                    playerStatus.BookMaxStake = playerData.Tables[1].Rows[0]["MaxStakeBook"].ToString();
                                    playerStatus.BookMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitBook"].ToString();
                                    playerStatus.SessionMinStake = playerData.Tables[1].Rows[0]["MinStakeSession"].ToString();
                                    playerStatus.SessionMaxStake = playerData.Tables[1].Rows[0]["MaxStakeSession"].ToString();
                                    playerStatus.SessionMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitSessn"].ToString();
                                    playerStatus.Competition = playerData.Tables[1].Rows[0]["Competition"].ToString();
                                    playerStatus.ScoreId = playerData.Tables[1].Rows[0]["ScoreId"].ToString();
                                    playerStatus.TVURL = playerData.Tables[1].Rows[0]["TVURL"].ToString();
                                    playerStatus.MType = playerData.Tables[1].Rows[0]["MType"].ToString();
                                }
                            }
                            if (playerData.Tables[2] != null)
                            {
                                if (playerData.Tables[2].Rows.Count > 0)
                                {
                                    playerStatus.BetSlips = playerData.Tables[2].Rows[0]["BetSlips"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerStatus.BetSlips))
                            {
                                playerStatus.BetSlips = "10,20,50,100,500,1000";
                            }

                            if (playerData.Tables[3] != null)
                            {
                                if (playerData.Tables[3].Rows.Count > 0)
                                {
                                    playerStatus.OddsMessage = playerData.Tables[3].Rows[0]["OddsMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerStatus.OddsMessage))
                            {
                                playerStatus.OddsMessage = "";
                            }

                            if (playerData.Tables[4] != null)
                            {
                                if (playerData.Tables[4].Rows.Count > 0)
                                {
                                    playerStatus.BookMakerMessage = playerData.Tables[4].Rows[0]["BookMakerMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerStatus.BookMakerMessage))
                            {
                                playerStatus.BookMakerMessage = "";
                            }

                            if (playerData.Tables[5] != null)
                            {
                                if (playerData.Tables[5].Rows.Count > 0)
                                {
                                    playerStatus.SessionMessage = playerData.Tables[5].Rows[0]["SessionMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerStatus.SessionMessage))
                            {
                                playerStatus.SessionMessage = "";
                            }

                            if (playerData.Tables[6] != null)
                            {
                                if (playerData.Tables[6].Rows.Count > 0)
                                {
                                    playerStatus.TossMessage = playerData.Tables[6].Rows[0]["TossMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerStatus.TossMessage))
                            {
                                playerStatus.TossMessage = "";
                            }
                        }
                    }

                    response = Ok(new { Data = playerStatus, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("CheckCasinoStatus")]
        public async Task<IActionResult> CheckCasinoStatus([FromBody] RequestModel requestModel)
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

                    string Competition = model.Id.ToString();
                    var playerData = _playerService.CheckCasinoStatus(Convert.ToInt32(User.GetUserIdOfLoginUser()), Competition);

                    PlayerCasinoStatus playerCasinoStatus = new PlayerCasinoStatus();
                    if (playerData != null)
                    {
                        if (playerData.Tables.Count > 0)
                        {
                            if (playerData.Tables[0] != null)
                            {
                                if (playerData.Tables[0].Rows.Count > 0)
                                {
                                    playerCasinoStatus.SportStatus = playerData.Tables[0].Rows[0]["SportStatus"].ToString();
                                }
                            }
                            if (playerData.Tables[1] != null)
                            {
                                if (playerData.Tables[1].Rows.Count > 0)
                                {
                                    playerCasinoStatus.CDelay = playerData.Tables[1].Rows[0]["CDelay"].ToString();
                                    playerCasinoStatus.CasinoMinStake = playerData.Tables[1].Rows[0]["MinStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxStake = playerData.Tables[1].Rows[0]["MaxStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitCasino"].ToString();
                                }
                            }
                            if (playerData.Tables[2] != null)
                            {
                                if (playerData.Tables[2].Rows.Count > 0)
                                {
                                    playerCasinoStatus.BetSlips = playerData.Tables[2].Rows[0]["BetSlips"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerCasinoStatus.BetSlips))
                            {
                                playerCasinoStatus.BetSlips = "10,20,50,100,500,1000";
                            }
                        }
                    }

                    response = Ok(new { Data = playerCasinoStatus, Status = ResponseStatus.Success });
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
        [Route("CheckCasinoStatusForClient")]
        public async Task<IActionResult> CheckCasinoStatusForClient([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                //if (string.IsNullOrEmpty(model.Id))
                //{
                //    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                //    return response;
                //}

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    //GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);


                    string Competition = model.Id.ToString();
                    var playerData = _playerService.CheckCasinoStatus(Convert.ToInt32(User.GetUserIdOfLoginUser()), Competition);

                    PlayerCasinoStatus playerCasinoStatus = new PlayerCasinoStatus();
                    if (playerData != null)
                    {
                        if (playerData.Tables.Count > 0)
                        {
                            if (playerData.Tables[0] != null)
                            {
                                if (playerData.Tables[0].Rows.Count > 0)
                                {
                                    playerCasinoStatus.SportStatus = playerData.Tables[0].Rows[0]["SportStatus"].ToString();
                                    playerCasinoStatus.BlockBetting = playerData.Tables[0].Rows[0]["BlockBetting"].ToString();
                                    playerCasinoStatus.BlockCasinoBetting = playerData.Tables[0].Rows[0]["BlockCasinoBetting"].ToString();
                                }
                            }
                            if (playerData.Tables[1] != null)
                            {
                                if (playerData.Tables[1].Rows.Count > 0)
                                {
                                    playerCasinoStatus.CDelay = playerData.Tables[1].Rows[0]["CDelay"].ToString();
                                    playerCasinoStatus.CasinoMinStake = playerData.Tables[1].Rows[0]["MinStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxStake = playerData.Tables[1].Rows[0]["MaxStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitCasino"].ToString();
                                }
                            }
                            if (playerData.Tables[2] != null)
                            {
                                if (playerData.Tables[2].Rows.Count > 0)
                                {
                                    playerCasinoStatus.BetSlips = playerData.Tables[2].Rows[0]["BetSlips"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(playerCasinoStatus.BetSlips))
                            {
                                playerCasinoStatus.BetSlips = "10,20,50,100,500,1000";
                            }
                        }
                    }

                    response = Ok(new { Data = playerCasinoStatus, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCricketTossOdds")]
        public async Task<IActionResult> GetCricketTossOdds([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                GetTossOdds obj = new GetTossOdds();
                List<TossOdds> TossOddsList = new List<TossOdds>();
                TossOdds objTossOdds = new TossOdds();
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    // GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    // var data = ClsCrypto.Decrypt(requestModel.data);
                    // model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    DataTable tossOdds = new DataTable();
                    var getCricketTossOdds = _playerService.GetCricketTossOdds(model.Id);
                    if (getCricketTossOdds != null)
                    {
                        if (getCricketTossOdds.Tables.Count > 0)
                        {
                            if (getCricketTossOdds.Tables[0] != null)
                            {
                                if (getCricketTossOdds.Tables[0].Rows.Count > 0)
                                {
                                    tossOdds = getCricketTossOdds.Tables[0];
                                    obj.EventId = tossOdds.Rows[0]["EventId"].ToString();
                                    obj.MatchId = tossOdds.Rows[0]["MatchId"].ToString();
                                    obj.MatchName = tossOdds.Rows[0]["MatchName"].ToString();
                                    obj.Status = tossOdds.Rows[0]["Status"].ToString();
                                }
                            }
                            if (getCricketTossOdds.Tables[1] != null)
                            {
                                if (getCricketTossOdds.Tables[1].Rows.Count > 0)
                                {
                                    objTossOdds = new TossOdds();
                                    tossOdds = new DataTable();
                                    tossOdds = getCricketTossOdds.Tables[1];
                                    objTossOdds.TeamName = tossOdds.Rows[0]["TeamName"].ToString();
                                    objTossOdds.Runner = tossOdds.Rows[0]["Runner"].ToString();
                                    objTossOdds.Name = tossOdds.Rows[0]["Name"].ToString();
                                    objTossOdds.BackPrice = tossOdds.Rows[0]["BackPrice"].ToString();
                                    objTossOdds.BackSize = tossOdds.Rows[0]["BackSize"].ToString();
                                    objTossOdds.LayPrice = tossOdds.Rows[0]["LayPrice"].ToString();
                                    objTossOdds.LaySize = tossOdds.Rows[0]["LaySize"].ToString();
                                    TossOddsList.Add(objTossOdds);
                                }
                            }
                            if (getCricketTossOdds.Tables[2] != null)
                            {
                                if (getCricketTossOdds.Tables[2].Rows.Count > 0)
                                {
                                    objTossOdds = new TossOdds();
                                    tossOdds = new DataTable();
                                    tossOdds = getCricketTossOdds.Tables[2];
                                    objTossOdds.TeamName = tossOdds.Rows[0]["TeamName"].ToString();
                                    objTossOdds.Runner = tossOdds.Rows[0]["Runner"].ToString();
                                    objTossOdds.Name = tossOdds.Rows[0]["Name"].ToString();
                                    objTossOdds.BackPrice = tossOdds.Rows[0]["BackPrice"].ToString();
                                    objTossOdds.BackSize = tossOdds.Rows[0]["BackSize"].ToString();
                                    objTossOdds.LayPrice = tossOdds.Rows[0]["LayPrice"].ToString();
                                    objTossOdds.LaySize = tossOdds.Rows[0]["LaySize"].ToString();
                                    TossOddsList.Add(objTossOdds);
                                }
                            }
                            obj.TossOddsList = TossOddsList;
                        }
                    }

                    response = Ok(new { Data = obj, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCricketOdd")]
        public async Task<IActionResult> GetCricketMatchOdds([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                fairModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetOddDataRequestModel model = new GetOddDataRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetOddDataRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MarketId) && !string.IsNullOrEmpty(model.EventId))
                    {
                        DataTable activeSession = new DataTable();
                        // MatchData = CommonServices.GetMyMarket("4", model.MarketId, model.EventId).Result;

                        response = Ok(new { Data = MatchData, Status = ResponseStatus.Success });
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
        [Route("GetCricketBookMakerOdds")]
        public async Task<IActionResult> GetCricketBookMakerOdds([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                fairModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetOddDataRequestModel model = new GetOddDataRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetOddDataRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MarketId) && !string.IsNullOrEmpty(model.EventId))
                    {

                        DataTable activeSession = new DataTable();
                        //MatchData = CommonServices.GetBookMakerMarket("4", model.MarketId, model.EventId).Result;

                        response = Ok(new { Data = MatchData, Status = ResponseStatus.Success });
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
        [Route("GetActiveSession")]
        public async Task<IActionResult> GetActiveSession([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {


                GetActiveSessionList GetActiveSessionList = new GetActiveSessionList();
                List<GetActiveSession> GetActiveSession = new List<GetActiveSession>();
                List<GetPlacedBetSession> GetPlacedBetSession = new List<GetPlacedBetSession>();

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
                        DataTable activeSession = new DataTable();
                        var getActiveSession = _playerService.GetActiveSession(model.Id, User.GetUserIdOfLoginUser());
                        if (getActiveSession != null)
                        {
                            if (getActiveSession.Tables.Count > 0)
                            {
                                if (getActiveSession.Tables[0] != null)
                                {
                                    if (getActiveSession.Tables[0].Rows.Count > 0)
                                    {
                                        GetActiveSession obj = new GetActiveSession();
                                        activeSession = getActiveSession.Tables[0];
                                        for (int i = 0; i < activeSession.Rows.Count; i++)
                                        {
                                            obj = new GetActiveSession();
                                            obj.ID = activeSession.Rows[i]["ID"].ToString();
                                            obj.Remark = activeSession.Rows[i]["MarketId"].ToString();
                                            obj.SessionID = activeSession.Rows[i]["SessionID"].ToString();
                                            obj.MatchID = activeSession.Rows[i]["MatchID"].ToString();
                                            obj.SessionType = activeSession.Rows[i]["Min"].ToString();
                                            obj.Min = activeSession.Rows[i]["Min"].ToString();
                                            obj.Max = activeSession.Rows[i]["Max"].ToString();
                                            obj.IsActive = activeSession.Rows[i]["IsActive"].ToString();
                                            obj.PL = activeSession.Rows[i]["PL"].ToString();
                                            obj.RunnerName = activeSession.Rows[i]["RunnerName"].ToString();
                                            obj.Position = activeSession.Rows[i]["Position"].ToString();
                                            GetActiveSession.Add(obj);
                                        }
                                    }
                                }

                                if (getActiveSession.Tables[1] != null)
                                {
                                    if (getActiveSession.Tables[1].Rows.Count > 0)
                                    {
                                        GetPlacedBetSession objGetPlacedBetSessionList = new GetPlacedBetSession();
                                        DataTable betPlaceSession = new DataTable();
                                        betPlaceSession = getActiveSession.Tables[1];
                                        for (int i = 0; i < betPlaceSession.Rows.Count; i++)
                                        {
                                            objGetPlacedBetSessionList = new GetPlacedBetSession();
                                            objGetPlacedBetSessionList.SessionID = betPlaceSession.Rows[i]["SessionID"].ToString();
                                            objGetPlacedBetSessionList.PL = betPlaceSession.Rows[i]["PL"].ToString();
                                            GetPlacedBetSession.Add(objGetPlacedBetSessionList);
                                        }
                                    }
                                }
                            }
                        }
                        GetActiveSessionList.GetActiveSessionData = GetActiveSession;
                        GetActiveSessionList.GetPlacedBetSessionData = GetPlacedBetSession;

                        response = Ok(new { Data = GetActiveSessionList, Status = ResponseStatus.Success });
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
        [Route("GetActiveSessionForClient")]
        public async Task<IActionResult> GetActiveSessionForClient([FromBody] GetDataByIdRequestModel model)
        {

            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                GetActiveSessionList GetActiveSessionListObj = new GetActiveSessionList();
                List<GetActiveSession> GetActiveSessionList = new List<GetActiveSession>();
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    // GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    // var data = ClsCrypto.Decrypt(requestModel.data);
                    // model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    DataTable activeSession = new DataTable();
                    var getActiveSession = _playerService.GetActiveSession(model.Id, User.GetUserIdOfLoginUser());
                    if (getActiveSession != null)
                    {
                        if (getActiveSession.Tables.Count > 0)
                        {
                            if (getActiveSession.Tables[0] != null)
                            {
                                if (getActiveSession.Tables[0].Rows.Count > 0)
                                {
                                    activeSession = getActiveSession.Tables[0];
                                    for (int i = 0; i < activeSession.Rows.Count; i++)
                                    {
                                        GetActiveSession obj = new GetActiveSession();
                                        obj.ID = activeSession.Rows[i]["ID"].ToString();
                                        obj.Remark = activeSession.Rows[i]["MarketId"].ToString();
                                        obj.SessionID = activeSession.Rows[i]["SessionID"].ToString();
                                        obj.MatchID = activeSession.Rows[i]["MatchID"].ToString();
                                        obj.SessionType = activeSession.Rows[i]["Min"].ToString();
                                        obj.Min = activeSession.Rows[i]["MinStake"].ToString();
                                        obj.Max = activeSession.Rows[i]["Max"].ToString();
                                        obj.IsActive = activeSession.Rows[i]["IsActive"].ToString();
                                        obj.PL = activeSession.Rows[i]["PL"].ToString();
                                        GetActiveSessionList.Add(obj);
                                    }
                                }
                            }

                            GetActiveSessionListObj.GetActiveSessionData = GetActiveSessionList;

                            if (getActiveSession.Tables[1] != null)
                            {
                                if (getActiveSession.Tables[1].Rows.Count > 0)
                                {
                                    GetActiveSessionListObj.OddsMessage = getActiveSession.Tables[1].Rows[0]["OddsMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(GetActiveSessionListObj.OddsMessage))
                            {
                                GetActiveSessionListObj.OddsMessage = "";
                            }

                            if (getActiveSession.Tables[2] != null)
                            {
                                if (getActiveSession.Tables[2].Rows.Count > 0)
                                {
                                    GetActiveSessionListObj.BookMakerMessage = getActiveSession.Tables[2].Rows[0]["BookMakerMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(GetActiveSessionListObj.BookMakerMessage))
                            {
                                GetActiveSessionListObj.BookMakerMessage = "";
                            }

                            if (getActiveSession.Tables[3] != null)
                            {
                                if (getActiveSession.Tables[3].Rows.Count > 0)
                                {
                                    GetActiveSessionListObj.SessionMessage = getActiveSession.Tables[3].Rows[0]["SessionMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(GetActiveSessionListObj.SessionMessage))
                            {
                                GetActiveSessionListObj.SessionMessage = "";
                            }

                            if (getActiveSession.Tables[4] != null)
                            {
                                if (getActiveSession.Tables[4].Rows.Count > 0)
                                {
                                    GetActiveSessionListObj.TossMessage = getActiveSession.Tables[4].Rows[0]["TossMessage"].ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(GetActiveSessionListObj.TossMessage))
                            {
                                GetActiveSessionListObj.TossMessage = "";
                            }
                        }
                    }

                    response = Ok(new { Data = GetActiveSessionList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("BetNowCricket")]
        public async Task<IActionResult> BetNowCricket([FromBody] BetNowRequestModel model)
        {
            DateTime BetPlaceButtonClickTime = System.DateTime.Now;

            LogRequestToFile(model);
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.Runner) || string.IsNullOrEmpty(model.BetType) || string.IsNullOrEmpty(model.SessionId) ||
                    string.IsNullOrEmpty(model.BidAmount) || string.IsNullOrEmpty(model.SessionRate) || string.IsNullOrEmpty(model.Team) ||
                    string.IsNullOrEmpty(model.OddsRate) || string.IsNullOrEmpty(model.MatchId) || string.IsNullOrEmpty(model.MarketType))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    List<AdminBetSession> sslist = new List<AdminBetSession>();
                    string message = "", type = "8";

                    BussinessObject objbo = new BussinessObject();
                    TossObject objtoss = new TossObject();

                    //BetNowRequestModel model = new BetNowRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);

                    string Team1 = "";
                    string Team2 = "";
                    string Team3 = "The Draw";
                    string Team4 = "Draw";

                    //model = JsonSerializer.Deserialize<BetNowRequestModel>(data);
                    var getDataForBet = _playerService.GetDataForBet(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId);
                    DataTable sessionBets = new DataTable();
                    GetMatchStatus getMatchStatus = new GetMatchStatus();
                    if (getDataForBet != null)
                    {
                        if (getDataForBet.Tables.Count > 0)
                        {
                            if (getDataForBet.Tables[0] != null)
                            {
                                if (getDataForBet.Tables[0].Rows.Count > 0)
                                {
                                    getMatchStatus.SportStatus = getDataForBet.Tables[0].Rows[0]["SportStatus"].ToString();
                                    getMatchStatus.MatchStatus = getDataForBet.Tables[0].Rows[0]["MatchStatus"].ToString();
                                    getMatchStatus.OddsStatus = getDataForBet.Tables[0].Rows[0]["OddsStatus"].ToString();
                                    getMatchStatus.SessionStatus = getDataForBet.Tables[0].Rows[0]["SessionStatus"].ToString();
                                    getMatchStatus.BookMakerStatus = getDataForBet.Tables[0].Rows[0]["BookMakerStatus"].ToString();
                                    getMatchStatus.MDelay = getDataForBet.Tables[0].Rows[0]["MDelay"].ToString();
                                    getMatchStatus.SDelay = getDataForBet.Tables[0].Rows[0]["SDelay"].ToString();
                                    getMatchStatus.BDelay = getDataForBet.Tables[0].Rows[0]["BDelay"].ToString();
                                    getMatchStatus.TDelay = getDataForBet.Tables[0].Rows[0]["TDelay"].ToString();

                                    getMatchStatus.BlockBetting = getDataForBet.Tables[0].Rows[0]["BlockBetting"].ToString();
                                }
                            }
                            if (getDataForBet.Tables[1] != null)
                            {
                                if (getDataForBet.Tables[1].Rows.Count > 0)
                                {
                                    getMatchStatus.MarketId = getDataForBet.Tables[1].Rows[0]["MarketId"].ToString();
                                    getMatchStatus.EventId = getDataForBet.Tables[1].Rows[0]["EventId"].ToString();
                                    getMatchStatus.MatchName = getDataForBet.Tables[1].Rows[0]["MatchName"].ToString();
                                    getMatchStatus.MType = getDataForBet.Tables[1].Rows[0]["MType"].ToString();
                                    getMatchStatus.TossMinStake = getDataForBet.Tables[1].Rows[0]["MinStakeToss"].ToString();
                                    getMatchStatus.TossMaxStake = getDataForBet.Tables[1].Rows[0]["MaxStakeToss"].ToString();
                                    getMatchStatus.TossMaxProfit = getDataForBet.Tables[1].Rows[0]["MaxProfitToss"].ToString();
                                    getMatchStatus.OddsMinStake = getDataForBet.Tables[1].Rows[0]["MinStake"].ToString();
                                    getMatchStatus.OddsMaxStake = getDataForBet.Tables[1].Rows[0]["MaxStake"].ToString();
                                    getMatchStatus.OddsMaxProfit = getDataForBet.Tables[1].Rows[0]["MaxProfitOdds"].ToString();
                                    getMatchStatus.BookMinStake = getDataForBet.Tables[1].Rows[0]["MinStakeBook"].ToString();
                                    getMatchStatus.BookMaxStake = getDataForBet.Tables[1].Rows[0]["MaxStakeBook"].ToString();
                                    getMatchStatus.BookMaxProfit = getDataForBet.Tables[1].Rows[0]["MaxProfitBook"].ToString();
                                    getMatchStatus.SessionMinStake = getDataForBet.Tables[1].Rows[0]["MinStakeSession"].ToString();
                                    getMatchStatus.SessionMaxStake = getDataForBet.Tables[1].Rows[0]["MaxStakeSession"].ToString();
                                    getMatchStatus.SessionMaxProfit = getDataForBet.Tables[1].Rows[0]["MaxProfitSessn"].ToString();
                                    Team1 = getDataForBet.Tables[1].Rows[0]["Team1"].ToString();
                                    Team2 = getDataForBet.Tables[1].Rows[0]["Team2"].ToString();
                                }
                            }

                            if (model.Runner.ToUpper() == "SESSION")
                            {
                                if (getDataForBet.Tables[2] != null)
                                {
                                    if (getDataForBet.Tables[2].Rows.Count > 0)
                                    {
                                        sessionBets = getDataForBet.Tables[2];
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
                                            sslist.Add(obj);
                                        }
                                    }
                                }

                                if (getDataForBet.Tables[3] != null)
                                {
                                    if (getDataForBet.Tables[3].Rows.Count > 0)
                                    {
                                        if (getDataForBet.Tables[3].Rows[0]["MinStake"].ToString() != "0")
                                        {
                                            getMatchStatus.SessionMinStake = getDataForBet.Tables[3].Rows[0]["MinStake"].ToString();
                                        }

                                        getMatchStatus.SessionMaxStake = getDataForBet.Tables[3].Rows[0]["MaxStake"].ToString();
                                    }
                                }
                            }
                        }
                    }

                    if (getMatchStatus.SportStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed for cricket, this is temporary block.", Type = "21", Status = ResponseStatus.Success });
                        return response;

                    }

                    if (getMatchStatus.MatchStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed for this match, this is temporary block.", Type = "22", Status = ResponseStatus.Success });
                        return response;
                    }

                    if (getMatchStatus.BlockBetting == "0")
                    {
                        response = Ok(new { Message = "You are not allowed to place the bet.", Type = "23", Status = ResponseStatus.Success });
                        return response;
                    }



                    if (model.Runner.ToUpper() == "SESSION" && getMatchStatus.SessionStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed for session on this match, this is temporary block.", Type = "23", Status = ResponseStatus.Success });
                        return response;
                    }

                    if (model.Runner.ToUpper() != "TOSS" && model.Runner.ToUpper() != "SESSION" && model.MarketType.ToUpper() == "ODDS" && getMatchStatus.OddsStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed for match odds on this match, this is temporary block.", Type = "24", Status = ResponseStatus.Success });
                        return response;
                    }

                    if (model.Runner.ToUpper() != "TOSS" && model.Runner.ToUpper() != "SESSION" && model.MarketType.ToUpper() == "BOOK" && getMatchStatus.BookMakerStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed for bookmaker on this match, this is temporary block.", Type = "25", Status = ResponseStatus.Success });
                        return response;
                    }

                    bool flag = false;
                    if (model.Runner.ToUpper() == "SESSION")
                    {
                        if (Convert.ToDecimal(getMatchStatus.SessionMinStake) <= Convert.ToDecimal(model.BidAmount)
                            && Convert.ToDecimal(getMatchStatus.SessionMaxStake) >= Convert.ToDecimal(model.BidAmount))
                        {
                            flag = true;
                        }
                        else
                        {
                            response = Ok(new { Message = "Min Stake : " + getMatchStatus.SessionMinStake + " and Max Stake : " + getMatchStatus.SessionMaxStake + " for session on this match, Please enter correct amount.", Type = "26", Status = ResponseStatus.Success });
                            return response;
                        }
                    }
                    else if (model.Runner.ToUpper() == "TOSS")
                    {
                        if (Convert.ToDecimal(getMatchStatus.TossMinStake) <= Convert.ToDecimal(model.BidAmount) && Convert.ToDecimal(getMatchStatus.TossMaxStake) >= Convert.ToDecimal(model.BidAmount))
                        {
                            flag = true;
                        }
                        else
                        {
                            response = Ok(new { Message = "Min Stake : " + getMatchStatus.TossMinStake + " and Max Stake : " + getMatchStatus.TossMaxStake + " for toss on this match, Please enter correct amount.", Type = "27", Status = ResponseStatus.Success });
                            return response;
                        }
                    }
                    else if (model.MarketType.ToUpper() == "ODDS")
                    {
                        if (Convert.ToDecimal(getMatchStatus.OddsMinStake) <= Convert.ToDecimal(model.BidAmount) && Convert.ToDecimal(getMatchStatus.OddsMaxStake) >= Convert.ToDecimal(model.BidAmount))
                        {
                            flag = true;
                        }
                        else
                        {
                            response = Ok(new { Message = "Min Stake : " + getMatchStatus.OddsMinStake + " and Max Stake : " + getMatchStatus.OddsMaxStake + " for odds on this match, Please enter correct amount.", Type = "28", Status = ResponseStatus.Success });
                            return response;
                        }
                    }
                    else if (model.MarketType.ToUpper() == "BOOK")
                    {
                        if (Convert.ToDecimal(getMatchStatus.BookMinStake) <= Convert.ToDecimal(model.BidAmount) && Convert.ToDecimal(getMatchStatus.BookMaxStake) >= Convert.ToDecimal(model.BidAmount))
                        {
                            flag = true;
                        }
                        else
                        {
                            response = Ok(new { Message = "Min Stake : " + getMatchStatus.BookMinStake + " and Max Stake : " + getMatchStatus.BookMaxStake + " for book on this match, Please enter correct amount.", Type = "29", Status = ResponseStatus.Success });
                            return response;
                        }
                    }

                    long UserId = long.Parse(User.GetUserIdOfLoginUser());
                    long mtchID = long.Parse(model.MatchId);

                    int slay = Convert.ToInt32(getMatchStatus.SDelay) * 1000;
                    int mlay = Convert.ToInt32(getMatchStatus.MDelay) * 1000;
                    int tlay = Convert.ToInt32(getMatchStatus.TDelay) * 1000;
                    int blay = Convert.ToInt32(getMatchStatus.BDelay) * 1000;

                    fairModel MatchData = null;


                    if (model.Runner.ToUpper() == "SESSION")
                    {
                        if (getMatchStatus.SportStatus == "0" || getMatchStatus.MatchStatus == "0" || getMatchStatus.SessionStatus == "0")
                        {
                            response = Ok(new { Message = "You are not authorized for betting on this match.", Type = "8", Status = ResponseStatus.Failed });
                            return response;
                        }
                        string status = string.Empty;
                        string ball = string.Empty;

                        await Task.Delay(slay);

                        DateTime GetMarketDataCallTime = System.DateTime.Now;

                        MatchData = CommonServices.GetMyMarket("4", getMatchStatus.MarketId, getMatchStatus.EventId).Result;

                        if (MatchData != null && MatchData.session != null)
                        {
                            Sessions SessionObj = new Sessions();

                            var sessionData = MatchData.session.FirstOrDefault(x => x.SelectionId == model.SessionId);

                            if (model != null && sessionData != null)
                            {
                                SessionObj.SelectionId = sessionData.SelectionId;
                                SessionObj.RunnerName = sessionData.RunnerName;
                                if (sessionData.LayPrice1 != null)
                                {
                                    SessionObj.LayPrice1 = sessionData.LayPrice1;
                                    SessionObj.LaySize1 = sessionData.LaySize1;
                                }
                                if (sessionData.BackPrice1 != null)
                                {
                                    SessionObj.BackPrice1 = sessionData.BackPrice1;
                                    SessionObj.BackSize1 = sessionData.BackSize1;
                                }
                                status = sessionData.GameStatus;
                                string tname = SessionObj.RunnerName;
                                if (status == "" || status == "ACTIVE")
                                {
                                    string sid = SessionObj.SelectionId + getMatchStatus.MarketId;
                                    string bettype = string.Empty;
                                    int BetRate = 0, Line = 0;
                                    if (model.BetType == "NOT")
                                    {
                                        BetRate = int.Parse(SessionObj.LayPrice1);
                                        Line = int.Parse(SessionObj.LaySize1);
                                        bettype = "NOT";
                                    }
                                    else if (model.BetType == "YES")
                                    {
                                        BetRate = int.Parse(SessionObj.BackPrice1.ToString());
                                        Line = int.Parse(SessionObj.BackSize1);
                                        bettype = "YES";
                                    }
                                    if (BetRate > 0 && BetRate == int.Parse(model.SessionRate))
                                    {

                                        //sslist = db.AdminBetSessions.Where(x => x.SessionId == sesid + marketid && x.UserId == UserId && x.MatchId == mtchID.ToString()).ToList();

                                        decimal ActAmount = Convert.ToDecimal(model.BidAmount);
                                        if (bettype.ToUpper() == "NOT")
                                        {
                                            ActAmount = Convert.ToDecimal(model.BidAmount) / 100 * Line;
                                        }
                                        AdminBetSession ss = new AdminBetSession()
                                        {
                                            Line = Line,
                                            Rate = BetRate,
                                            ActAmount = ActAmount,
                                            Amount = Convert.ToDecimal(model.BidAmount),
                                            UserId = UserId,
                                            MatchId = mtchID.ToString(),
                                            SessionId = sid,
                                            BetType = bettype
                                        };
                                        sslist.Add(ss);

                                        var sessionMaxProfitData = GetSessMaxProfit(sslist);
                                        var profit = sessionMaxProfitData.Select(x => x.Stake).Max();
                                        var maxLibility = sessionMaxProfitData.Select(x => x.Stake).Min();

                                        double pro = double.Parse(profit.ToString());

                                        int SessionBetCount = sslist.Count - 1;


                                        if (pro <= Convert.ToDouble(getMatchStatus.SessionMaxProfit))
                                        {
                                            objbo.action = 1;
                                            objbo.SessionId = sid;
                                            objbo.UserId = UserId;
                                            objbo.Rate = BetRate;
                                            objbo.Line = Line;
                                            objbo.Amount = Convert.ToDecimal(model.BidAmount);
                                            objbo.SessionName = tname;
                                            objbo.MatchId = mtchID.ToString();
                                            objbo.BetType = bettype;
                                            objbo.MaxLiability = maxLibility;
                                            objbo.SessionBetCount = SessionBetCount;
                                            objbo.BetPlaceTime = BetPlaceButtonClickTime;
                                            objbo.OddsRecheckTime = GetMarketDataCallTime;
                                            string i = _playerService.SetFancy(objbo);
                                            type = i;
                                        }
                                        else
                                        {
                                            type = "9";
                                            message = "Maximum session profit limit reached";
                                        }
                                    }
                                    else
                                    {
                                        message = "Session Suspended";
                                    }
                                }
                                else
                                {
                                    message = "ballrunning";
                                }
                            }
                            else
                            {
                                message = "Session Closed";
                            }
                        }
                        else
                        {
                            message = "Session Closed";
                        }
                    }
                    else if (model.MarketType.ToUpper() == "TOSS")
                    {
                        await Task.Delay(tlay);
                        decimal amount = Convert.ToDecimal(model.BidAmount);
                        string runner = string.Empty;

                        //if (model.BetType == "BACK")
                        //{
                        //    runner = "R1";
                        //}
                        //else if (model.BetType == "LAY")
                        //{
                        //    runner = "R2";
                        //}

                        if (amount > 0)
                        {
                            objtoss.UserId = UserId;
                            objtoss.Team = model.Team;
                            objtoss.Rate = 1 + Convert.ToDecimal(model.OddsRate);
                            objtoss.Amount = amount;
                            objtoss.Match = getMatchStatus.MatchName;
                            objtoss.MatchId = mtchID.ToString();
                            objtoss.BetType = "TOSS";
                            objtoss.Runner = model.Runner;
                            objtoss.BetPlaceTime = BetPlaceButtonClickTime;
                            objtoss.OddsRecheckTime = BetPlaceButtonClickTime;
                            if (model.Runner.ToUpper() == "R1")
                            {
                                string i = _playerService.SetTossRunner1(objtoss);
                                type = i;
                            }
                            else
                            {
                                string i = _playerService.SetTossRunner2(objtoss);
                                type = i;
                            }
                            //string i = _playerService.SetToss(objtoss);
                            //type = i;
                        }
                        else
                        {
                            message = "Balance is Low";
                        }
                    }
                    else if (model.MarketType.ToUpper() == "ODDS" || model.MarketType.ToUpper() == "BOOK")
                    {
                        if (model.Runner.ToUpper() == "R1" || model.Runner.ToUpper() == "R2" || model.Runner.ToUpper() == "R3")
                        {
                            if (getMatchStatus.SportStatus == "0" || getMatchStatus.MatchStatus == "0" || getMatchStatus.OddsStatus == "0")
                            {
                                response = Ok(new { Message = "You are not authorized for betting on this match.", Type = "8", Status = ResponseStatus.Failed });
                                return response;
                            }

                            DateTime GetMarketDataCallTime = System.DateTime.Now;

                            if (model.MarketType.ToUpper() == "ODDS")
                            {
                                await Task.Delay(mlay);

                                GetMarketDataCallTime = System.DateTime.Now;
                                MatchData = CommonServices.GetMyMarket("4", getMatchStatus.MarketId, getMatchStatus.EventId).Result;
                            }
                            else if (model.MarketType.ToUpper() == "BOOK")
                            {
                                await Task.Delay(blay);

                                GetMarketDataCallTime = System.DateTime.Now;
                                MatchData = CommonServices.GetBookMakerMarket("4", getMatchStatus.MarketId, getMatchStatus.EventId).Result;
                            }



                            if (MatchData != null)
                            {
                                if (model.Runner.ToUpper() == "R1")
                                {
                                    model.Team = Team1;
                                    float Layobj = 0, Backobj = 0, Rate = 0;
                                    decimal lay = 0, back = 0, Clay = 0, Cback = 0;
                                    decimal price1, price2;

                                    var config = MatchData.market[0].events[0];


                                    if (model.BetType == "BACK")
                                    {
                                        if (config != null)
                                        {
                                            //Cback = Convert.ToDecimal(config.BackPrice1.ToString());
                                            Cback = ((Convert.ToDecimal(config.BackPrice1.ToString()) * 100) - 100) / 100;
                                            if (Cback == Convert.ToDecimal(model.OddsRate))
                                            {
                                                back = Cback;
                                                lay = 0;
                                            }
                                            else
                                            {
                                                back = 0;
                                                lay = 0;
                                            }
                                        }
                                        else { back = 0; lay = 0; }
                                    }
                                    else if (model.BetType == "LAY")
                                    {
                                        if (config != null)
                                        {
                                            //Clay = Convert.ToDecimal(config.LayPrice1.ToString());
                                            Clay = ((Convert.ToDecimal(config.LayPrice1.ToString()) * 100) - 100) / 100;

                                            if (Clay == Convert.ToDecimal(model.OddsRate))
                                            {
                                                lay = Clay;
                                                back = 0;
                                            }
                                            else
                                            {
                                                lay = 0;
                                                back = 0;
                                            }
                                        }
                                        else
                                        {
                                            lay = 0;
                                            back = 0;
                                        }
                                    }

                                    if (model.MarketType.ToUpper() == "BOOK")
                                    {
                                        price1 = back;

                                        if (price1 == 0)
                                        {
                                            Backobj = 0;
                                        }
                                        else
                                        {
                                            Backobj = (float)(price1 - 0);
                                        }

                                        price2 = lay;

                                        if (price2 == 0)
                                        {
                                            Layobj = 0;
                                        }
                                        else
                                        {
                                            Layobj = (float)(price2 - 0);
                                        }

                                    }
                                    else if (model.MarketType.ToUpper() == "ODDS")
                                    {
                                        price1 = (back * 100);

                                        if (price1 == 0)
                                        {
                                            Backobj = 0;
                                        }
                                        else
                                        {
                                            Backobj = (float)(price1 - 100);
                                        }

                                        price2 = (lay * 100);

                                        if (price2 == 0)
                                        {
                                            Layobj = 0;
                                        }
                                        else
                                        {
                                            Layobj = (float)(price2 - 100);
                                        }
                                    }

                                    if (model.BetType == "LAY")
                                    {
                                        Rate = Layobj;
                                    }
                                    else if (model.BetType == "BACK")
                                    {
                                        Rate = Backobj;
                                    }

                                    if (Rate > 0 && Rate <= 1000 && ((getMatchStatus.MType == "2" && Backobj <= 100 && Layobj <= 100) || getMatchStatus.MType == "3"))
                                    {

                                        objbo.action = 101;
                                        objbo.UserId = UserId;
                                        objbo.Team = model.Team;
                                        objbo.LAGAI = Backobj;
                                        objbo.KHAI = Layobj;
                                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                                        objbo.Match = getMatchStatus.MatchName;
                                        objbo.MatchId = mtchID.ToString();
                                        objbo.BetType = model.BetType;
                                        objbo.Runner = model.Runner;
                                        objbo.MarketType = model.MarketType;
                                        objbo.BetPlaceTime = BetPlaceButtonClickTime;
                                        objbo.OddsRecheckTime = GetMarketDataCallTime;
                                        if (getMatchStatus.MType == "2")
                                        {
                                            string i = _playerService.OddsRunner1(objbo);
                                            type = i;
                                        }
                                        else
                                        {
                                            string i = _playerService.SetRunner1(objbo);
                                            type = i;
                                        }
                                    }
                                    else
                                    {
                                        message = "Bet not matched";
                                    }
                                }
                                else if (model.Runner.ToUpper() == "R2")
                                {

                                    model.Team = Team2;
                                    float Layobj1 = 0, Backobj1 = 0, Rate = 0;
                                    decimal lay1 = 0, back1 = 0, Clay1, Cback1;
                                    decimal price3, price4;
                                    var config = MatchData.market[0].events[1];

                                    if (model.BetType == "BACK")
                                    {
                                        if (config != null)
                                        {
                                            //Cback1 = Convert.ToDecimal(config.BackPrice1.ToString());
                                            Cback1 = ((Convert.ToDecimal(config.BackPrice1.ToString()) * 100) - 100) / 100;
                                            if (Cback1 == Convert.ToDecimal(model.OddsRate))
                                            {
                                                back1 = Cback1;
                                                lay1 = 0;
                                            }
                                            else
                                            {
                                                back1 = 0;
                                                lay1 = 0;
                                            }
                                        }
                                        else
                                        {
                                            back1 = 0;
                                            lay1 = 0;
                                        }
                                    }
                                    else if (model.BetType == "LAY")
                                    {
                                        if (config != null)
                                        {
                                            //Clay1 = Convert.ToDecimal(config.LayPrice1.ToString());
                                            Clay1 = ((Convert.ToDecimal(config.LayPrice1.ToString()) * 100) - 100) / 100;
                                            if (Clay1 == Convert.ToDecimal(model.OddsRate))
                                            {
                                                lay1 = Clay1;
                                                back1 = 0;
                                            }
                                            else
                                            {
                                                lay1 = 0;
                                                back1 = 0;
                                            }
                                        }
                                        else
                                        {
                                            lay1 = 0;
                                            back1 = 0;
                                        }
                                    }

                                    if (model.MarketType.ToUpper() == "BOOK")
                                    {
                                        price3 = back1;
                                        if (price3 == 0)
                                        {
                                            Backobj1 = 0;
                                        }
                                        else
                                        {
                                            Backobj1 = (float)(price3 - 0);
                                        }

                                        price4 = lay1;
                                        if (price4 == 0)
                                        {
                                            Layobj1 = 0;
                                        }
                                        else
                                        {
                                            Layobj1 = (float)(price4 - 0);
                                        }
                                    }
                                    else if (model.MarketType.ToUpper() == "ODDS")
                                    {
                                        price3 = (back1 * 100);
                                        if (price3 == 0)
                                        {
                                            Backobj1 = 0;
                                        }
                                        else
                                        {
                                            Backobj1 = (float)(price3 - 100);
                                        }

                                        price4 = (lay1 * 100);
                                        if (price4 == 0)
                                        {
                                            Layobj1 = 0;
                                        }
                                        else
                                        {
                                            Layobj1 = (float)(price4 - 100);
                                        }
                                    }

                                    if (model.BetType == "LAY")
                                    {
                                        Rate = Layobj1;
                                    }
                                    else if (model.BetType == "BACK")
                                    {
                                        Rate = Backobj1;
                                    }

                                    if (Rate > 0 && Rate <= 1000 && ((getMatchStatus.MType == "2" && Backobj1 <= 100 && Layobj1 <= 100) || getMatchStatus.MType == "3"))
                                    {
                                        objbo.action = 101;
                                        objbo.UserId = UserId;
                                        objbo.Team = model.Team;
                                        objbo.LAGAI = Backobj1;
                                        objbo.KHAI = Layobj1;
                                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                                        objbo.Match = getMatchStatus.MatchName;
                                        objbo.MatchId = mtchID.ToString();
                                        objbo.BetType = model.BetType;
                                        objbo.Runner = model.Runner;
                                        objbo.MarketType = model.MarketType;
                                        objbo.BetPlaceTime = BetPlaceButtonClickTime;
                                        objbo.OddsRecheckTime = GetMarketDataCallTime;
                                        if (getMatchStatus.MType == "2")
                                        {
                                            string i = _playerService.OddsRunner2(objbo);
                                            type = i;
                                        }
                                        else
                                        {
                                            string i = _playerService.SetRunner2(objbo);
                                            type = i;
                                        }
                                    }
                                    else
                                    {
                                        message = "Bet not matched";
                                    }
                                }
                                else if (model.Runner.ToUpper() == "R3")
                                {
                                    model.Team = Team3;
                                    float Layobj1 = 0, Backobj1 = 0, Rate = 0;
                                    decimal lay1 = 0, back1 = 0, Clay1, Cback1;
                                    decimal price3, price4;
                                    var config = MatchData.market[0].events[2];



                                    if (model.BetType == "BACK")
                                    {
                                        if (config != null)
                                        {
                                            //Cback1 = Convert.ToDecimal(config.BackPrice1.ToString());
                                            Cback1 = ((Convert.ToDecimal(config.BackPrice1.ToString()) * 100) - 100) / 100;
                                            if (Cback1 == Convert.ToDecimal(model.OddsRate))
                                            {
                                                back1 = Cback1;
                                                lay1 = 0;
                                            }
                                            else
                                            {
                                                back1 = 0;
                                                lay1 = 0;
                                            }
                                        }
                                        else
                                        {
                                            back1 = 0;
                                            lay1 = 0;
                                        }
                                    }
                                    else if (model.BetType == "LAY")
                                    {
                                        if (config != null)
                                        {
                                            //Clay1 = Convert.ToDecimal(config.LayPrice1.ToString());
                                            Clay1 = ((Convert.ToDecimal(config.LayPrice1.ToString()) * 100) - 100) / 100;
                                            if (Clay1 == Convert.ToDecimal(model.OddsRate))
                                            {
                                                lay1 = Clay1;
                                                back1 = 0;
                                            }
                                            else
                                            {
                                                lay1 = 0;
                                                back1 = 0;
                                            }
                                        }
                                        else
                                        {
                                            lay1 = 0;
                                            back1 = 0;
                                        }
                                    }

                                    if (model.MarketType.ToUpper() == "BOOK")
                                    {
                                        price3 = back1;
                                        if (price3 == 0)
                                        {
                                            Backobj1 = 0;
                                        }
                                        else
                                        {
                                            Backobj1 = (float)(price3 - 0);
                                        }

                                        price4 = lay1;
                                        if (price4 == 0)
                                        {
                                            Layobj1 = 0;
                                        }
                                        else
                                        {
                                            Layobj1 = (float)(price4 - 0);
                                        }
                                    }
                                    else if (model.MarketType.ToUpper() == "ODDS")
                                    {
                                        price3 = (back1 * 100);
                                        if (price3 == 0)
                                        {
                                            Backobj1 = 0;
                                        }
                                        else
                                        {
                                            Backobj1 = (float)(price3 - 100);
                                        }

                                        price4 = (lay1 * 100);
                                        if (price4 == 0)
                                        {
                                            Layobj1 = 0;
                                        }
                                        else
                                        {
                                            Layobj1 = (float)(price4 - 100);
                                        }
                                    }

                                    if (model.BetType == "LAY")
                                    {
                                        Rate = Layobj1;
                                    }
                                    else if (model.BetType == "BACK")
                                    {
                                        Rate = Backobj1;
                                    }

                                    if (Rate > 0 && Rate <= 1000)
                                    {
                                        objbo.action = 101;
                                        objbo.UserId = UserId;
                                        objbo.Team = model.Team;
                                        objbo.LAGAI = Backobj1;
                                        objbo.KHAI = Layobj1;
                                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                                        objbo.Match = getMatchStatus.MatchName;
                                        objbo.MatchId = mtchID.ToString();
                                        objbo.BetType = model.BetType;
                                        objbo.Runner = model.Runner;
                                        objbo.MarketType = model.MarketType;
                                        objbo.BetPlaceTime = BetPlaceButtonClickTime;
                                        objbo.OddsRecheckTime = GetMarketDataCallTime;
                                        if (getMatchStatus.MType == "3")
                                        {
                                            string i = _playerService.SetRunner3(objbo);
                                            type = i;
                                        }
                                    }
                                    else
                                    {
                                        message = "Bet not matched";
                                    }
                                }
                            }
                            else
                            {
                                message = "Bet not matched";
                            }
                        }
                    }

                    if (type == "1") { message = "Bet Place Successfully"; }
                    else if (type == "2") { message = "balance is low/more than limit"; }
                    else if (type == "0") { message = "Something Went Wrong"; }
                    else if (type == "3") { message = "Match/Session Closed"; }
                    else if (type == "4") { message = "Bet Not Matched Try Again"; }
                    else if (type == "5") { message = "Max Win Exceed"; }



                    response = Ok(new
                    {
                        Message = message,
                        Type = type,
                        Status = ResponseStatus.Success
                    });
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Failed });
                }

                _logger.LogError("*********************************************************************************************");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError("*********************************************************************************************");
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Type = "0", Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GeUserSesPriBook")]
        public async Task<IActionResult> GetUserSesPriBook([FromBody] GetSesPreBookRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.MatchId) || string.IsNullOrEmpty(model.SessionId))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                List<PriSession> sseslist = new List<PriSession>();
                List<AdminBetSession> session = new List<AdminBetSession>();
                List<AdminBetSessionIdName> sss = new List<AdminBetSessionIdName>();
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    //GetSesPreBookRequestModel model = new GetSesPreBookRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetSesPreBookRequestModel>(data);

                    long UserId = long.Parse(User.GetUserIdOfLoginUser());

                    var getSesPreBookData = _playerService.GetSesPreBookData(Convert.ToInt32(User.GetUserIdOfLoginUser()), Convert.ToInt32(model.MatchId), model.SessionId);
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
                                    var profit = GetprofitUser(session, item.SessionId, UserId, r);
                                    os.Stake = profit;
                                    slst.Add(os);
                                }
                                obj.list = slst;
                                sseslist.Add(obj);
                            }


                        }
                    }

                    response = Ok(new { Data = sseslist, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiOddsOneDay")]
        public async Task<IActionResult> GetTeenPattiOddsOneDay()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.Oneday.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsOneDay().Result;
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
        [Route("GetTeenPattiOddsT20")]
        public async Task<IActionResult> GetTeenPattiOddsT20()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.T20.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsT20().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.sid == "1")
                                    {
                                        config.rate = "0.97";
                                    }
                                    else if (config.sid == "3")
                                    {
                                        config.rate = "0.97";
                                    }
                                    else
                                    {
                                        config.rate = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsTest")]
        public async Task<IActionResult> GetTeenPattiOddsTest()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.Test.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsTest().Result;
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
        [Route("GetTeenPattiOddsTestCustom")]
        public async Task<IActionResult> GetTeenPattiOddsTestCustom()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel.MyModels.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsTestCustom().Result;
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
        [Route("GetTeenPattiOddsLucky7")]
        public async Task<IActionResult> GetTeenPattiOddsLucky7()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.Lucky7.Luck7Model MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsLucky7().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.nat.ToUpper() == "LOW CARD" || config.nat.ToUpper() == "HIGH CARD" ||
                                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                                    {
                                        config.rate = "0.95";
                                    }
                                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                                         config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                                         config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                                         config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                                         config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                                    {
                                        config.rate = "11";
                                    }
                                    else
                                    {
                                        config.rate = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsLucky7B")]
        public async Task<IActionResult> GetTeenPattiOddsLucky7B()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.Lucky7B.Luck7BModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsLucky7B().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.nat.ToUpper() == "LOW CARD" || config.nat.ToUpper() == "HIGH CARD" ||
                                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                                    {
                                        config.rate = "0.95";
                                    }
                                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                                         config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                                         config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                                         config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                                         config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                                    {
                                        config.rate = "11";
                                    }
                                    else
                                    {
                                        config.rate = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsLucky7Custom")]
        public async Task<IActionResult> GetTeenPattiOddsLucky7Custom()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel.MyModels.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsLucky7Custom().Result;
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
        [Route("GetTeenPattiOddsAB2")]
        public async Task<IActionResult> GetTeenPattiOddsAB2()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.AB2.Model MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsAB2().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.nat.ToUpper() == "SA" || config.nat.ToUpper() == "SB" ||
                                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "4")
                                    {
                                        config.b1 = "0.97";
                                    }
                                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                                          config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                                          config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                                          config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                                          config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                                    {
                                        config.b1 = "11";
                                    }
                                    else
                                    {
                                        config.b1 = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsAB2Custom")]
        public async Task<IActionResult> GetTeenPattiOddsAB2Custom()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel.MyModels.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsAB2Custom().Result;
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
        [Route("GetTeenPattiOddsDT2020")]
        public async Task<IActionResult> GetTeenPattiOddsDT2020()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.DragonTiger2020.Example MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsDT2020().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.nat.ToUpper() == "DRAGON" || config.nat.ToUpper() == "TIGER" ||
                                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                                    {
                                        config.rate = "0.95";
                                    }
                                    else if (config.nat.ToUpper() == "TIE" || config.sid.ToUpper() == "3")
                                    {
                                        config.rate = "45";
                                    }
                                    else if (config.sid.ToUpper() == "9" || config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                                        config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                                        config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                                        config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19" || config.sid.ToUpper() == "20" ||
                                        config.sid.ToUpper() == "21" || config.sid.ToUpper() == "26" || config.sid.ToUpper() == "27" ||
                                        config.sid.ToUpper() == "28" || config.sid.ToUpper() == "29" || config.sid.ToUpper() == "30" ||
                                        config.sid.ToUpper() == "31" || config.sid.ToUpper() == "32" || config.sid.ToUpper() == "33" ||
                                        config.sid.ToUpper() == "34" || config.sid.ToUpper() == "35" || config.sid.ToUpper() == "36" ||
                                        config.sid.ToUpper() == "37" || config.sid.ToUpper() == "38")
                                    {
                                        config.rate = "11";
                                    }
                                    else
                                    {
                                        config.rate = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsAmarAkbarAnthony")]
        public async Task<IActionResult> GetTeenPattiOddsAmarAkbarAnthony()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsAmarAkbarAnthony().Result;
                    if (MatchData != null)
                    {
                        if (MatchData.data != null)
                        {
                            if (MatchData.data.t2 != null)
                            {
                                foreach (var config in MatchData.data.t2)
                                {
                                    if (config.nat.ToUpper() == "AMAR" || config.sid.ToUpper() == "1")
                                    {
                                        config.b1 = "1.12";
                                        config.l1 = "0";
                                    }
                                    else if (config.nat.ToUpper() == "AKBAR" || config.sid.ToUpper() == "2")
                                    {
                                        config.b1 = "2.15";
                                        config.l1 = "0";
                                    }
                                    else if (config.nat.ToUpper() == "ANTHONY" || config.sid.ToUpper() == "3")
                                    {
                                        config.b1 = "3.15";
                                        config.l1 = "0";
                                    }
                                    else if (config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" || config.sid.ToUpper() == "10" ||
                                        config.sid.ToUpper() == "11" ||
                                        config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                                        config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                                        config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19" || config.sid.ToUpper() == "20")
                                    {
                                        config.b1 = "11";
                                        config.l1 = "0";
                                    }
                                    else
                                    {
                                        config.b1 = "0";
                                        config.l1 = "0";
                                    }
                                }
                            }
                        }
                    }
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
        [Route("GetTeenPattiOddsBollyWoodCasino")]
        public async Task<IActionResult> GetTeenPattiOddsBollyWoodCasino()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsBollyWoodCasino().Result;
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
        [Route("GetTeenPattiOddsCard32A")]
        public async Task<IActionResult> GetTeenPattiOddsCard32A()
        {
            IActionResult response = Unauthorized();
            try
            {
                DaimondModel3.Custome.Card32A.Card32AModel MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiOddsCard32A().Result;
                    if (MatchData != null && MatchData.data != null && MatchData.data.t2 != null)
                    {
                        var player8Data = MatchData.data.t2.Where(x => x.sid == "1").FirstOrDefault();
                        var player9Data = MatchData.data.t2.Where(x => x.sid == "2").FirstOrDefault();
                        var player10Data = MatchData.data.t2.Where(x => x.sid == "3").FirstOrDefault();
                        var player11Data = MatchData.data.t2.Where(x => x.sid == "4").FirstOrDefault();
                        if (player8Data != null)
                        {
                            player8Data.nation = "Player 8";
                        }
                        if (player9Data != null)
                        {
                            player9Data.nation = "Player 9";
                        }
                        if (player10Data != null)
                        {
                            player10Data.nation = "Player 10";
                        }
                        if (player11Data != null)
                        {
                            player11Data.nation = "Player 11";
                        }
                    }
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
        [Route("GetTeenPattiResultOneDay")]
        public async Task<IActionResult> GetTeenPattiResultOneDay()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultOneDay().Result;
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
        [Route("GetTeenPattiResultT20")]
        public async Task<IActionResult> GetTeenPattiResultT20()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultT20().Result;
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
        [Route("GetTeenPattiResultTest")]
        public async Task<IActionResult> GetTeenPattiResultTest()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultTest().Result;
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
        [Route("GetTeenPattiResultLucky7")]
        public async Task<IActionResult> GetTeenPattiResultLucky7()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultLucky7().Result;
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
        [Route("GetTeenPattiResultLucky7B")]
        public async Task<IActionResult> GetTeenPattiResultLucky7B()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultLucky7B().Result;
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
        [Route("GetTeenPattiResultAB2")]
        public async Task<IActionResult> GetTeenPattiResultAB2()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultAB2().Result;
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
        [Route("GetTeenPattiResultDT2020")]
        public async Task<IActionResult> GetTeenPattiResultDT2020()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultDT2020().Result;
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
        [Route("GetTeenPattiResultAmarAkbarAnthony")]
        public async Task<IActionResult> GetTeenPattiResultAmarAkbarAnthony()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultAmarAkbarAnthony().Result;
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
        [Route("GetTeenPattiResultBollyWoodCasino")]
        public async Task<IActionResult> GetTeenPattiResultBollyWoodCasino()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultBollyWoodCasino().Result;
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
        [Route("GetTeenPattiResultCard32A")]
        public async Task<IActionResult> GetTeenPattiResultCard32A()
        {
            IActionResult response = Unauthorized();
            try
            {
                CasinoResult MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultCard32A().Result;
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

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsOneDay")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsOneDay([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                OneDayDiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsOneDay(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsT20")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsT20([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                T20DiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsT20(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsTest")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsTest([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                TestDiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsTest(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsLucky7")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsLucky7([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                Lucky7DiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsLucky7(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsLucky7B")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsLucky7B([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                Lucky7DiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsLucky7B(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsAB2")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsAB2([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                AB2DiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsAB2(RoundId).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsDT2020")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsDT2020([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                DT2020DiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsDT2020(RoundId).Result;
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

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsAmarAkbarAnthony")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsAmarAkbarAnthony([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                AAADiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsAmarAkbarAnthony(RoundId).Result;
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

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsBollyWoodCasino")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsBollyWoodCasino([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                BollyWoodCasinoDiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsBollyWoodCasino(RoundId).Result;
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

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiCardsDetailsCard32A")]
        public async Task<IActionResult> GetTeenPattiCardsDetailsCard32A([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                Card32ADiamondResults MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    MatchData = CommonServices.GetTeenPattiCardsDetailsCard32A(RoundId).Result;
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


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiResultsList")]
        public async Task<IActionResult> GetTeenPattiResultsList([FromBody] GetTeenPattiResultListRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                ResultList MatchData = null;
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                  User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    MatchData = CommonServices.GetTeenPattiResultsList(model.Date, model.Competition).Result;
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTeenPattiOddsBets")]
        public async Task<IActionResult> GetTeenPattiOddsBets([FromBody] GetDataByIdRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                GetTeenPattiBetsRecord MatchData = new GetTeenPattiBetsRecord();
                List<GetTeenPattiOddsBets> BetList = new List<GetTeenPattiOddsBets>();
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                 User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    string RoundId = model.Id.ToString();
                    var BetData = _playerService.GetTeenPattiOddsBets(User.GetUserIdOfLoginUser(), RoundId);
                    if (BetData != null)
                    {
                        if (BetData.Tables.Count > 0)
                        {
                            if (BetData.Tables[0] != null)
                            {
                                if (BetData.Tables[0].Rows.Count > 0)
                                {
                                    MatchData.Runner1 = BetData.Tables[0].Rows[0]["Runner1"].ToString();
                                    MatchData.Runner2 = BetData.Tables[0].Rows[0]["Runner2"].ToString();
                                    MatchData.Runner3 = BetData.Tables[0].Rows[0]["Runner3"].ToString();
                                }
                            }

                            if (BetData.Tables[1] != null)
                            {
                                if (BetData.Tables[1].Rows.Count > 0)
                                {
                                    DataTable casinoBets = new DataTable();
                                    casinoBets = BetData.Tables[1];
                                    for (int i = 0; i < casinoBets.Rows.Count; i++)
                                    {
                                        GetTeenPattiOddsBets obj = new GetTeenPattiOddsBets();
                                        obj.SR = casinoBets.Rows[i]["SR"].ToString();
                                        obj.Team = casinoBets.Rows[i]["Team"].ToString();
                                        obj.Amount = casinoBets.Rows[i]["Amount"].ToString();
                                        obj.BetType = casinoBets.Rows[i]["BetType"].ToString();
                                        obj.BetTypeNew = casinoBets.Rows[i]["BetTypeNew"].ToString();
                                        obj.Rate = casinoBets.Rows[i]["Rate"].ToString();
                                        obj.NewRate = casinoBets.Rows[i]["NewRate"].ToString();
                                        obj.Dates = casinoBets.Rows[i]["Dates"].ToString();
                                        obj.Times = casinoBets.Rows[i]["Times"].ToString();
                                        BetList.Add(obj);
                                    }
                                }
                            }
                            MatchData.BetInfo = BetList;
                        }
                    }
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
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("BetNowTeenPatti")]
        public async Task<IActionResult> BetNowTeenPatti([FromBody] BetNowCasinoRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    string message = "", type = "8";
                    var playerData = _playerService.CheckCasinoStatus(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.Competition);
                    PlayerCasinoStatus playerCasinoStatus = new PlayerCasinoStatus();
                    if (playerData != null)
                    {
                        if (playerData.Tables.Count > 0)
                        {
                            if (playerData.Tables[0] != null)
                            {
                                if (playerData.Tables[0].Rows.Count > 0)
                                {
                                    playerCasinoStatus.SportStatus = playerData.Tables[0].Rows[0]["SportStatus"].ToString();
                                    playerCasinoStatus.BlockBetting = playerData.Tables[0].Rows[0]["BlockBetting"].ToString();
                                }
                            }
                            if (playerData.Tables[1] != null)
                            {
                                if (playerData.Tables[1].Rows.Count > 0)
                                {
                                    playerCasinoStatus.CDelay = playerData.Tables[1].Rows[0]["CDelay"].ToString();
                                    playerCasinoStatus.CasinoMinStake = playerData.Tables[1].Rows[0]["MinStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxStake = playerData.Tables[1].Rows[0]["MaxStakeCasino"].ToString();
                                    playerCasinoStatus.CasinoMaxProfit = playerData.Tables[1].Rows[0]["MaxProfitCasino"].ToString();
                                }
                            }
                        }
                    }

                    if (playerCasinoStatus.SportStatus == "0")
                    {
                        response = Ok(new { Message = "Bets not allowed on this casino, this is temporary block.", Type = "23", Status = ResponseStatus.Success });
                        return response;
                    }

                    if (playerCasinoStatus.BlockBetting == "0")
                    {
                        response = Ok(new { Message = "You are not allowed to place the bet.", Type = "24", Status = ResponseStatus.Success });
                        return response;
                    }

                    bool flag = false;

                    if (Convert.ToDecimal(playerCasinoStatus.CasinoMinStake) <= Convert.ToDecimal(model.BidAmount) && Convert.ToDecimal(playerCasinoStatus.CasinoMaxStake) >= Convert.ToDecimal(model.BidAmount))
                    {
                        flag = true;
                    }
                    else
                    {
                        response = Ok(new { Message = "Min Stake : " + playerCasinoStatus.CasinoMinStake + " and Max Stake : " + playerCasinoStatus.CasinoMaxStake + " on this casino, Please enter correct amount.", Type = "27", Status = ResponseStatus.Success });
                        return response;
                    }

                    long UserId = long.Parse(User.GetUserIdOfLoginUser());

                    int clay = Convert.ToInt32(playerCasinoStatus.CDelay) * 1000;
                    await Task.Delay(clay);

                    CasinoOdds MatchData = null;

                    if (model.Runner.ToUpper() == "R1" || model.Runner.ToUpper() == "R2" || model.Runner.ToUpper() == "R3" || model.Runner.ToUpper() == "SESSION")
                    {
                        if (model.Competition.ToUpper() == "ONEDAY")
                        {
                            type = BetNowOneDay(model);
                        }
                        else if (model.Competition.ToUpper() == "T20")
                        {
                            type = BetNowT20(model);
                        }
                        else if (model.Competition.ToUpper() == "TEST")
                        {
                            type = BetNowTest(model);
                        }
                        else if (model.Competition.ToUpper() == "LUCKY7")
                        {
                            type = BetNowLucky7(model);
                        }
                        else if (model.Competition.ToUpper() == "LUCKY7B")
                        {
                            type = BetNowLucky7B(model);
                        }
                        else if (model.Competition.ToUpper() == "AB2")
                        {
                            type = BetNowAB2(model);
                        }
                        else if (model.Competition.ToUpper() == "DT2020")
                        {
                            type = BetNowDT2020(model);
                        }
                        else if (model.Competition.ToUpper() == "AMARAKBARANTHONY")
                        {
                            type = BetNowAmarAkbarAnthony(model);
                        }
                        else if (model.Competition.ToUpper() == "BOLLYWOODCASINO")
                        {
                            type = BetNowBollyWoodCasino(model);
                        }
                        else if (model.Competition.ToUpper() == "CARD32A")
                        {
                            type = BetNowCard32A(model);
                        }
                    }

                    if (type == "1") { message = "Bet Place Successfully"; }
                    else if (type == "2") { message = "balance is low/more than limit"; }
                    else if (type == "0") { message = "Something Went Wrong"; }
                    else if (type == "3") { message = "Match/Session Closed"; }
                    else if (type == "4") { message = "Bet Not Matched Try Again"; }
                    else if (type == "5") { message = "Max Win Exceed"; }
                    else if (type == "11") { message = "RoundId Changed So Please Try Again."; }
                    else if (type == "12") { message = "Bet not matched"; }
                    else if (type == "13") { message = "Limit not ex ceeded more then 25"; }
                    if (type == "1")
                    {
                        response = Ok(new { Message = message, Type = type, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = message, Type = type, Status = ResponseStatus.Failed });
                    }
                    return response;
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Type = "0", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                string jsonContent = JsonSerializer.Serialize(model);
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetTossBetList")]
        public async Task<IActionResult> GetTossBetList([FromBody] GetDataByIdRequestModel model)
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
                    //GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    var BetHistoryData = _playerService.GetTossBetList(User.GetUserIdOfLoginUser(), model.Id);

                    TossBetListReponseModel TossBetListReponseModel = new TossBetListReponseModel();

                    TossBetListDetail obj = new TossBetListDetail();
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
                                        obj = new TossBetListDetail();
                                        obj.SR = BetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                        obj.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                        obj.Stake = BetHistoryData.Tables[0].Rows[i]["Stake"].ToString();
                                        obj.Team = BetHistoryData.Tables[0].Rows[i]["Team"].ToString();
                                        obj.BetType = BetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                        obj.Date = BetHistoryData.Tables[0].Rows[i]["Date"].ToString();
                                        TossBetListReponseModel.TossBetListDetail.Add(obj);
                                    }
                                }
                            }

                            if (BetHistoryData.Tables[1] != null)
                            {
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    TossBetListReponseModel.Runner1 = BetHistoryData.Tables[1].Rows[0]["Runner1"].ToString();
                                    TossBetListReponseModel.Runner2 = BetHistoryData.Tables[1].Rows[0]["Runner2"].ToString();
                                }
                            }
                        }

                        response = Ok(new { Data = TossBetListReponseModel, Status = ResponseStatus.Success });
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
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetOddsBetList")]
        public async Task<IActionResult> GetOddsBetList([FromBody] GetDataByIdRequestModel model)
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
                    //GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    var BetHistoryData = _playerService.GetOddsBetList(User.GetUserIdOfLoginUser(), model.Id);

                    BetListReponseModel BetListReponseModel = new BetListReponseModel();

                    BetListDetail obj = new BetListDetail();
                    if (BetHistoryData != null)
                    {
                        if (BetHistoryData.Tables.Count > 0)
                        {
                            if (BetHistoryData.Tables[0] != null)
                            {
                                if (BetHistoryData.Tables[0].Rows.Count > 0)
                                {
                                    BetListReponseModel.Runner1 = BetHistoryData.Tables[0].Rows[0]["Runner1"].ToString();
                                    BetListReponseModel.Runner2 = BetHistoryData.Tables[0].Rows[0]["Runner2"].ToString();
                                    BetListReponseModel.Runner3 = BetHistoryData.Tables[0].Rows[0]["Runner3"].ToString();
                                }
                            }

                            if (BetHistoryData.Tables[1] != null)
                            {
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                    {
                                        obj = new BetListDetail();
                                        obj.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                        obj.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                        obj.NewRate = BetHistoryData.Tables[1].Rows[i]["NewRate"].ToString();
                                        obj.Team = BetHistoryData.Tables[1].Rows[i]["Team"].ToString();
                                        obj.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                        obj.Type = BetHistoryData.Tables[1].Rows[i]["Type"].ToString();
                                        obj.BetType = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                        obj.Date = BetHistoryData.Tables[1].Rows[i]["Date"].ToString();
                                        BetListReponseModel.BetListDetail.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = BetListReponseModel, Status = ResponseStatus.Success });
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
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetBookBetList")]
        public async Task<IActionResult> GetBookBetList([FromBody] GetDataByIdRequestModel model)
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
                    //GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    //var data = ClsCrypto.Decrypt(requestModel.data);
                    //model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    var BetHistoryData = _playerService.GetBookBetList(User.GetUserIdOfLoginUser(), model.Id);

                    BetListReponseModel BetListReponseModel = new BetListReponseModel();

                    BetListDetail obj = new BetListDetail();
                    if (BetHistoryData != null)
                    {
                        if (BetHistoryData.Tables.Count > 0)
                        {
                            if (BetHistoryData.Tables[0] != null)
                            {
                                if (BetHistoryData.Tables[0].Rows.Count > 0)
                                {
                                    BetListReponseModel.Runner1 = BetHistoryData.Tables[0].Rows[0]["Runner1"].ToString();
                                    BetListReponseModel.Runner2 = BetHistoryData.Tables[0].Rows[0]["Runner2"].ToString();
                                    BetListReponseModel.Runner3 = BetHistoryData.Tables[0].Rows[0]["Runner3"].ToString();
                                }
                            }

                            if (BetHistoryData.Tables[1] != null)
                            {
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                    {
                                        obj = new BetListDetail();
                                        obj.SR = BetHistoryData.Tables[1].Rows[i]["SR"].ToString();
                                        obj.Rate = BetHistoryData.Tables[1].Rows[i]["Rate"].ToString();
                                        obj.NewRate = BetHistoryData.Tables[1].Rows[i]["NewRate"].ToString();
                                        obj.Team = BetHistoryData.Tables[1].Rows[i]["Team"].ToString();
                                        obj.Amount = BetHistoryData.Tables[1].Rows[i]["Amount"].ToString();
                                        obj.Type = BetHistoryData.Tables[1].Rows[i]["Type"].ToString();
                                        obj.BetType = BetHistoryData.Tables[1].Rows[i]["BetType"].ToString();
                                        obj.Date = BetHistoryData.Tables[1].Rows[i]["Date"].ToString();
                                        BetListReponseModel.BetListDetail.Add(obj);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = BetListReponseModel, Status = ResponseStatus.Success });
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
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetSessionBetList")]
        public async Task<IActionResult> GetSessionBetList([FromBody] GetDataByIdRequestModel model)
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
                    // GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    // var data = ClsCrypto.Decrypt(requestModel.data);
                    // model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    var BetHistoryData = _playerService.GetSessionBetList(User.GetUserIdOfLoginUser(), model.Id);

                    SessionBetListReponseModel SessionBetListReponseModel = new SessionBetListReponseModel();

                    SessionBetListDetail obj = new SessionBetListDetail();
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
                                        obj = new SessionBetListDetail();
                                        obj.SR = BetHistoryData.Tables[0].Rows[i]["SR"].ToString();
                                        obj.Match = BetHistoryData.Tables[0].Rows[i]["Match"].ToString();
                                        obj.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                        obj.Line = BetHistoryData.Tables[0].Rows[i]["Line"].ToString();
                                        obj.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.ResultScore = BetHistoryData.Tables[0].Rows[i]["resultscore"].ToString();
                                        obj.BetType = BetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                        obj.Date = BetHistoryData.Tables[0].Rows[i]["Date"].ToString();
                                        SessionBetListReponseModel.SessionBetListDetail.Add(obj);
                                    }
                                }
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    SessionBetListReponseModel.SessionPM = BetHistoryData.Tables[1].Rows[0][0].ToString();
                                }
                            }
                        }

                        response = Ok(new { Data = SessionBetListReponseModel, Status = ResponseStatus.Success });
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
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoBetList")]
        public async Task<IActionResult> GetCasinoBetList([FromBody] GetCasinoBetsListRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (string.IsNullOrEmpty(model.RoundId) || string.IsNullOrEmpty(model.Competition))
                {
                    response = Ok(new { Message = "Request parameter not completed.", Status = ResponseStatus.Failed });
                    return response;
                }

                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    // GetCasinoBetsListRequestModel model = new GetCasinoBetsListRequestModel();
                    // var data = ClsCrypto.Decrypt(requestModel.data);
                    // model = JsonSerializer.Deserialize<GetCasinoBetsListRequestModel>(data);

                    var BetHistoryData = _playerService.GetCasinoBetList(User.GetUserIdOfLoginUser(), model.RoundId, model.Competition);

                    CasinoBetListReponseModel BetListReponseModel = new CasinoBetListReponseModel();

                    CasinoBetListDetail obj = new CasinoBetListDetail();
                    RunnerProfitLoss objNew = new RunnerProfitLoss();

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
                                        obj = new CasinoBetListDetail();
                                        obj.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                        obj.Team = GetRealRunnerName(BetHistoryData.Tables[0].Rows[i]["Team"].ToString());
                                        obj.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                        obj.Type = BetHistoryData.Tables[0].Rows[i]["Type"].ToString();
                                        obj.BetType = BetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                        obj.Date = BetHistoryData.Tables[0].Rows[i]["Date"].ToString();
                                        BetListReponseModel.CasinoBetListDetail.Add(obj);
                                    }
                                }
                            }

                            if (BetHistoryData.Tables[1] != null)
                            {
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    for (int i = 0; i < BetHistoryData.Tables[1].Rows.Count; i++)
                                    {
                                        objNew = new RunnerProfitLoss();
                                        objNew.RunnerName = GetRealRunnerName(BetHistoryData.Tables[1].Rows[i]["RunnerName"].ToString());
                                        objNew.Amount = BetHistoryData.Tables[1].Rows[i]["PL"].ToString();
                                        BetListReponseModel.RunnerProfitLoss.Add(objNew);
                                    }
                                }
                            }
                        }

                        response = Ok(new { Data = BetListReponseModel, Status = ResponseStatus.Success });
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
                _logger.LogError("---------------------------------------------------------------------");
                string jsonContent = JsonSerializer.Serialize(model);
                
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCricketScore")]
        public async Task<IActionResult> GetCricketScore([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            ScoreReponseModel ScoreReponseModel = new ScoreReponseModel();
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
                    GetDataByIdRequestModel model = new GetDataByIdRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetDataByIdRequestModel>(data);

                    ScoreModel ScoreData = CommonServices.GetCricketScore(model.Id).Result;
                    if (ScoreData != null)
                    {
                        ScoreReponseModel.CurrentInningNumber = ScoreData.doc[0].data.score.currentInningsNumber;
                        ScoreReponseModel.EventId = ScoreData.doc[0].data.score.matchId;
                        ScoreReponseModel.MatchTitle = ScoreData.doc[0].data.score.matchTitle;
                        ScoreReponseModel.MatchCommentry = ScoreData.doc[0].data.score.matchCommentary;
                        ScoreReponseModel.LastSixBalls = "";

                        List<InningDetail> ListInningDetail = new List<InningDetail>();
                        InningDetail objInningDetail = new InningDetail();

                        for (int i = 0; i < ScoreData.doc[0].data.score.innings.Count(); i++)
                        {
                            objInningDetail = new InningDetail();
                            objInningDetail.TeamName = ScoreData.doc[0].data.score.innings[i].teamName;
                            objInningDetail.InningNumber = ScoreData.doc[0].data.score.innings[i].inningsNumber;
                            objInningDetail.Runs = ScoreData.doc[0].data.score.innings[i].runs;
                            objInningDetail.Wicket = ScoreData.doc[0].data.score.innings[i].wickets;
                            objInningDetail.Over = ScoreData.doc[0].data.score.innings[i].overs;
                            if (!string.IsNullOrEmpty(ScoreData.doc[0].data.score.innings[i].runs)
                                && !string.IsNullOrEmpty(ScoreData.doc[0].data.score.innings[i].overs))
                            {
                                if (ScoreData.doc[0].data.score.innings[i].runs != "0"
                                    && ScoreData.doc[0].data.score.innings[i].overs != "0")
                                {
                                    float run = float.Parse(ScoreData.doc[0].data.score.innings[i].runs);
                                    float overs = float.Parse(ScoreData.doc[0].data.score.innings[i].overs);
                                    float crr = run / overs;
                                    if (run != 0 && overs != 0)
                                    {
                                        objInningDetail.CurrentRunRate = crr.ToString("0.00");
                                    }
                                }
                            }
                            InningBatsmen ObjBatsmen = new InningBatsmen();
                            for (int j = 0; j < ScoreData.doc[0].data.score.innings[i].batsmen.Count(); j++)
                            {
                                if (ScoreData.doc[0].data.score.innings[i].batsmen[j].Active == true)
                                {
                                    ObjBatsmen = new InningBatsmen();
                                    ObjBatsmen.BatsmanName = ScoreData.doc[0].data.score.innings[i].batsmen[j].BatsmanName;
                                    ObjBatsmen.Run = ScoreData.doc[0].data.score.innings[i].batsmen[j].Runs;
                                    ObjBatsmen.Balls = ScoreData.doc[0].data.score.innings[i].batsmen[j].Balls;
                                    ObjBatsmen.Fours = ScoreData.doc[0].data.score.innings[i].batsmen[j].Fours;
                                    ObjBatsmen.Sixes = ScoreData.doc[0].data.score.innings[i].batsmen[j].Sixes;
                                    if (ScoreData.doc[0].data.score.innings[i].batsmen[j].Runs != "0"
                                        && ScoreData.doc[0].data.score.innings[i].batsmen[j].Balls != "0")
                                    {
                                        decimal BRun = Convert.ToDecimal(ScoreData.doc[0].data.score.innings[i].batsmen[j].Runs);
                                        decimal BBall = Convert.ToDecimal(ScoreData.doc[0].data.score.innings[i].batsmen[j].Balls);
                                        decimal SR = (BRun / BBall) * 100;
                                        ObjBatsmen.StrikeRate = SR.ToString("0.00");
                                    }
                                    else
                                    {
                                        ObjBatsmen.StrikeRate = "0.00";
                                    }
                                    ObjBatsmen.Active = ScoreData.doc[0].data.score.innings[i].batsmen[j].Active;

                                    objInningDetail.BatsMenList.Add(ObjBatsmen);
                                }
                            }




                            ListInningDetail.Add(objInningDetail);
                        }
                        ScoreReponseModel.InningDetails = ListInningDetail;

                        string lastSixBalls = "";
                        int cnt = 0;
                        for (int i = 0; i < ScoreData.doc[0].data.score.recentOvers.Count(); i++)
                        {
                            List<string> ballsList = ScoreData.doc[0].data.score.recentOvers[i].balls;
                            for (int j = ballsList.Count() - 1; j >= 0; j--)
                            {
                                if (!string.IsNullOrEmpty(ballsList[j]))
                                {
                                    lastSixBalls = lastSixBalls + "," + ballsList[j];
                                    cnt++;
                                }
                                if (cnt >= 6)
                                {
                                    break;
                                }
                            }

                            if (cnt >= 6)
                            {
                                break;
                            }
                        }
                        if (!string.IsNullOrEmpty(lastSixBalls))
                        {
                            lastSixBalls = lastSixBalls.Substring(1);
                            string[] strs = lastSixBalls.Split(',');
                            lastSixBalls = "";
                            for (int k = strs.Count() - 1; k >= 0; k--)
                            {
                                lastSixBalls = lastSixBalls + "," + strs[k];
                            }
                            lastSixBalls = lastSixBalls.Substring(1);
                        }
                        ScoreReponseModel.LastSixBalls = lastSixBalls;
                    }
                    response = Ok(new { Data = ScoreReponseModel, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Data = ScoreReponseModel, Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        #region Private Method
        private List<stack> GetSessMaxProfit(List<AdminBetSession> ss)
        {
            var Rate = ss.OrderBy(o => o.Rate).Select(d => d.Rate).Distinct().ToList();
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
                var profit = GetprofitUser(ss, r);
                os.Stake = profit;
                slst.Add(os);
            }

            return slst;
        }

        private decimal GetprofitUser(List<AdminBetSession> ss, int stack)
        {
            var p1 = (from s in ss
                      where s.BetType == "NOT" && s.Rate > stack
                      select s.Amount
                   ).Sum();

            var l1 = (from s in ss
                      where s.BetType == "NOT" && s.Rate <= stack
                      select s.ActAmount
                   ).Sum();

            var p2 = (from s in ss
                      where s.BetType == "YES" && s.Rate <= stack
                      select s.Amount * s.Line / 100
                   ).Sum();

            var l2 = (from s in ss
                      where s.BetType == "YES" && s.Rate > stack
                      select s.Amount
                  ).Sum();

            var loss = l1 + l2;
            var profit = p1 + p2;
            return profit - loss;
        }

        private decimal GetprofitUser(List<AdminBetSession> ss, string sessionid, long userid, int stack)
        {
            var p1 = (from s in ss

                      where s.SessionId == sessionid && s.UserId == userid && s.BetType == "NOT" && s.Rate > stack
                      select s.Amount
                  ).Sum();
            var p2 = (from s in ss

                      where s.SessionId == sessionid && s.UserId == userid && s.BetType == "YES" && s.Rate <= stack
                      select s.Amount * s.Line / 100
                  ).Sum();

            var l1 = (from s in ss

                      where s.SessionId == sessionid && s.UserId == userid && s.BetType == "NOT" && s.Rate <= stack
                      select s.ActAmount
                ).Sum();
            var l2 = (from s in ss

                      where s.SessionId == sessionid && s.UserId == userid && s.BetType == "YES" && s.Rate > stack
                      select s.Amount
                  ).Sum();
            var loss = l1 + l2;
            var profit = p1 + p2;
            return profit - loss;
        }

        private string BetNowOneDay(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.Oneday.Example MatchData = null;

            if (model.Runner.ToUpper() == "R1" || model.Runner.ToUpper() == "R2")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsOneDay().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.bf[0].marketId != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();
                if (model.Runner.ToUpper() == "R1")
                {
                    int Layobj = 0, Backobj = 0, Rate = 0;
                    decimal lay = 0, back = 0, Clay = 0, Cback = 0;
                    decimal price1, price2;

                    if (model.BetType == "BACK")
                    {
                        if (MatchData.data.bf[0].gstatus.ToUpper() == "ACTIVE")
                        {
                            Cback = Convert.ToDecimal(MatchData.data.bf[0].b1.ToString());
                            if (Cback == Convert.ToDecimal(OddsRate))
                            {
                                back = Cback;
                                lay = 0;
                            }
                            else
                            {
                                back = 0;
                                lay = 0;
                            }
                        }
                        else
                        {
                            back = 0;
                            lay = 0;
                        }
                    }
                    else if (model.BetType == "LAY")
                    {
                        if (MatchData.data.bf[0].gstatus.ToUpper() == "ACTIVE")
                        {
                            Clay = Convert.ToDecimal(MatchData.data.bf[0].l1.ToString());
                            if (Clay == Convert.ToDecimal(OddsRate))
                            {
                                lay = Clay;
                                back = 0;
                            }
                            else
                            {
                                lay = 0;
                                back = 0;
                            }
                        }
                        else
                        {
                            lay = 0;
                            back = 0;
                        }
                    }

                    price1 = back;

                    if (price1 == 0)
                    {
                        Backobj = 0;
                    }
                    else
                    {
                        Backobj = (int)Math.Ceiling(price1);
                    }

                    price2 = lay;

                    if (price2 == 0)
                    {
                        Layobj = 0;
                    }
                    else
                    {
                        Layobj = (int)Math.Ceiling(price2);
                    }

                    if (model.BetType == "LAY")
                    {
                        Rate = Layobj;
                    }
                    else if (model.BetType == "BACK")
                    {
                        Rate = Backobj;
                    }

                    if (Rate > 0)
                    {
                        //if (Rate < float.Parse("2500"))
                        //{
                        objbo.UserId = UserId;
                        objbo.Team = model.Team;
                        objbo.LAGAI = Backobj;
                        objbo.KHAI = Layobj;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "ONEDAY";
                        objbo.BetType = model.BetType;
                        objbo.OddsType = "ODDS";
                        objbo.Runner = model.Runner;
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoOddsRunner1(objbo);
                        type = i;
                        //}
                        //else
                        //{
                        //    type = "13";
                        //}
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else if (model.Runner.ToUpper() == "R2")
                {
                    int Layobj1 = 0, Backobj1 = 0, Rate = 0;
                    decimal lay1 = 0, back1 = 0, Clay1, Cback1;
                    decimal price3, price4;

                    if (model.BetType == "BACK")
                    {
                        if (MatchData.data.bf[1].gstatus.ToUpper() == "ACTIVE")
                        {
                            Cback1 = Convert.ToDecimal(MatchData.data.bf[1].b1.ToString());
                            if (Cback1 == Convert.ToDecimal(OddsRate))
                            {
                                back1 = Cback1;
                                lay1 = 0;
                            }
                            else
                            {
                                back1 = 0;
                                lay1 = 0;
                            }
                        }
                        else
                        {
                            back1 = 0;
                            lay1 = 0;
                        }
                    }
                    else if (model.BetType == "LAY")
                    {
                        if (MatchData.data.bf[1].gstatus.ToUpper() == "ACTIVE")
                        {
                            Clay1 = Convert.ToDecimal(MatchData.data.bf[1].l1.ToString());
                            if (Clay1 == Convert.ToDecimal(OddsRate))
                            {
                                lay1 = Clay1;
                                back1 = 0;
                            }
                            else
                            {
                                lay1 = 0;
                                back1 = 0;
                            }
                        }
                        else
                        {
                            lay1 = 0;
                            back1 = 0;
                        }
                    }

                    price3 = back1;
                    if (price3 == 0)
                    {
                        Backobj1 = 0;
                    }
                    else
                    {
                        Backobj1 = (int)Math.Ceiling(price3);
                    }

                    price4 = lay1;
                    if (price4 == 0)
                    {
                        Layobj1 = 0;
                    }
                    else
                    {
                        Layobj1 = (int)Math.Ceiling(price4);
                    }

                    if (model.BetType == "LAY")
                    {
                        Rate = Layobj1;
                    }
                    else if (model.BetType == "BACK")
                    {
                        Rate = Backobj1;
                    }

                    if (Rate > 0)
                    {
                        //if (Rate < float.Parse("2500"))
                        //{
                        objbo.UserId = UserId;
                        objbo.Team = model.Team;
                        objbo.LAGAI = Backobj1;
                        objbo.KHAI = Layobj1;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "OneDay";
                        objbo.BetType = model.BetType;
                        objbo.OddsType = "ODDS";
                        objbo.Runner = model.Runner;
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoOddsRunner2(objbo);
                        type = i;
                        //}
                        //else
                        //{
                        //    type = "13";
                        //}
                    }
                    else
                    {
                        type = "12";
                    }
                }
            }

            return type;
        }

        private string BetNowT20(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.T20.Example MatchData = null;

            if (model.Runner.ToUpper() == "R1" || model.Runner.ToUpper() == "R2" || model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsT20().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }



                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                if (model.Runner.ToUpper() == "R1")
                {
                    int Layobj = 0, Backobj = 0, Rate = 0;
                    decimal lay = 0, back = 0, Clay = 0, Cback = 0;
                    decimal price1, price2;
                    var config = MatchData.data.t2.Where(x => x.sid == "1").FirstOrDefault();
                    if (model.BetType == "BACK")
                    {
                        if (config.gstatus != "0")
                        {
                            Cback = Convert.ToDecimal("0.97");
                            if (Cback == Convert.ToDecimal(OddsRate))
                            {
                                back = Cback + 1;
                                lay = 0;
                            }
                            else
                            {
                                back = 0;
                                lay = 0;
                            }
                        }
                        else
                        {
                            back = 0;
                            lay = 0;
                        }
                    }

                    price1 = back;

                    if (price1 == 0)
                    {
                        Backobj = 0;
                    }
                    else
                    {
                        price1 = (Convert.ToDecimal(price1) * 100) - 100;
                        Backobj = (int)Math.Ceiling(price1);
                    }

                    price2 = lay;
                    if (price2 == 0)
                    {
                        Layobj = 0;
                    }
                    else
                    {
                        price2 = (Convert.ToDecimal(price2) * 100) - 100;
                        Layobj = (int)Math.Ceiling(price2);
                    }

                    if (model.BetType == "LAY")
                    {
                        Rate = Layobj;
                    }
                    else if (model.BetType == "BACK")
                    {
                        Rate = Backobj;
                    }

                    if (Rate > 0)
                    {
                        //if (Rate < float.Parse("2500"))
                        //{
                        objbo.UserId = UserId;
                        objbo.Team = model.Team;
                        objbo.LAGAI = Backobj;
                        objbo.KHAI = Layobj;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "T20";
                        objbo.BetType = model.BetType;
                        objbo.OddsType = "ODDS";
                        objbo.Runner = model.Runner;
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoOddsRunner1(objbo);
                        type = i;
                        //}
                        //else
                        //{
                        //    type = "13";
                        //}
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else if (model.Runner.ToUpper() == "R2")
                {
                    int Layobj1 = 0, Backobj1 = 0, Rate = 0;
                    decimal lay1 = 0, back1 = 0, Clay1, Cback1;
                    decimal price3, price4;
                    var config = MatchData.data.t2.Where(x => x.sid == "3").FirstOrDefault();

                    if (model.BetType == "BACK")
                    {
                        if (config.gstatus != "0")
                        {
                            Cback1 = Convert.ToDecimal("0.97");
                            if (Cback1 == Convert.ToDecimal(OddsRate))
                            {
                                back1 = Cback1 + 1;
                                lay1 = 0;
                            }
                            else
                            {
                                back1 = 0;
                                lay1 = 0;
                            }
                        }
                        else
                        {
                            back1 = 0;
                            lay1 = 0;
                        }
                    }

                    price3 = back1;
                    if (price3 == 0)
                    {
                        Backobj1 = 0;
                    }
                    else
                    {
                        price3 = (Convert.ToDecimal(price3) * 100) - 100;
                        Backobj1 = (int)Math.Ceiling(price3);
                    }

                    price4 = lay1;
                    if (price4 == 0)
                    {
                        Layobj1 = 0;
                    }
                    else
                    {
                        price4 = (Convert.ToDecimal(price4) * 100) - 100;
                        Layobj1 = (int)Math.Ceiling(price4);
                    }

                    if (model.BetType == "LAY")
                    {
                        Rate = Layobj1;
                    }
                    else if (model.BetType == "BACK")
                    {
                        Rate = Backobj1;
                    }

                    if (Rate > 0)
                    {
                        //if (Rate < float.Parse("2500"))
                        //{
                        objbo.UserId = UserId;
                        objbo.Team = model.Team;
                        objbo.LAGAI = Backobj1;
                        objbo.KHAI = Layobj1;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "T20";
                        objbo.BetType = model.BetType;
                        objbo.OddsType = "ODDS";
                        objbo.Runner = model.Runner;
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoOddsRunner2(objbo);
                        type = i;
                        //}
                        //else
                        //{
                        //    type = "13";
                        //}
                    }
                    else
                    {
                        type = "12";
                    }
                }
            }

            return type;
        }

        private string BetNowTest(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.Test.Example MatchData = null;

            DateTime OddsRecheckTime = System.DateTime.Now;
            MatchData = CommonServices.GetTeenPattiOddsTest().Result;

            if (MatchData.data.t1[0].mid != model.RoundId)
            {
                type = "11";
                return type;
            }

            string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);

            var OddsTypeData = MatchData.data.t2.Where(x => x.nation.ToString().ToUpper() == model.Team.ToUpper()).FirstOrDefault();

            string TeamName = "Tiger";
            if (model.Runner == "R2")
                TeamName = "Lion";
            else if (model.Runner == "R3")
                TeamName = "Dragon";

            string SessionId = OddsTypeData.nation.Replace(" ", string.Empty).ToUpper() + "_" + TeamName + "_" + OddsTypeData.mid;
            string SessionRate = model.SessionRate;

            if ((model.Runner == "R1" && OddsTypeData.tstatus == "True" && OddsTypeData.trate == SessionRate)
                || (model.Runner == "R2" && OddsTypeData.lstatus == "True" && OddsTypeData.lrate == SessionRate)
                || (model.Runner == "R3" && OddsTypeData.dstatus == "True" && OddsTypeData.drate == SessionRate))
            {
                int Line = 0;
                if (SessionRate == "")
                {
                    Line = 0;
                }
                else
                {

                    Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                }

                if (model.SessionId.ToUpper() == SessionId.ToUpper())
                {
                    objbo.UserId = UserId;
                    objbo.SessionId = SessionId;
                    objbo.Rate = Line;
                    objbo.Line = Line;
                    objbo.Amount = Convert.ToDecimal(model.BidAmount);
                    objbo.MatchId = MatchId;
                    objbo.RoundId = model.RoundId;
                    objbo.Competition = "TEST";
                    objbo.BetType = "YES";
                    objbo.SessionType = "Session";
                    objbo.BetPlaceTime = BetPlaceTime;
                    objbo.OddsRecheckTime = OddsRecheckTime;
                    string i = _playerService.CasinoSetFancy(objbo);
                    type = i;
                }
                else
                {
                    type = "12";
                }
            }
            else
            {
                type = "12";
            }
            return type;
        }

        private string BetNowLucky7(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.Lucky7.Luck7Model MatchData = null;
            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsLucky7().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                var mid = MatchData.data.t1[0].mid;
                var config = MatchData.data.t2.Where(x => x.nat.ToString().ToUpper() == model.Team.ToUpper()).FirstOrDefault();
                if (config != null)
                {
                    string sesName = "";
                    if (config.nat.ToUpper() == "LOW CARD")
                        sesName = "LOW";
                    else if (config.nat.ToUpper() == "HIGH CARD")
                        sesName = "HIGH";
                    else if (config.nat.ToUpper() == "CARD 1")
                        sesName = "ONE";
                    else if (config.nat.ToUpper() == "CARD 2")
                        sesName = "TWO";
                    else if (config.nat.ToUpper() == "CARD 3")
                        sesName = "THREE";
                    else if (config.nat.ToUpper() == "CARD 4")
                        sesName = "FOUR";
                    else if (config.nat.ToUpper() == "CARD 5")
                        sesName = "FIVE";
                    else if (config.nat.ToUpper() == "CARD 6")
                        sesName = "SIX";
                    else if (config.nat.ToUpper() == "CARD 7")
                        sesName = "SEVEN";
                    else if (config.nat.ToUpper() == "CARD 8")
                        sesName = "EIGHT";
                    else if (config.nat.ToUpper() == "CARD 9")
                        sesName = "NINE";
                    else if (config.nat.ToUpper() == "CARD 10")
                        sesName = "TEN";
                    else if (config.nat.ToUpper() == "CARD J")
                        sesName = "JOKER";
                    else if (config.nat.ToUpper() == "CARD Q")
                        sesName = "QUEEN";
                    else if (config.nat.ToUpper() == "CARD K")
                        sesName = "KING";

                    string SessionId = sesName.ToUpper() + "_" + mid;
                    string SessionRate = model.SessionRate;

                    if (config.nat.ToUpper() == "LOW CARD" || config.nat.ToUpper() == "HIGH CARD" ||
                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                    {
                        SessionRate = "1.95";
                    }
                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                    config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                    config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                    config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                    config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                    {
                        SessionRate = "11";
                    }
                    else
                    {
                        SessionRate = "0";
                    }

                    int Line = 0;
                    if (SessionRate == "")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    if (model.SessionId.ToUpper() == SessionId && config.gstatus == "1")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "LUCKY7";
                        objbo.BetType = "YES";
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowLucky7B(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.Lucky7B.Luck7BModel MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsLucky7B().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();


                var config = MatchData.data.t2.Where(x => x.nat.ToString().ToUpper() == model.Team.ToUpper()).FirstOrDefault();
                if (config != null)
                {
                    string sesName = "";
                    if (config.nat.ToUpper() == "LOW CARD")
                        sesName = "LOW";
                    else if (config.nat.ToUpper() == "HIGH CARD")
                        sesName = "HIGH";
                    else if (config.nat.ToUpper() == "CARD 1")
                        sesName = "ONE";
                    else if (config.nat.ToUpper() == "CARD 2")
                        sesName = "TWO";
                    else if (config.nat.ToUpper() == "CARD 3")
                        sesName = "THREE";
                    else if (config.nat.ToUpper() == "CARD 4")
                        sesName = "FOUR";
                    else if (config.nat.ToUpper() == "CARD 5")
                        sesName = "FIVE";
                    else if (config.nat.ToUpper() == "CARD 6")
                        sesName = "SIX";
                    else if (config.nat.ToUpper() == "CARD 7")
                        sesName = "SEVEN";
                    else if (config.nat.ToUpper() == "CARD 8")
                        sesName = "EIGHT";
                    else if (config.nat.ToUpper() == "CARD 9")
                        sesName = "NINE";
                    else if (config.nat.ToUpper() == "CARD 10")
                        sesName = "TEN";
                    else if (config.nat.ToUpper() == "CARD J")
                        sesName = "JOKER";
                    else if (config.nat.ToUpper() == "CARD Q")
                        sesName = "QUEEN";
                    else if (config.nat.ToUpper() == "CARD K")
                        sesName = "KING";

                    string SessionId = sesName.ToUpper() + "_" + config.mid; ;
                    string SessionRate = model.SessionRate;

                    if (config.nat.ToUpper() == "LOW CARD" || config.nat.ToUpper() == "HIGH CARD" ||
                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                    {
                        SessionRate = "1.95";
                    }
                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                    config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                    config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                    config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                    config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                    {
                        SessionRate = "11";
                    }
                    else
                    {
                        SessionRate = "0";
                    }


                    int Line = 0;
                    if (SessionRate == "")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    if (model.SessionId.ToUpper() == SessionId && config.gstatus == "1")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "LUCKY7B";
                        objbo.BetType = "YES";
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowAB2(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.AB2.Model MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsAB2().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                var config = MatchData.data.t2.Where(x => x.nat.ToString().ToUpper() == model.Team.ToUpper()).FirstOrDefault();

                var mid = MatchData.data.t1[0].mid;
                if (config != null)
                {
                    string sesName = "";
                    string SessionRate = model.SessionRate;

                    if (config.nat.ToUpper() == "SA")
                        sesName = "SA";
                    else if (config.nat.ToUpper() == "SB")
                        sesName = "SB";
                    else if (config.nat.ToUpper() == "JOKER SPADE")
                        sesName = "SPADE";
                    else if (config.nat.ToUpper() == "JOKER CLUB")
                        sesName = "CLUB";
                    else if (config.nat.ToUpper() == "JOKER HEART")
                        sesName = "HEART";
                    else if (config.nat.ToUpper() == "JOKER DIAMOND")
                        sesName = "DIAMOND";
                    else if (config.nat.ToUpper() == "JOKER EVEN")
                        sesName = "EVEN";
                    else if (config.nat.ToUpper() == "JOKER ODD")
                        sesName = "ODD";
                    else if (config.nat.ToUpper() == "JOKER A")
                        sesName = "ONE";
                    else if (config.nat.ToUpper() == "JOKER 2")
                        sesName = "TWO";
                    else if (config.nat.ToUpper() == "JOKER 3")
                        sesName = "THREE";
                    else if (config.nat.ToUpper() == "JOKER 4")
                        sesName = "FOUR";
                    else if (config.nat.ToUpper() == "JOKER 5")
                        sesName = "FIVE";
                    else if (config.nat.ToUpper() == "JOKER 6")
                        sesName = "SIX";
                    else if (config.nat.ToUpper() == "JOKER 7")
                        sesName = "SEVEN";
                    else if (config.nat.ToUpper() == "JOKER 8")
                        sesName = "EIGHT";
                    else if (config.nat.ToUpper() == "JOKER 9")
                        sesName = "NINE";
                    else if (config.nat.ToUpper() == "JOKER 10")
                        sesName = "TEN";
                    else if (config.nat.ToUpper() == "JOKER J")
                        sesName = "JOKER";
                    else if (config.nat.ToUpper() == "JOKER Q")
                        sesName = "QUEEN";
                    else if (config.nat.ToUpper() == "JOKER K")
                        sesName = "KING";

                    if (config.nat.ToUpper() == "SA" || config.nat.ToUpper() == "SB" ||
                        config.sid.ToUpper() == "1" || config.sid.ToUpper() == "4")
                    {
                        SessionRate = "1.97";
                    }
                    else if (config.sid.ToUpper() == "7" || config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" ||
                    config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                    config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                    config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                    config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19")
                    {
                        SessionRate = "11";
                    }
                    else
                    {
                        SessionRate = "0";
                    }

                    string SessionId = sesName.ToUpper() + "_" + mid;

                    int Line = 0;
                    if (SessionRate == "")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    if (model.SessionId.ToUpper() == SessionId && config.gstatus == "1")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "AB2";
                        objbo.BetType = "YES";
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowDT2020(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.DragonTiger2020.Example MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsDT2020().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                var config = MatchData.data.t2.Where(x => x.nat.ToUpper() == model.Team.Replace('_', ' ').ToUpper()).FirstOrDefault();

                if (config != null)
                {
                    string SessionId = model.Team.Replace("_", "").Replace(" ", string.Empty).Replace("Card", "")
                        .Replace("10", "TEN").Replace("1", "ONE").Replace("2", "TWO").Replace("3", "THREE").Replace("4", "FOUR")
                        .Replace("5", "FIVE").Replace("6", "SIX").Replace("7", "SEVEN").Replace("8", "EIGHT")
                        .Replace("9", "NINE").Replace("Q", "QUEEN")
                        .Replace("K", "KING").Replace("J", "JOKER") + "_" + config.mid;

                    string SessionRate = config.rate;

                    if (config.sid.ToUpper() == "1" || config.sid.ToUpper() == "2")
                    {
                        SessionRate = "1.95";
                    }
                    else if (config.sid.ToUpper() == "3")
                    {
                        SessionRate = "46";
                    }
                    else if (config.sid.ToUpper() == "9" || config.sid.ToUpper() == "10" || config.sid.ToUpper() == "11" ||
                    config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                    config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                    config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19" || config.sid.ToUpper() == "20" ||
                    config.sid.ToUpper() == "21" || config.sid.ToUpper() == "26" || config.sid.ToUpper() == "27" ||
                    config.sid.ToUpper() == "28" || config.sid.ToUpper() == "29" || config.sid.ToUpper() == "30" ||
                    config.sid.ToUpper() == "31" || config.sid.ToUpper() == "32" || config.sid.ToUpper() == "33" ||
                    config.sid.ToUpper() == "34" || config.sid.ToUpper() == "35" || config.sid.ToUpper() == "36" ||
                    config.sid.ToUpper() == "37" || config.sid.ToUpper() == "38")
                    {
                        SessionRate = "11";
                    }
                    else
                    {
                        SessionRate = "0";
                    }

                    int Line = 0;

                    if (SessionRate == "" || SessionRate == "0")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    if (model.SessionId.ToUpper() == SessionId.ToUpper() && config.gstatus == "1")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "DT2020";
                        objbo.BetType = "YES";
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowAmarAkbarAnthony(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsAmarAkbarAnthony().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                var config = MatchData.data.t2.Where(x => x.nat.ToUpper() == model.Team.Replace('_', ' ').ToUpper()).FirstOrDefault();

                if (config != null)
                {
                    string sesName = "";
                    string betType = "YES";
                    string SessionRate = config.b1;
                    if (config.nat.ToUpper() == "AMAR" && model.SessionId.ToUpper().Contains("AMAR") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "AMAR";
                        betType = "YES";
                    }
                    else if (config.nat.ToUpper() == "AMAR" && model.SessionId.ToUpper().Contains("AMAR") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "AMAR";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat.ToUpper() == "AKBAR" && model.SessionId.ToUpper().Contains("AKBAR") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "AKBAR";
                        betType = "YES";
                    }
                    else if (config.nat.ToUpper() == "AKBAR" && model.SessionId.ToUpper().Contains("AKBAR") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "AKBAR";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat.ToUpper() == "ANTHONY" && model.SessionId.ToUpper().Contains("ANTHONY") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "ANTHONY";
                        betType = "YES";
                    }
                    else if (config.nat.ToUpper() == "ANTHONY" && model.SessionId.ToUpper().Contains("ANTHONY") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "ANTHONY";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat.ToUpper() == "CARD A")
                        sesName = "ONE";
                    else if (config.nat.ToUpper() == "CARD 2")
                        sesName = "TWO";
                    else if (config.nat.ToUpper() == "CARD 3")
                        sesName = "THREE";
                    else if (config.nat.ToUpper() == "CARD 4")
                        sesName = "FOUR";
                    else if (config.nat.ToUpper() == "CARD 5")
                        sesName = "FIVE";
                    else if (config.nat.ToUpper() == "CARD 6")
                        sesName = "SIX";
                    else if (config.nat.ToUpper() == "CARD 7")
                        sesName = "SEVEN";
                    else if (config.nat.ToUpper() == "CARD 8")
                        sesName = "EIGHT";
                    else if (config.nat.ToUpper() == "CARD 9")
                        sesName = "NINE";
                    else if (config.nat.ToUpper() == "CARD 10")
                        sesName = "TEN";
                    else if (config.nat.ToUpper() == "CARD J")
                        sesName = "JOKER";
                    else if (config.nat.ToUpper() == "CARD Q")
                        sesName = "QUEEN";
                    else if (config.nat.ToUpper() == "CARD K")
                        sesName = "KING";


                    string SessionId = sesName.ToUpper() + "_" + config.mid;

                    if (config.sid.ToUpper() == "1")
                    {
                        SessionRate = "2.12";
                    }
                    else if (config.sid.ToUpper() == "2")
                    {
                        SessionRate = "3.15";
                    }
                    else if (config.sid.ToUpper() == "3")
                    {
                        SessionRate = "4.15";
                    }
                    else if (config.sid.ToUpper() == "8" || config.sid.ToUpper() == "9" || config.sid.ToUpper() == "10" ||
                    config.sid.ToUpper() == "11" ||
                    config.sid.ToUpper() == "12" || config.sid.ToUpper() == "13" || config.sid.ToUpper() == "14" ||
                    config.sid.ToUpper() == "15" || config.sid.ToUpper() == "16" || config.sid.ToUpper() == "17" ||
                    config.sid.ToUpper() == "18" || config.sid.ToUpper() == "19" || config.sid.ToUpper() == "20")
                    {
                        SessionRate = "11";
                    }
                    else
                    {
                        SessionRate = "0";
                    }

                    int Line = 0;
                    if (SessionRate == "" || SessionRate == "0")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    if (model.SessionId.ToUpper() == SessionId  && config.gstatus == "ACTIVE")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "AMARAKBARANTHONY";
                        objbo.BetType = betType;
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowBollyWoodCasino(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsBollyWoodCasino().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                var config = MatchData.data.t2.Where(x => x.nat.ToUpper() == model.Team.Replace('_', ' ').ToUpper()).FirstOrDefault();

                if (config != null)
                {
                    string sesName = "";
                    string betType = "YES";
                    string SessionRate = config.b1;

                    if (config.nat.ToUpper() == "DON" && model.SessionId.ToUpper().Contains("DON") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "DON";
                        betType = "YES";
                    }
                    else if (config.nat.ToUpper() == "DON" && model.SessionId.ToUpper().Contains("DON") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "DON";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Amar Akbar Anthony" && model.SessionId.Contains("Amar Akbar Anthony") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "AmarAkbarAnthony";
                        betType = "YES";
                    }
                    else if (config.nat == "Amar Akbar Anthony" && model.SessionId.Contains("Amar Akbar Anthony") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "AmarAkbarAnthony";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Sahib Bibi Aur Ghulam" && model.SessionId.Contains("Sahib Bibi Aur Ghulam") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "SahibBibiAurGhulam";
                        betType = "YES";
                    }
                    else if (config.nat == "Sahib Bibi Aur Ghulam" && model.SessionId.Contains("Sahib Bibi Aur Ghulam") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "SahibBibiAurGhulam";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Dharam Veer" && model.SessionId.Contains("Dharam Veer") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "DharamVeer";
                        betType = "YES";
                    }
                    else if (config.nat == "Dharam Veer" && model.SessionId.Contains("Dharam Veer") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "DharamVeer";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Kis KisKo Pyaar Karoon" && model.SessionId.Contains("Kis KisKo Pyaar Karoon") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "KisKisKoPyaarKaroon";
                        betType = "YES";
                    }
                    else if (config.nat == "Kis KisKo Pyaar Karoon" && model.SessionId.Contains("Kis KisKo Pyaar Karoon") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "KisKisKoPyaarKaroon";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Ghulam" && model.SessionId.Contains("Ghulam") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "Ghulam";
                        betType = "YES";
                    }
                    else if (config.nat == "Ghulam" && model.SessionId.Contains("Ghulam") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "Ghulam";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if (config.nat == "Odd" && model.SessionId.Contains("Odd") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "Odd";
                        betType = "YES";
                    }
                    else if (config.nat == "Odd" && model.SessionId.Contains("Odd") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "Odd";
                        betType = "NOT";
                    }
                    else if (config.nat == "Dulha Dulhan K-Q" && model.SessionId.Contains("Dulha Dulhan"))
                        sesName = "DulhaDulhan";
                    else if (config.nat == "Barati J-A" && model.SessionId.Contains("Barati"))
                        sesName = "Barati";
                    else if (config.nat.ToUpper() == "RED")
                        sesName = "RED";
                    else if (config.nat.ToUpper() == "BLACK")
                        sesName = "BLACK";
                    else if (config.nat.ToUpper() == "CARD A")
                        sesName = "ONE";
                    else if (config.nat.ToUpper() == "CARD J")
                        sesName = "JOKER";
                    else if (config.nat.ToUpper() == "CARD Q")
                        sesName = "QUEEN";
                    else if (config.nat.ToUpper() == "CARD K")
                        sesName = "KING";

                    string SessionId = sesName.ToUpper() + "_" + config.mid;

                    int Line = 0;
                    if (SessionRate == "")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }
                    string modSessionId = model.SessionId.Replace(" ", string.Empty).ToUpper();
                    if (modSessionId == SessionId && config.gstatus == "ACTIVE")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = model.SessionId.Replace(" ", string.Empty);
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "BOLLYWOODCASINO";
                        objbo.BetType = betType;
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string BetNowCard32A(BetNowCasinoRequestModel model)
        {
            DateTime BetPlaceTime = System.DateTime.Now;
            string type = "8";
            BussinessObject objbo = new BussinessObject();
            long UserId = long.Parse(User.GetUserIdOfLoginUser());

            DaimondModel3.Custome.Card32A.Card32AModel MatchData = null;

            if (model.Runner.ToUpper() == "SESSION")
            {
                DateTime OddsRecheckTime = System.DateTime.Now;
                MatchData = CommonServices.GetTeenPattiOddsCard32A().Result;

                if (MatchData != null)
                {
                    if (MatchData.data != null)
                    {
                        if (MatchData.data.t1[0].mid != model.RoundId)
                        {
                            type = "11";
                            return type;
                        }
                    }
                    else
                    {
                        type = "12";
                        return type;
                    }
                }
                else
                {
                    type = "12";
                    return type;
                }

                string MatchId = _playerService.CreateMatch(model.RoundId, model.Competition);
                string OddsRate = model.OddsRate; //(Convert.ToDecimal(model.OddsRate) * 100).ToString();

                string sid = "";
                if (model.Team.Replace('_', ' ').ToUpper() == "PLAYER 8")
                {
                    sid = "1";
                }
                else if (model.Team.Replace('_', ' ').ToUpper() == "PLAYER 9")
                {
                    sid = "2";
                }
                else if (model.Team.Replace('_', ' ').ToUpper() == "PLAYER 10")
                {
                    sid = "3";
                }
                else if (model.Team.Replace('_', ' ').ToUpper() == "PLAYER 11")
                {
                    sid = "4";
                }
                var config = MatchData.data.t2.Where(x => x.sid == sid).FirstOrDefault();

                if (config != null)
                {
                    string sesName = "";
                    string betType = "YES";
                    string SessionRate = config.b1;

                    if ((config.nation == "Player 8" || config.sid == "1") && model.SessionId.Contains("Player 8") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "PLAYER8";
                        betType = "YES";
                    }
                    else if ((config.nation == "Player 8" || config.sid == "1") && model.SessionId.Contains("Player 8") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "PLAYER8";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if ((config.nation == "Player 9" || config.sid == "2") && model.SessionId.Contains("Player 9") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "PLAYER9";
                        betType = "YES";
                    }
                    else if ((config.nation == "Player 9" || config.sid == "2") && model.SessionId.Contains("Player 9") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "PLAYER9";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if ((config.nation == "Player 10" || config.sid == "3") && model.SessionId.Contains("Player 10") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "PLAYER10";
                        betType = "YES";
                    }
                    else if ((config.nation == "Player 10" || config.sid == "3") && model.SessionId.Contains("Player 10") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "PLAYER10";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }
                    else if ((config.nation == "Player 11" || config.sid == "4") && model.SessionId.Contains("Player 11") && model.BetType.ToUpper() == "BACK")
                    {
                        sesName = "PLAYER11";
                        betType = "YES";
                    }
                    else if ((config.nation == "Player 11" || config.sid == "4") && model.SessionId.Contains("Player 11") && model.BetType.ToUpper() == "LAY")
                    {
                        sesName = "PLAYER11";
                        betType = "NOT";
                        SessionRate = config.l1;
                    }

                    string SessionId = sesName.ToUpper() + "_" + config.mid;

                    int Line = 0;
                    if (SessionRate == "")
                    {
                        Line = 0;
                    }
                    else
                    {
                        Line = (int)Math.Ceiling((Convert.ToDecimal(SessionRate) * 100) - 100);
                    }

                    string modSessionId = model.SessionId.Replace(" ", "").ToUpper();

                    if (modSessionId == SessionId && model.SessionRate == SessionRate && config.gstatus == "ACTIVE")
                    {
                        objbo.UserId = UserId;
                        objbo.SessionId = modSessionId;
                        objbo.Rate = Line;
                        objbo.Line = Line;
                        objbo.Amount = Convert.ToDecimal(model.BidAmount);
                        objbo.MatchId = MatchId;
                        objbo.RoundId = model.RoundId;
                        objbo.Competition = "CARD32A";
                        objbo.BetType = betType;
                        objbo.SessionType = "Session";
                        objbo.BetPlaceTime = BetPlaceTime;
                        objbo.OddsRecheckTime = OddsRecheckTime;
                        string i = _playerService.CasinoSetFancy(objbo);
                        type = i;
                    }
                    else
                    {
                        type = "12";
                    }
                }
                else
                {
                    type = "12";
                }
            }

            return type;
        }

        private string GetRealRunnerName(string RunnerName)
        {
            string RealRunnerName = "";
            switch (RunnerName)
            {
                case "PairplusA":
                    RealRunnerName = "Pair plus A";
                    break;
                case "PairplusB":
                    RealRunnerName = "Pair plus B";
                    break;
                case "WINNER_Tiger":
                    RealRunnerName = "Winner Tiger";
                    break;
                case "PAIR_Tiger":
                    RealRunnerName = "Pair Tiger";
                    break;
                case "FLUSH_Tiger":
                    RealRunnerName = "Flush Tiger";
                    break;
                case "STRAIGHT_Tiger":
                    RealRunnerName = "Straight Tiger";
                    break;
                case "TRIO_Tiger":
                    RealRunnerName = "Trio Tiger";
                    break;
                case "STRAIGHTFLUSH_Tiger":
                    RealRunnerName = "Straight Flush Tiger";
                    break;
                case "WINNER_Lion":
                    RealRunnerName = "Winner Lion";
                    break;
                case "PAIR_Lion":
                    RealRunnerName = "Pair Lion";
                    break;
                case "FLUSH_Lion":
                    RealRunnerName = "Flush Lion";
                    break;
                case "STRAIGHT_Lion":
                    RealRunnerName = "Straight Lion";
                    break;
                case "TRIO_Lion":
                    RealRunnerName = "Trio Lion";
                    break;
                case "STRAIGHTFLUSH_Lion":
                    RealRunnerName = "Straight Flush Lion";
                    break;
                case "WINNER_Dragon":
                    RealRunnerName = "Winner Dragon";
                    break;
                case "PAIR_Dragon":
                    RealRunnerName = "Pair Dragon";
                    break;
                case "FLUSH_Dragon":
                    RealRunnerName = "Flush Dragon";
                    break;
                case "STRAIGHT_Dragon":
                    RealRunnerName = "Straight Dragon";
                    break;
                case "TRIO_Dragon":
                    RealRunnerName = "Trio Dragon";
                    break;
                case "STRAIGHTFLUSH_Dragon":
                    RealRunnerName = "Straight Flush Dragon";
                    break;
                case "ONE":
                    RealRunnerName = "Card 1";
                    break;
                case "TWO":
                    RealRunnerName = "Card 2";
                    break;
                case "THREE":
                    RealRunnerName = "Card 3";
                    break;
                case "FOUR":
                    RealRunnerName = "Card 4";
                    break;
                case "FIVE":
                    RealRunnerName = "Card 5";
                    break;
                case "SIX":
                    RealRunnerName = "Card 6";
                    break;
                case "SEVEN":
                    RealRunnerName = "Card 7";
                    break;
                case "EIGHT":
                    RealRunnerName = "Card 8";
                    break;
                case "NINE":
                    RealRunnerName = "Card 9";
                    break;
                case "TEN":
                    RealRunnerName = "Card 10";
                    break;
                case "JOKER":
                    RealRunnerName = "Card J";
                    break;
                case "QUEEN":
                    RealRunnerName = "Card Q";
                    break;
                case "KING":
                    RealRunnerName = "Card K";
                    break;
                case "1STBETPLAYERA":
                    RealRunnerName = "1st Bet A";
                    break;
                case "2NDBETPLAYERA":
                    RealRunnerName = "2nd Bet A";
                    break;
                case "1STBETPLAYERB":
                    RealRunnerName = "1st Bet B";
                    break;
                case "2NDBETPLAYERB":
                    RealRunnerName = "2nd Bet B";
                    break;
                case "DIAMOND":
                    RealRunnerName = "Diamond";
                    break;
                case "CLUB":
                    RealRunnerName = "Club";
                    break;
                case "HEART":
                    RealRunnerName = "Heart";
                    break;
                case "SPADE":
                    RealRunnerName = "Spade";
                    break;
                default:
                    RealRunnerName = RunnerName;
                    break;

            }
            return RealRunnerName;
        }
        #endregion

        // Log Method
        private void LogRequestToFile(object requestBody = null)
        {
            try
            {
                var logPath = Path.Combine(Directory.GetCurrentDirectory(), "RequestLog.txt");

                var requestInfo = new StringBuilder();

                requestInfo.AppendLine($"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                requestInfo.AppendLine($"Method: {Request.Method}");
                requestInfo.AppendLine($"Path: {Request.Path}");
                requestInfo.AppendLine($"Query: {Request.QueryString}");

                //foreach (var header in Request.Headers)
                //{
                //    requestInfo.AppendLine($"{header.Key}: {header.Value}");
                //}

                if (requestBody != null)
                {
                    requestInfo.AppendLine("Body:");
                    requestInfo.AppendLine(System.Text.Json.JsonSerializer.Serialize(requestBody));
                }

                requestInfo.AppendLine("--------------------------------------");

                System.IO.File.AppendAllText(logPath, requestInfo.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write request log.");
            }
        }

    }
}

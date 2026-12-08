using BigBossClone.Enums;
using BigBossClone.Models;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class WeatherForecastController : BaseController
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("GetDecryptString")]
        public ActionResult<IEnumerable<string>> GetDecryptString([FromBody] RequestModel requestModel)
        {
            string strDecrypt = ClsCrypto.Decrypt(requestModel.data);

            return new string[] { strDecrypt };
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("GetEncryptData")]
        public IActionResult GetEncryptData([FromBody] JsonElement requestData)
        {
            IActionResult response = Unauthorized();

            try
            {
                // Check request
                if (requestData.ValueKind == JsonValueKind.Undefined ||
                    requestData.ValueKind == JsonValueKind.Null)
                {
                    response = Ok(new
                    {
                        Message = "Request data should not be blank.",
                        Status = ResponseStatus.Failed
                    });

                    return response;
                }

                // Get original JSON string
                string jsonData = requestData.GetRawText();

                // Encrypt JSON
                string encryptedData = ClsCrypto.Encrypt(jsonData);

                // Return encrypted data
                response = Ok(new
                {
                    data = encryptedData,
                    Status = ResponseStatus.Success
                });
            }
            catch (Exception ex)
            {
                response = Ok(new
                {
                    Message = ex.Message,
                    Status = ResponseStatus.Failed
                });
            }

            return response;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("TestingAPI")]
        public ActionResult<IEnumerable<string>> TestingAPI()
        {
            _logger.LogInformation("Some Text");
            LoginModel login = new LoginModel();
            login.UserName = "A413";
            login.Password = "12345";
            login.IpAddress = "01.01.01.01";
            login.UserType = "dl";
            string User = JsonSerializer.Serialize<LoginModel>(login);
            string User1 = ClsCrypto.Encrypt(User);
            string sUser1 = ClsCrypto.Decrypt(User1);

            string sssss = HelperMethods.Decrypt("SoEIfoP8PNk+z6DrjsA9wQ==");

            GetBalanceRequestModel bal = new GetBalanceRequestModel();
            bal.sessionId = "f78aee09-57f5-4258-a57e-ad8c25c608d2";
            string bals = JsonSerializer.Serialize<GetBalanceRequestModel>(bal);
            string Ebals = ClsCrypto.Encrypt(bals);

            GetDataByIdRequestModel sss = new GetDataByIdRequestModel();
            sss.Id = "108";
            string ssss = JsonSerializer.Serialize<GetDataByIdRequestModel>(sss);
            string ESsss = ClsCrypto.Encrypt(ssss);

            GetDataByIdRequestModel sss11 = new GetDataByIdRequestModel();
            sss11.Id = "112";
            string ssss11 = JsonSerializer.Serialize<GetDataByIdRequestModel>(sss11);
            string ESsss11 = ClsCrypto.Encrypt(ssss11);


            BetNowRequestModel bt = new BetNowRequestModel();
            bt.Runner = "R1";
            bt.BetType = "BACK";
            bt.SessionId = "111";
            bt.BidAmount = "200";
            bt.SessionRate = "124";
            bt.Team = "Australia";
            bt.OddsRate = "2.88";
            bt.MatchId = "997";
            bt.MarketType = "ODDS";

            string bts = JsonSerializer.Serialize<BetNowRequestModel>(bt);
            string btes = ClsCrypto.Encrypt(bts);

            BetNowCasinoRequestModel btT = new BetNowCasinoRequestModel();
            btT.Runner = "R1"; 
            btT.BetType = "BACK";
            btT.SessionId = "111";
            btT.BidAmount = "200";
            btT.SessionRate = "124";
            btT.Team = "Player A";
            btT.OddsRate = "2.88";
            btT.RoundId = "9.20221122173290";
            btT.Competition = "ONEDAY";
            string btTs = JsonSerializer.Serialize<BetNowCasinoRequestModel>(btT);
            string btTes = ClsCrypto.Encrypt(btTs);


            GetBetSlipsRequestModel betslip = new GetBetSlipsRequestModel();
            betslip.BetSlips = "11,20,50,100,500,1000";    
            string betslips = JsonSerializer.Serialize<GetBetSlipsRequestModel>(betslip);
            string betslipes = ClsCrypto.Encrypt(betslips);


            GetChangePasswordRequestModel chk = new GetChangePasswordRequestModel();
            chk.SessionId = "e67aea98-e741-4c78-85c1-f467e6d0d9ae";
            chk.OldPassword = "1234";
            chk.NewPassword = "12345";
            string chkpass = JsonSerializer.Serialize<GetChangePasswordRequestModel>(chk);
            string Echkpass = ClsCrypto.Encrypt(chkpass);


            GetOddDataRequestModel ods = new GetOddDataRequestModel();
            ods.MarketId = "1.223071770";
            ods.EventId = "32905875";
            string odss = JsonSerializer.Serialize<GetOddDataRequestModel>(ods);
            string odssE = ClsCrypto.Encrypt(odss);

            GetDataByIdRequestModel Esss = new GetDataByIdRequestModel();
            Esss.Id = "3";
            string Essss = JsonSerializer.Serialize<GetDataByIdRequestModel>(Esss);
            string EESsss = ClsCrypto.Encrypt(Essss);

            GetMSPMDRequestModel Esss1 = new GetMSPMDRequestModel();
            Esss1.MatchId = "1038";
            Esss1.MatchId = "both";
            string Essss1 = JsonSerializer.Serialize<GetMSPMDRequestModel>(Esss1);
            string EESsss1 = ClsCrypto.Encrypt(Essss1);

            GetMSPMDRequestModel Esss11 = new GetMSPMDRequestModel();
            Esss11.MatchId = "1038";
            Esss11.MatchId = "session";
            string Essss11 = JsonSerializer.Serialize<GetMSPMDRequestModel>(Esss11);
            string EESsss11 = ClsCrypto.Encrypt(Essss11);

            GetRecByMatchIdRequestModel Esss2 = new GetRecByMatchIdRequestModel();
            Esss2.MatchId = "6767";
            string Essss2 = JsonSerializer.Serialize<GetRecByMatchIdRequestModel>(Esss2);
            string EESsss2 = ClsCrypto.Encrypt(Essss2);

            GetRecByMatchIdUserIdRequestModel Esss3 = new GetRecByMatchIdUserIdRequestModel();
            Esss3.MatchId = "1038";
            Esss3.UserId = "14";
            string Essss3 = JsonSerializer.Serialize<GetRecByMatchIdUserIdRequestModel>(Esss3);
            string EESsss3 = ClsCrypto.Encrypt(Essss3);

            GetRecByUserTypeRequestModel Esss4 = new GetRecByUserTypeRequestModel();
            Esss4.UserType = "pl";
            string Essss4 = JsonSerializer.Serialize<GetRecByUserTypeRequestModel>(Esss4);
            string EESsss4 = ClsCrypto.Encrypt(Essss4);

            DebitCreditReqModel Esss5 = new DebitCreditReqModel();
            Esss5.UserId = "14";
            Esss5.Collection = "CA1 Cash";
            Esss5.Amount = "1.01";
            Esss5.PaymentType = "PAYMENT - DENA";
            Esss5.Remark = "DENA";
            string Essss5 = JsonSerializer.Serialize<DebitCreditReqModel>(Esss5);
            string EESsss5 = ClsCrypto.Encrypt(Essss5);

            DebitCreditReqModel Esss6 = new DebitCreditReqModel();
            Esss6.UserId = "14";
            Esss6.Collection = "CA1 Cash";
            Esss6.Amount = "1.02";
            Esss6.PaymentType = "PAYMENT - LENA";
            Esss6.Remark = "LENA";
            string Essss6 = JsonSerializer.Serialize<DebitCreditReqModel>(Esss6);
            string EESsss6 = ClsCrypto.Encrypt(Essss6);


            GetSesPreBookRequestModel ses = new GetSesPreBookRequestModel();
            ses.MatchId = "6767";
            ses.SessionId = "0";
            ses.UserId = "0";
            string Dses = JsonSerializer.Serialize<GetSesPreBookRequestModel>(ses);
            string Eses = ClsCrypto.Encrypt(Dses);

            GetSessionByMatchNUserReqModel ses1 = new GetSessionByMatchNUserReqModel();
            ses1.MatchId = "6767";
            ses1.UserId = "0";
            string Dses1 = JsonSerializer.Serialize<GetSessionByMatchNUserReqModel>(ses1);
            string Eses1 = ClsCrypto.Encrypt(Dses1);

            GetSessionByMatchNUserReqModel ses11 = new GetSessionByMatchNUserReqModel();
            ses11.MatchId = "6767";
            ses11.UserId = "14";
            string Dses11 = JsonSerializer.Serialize<GetSessionByMatchNUserReqModel>(ses11);
            string Eses11 = ClsCrypto.Encrypt(Dses11);


            GetDataByIdRequestModel ab = new GetDataByIdRequestModel();
            ab.Id = "1.202694540";
            string Dab = JsonSerializer.Serialize<GetDataByIdRequestModel>(ab);
            string Eab = ClsCrypto.Encrypt(Dab);

            GetDataByIdRequestModel oneab = new GetDataByIdRequestModel();
            oneab.Id = "9.220409194732";
            string oneDab = JsonSerializer.Serialize<GetDataByIdRequestModel>(oneab);
            string oneEab = ClsCrypto.Encrypt(oneDab);

            GetDataByIdRequestModel t20ab = new GetDataByIdRequestModel();
            t20ab.Id = "11.220409195436";
            string t20Dab = JsonSerializer.Serialize<GetDataByIdRequestModel>(t20ab);
            string t20Eab = ClsCrypto.Encrypt(t20Dab);

            GetDataByIdRequestModel testab = new GetDataByIdRequestModel();
            testab.Id = "10.220409194927";
            string testDab = JsonSerializer.Serialize<GetDataByIdRequestModel>(testab);
            string testEab = ClsCrypto.Encrypt(testDab);

            GetDataByIdRequestModel lucky7ab = new GetDataByIdRequestModel();
            lucky7ab.Id = "24.220409195532";
            string lucky7Dab = JsonSerializer.Serialize<GetDataByIdRequestModel>(lucky7ab);
            string lucky7Eab = ClsCrypto.Encrypt(lucky7Dab);

            GetDataByIdRequestModel ab2ab = new GetDataByIdRequestModel();
            ab2ab.Id = "38.220409194946";
            string ab2Dab = JsonSerializer.Serialize<GetDataByIdRequestModel>(ab2ab);
            string ab2Eab = ClsCrypto.Encrypt(ab2Dab);

            GetDataByIdRequestModel resultab = new GetDataByIdRequestModel();
            resultab.Id = "1.223084159";
            string resultDab = JsonSerializer.Serialize<GetDataByIdRequestModel>(resultab);
            string resultEab = ClsCrypto.Encrypt(resultDab);


            GetTeenPattiResultListRequestModel CasinoEsss = new GetTeenPattiResultListRequestModel();
            CasinoEsss.Date = "09-04-2022";
            CasinoEsss.Competition = "OneDay";
            string ECasinoEsss = JsonSerializer.Serialize<GetTeenPattiResultListRequestModel>(CasinoEsss);
            string EECasinoEsss = ClsCrypto.Encrypt(ECasinoEsss);


            GetAccountStatementRequestModel acstat = new GetAccountStatementRequestModel();
            acstat.FromDate = "08/01/2022";
            acstat.ToDate = "09/30/2022";
            acstat.Type = "1";  // 1 All, 2 Deposite Withdraw Report, 3 Game Report
            string sacstat = JsonSerializer.Serialize<GetAccountStatementRequestModel>(acstat);
            string Esacstat = ClsCrypto.Encrypt(sacstat);


            GetBetHistoryRequestModel bethis = new GetBetHistoryRequestModel();
            bethis.SportId = "4";
            bethis.Type = "1";  // 1 for Matched, 2 for Deleted
            bethis.FromDate = "08/01/2022";
            bethis.ToDate = "09/30/2022";
            string sbethis = JsonSerializer.Serialize<GetBetHistoryRequestModel>(bethis);
            string esbethis = ClsCrypto.Encrypt(sbethis);

            GetUnsetteledBetRequestModel unsetbet = new GetUnsetteledBetRequestModel();
            unsetbet.Type = "1";  // 1 for Matched, 2 for Deleted
            unsetbet.FromDate = "08/01/2022";
            unsetbet.ToDate = "09/30/2022";
            string sunsetbet = JsonSerializer.Serialize<GetUnsetteledBetRequestModel>(unsetbet);
            string esunsetbet = ClsCrypto.Encrypt(sunsetbet);


            GetProfitLossRequestModel profitloss = new GetProfitLossRequestModel();
            profitloss.FromDate = "08/01/2022";
            profitloss.ToDate = "09/30/2022";
            string sprofitloss = JsonSerializer.Serialize<GetProfitLossRequestModel>(profitloss);
            string esprofitloss = ClsCrypto.Encrypt(sprofitloss);

            GetAccountStatementRequestModel acstat1 = new GetAccountStatementRequestModel();
            acstat1.FromDate = "01/01/2023";
            acstat1.ToDate = "04/30/2023";
            acstat1.Type = "1";  // 1 All, 2 Deposite Withdraw Report, 3 Game Report
            string sacstat1 = JsonSerializer.Serialize<GetAccountStatementRequestModel>(acstat1);
            string Esacstat1 = ClsCrypto.Encrypt(sacstat1);


            GetMyCommisionRequestModel ac = new GetMyCommisionRequestModel();
            ac.FromDate = "";
            ac.ToDate = "";
            string aUser = JsonSerializer.Serialize<GetMyCommisionRequestModel>(ac);
            string aUser1 = ClsCrypto.Encrypt(aUser);
            string asUser1 = ClsCrypto.Decrypt(aUser1);

            GetCasinoMatchListRequestModel CRM = new GetCasinoMatchListRequestModel();
            CRM.Competition = "t20";
            CRM.Date = "11/30/2022";
            string ObjCRM = JsonSerializer.Serialize<GetCasinoMatchListRequestModel>(CRM);
            string ObjCRM1 = ClsCrypto.Encrypt(ObjCRM);
            string ObjCRM2 = ClsCrypto.Decrypt(aUser1);

            LedgerMatchDetailsRequestModel LMD = new LedgerMatchDetailsRequestModel();
            LMD.MatchId="179";
            string ObjLMD = JsonSerializer.Serialize<LedgerMatchDetailsRequestModel>(LMD);
            string ObjLMD1 = ClsCrypto.Encrypt(ObjLMD);
            string ObjLMD2 = ClsCrypto.Decrypt(ObjLMD1);

            GetUserBetHistoryModel UBH = new GetUserBetHistoryModel();

            UBH.Status = "1";
            UBH.Action = "1";
            UBH.FromDate = "";
            UBH.ToDate = "";
            string aUBH = JsonSerializer.Serialize<GetUserBetHistoryModel>(UBH);
            string aUBH1 = ClsCrypto.Encrypt(aUBH);
            string asUBH1 = ClsCrypto.Decrypt(aUBH1);
            string sUBH = HelperMethods.Decrypt("SoEIfoP8PNk+z6DrjsA9wQ==");

            // Test UserProfitLoss API
            GetUserProfitLossRequestModel UserPF = new GetUserProfitLossRequestModel();
            
            UserPF.FromDate = "05/01/2023";
            UserPF.ToDate = "05/10/2023";
            UserPF.Market = "All";  // 1 for Matched, 2 for Deleted
            string UserPFSR = JsonSerializer.Serialize<GetUserProfitLossRequestModel>(UserPF);
            string UserPFENc = ClsCrypto.Encrypt(UserPFSR);


            // Test UserPassword Change API
            GetChangePasswordRequestModel UserCP = new GetChangePasswordRequestModel();
            UserCP.NewPassword="12345";
            UserCP.OldPassword="1234";
            UserCP.SessionId = "";
            string UserCPSR = JsonSerializer.Serialize<GetChangePasswordRequestModel>(UserCP);
            string UserCPENc = ClsCrypto.Encrypt(UserCPSR);

            // Test CreateUser
            CreateUserRequestModel CreateUser = new CreateUserRequestModel();
            CreateUser.UserName = "";
            CreateUser.Password = "1234";
            CreateUser.Name = "TestClientAPI";
            CreateUser.UserType = "pl";
            CreateUser.Wallet = "0";
            CreateUser.Auth = "";
            CreateUser.MasterId = "9";
            CreateUser.Commission = "50.50";
            CreateUser.Exposure = "0";
            CreateUser.MCO = "3.2";
            CreateUser.SCO = "2.5";
            CreateUser.PCommission = "60.56";
            CreateUser.ShareStatus = "1";

            string CreateUserSR = JsonSerializer.Serialize<CreateUserRequestModel>(CreateUser);
            string CreateUserEnc = ClsCrypto.Encrypt(CreateUserSR);

            // Test UpdateUser
            UpdateUserRequestModal UpdateUser = new UpdateUserRequestModal();
            UpdateUser.Name = "TestClientAPI";
            UpdateUser.Commission = "50.50";
            UpdateUser.MCO = "3.2";
            UpdateUser.SCO = "2.5";
            UpdateUser.Status = "1";
            UpdateUser.PCommission = "60.56";
            UpdateUser.ShareStatus = "1";
            UpdateUser.Casino_Comm = "83.2";
            UpdateUser.Casino_PComm = "84.1";
            UpdateUser.Casino_MCO = "4.2";
            UpdateUser.CasinoPlayStatus = "1";
            UpdateUser.UserId = "1826";

            string UpdateUserSR = JsonSerializer.Serialize<UpdateUserRequestModal>(UpdateUser);
            string UpdateUserEnc = ClsCrypto.Encrypt(UpdateUserSR);

            // Test Update User Status
            UserStatus userStatus = new UserStatus();
            userStatus.UserId.Add("10");
            userStatus.UserId.Add("14");
            userStatus.UserId.Add("1778");

            userStatus.Status = "0";
            string userStatusSR = JsonSerializer.Serialize<UserStatus>(userStatus);
            string userStatusENC = ClsCrypto.Encrypt(userStatusSR);

            UserStatus userStatus1 = new UserStatus();
            userStatus1.UserId.Add("10");
            userStatus1.UserId.Add("14");
            userStatus1.UserId.Add("1778");

            userStatus1.Status = "1";
            string userStatusSR1 = JsonSerializer.Serialize<UserStatus>(userStatus1);
            string userStatusENC1 = ClsCrypto.Encrypt(userStatusSR1);

            // Test SetUserLimit API
            SetUserLimitReqModal UserL = new SetUserLimitReqModal();
            UserL.UserId = "1779";
            UserL.MasterId = "9";
            UserL.LimitAmount = 1.0M;
            UserL.LimitType = "Cash";
            UserL.LimitMode = "Add";

            string UserLSR = JsonSerializer.Serialize<SetUserLimitReqModal>(UserL);
            string UserLENc = ClsCrypto.Encrypt(UserLSR);

            // Test GetDetails By ID
            GetDataByIdRequestModel sss1 = new GetDataByIdRequestModel();
            sss1.Id = "10";
            string ssss1= JsonSerializer.Serialize<GetDataByIdRequestModel>(sss1);
            string ESsss1= ClsCrypto.Encrypt(ssss1);


            GetDashboardDataBySportIdRequestModel ds = new GetDashboardDataBySportIdRequestModel();
            ds.SportId = "4";
            string sds = JsonSerializer.Serialize<GetDashboardDataBySportIdRequestModel>(ds);
            string esds = ClsCrypto.Encrypt(sds);

            // Test GetGameDetails (Inplay / Completed)
            GetGamesRequest GameReq = new GetGamesRequest();
            GameReq.MatchStatus = "InPlay";
            string GameReqDec = JsonSerializer.Serialize<GetGamesRequest>(GameReq);
            string GameReqEnc = ClsCrypto.Encrypt(GameReqDec);


            // Test ClientReport API
            GetClientReportReqModel Obj = new GetClientReportReqModel();
            Obj.UserId = "10";
            Obj.ReportType = "ALL";
            Obj.DateFrom = "2023-12-01";
            Obj.DateTo = "2024-01-31";
            string ObjSR = JsonSerializer.Serialize<GetClientReportReqModel>(Obj);
            string ObjENc = ClsCrypto.Encrypt(ObjSR);


            // Test ClientLReport API
            GetClientLReportReqModel Obj1 = new GetClientLReportReqModel();
            Obj1.UserId = "10";
            Obj1.DateFrom = "2023-01-01";
            Obj1.DateTo = "2024-01-31";
            string Obj1SR = JsonSerializer.Serialize<GetClientLReportReqModel>(Obj1);
            string Obj1ENc = ClsCrypto.Encrypt(Obj1SR);

            // Test /api​/Casino​/GetCasinoBetReport
            
            GetCasinoBetReportReqModel Obj2 = new GetCasinoBetReportReqModel();
            Obj2.UserId = "0";
            Obj2.DateFrom = "2023-10-01";
            Obj2.DateTo = "2023-10-01";
            Obj2.GameType = "ab2";
            string Obj2SR = JsonSerializer.Serialize<GetCasinoBetReportReqModel>(Obj2);
            string Obj2ENc = ClsCrypto.Encrypt(Obj2SR);

            GetCasinoBetReportReqModel Obj3 = new GetCasinoBetReportReqModel();
            Obj3.UserId = "10";
            Obj3.DateFrom = "2023-10-01";
            Obj3.DateTo = "2023-10-01";
            Obj3.GameType = "ab2";
            string Obj3SR = JsonSerializer.Serialize<GetCasinoBetReportReqModel>(Obj3);
            string Obj3ENc = ClsCrypto.Encrypt(Obj3SR);


            // Test ​/api​/Casino​/GetMSPMDCasino_DL
            GetCasinoMSPMDReqModel Obj4 = new GetCasinoMSPMDReqModel();
            Obj4.CDate = "2023-10-04";
            string Obj4SR = JsonSerializer.Serialize<GetCasinoMSPMDReqModel>(Obj4);
            string Obj4ENc = ClsCrypto.Encrypt(Obj4SR);

            // Test ​/api​/Casino​/GetUserListByBetCasino  AND /api​/Casino​/GetCompetitionListByCasino
            GetRecByMatchDateRequestModel Obj5 = new GetRecByMatchDateRequestModel();
            Obj5.MatchDate = "2023-10-04";
            string Obj5SR = JsonSerializer.Serialize<GetRecByMatchDateRequestModel>(Obj5);
            string Obj5ENc = ClsCrypto.Encrypt(Obj5SR);

            // Test /api​/Casino​/GetCasinoBetsNBook
            GetRecByRoundIDRequestModel Obj6 = new GetRecByRoundIDRequestModel();
            Obj6.RoundID = "11.230410132715";
            string Obj6SR = JsonSerializer.Serialize<GetRecByRoundIDRequestModel>(Obj6);
            string Obj6ENc = ClsCrypto.Encrypt(Obj6SR);


            // Test /api​/Master​/SetCollectionDetails
            CollectionInsert Obj7 = new CollectionInsert();
            Obj7.Code = "CA101";
            Obj7.Name = "TestAPI";
            Obj7.Reference = "121";
            Obj7.ContactNo = "9887676554";
            Obj7.AccountNo = "8978655456767";
            Obj7.CollectionType = "BANK";
            string Obj7SR = JsonSerializer.Serialize<CollectionInsert>(Obj7);
            string Obj7ENc = ClsCrypto.Encrypt(Obj7SR);

            
            // Test /api​/Master​/ModifyCollectionDetails
            CollectionUpdate Obj8 = new CollectionUpdate();
            Obj8.CollectionId = "1";
            Obj8.Reference = "123";
            Obj8.ContactNo = "9876543212";
            Obj8.AccountNo = "098978786765456";
            Obj8.CollectionType = "BANK";
            string Obj8SR = JsonSerializer.Serialize<CollectionUpdate>(Obj8);
            string Obj8ENc = ClsCrypto.Encrypt(Obj8SR);


            // Test /api​/Master​/ModifyCollectionStatus
            CollectionStatusUpdate Obj9 = new CollectionStatusUpdate();
            Obj9.CollectionId = "1";
            Obj9.Status = "0";
            string Obj9SR = JsonSerializer.Serialize<CollectionStatusUpdate>(Obj9);
            string Obj9ENc = ClsCrypto.Encrypt(Obj9SR);

            // Test /api​/CommLenDen​/GetCommLenDen_ADM
            GetCommLenDenReqModel ObjCLD = new GetCommLenDenReqModel();
            ObjCLD.Action = "1";
            ObjCLD.MasterId = "28688";
            ObjCLD.ReqUserType ="pl";
            ObjCLD.UserId = "0";
            ObjCLD.SDate = "";
            ObjCLD.EDate = "";
            string ObjCLDSR = JsonSerializer.Serialize<GetCommLenDenReqModel>(ObjCLD);
            string ObjCLDENc = ClsCrypto.Encrypt(ObjCLDSR);



            return new string[] { User1, Ebals, ESsss, Esacstat1, 
                aUser1, ObjCRM1,ObjLMD1, aUBH1, UserPFENc,
                UserCPENc,CreateUserEnc, userStatusENC, UserLENc , ESsss1, esds , GameReqEnc
            };

            
        }

    }
}

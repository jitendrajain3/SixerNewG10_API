using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Messsage { get; set; }
        public string Id { get; set; }
    }

    public class BalanceModel
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Exposure { get; set; }
        public string Wallet { get; set; }
        public string Liability { get; set; }
        public string Limit { get; set; }
        public string Credit { get; set; }
        public string News { get; set; }
    }

    public class ResultData
    {
        public bool Status { get; set; }
        public string Messsage { get; set; }
        public dynamic Result { get; set; }

    }

    public class WalletInfo
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string SessionId { get; set; }
        public bool Status { get; set; }
        public string Exposure { get; set; }
        public string Wallet { get; set; }
        public string Liability { get; set; }
        public string Limit { get; set; }
        public string Credit { get; set; }
        public string News { get; set; }
    }

    public class DashboardData
    {
        public DashboardData()
        {
            SportMathes = new List<SportMatches>();
        }
        public List<SportMatches> SportMathes { get; set; }
    }

    public class SportMatches
    {
        public SportMatches()
        {
            Mathes = new List<DashboardMatches>();
        }
        public string Sport { get; set; }
        public List<DashboardMatches> Mathes { get; set; }
    }

    public class DashboardMatches
    {
        public string MatchID { get; set; }
        public string Sport { get; set; }
        public string SportID { get; set; }
        public string Competition { get; set; }
        public string Match { get; set; }
        public string MarketType { get; set; }
        public string EventId { get; set; }
        public string MarketId { get; set; }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public string OddsStatus { get; set; }
        public string SessionStatus { get; set; }
        public string BookMakerStatus { get; set; }
        public string date { get; set; }
        public string MType { get; set; }
        public string InPlay { get; set; }
        public string TVURL { get; set; }
        public string Back0 { get; set; }
        public string Back1 { get; set; }
        public string Back2 { get; set; }
        public string Lay0 { get; set; }
        public string Lay1 { get; set; }
        public string Lay2 { get; set; }
        public string MatchType { get; set; }
    }

    public class PlayerStatus
    {
        public string SportStatus { get; set; }
        public string MatchStatus { get; set; }
        public string OddsStatus { get; set; }
        public string SessionStatus { get; set; }
        public string BookMakerStatus { get; set; }
        public string MDelay { get; set; }
        public string SDelay { get; set; }
        public string BDelay { get; set; }
        public string TDelay { get; set; }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public string Team3 { get; set; }
        public string MarketId { get; set; }
        public string EventId { get; set; }
        public string SportID { get; set; }
        public string Dates { get; set; }
        public string MarketType { get; set; }
        public string MatchName { get; set; }
        public string TossMinStake { get; set; }
        public string TossMaxStake { get; set; }
        public string TossMaxProfit { get; set; }
        public string OddsMinStake { get; set; }
        public string OddsMaxStake { get; set; }
        public string OddsMaxProfit { get; set; }
        public string BookMinStake { get; set; }
        public string BookMaxStake { get; set; }
        public string BookMaxProfit { get; set; }
        public string SessionMinStake { get; set; }
        public string SessionMaxStake { get; set; }
        public string SessionMaxProfit { get; set; }
        public string Competition { get; set; }
        public string ScoreId { get; set; }
        public string TVURL { get; set; }
        public string MType { get; set; }
        public string BetSlips { get; set; }
        public string OddsMessage { get; set; }
        public string BookMakerMessage { get; set; }
        public string SessionMessage { get; set; }
        public string TossMessage { get; set; }
    }

    public class PlayerCasinoStatus
    {
        public string SportStatus { get; set; }
        public string CDelay { get; set; }
        public string CasinoMinStake { get; set; }
        public string CasinoMaxStake { get; set; }
        public string CasinoMaxProfit { get; set; }
        public string BetSlips { get; set; }
        public string BlockBetting { get; set; }
        public string BlockCasinoBetting { get; set; }
    }

    public class GetMatchStatus
    {
        public string SportStatus { get; set; }
        public string MatchStatus { get; set; }
        public string OddsStatus { get; set; }
        public string SessionStatus { get; set; }
        public string BookMakerStatus { get; set; }
        public string MDelay { get; set; }
        public string SDelay { get; set; }
        public string BDelay { get; set; }
        public string TDelay { get; set; }
        public string MarketId { get; set; }
        public string EventId { get; set; }
        public string MatchName { get; set; }
        public string MType { get; set; }
        public string TossMinStake { get; set; }
        public string TossMaxStake { get; set; }
        public string TossMaxProfit { get; set; }
        public string OddsMinStake { get; set; }
        public string OddsMaxStake { get; set; }
        public string OddsMaxProfit { get; set; }
        public string BookMinStake { get; set; }
        public string BookMaxStake { get; set; }
        public string BookMaxProfit { get; set; }
        public string SessionMinStake { get; set; }
        public string SessionMaxStake { get; set; }
        public string SessionMaxProfit { get; set; }
        public string BlockBetting { get; set; }
    }

    public class GetTossOdds
    {
        public GetTossOdds()
        {
            TossOddsList = new List<TossOdds>();
        }
        public string EventId { get; set; }
        public string MatchId { get; set; }
        public string MatchName { get; set; }
        public string Status { get; set; }
        public List<TossOdds> TossOddsList { get; set; }
    }

    public class TossOdds
    {
        public string TeamName { get; set; }
        public string Name { get; set; }
        public string Runner { get; set; }
        public string BackPrice { get; set; }
        public string BackSize { get; set; }
        public string LayPrice { get; set; }
        public string LaySize { get; set; }
    }

    public class GetActiveSession
    {
        public string ID { get; set; }
        public string Remark { get; set; }
        public string SessionID { get; set; }
        public string MatchID { get; set; }
        public string SessionType { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public string IsActive { get; set; }
        public string PL { get; set; }
        public string RunnerName { get; set; }
        public string Position { get; set; }
    }

    public class GetPlacedBetSession
    {
        public string SessionID { get; set; }
        public string PL { get; set; }
    }


    public class GetActiveSessionList
    {
        public GetActiveSessionList()
        {
            GetActiveSessionData = new List<GetActiveSession>();
            GetPlacedBetSessionData = new List<GetPlacedBetSession>();
        }
        public List<GetActiveSession> GetActiveSessionData { get; set; }
        public List<GetPlacedBetSession> GetPlacedBetSessionData { get; set; }
        public string OddsMessage { get; set; }
        public string BookMakerMessage { get; set; }
        public string SessionMessage { get; set; }
        public string TossMessage { get; set; }
    }
    public class GetTeenPattiBetsRecord
    {
        public GetTeenPattiBetsRecord()
        {
            BetInfo = new List<GetTeenPattiOddsBets>();
        }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
        public List<GetTeenPattiOddsBets> BetInfo { get; set; }
    }

    public class GetTeenPattiOddsBets
    {
        public string SR { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
        public string BetType { get; set; }
        public string BetTypeNew { get; set; }
        public string Rate { get; set; }
        public string NewRate { get; set; }
        public string Dates { get; set; }
        public string Times { get; set; }
    }

    public class AccountStatementReponseModel
    {
        public AccountStatementReponseModel()
        {
            AccountStDetails = new List<AccountStatementDetail>();
        }
        public List<AccountStatementDetail> AccountStDetails { get; set; }
    }

    public class AccountStatementDetail
    {
        public string Date { get; set; }
        public string Credit { get; set; }
        public string Debit { get; set; }
        public string Balance { get; set; }
        public string Remark { get; set; }
        public string TransactionId { get; set; }
    }

    public class AccountDetailsReponseModel
    {
        public AccountDetailsReponseModel()
        {
            AccountDetails = new List<AccountDetails>();
        }
        public List<AccountDetails> AccountDetails { get; set; }
    }

    public class AccountDetails
    {
        public string UserName { get; set; }
        public string Nation { get; set; }
        public string Side { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string WinLoss { get; set; }
        public string PlaceDate { get; set; }
        public string MatchDate { get; set; }
        public string IPAddress { get; set; }
        public string BrowserDetails { get; set; }
    }

    public class BetHistoryReponseModel
    {
        public BetHistoryReponseModel()
        {
            BetHistoryDetail = new List<BetHistoryDetail>();
        }
        public List<BetHistoryDetail> BetHistoryDetail { get; set; }
    }

    public class BetHistoryDetail
    {
        public string EventName { get; set; }
        public string Nation { get; set; }
        public string BetType { get; set; }
        public string UserRate { get; set; }
        public string OddsType { get; set; }
        public string Amount { get; set; }
        public string ProfitLoss { get; set; }
        public string PlaceDate { get; set; }
        public string MatchDate { get; set; }
    }

    public class UnsetteledReponseModel
    {
        public UnsetteledReponseModel()
        {
            UnsetteledDetail = new List<UnsetteledDetail>();
        }
        public List<UnsetteledDetail> UnsetteledDetail { get; set; }
    }

    public class UnsetteledDetail
    {
        public string SRNO { get; set; }
        public string EventName { get; set; }
        public string Nation { get; set; }
        public string EventType { get; set; }
        public string MarketName { get; set; }
        public string Side { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string PlaceDate { get; set; }
        public string MatchDate { get; set; }
    }

    public class ProfitLossReponseModel
    {
        public ProfitLossReponseModel()
        {
            ProfitLossDetail = new List<ProfitLossDetail>();
        }
        public List<ProfitLossDetail> ProfitLossDetail { get; set; }
    }

    public class ProfitLossDetail
    {
        public string EventName { get; set; }
        public string EventType { get; set; }
        public string Description { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string Amount { get; set; }
        public string Balance { get; set; }
        public string Date { get; set; }
    }

    public class TossBetListReponseModel
    {
        public TossBetListReponseModel()
        {
            TossBetListDetail = new List<TossBetListDetail>();
        }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public List<TossBetListDetail> TossBetListDetail { get; set; }
    }

    public class TossBetListDetail
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string Stake { get; set; }
        public string Team { get; set; }
        public string BetType { get; set; }
        public string Date { get; set; }
    }

    public class BetListReponseModel
    {
        public BetListReponseModel()
        {
            BetListDetail = new List<BetListDetail>();
        }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
        public List<BetListDetail> BetListDetail { get; set; }
    }

    public class BetListDetail
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string NewRate { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
        public string Type { get; set; }
        public string BetType { get; set; }
        public string Date { get; set; }
    }

    public class SessionBetListReponseModel
    {
        public SessionBetListReponseModel() 
        {
            SessionBetListDetail = new List<SessionBetListDetail>();
        }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
        public string SessionPM { get; set; }
        public List<SessionBetListDetail> SessionBetListDetail { get; set; }
    }

    public class SessionBetListDetail
    {
        public string SR { get; set; }
        public string Match { get; set; }
        public string Rate { get; set; }
        public string Line { get; set; }
        public string Amount { get; set; }
        public string BetType { get; set; }
        public string ResultScore { get; set; }
        public string Date { get; set; }
    }

    public class CasinoBetListReponseModel
    {
        public CasinoBetListReponseModel()
        {
            CasinoBetListDetail = new List<CasinoBetListDetail>();
            RunnerProfitLoss = new List<RunnerProfitLoss>();
        }
        public List<CasinoBetListDetail> CasinoBetListDetail { get; set; }
        public List<RunnerProfitLoss> RunnerProfitLoss { get; set; }
    }

    public class CasinoBetListDetail
    {
        public string Rate { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
        public string Type { get; set; }
        public string BetType { get; set; }
        public string Date { get; set; }
    }

    public class RunnerProfitLoss
    {
        public string RunnerName { get; set; }
        public string Amount { get; set; }
    }

    public class ScoreReponseModel
    {
        public ScoreReponseModel()
        {
            InningDetails = new List<InningDetail>();
        }
        public string CurrentInningNumber { get; set; }
        public string EventId { get; set; }
        public string MatchTitle { get; set; }
        public string MatchCommentry { get; set; }
        public string LastSixBalls { get; set; }
        public List<InningDetail> InningDetails { get; set; }
    }

    public class InningDetail
    {
        public InningDetail()
        {
            BatsMenList = new List<InningBatsmen>();
        }
        public string TeamName { get; set; }
        public string InningNumber { get; set; }
        public string Runs { get; set; }
        public string Wicket { get; set; }
        public string Over { get; set; }
        public string CurrentRunRate { get; set; }
        public List<InningBatsmen> BatsMenList { get; set; }
    }

    public class InningBatsmen
    {
        public string BatsmanName { get; set; }
        public string Run { get; set; }
        public string Balls { get; set; }
        public string Fours { get; set; }
        public string Sixes { get; set; }
        public string StrikeRate { get; set; }
        public bool Active { get; set; }

    }

    // UserProfile

    public class UserProfileData
    {
        public int RateDifference { get; set; }
        public string ClientName { get; set; }
        public string ClientCode { get; set; }
        public string Chips { get; set; }
        public string ContactNo { get; set; }
        public string DOJ { get; set; }
        public string Address { get; set; }
        public string HelpLineNo { get; set; }
        public string share { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string CasinoShare { get; set; }
        public string CasinoCommission { get; set; }
        public string ShareStatus { get; set; }
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string CompanyShare { get; set; } // use as MasterShare-SelfShare
        public string CommType { get; set; }
        public string UserType { get; set; }
        public string CasinoPlayStatus { get; set; }

    }

    // Account Statement Report

    public class AccountStatementRptDataList
    {
        public AccountStatementRptDataList()
        {
            AccountStatementRptDataLists = new List<AccountStatementRptData>();
        }
        public List<AccountStatementRptData> AccountStatementRptDataLists { get; set; }
    }
    public class AccountStatementRptData
    {
        public string Date { get; set; }
        public string Description { get; set; }
        public string PreBalance { get; set; }
        public string CR { get; set; }
        public string DR { get; set; }
        public string CommPlus { get; set; }
        public string Balance { get; set; }
    }


    // API - UserLedger

    public class UserLedgerDataList
    {
        public UserLedgerDataList()
        {
            UserLedgerDataLists = new List<UserLedgerData>();
        }
        public List<UserLedgerData> UserLedgerDataLists { get; set; }

        public string Total_CR { get; set; }
        public string Total_DR { get; set; }
        public string Total_Balance { get; set; }
    }

    public class UserLedgerData
    {
        public string Description { get; set; }
        public string WonBy { get; set; }
        public string WON { get; set; }
        public string LOST { get; set; }
        public string HISAB { get; set; }
        public string MatchId { get; set; }
        public string SportId { get; set; }
        public string Match { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
    }

    // API - GetLedgerCasinoMatchList
    public class LedgerCasinoMatchDataList
    {
        public LedgerCasinoMatchDataList()
        { 
            LedgerCasinoMatchDatasLists= new List<LedgerCasinoMatchData>(); 
        }
        public List<LedgerCasinoMatchData> LedgerCasinoMatchDatasLists { get; set; }
    }

    public class LedgerCasinoMatchData
    {
        public string Description { get; set; }
        public string WonBy { get; set; }
        public string Won { get; set; }
        public string Lost { get; set; }
        public string MatchId { get; set; }

    }


    // API - GetMyCommision
    public class MyCommisionDataList
    {
        public MyCommisionDataList()
        {
            MyCommisionDataLists = new List<MyCommisionData>();
        }
        public List<MyCommisionData> MyCommisionDataLists { get; set; }
    }
    public class MyCommisionData
    {
        public string Date { get; set; }
        public string MComm { get; set; }
        public string SComm { get; set; }
        public string CComm { get; set; }
        public string TComm { get; set; }
        public string Name { get; set; }

    }

    // API - GetLedgerMatchDetails
    public class LedgerMatchDetailsList
    {
        public LedgerMatchDetailsList()
        {
            BookBetsDataList= new List<BookBetsData>();
            SessionBetsDataList = new List<SessionBetsData>();
            TossBetsDataList = new List<TossBetsData>();
        } 
        
        public decimal MatchPM { get; set; }
        public decimal SessionPlusMinus { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal MobileCharge { get; set; }
        public decimal NetPlusMinus { get; set; }

        public List<BookBetsData> BookBetsDataList { get; set; }
        public List<SessionBetsData> SessionBetsDataList { get; set; }
        public List<TossBetsData> TossBetsDataList { get; set; }

    }
    public class BookBetsData
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string NewRate { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
        public string Type { get; set; }
        public string BetType { get; set; }
        public string Date { get; set; }
        public string Winner { get; set; }
        public string PL { get; set; }
    }

    public class TossBetsData
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string NewRate { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
        public string Type { get; set; }
        public string BetType { get; set; }
        public string Date { get; set; }
        public string Winner { get; set; }
        public string PL { get; set; }
    }

    public class SessionBetsData
    {
        public string SR { get; set; }
        public string Match { get; set; }
        public string Rate { get; set; }
        public string Line { get; set; }
        public string Amount { get; set; }
        public string BetType { get; set; }
        public string ResultScore { get; set; }
        public string Date { get; set; }
        public string PL { get; set; }
    }


    // API - GetLedgerCasinoMatchDetails
    public class CasinoMatchDetailsList
    {
        public CasinoMatchDetailsList()
        {
            CasinoBetsDataLists = new List<CasinoBetsData>();
        }

        public string MatchProfitLoss { get; set; }
        public string TotalCommission { get; set; }
        public string MobileCharge { get; set; }
        public string NetPlusMinus { get; set; }

        public List<CasinoBetsData> CasinoBetsDataLists { get; set; }

    }
    public class CasinoBetsData
    {
        public string Date { get; set; }
        public string MatchID { get; set; }
        public string Type { get; set; }
        public string BetPlaced { get; set; }
        public string Amount { get; set; }
        public string Rate { get; set; }
        public string Result { get; set; }
        public string Mode { get; set; }
        public string WinLoss { get; set; }
        public string PL { get; set; }
    }


    // API - UserBetHistory
    public class MyUserBetHistoryDataList
    {
        public MyUserBetHistoryDataList()
        {
            MyUserBetHistoryDataLists = new List<MyUserBetHistoryData>();
        }

        public List<MyUserBetHistoryData> MyUserBetHistoryDataLists { get; set; }
    }
    public class MyUserBetHistoryData
    {
        public string Client { get; set; }
        public string Description { get; set; }
        public string Selection { get; set; }
        public string Type { get; set; }
        public string odds { get; set; }
        public string Stack { get; set; }
        public string DateCreation { get; set; }
        public string pl { get; set; }
        public string Liability { get; set; }
        public string BetType { get; set; }
        public string Status { get; set; }


    }

    // API - UserLiveBetHistory
    public class MyLiveBetHistoryDataList
    {
        public MyLiveBetHistoryDataList()
        {
            MyLiveBetHistoryDataLists = new List<MyLiveBetHistoryData>();
        }
        public List<MyLiveBetHistoryData> MyLiveBetHistoryDataLists { get; set; }
    }
    public class MyLiveBetHistoryData
    {
        public string Client { get; set; }
        public string Description { get; set; }
        public string Selection { get; set; }
        public string Type { get; set; }
        public string odds { get; set; }
        public string Stack { get; set; }
        public string DateCreation { get; set; }
        public string pl { get; set; }
        public string Liability { get; set; }
        public string BetType { get; set; }
        public string Status { get; set; }


    }

    // API - UserProfitLoss

    public class UserProfitLossDataList
    {
        public UserProfitLossDataList()
        { 
            UserProfitLossDataLists=new List<UserProfitLossData>();
        }
        public List<UserProfitLossData> UserProfitLossDataLists { get; set; }
    }

    public class UserProfitLossData
    {
        public int ID { get; set; }
        public string MatchId { get; set; }
        public string Date { get; set; }
        public string Description { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string Balance { get; set; }
        public string Market { get; set; }
        public string ProfitLoss { get; set; }
        public string Commission { get; set; }
    }

    public class UserProfileDataWithPanelId
    {
        public int RateDifference { get; set; }
        public string ClientName { get; set; }
        public string ClientCode { get; set; }
        public string Chips { get; set; }
        public string ContactNo { get; set; }
        public string DOJ { get; set; }
        public string Address { get; set; }
        public string HelpLineNo { get; set; }
        public string share { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string AppCharge { get; set; }
        public string CasinoShare { get; set; }
        public string CasinoCommission { get; set; }
        public string ShareStatus { get; set; }
        public string UserId { get; set; }

        public string Panel_share { get; set; }
        public string Panel_MCO { get; set; }
        public string Panel_SCO { get; set; }
        public string Panel_AppCharge { get; set; }
        public string Panel_CasinoShare { get; set; }
        public string Panel_CasinoCommission { get; set; }
        public string Panel_ShareStatus { get; set; }
        public string Panel_UserId { get; set; }
        public string CasinoPlayStatus { get; set; }

    }

    // API - Notifications

    public class MatchNotificationDataList
    {
        public MatchNotificationDataList()
        {
            MatchNotificationDataLists = new List<MatchNotificationData>();
        }
        public List<MatchNotificationData> MatchNotificationDataLists { get; set; }
    }
    public class MatchNotificationData
    {
        public string NewsId { get; set; }
        public string MatchId { get; set; }
        public string NewsText { get; set; }
        public string Status { get; set; }
        public string Datetime { get; set; }
    }

    public class NotificationDataList
    {
        public NotificationDataList()
        {
            NotificationDataLists = new List<NotificationData>();
        }
        public List<NotificationData> NotificationDataLists { get; set; }
    }
    public class NotificationData
    {
        public string NewsId { get; set; }
        public string News_type { get; set; }
        public string NewsTxt { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
    }

    // Get Panel User Count List
    public class UserCountList
    {
        public UserCountList()
        {
            UserCountLists = new List<UserCount>();
        }
        public List<UserCount> UserCountLists { get; set; }
    }
    public class UserCount
    {
        public string UserType { get; set; }
        public string NoOfCount { get; set; }
    }

    public class CreateUserResponseModel
    {
        public string Message { get; set; }
        public string UserName { get; set; }
    }
}
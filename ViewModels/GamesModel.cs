using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class GamesModel
    {
    }

    public class GetGamesRequest
    {
        public string MatchStatus { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class MatchDataList
    {
        public MatchDataList()
        {
            MatchData = new List<MatchData>();
        }

        public List<MatchData> MatchData { get; set; }
        public string TotalRecords { get; set; }
        public string Total { get; set; }
        public string TotalCommPlus { get; set; }
        public string TotalCommMinus { get; set; }
    }

    public class MatchData
    {
        public string MatchId { get; set; }
        public string Match { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string MatchType { get; set; }
        public string Declare { get; set; }
        public string Winner { get; set; }
        public string Total { get; set; }
        public string EventId { get; set; }
        public string MarketId { get; set; }
        public string CommPlus { get; set; }
        public string CommMinus { get; set; }
    }

    public class OddsBetRequestModel
    {
        public string MatchId { get; set; }
        public string UserId { get; set; }
    }

    public class OddsBetListReponseModel
    {
        public OddsBetListReponseModel()
        {
            oddsBetsListDetail = new List<OddsBetsListDetail>();
        }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public string Team3 { get; set; }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
        public string SumRunner1 { get; set; }
        public string SumRunner2 { get; set; }
        public string SumRunner3 { get; set; }
        public List<OddsBetsListDetail> oddsBetsListDetail { get; set; }
    }

    public class OddsBetsListDetail
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string Mode { get; set; }
        public string Team { get; set; }
        public string Client { get; set; }
        public string Date { get; set; }
        public string Winner { get; set; }
        public string Status { get; set; }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
    }

    public class SessionBetsNBookList
    {
        public SessionBetsNBookList()
        {
            sessionBetsListDetail = new List<SessionBetsListDetail>();
            sessionBook = new List<PriSession>();
        }
        public string SessionResult { get; set; }
        public string SessionPF { get; set; }
        public List<SessionBetsListDetail> sessionBetsListDetail { get; set; }
        public List<PriSession> sessionBook { get; set; }
        public string SessionTotalAmount { get; set; }
        public string SessionTotalProfitLoss { get; set; }
    }

    public class SessionBetsListDetail
    {
        public string SR { get; set; }
        public string Session { get; set; }
        public string Run { get; set; }
        public string Rate { get; set; }
        public string Mode { get; set; }
        public string Amount { get; set; }
        public string Client { get; set; }
        public string Date { get; set; }
        public string DecResult { get; set; }
        public string Yes { get; set; }
        public string No { get; set; }
        public string Status { get; set; }
        public string ProfitLoss { get; set; }
    }

    public class UserListAllType
    {
        public UserListAllType()
        {
            userList_PL = new List<UserListDetails>();
            userList_DL = new List<UserListDetails>();
            userList_MDL = new List<UserListDetails>();
            userList_ADL = new List<UserListDetails>();
            userList_SBA = new List<UserListDetails>();
            userList_ADM = new List<UserListDetails>();
            userList_OWNER = new List<UserListDetails>();
        }
        public List<UserListDetails> userList_PL { get; set; }
        public List<UserListDetails> userList_DL { get; set; }
        public List<UserListDetails> userList_MDL { get; set; }
        public List<UserListDetails> userList_ADL { get; set; }
        public List<UserListDetails> userList_SBA { get; set; }
        public List<UserListDetails> userList_ADM { get; set; }
        public List<UserListDetails> userList_OWNER { get; set; }
    }
    public class UserList
    {
        public UserList()
        {
            userListDetails = new List<UserListDetails>();
        }
        public List<UserListDetails> userListDetails { get; set; }
    }

    public class UserListDetails
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class SessionList
    {
        public SessionList()
        {
            sessionListDetails = new List<SessionListDetails>();
        }
        public List<SessionListDetails> sessionListDetails { get; set; }
    }

    public class SessionListDetails
    {
        public string SessionName { get; set; }
        public string SessionId { get; set; }
        public string Result { get; set; }
    }


    // API - MatchNSessionBetDetails
    public class MatchNSesionBetList
    {
        public MatchNSesionBetList()
        {
            oddsBetsListDetail = new List<OddsBetsListDetail>();
            sessionBetsListDetail = new List<SessionBetsListDetail>();
        }
        public string MatchProfitLoss { get; set; }
        public string SessionProfitLoss { get; set; }
        public string SessionTotalAmount { get; set; }
        public string SumRunner1 { get; set; }
        public string SumRunner2 { get; set; }
        public string SumRunner3 { get; set; }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public string Team3 { get; set; }
        public string MatchType { get; set; }
        public string MatchStatus { get; set; }
        public List<OddsBetsListDetail> oddsBetsListDetail { get; set; }
        public List<SessionBetsListDetail> sessionBetsListDetail { get; set; }
    }

    public class GetSessionByMatchNUserReqModel
    {
        public string MatchId { get; set; }
        public string UserId { get; set; }
        public string CompletedStatus { get; set; }
    }

    public class SessionListByMNU
    {
        public SessionListByMNU()
        {
            sessionListByMNUDetails = new List<SessionListByMNUDetails>();
        }
        public List<SessionListByMNUDetails> sessionListByMNUDetails { get; set; }
    }

    public class SessionListByMNUDetails
    {
        public string SessionName { get; set; }
        public string SessionId { get; set; }
    }


    // MSPMD Section
    public class GetMSPMDRequestModel
    {
        public string MatchId { get; set; }
        public string RptBy { get; set; }
        public string SessionList { get; set; }
        public string UserList { get; set; }
    }

    public class MSPMDList_SOWNER
    {
        public MSPMDList_SOWNER()
        {
            MSPMD_OWNER = new List<MSPMDList_OWNER>();
            TotalSOWNERSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_OWNER> MSPMD_OWNER { get; set; }
        public MSPMDTotalSum TotalSOWNERSumInfo { get; set; }
        public string SOWNERCode { get; set; }
        public string SOWNERName { get; set; }
    }

    public class MSPMDList_OWNER
    {
        public MSPMDList_OWNER()
        {
            MSPMD_ADM = new List<MSPMDList_ADM>();
            TotalOWNERSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_ADM> MSPMD_ADM { get; set; }
        public MSPMDTotalSum TotalOWNERSumInfo { get; set; }
        public string OWNERCode { get; set; }
        public string OWNERName { get; set; }
    }
    public class MSPMDList_ADM
    {
        public MSPMDList_ADM()
        {
            MSPMD_SBA = new List<MSPMDList_SBA>();
            TotalADMSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_SBA> MSPMD_SBA { get; set; }
        public MSPMDTotalSum TotalADMSumInfo { get; set; }
        public string ADMCode { get; set; }
        public string ADMName { get; set; }
    }

    public class MSPMDList_SBA
    {
        public MSPMDList_SBA()
        {
            MSPMD_ADL = new List<MSPMDList_ADL>();
            TotalSBASumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_ADL> MSPMD_ADL { get; set; }
        public MSPMDTotalSum TotalSBASumInfo { get; set; }
        public string SBACode { get; set; }
        public string SBAName { get; set; }
    }

    public class MSPMDList_ADL
    {
        public MSPMDList_ADL()
        {
            MSPMD_MDL = new List<MSPMDList_MDL>();
            TotalADLSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_MDL> MSPMD_MDL { get; set; }
        public MSPMDTotalSum TotalADLSumInfo { get; set; }
        public string AdminCode { get; set; }
        public string AdminName { get; set; }
    }

    public class MSPMDList_MDL
    {
        public MSPMDList_MDL()
        {
            MSPMD_DL = new List<MSPMDList_DL>();
            TotalMDLSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_DL> MSPMD_DL { get; set; }
        public MSPMDTotalSum TotalMDLSumInfo { get; set; }
        public string SAgentCode { get; set; }
        public string SAgentName { get; set; }
    }

    public class MSPMDList_DL
    {
        public MSPMDList_DL()
        {
            MSPMD_PL = new List<MSPMDList_PL>();
            TotalDLSumInfo = new MSPMDTotalSum();
        }

        public List<MSPMDList_PL> MSPMD_PL { get; set; }
        public MSPMDTotalSum TotalDLSumInfo { get; set; }
        public string AgentCode { get; set; }
        public string AgentName { get; set; }

    }

    public class MSPMDList_PL
    {
        public string ClientName { get; set; }
        public string MatchPF { get; set; }
        public string SessionPF { get; set; }
        public string TossPF { get; set; }
        public string TotalPF { get; set; }

        // DL Section
        public string DLMatchComm { get; set; }
        public string DLSessionComm { get; set; }
        public string DLTossComm { get; set; }
        public string DLTotalComm { get; set; }
        public string DLNetAmount { get; set; }
        public string DLShareAmount { get; set; }
        public string DLFinalAmount { get; set; }

        // MDL Section
        public string MDLMatchComm { get; set; }
        public string MDLSessionComm { get; set; }
        public string MDLTossComm { get; set; }
        public string MDLTotalComm { get; set; }
        public string MDLNetAmount { get; set; }
        public string MDLShareAmount { get; set; }
        public string MDLFinalAmount { get; set; }

        // ADL Section
        public string ADLMatchComm { get; set; }
        public string ADLSessionComm { get; set; }
        public string ADLTossComm { get; set; }
        public string ADLTotalComm { get; set; }
        public string ADLNetAmount { get; set; }
        public string ADLShareAmount { get; set; }
        public string ADLFinalAmount { get; set; }

        // SBA Section
        public string SBAMatchComm { get; set; }
        public string SBASessionComm { get; set; }
        public string SBATossComm { get; set; }
        public string SBATotalComm { get; set; }
        public string SBANetAmount { get; set; }
        public string SBAShareAmount { get; set; }
        public string SBAFinalAmount { get; set; }

        // ADM Section
        public string ADMMatchComm { get; set; }
        public string ADMSessionComm { get; set; }
        public string ADMTossComm { get; set; }
        public string ADMTotalComm { get; set; }
        public string ADMNetAmount { get; set; }
        public string ADMShareAmount { get; set; }
        public string ADMFinalAmount { get; set; }

        // OWNER Section
        public string OWNERMatchComm { get; set; }
        public string OWNERSessionComm { get; set; }
        public string OWNERTossComm { get; set; }
        public string OWNERTotalComm { get; set; }
        public string OWNERNetAmount { get; set; }
        public string OWNERShareAmount { get; set; }
        public string OWNERFinalAmount { get; set; }

        // SOWNER Section
        public string SOWNERMatchComm { get; set; }
        public string SOWNERSessionComm { get; set; }
        public string SOWNERTossComm { get; set; }
        public string SOWNERTotalComm { get; set; }
        public string SOWNERNetAmount { get; set; }
        public string SOWNERShareAmount { get; set; }
        public string SOWNERFinalAmount { get; set; }
    }

    public class MSPMDTotalSum
    {
        // PL Section
        public string TotalMatchPF { get; set; }
        public string TotalSessionPF { get; set; }
        public string TotalTossPF { get; set; }
        public string TotalTotalPF { get; set; }

        // DL Section
        public string TotalDLMatchComm { get; set; }
        public string TotalDLSessionComm { get; set; }
        public string TotalDLTossComm { get; set; }
        public string TotalDLTotalComm { get; set; }
        public string TotalDLNetAmount { get; set; }
        public string TotalDLShareAmount { get; set; }
        public string TotalDLFinalAmount { get; set; }

        // MDL Section
        public string TotalMDLMatchComm { get; set; }
        public string TotalMDLSessionComm { get; set; }
        public string TotalMDLTossComm { get; set; }
        public string TotalMDLTotalComm { get; set; }
        public string TotalMDLNetAmount { get; set; }
        public string TotalMDLShareAmount { get; set; }
        public string TotalMDLFinalAmount { get; set; }

        // ADL Section
        public string TotalADLMatchComm { get; set; }
        public string TotalADLSessionComm { get; set; }
        public string TotalADLTossComm { get; set; }
        public string TotalADLTotalComm { get; set; }
        public string TotalADLNetAmount { get; set; }
        public string TotalADLShareAmount { get; set; }
        public string TotalADLFinalAmount { get; set; }

        // SBA Section
        public string TotalSBAMatchComm { get; set; }
        public string TotalSBASessionComm { get; set; }
        public string TotalSBATossComm { get; set; }
        public string TotalSBATotalComm { get; set; }
        public string TotalSBANetAmount { get; set; }
        public string TotalSBAShareAmount { get; set; }
        public string TotalSBAFinalAmount { get; set; }

        // ADM Section
        public string TotalADMMatchComm { get; set; }
        public string TotalADMSessionComm { get; set; }
        public string TotalADMTossComm { get; set; }
        public string TotalADMTotalComm { get; set; }
        public string TotalADMNetAmount { get; set; }
        public string TotalADMShareAmount { get; set; }
        public string TotalADMFinalAmount { get; set; }

        // OWNER Section
        public string TotalOWNERMatchComm { get; set; }
        public string TotalOWNERSessionComm { get; set; }
        public string TotalOWNERTossComm { get; set; }
        public string TotalOWNERTotalComm { get; set; }
        public string TotalOWNERNetAmount { get; set; }
        public string TotalOWNERShareAmount { get; set; }
        public string TotalOWNERFinalAmount { get; set; }

        // SOWNER Section
        public string TotalSOWNERMatchComm { get; set; }
        public string TotalSOWNERSessionComm { get; set; }
        public string TotalSOWNERTossComm { get; set; }
        public string TotalSOWNERTotalComm { get; set; }
        public string TotalSOWNERNetAmount { get; set; }
        public string TotalSOWNERShareAmount { get; set; }
        public string TotalSOWNERFinalAmount { get; set; }
    }


    // API TossBetNBook
    public class TossBetNBookList
    {
        public TossBetNBookList()
        {
            tossBetsListDetail = new List<TossBetsListDetail>();
        }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string SumRunner1 { get; set; }
        public string SumRunner2 { get; set; }
        public List<TossBetsListDetail> tossBetsListDetail { get; set; }
    }

    public class TossBetsListDetail
    {
        public string SR { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string Mode { get; set; }
        public string Team { get; set; }
        public string Client { get; set; }
        public string Date { get; set; }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
    }


    // API Completed Fancy FROM DL TO ADM

    public class CompletedFancyList
    {
        public CompletedFancyList()
        {
            completedFancyDetails = new List<CompletedFancyDetails>();
        }
        public string Total_CommissionPlus { get; set; }
        public string Total_CommissionMinus { get; set; }
        public string Total_ProfitLoss { get; set; }
        public string Total_Total { get; set; }
        public List<CompletedFancyDetails> completedFancyDetails { get; set; }
    }

    public class CompletedFancyDetails
    {
        public string SessionName { get; set; }
        public string SessionResult { get; set; }
        public string CommissionPlus { get; set; }
        public string CommissionMinus { get; set; }
        public string ProfitLoss { get; set; }
        public string Total { get; set; }
    }


    public class MSPMDNewDataList
    {
        public MSPMDNewDataList()
        {
            mspmdNewData = new List<MSPMDNewData>();
        }
        public List<MSPMDNewData> mspmdNewData { get; set; }

        public string SUM_MatchAmt { get; set; }
        public string SUM_SessAmt { get; set; }
        public string SUM_Total { get; set; }
        public string SUM_MatchComm { get; set; }
        public string SUM_SessComm { get; set; }
        public string SUM_TotalComm { get; set; }
        public string SUM_TotalAmt { get; set; }
        public string SUM_MyShare { get; set; }
        public string SUM_NetPL { get; set; }
    }

    public class MSPMDNewData
    {
        public string UserName { get; set; }
        public string MatchAmt { get; set; }
        public string SessAmt { get; set; }
        public string Total { get; set; }
        public string MatchComm { get; set; }
        public string SessComm { get; set; }
        public string TotalComm { get; set; }
        public string TotalAmt { get; set; }
        public string MyShare { get; set; }
        public string NetPL { get; set; }
    }


    public class RejectedBetsDetaList
    {
        public RejectedBetsDetaList()
        {
            rejectedBetsDetails = new List<RejectedBetsDetails>();
        }
        public List<RejectedBetsDetails> rejectedBetsDetails { get; set; }
    }

    public class RejectedBetsDetails
    {
        public string UserName { get; set; }
        public string RunnerName { get; set; }
        public string BetType { get; set; }
        public string BetPrice { get; set; }
        public string BetAmount { get; set; }
        public string Status { get; set; }
        public string PlaceTime { get; set; }
    }


    public class MatchBetsList
    {
        public MatchBetsList()
        {
            oddsBetsListDetail = new List<OddsBetsListDetail>();
            sessionBetsListDetail = new List<SessionBetsListDetail>();
            tossBetsListDetail = new List<TossBetsListDetail>();
        }
        public List<OddsBetsListDetail> oddsBetsListDetail { get; set; }
        public List<SessionBetsListDetail> sessionBetsListDetail { get; set; }
        public List<TossBetsListDetail> tossBetsListDetail { get; set; }
    }


    public class ComFancyTotaPLList
    {
        public ComFancyTotaPLList()
        {
            comFancyTotalPLDetails = new List<ComFancyTotalPLDetails>();
        }

        public List<ComFancyTotalPLDetails> comFancyTotalPLDetails { get; set; }

    }

    public class ComFancyTotalPLDetails
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserType { get; set; }
        public string PLValue { get; set; }
    }


    public class ClientPLNewDataList
    {
        public ClientPLNewDataList()
        {
            clientPLNewData = new List<ClientPLNewData>();
        }
        public List<ClientPLNewData> clientPLNewData { get; set; }

        public string SUM_MatchAmt { get; set; }
        public string SUM_SessAmt { get; set; }
        public string SUM_TossAmt { get; set; }
        public string SUM_Total { get; set; }
        public string SUM_MatchComm { get; set; }
        public string SUM_SessComm { get; set; }
        public string SUM_TossComm { get; set; }
        public string SUM_TotalComm { get; set; }
        public string SUM_TotalAmt { get; set; }
        public string SUM_MyShare { get; set; }
        public string SUM_NetPL { get; set; }
    }

    public class ClientPLNewData
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserType { get; set; }
        public string MatchAmt { get; set; }
        public string SessAmt { get; set; }
        public string TossAmt { get; set; }
        public string Total { get; set; }
        public string MatchComm { get; set; }
        public string SessComm { get; set; }
        public string TossComm { get; set; }
        public string TotalComm { get; set; }
        public string TotalAmt { get; set; }
        public string MyShare { get; set; }
        public string NetPL { get; set; }
    }
}

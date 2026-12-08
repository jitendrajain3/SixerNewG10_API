using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class RequestModel
    {
        public string data { get; set; }
    }

    public class GetDataByIdRequestModel
    {
        public string Id { get; set; }
    }

    public class GetDashboardDataBySportIdRequestModel
    {
        public string SportId { get; set; }
    }

    public class GetBalanceRequestModel
    {
        public string sessionId { get; set; }
    }

    public class GetRecByMatchIdRequestModel
    {
        public string MatchId { get; set; }
    }

    

    public class GetRecByMatchIdUserIdRequestModel 
    {
        public string MatchId { get; set; }
        public string UserId { get; set; }
    }

    public class GetOddDataRequestModel 
    {
        public string MarketId { get; set; }
        public string EventId { get; set; }
    }

    public class GetChangePasswordRequestModel
    {
        public string SessionId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }

    public class GetBetSlipsRequestModel
    {
        public string BetSlips { get; set; }
    }

    public class BetNowRequestModel
    {
        public string Runner { get; set; }   // Session, R1, R2, R3, Toss
        public string BetType { get; set; }  // YES, NOT, LAY, BACK
        public string SessionId { get; set; }
        public string BidAmount { get; set; }
        public string SessionRate { get; set; }
        public string Team { get; set; }
        public string OddsRate { get; set; }
        public string MatchId { get; set; }
        public string MarketType { get; set; } // ODDS, BOOK
    }

    public class BetNowCasinoRequestModel
    {
        public string Runner { get; set; }   // Session, R1, R2, R3
        public string BetType { get; set; }  // YES, NOT, LAY, BACK
        public string SessionId { get; set; }
        public string BidAmount { get; set; }
        public string SessionRate { get; set; }
        public string Team { get; set; }
        public string OddsRate { get; set; }
        public string RoundId { get; set; }
        public string Competition { get; set; } // ONEDAY, T20, TEST, LUCKY7, AB2
    }

    public class GetSesPreBookRequestModel
    {
        public string MatchId { get; set; }
        public string SessionId { get; set; }
        public string UserId { get; set; }
    }

    public class GetTeenPattiResultListRequestModel
    {
        public string Date { get; set; }
        public string Competition { get; set; }
    }

    public class GetAccountStatementRequestModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Type { get; set; }
    }

    public class GetBetHistoryRequestModel
    {
        public string SportId { get; set; }
        public string Type { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetUnsetteledBetRequestModel
    {
        public string Type { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetProfitLossRequestModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetCasinoBetsListRequestModel
    {
        public string RoundId { get; set; }
        public string Competition { get; set; }
    }

    // API - Account Statement Report
    public class GetAccountStatementRptRequestModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Type { get; set; }
    }

    // API - GetLedgerCasinoMatchList
    public class GetCasinoMatchListRequestModel
    {
        public string Competition { get; set; }
        public string Date { get; set; }
    }

    // API - GetMyCommision
    public class GetMyCommisionRequestModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    // API - GetLedgerMatchDetails
    public class LedgerMatchDetailsRequestModel
    {
        public string MatchId { get; set; }
    }

    // API - GetCasinoMatchDetails
    public class CasinoMatchDetailsRequestModel
    {
        public string MatchId { get; set; }
    }

    // API - UserBetHistory
    public class GetUserBetHistoryModel
    {
        public string Status { get; set; }
        public string Action { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    // API - UserLiveBetHistory
    public class GetLiveBetHistoryModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string GameType { get; set; }
        public string Status { get; set; }
        public string Action { get; set; }
    }

    // API - UserProfitLoss
    public class GetUserProfitLossRequestModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Market { get; set; }
    }

    // API - GetUserListByUserType
    public class GetRecByUserTypeRequestModel
    {
        public string UserType { get; set; }
        // example for Client-pl, Agent-dl, SAgent-mdl,Admin-admin,Sba-sba,ADM-adm
                      
    }

    // Get Request By UserType
    public class GetDataByUserTypeRequestModel
    {
        public string UserType { get; set; }
    }

    public class AllClientLedgerPlusMinusWithPageing
    {
        public string UserType { get; set; }
        public string UserId { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
    }

   
    public class GetDataByUserTypeRequestModelFilter
    {
        public string UserType { get; set; }
        public string itemsPerPage { get; set; }
        public string currentPage { get; set; }
        public string searchString { get; set; }
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }
        public string ParentId { get; set; }
    }


    // Get Request By MasterId
    public class GetDataByMasterIdRequestModel
    {
        public string MasterId { get; set; }
    }

    // API Block Unblock Sports
    public class SetBlockUnblockSportsReqModel
    {
        public string UserId { get; set; }
        public string SportsId { get; set; }
        public string Status { get; set; }
    }

    // API Block Unblock Match
    public class SetBlockUnblockMatchReqModel
    {
        public string UserId { get; set; }
        public string MatchId { get; set; }
        public string Status { get; set; }
    }

    // API - GetUserLedge
    public class GetUserLedgerRequestModel
    {
	        public string SportID { get; set; }
    }

    // API Update User Pass
    public class SetUserPassReqModel
    {
        public string UserId { get; set; }
        public string Password { get; set; }

    }

    // API Master/GetUserStatement
    public class GetUserStatementReqModel
    {
        public string UserId { get; set; }
        public string StatementType { get; set; }

    }

    // API Game/[API_OddsBetsNBook_Filter]


    public class GetOddsBetsNBookFilterReqModel
    {
        public string MatchId { get; set; }
        public string PLId { get; set; }
        public string DLId { get; set; }
        public string MDLId { get; set; }
        public string ADLId { get; set; }
        public string SBAId { get; set; }
        public string ADMId { get; set; }
        public string OwnerId { get; set; }
        public string SOwnerId { get; set; }
    }

    // API Game/GET MSPMDNew

    public class GetMSPMDNewReqModel
    {
        public string MasterId { get; set; }
        public string Matchid { get; set; }
        public string CasinoDate { get; set; }
        public string CasinoType { get; set; }
    }

    public class GetLedgerProfitLossReqModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetUserListByMatchReqModel
    {
        public string MatchId { get; set; }
        public string BetTypes { get; set; }
    }

    public class GetSearchClientReqModel
    {
        public string UserName { get; set; }
    }

    public class GetClientPLRequestModel
    {
        public string UserId { get; set; }
        public string MatchId { get; set; }
    }
}

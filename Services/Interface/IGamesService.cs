using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IGamesService
    {
        DataSet GetGamesDetails(int UserId, string matchStatus, string PageIndex, string PageSize, string FromDate, string ToDate);

        DataSet GetOddsBetsNBook(string MasterId, string MatchId, string UserId);

        DataSet GetOddsBetsNBookFilter(string MasterId, GetOddsBetsNBookFilterReqModel model);

        DataSet GetSessionBets(string MasterId, string MatchId, string SessionId,string UserId);

        DataSet GetSessionBetsNew(string MasterId, string MatchId, string SessionId, string UserId);

        DataSet GetSesPreBookData(int UserId, int MatchId, string SessionId, string Userid);

        Decimal GetprofitUser(string sessionId, long userId, int r, string ClientId);

        DataSet GetMSPMDData(string UserType,int MasterId, string matchId, string RptBy, string SessionList, string UserList);

        DataSet GetUserListByBetOdds(int MasterId, string matchId);

        DataSet GetAllTypeUserListByMatchBetOdds(int MasterId, string matchId);

        DataSet GetUserListByBetSession(int MasterId, string matchId);

        DataSet GetUserListByBetOddsSession(int MasterId, string matchId);

        DataSet GetUserList_MSPMD(int MasterId, string matchId);

        DataSet GetSessionListWithResult(int MasterId, string matchId);

        DataSet GetMatchPL(string matchId, string userId);

        DataSet GetSessionPL(string matchId, string userId, string sessionId);

        DataSet SessionListByMatchNUser(string matchId, string masterId, string userId, string CompletedStatus);

        DataSet GetUserListDS(int MasterId);

        string GetName(string UserId);

        DataSet GetSessionTotalProfit(string MasterId,string matchId, string userId, string sessionId);

        DataSet GetTossBetsNBook(string MasterId, string MatchId, string UserId);

        DataSet GetUserListByBetToss(int MasterId, string matchId);

        DataSet GetCompletedFancy(string MasterId, string MatchId, string UserId);

        DataSet GetCompletedFancyTotalPL(string MasterId, string MatchId, string UserId);

        DataSet GetRejectedBets(string MasterId, GetOddsBetsNBookFilterReqModel model);

        DataSet GetMSPMDNewData(string MasterId, GetMSPMDNewReqModel model);
        
        DataSet GetClientSessionPL(string MasterId, string MatchId);

        DataSet GetClientPL(string MasterId, string MatchId, string UserId);

        DataSet GetUserListByMatch(int PnlUserId, GetUserListByMatchReqModel model);

        DataSet GetMatchBets(string MasterId, string MatchId);

  
    }
}

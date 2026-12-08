using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IAccountDetailService
    {
        DataSet GetAccountStatement(string UserId, string FromDate, string ToDate, string Type);
        DataSet GetAccountStatementDetails(string UserId, string Id, string Type);
        DataSet GetBetHistory(string UserId, string FromDate, string ToDate, string Type, string SportId);
        DataSet GetUnsetteledBet(string UserId, string FromDate, string ToDate, string Type);
        DataSet GetProfitLossReport(string UserId, string FromDate, string ToDate);
        DataSet GetAccountStatementRpt(string UserId, string FromDate, string ToDate, string Type);
        DataSet GetUserLedgerInfoWithSportID(string UserId, string SportID);
        DataSet GetCasinoMatchList(string UserId, string Competition, string Date);
        DataSet GetLedgerMatchDetail(string UserId, string MatchId);
        DataSet GetCasinoMatchDetail(string UserId, string MatchId);
        DataSet GetGetUserProfitLossRpt(string UserId, string FromDate, string ToDate, string Market);
    }
}

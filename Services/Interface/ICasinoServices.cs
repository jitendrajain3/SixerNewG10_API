
using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface ICasinoServices
    {
        DataSet GetCasinoBetReport(string MasterId, GetCasinoBetReportReqModel model);
        DataSet GetUserListByBetCasino(int MasterId, string MatchDate);
        DataSet GetMSPMDCasinoData(string UserType, string MasterId, string cDate, string CompetetionList, string UserList);
        DataSet GetUserListDS(int MasterId);
        string GetName(string UserId);
        DataSet GetCompetitionListByCasino(int MasterId, string matchDate);
        DataSet GetCasinoBetsNBook(string MasterId, string RoundId);
        DataSet GetCasinoList(string MasterId);
        DataSet GetCasinoMasterList();
        DataSet GetCasinoBetsByRoundId(string MasterId, string RoundId);
        DataSet GetInplayCasinoDisplayGamesDetails(string MasterId, string CompetitionName);
        DataSet GetCasinoShowBetsDetails(string MasterId, string RoundId);
        DataSet GetCompletedCasinoList(string MasterId);
        DataSet GetCompletedCasinoShowGamesDetails(string MasterId, string Date, string CompetitionName);
        DataSet GetCompletedCasinoPL(string MasterId, string Date, string CompetitionName, string UserId);
        DataSet GetAllCurrentBets(string MasterId, string SportType, string EventId, string PageIndex, string PageSize, string SearchText);
        DataSet GetLedgerProfitLoss(string MasterId, string FromDate, string ToDate);
        DataSet GetCricketProfitLoss(string MasterId);
        DataSet GetCasinoProfitLoss(string MasterId);
        DataSet SearchClient(string MasterId, string UserName);
    }
}

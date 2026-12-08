using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IPlayerService
    {
        DataSet CheckMatchStatus(int UserId, int MatchId, string MarketId);
        DataSet CheckCasinoStatus(int UserId, string Competition);
        DataSet GetDataForBet(int UserId, int MatchId, string SessionId);
        string SetFancy(BussinessObject obj);
        string CasinoSetFancy(BussinessObject obj);
        string SetToss(TossObject obj);
        string SetTossRunner1(TossObject obj);
        string SetTossRunner2(TossObject obj);
        string OddsRunner1(BussinessObject obj);
        string OddsRunner2(BussinessObject obj);
        string SetRunner1(BussinessObject obj);
        string SetRunner2(BussinessObject obj);
        string SetRunner3(BussinessObject obj);
        string CasinoOddsRunner1(BussinessObject obj);
        string CasinoOddsRunner2(BussinessObject obj);
        DataSet GetSesPreBookData(int UserId, int MatchId, string SessionId);
        DataSet GetCricketTossOdds(string EventId);
        DataSet GetActiveSession(string MarketId, string UserId);
        DataSet GetTeenPattiOddsBets(string UserId, string RoundId);
        string CreateMatch(string EventId, string Competition);
        DataSet GetTossBetList(string UserId, string MatchId);
        DataSet GetOddsBetList(string UserId, string MatchId);
        DataSet GetBookBetList(string UserId, string MatchId);
        DataSet GetSessionBetList(string UserId, string MatchId);
        DataSet GetCasinoBetList(string UserId, string RoundId, string Competition);
    }
}

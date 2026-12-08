using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IUserLoginService
    {
        WalletInfo GetUserByUserId(int UserId);
        string UserLogout(string UserId, string Session);
        string ChangePassword(string UserId, string SessionId, string NewSessionId, string OldPassword, string NewPassword);
        string GetBetSlips(string UserId);
        string SetBetSlips(string UserId, string BetSlips);
        DataSet GetUserProfileInfo(int Userid);
        DataSet GetMyCommisionInfo(string UserId, string FromDate, string Todate);
        DataSet GetUserBetHistoryInfo(string UserId, string Status, string action, string FromDate, string Todate);
        DataSet GetUserExpo(string UserId);
        DataSet GetLiveBetHistoryInfo(string UserId, string FromDate, string Todate, string GameType, string Status, string Action);
        DataSet GetUserProfileInfoWithPanel(int PanelUserId, int MasterId);
        DataSet GetMatchNotification(string MatchId);
        DataSet GetNotification();
        bool CheckParent(string ClientId, string MasterId);
    }
}

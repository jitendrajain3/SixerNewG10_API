using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface ILedgerService
    {
        DataSet GetMyLedger(string UserId,string UserType);

        DataSet AllClientLedger(string UserId, string MasterUserType, string ClientUserType);

        DataSet AllClientLedgerPlusMinus(string MasterId, string UserId, string ClientUserType, string PageIndex, string PageSize);

        DataSet GetClientPlusMinus(string UserId, GetClientLReportReqModel model);
    }
}

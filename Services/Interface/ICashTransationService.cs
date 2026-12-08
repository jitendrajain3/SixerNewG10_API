using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface ICashTransationService
    {
        DataSet GetUserListByUserType(int MasterId, string UserType);

        DataSet DebitCreditEntry_Client(string UserId);

        int InsertDebitCreditEntry(int MasterId,DebitCreditReqModel model);
    }
}

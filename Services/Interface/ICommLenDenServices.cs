using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface ICommLenDenServices
    {
        string SetCommLenDenReset(string MasterId, SetResetCommReqModel ResetModel);
        DataSet GetCommLenDenForALL(string MasteId, GetCommLenDenReqModel model);
        DataSet GetCommLenDen_History(string MasterId, string UserId);


    }
}

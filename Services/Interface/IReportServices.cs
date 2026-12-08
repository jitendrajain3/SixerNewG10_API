using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IReportServices
    {
        DataSet GetClientReport(string MasterId, GetClientReportReqModel model);
        DataSet GetClientLoginReport(string MasterId, GetClientLReportReqModel model);
        DataSet GetSiteBKLink(string PanelId);
    }
}

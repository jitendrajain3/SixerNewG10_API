using BigBossClone.Models;
using BigBossClone.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.Services
{
    public interface IDashboardService
    {
        DataSet GetDashboardByUserId(int UserId, string SportId);
        DataSet GetPanelUserList(int PanelUserId);
    }
}

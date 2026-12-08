using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class AdminBetSession
    {
        public long BetId { get; set; }
        public string SessionId { get; set; }
        public long? UserId { get; set; }
        public int Rate { get; set; }
        public long Line { get; set; }
        public decimal Amount { get; set; }
        public decimal ActAmount { get; set; }
        public decimal MaxLibility { get; set; }
        public string Match { get; set; }
        public string MatchId { get; set; }
        public string BetType { get; set; }
        public DateTime DateCreation { get; set; }
        public string Result { get; set; }
        public bool? Status { get; set; }
    }

    public class AdminBetSessionIdName
    {
        public string SessionId { get; set; }
        public string SessionName { get; set; }
    }

    public class AdminBetSessionNew : AdminBetSession
    {
        public decimal MasterChildShare { get; set; }
    }
}

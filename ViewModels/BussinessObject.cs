using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class BussinessObject
    {
        public int action { get; set; }
        public long UserId { get; set; }
        public string SessionId { get; set; }
        public int Rate { get; set; }
        public int Line { get; set; }
        public string MatchId { get; set; }
        public decimal Amount { get; set; }
        public decimal MaxLiability { get; set; }
        public string BetType { get; set; }
        public string Match { get; set; }
        public string Team { get; set; }
        public float KHAI { get; set; }
        public float LAGAI { get; set; }
        public string Runner { get; set; }
        public string Result { get; set; }
        public string param { get; set; }
        public string MarketType { get; set; }
        public string RoundId { get; set; }
        public string Competition { get; set; }
        public string OddsType { get; set; }
        public string SessionType { get; set; }
        public string SessionName { get; set; }
        public int SessionBetCount { get; set; }
        public DateTime BetPlaceTime { get; set; }
        public DateTime OddsRecheckTime { get; set; }
    }

    public class TossObject
    {
        public long UserId { get; set; }
        public decimal Rate { get; set; }
        public string Team { get; set; }
        public string Runner { get; set; }
        public string MatchId { get; set; }
        public decimal Amount { get; set; }
        public string BetType { get; set; }
        public string Result { get; set; }
        public string Match { get; set; }
        public DateTime BetPlaceTime { get; set; }
        public DateTime OddsRecheckTime { get; set; }
    }
}

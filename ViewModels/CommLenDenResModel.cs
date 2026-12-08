using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class CommLenDenResModel
    {
    }

    public class CommLenDenDetailsList
    {
        public CommLenDenDetailsList()
        {
            commLenDenDetails = new List<CommLenDenDetails>();
        }

        public List<CommLenDenDetails> commLenDenDetails { get; set; }

        public string TotalMCO { get; set; }
        public string TotalSCO { get; set; }
        public string TotalCasinoMCO { get; set; }
        public string TotalComm { get; set; }
        public string TotalMCOP { get; set; }
        public string TotalSCOP { get; set; }
        public string TotalCasinoMCOP { get; set; }
        public string TotalCommP { get; set; }
    }

    public class CommLenDenDetails
    {
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string CasinoMCO { get; set; }
        public string ComTotal { get; set; }
        public string MCOP { get; set; }
        public string SCOP { get; set; }
        public string CasinoMCOP { get; set; }
        public string ComTotalP { get; set; }
        public string Date { get; set; }
        public string Match { get; set; }
    }

    public class CommLenDenHistoryList
    {
        public CommLenDenHistoryList()
        {
            commLenDenHistory = new List<CommLenDenHistory>();
        }
        public List<CommLenDenHistory> commLenDenHistory { get; set; }
    }

    public class CommLenDenHistory
    {
        public string UserId { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string CasinoMCO { get; set; }
        public string MCOP { get; set; }
        public string SCOP { get; set; }
        public string CasinoMCOP { get; set; }
        public string ResetDate { get; set; }
        public string CommMsg { get; set; }
    }

}

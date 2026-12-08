using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class GetCasinoBetReportReqModel
    {
        public string UserId { get; set; }
        public string GameType { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
    }

    public class GetCasinoMSPMDReqModel
    {
        public string CDate { get; set; }
        public string CompetetionList { get; set; }
        public string UserList { get; set; }
    }

    public class GetRecByMatchDateRequestModel
    {
        public string MatchDate { get; set; }
    }

    public class GetRecByRoundIDRequestModel
    {
        public string RoundID { get; set; }
    }

    public class GetRecByCompetitionNameRequestModel
    {
        public string CompetitionName { get; set; }
    }

    public class GetRecByDateAndCompetitionNameRequestModel
    {
        public string Date { get; set; }
        public string CompetitionName { get; set; }
    }

    public class GetRecByDateAndCompAndUserWiseRequestModel
    {
        public string Date { get; set; }
        public string CompetitionName { get; set; }
        public string UserId { get; set; }
    }

    public class GetCurrentBetsRequestModel
    {
        public string SportType { get; set; }
        public string EventId { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
        public string SearchText { get; set; }
    }
}

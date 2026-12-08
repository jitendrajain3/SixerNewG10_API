using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class CasinoDetailsDataList
    {
        public CasinoDetailsDataList()
        {
            casinoDetailsData = new List<CasinoDetailsData>();
        }
        public List<CasinoDetailsData> casinoDetailsData { get; set; }
    }

    public class CasinoDetailsData
    {
        public string SR { get; set; }
        public string Date { get; set; }
        public string GameType { get; set; }
        public string Total { get; set; }
    }

    public class CasinoBetReportList
    {
        public CasinoBetReportList()
        {
            casinoBetReportDetails = new List<CasinoBetReportDetails>();
        }
        public List<CasinoBetReportDetails> casinoBetReportDetails { get; set; }
        public string AmountTotal { get; set; }
        public string ProfitLossTotal { get; set; }
    }

    public class CasinoBetReportDetails
    {
        public string UserName { get; set; }
        public string EventId { get; set; }
        public string Market { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string ProfitLoss { get; set; }
        public string Won { get; set; }
        public string Date { get; set; }
    }

    public class MSPDCasinoDataList
    {
        public MSPDCasinoDataList()
        {
            mSPMDCasinoDetails = new List<MSPMDCasinoDetails>();
        }

        public List<MSPMDCasinoDetails> mSPMDCasinoDetails { get; set; }
    }

    public class MSPMDCasinoDetails
    {
        public string Client { get; set; }
        public string CasinoAmount { get; set; }
        public string ClientComm { get; set; }
        public string FinalAmt { get; set; }
        public string Commission { get; set; }
        public string NetAmount { get; set; }
        public string ShareAmount { get; set; }
        public string FinalAmount { get; set; }
    }


    public class CasinoUserList
    {
        public CasinoUserList()
        {
            casinoUserListDetails = new List<CasinoUserListDetails>();
        }
        public List<CasinoUserListDetails> casinoUserListDetails { get; set; }
    }

    public class CasinoUserListDetails
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
    }

    public class CasinoCompetitionList
    {
        public CasinoCompetitionList()
        {
            casinoCompetitionListDetails = new List<CasinoCompetitionListDetails>();
        }
        public List<CasinoCompetitionListDetails> casinoCompetitionListDetails { get; set; }
    }

    public class CasinoCompetitionListDetails
    {
        public string Competition { get; set; }
    }

    public class CasinoBetList
    {
        public CasinoBetList()
        {
            casinoBetsDetail = new List<CasinoBetsDetail>();
        }
        public string Runner1 { get; set; }
        public string Runner2 { get; set; }
        public string Runner3 { get; set; }
        public List<CasinoBetsDetail> casinoBetsDetail { get; set; }
    }

    public class CasinoBetsDetail
    {
        public string Date { get; set; }
        public string UserName { get; set; }
        public string EventId { get; set; }
        public string Rate { get; set; }
        public string Team { get; set; }
        public string Amount { get; set; }
    }

    public class CasinoGameList
    {
        public CasinoGameList()
        {
            casinoGames = new List<CasinoGames>();
        }
        public List<CasinoGames> casinoGames { get; set; }
    }

    public class CasinoGames
    {
        public string CompetitionName { get; set; }
        public string CompetitionID { get; set; }
    }


    #region MSPMD Casino Section

    public class MSPMDCasinoList_ADM
    {
        public MSPMDCasinoList_ADM()
        {
            MSPMDCasino_SBA = new List<MSPMDCasinoList_SBA>();
        }

        public List<MSPMDCasinoList_SBA> MSPMDCasino_SBA { get; set; }
        public string ADMCode { get; set; }
        public string ADMName { get; set; }

        public string Total_CasinoAmount { get; set; }
        // PL Section
        public string Total_ClientComm { get; set; }
        public string Total_FinalAmt { get; set; }
        // DL Section
        public string Total_Comm_DL { get; set; }
        public string Total_NetAmt_DL { get; set; }
        public string Total_ShareAmt_DL { get; set; }
        public string Total_Final_DL { get; set; }
        // MDL Section
        public string Total_Comm_MDL { get; set; }
        public string Total_NetAmt_MDL { get; set; }
        public string Total_ShareAmt_MDL { get; set; }
        public string Total_Final_MDL { get; set; }
        // ADL Section
        public string Total_Comm_ADL { get; set; }
        public string Total_NetAmt_ADL { get; set; }
        public string Total_ShareAmt_ADL { get; set; }
        public string Total_Final_ADL { get; set; }
        // SBA Section
        public string Total_Comm_SBA { get; set; }
        public string Total_NetAmt_SBA { get; set; }
        public string Total_ShareAmt_SBA { get; set; }
        public string Total_Final_SBA { get; set; }
        public string Total_Comm_ADM { get; set; }
        public string Total_NetAmt_ADM { get; set; }
        public string Total_ShareAmt_ADM { get; set; }
        public string Total_Final_ADM { get; set; }
    }

    public class MSPMDCasinoList_SBA
    {
        public MSPMDCasinoList_SBA()
        {
            MSPMDCasino_ADL = new List<MSPMDCasinoList_ADL>();
        }

        public List<MSPMDCasinoList_ADL> MSPMDCasino_ADL { get; set; }
        public string SBACode { get; set; }
        public string SBAName { get; set; }

        public string Total_CasinoAmount { get; set; }
        // PL Section
        public string Total_ClientComm { get; set; }
        public string Total_FinalAmt { get; set; }
        // DL Section
        public string Total_Comm_DL { get; set; }
        public string Total_NetAmt_DL { get; set; }
        public string Total_ShareAmt_DL { get; set; }
        public string Total_Final_DL { get; set; }
        // MDL Section
        public string Total_Comm_MDL { get; set; }
        public string Total_NetAmt_MDL { get; set; }
        public string Total_ShareAmt_MDL { get; set; }
        public string Total_Final_MDL { get; set; }
        // ADL Section
        public string Total_Comm_ADL { get; set; }
        public string Total_NetAmt_ADL { get; set; }
        public string Total_ShareAmt_ADL { get; set; }
        public string Total_Final_ADL { get; set; }
        // SBA Section
        public string Total_Comm_SBA { get; set; }
        public string Total_NetAmt_SBA { get; set; }
        public string Total_ShareAmt_SBA { get; set; }
        public string Total_Final_SBA { get; set; }

        public string Total_Comm_ADM { get; set; }
        public string Total_NetAmt_ADM { get; set; }
        public string Total_ShareAmt_ADM { get; set; }
        public string Total_Final_ADM { get; set; }
    }

    public class MSPMDCasinoList_ADL
    {
        public MSPMDCasinoList_ADL()
        {
            MSPMDCasino_MDL = new List<MSPMDCasinoList_MDL>();
        }

        public List<MSPMDCasinoList_MDL> MSPMDCasino_MDL { get; set; }
        public string AdminCode { get; set; }
        public string AdminName { get; set; }

        public string Total_CasinoAmount { get; set; }
        // PL Section
        public string Total_ClientComm { get; set; }
        public string Total_FinalAmt { get; set; }
        // DL Section
        public string Total_Comm_DL { get; set; }
        public string Total_NetAmt_DL { get; set; }
        public string Total_ShareAmt_DL { get; set; }
        public string Total_Final_DL { get; set; }
        // MDL Section
        public string Total_Comm_MDL { get; set; }
        public string Total_NetAmt_MDL { get; set; }
        public string Total_ShareAmt_MDL { get; set; }
        public string Total_Final_MDL { get; set; }
        // ADL Section
        public string Total_Comm_ADL { get; set; }
        public string Total_NetAmt_ADL { get; set; }
        public string Total_ShareAmt_ADL { get; set; }
        public string Total_Final_ADL { get; set; }
        // SBA Section
        public string Total_Comm_SBA { get; set; }
        public string Total_NetAmt_SBA { get; set; }
        public string Total_ShareAmt_SBA { get; set; }
        public string Total_Final_SBA { get; set; }
        public string Total_Comm_ADM { get; set; }
        public string Total_NetAmt_ADM { get; set; }
        public string Total_ShareAmt_ADM { get; set; }
        public string Total_Final_ADM { get; set; }
    }

    public class MSPMDCasinoList_MDL
    {
        public MSPMDCasinoList_MDL()
        {
            MSPMDCasino_DL = new List<MSPMDCasinoList_DL>();
        }

        public List<MSPMDCasinoList_DL> MSPMDCasino_DL { get; set; }
        public string SAgentCode { get; set; }
        public string SAgentName { get; set; }

        public string Total_CasinoAmount { get; set; }
        // PL Section
        public string Total_ClientComm { get; set; }
        public string Total_FinalAmt { get; set; }
        // DL Section
        public string Total_Comm_DL { get; set; }
        public string Total_NetAmt_DL { get; set; }
        public string Total_ShareAmt_DL { get; set; }
        public string Total_Final_DL { get; set; }
        // MDL Section
        public string Total_Comm_MDL { get; set; }
        public string Total_NetAmt_MDL { get; set; }
        public string Total_ShareAmt_MDL { get; set; }
        public string Total_Final_MDL { get; set; }
        // ADL Section
        public string Total_Comm_ADL { get; set; }
        public string Total_NetAmt_ADL { get; set; }
        public string Total_ShareAmt_ADL { get; set; }
        public string Total_Final_ADL { get; set; }
        // SBA Section
        public string Total_Comm_SBA { get; set; }
        public string Total_NetAmt_SBA { get; set; }
        public string Total_ShareAmt_SBA { get; set; }
        public string Total_Final_SBA { get; set; }
        public string Total_Comm_ADM { get; set; }
        public string Total_NetAmt_ADM { get; set; }
        public string Total_ShareAmt_ADM { get; set; }
        public string Total_Final_ADM { get; set; }
    }

    public class MSPMDCasinoList_DL
    {
        public MSPMDCasinoList_DL()
        {
            MSPMDCasino_PL = new List<MSPMDCasinoList_PL>();
        }

        public List<MSPMDCasinoList_PL> MSPMDCasino_PL { get; set; }
        public string AgentCode { get; set; }
        public string AgentName { get; set; }

        public string Total_CasinoAmount { get; set; }
        // PL Section
        public string Total_ClientComm { get; set; }
        public string Total_FinalAmt { get; set; }
        // DL Section
        public string Total_Comm_DL { get; set; }
        public string Total_NetAmt_DL { get; set; }
        public string Total_ShareAmt_DL { get; set; }
        public string Total_Final_DL { get; set; }
        // MDL Section
        public string Total_Comm_MDL { get; set; }
        public string Total_NetAmt_MDL { get; set; }
        public string Total_ShareAmt_MDL { get; set; }
        public string Total_Final_MDL { get; set; }
        // ADL Section
        public string Total_Comm_ADL { get; set; }
        public string Total_NetAmt_ADL { get; set; }
        public string Total_ShareAmt_ADL { get; set; }
        public string Total_Final_ADL { get; set; }
        // SBA Section
        public string Total_Comm_SBA { get; set; }
        public string Total_NetAmt_SBA { get; set; }
        public string Total_ShareAmt_SBA { get; set; }
        public string Total_Final_SBA { get; set; }
        // ADM Section
        public string Total_Comm_ADM { get; set; }
        public string Total_NetAmt_ADM { get; set; }
        public string Total_ShareAmt_ADM { get; set; }
        public string Total_Final_ADM { get; set; }
    }

    public class MSPMDCasinoList_PL
    {
        public string Client { get; set; }
        public string CasinoAmount { get; set; }

        // PL Section
        public string ClientComm { get; set; }
        public string FinalAmt { get; set; }

        // DL Section
        public string Comm_DL { get; set; }
        public string NetAmt_DL { get; set; }
        public string ShareAmt_DL { get; set; }
        public string Final_DL { get; set; }

        // MDL Section
        public string Comm_MDL { get; set; }
        public string NetAmt_MDL { get; set; }
        public string ShareAmt_MDL { get; set; }
        public string Final_MDL { get; set; }

        // ADL Section
        public string Comm_ADL { get; set; }
        public string NetAmt_ADL { get; set; }
        public string ShareAmt_ADL { get; set; }
        public string Final_ADL { get; set; }

        // SBA
        public string Comm_SBA { get; set; }
        public string NetAmt_SBA { get; set; }
        public string ShareAmt_SBA { get; set; }
        public string Final_SBA { get; set; }

        // ADM Section
        public string Comm_ADM { get; set; }
        public string NetAmt_ADM { get; set; }
        public string ShareAmt_ADM { get; set; }
        public string Final_ADM { get; set; }
    }

    #endregion


    public class CasinoBetListForMaster
    {
        public CasinoBetListForMaster()
        {
            casinoBetsDetail = new List<CasinoBetsDetailForMaster>();
        }
        public List<CasinoBetsDetailForMaster> casinoBetsDetail { get; set; }
    }

    public class CasinoBetsDetailForMaster
    {
        public string UserName { get; set; }
        public string RunnerName { get; set; }
        public string BetPrice { get; set; }
        public string BetValue { get; set; }
        public string BetAmount { get; set; }
        public string PlaceTime { get; set; }
    }

    public class InplayCasinoDisplayGamesData
    {
        public InplayCasinoDisplayGamesData()
        {
            inplayCasinoDisplayGamesDetails = new List<InplayCasinoDisplayGamesDetails>();
        }
        public List<InplayCasinoDisplayGamesDetails> inplayCasinoDisplayGamesDetails { get; set; }
        public string TotalPL { get; set; }
    }

    public class InplayCasinoDisplayGamesDetails
    {
        public string SNo { get; set; }
        public string EventId { get; set; }
        public string OpenDate { get; set; }
        public string Winner { get; set; }
        public string PL { get; set; }
    }

    public class InplayCasinoShowBetsData
    {
        public InplayCasinoShowBetsData()
        {
            inplayCasinoShowBetsDetails = new List<InplayCasinoShowBetsDetails>();
        }
        public List<InplayCasinoShowBetsDetails> inplayCasinoShowBetsDetails { get; set; }
        public string RoundId { get; set; }
    }

    public class InplayCasinoShowBetsDetails
    {
        public string Name { get; set; }
        public string UserName { get; set; }
        public string RunnerName { get; set; }
        public string BetPrice { get; set; }
        public string BetValue { get; set; }
        public string BetAmount { get; set; }
        public string Status { get; set; }
        public string PlaceTime { get; set; }
        public string Profit { get; set; }
        public string Loss { get; set; }
    }

    public class CompletedCasinoList
    {
        public CompletedCasinoList()
        {
            completedCasinoDetails = new List<CompletedCasinoDetails>();
        }
        public List<CompletedCasinoDetails> completedCasinoDetails { get; set; }
        public string TotalPL { get; set; }
    }

    public class CompletedCasinoDetails
    {
        public string Date { get; set; }
        public string CompetitionName { get; set; }
        public string PL { get; set; }
    }

    public class CompletedCasinoShowGamesData
    {
        public CompletedCasinoShowGamesData()
        {
            completedCasinoShowGamesDetails = new List<CompletedCasinoShowGamesDetails>();
        }
        public List<CompletedCasinoShowGamesDetails> completedCasinoShowGamesDetails { get; set; }
        public string TotalPL { get; set; }
    }

    public class CompletedCasinoShowGamesDetails
    {
        public string SNo { get; set; }
        public string EventId { get; set; }
        public string OpenDate { get; set; }
        public string Winner { get; set; }
        public string PL { get; set; }
    }

    public class CompletedCasinoPLData
    {
        public CompletedCasinoPLData()
        {
            completedCasinoPLDetails = new List<CompletedCasinoPLDetails>();
        }
        public List<CompletedCasinoPLDetails> completedCasinoPLDetails { get; set; }
    }

    public class CompletedCasinoPLDetails
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserType { get; set; }
        public string CasinoAmount { get; set; }
        public string Total { get; set; }
        public string CasinoComm { get; set; }
        public string TotalComm { get; set; }
        public string TotalAmount { get; set; }
        public string MyShare { get; set; }
        public string NetPL { get; set; }
    }

    public class AllCurrentBetsList
    {
        public AllCurrentBetsList()
        {
            allCurrentBetsDetails = new List<AllCurrentBetsDetails>();
        }
        public List<AllCurrentBetsDetails> allCurrentBetsDetails { get; set; }
        public string TotalRecord { get; set; }
    }

    public class AllCurrentBetsDetails
    {
        public string EventType { get; set; }
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string UserName { get; set; }
        public string RunnerName { get; set; }
        public string BetType { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string PlaceTime { get; set; }
    }
}

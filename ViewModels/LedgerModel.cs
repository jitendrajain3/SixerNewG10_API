using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
      
    public class DLMyLederList
    {
        public DLMyLederList()
        {
            DLMyLederLists = new List<DLMyLederData>();
        }
        public List<DLMyLederData> DLMyLederLists { get; set; }
        public string RecordCount { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string BALANCE { get; set; }
    }

    public class DLMyLederData
    {
        public string Date { get; set; }
        public string Remark { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string BALANCE { get; set; }
        public string Description { get; set; }
        
    }

    public class DLAllClientLedgerList
    {
        public DLAllClientLedgerList()
        {
            DLAllClientLedgerListsPlus = new List<DLAllClientLedgerData>();
            DLAllClientLedgerListsMinus = new List<DLAllClientLedgerData>();
        }
        public List<DLAllClientLedgerData> DLAllClientLedgerListsPlus { get; set; }
        public List<DLAllClientLedgerData> DLAllClientLedgerListsMinus { get; set; }

    }

    public class DLAllClientLedgerPlusMinusListWithPaging
    {
        public DLAllClientLedgerPlusMinusListWithPaging()
        {
            DLAllClientLedgerLists = new List<DLAllClientLedgerData>();
        }
        public List<DLAllClientLedgerData> DLAllClientLedgerLists { get; set; }

        public string TotalRecords { get; set; }
        public string TotalOpenBalance { get; set; }
        public string TotalCurrBalance { get; set; }
        public string TotalClosingBalance { get; set; }

    }

    
    public class DLAllClientLedgerData
    {
        public string Username { get; set; }
        public string Phoneno { get; set; }
        public string PreviousBal { get; set; }
        public string FINALAMOUNT { get; set; }
        public string ClosingBal { get; set; }


    }


    public class AllClientLedgerPlusMinusListWithPaging
    {
        public AllClientLedgerPlusMinusListWithPaging()
        {
            AllClientLedgerDataPlus = new List<AllClientLedgerData>();
            AllClientLedgerDataMinus = new List<AllClientLedgerData>();
        }
        public List<AllClientLedgerData> AllClientLedgerDataPlus { get; set; }
        public List<AllClientLedgerData> AllClientLedgerDataMinus { get; set; }

        public string TotalPlus { get; set; }
        public string TotalMinus { get; set; }

    }


    public class AllClientLedgerData
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserType { get; set; }
        public string PL { get; set; }
    }




    public class ClientPlusMinusList
    {
        public ClientPlusMinusList()
        {
            clientPlusMinusDetails = new List<ClientPlusMinusDetails>();
        }
        public List<ClientPlusMinusDetails> clientPlusMinusDetails { get; set; }

    }

    public class ClientPlusMinusDetails
    {
        public string Date { get; set; }
        public string MatchName { get; set; }
        public string MPF { get; set; }
        public string SPF { get; set; }
        public string Total { get; set; }
        public string SessionMPF { get; set; }
        public string SessionSPF { get; set; }
        public string SessionTotal { get; set; }
        public string Mob { get; set; }
        public string Final { get; set; }
        public string Balance { get; set; }

    }



}

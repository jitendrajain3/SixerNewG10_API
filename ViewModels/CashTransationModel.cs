using System.Collections.Generic;

namespace BigBossClone.ViewModels
{

    public class DLCLientList
    {
        public DLCLientList()
        {
            DLCLientLists = new List<DLCLientListData>();
        }
        public List<DLCLientListData> DLCLientLists { get; set; }

    }

    public class DLCLientListData
    {
        public string Username { get; set; }
        public string userid { get; set; }

    }


    public class DebitCreditplList
    {
        public DebitCreditplList()
        {
            DebitCreditplLists = new List<DebitCreditplData>();
        }
        public List<DebitCreditplData> DebitCreditplLists { get; set; }
        public string RecordCount { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string BALANCE { get; set; }

    }

    public class DebitCreditplData
    {
        public string Date { get; set; }
        public string Description { get; set; }
        public string DR { get; set; }
        public string CR { get; set; }
        public string Balance { get; set; }
        public string PaymentType { get; set; }
        public string Remark { get; set; }
        public string DoneBy { get; set; }

    }
    public class DebitCreditReqModel
    {
        public string UserId { get; set; }
        public string Collection { get; set; }
        public string Amount { get; set; }
        public string PaymentType { get; set; }
        public string Remark { get; set; }
    }


}

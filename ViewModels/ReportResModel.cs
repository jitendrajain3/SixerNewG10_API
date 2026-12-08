
using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class ReportResModel
    {
    }

    public class ClientReportList
    {
        public ClientReportList()
        {
            clientReportDetails = new List<ClientReportDetails>();
        }
        public List<ClientReportDetails> clientReportDetails { get; set; }

        public string TotalRecords { get; set; }
    }

    public class ClientReportDetails
    {
        public string UserName { get; set; }
        public string Type { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string UpdatedBy { get; set; }
        public string Date { get; set; }
        public string UserIP { get; set; }
    }

    public class ClientLoginReportList 
    {
        public ClientLoginReportList()
        {
            clientLoginReportDetails = new List<ClientLoginReportDetails>();
        }
        public List<ClientLoginReportDetails> clientLoginReportDetails { get; set; }
    }

    public class ClientLoginReportDetails
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string IPAddress { get; set; }
        public string Date { get; set; }
        public string LastActivity { get; set; }
    }
}

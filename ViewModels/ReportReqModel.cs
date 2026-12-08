using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class ReportReqModel
    {

    }

    public class GetClientReportReqModel
    {
        public string UserId { get; set; }
        public string ReportType { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string UserType { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
    }

    public class GetClientLReportReqModel
    {
        public string UserId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string UserType { get; set; }
    }



}

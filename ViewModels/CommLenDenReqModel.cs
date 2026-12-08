using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class CommLenDenReqModel  {}

    public class SetResetCommReqModel
    {
        public string MasterId { get; set; }
        public string ReqUserType { get; set; }
        public string UserId { get; set; }
    }

    public class GetCommLenDenReqModel
    {
        public string Action { get; set; }
        public string MasterId { get; set; }
        public string ReqUserType { get; set; }
        public string UserId { get; set; }
        public string SDate { get; set; }
        public string EDate { get; set; }
    }

    public class GetCommLenDenHistoryReqModel
    {
        public string UserId { get; set; }
    }

    public class GetCommLenDenDetailsReqModel
    {
        public string UserId { get; set; }
        public string UserType { get; set; }
    }
}

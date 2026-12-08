using BigBossClone.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class BaseModel
    {
        public BaseModel()
        {
            Status = ResponseStatus.Success;
            Message = ResponseStatus.Success.ToString();
            ErrorDescription = string.Empty;
        }

        public ResponseStatus Status { get; set; }
        public string ErrorDescription { get; set; }
        public string Message { get; set; }
    }

    public class PriSession
    {
        public string session { get; set; }
        public string id { get; set; }
        public List<stack> list { get; set; } 
    }

    public class stack
    {
        public int Rate { get; set; }
        public decimal Stake { get; set; }
    }
}

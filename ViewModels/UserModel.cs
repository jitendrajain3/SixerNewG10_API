using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class UserModel : BaseModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string UserType { get; set; }
        public string SessionId { get; set; }
    }

    public class UserBasiInformationModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string UserType { get; set; }
        public string PhoneNo { get; set; }
        public string EmailId { get; set; }
        public string LastLoginTime { get; set; }
        public string IPAddress { get; set; }
        public string BrouserIn { get; set; }
    }
}

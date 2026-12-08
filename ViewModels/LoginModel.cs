using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    public class LoginModel
    {
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        public string IpAddress { get; set; }
        public string UserType { get; set; }
    }

    public class IpDetails
    {
        public string geoplugin_city { get; set; }
        public string geoplugin_region { get; set; }
        public string geoplugin_countryName { get; set; }
        public string geoplugin_request { get; set; }
    }
}

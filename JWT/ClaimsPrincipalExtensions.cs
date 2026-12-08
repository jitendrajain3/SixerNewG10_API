using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BigBossClone.JWT
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserIdOfLoginUser(this ClaimsPrincipal principal)
        {
            try
            {
                var claim = principal.Claims.ToList()[0];
                 return claim == null ? string.Empty : Convert.ToString(claim.Value);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string GetUserNameOfLoginUser(this ClaimsPrincipal principal)
        {
            try
            {
                var claim = principal.Claims.ToList()[1];
                return claim == null ? string.Empty : Convert.ToString(claim.Value);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string GetUserTypeOfLoginUser(this ClaimsPrincipal principal)
        {
            try
            {
                var claim = principal.Claims.ToList()[2];
                return claim == null ? string.Empty : Convert.ToString(claim.Value);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string GetIdOfLoginUser(this ClaimsPrincipal principal)
        {
            try
            {
                var claim = principal.Claims.ToList()[3];
                return claim == null ? string.Empty : Convert.ToString(claim.Value);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

    }
}

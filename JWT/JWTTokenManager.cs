using BigBossClone.Models;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BigBossClone.JWT
{
    public class JWTTokenManager
    {
        public static string GenerateJSONWebToken(UserModel userInfo)
        {
            string key = "Thisismysecretkey_21071993"; //Secret key which will be used later during validation    
            var issuer = "https://localhost:44371";  //normally this will be your site URL    

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            string Id = userInfo.UserId;
            string userId = userInfo.UserId;
            string userName = userInfo.UserName;
            string userType = userInfo.UserType;

            var claims = new[]
           {
                 new Claim(JwtRegisteredClaimNames.NameId,userId),
                 new Claim(JwtRegisteredClaimNames.GivenName,userName),
                 new Claim(JwtRegisteredClaimNames.Typ,userType),
                 new Claim(JwtRegisteredClaimNames.Sid,Id),
                 new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
             };

            var token = new JwtSecurityToken(issuer,
              issuer,
              claims,
            //  expires: DateTime.Now.AddMinutes(1440),   // 120 se 1440 kiya on 03-08-2026 By Brj Sir / Tp Bhaiya
              expires: DateTime.UtcNow.AddHours(24),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}

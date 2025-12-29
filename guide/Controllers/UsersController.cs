using System;
using System.Buffers;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using guide.BLL.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;

namespace guide.Controllers
{
    [ApiController]
    [Route("auth")]
    public class UsersController : ControllerBase
    {
        [HttpPost("token")]
        public async Task<IActionResult> Token(AuthDTO authData)
        {
            var fullData = BLL.UserManager.Instance.CheckAuthData(authData);
            if (fullData == null)
            {
                Response.StatusCode = 418;
                return new EmptyResult();
                // Implement progressive delays or other brute-force protection here.
                // For example, a simple delay:
                // await Task.Delay(1000); // 1 second delay for failed attempts
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, fullData.Login),
                new Claim(ClaimsIdentity.DefaultRoleClaimType, fullData.Role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType,
                ClaimsIdentity.DefaultRoleClaimType);

            var now = DateTime.UtcNow;
            var jwt = new JwtSecurityToken(
                issuer: AuthOptions.ISSUER,
                audience: AuthOptions.AUDIENCE,
                notBefore: now,
                claims: claimsIdentity.Claims,
                expires: now.Add(TimeSpan.FromMinutes(AuthOptions.LIFETIME)),
                signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(),
                    SecurityAlgorithms.HmacSha256)
            );
            
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            var response = new
            {
                access_token = encodedJwt,
                username = fullData.Login,
                role = fullData.Role
            };

            return Ok(response);
        }


        [HttpPut("register")]
        public IActionResult RegisterUser(AuthDTO registerData)
        {
            try
            {
                BLL.UserManager.Instance.Register(registerData);
                return Ok(new {Message="You have successfully registered."});
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Ok(new {Message = e.Message});
            }
        }
        
        
                
    }
}
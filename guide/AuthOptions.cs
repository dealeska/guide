using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace guide
{
    public class AuthOptions
    {
        public const string ISSUER = "GuideAuthServer";
        public const string AUDIENCE = "GuideAuthClient"; 
        const string KEY = "thisKeyisnotsupersecret"; 
        public const int LIFETIME = 60;
        
        public static SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.ASCII.GetBytes(KEY));
        }
    }
}
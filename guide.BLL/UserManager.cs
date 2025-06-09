using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using guide.BLL.ModelsDTO;
using guide.DAL;
using guide.DAL.entities;

namespace guide.BLL
{
    public class UserManager
    {
        private static UserManager _instance;
        private static readonly Mutex Mutex = new Mutex();
        public static UserManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    Mutex.WaitOne();
                    _instance = new UserManager();
                    Mutex.ReleaseMutex();
                }

                return _instance;
            }
        }
        
        public AuthDTO CheckAuthData(AuthDTO inputDto)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == inputDto.Login);
            if (user == null)
                return null;

            string passwordString;
            byte[] salt = Encoding.Unicode.GetBytes(user.Salt);
            using (var deriveBytes = new Rfc2898DeriveBytes(inputDto.Password, salt))
            {
                byte[] key = deriveBytes.GetBytes(inputDto.Password.Length * 2);
                passwordString = Encoding.Unicode.GetString(key, 0, inputDto.Password.Length * 2);
            }

            if (passwordString != user.Password)
                return null;
            
            inputDto.Role = user.Role;
            return inputDto;
        }

        public void Register(AuthDTO authData)
        {
            using var context = new ApplicationContext();
            if (context.Users.FirstOrDefault(u => u.Username == authData.Login) != null)
                throw new Exception("This login is busy.");
            
            string passwordString;
            string saltString;
            using (var deriveBytes = new Rfc2898DeriveBytes(authData.Password, 16))
            {
                byte[] salt = deriveBytes.Salt;
                byte[] key = deriveBytes.GetBytes(authData.Password.Length * 2);
                passwordString = Encoding.Unicode.GetString(key, 0, authData.Password.Length * 2);
                saltString = Encoding.Unicode.GetString(salt, 0, salt.Length);
            }
            
            var user = new User()
            {
                Username = authData.Login, Password = passwordString, Role = "user", Salt = saltString
            };
            context.Users.Add(user);
            context.SaveChanges();
        }

        public long? GetUserId(string login)
        {
            using var context = new ApplicationContext();
            return context.Users.FirstOrDefault(u => u.Username == login)?.Id;
        }


        public bool IsUserSubscribed(string username, long courseId)
        {
            using var context = new ApplicationContext();
            var userId = context.Users.FirstOrDefault(u => u.Username == username)?.Id;
            return context.Marks.Find(userId, courseId) != null;
        }
        
        
        public bool IsUserVoted(string username, long courseId)
        {
            using var context = new ApplicationContext();
            var userId = context.Users.FirstOrDefault(u => u.Username == username)?.Id;
            return context.Marks.Find(userId, courseId)?.Value != null;
        }
    }
}
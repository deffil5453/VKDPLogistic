using System;
using System.Collections.Generic;
using System.Text;
using VKDPLogistic.Data;
using VKDPLogistic.Models;

namespace VKDPLogistic.Services
{
    public class AuthService
    {
        private ProgramDbContext context;

        public AuthService()
        {
            context = new ProgramDbContext();
        }

        public User Authenticate(string login, string password)
        {
            User foundUser = null;

            // ✅ Поиск без LINQ-лямбд, через явный перебор
            foreach (User u in context.Users)
            {
                if (u.Login == login && u.PasswordHash == password && u.IsActive == true)
                {
                    foundUser = u;
                    break;
                }
            }

            // ✅ Загрузка роли вручную
            if (foundUser != null)
            {
                foreach (Role r in context.Roles)
                {
                    if (r.IdentificationNumber == foundUser.RoleIdentificationNumber)
                    {
                        foundUser.Role = r;
                        break;
                    }
                }
            }

            return foundUser;
        }
    }
}

using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
    public interface IUserRepository
    {
        Task<UserModel> Login(UserModel ucm);
        Task<bool> CheckStaleSession(int userid);
        Task<bool> CheckCurrentPassword(ChangePasswordModel pass, string ennpass);
        Task<string> SaveNewPassword(ChangePasswordModel pass);
    }
}

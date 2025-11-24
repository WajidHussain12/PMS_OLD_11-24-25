using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessLogic
{
    public interface ILoginLogic
    {
        Task<UserModel> Login(UserModel user);
        Task<bool> CheckCurrentPassword(ChangePasswordModel pass, string ennpass);
        Task<string> SaveNewPassword(ChangePasswordModel pass);
    }
}

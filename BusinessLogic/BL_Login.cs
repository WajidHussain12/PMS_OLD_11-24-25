using DataRepository;
using IBusinessLogic;
using IDataRepository;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BL_Login : ILoginLogic
    {
        IUserRepository _UserRepo;

        public BL_Login()
        {
            _UserRepo = new RepoULogin();
        }
        public async Task<UserModel> Login(UserModel user)
        {
            try
            {
                user.Password = Cryptography.Encrypt(user.Password);
                user = await _UserRepo.Login(user);
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<bool> CheckStaleSession(int userid)
        {
            try
            {
                return await _UserRepo.CheckStaleSession(userid);
            }
            catch (Exception ex)
            {

                return false;
            }


        }
        public async Task<bool> CheckCurrentPassword(ChangePasswordModel pass, string ennpass)
        {
           

            try
            {
                return await _UserRepo.CheckCurrentPassword(pass, ennpass);
            }
            catch (Exception ex)
            {

                return false;
            }

            
        }
        public async Task<string> SaveNewPassword(ChangePasswordModel pass)
        {
            

            try
            {
                return  await _UserRepo.SaveNewPassword(pass);
            }
            catch (Exception ex)
            {
 
               return ex.Message;
            }

             
        }
    }
}

using Dapper;
using IDataRepository;
using Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository
{
    public class RepoULogin : IUserRepository
    {
        private MySqlConnection _con;
        public RepoULogin()
        {
              _con =  Sql_Helper.GetConnection();

        }

        public async Task<UserModel> Login(UserModel ucm)
        {
            try
            {
                string query = $@"SET SESSION group_concat_max_len = 3000000;
                            SELECT
                            U.UserId,
                            U.Name AS UserName,
                            U.Email, 
                            U.Password,  
                            U.RoleId,   
                            (SELECT GROUP_CONCAT(`LocationId`) FROM `lcs_User`.`user_locationmapping` WHERE `UserId` = U.`UserId`) AS LocationIdsString,
                            Z.ZoneId, 
                            Z.RegionId,
                            U.ProfilePicture,
                            CT.CityID,
                            CT.CityName,
                            U.DefaultLocationId AS LocationId,
                            LT.LocationName,
                            Z.Name AS ZoneName,
                            Z.RegionName
                            FROM `lcs_User`.user_users AS U    
                            INNER JOIN `lcs_Setup`.locations AS LT ON LT.LocationID = U.DefaultLocationId  AND LT.IsDeleted = 0 
                            INNER JOIN `lcs_Setup`.citytest AS CT ON CT.CityId = LT.CityId AND CT.IsActive = 1 
                            INNER JOIN `lcs_Setup`.Zone AS Z ON CT.ZoneID = Z.ZoneID AND Z.isActive = 1
                            WHERE
                            u.email =  @email
                            AND u.password = @password
                            AND u.isactive = 1
                            ORDER BY (CASE WHEN u.defaultlocationid = LT.locationid AND u.cityid=CT.CityID THEN 1 ELSE NULL END) DESC;";


                await _con.OpenAsync();

                var result = await _con.QueryFirstOrDefaultAsync<UserModel>(query, new
                {
                    email = ucm.Email,
                    password = ucm.Password
                }, commandTimeout: int.MaxValue);

               await  _con.CloseAsync();

                return result;
              //  return ucm;
            }
            catch (MySqlException ex)
            {
                await _con.CloseAsync();
                return null;
            }
            catch (Exception ex)
            {
                await _con.CloseAsync();
                return null;
            }
        }

        public async Task<bool> CheckStaleSession(int userid)
        {
       // Case: If user have logged in from another browser then it will check token id
            string query = @"select count(*) from userlogin where userid = @userid";

            await _con.OpenAsync();
            bool result = _con.ExecuteScalar<bool>(query, new { userid });
            await _con.CloseAsync();

           // return false; 
            return result;
        }

        public async Task<bool> CheckCurrentPassword(ChangePasswordModel ch, string pass)
        {
            await _con.OpenAsync();
            var query = @"SELECT Password as UserPassword FROM `lcs_User`.User_users where UserId = @id";
            var rs = await _con.QueryAsync<ChangePasswordModel>(query, new { id = ch.UserId });
            var list = rs.ToList();
            if (rs.Count() <= 0)
            {
                return false;
            }
            await _con.CloseAsync();

            if (list[0].UserPassword == pass)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<string> SaveNewPassword(ChangePasswordModel pass)
        {
            await _con.OpenAsync();

            var query = @"update `lcs_User`.User_Users set Password = @pass , IsLogin = 0 where UserId = @id";
            var affectedrows = await _con.ExecuteAsync(query,
                new
                {
                    pass = pass.NewPassword,
                    id = pass.UserId
                });
            await _con.CloseAsync();
            if (affectedrows > 0)
            {
                return "Password updated!";
            }
            else
            {
                return "Error occured";
            }
        }
    }
}

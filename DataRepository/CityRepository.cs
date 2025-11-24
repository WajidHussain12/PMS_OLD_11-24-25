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
    public class CityRepository : ICityRepository
    {
        private MySqlConnection _con;
        public CityRepository()
        {
              _con =  Sql_Helper.GetConnection();

        }

        public async Task<List<CityModel>> FillAssignCities(int userid)
        {
            await _con.OpenAsync();
            var cities = await _con.QueryAsync<CityModel>(@"Select distinct c2.CityID AS CityId,c2.CityName,concat(c2.CityName,' - ', c2.CityID) As CityNameWithID,c2.ZoneId from lcs_user.user_locationmapping l1
            inner join lcs_setup.locations l2 on l2.LocationID = l1.LocationId
            inner join lcs_setup.citytest c2 on l2.CityID = c2.CityID
            Where UserId  = @UserID;", new { UserID = userid });
            await _con.CloseAsync();
            return cities.ToList();
        }

        public async Task<List<LocationModel>> FillLocationsByCity(int cityId, int userid)
        {
            await _con.OpenAsync();
            var cities = await _con.QueryAsync<LocationModel>(@"SELECT  l.LocationID,l.LocationName ,CONCAT(l.LocationName ,' - ', l.LocationID) AS LocationNameWithID 
FROM lcs_setup.locations l 
INNER JOIN lcs_user.user_locationmapping ulm ON ulm.LocationId = L.LocationID
WHERE l.LocationTypeID  IN (4,5) AND ulm.UserId =  @UserID AND 
l.BILLINGCITYID IN (@cityID )
AND l.IsActive=1 AND l.IsDeleted=0;", new { cityID = cityId , UserID = userid });
            await _con.CloseAsync();
            return cities.ToList();
        }

        //        public async Task<List<CityModel>> FillAssignCitiesWithHubs(int userid)
        //        {
        //            await _con.OpenAsync();
        //            var cities = await _con.QueryAsync<CityModel>(@"/*Select distinct c2.CityID AS CityId,c2.CityName,concat(c2.CityName,' - ', c2.CityID) As CityNameWithID,c2.ZoneId from lcs_user.user_locationmapping l1
        //            inner join lcs_setup.locations l2 on l2.LocationID = l1.LocationId
        //            inner join lcs_setup.citytest c2 on l2.CityID = c2.CityID
        //            Where UserId  = @UserID 
        //UNION   
        //*/
        //SELECT  l.`LocationID` AS CityId ,l.`LocationName` As CityName ,CONCAT(l.`LocationName` ,' - ', l.`LocationID`) AS CityNameWithID ,0
        // FROM `lcs_setup`.`locations` l 
        //-- left JOIN lcs_hr.hr_locationmapping LM ON LM.GlLocationId =L.LocationID
        //INNER JOIN lcs_user.user_locationmapping ulm ON ulm.LocationId = L.LocationID
        //WHERE l.LocationTypeID  IN (4,5) AND ulm.UserId =  @UserID AND l.`BILLINGCITYID` IN (
        //SELECT  l2.CityID  FROM lcs_user.user_locationmapping l1
        //INNER JOIN lcs_setup.locations l2 ON l2.LocationID = l1.LocationId
        //WHERE  UserId  = @UserID )
        //AND l.IsActive=1 AND l.IsDeleted=0;
        // ", new { UserID = userid });
        //            await _con.CloseAsync();
        //            return cities.ToList();
        //        }
        public async Task<List<CityModel>> FillAssignCitiesByZone(int userid,int[] zoneID)
        {
            await _con.OpenAsync();
            var cities = await _con.QueryAsync<CityModel>(@"Select distinct c2.CityID AS CityId,c2.CityName,concat(c2.CityName,' - ', c2.CityID) As CityNameWithID,c2.ZoneId from lcs_user.user_locationmapping l1
            inner join lcs_setup.locations l2 on l2.LocationID = l1.LocationId
            inner join lcs_setup.citytest c2 on l2.CityID = c2.CityID
            Where UserId  = @UserID AND  c2.ZoneID in @zID ;", new { UserID = userid ,@zID = zoneID });
            await _con.CloseAsync();
            return cities.ToList();
        }
        
    }
}

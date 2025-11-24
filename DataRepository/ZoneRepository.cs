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
    public class ZoneRepository : IZoneRepository
    {
        private MySqlConnection _con;
        public ZoneRepository()
        {
              _con =  Sql_Helper.GetConnection();

        }

        public async Task<List<ZoneModel>> FillAssignZones(int userid, int[] regionid)
        {
            await _con.OpenAsync();
            var zones = await _con.QueryAsync<ZoneModel>(@"SELECT DISTINCT z.`ZoneId` , z.`Name` As ZoneName  FROM `lcs_setup`.`locations` l
                                                                    INNER JOIN `lcs_user`.`user_locationmapping` ulm ON l.`LocationID` = ulm.`LocationId`
                                                                    INNER JOIN `lcs_setup`.`citytest` c ON c.`CityID` = l.`CityID`
                                                                    INNER JOIN `lcs_setup`.`zone` z ON z.`ZoneID` = c.`ZoneID`
                                                                    WHERE ulm.`UserId` =  @UserID AND z.RegionId IN @rID ORDER BY z.`ZoneID`;", new { @UserID = userid, @rID = regionid });
            await _con.CloseAsync();
            return zones.ToList();
        }
        public async Task<List<ZoneModel>> FillAssignRegions(int userid)
        {
            await _con.OpenAsync();
            var zones = await _con.QueryAsync<ZoneModel>(@"SELECT DISTINCT z.RegionId , z.RegionName    FROM `lcs_setup`.`locations` l
INNER JOIN `lcs_user`.`user_locationmapping` ulm ON l.`LocationID` = ulm.`LocationId`
INNER JOIN `lcs_setup`.`citytest` c ON c.`CityID` = l.`CityID`
INNER JOIN `lcs_setup`.`zone` z ON z.`ZoneID` = c.`ZoneID`
WHERE ulm.`UserId` =  @UserID ORDER BY z.RegionId;", new { @UserID = userid });
            await _con.CloseAsync();
            return zones.ToList();
        }
    }
}

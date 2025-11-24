using Dapper;
using IDataRepository;
using Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository
{
   public class ReportsRepo: IReportsRepo
    {
        private MySqlConnection Con;
        public ReportsRepo()
        {

            Con = Sql_Helper.GetConnection();
        }
        public async Task<List<dynamic>> GetTicketReportData(string regionid, string zoneIDs, string cityId, string fromDate, string toDate, int userID, int rType, string clientID)
        {
            try
            {
                await Con.OpenAsync();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@regionID", regionid == null ? string.Empty : regionid);
                parameters.Add("@zoneID", zoneIDs == null ? string.Empty : zoneIDs);
                parameters.Add("@asignCityid", cityId == null ? string.Empty : cityId);
                parameters.Add("@fromDate", fromDate);
                parameters.Add("@toDate", toDate);
                parameters.Add("@uID", userID);
                parameters.Add("@reportType", rType);
                parameters.Add("@clntID", string.IsNullOrEmpty(clientID) ? "0" : clientID);

                var rs = await Con.QueryAsync<dynamic>("sp_TicketReport", parameters, commandType: CommandType.StoredProcedure);
                //  var rs = await Con.QueryAsync<dynamic>(query, new { @city = cityId, @fDate = fromDate, @tDate = toDate });


                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                throw ex;
            }
        }

        public async Task<List<StatusModel>> GetTicketReportSummaryData(string regionIDs, string zoneIDs, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                await Con.OpenAsync();
                StringBuilder sb = new StringBuilder();
                string filterQuery = string.Empty;
                if (!string.IsNullOrEmpty(zoneIDs))
                {
                    filterQuery += " AND FIND_IN_SET( z.ZoneId, @ZoneID)";
                }
                if (!string.IsNullOrEmpty(cityId))
                {
                    filterQuery += " AND FIND_IN_SET(c.CityID , @city)";
                }
                if (!string.IsNullOrEmpty(clientID) && clientID != "0")
                {
                    filterQuery += $" AND p.ClientID = {clientID} ";
                }
                sb.Append(filterQuery);
                string query = @"SELECT '0' AS `id` ,'TotalLead' AS`name`, s.colour, IFNULL(SUM(t.SCount),0) AS SCount
                                    FROM
                                    (
                                    SELECT 
                                    p.`current_status`
                                    ,SUM(IF(p.`current_status` IS NULL,0,1)) AS SCount 
                                    FROM pms_trans_pickup AS p
                                    INNER JOIN lcs_setup.citytest c ON c.CityID = p.req_city_id
                                    INNER JOIN lcs_setup.zone z ON z.ZoneId = c.ZoneID
                                    WHERE p.`is_active` = 1 AND FIND_IN_SET( z.RegionId, @regionID)  {0}  
                                     AND DATE(p.PickupDate)   BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y')
                                    GROUP BY p.current_status) AS t
                                    RIGHT JOIN `pms_ref_status` s ON s.`id` = t.current_status
                                    WHERE s.is_active = 1 
                            UNION ALL
                            SELECT s.`id` ,s.`name`,s.colour, IFNULL(t.SCount,0) AS SCount
                                    FROM
                                    (
                                    SELECT 
                                    p.`current_status`
                                    ,SUM(IF(p.`current_status` IS NULL,0,1)) AS SCount 
                                    FROM pms_trans_pickup AS p
                                    INNER JOIN lcs_setup.citytest c ON c.CityID = p.req_city_id
                                    INNER JOIN lcs_setup.zone z ON z.ZoneId = c.ZoneID
                                    WHERE p.`is_active` = 1  AND FIND_IN_SET( z.RegionId, @regionID) {0}  
                                     AND DATE(p.PickupDate)   BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y')
                                    GROUP BY p.current_status) AS t
                                    RIGHT JOIN `pms_ref_status` s ON s.`id` = t.current_status
                                    WHERE s.is_active = 1; ";

                var rs = await Con.QueryAsync<StatusModel>(string.Format(query, sb.ToString()), new { @regionID = regionIDs, @ZoneID = zoneIDs, @city = cityId, @fDate = fromDate, @tDate = toDate });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<StatusModel>> GetCallPickupSummary(string zoneIDs, string cityId, string fromDate, string toDate)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT st.`id` ,st.`name`,COUNT(p.`current_status`) AS SCount ,st.`colour`  FROM `pms_ref_status` st
                                INNER JOIN `pms_trans_pickup` p ON p.`current_status`=st.`id`
                                WHERE st.`is_active` = 1  AND p.`is_active` = 1
                                AND  DATE(p.PickupDate) BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y')";
                if (!string.IsNullOrEmpty(cityId))
                {
                    query += " AND p.req_city_id IN (@city) ";
                }
                else if (!string.IsNullOrEmpty(zoneIDs))
                {
                    query += " AND p.req_city_id IN (SELECT c.CityID FROM lcs_setup.citytest c WHERE c.ZoneID IN (@ZoneID)  )  ";
                }

                query += "  GROUP BY st.`id` ORDER BY st.`SortingOrder` ASC; ";

                var rs = await Con.QueryAsync<StatusModel>(query, new { @ZoneID = zoneIDs, @city = cityId, @fDate = fromDate, @tDate = toDate });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<List<CallPickupModel>> GetMarkersData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@" SELECT   p.id, 
 z.Name AS Zone,
c.CityName AS City
,IF(p.CourierName ='',p.`courier_id`,CONCAT(p.CourierName,'-',p.`courier_id`)) AS CourierNameWithId
 ,CONCAT(IF(p.CourierName ='',p.`courier_id`,p.CourierName)) AS CourierName 
 ,p.p_Latitude
 ,p.p_Longitude
 ,p.current_status
 
FROM lcs_pms.pms_trans_pickup p
INNER JOIN lcs_setup.citytest c ON c.CityID = p.req_city_id
INNER JOIN lcs_setup.zone z ON z.ZoneId = c.ZoneID
WHERE DATE(p.created_on) BETWEEN STR_TO_DATE(@fDate,'%d/%m/%Y') AND STR_TO_DATE(@tDate,'%d/%m/%Y') 
AND p.current_status IN (4,5) AND p.p_Latitude IS NOT NULL AND p.is_active = 1 AND FIND_IN_SET(z.RegionId,@regionID)
";
                if (!string.IsNullOrEmpty(cityId))
                {
                    query += " AND  FIND_IN_SET(c.CityID,@city) ";
                }
                else if (!string.IsNullOrEmpty(zoneIds))
                {
                    query += " AND p.req_city_id IN (SELECT c.CityID FROM lcs_setup.citytest c WHERE  FIND_IN_SET(z.ZoneId,@ZoneID))  ";
                }
                if (!string.IsNullOrEmpty(clientID) && clientID != "0")
                {
                    query += $" AND p.ClientID = {clientID} ";
                }
                var rs = await Con.QueryAsync<CallPickupModel>(query, new { @regionID = regionid, @ZoneID = zoneIds, @city = cityId, @fDate = fromDate, @tDate = toDate });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<CourierFcmTokenModel> GetFcmToken(string courierId, int stationId)
        {
            //MySqlConnection mySqlConnection = new MySqlConnection("server=172.16.0.10;database=lcs_pms;uid=root;pwd=Lcslcs123*;Port=3306;Allow User Variables=True;SslMode=none;connectionreset=true;Connection Timeout=60;");
            MySqlConnection mySqlConnection = new MySqlConnection("server=172.16.1.84;;database=lcs_pms;uid=root;pwd=LeopKhi@123;Port=3306;Allow User Variables=True;SslMode=none;connectionreset=true;Connection Timeout=60;");
            try
            {

                await mySqlConnection.OpenAsync();
                //                string query = $@"SELECT * FROM `hum_leopards`.`user_fcm_token` f WHERE f.`EmpNo` = 
                //(SELECT Emp_No  FROM  lcs_hr.`hr_employeeroutecode` r WHERE r.`RouteCode` = @rID AND r.`citycode` = 
                //(SELECT CODE FROM lcs_hr.`hr_city` c WHERE c.`station_id` = @cityID) LIMIT 1) AND f.`AppID` = 7;";


                string query = $@"SELECT r.`RouteCode` AS CourierCode,u.`Token` AS FcmToken,c.`FullName` AS CityName
                               FROM `lcs_hr`.`hr_employeeroutecode` r
                               INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = r.`citycode`
                               INNER JOIN `hum_leopards`.`user_fcm_token` u ON u.`EmpNo`= r.`Emp_No`
                               WHERE  LPAD(r.`RouteCode`,5,0) = @rID
                               AND c.`station_id`=@cityID
                               AND U.`AppID`=7
                               AND r.`ToDate` IS NULL
                               ORDER BY r.`Code` DESC";
                var rs = await mySqlConnection.QueryAsync<CourierFcmTokenModel>(query, new { @cityID = stationId, @rID = courierId.PadLeft(5, '0') });
                await mySqlConnection.CloseAsync();
                return (CourierFcmTokenModel)rs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await mySqlConnection.CloseAsync();
                throw;

            }


        }
    }
}

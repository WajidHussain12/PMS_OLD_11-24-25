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
    public class ShufflingRepo : IShufflingRepo
    {
    
        private MySqlConnection Con;
        public ShufflingRepo()
        {
   
              Con = Sql_Helper.GetConnection();
        }

        public async Task<List<CourierModel>> GetCouriers(int cityds)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@" SELECT 
 c.RouteCode AS  CourierId,
CONCAT(c.RouteCode, '-', p.NAME ) AS CourierNameWithID
,c.LocationId
FROM lcs_hr.hr_employeeroutecode c 
INNER JOIN lcs_hr.hr_employeepersonaldetail p ON p.EMP_NO = c.Emp_No AND p.LEFT_DATE IS NULL
INNER JOIN lcs_hr.hr_city c1 ON p.P_CITY_CODE=c1.Code
-- INNER JOIN lcs_hr.hr_regionalzones z on c1.RZoneCode=z.Code
INNER JOIN lcs_hr.couriercodetype ct ON IFNULL(c.CodeType,1)=ct.Id AND ct.IsDeleted=0
WHERE c.ToDate IS NULL
AND c1.station_id  = @city";

                var rs = await Con.QueryAsync<CourierModel>(query,new { @city= cityds });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate, string statusID, string LocationID, int pTypeID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT p.`id`, c1.`CityName` AS PickupCity, p.`CP_Name`,p.`CP_Cell`,p.`ClientId`,p.ClientName
,IF(p.ClientId IS NULL,'' ,CONCAT(p.`ClientId`,'-',p.ClientName)) AS ClientNameWithId
,pt.`name` As PickupType
,p.`courier_id`
,CONCAT(p.`courier_id`,'-',p.CourierName ) AS CourierNameWithId
,p.`Address`
,(CASE WHEN `shipment_category_id` = 1 THEN 'Heavy' ELSE 'Document' END) AS ShipmentType
,vt.`name` AS  Vehicle_Type
,TIME_FORMAT(p.`start_time`,'%H:%i') AS start_time
,TIME_FORMAT(p.`end_time`, '%H:%i') AS end_time
,st.`name` AS `PStatus`
,st.id AS PStatusID
,st.`colour` AS PS_Color
,IFNULL(res.desc,'') AS Reason
,loc.LocationName
 FROM  `pms_trans_pickup` p 
INNER JOIN `pms_ref_pickuptype` pt ON pt.`id` =p.`pickup_type_id`
INNER JOIN `lcs_setup`.`citytest` c1 ON c1.`CityID` = p.`pick_city_id`
INNER JOIN lcs_setup.locations loc ON p.LocationID = loc.LocationID 
INNER JOIN `pms_ref_vehicletype` vt ON vt.`id`= p.`vehicle_type_id`
LEFT JOIN `pms_ref_status` st ON st.`id` = p.`current_status`
LEFT JOIN pms_ref_reasons res ON res.id = p.reasonId
WHERE  p.`req_city_id` = @city   AND p.is_active = 1    ";


                if (pTypeID != 0)
                {
                    query += $" AND p.pickup_type_id = {pTypeID} ";
                }



                if (!string.IsNullOrEmpty(LocationID))
                {
                    if (LocationID != "0")
                    {
                        query += $" AND p.LocationID In ({LocationID}) ";
                    }
                }



                if (!string.IsNullOrEmpty(statusID))
                {
                    if (statusID.Contains("0"))
                    {
                        query += $" AND p.`current_status` In (SELECT id FROM pms_ref_status WHERE is_active = 1) ";
                    }
                    else
                    {
                        query += $" AND p.`current_status` In ({statusID}) ";
                    }

                }



                query += "AND  p.PickupDate BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y')  order by p.id Desc;";

                var rs = await Con.QueryAsync<PickupListModel>(query, new { @city = cityId, @fDate = fromDate, @tDate = toDate });


                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                throw ex;
            }
        }



        public async Task<List<PickupSummaryModel>> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT 
ifnull(COUNT(*),0) AS Total,
ifnull(SUM(IF(t.current_status IN (2,3,4,5,7,8), 1, 0)),0) AS Assigned,
ifnull(SUM(IF(t.current_status IN (6), 1, 0)),0) AS Un_Assigned,
ifnull(SUM(IF(t.current_status IN (3,4,5,8), 1, 0)),0) AS Accepted,
ifnull(SUM(IF(t.current_status IN (7), 1, 0)),0) AS Rejected,
ifnull(SUM(IF(t.current_status IN (4,5), 1, 0)),0) AS Attempted,
ifnull(SUM(IF(t.current_status IN (8), 1, 0)),0) AS Failed,
ifnull(SUM(IF(t.current_status IN (4), 1, 0)),0) AS Picked,
ifnull(SUM(IF(t.current_status IN (5), 1, 0)),0) AS 'Null_Pickup',
IFNULL(SUM(IF(t.current_status IN (2), 1, 0)),0) AS 'InProgressLeopards'


 FROM (


SELECT 
/*z.Name AS Zone,
c.ZoneID ,
z.ZoneId,*/
a.req_city_id,
c.CityName,
a.id,
a.ClientId,
a.ClientName,
a.CP_Name,
a.CP_Cell,
a.Address,
a.shipment_category_id,
a.vehicle_type_id,
v.name AS Vehicle,
a.start_time,
a.end_time,
a.current_status,
s.name AS STATUS,
a.courier_id,
a.CourierName


FROM lcs_pms.pms_trans_pickup a
INNER JOIN lcs_pms.pms_ref_vehicletype v ON a.vehicle_type_id=v.id AND v.is_available=1
INNER JOIN lcs_pms.pms_ref_status s ON a.current_status=s.id AND s.is_active=1
INNER JOIN lcs_setup.citytest c ON c.CityID = a.req_city_id
-- INNER JOIN lcs_setup.zone z ON c.ZoneID = z.ZoneId

WHERE   a.PickupDate BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y')
 AND a.pick_city_id = {cityId} ";

                if (pTypeID != 0)
                {
                    query += $" AND a.pickup_type_id = {pTypeID} ";
                }

                if (!string.IsNullOrEmpty(LocationID))
                {
                    if (LocationID != "0")
                    {
                        query += $" AND a.LocationID In ({LocationID}) ";
                    }
                }


                query += $" AND a.is_active=1 ) t";

                var rs = await Con.QueryAsync<PickupSummaryModel>(query, new { @city = cityId, @fDate = fromDate, @tDate = toDate });


                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        
        public async Task<string> ShuffleCourier(CallPickupModel model)
        {
            await Con.OpenAsync();
            var trans = await Con.BeginTransactionAsync();
            var affectedrows1 = 0;

           
            if (model.id > 0)
            {
                try
                {
                    var query = @"Update  pms_trans_pickup  Set courier_id=@leopID,CourierName=@leopName,current_status = @status,Updated_on = @updatedDate,updated_by = @updatedBy,LocationID = @locID  Where id = @tranId";


                affectedrows1 = await Con.ExecuteAsync(query, new
                {
                    @tranId = model.id,
                    @leopID = model.courier_id.PadLeft(5,'0'),
                    @leopName = model.CourierName,
                    @updatedBy = model.updated_by,
                    @updatedDate = DateTime.Now,
                    @status = model.courier_id == null ? 6 : 2,
                    @locID = model.CourierLocationID,

                },
                    transaction: trans);




                trans.Commit();
                await Con.CloseAsync();
                return "Success";

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            return "No record Update";

        }
        public async Task<string> ShuffleStatus(CallPickupModel model)
        {
            await Con.OpenAsync();
            var trans = await Con.BeginTransactionAsync();
            var affectedrows1 = 0;


            if (model.id > 0)
            {
                try
                {
                    string query = string.Empty;
                    if (model.current_status==6)
                    {
                        query = @"Update  pms_trans_pickup  Set current_status=@StatusID,courier_id=NULL,CourierName=NULL,Updated_on = @updatedDate,updated_by = @updatedBy Where id = @tranId";
                    }
                    else
                    {
                        query = @"Update  pms_trans_pickup  Set current_status=@StatusID,Updated_on = @updatedDate,updated_by = @updatedBy Where id = @tranId";
                    }
                     


                    affectedrows1 = await Con.ExecuteAsync(query, new
                    {
                        @tranId = model.id,
                        @StatusID = model.current_status,
                        @updatedBy = model.updated_by,
                        @updatedDate = DateTime.Now,
                       

                    },
                        transaction: trans);




                    trans.Commit();
                    await Con.CloseAsync();
                    return "Success";

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            return "No record Update";

        }
        
        public async Task<FcmTokenModel> GetFcmToken(string courierId, int stationId)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT * FROM `hum_leopards`.`user_fcm_token` f WHERE f.`EmpNo` = 
(SELECT Emp_No  FROM  lcs_hr.`hr_employeeroutecode` r WHERE r.`RouteCode` = @rID AND r.`citycode` = 
(SELECT CODE FROM lcs_hr.`hr_city` c WHERE c.`station_id` = @cityID) LIMIT 1);";

                var rs = await Con.QueryAsync<FcmTokenModel>(query, new { @cityID = stationId, @rID = courierId });
                await Con.CloseAsync();

                return rs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                throw;

            }
        }

        public async Task<List<PickupListModel>> GetCallPickupLogData(int ticketID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT * FROM (
SELECT p.id,CONCAT(p.CourierName,'-',p.courier_id) AS CourierNameWithId
,TIME_FORMAT(p.`start_time`,'%H:%i') AS start_time
,TIME_FORMAT(p.`end_time`, '%H:%i') AS end_time
,CASE WHEN p.current_status = 4 THEN IFNULL(DATE_FORMAT(p.PickedDate,'%d/%M/%Y'),'') WHEN p.current_status = 3 THEN IFNULL(DATE_FORMAT(p.AcceptDate,'%d/%M/%Y'),'') ELSE IFNULL(DATE_FORMAT(p.Updated_on,'%d/%M/%Y'),DATE_FORMAT(p.created_on,'%d/%M/%Y')) END AS ActivityDate
,CASE WHEN p.current_status = 4 THEN IFNULL(p.PickedTime,'') WHEN p.current_status = 3 THEN IFNULL(p.AcceptTime,'') ELSE IFNULL(TIME(p.Updated_on),TIME(p.created_on)) END AS ActivityTime
,p.current_status AS PStatusID,s.name AS `PStatus`
FROM pms_trans_pickup p 
INNER JOIN pms_ref_status s ON s.id = p.current_status AND s.is_active = 1
WHERE p.is_active = 1 AND p.id = @tid  
UNION  
SELECT lp.id,CONCAT(lp.CourierName,'-',lp.courier_id) AS CourierNameWithId
,TIME_FORMAT(lp.`start_time`,'%H:%i') AS start_time
,TIME_FORMAT(lp.`end_time`, '%H:%i') AS end_time
,CASE WHEN lp.current_status = 4 THEN IFNULL(DATE_FORMAT(lp.PickedDate,'%d/%M/%Y'),'') WHEN lp.current_status = 3 THEN IFNULL(DATE_FORMAT(lp.AcceptDate,'%d/%M/%Y'),'') ELSE IFNULL(DATE_FORMAT(lp.Updated_on,'%d/%M/%Y'),DATE_FORMAT(lp.created_on,'%d/%M/%Y')) END AS ActivityDate
,CASE WHEN lp.current_status = 4 THEN IFNULL(lp.PickedTime,'') WHEN lp.current_status = 3 THEN IFNULL(lp.AcceptTime,'') ELSE IFNULL(TIME(lp.Updated_on),TIME(lp.created_on)) END AS ActivityTime
,lp.current_status AS PStatusID ,s1.name AS `PStatus`
FROM pms_log_pickup lp 
INNER JOIN pms_ref_status s1 ON s1.id = lp.current_status AND s1.is_active = 1
WHERE lp.is_active = 1 AND lp.id = @tid ) AS tblLog ORDER BY tblLog.PStatusID DESC;";

                var rs = await Con.QueryAsync<PickupListModel>(query, new { @tid = ticketID });


                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                throw ex;
            }
        }

    }
}

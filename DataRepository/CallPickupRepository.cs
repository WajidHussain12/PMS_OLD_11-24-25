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
  public  class CallPickupRepository: ICallPickupRepo
    {
        private MySqlConnection Con;
        public CallPickupRepository()
        {
        
            Con = Sql_Helper.GetConnection();
        }

        public async Task<string> SaveCallPickup(CallPickupModel model)
        {
            await Con.OpenAsync();
            var trans = await Con.BeginTransactionAsync();
             int pID = 0;
         

            if (model.id > 0)
            {
                var query = @"Update  pms_trans_pickup  Set CP_Cell = @cpCell ,CP_Name=@cpName,CP_Email=@cpEmail,LandMark=@lm,ClientId=@accNo,ClientName=@clntName
,pickup_type_id=@ptypeID,route_code=@routeCode,courier_id=@leopID,CourierName=@leopName,Address=@address,shipment_category_id=@sCategory,pieces=@pcs,weight= @wht,req_city_id=@reqCity
,pick_city_id=@pickupCity,current_remarks=@remarks ,vehicle_type_id=@vehicle,start_time=@stime,end_time= @etime,Updated_on = @updatedDate,PickupDate =@pDate ,updated_by = @updatedBy
,LocationID= @locID
Where id = @tranId";

                 await Con.ExecuteAsync(query, new
                {
                    @tranId = model.id,
                    @cpCell = model.CP_Cell,
                    @cpName = model.CP_Name,
                    @cpEmail = model.CP_Email,
                    @reqCity = model.req_city_id,
                    @pickupCity = model.pick_city_id,
                    @accNo = model.ClientId,
                    @clntName = model.ClientName,
                    @vehicle = model.vehicle_type_id,
                    @address = model.Address,
                    @lm = model.LandMark,
                    @sCategory = model.shipment_category_id,
                    @pcs = model.pieces,
                    @wht = model.weight,
                    @routeCode = model.route_code,
                    @leopID = string.IsNullOrEmpty(model.courier_id) ? model.courier_id : model.courier_id.PadLeft(5, '0'),
                    @leopName = model.CourierName,
                    @remarks = model.current_remarks,
                   
                    @stime = model.start_time,
                    @etime = model.end_time,
                    @ptypeID = model.pickup_type_id,
                     @pDate = PMS_Generic.ConvertToDBFormate(model.PickupDate) ,
                     @updatedBy = model.created_by,
                     @updatedDate = DateTime.Now,
                     @locID = model.CourierLocationID,

                },
                    transaction: trans);




                trans.Commit();
                await Con.CloseAsync();
                return $"Success|{model.id}";
            }
            else
            {
                try
                {
                    var query = @"INSERT INTO  pms_trans_pickup  
                              ( CP_Cell,CP_Name,CP_Email,LandMark,ClientId,ClientName,PickupDate,pickup_type_id,route_code,courier_id,CourierName,address,shipment_category_id,pieces,weight,req_city_id,pick_city_id,
                                 current_remarks,source_id,vehicle_type_id,start_time,end_time,current_status,created_on,created_by,LocationID) 

                            VALUES (@cpCell,@cpName,@cpEmail,@lm,@accNo,@clntName,@pDate ,@ptypeID,@routeCode,@leopID,@leopName,@address,@sCategory,@pcs,@wht,@reqCity,@pickupCity,
                                   @remarks,@source,@vehicle,@stime,@etime,@status,@createDate,@cratedBy,@locID); SELECT LAST_INSERT_ID();";

                    pID = await Con.QueryFirstOrDefaultAsync<int>(query, new
                    {
                         
                        @cpCell =  model.CP_Cell,
                        @cpName =  model.CP_Name,
                        @cpEmail = model.CP_Email,
                        @reqCity = model.req_city_id,
                        @pickupCity =model.pick_city_id,
                        @accNo =   model.ClientId,
                        @clntName =   model.ClientName,
                        @vehicle = model.vehicle_type_id,
                        @address = model.Address,
                        @lm =      model.LandMark,
                        @sCategory= model.shipment_category_id,
                        @pcs =     model.pieces,
                        @wht =     model.weight,
                        @routeCode = model.route_code,
                        @leopID =  string.IsNullOrEmpty(model.courier_id)?model.courier_id: model.courier_id.PadLeft(5, '0'),
                        @leopName = model.CourierName,
                        @remarks = model.current_remarks,
                       
                        @stime  =  model.start_time,
                        @etime  =  model.end_time,
                        @status = model.courier_id==null?6:2,
                        @ptypeID = model.pickup_type_id,
                        @pDate = PMS_Generic.ConvertToDBFormate(model.PickupDate),
                        @cratedBy = model.created_by,
                        @createDate = DateTime.Now,
                        @locID = model.CourierLocationID,
                        @source = model.source_id == 0 ? 1 : model.source_id
                    },
                    transaction: trans);

                    if (pID > 0)
                    {
                        trans.Commit();
                            await Con.CloseAsync();






                            return $"Success|{pID}";
                      

                   

                    }
                    else
                    {
                        trans.Rollback();
                        Con.Close();
                        return "Error|0";
                    }

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
        }



        public async Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate, int pickupTypeId, int statusID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT p.`id`, c1.`CityName` AS PickupCity, p.`CP_Name`,p.`CP_Cell`,p.`ClientId`,p.ClientName,pt.`name` AS PickupType,p.`courier_id`,p.`Address`
,(CASE WHEN `shipment_category_id` = 1 THEN 'Heavy' ELSE 'Document' END) AS ShipmentType
,vt.`name` AS  Vehicle_Type
,TIME_FORMAT(p.`start_time`,'%H:%i') AS start_time
,TIME_FORMAT(p.`end_time`, '%H:%i') AS end_time
,st.`name` AS `PStatus`
,IFNULL(r.`desc`,'') AS Reason
 FROM  `pms_trans_pickup` p 
INNER JOIN `pms_ref_pickuptype` pt ON pt.`id` =p.`pickup_type_id`
INNER JOIN `lcs_setup`.`citytest` c1 ON c1.`CityID` = p.`pick_city_id`
INNER JOIN `pms_ref_vehicletype` vt ON vt.`id`= p.`vehicle_type_id`
LEFT JOIN `pms_ref_status` st ON st.`id` = p.`current_status`
LEFT JOIN  `pms_ref_reasons` r ON r.`id` = p.`reasonId`
WHERE p.`req_city_id` = @city AND p.is_active = 1 
AND pt.`id` = @pTypeID ";
                if (statusID > 0)
                {
                    query += " AND p.`current_status` =@statusId ";
                }

                query += " AND  DATE(p.PickupDate) BETWEEN STR_TO_DATE(@fDate, '%d/%m/%Y')  AND STR_TO_DATE(@tDate, '%d/%m/%Y') order by p.id Desc;";

                var rs = await Con.QueryAsync<PickupListModel>(query, new {@city = cityId,@fDate= fromDate ,@tDate = toDate,@pTypeID = pickupTypeId, @statusId = statusID });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CallPickupModel> GetCallPickupRecordById(int recordID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT * FROM `pms_trans_pickup` p WHERE p.id  =  @rID;";

                var rs = await Con.QueryAsync<CallPickupModel>(query, new { @rID = recordID });
                await Con.CloseAsync();

                return rs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<FcmTokenModel> GetFcmToken(string courierId,int stationId)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT * FROM `hum_leopards`.`user_fcm_token` f WHERE f.`EmpNo` = 
(SELECT Emp_No  FROM  lcs_hr.`hr_employeeroutecode` r WHERE r.`RouteCode` = @rID AND r.`citycode` = 
(SELECT CODE FROM lcs_hr.`hr_city` c WHERE c.`station_id` = @cityID) LIMIT 1) AND f.`AppID` = 7;";

                var rs = await Con.QueryAsync<FcmTokenModel>(query, new { @cityID = stationId, @rID = courierId.PadLeft(5, '0') });
                await Con.CloseAsync();

                return rs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                throw;

            }
          
          
        }

        public async Task<dynamic> GetZoneWiseBOOPS(int cityId, int serviceTypeId, int issueTypeId)
        {
            try
            {
                await Con.OpenAsync();
                var rs = await Con.QueryFirstOrDefaultAsync(@"SELECT c.CityName , zm.* FROM lcs_cms.zoneboopsmapping zm
                                                                inner join lcs_setup.citytest c on c.ZoneID = zm.ZoneId
                                                                where c.CityId = @cityId and zm.ServiceTypeId = @serviceTypeId and zm.IssueTypeId = @issueTypeId limit 1;", new { cityId, serviceTypeId, issueTypeId });
                await Con.CloseAsync();

                return rs;
            }
            catch (MySqlException ex)
            {
                await Con.CloseAsync();
                return null;
            }
            catch (Exception ex)
            {
                await Con.CloseAsync();
                return null;
            }
        }
    }
}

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
    public class ClientRepository : IClientRepository
    {
        private MySqlConnection _con;
        private MySqlConnection Con;
        private MySqlConnection KycCon; // ⭐ NEW: KYC Connection
        public ClientRepository()
        {
            _con = Sql_Helper.GetBillingConnection();
            Con = Sql_Helper.GetConnection();
            KycCon = Sql_Helper.GetKYCConnection(); // ⭐ NEW: Initialize KYC Connection
        }

        public async Task<ClientModel> GetClientInfo(uint cityId, string clientID, int recordID)
        {
            try
            {


                string query = @"SELECT `Client_p_id` AS Trans_Id, c.`CLNT_ID`,c.`City_id` AS CityId,c.`CLNT_NAME`,c.`ADDRESS`,c.`ADDRESS2`
, c.`clnt_branch`
,DATE_FORMAT(c.`ACNT_OPEN_DATE`, '%Y-%m-%d') AS ACNT_OPEN_DATE
 , c.`CLNT_STATUS_CODE`
,c.`recovery_city`
,c.`Email`
,c.RouteCode
,c.`Cour_id`
,c.`Sale_id`
,c.LandMark
,c.`Cell1` AS CPCell
, c.`CONT_PERSON1` 
,c.IsScheduleActive
FROM `pms_trans_client` c
WHERE  c.`CLNT_STATUS_CODE` = 'ACTIVE' AND ";
                if (recordID > 0)
                {
                    query += " c.Client_p_id = @recID ";
                }
                else
                {
                    query += "c.`City_id`   = @cityID And c.`CLNT_ID` = @clntID;";
                }
                IEnumerable<ClientModel> clients = null;
                await Con.OpenAsync();
                clients = await Con.QueryAsync<ClientModel>(query, new { @recID = recordID, cityID = cityId, clntID = clientID.PadLeft(6, '0') });
                if (clients != null && clients.Count() > 0)
                {
                    var calendarDetail = await Con.QueryAsync<ClientCalendar>(@"SELECT * FROM `pms_trans_calendar` WHERE `client_p_id` = @clntPID;", new { clntPID = clients.FirstOrDefault().Trans_Id });

                    clients.FirstOrDefault().ClntCalendarDetail = calendarDetail.ToList();

                }






                await Con.CloseAsync();


                if (clients == null || clients.Count() == 0)
                {
                    await _con.OpenAsync();
                    clients = await _con.QueryAsync<ClientModel>(@"SELECT c.`CLNT_ID`,c.`City_id`  AS CityId,c.`CLNT_NAME`,c.`ADDRESS`
,c.`clnt_branch`
,DATE_FORMAT(c.`ACNT_OPEN_DATE`,'%Y-%m-%d') AS ACNT_OPEN_DATE
,c.`CLNT_STATUS_CODE`
,c.`recovery_city`
,c.`Email`
,c.`Cour_id`
,c.`Sale_id`
,c.`Cell1` AS CPCell ,'' AS LandMark ,c.`CONT_PERSON1`  FROM `client` c
                                                          WHERE c.`City_id`   = @cityID And c.`CLNT_ID` = @clntID AND c.`CLNT_STATUS_CODE` = 'ACTIVE';", new { cityID = cityId, clntID = clientID.PadLeft(6, '0') });
                    await _con.CloseAsync();

                }


                return clients.FirstOrDefault();

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<CourierModel>> GetCouriers(uint cityds)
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
AND c1.station_id  =  @city";

                var rs = await Con.QueryAsync<CourierModel>(query, new { @city = cityds });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<List<ClientModel>> GetClients(uint cityds)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT 
DISTINCT C.ClientId AS CLNT_ID
,CONCAT(C.Name, ' - ',C.ClientId) AS NameWithID
FROM lcs_finance.op_clientbranches AS C 
WHERE  C.SaleCityId= @city   AND `IsDeleted` = 0;";

                var rs = await Con.QueryAsync<ClientModel>(query, new { @city = cityds });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<List<ClientModel>> GetClients(string cityds)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT 
DISTINCT C.ClientId AS CLNT_ID
,CONCAT(C.Name, ' - ',C.ClientId) AS NameWithID
FROM lcs_finance.op_clientbranches AS C 
WHERE  FIND_IN_SET(C.SaleCityId, @city)   AND `IsDeleted` = 0;";

                var rs = await Con.QueryAsync<ClientModel>(query, new { @city = cityds });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        // ============================================
        // ⭐ NEW: Get Ecom Client Info from KYC Database
        // ============================================

        /// <summary>
        /// Get Ecom Client Information from KYC Database
        /// </summary>
        public async Task<ClientModel> GetEcomClientInfo(uint cityId, string clientID, int recordID)
        {
            try
            {
                await KycCon.OpenAsync();

                string query = @"SELECT 
                c.CLNT_ID AS CLNT_ID,
                c.City_id AS CityId,
                c.CLNT_NAME AS CLNT_NAME,
                c.ADDRESS AS ADDRESS,
                c.clnt_branch AS clnt_branch,
                DATE_FORMAT(c.ACNT_OPEN_DATE, '%Y-%m-%d') AS ACNT_OPEN_DATE,
                c.CLNT_STATUS_CODE AS CLNT_STATUS_CODE,
                c.recovery_city AS recovery_city,
                c.Email AS Email,
                c.Cour_id AS Cour_id,
                c.Sale_id AS Sale_id,
                c.Cell1 AS CPCell,
                '' AS LandMark,
                c.CONT_PERSON1 AS CONT_PERSON1,
                0 AS IsScheduleActive
                         FROM kyc.lss_ref_client c
                         WHERE c.City_id = @cityID 
                 AND c.CLNT_ID = @clntID 
                 AND (c.Is_Active = 1 OR c.Is_Active IS NULL)
                 AND (c.Is_Deleted = 0 OR c.Is_Deleted IS NULL);";

                var clients = await KycCon.QueryAsync<ClientModel>(query, new
                {
                    cityID = cityId.ToString(),
                    clntID = clientID.PadLeft(7, '0') // KYC uses varchar(7)
                });

                await KycCon.CloseAsync();

                return clients.FirstOrDefault();
            }
            catch (Exception ex)
            {
                if (KycCon.State == System.Data.ConnectionState.Open)
                    await KycCon.CloseAsync();

                throw new Exception($"Error fetching Ecom client info: {ex.Message}");
            }
        }





        // ============================================
        // ⭐ Ecom Client Methods with Better Filters
        // ============================================

        /// <summary>
        /// Get Ecom Clients from KYC Database by City ID (uint)
        /// </summary>
        /// 

        public async Task<List<ClientModel>> GetEcomClients(uint cityds)
        {
            try
            {
                await KycCon.OpenAsync();

                // Query from kyc.lss_ref_client table with filters
                string query = @"SELECT 
                                    CLNT_ID AS CLNT_ID,
                                    CONCAT(CLNT_NAME, ' - ', CLNT_ID) AS NameWithID
                                    FROM kyc.lss_ref_client
                                    WHERE CLNT_ID IS NOT NULL 
                                    AND (Is_Active = 1 OR Is_Active IS NULL)
                                    AND (Is_Deleted = 0 OR Is_Deleted IS NULL)
                                    ORDER BY CLNT_NAME;";

                var rs = await KycCon.QueryAsync<ClientModel>(query);
                await KycCon.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                if (KycCon.State == System.Data.ConnectionState.Open)
                    await KycCon.CloseAsync();

                throw new Exception($"Error fetching Ecom clients: {ex.Message}");
            }
        }

        /// <summary>
        /// Get Ecom Clients from KYC Database by City ID (string - comma separated)
        /// </summary>
        public async Task<List<ClientModel>> GetEcomClients(string cityds)
        {
            try
            {
                await KycCon.OpenAsync();

                // Query from kyc.lss_ref_client table with filters
                string query = @"SELECT 
                                    CLNT_ID AS CLNT_ID,
                                    CONCAT(CLNT_NAME, ' - ', CLNT_ID) AS NameWithID
                                    FROM kyc.lss_ref_client
                                    WHERE CLNT_ID IS NOT NULL 
                                    AND (Is_Active = 1 OR Is_Active IS NULL)
                                    AND (Is_Deleted = 0 OR Is_Deleted IS NULL)
                                    ORDER BY CLNT_NAME;";

                var rs = await KycCon.QueryAsync<ClientModel>(query);
                await KycCon.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                if (KycCon.State == System.Data.ConnectionState.Open)
                    await KycCon.CloseAsync();

                throw new Exception($"Error fetching Ecom clients: {ex.Message}");
            }
        }





        public async Task<List<ClientModel>> GetRegularPickupList(int cityId)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@"SELECT c.`Client_p_id` AS Trans_Id
                                    ,c.`CLNT_ID` 
                                    ,c.`CLNT_NAME`
                                    ,c.`ADDRESS`
                                    ,c.`CONT_PERSON1`
                                    ,c.`Cell1`
                                    ,(SELECT GROUP_CONCAT(DISTINCT ca.LeopardID)  FROM `pms_trans_calendar` ca WHERE c.`Client_p_id` = ca.client_P_id  ) AS Cour_id
                                     FROM `pms_trans_client` c WHERE c.`City_id` = @city AND c.`CLNT_STATUS_CODE` = 'ACTIVE';";

                var rs = await Con.QueryAsync<ClientModel>(query, new { @city = cityId });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> AddClient(ClientModel model)
        {
            await Con.OpenAsync();
            var trans = await Con.BeginTransactionAsync();
            var affectedrows1 = 0;
            var affectedrows2 = 0;

            if (model.Trans_Id > 0)
            {
                var query = @"Update  pms_trans_client  Set CLNT_ID=@clntID,CLNT_NAME=@CLNT_NAME,clnt_branch=@clnt_branch,ACNT_OPEN_DATE=@aCNT_OPEN_DATE
                                       ,ADDRESS =@aDDRESS,ADDRESS2 =@aDDRESS2 ,LandMark=@landMark,CONT_PERSON1=@cONT_PERSON1,CLNT_STATUS_CODE=@cLNT_STATUS_CODE,
                                        City_id=@city_id,recovery_city=@recovery_city,Email=@email,Cell1=@cell1,RouteCode=@route,Sale_id=@sale_id,pd_shipment=@perDay_shipment,
                                        pd_weight=@perDay_weight,Updated_By=@updatedby,UpdatedDate = @updated_Date ,IsScheduleActive =  @isScheduleActive  Where Client_p_id = @tranId";

                await Con.ExecuteAsync(query, new
                {
                    @tranId = model.Trans_Id,
                    @clntID = model.CLNT_ID.PadLeft(6, '0'),
                    @CLNT_NAME = model.CLNT_NAME,
                    @clnt_branch = model.clnt_branch,
                    @aCNT_OPEN_DATE = model.ACNT_OPEN_DATE,
                    @aDDRESS = model.ADDRESS,
                    @aDDRESS2 = model.ADDRESS2,
                    @landMark = model.LandMark,
                    @cONT_PERSON1 = model.CONT_PERSON1,
                    @cLNT_STATUS_CODE = model.CLNT_STATUS_CODE,
                    @city_id = model.CityId,
                    @recovery_city = model.recovery_city,
                    @email = model.Email,
                    @cell1 = model.CPCell,
                    @route = model.RouteCode,
                    // @cour_id = model.Cour_id,
                    @sale_id = model.Sale_id,
                    @perDay_shipment = model.pd_shipment,
                    @perDay_weight = model.pd_weight,
                    @updatedby = model.CreatedBy,
                    @updated_Date = DateTime.Now,
                    @isScheduleActive = model.IsScheduleActive,
                },
            transaction: trans);


                await Con.ExecuteAsync($"DELETE FROM `pms_trans_calendar` WHERE `client_p_id` = {model.Trans_Id};", transaction: trans);

                foreach (var item in model.ClntCalendarDetail)
                {
                    var qry = @"
SET @CID = (SELECT IFNULL(MAX(ID),0)+ 1 AS ID FROM `pms_trans_calendar`);
INSERT INTO pms_trans_calendar  
                                     (id,client_p_id, day, start_time, end_time,ShipmentTypeId,VehicleTypeId,LeopardID,LeopardName) 
                                      VALUES  (@CID,@tranID, @Day, @STime, @ETime,@STID,@VTID,@leopID,@leopName);";


                    affectedrows2 = await Con.ExecuteAsync(qry, new
                    {
                        @tranID = model.Trans_Id,
                        @Day = item.day.ToUpper(),
                        @STime = item.start_time.ToString(),
                        @ETime = item.end_time.ToString(),
                        @STID = item.ShipmentTypeId,
                        @VTID = item.VehicleTypeId,
                        @leopID = item.LeopardID,
                        @leopName = item.LeopardName,

                    },
                    transaction: trans);
                }

                trans.Commit();
                await Con.CloseAsync();
                return "Success";
            }
            else
            {
                try
                {
                    var query = @"INSERT INTO  pms_trans_client  
                              ( CLNT_ID	,CLNT_NAME,clnt_branch,ACNT_OPEN_DATE,ADDRESS,ADDRESS2,LandMark,CONT_PERSON1,CLNT_STATUS_CODE,City_id,
                               recovery_city,Email,Cell1,RouteCode,Sale_id,pd_shipment,pd_weight,CreatedBy,Created_Date,IsScheduleActive) 

VALUES (
@clntID	,
@CLNT_NAME,
@clnt_branch,
@aCNT_OPEN_DATE,
@aDDRESS,
@aDDRESS2,
@landMark,
@cONT_PERSON1,
@cLNT_STATUS_CODE,
@city_id,
@recovery_city,
@email,
@cell1,
@route,
@sale_id,
@perDay_shipment,
@perDay_weight,
@Created_By,
@Created_Date,
@isScheduleActive);
SET @last_id = LAST_INSERT_ID();";


                    affectedrows1 = await Con.ExecuteAsync(query, new
                    {
                        @clntID = model.CLNT_ID.PadLeft(6, '0'),
                        @CLNT_NAME = model.CLNT_NAME,
                        @clnt_branch = model.clnt_branch,
                        @aCNT_OPEN_DATE = model.ACNT_OPEN_DATE,
                        @aDDRESS = model.ADDRESS,
                        @aDDRESS2 = model.ADDRESS2,
                        @landMark = model.LandMark,
                        @cONT_PERSON1 = model.CONT_PERSON1,
                        @cLNT_STATUS_CODE = model.CLNT_STATUS_CODE,
                        @city_id = model.CityId,
                        @recovery_city = model.recovery_city,
                        @email = model.Email,
                        @cell1 = model.CPCell,
                        @route = model.RouteCode,
                        //  @cour_id = model.Cour_id,
                        @sale_id = model.Sale_id,
                        @perDay_shipment = model.pd_shipment,
                        @perDay_weight = model.pd_weight,
                        @Created_By = model.CreatedBy,
                        @Created_Date = DateTime.Now,
                        @isScheduleActive = model.IsScheduleActive,
                    },
                    transaction: trans);

                    if (affectedrows1 > 0)
                    {
                        foreach (var item in model.ClntCalendarDetail)
                        {
                            var qry = @"
SET @CID = (SELECT IFNULL(MAX(ID),0)+ 1 AS ID FROM `pms_trans_calendar`);
INSERT INTO pms_trans_calendar  
                                     (id,client_p_id, day, start_time, end_time,ShipmentTypeId,VehicleTypeId,LeopardID,LeopardName)
                                      VALUES  (@CID,@last_id, @Day, @STime, @ETime,@STID,@VTID,@leopID,@leopName);";


                            affectedrows2 = await Con.ExecuteAsync(qry, new
                            {
                                @Day = item.day.ToUpper(),
                                @STime = item.start_time.ToString(),
                                @ETime = item.end_time.ToString(),
                                @STID = item.ShipmentTypeId,
                                @VTID = item.VehicleTypeId,
                                @leopID = item.LeopardID,
                                @leopName = item.LeopardName,
                            },
                        transaction: trans);
                        }

                        if (affectedrows2 > 0)
                        {
                            trans.Commit();
                            await Con.CloseAsync();
                            return "Success";
                        }

                        trans.Rollback();
                        await Con.CloseAsync();
                        return "Error";

                    }
                    else
                    {
                        trans.Rollback();
                        Con.Close();
                        return "Error";
                    }

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
        }

        public async Task<List<ClientCalendar>> GetClientCalendarInfo(int tranID)
        {
            try
            {
                await Con.OpenAsync();
                string query = $@" SELECT ca.id, ca.`client_p_id` ,ca.`day`,ca.`start_time`,ca.`end_time` FROM `pms_trans_calendar` ca
 WHERE ca.`client_p_id` = @tranID;";

                var rs = await Con.QueryAsync<ClientCalendar>(query, new { @tranID = tranID });
                await Con.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

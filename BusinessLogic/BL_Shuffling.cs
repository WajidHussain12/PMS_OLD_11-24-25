using DataRepository;
using IBusinessLogic;
using IDataRepository;
using Microsoft.Extensions.Configuration;
using Models;
using MySqlConnector;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using EPPlus = OfficeOpenXml;




namespace BusinessLogic
{
    public class BL_Shuffling : IShuffling
    {
        IShufflingRepo _IShufflingRepo;
        private readonly string _connectionString;


        public BL_Shuffling(IConfiguration configuration)
        {
            _IShufflingRepo = new ShufflingRepo();
            _connectionString = configuration.GetConnectionString("PMSConnectionString");

        }
        // Static constructor
        static BL_Shuffling()
        {
            // Encoding provider register karo
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // EPPlus license set karo
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        public BL_Shuffling()
        {
        }

        public async Task<ExcelUploadResult> UploadCallPickupData(MemoryStream fileStream, int userId)
        {
            var result = new ExcelUploadResult
            {
                Success = false,
                TotalRecords = 0,
                UpdatedRecords = 0,
                FailedRecords = 0
            };

            try
            {
                fileStream.Position = 0;

                using (var package = new ExcelPackage(fileStream))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        result.Message = "Excel file has no worksheets";
                        return result;
                    }

                    var worksheet = package.Workbook.Worksheets[0];

                    if (worksheet.Dimension == null)
                    {
                        result.Message = "Worksheet is empty";
                        return result;
                    }

                    int rowCount = worksheet.Dimension.Rows;

                    if (rowCount <= 1)
                    {
                        result.Message = "No data rows found";
                        return result;
                    }

                    result.TotalRecords = rowCount - 1;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            // Excel Column Mapping
                            var ticketId = worksheet.Cells[row, 1].Value?.ToString()?.Trim();      // id

                            if (string.IsNullOrWhiteSpace(ticketId))
                            {
                                result.FailedRecords++;
                                continue;
                            }

                            // Column 2: LocationName (skip - display only)
                            var clientId = worksheet.Cells[row, 3].Value?.ToString();              // ClientId
                            var clientName = worksheet.Cells[row, 4].Value?.ToString();            // ClientName
                            var contactPerson = worksheet.Cells[row, 5].Value?.ToString();         // CP_Name
                            var contactCell = worksheet.Cells[row, 6].Value?.ToString();           // CP_Cell
                            var address = worksheet.Cells[row, 7].Value?.ToString();               // Address
                            // Column 8: ShipmentType (skip - calculated)
                            // Column 9: Vehicle_Type (skip - reference)
                            var startTime = worksheet.Cells[row, 10].Value?.ToString();            // start_time
                            var endTime = worksheet.Cells[row, 11].Value?.ToString();              // end_time
                            var statusId = worksheet.Cells[row, 12].Value?.ToString();             // StatusID (PStatusID)
                            var statusName = worksheet.Cells[row, 13].Value?.ToString();           // Status Name (PStatus)
                            var reason = worksheet.Cells[row, 14].Value?.ToString();               // Reason
                            // Column 15: CourierName (skip - display only)

                            var updateSuccess = await UpdateCallPickupRecord(
                                ticketId, clientId, clientName, contactPerson,
                                contactCell, address, startTime, endTime,
                                statusId, statusName, reason, userId);

                            if (updateSuccess)
                                result.UpdatedRecords++;
                            else
                                result.FailedRecords++;
                        }
                        catch (Exception ex)
                        {
                            result.FailedRecords++;
                        }
                    }

                    result.Success = true;
                    result.Message = $"Processing complete! Total: {result.TotalRecords}, Updated: {result.UpdatedRecords}, Failed: {result.FailedRecords}";
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error: " + ex.Message;
            }

            return result;
        }

        private async Task<bool> UpdateCallPickupRecord(
            string ticketId, string clientId, string clientName, string contactPerson,
            string contactCell, string address, string startTime, string endTime,
            string statusId, string statusName, string reason, int userId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // 1. Get reasonId from reason description if exists
                    int? reasonId = null;
                    if (!string.IsNullOrEmpty(reason))
                    {
                        var reasonQuery = "SELECT id FROM pms_ref_reasons WHERE `desc` = @Reason LIMIT 1";
                        using (var reasonCmd = new MySqlCommand(reasonQuery, connection))
                        {
                            reasonCmd.Parameters.AddWithValue("@Reason", reason);
                            var reasonResult = await reasonCmd.ExecuteScalarAsync();
                            if (reasonResult != null)
                            {
                                reasonId = Convert.ToInt32(reasonResult);
                            }
                        }
                    }

                    // 2. Get current_status ID from status name if statusName is provided
                    int? currentStatusId = null;

                    // Pehle statusId ko try karo (Column 12)
                    if (!string.IsNullOrEmpty(statusId) && int.TryParse(statusId, out int parsedStatusId))
                    {
                        currentStatusId = parsedStatusId;
                    }
                    // Agar statusId nahi mila to statusName se find karo (Column 13)
                    else if (!string.IsNullOrEmpty(statusName))
                    {
                        var statusQuery = "SELECT id FROM pms_ref_status WHERE name = @StatusName AND is_active = 1 LIMIT 1";
                        using (var statusCmd = new MySqlCommand(statusQuery, connection))
                        {
                            statusCmd.Parameters.AddWithValue("@StatusName", statusName.Trim());
                            var statusResult = await statusCmd.ExecuteScalarAsync();
                            if (statusResult != null)
                            {
                                currentStatusId = Convert.ToInt32(statusResult);
                            }
                        }
                    }

                    // 3. Update pms_trans_pickup table
                    var query = @"UPDATE pms_trans_pickup 
                                 SET ClientId = @ClientId,
                                     ClientName = @ClientName,
                                     CP_Name = @ContactPerson,
                                     CP_Cell = @ContactCell,
                                     Address = @Address,
                                     start_time = @StartTime,
                                     end_time = @EndTime,
                                     current_status = @CurrentStatus,
                                     reasonId = @ReasonId,
                                     updated_by = @UserId,
                                     updated_on = NOW()
                                 WHERE id = @TicketId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@TicketId", ticketId);
                        cmd.Parameters.AddWithValue("@ClientId", string.IsNullOrEmpty(clientId) ? DBNull.Value : (object)clientId);
                        cmd.Parameters.AddWithValue("@ClientName", string.IsNullOrEmpty(clientName) ? DBNull.Value : (object)clientName);
                        cmd.Parameters.AddWithValue("@ContactPerson", string.IsNullOrEmpty(contactPerson) ? DBNull.Value : (object)contactPerson);
                        cmd.Parameters.AddWithValue("@ContactCell", string.IsNullOrEmpty(contactCell) ? DBNull.Value : (object)contactCell);
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? DBNull.Value : (object)address);
                        cmd.Parameters.AddWithValue("@StartTime", string.IsNullOrEmpty(startTime) ? DBNull.Value : (object)startTime);
                        cmd.Parameters.AddWithValue("@EndTime", string.IsNullOrEmpty(endTime) ? DBNull.Value : (object)endTime);
                        cmd.Parameters.AddWithValue("@CurrentStatus", currentStatusId.HasValue ? (object)currentStatusId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReasonId", reasonId.HasValue ? (object)reasonId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        var rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<CourierModel>> GetCouriers(int cityId)
        {
            try
            {
                return await _IShufflingRepo.GetCouriers(cityId);



            }
            catch(Exception ex)
            {
                return null;
            }


        }

        public async Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate ,  string statusID, string LocationID, int pTypeID)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<PickupListModel> objPT = await _IShufflingRepo.GetCallPickupData(cityId, fromDate, toDate ,  statusID,  LocationID,  pTypeID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }
        public async Task<List<PickupSummaryModel>> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<PickupSummaryModel> objPT = await _IShufflingRepo.GetCallPickupSummary(cityId, fromDate, toDate,  LocationID,  pTypeID);
                return objPT;


            }
            catch
            {
                return null;
            }


        }

        public async Task<string> ShuffleCourier(CallPickupModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _IShufflingRepo.ShuffleCourier(model);

            }
            catch (Exception ex)
            {

                message = ex.Message;
            }

            return message;
        }
        public async Task<string> ShuffleStatus(CallPickupModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _IShufflingRepo.ShuffleStatus(model);

            }
            catch (Exception ex)
            {

                message = ex.Message;
            }

            return message;
        }
        
        public async Task<FcmTokenModel> GetFcmToken(string courierId, int cityID)
        {
            try
            {

                FcmTokenModel obFcm = await _IShufflingRepo.GetFcmToken(courierId, cityID);
                return obFcm;


            }
            catch
            {
                return null;
            }


        }

        public async Task<List<PickupListModel>> GetCallPickupLogData(int ticketID)
        {
            try
            {
                
                List<PickupListModel> objPT = await _IShufflingRepo.GetCallPickupLogData(ticketID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }


  
    }
}

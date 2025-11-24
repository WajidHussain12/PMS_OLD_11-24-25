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
    public class BL_Client : IClient
    {
        IClientRepository _IClientRepo;

        public BL_Client()
        {
            _IClientRepo = new ClientRepository();
        }
        public async Task<ClientModel> GetClientInfo(uint cityId, string clientID,int recordID)
        {
            try
            {
                return await _IClientRepo.GetClientInfo(cityId, clientID, recordID);
            }
            catch 
            {
                return null;
            }
        }
        public async Task<List<CourierModel>> GetCouriers(uint cityId)
        {
            try
            {
                return await _IClientRepo.GetCouriers(cityId);



            }
            catch(Exception ex)
            {
                return null;
            }


        }
        public async Task<List<ClientModel>> GetClients(uint cityId)
        {
            try
            {
                return await _IClientRepo.GetClients(cityId);

            }
            catch (Exception ex)
            {
                return null;
            }


        }
        public async Task<List<ClientModel>> GetClients(string cityId)
        {
            try
            {
                return await _IClientRepo.GetClients(cityId);

            }
            catch (Exception ex)
            {
                return null;
            }
        }




        public async Task<List<ClientModel>> GetEcomClients(uint cityId)
        {
            try
            {
                return await _IClientRepo.GetEcomClients(cityId);

            }
            catch (Exception ex)
            {
                return null;
            }


        }
        public async Task<List<ClientModel>> GetEcomClients(string cityId)
        {
            try
            {
                return await _IClientRepo.GetEcomClients(cityId);

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<ClientModel> GetEcomClientInfo(uint cityId, string clientID, int recordID)
        {
            try
            {
                return await _IClientRepo.GetEcomClientInfo(cityId, clientID, recordID);
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public async Task<List<ClientModel>> GetRegularPickupList(int cityId)
        {
            try
            {
                return await _IClientRepo.GetRegularPickupList(cityId);

            }
            catch (Exception ex)
            {
                return null;
            }


        }
        public async Task<List<ClientCalendar>> GetClientCalendarInfo(int tranID)
        {
            try
            {
                return await _IClientRepo.GetClientCalendarInfo(tranID);

            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<string> AddClient(ClientModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _IClientRepo.AddClient(model);
              
            }
            catch (Exception ex)
            {
               
                message = ex.Message;
            }

            return message;
        }

    }
}

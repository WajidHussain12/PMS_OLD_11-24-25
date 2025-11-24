using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
    public interface IClientRepository
    {

        Task<ClientModel> GetClientInfo(uint cityId, string clientID,int recordID);
        Task<List<CourierModel>> GetCouriers(uint cityId);
        Task<List<ClientModel>> GetClients(uint cityId);
        Task<List<ClientModel>> GetClients(string cityId);
        Task<List<ClientModel>> GetRegularPickupList(int cityId);
        Task<List<ClientCalendar>> GetClientCalendarInfo(int tranID);
        Task<string> AddClient(ClientModel model);

        // NEW: Ecom Methods
        Task<List<ClientModel>> GetEcomClients(uint cityds);
        Task<List<ClientModel>> GetEcomClients(string cityId);
        Task<ClientModel> GetEcomClientInfo(uint cityId, string clientID, int recordID);

    }
}

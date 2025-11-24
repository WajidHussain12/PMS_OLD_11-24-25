using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessLogic
{
    public interface IClient
    {
        
        Task<ClientModel> GetClientInfo(uint cityId, string clientID, int recordID);
        Task<List<CourierModel>> GetCouriers(uint cityId);
        Task<List<ClientModel>> GetClients(uint cityId);
        Task<List<ClientModel>> GetClients(string cityId);
        Task<List<ClientModel>> GetRegularPickupList(int cityId);
        Task<string> AddClient(ClientModel model);
        Task<List<ClientCalendar>> GetClientCalendarInfo(int tranID);

        // Ecom Methods
        Task<List<ClientModel>> GetEcomClients(uint cityId);
        Task<List<ClientModel>> GetEcomClients(string cityId);
        Task<ClientModel> GetEcomClientInfo(uint cityId, string clientID, int recordID); // ⭐ NEW
    }
}

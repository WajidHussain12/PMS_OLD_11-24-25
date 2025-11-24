using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessLogic
{
    public interface ICityLogic
    {
        Task<List<CityModel>> FillAssignCities(int userid);
        Task<List<LocationModel>> FillLocationsByCity(int cityID, int Userid);
        Task<List<CityModel>> FillAssignCitiesByZone(int userid, int[] Zoneid);
      
    }
}

using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
    public interface ICityRepository
    {
        Task<List<CityModel>> FillAssignCities(int userid);
        Task<List<LocationModel>> FillLocationsByCity(int cityID, int UserId);
        Task<List<CityModel>> FillAssignCitiesByZone(int userid, int[] ZoneId);
    }
}

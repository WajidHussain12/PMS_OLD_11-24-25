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
    public class CityLogic : ICityLogic
    {
        ICityRepository _ICityRepo;

        public CityLogic()
        {
            _ICityRepo = new CityRepository();
        }
        public async Task<List<CityModel>> FillAssignCities(int userid)
        {
            try
            {
                List<CityModel> cityList = await _ICityRepo.FillAssignCities(userid);
                return cityList;


            }
            catch 
            {
                return null;
            }

            
        }
        public async Task<List<LocationModel>> FillLocationsByCity(int cityID,int UserId)
        {
            try
            {
                List<LocationModel> locationList = await _ICityRepo.FillLocationsByCity(cityID, UserId);
                return locationList;


            }
            catch
            {
                return null;
            }


        }
        
        public async Task<List<CityModel>> FillAssignCitiesByZone(int userid, int[] Zoneid)
        {
            try
            {
                List<CityModel> cityList = await _ICityRepo.FillAssignCitiesByZone(userid, Zoneid);
                return cityList;


            }
            catch(Exception ex)
            {
                return null;
            }


        }
        
    }
}

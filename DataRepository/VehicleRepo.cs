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
  public  class VehicleRepo: IVehicleRepo
    {
        private MySqlConnection _con;
        public VehicleRepo()
        {
            _con = Sql_Helper.GetConnection();

        }

        public async Task<List<VehicleModel>> GetVehicles()
        {
            await _con.OpenAsync();
            var cities = await _con.QueryAsync<VehicleModel>(@"SELECT id AS VID,NAME AS VName FROM `pms_ref_vehicletype` v WHERE v.`is_available` = 1 ORDER BY VName  ASC;");
            await _con.CloseAsync();
            return cities.ToList();
        }
    }
}

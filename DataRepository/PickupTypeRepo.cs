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
  public  class PickupTypeRepo : IPickupTypeRepo
    {
        private MySqlConnection _con;
        public PickupTypeRepo()
        {
            _con = Sql_Helper.GetConnection();

        }

        public async Task<List<PickupTypeModel>> GetPickupTypeList()
        {
            await _con.OpenAsync();
            var pType = await _con.QueryAsync<PickupTypeModel>(@"SELECT * FROM `pms_ref_pickuptype` WHERE `is_active` = 1;");
            await _con.CloseAsync();
            return pType.ToList();
        }
    }
}

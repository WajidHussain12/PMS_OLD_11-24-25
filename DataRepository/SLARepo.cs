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
  public  class SLARepo : ISLARepo
    {
        private MySqlConnection _con;
        public SLARepo()
        {
            _con = Sql_Helper.GetConnection();

        }

        public async Task<List<SLA_Model>> GetSLAList()
        {
            await _con.OpenAsync();
            var cities = await _con.QueryAsync<SLA_Model>(@"SELECT * FROM  `pms_sla`  WHERE is_active = 1 ORDER BY `Name`  ASC;");
            await _con.CloseAsync();
            return cities.ToList();
        }
    }
}

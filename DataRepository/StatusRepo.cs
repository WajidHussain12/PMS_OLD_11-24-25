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
  public  class StatusRepo : IStatusRepo
    {
        private MySqlConnection _con;
        public StatusRepo()
        {
            _con = Sql_Helper.GetConnection();

        }

        public async Task<List<StatusModel>> GetStatusList()
        {
            await _con.OpenAsync();
            var status = await _con.QueryAsync<StatusModel>(@"SELECT * FROM  `pms_ref_status`  WHERE is_active = 1 ORDER BY id  ASC;") ;
            status = status.Append(new StatusModel {id=0,name="All" });
            status = status.OrderBy(x => x.id);
             await _con.CloseAsync();

            return status.ToList();
        }
    }
}

using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
   public interface ISLARepo
    {
        Task<List<SLA_Model>> GetSLAList();
    }
}

using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessLogic
{
    public interface ISLA
    {
        Task<List<SLA_Model>> GetSLAList();
    }
}

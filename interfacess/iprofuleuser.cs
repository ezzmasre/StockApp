using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.models;

namespace api.interfacess
{
    public interface ipprofiles
    {
        Task<List<Stock>> getuserprofilestocks(Appuser user);
    }
}
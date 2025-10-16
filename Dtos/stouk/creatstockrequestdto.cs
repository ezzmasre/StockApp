using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.stouk
{
    public class creatstockrequestdto
    {

        public string symbol { get; set; } = string.Empty;
        public string companyname { get; set; } = string.Empty;
        public string industry { get; set; } = string.Empty;


        public decimal parchase { get; set; }

        public decimal lastdiv { get; set; }
        public long marketcap { get; set; }

    }
}
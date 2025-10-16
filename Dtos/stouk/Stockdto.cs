using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.conntent;

namespace api.Dtos.stouk
{
    public class Stockdto
    {
        public int id { get; set; }
        public string symbol { get; set; } = string.Empty;
        public string companyname { get; set; } = string.Empty;
        public string industry { get; set; } = string.Empty;


        public decimal parchase { get; set; }

        public decimal lastdiv { get; set; }
        public long marketcap { get; set; }
        public List<comeentdto> comments { get; set; }

    }
}
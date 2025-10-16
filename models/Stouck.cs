using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.models
{
    [Table("Stock")]

    public class Stock
    {
        public int id { get; set; }
        public string symbol { get; set; } = string.Empty;
        public string companyname { get; set; } = string.Empty;
        public string industry { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal parchase { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal lastdiv { get; set; }
        public long marketcap { get; set; }
        public List<Comment> comments { get; set; } = new List<Comment>();
        public List<appuserstock> appuserstocks { get; set; } = new List<appuserstock>();


    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.models
{
    [Table("appuserstock")]
    public class appuserstock
    {
        public string Appuserid { get; set; }
        public int stockid { get; set; }
        public Appuser appusers { get; set; }
        public Stock stocks { get; set; }

    }
}
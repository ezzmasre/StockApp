using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.models
{
    public class Comment
    {  public int id { get; set; }
        public string title { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
          
        public DateTime creaton { get; set; } = DateTime.Now;
        public int? stockid { get; set; }
        public Stock? Stock { get; set; }

    }
}
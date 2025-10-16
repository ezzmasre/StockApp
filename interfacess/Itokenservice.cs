using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.models;

namespace api.interfacess
{
    public interface Itokenservice
    {
        public string creattoken(Appuser a);
    }
}
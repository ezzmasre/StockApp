using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.interfacess;
using api.models;
using Microsoft.EntityFrameworkCore;

namespace api.repostery
{
    public class profilesrepostry : ipprofiles
    {
        private readonly Applectiondbcontext _context;
        public profilesrepostry(Applectiondbcontext a)
        {
            _context = a;

        }

        public async Task<List<Stock>> getuserprofilestocks(Appuser user)
        {
            return await _context.appuserstocks.Where(u => u.Appuserid == user.Id).Select(stock => new Stock
            {
                id = stock.stockid,
                symbol = stock.stocks.symbol,
                companyname = stock.stocks.companyname,
                parchase = stock.stocks.parchase
            }).ToListAsync();
        }
    }
}
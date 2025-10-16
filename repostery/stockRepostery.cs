using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Dtos.stouk;
using api.interfacess;
using api.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.repostery
{
    public class stockRepostery : IStockrepostery
    {
        private readonly Applectiondbcontext _context;
        public stockRepostery(Applectiondbcontext context)

        {
            _context = context;
        }

        public async Task<Stock> creatasync(Stock stockmodel)
        {
            await _context.Stock.AddAsync(stockmodel);
            await _context.SaveChangesAsync();
            return stockmodel;

        }

        public async Task<Stock?> deleateasync(int id)
        {
            var stouckmodel = await _context.Stock.FirstOrDefaultAsync(x => x.id == id);
            if (stouckmodel == null)
                return null;
            _context.Stock.Remove(stouckmodel);
            await _context.SaveChangesAsync();
            return stouckmodel;
        }

        public async Task<List<Stock>> getalllasnc()
        {
            return await _context.Stock.Include(c => c.comments).ToListAsync();
        }

        public async Task<List<Stock>?> getalllbyquare(string symbol, string company)
        {
            var query = _context.Stock.AsQueryable();

            // Apply filters if parameters are provided
            if (!string.IsNullOrEmpty(symbol))
            {
                query = query.Where(s => s.symbol == symbol);
            }

            if (!string.IsNullOrEmpty(company))
            {
                query = query.Where(s => s.companyname == company);
            }

            // Execute the query and return the results
            return await query.ToListAsync();

        }

        public async Task<Stock?> getbyidasync(int id)
        {
            var q = _context.Stock.AsQueryable();
            q = q.Where(s => s.id == id);
            return (Stock?)q;
            //return await _context.Stock.Include(c => c.comments).FirstOrDefaultAsync(i => i.id == id);
        }

        public Task<bool> stockexixt(int id)
        {
            return _context.Stock.AnyAsync(c => c.id == id);
        }

        public async Task<Stock?> updateasync(int id, updatestuckrequestdto tockdto)
        {
            var stouckmodel = await _context.Stock.FirstOrDefaultAsync(x => x.id == id);
            if (stouckmodel == null)
                return null;
            stouckmodel.symbol = tockdto.symbol;
            stouckmodel.companyname = tockdto.companyname;


            stouckmodel.lastdiv = tockdto.lastdiv;
            stouckmodel.industry = tockdto.industry;
            stouckmodel.marketcap = tockdto.marketcap;
            stouckmodel.parchase = tockdto.parchase;
            await _context.SaveChangesAsync();

            return stouckmodel;

        }
    }
}
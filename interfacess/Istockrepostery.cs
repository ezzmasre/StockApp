using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.stouk;
using api.models;

namespace api.interfacess
{
    public interface IStockrepostery
    {
        Task<List<Stock>> getalllasnc();
        Task<List<Stock?>> getalllbyquare(String symbol, string company);

        Task<Stock?> getbyidasync(int id);
        Task<Stock> creatasync(Stock stockmodel);
        Task<Stock?> updateasync(int id, updatestuckrequestdto tockdto);
        Task<Stock?> deleateasync(int id);

        Task<bool> stockexixt(int id);




    }
}
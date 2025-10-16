using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.stouk;
using api.models;

namespace api.Mappers
{
    public static class StockMappers
    {
        public static Stockdto tostocktdo(this Stock stockmodel)
        {
            return new Stockdto
            {
                id = stockmodel.id,
                symbol = stockmodel.symbol,
                companyname = stockmodel.companyname
                ,
                lastdiv = stockmodel.lastdiv,
                industry = stockmodel.industry,
                marketcap = stockmodel.marketcap,
                parchase = stockmodel.parchase,
                comments = stockmodel.comments.Select(c => c.tocommentdto()).ToList()

            };
        }
        public static Stock tostockfromrequestdto(this creatstockrequestdto stockmodel)
        {
            return new Stock
            {
                symbol = stockmodel.symbol,
                companyname = stockmodel.companyname
                ,
                lastdiv = stockmodel.lastdiv,
                industry = stockmodel.industry,
                marketcap = stockmodel.marketcap,
                parchase = stockmodel.parchase
            };
        }

    }
}
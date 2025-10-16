using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.conntent;
using api.models;
using Microsoft.AspNetCore.Components.Web;


namespace api.Mappers
{
    public static class Commentmapper
    {
        public static comeentdto tocommentdto(this Comment stockmodel)
        {
            return new comeentdto
            {
                id = stockmodel.id,
                content = stockmodel.content,
                creaton = stockmodel.creaton,
                title = stockmodel.title,
                stockid = stockmodel.stockid


            };
        }
        public static Comment tocreatcoment(this creatcommentdto stockmodel, int id)
        {
            return new Comment
            {

                content = stockmodel.content,

                title = stockmodel.title,
                stockid = id


            };
        }
        public static Comment toupdate(this creatcommentdto stockmodel)
        {
            return new Comment
            {

                content = stockmodel.content,

                title = stockmodel.title,



            };
        }
    }
}
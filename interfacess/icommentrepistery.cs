using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.models;

namespace api.interfacess
{
    public interface icommentrepistery
    {
        Task<List<Comment>> getalllasnc();
        Task<Comment?> getbyid(int id);
        Task<Comment> creatasnc(Comment come);
        Task<Comment?> update(int id, Comment come);
        Task<Comment?> deleat(int id);


    }
}
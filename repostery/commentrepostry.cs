using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.interfacess;
using api.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.repostery
{
    public class commentrepostry : icommentrepistery
    {
        private readonly Applectiondbcontext _context;
        public commentrepostry(Applectiondbcontext dbs)
        {
            _context = dbs;

        }

        public async Task<Comment> creatasnc(Comment come)
        {
            await _context.comments.AddAsync(come);
            _context.SaveChanges();
            return come;
        }

        public async Task<Comment?> deleat(int id)
        {
            var com = await _context.comments.FindAsync(id);
            if (com == null)
                return null;
            _context.comments.Remove(com);
            await _context.SaveChangesAsync();
            return com;
        }

        public async Task<List<Comment>> getalllasnc()
        {
            return await _context.comments.ToListAsync();
        }

        public async Task<Comment?> getbyid(int id)
        {
            return await _context.comments.FindAsync(id);
        }

        public async Task<Comment?> update(int id, Comment come)
        {
            var flag = await _context.comments.FindAsync(id);
            if (flag == null)

                return null;

            flag.title = come.title;
            flag.content = come.content;
            await _context.SaveChangesAsync();
            return flag;
        }
    }
}
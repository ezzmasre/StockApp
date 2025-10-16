using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.data
{
    public class Applectiondbcontext : IdentityDbContext<Appuser>
    {
        public Applectiondbcontext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }
        public DbSet<Stock> Stock { get; set; }
        public DbSet<Comment> comments { get; set; }
        public DbSet<appuserstock> appuserstocks { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure the many-to-many relationship
            builder.Entity<appuserstock>(x => x.HasKey(p => new { p.Appuserid, p.stockid }));
            builder.Entity<appuserstock>()
                .HasOne(u => u.appusers)
                .WithMany(u => u.appuserstocks)
                .HasForeignKey(p => p.Appuserid);
            builder.Entity<appuserstock>()
                .HasOne(u => u.stocks)
                .WithMany(u => u.appuserstocks)
                .HasForeignKey(p => p.stockid);

            // Seed roles with static IDs
            List<IdentityRole> roles = new List<IdentityRole>
{
    new IdentityRole
    {
        Id = "d7b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e6f", // Static GUID for Admin
        Name = "Admin",
        NormalizedName = "ADMIN"
    },
    new IdentityRole
    {
        Id = "e8b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e7g", // Static GUID for User
        Name = "User",
        NormalizedName = "USER"
    }
};

            builder.Entity<IdentityRole>().HasData(roles);
        }


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sportify_2.Models;

using Microsoft.EntityFrameworkCore;

namespace Sportify_2.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Musica> Musicas { get; set; }
    }
}
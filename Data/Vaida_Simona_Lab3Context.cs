using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vaida_Simona_Lab3.Models;

namespace Vaida_Simona_Lab3.Data
{
    public class Vaida_Simona_Lab3Context : DbContext
    {
        public Vaida_Simona_Lab3Context (DbContextOptions<Vaida_Simona_Lab3Context> options)
            : base(options)
        {
        }

        public DbSet<Vaida_Simona_Lab3.Models.Book> Book { get; set; } = default!;
        public DbSet<Vaida_Simona_Lab3.Models.Publisher> Publisher { get; set; } = default!;

        public DbSet<Vaida_Simona_Lab3.Models.Author> Author { get; set; } = default!;
    }
}

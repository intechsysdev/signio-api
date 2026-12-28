using IBM.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Signio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Signio.DataBase
{
    public class ApplicationDbContext : DbContext
    {
        private readonly string _connection;
        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    )
        : base(options)
        {

        }
        public ApplicationDbContext(string connection)
        {
            _connection = connection;
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseDb2(
                 _connection, p => p.SetServerInfo(IBMDBServerType.AS400, IBMDBServerVersion.AS400_07_01));
        }

        public DbSet<OnbCreacionE> onb_creacion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OnbCreacionE>().HasNoKey();
            

        }
    }
}

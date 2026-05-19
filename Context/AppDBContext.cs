using ApiPersona.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ApiPersona.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }

        public DbSet<Person> Persons { get; set; }
    }
}

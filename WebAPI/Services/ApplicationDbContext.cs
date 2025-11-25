using Microsoft.EntityFrameworkCore;
using WebAPI.Model;

namespace WebAPI.Services
{

    public class ApplicationDbContext : DbContext
    {
     
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
            {
            }

            public DbSet<Event> Events { get; set; }
            // Add DbSets for your entities

        }
    
    }

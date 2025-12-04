using FabrykaModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FabrykaModels
{
    public class FabrykaDbContext : IdentityDbContext
    {
        public FabrykaDbContext(DbContextOptions<FabrykaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hala> Hale { get; set; }
        public DbSet<Maszyna> Maszyny { get; set; }
        public DbSet<Operator> Operatorzy { get; set; }
    }
}

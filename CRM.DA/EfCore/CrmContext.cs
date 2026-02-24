using CRM.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace CRM.DA.EfCore
{
    public class CrmContext : DbContext
    {
        public CrmContext(DbContextOptions<CrmContext> options) : base(options)
        {
        }

        public DbSet<Lead> Leads { get; set; }
        public DbSet<ActionHistory> ActionHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ActionHistory>()
                .HasOne(h => h.Lead)
                .WithMany(l => l.History)
                .HasForeignKey(h => h.LeadId);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CRM.Models
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Khai báo các bảng trong Database
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Interaction> Interactions { get; set; }
        public DbSet<Opportunity> Opportunities { get; set; }

        // THÊM DÒNG NÀY: Để lưu các giai đoạn của phễu chăm sóc
        public DbSet<OpportunityStage> OpportunityStages { get; set; }
        public DbSet<ActivityCategory> ActivityCategories { get; set; }
        public DbSet<OpportunityActivity> OpportunityActivities { get; set; }
    }
}
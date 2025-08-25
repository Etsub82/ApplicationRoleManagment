using ApplicationRoleManagement.Models;
using ApplicationRoleManagement.Models.Grouprole;
using Microsoft.EntityFrameworkCore;

namespace ApplicationRoleManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<ApplicationModel> Applications { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<ApplicationGroup> ApplicationGroups { get; set; }
        public DbSet<RoleModel> Roles { get; set; }
        public DbSet<Models.GroupRole> GroupRoles { get; set; }


        // If you need a many-to-many join table with extra fields, you can create GroupRole class
        // public DbSet<GroupRole> GroupRoles { get; set; } // Uncomment if GroupRole exists

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed default roles
            modelBuilder.Entity<RoleModel>().HasData(
                new RoleModel { Id = 1, Name = "AddEmployee" },
                new RoleModel { Id = 2, Name = "AddRole" },
                new RoleModel { Id = 3, Name = "PermitUser" },
                new RoleModel { Id = 4, Name = "AddGroup" },
                new RoleModel { Id = 5, Name = "ManageITProject" }
            );

            // Configure many-to-many relationships if needed (optional)
            // modelBuilder.Entity<ApplicationGroup>()
            //     .HasMany(g => g.Roles)
            //     .WithMany(r => r.ApplicationGroups);
        }
    }
}

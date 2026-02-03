using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Entities.KYCs;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Domain.Entities.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BTJAlpha.Persistance.Extensions
{
    public static class DbContextModelCreatingExtension
    {
        public static void ConfigureAssessment(this ModelBuilder builder)
        {
            foreach (var property in builder.Model.GetEntityTypes()

            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }

            foreach (var property in builder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.Name is "LastModifiedBy" or "CreatedBy" or "DeletedBy"))
            {
                property.SetColumnType("nvarchar(128)");
            }
            #region UserRelated
            builder.Entity<RolePermission>(b =>
            {
                b.ToTable("RolePermissions");

                b.HasOne(x => x.Role).WithMany(x => x.RolePermissions).HasForeignKey(x => x.RoleId);
            });

            builder.Entity<UserPermission>().ToTable("UserPermissions");

            builder.Entity<UserRole>(b =>
            {
                b.ToTable("UserRoles");

                b.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
                b.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
            });
            #endregion
            builder.Entity<Client>(b =>
            {
                b.HasOne(c => c.Address)
                 .WithMany()
                 .HasForeignKey(a => a.AddressId) // Address is the dependent table    
                 .OnDelete(DeleteBehavior.Cascade);       // If Client is deleted, Address is deleted
            });
            builder.Entity<Client>(b =>
            {
                b.HasOne(c => c.Kyc)
                 .WithMany()
                 .HasForeignKey(a => a.KycId) // Address is the dependent table    
                 .OnDelete(DeleteBehavior.Cascade);       // If Client is deleted, Address is deleted
            });
            // 4. Client & Project Relationship
            builder.Entity<Project>()
                .HasOne(p => p.Client)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Restrict); // Don't delete projects automatically

            // 5. Project & Milestones
            builder.Entity<ProjectMilestone>()
                .HasOne(m => m.Project)
                .WithMany(p => p.Milestones)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // 6. Invoice Relationships
            builder.Entity<Invoice>(b =>
            {
                b.HasOne(i => i.Client).WithMany(c => c.Invoices).HasForeignKey(i => i.ClientId).OnDelete(DeleteBehavior.Restrict);
                b.HasOne(i => i.Project).WithMany(p => p.Invoices).HasForeignKey(i => i.ProjectId).OnDelete(DeleteBehavior.Restrict);
            });

            // 7. Meeting Relationships
            builder.Entity<Meeting>(b =>
            {
                b.HasOne(x => x.Project).WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.SetNull);
                b.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.SetNull);
            });

            // 8. Enum Conversions (Store enums as strings for readability)
            builder.Entity<Project>().Property(e => e.Status).HasConversion<string>();
            builder.Entity<Project>().Property(e => e.BillingType).HasConversion<string>();
            builder.Entity<Invoice>().Property(e => e.Status).HasConversion<string>();
            builder.Entity<Lead>().Property(e => e.Status).HasConversion<string>();

            builder.Entity<Meeting>(b =>
            {
                // Keep the history safe: Deleting a meeting doesn't delete the client
                b.HasOne(x => x.Client)
                 .WithMany() // Or Client.Meetings if you add the collection to Client.cs
                 .HasForeignKey(x => x.ClientId)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Project)
                 .WithMany()
                 .HasForeignKey(x => x.ProjectId)
                 .OnDelete(DeleteBehavior.Restrict);

                // Store status as a string in DB (Scheduled, Completed, etc.)
                b.Property(e => e.Status)
                 .HasConversion<string>()
                 .HasMaxLength(50);

                // Ensure large text fields are handled correctly
                b.Property(e => e.MeetingSummary).HasColumnType("nvarchar(max)");
                b.Property(e => e.NextSteps).HasColumnType("nvarchar(max)");
                b.Property(e => e.Location).HasMaxLength(500);
            });
            builder.Entity<Meeting>()
            .HasOne(x => x.Client)
            .WithMany(c => c.Meetings) // Links the history
            .HasForeignKey(x => x.ClientId);
            builder.Entity<KYC>(b =>
            {
                b.HasOne(k => k.Bank)
                 .WithMany()
                 .HasForeignKey(k => k.BankId);
            });

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        var converter = new ValueConverter<DateTime, DateTime>(
                            v => v,
                            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                        );
                        property.SetValueConverter(converter);
                    }
                }
            }
        }
    }
}

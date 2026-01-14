using BTJAlpha.Application.Interfaces;
using BTJAlpha.Application.Interfaces.Common;
using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Persistance.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using YourProject.Domain.Entities.Meetings;

namespace BTJAlpha.Persistance.Contexts
{
    public class ApplicationDbContext : AuditableContext
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeService _dateTimeService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _currentUserService = currentUserService;
            _dateTimeService = dateTimeService;
            _httpContextAccessor = httpContextAccessor;
        }

        #region Tables
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Meeting> Meetings { get; set; }

        #endregion

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
        {


            var changedEntities = ChangeTracker.Entries<IAuditableEntity>().ToList();

            foreach (var entry in changedEntities)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.ClrType == typeof(DateTime) || property.Metadata.ClrType == typeof(DateTime?))
                    {
                        if (property.CurrentValue is DateTime dateTimeValue)
                        {
                            var offset = GetTimezoneOffset();
                            property.CurrentValue = SafeConvertToUtc(dateTimeValue, offset);
                        }
                    }
                }

                if (entry.Entity is IFullAuditableEntity fullAuditableEntity && fullAuditableEntity.IsDeleted && entry.State != EntityState.Deleted)
                {
                    fullAuditableEntity.DeletedOn = _dateTimeService.NowUtc;
                    fullAuditableEntity.DeletedBy = _currentUserService.UserId;

                    continue;
                }

                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedOn = _dateTimeService.NowUtc;
                        entry.Entity.CreatedBy = _currentUserService.UserId ?? string.Empty;
                        break;

                    case EntityState.Modified:
                        entry.Entity.LastModifiedOn = _dateTimeService.NowUtc;
                        entry.Entity.LastModifiedBy = _currentUserService.UserId;
                        break;
                }
            }

            if (_currentUserService.UserId == null)
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            else
            {
                return await base.SaveAuditChangesAsync(_currentUserService.UserId, cancellationToken);
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ConfigureAssessment();
        }

        private TimeSpan GetTimezoneOffset()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Items.ContainsKey("TimezoneOffset"))
            {
                var offsetValue = httpContext.Items["TimezoneOffset"]?.ToString();
                if (double.TryParse(offsetValue, out var offset))
                    return TimeSpan.FromHours(offset);
            }
            return TimeSpan.Zero;
        }

        private static DateTime SafeConvertToUtc(DateTime dateTime, TimeSpan offset)
        {
            DateTime result;
            try
            {
                if (dateTime.Kind == DateTimeKind.Utc)
                {
                    return dateTime;
                }

                result = DateTime.SpecifyKind(dateTime - offset, DateTimeKind.Utc);
            }
            catch (ArgumentOutOfRangeException)
            {
                result = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
            }
            return result;
        }

    }
}

using Microsoft.EntityFrameworkCore;
using HRAdmin.Models;
using HRAdmin.Models.AuditLogs;
using HRAdmin.Models.EmailGroups;
using HRAdmin.Models.EmailNotifications;
using HRAdmin.Models.MarginCalls;
using HRAdmin.Models.MarginFormulas;

namespace HRAdmin.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<EmailNotification> EmailNotifications { get; set; }
        public DbSet<MarginFormula> MarginFormulas { get; set; }
        public DbSet<MarginCall> MarginCall { get; set; }
        public DbSet<MarginCallMTM> MarginCallMTM { get; set; }
        public DbSet<MarginCallEOD> MarginCallEOD { get; set; }
        public DbSet<LoginAttempt> LoginAttempt { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<EmailGroup> EmailGroup { get; set; }
        public DbSet<ClientEmailDBResult> ClientEmailDBResult { get; set; }
        public DbSet<StoplossOrderDetailDBResult> StoplossOrderDetailDBResult { get; set; }
        public DbSet<IMProductMTMDBResult> IMProductMTMDBResult { get; set; }
        public DbSet<IMProductEODDBResult> IMProductEODDBResult { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IMProductMTMDBResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<IMProductEODDBResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<StoplossOrderDetailDBResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<ClientEmailDBResult>().HasNoKey().ToView(null);

            // Declare that this entity has no primary key
            modelBuilder.Entity<MarginCall>()
                .HasNoKey()
                .Ignore(u => u.EODTriggerFlag)
                .Ignore(u => u.MTMTriggerFlag)
                .Ignore(u => u.MarginCallFlag)
                .Ignore(u => u.ModifiedDatetime)
                .Ignore(u => u.Remarks)
                .Ignore(u => u.Type);

            modelBuilder.Entity<MarginCallMTM>()
                .HasNoKey()
                .Ignore(u => u.MarginCallFlag)
                .Ignore(u => u.InsertedDatetime)
                .Ignore(u => u.ModifiedDatetime)
                .Ignore(u => u.EmailTo)
                .Ignore(u => u.Remarks)
                .Ignore(u => u.Type);
                //.Property(e => e.MTMTriggerDatetime)
                //    .HasColumnName("MTMTriggerDatetime");

        modelBuilder.Entity<MarginCallEOD>()
                .HasNoKey()
                .Ignore(u => u.MarginCallFlag)
                .Ignore(u => u.InsertedDatetime)
                .Ignore(u => u.ModifiedDatetime)
                .Ignore(u => u.EmailTo)
                .Ignore(u => u.Remarks)
                .Ignore(u => u.Type);
        }
    }
}

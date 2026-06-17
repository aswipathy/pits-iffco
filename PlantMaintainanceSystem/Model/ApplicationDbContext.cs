using System;
using Microsoft.EntityFrameworkCore;

namespace TestApplication.Model
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<PlantSection> PlantSections { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssueHistory> IssueHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("USERS");
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.UserID).HasColumnName("USER_ID").HasColumnType("NUMBER(10)");
                entity.Property(e => e.Username).HasColumnName("USERNAME").HasColumnType("VARCHAR2(100)").IsRequired();
                entity.Property(e => e.Password).HasColumnName("PASSWORD_HASH").HasColumnType("VARCHAR2(256)").IsRequired();
                entity.Property(e => e.Role).HasColumnName("ROLE").HasColumnType("VARCHAR2(50)").IsRequired();
                entity.Property(e => e.Email).HasColumnName("EMAIL").HasColumnType("VARCHAR2(200)").IsRequired();
                entity.Property(e => e.FullName).HasColumnName("FULL_NAME").HasColumnType("VARCHAR2(200)").IsRequired();
                entity.Property(e => e.Department).HasColumnName("DEPARTMENT").HasColumnType("VARCHAR2(100)");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasColumnType("NUMBER(1)").HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("TIMESTAMP").HasDefaultValueSql("SYSTIMESTAMP");
                entity.HasIndex(e => e.Username).HasName("UX_USERS_USERNAME").IsUnique();
                entity.HasIndex(e => e.Email).HasName("UX_USERS_EMAIL").IsUnique();
            });

            modelBuilder.Entity<PlantSection>(entity =>
            {
                entity.ToTable("PLANT_SECTIONS");
                entity.HasKey(e => e.SectionID);
                entity.Property(e => e.SectionID).HasColumnName("SECTION_ID").HasColumnType("NUMBER(10)");
                entity.Property(e => e.SectionName).HasColumnName("SECTION_NAME").HasColumnType("VARCHAR2(150)").IsRequired();
                entity.Property(e => e.SectionCode).HasColumnName("SECTION_CODE").HasColumnType("VARCHAR2(20)");
                entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasColumnType("VARCHAR2(500)");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasColumnType("NUMBER(1)").HasDefaultValue(true);
                entity.HasIndex(e => e.SectionName).HasName("UX_PLANT_SECTIONS_NAME").IsUnique();
                entity.HasIndex(e => e.SectionCode).HasName("UX_PLANT_SECTIONS_CODE").IsUnique();
            });

            modelBuilder.Entity<Issue>(entity =>
            {
                entity.ToTable("ISSUES");
                entity.HasKey(e => e.IssueID);
                entity.Property(e => e.IssueID).HasColumnName("ISSUE_ID").HasColumnType("NUMBER(15)");
                entity.Property(e => e.Title).HasColumnName("TITLE").HasColumnType("VARCHAR2(200)").IsRequired();
                entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasColumnType("CLOB").IsRequired();
                entity.Property(e => e.SectionID).HasColumnName("SECTION_ID").HasColumnType("NUMBER(10)");
                entity.Property(e => e.EquipmentID).HasColumnName("EQUIPMENT_ID").HasColumnType("VARCHAR2(100)").IsRequired();
                entity.Property(e => e.LocationTag).HasColumnName("LOCATION_TAG").HasColumnType("VARCHAR2(150)");
                entity.Property(e => e.IssueType).HasColumnName("ISSUE_TYPE").HasColumnType("VARCHAR2(50)").IsRequired();
                entity.Property(e => e.Severity).HasColumnName("SEVERITY").HasColumnType("VARCHAR2(20)").IsRequired();
                entity.Property(e => e.Status).HasColumnName("STATUS").HasColumnType("VARCHAR2(30)").IsRequired().HasDefaultValue(IssueStatuses.New);
                entity.Property(e => e.ReportedBy).HasColumnName("REPORTED_BY").HasColumnType("NUMBER(10)");
                entity.Property(e => e.AssignedTo).HasColumnName("ASSIGNED_TO").HasColumnType("NUMBER(10)");
                entity.Property(e => e.AttachmentPath).HasColumnName("ATTACHMENT_PATH").HasColumnType("VARCHAR2(500)");
                entity.Property(e => e.ResolutionNotes).HasColumnName("RESOLUTION_NOTES").HasColumnType("CLOB");
                entity.Property(e => e.DateCreated).HasColumnName("DATE_CREATED").HasColumnType("TIMESTAMP").HasDefaultValueSql("SYSTIMESTAMP");
                entity.Property(e => e.ReportedAt).HasColumnName("REPORTED_AT").HasColumnType("TIMESTAMP").HasDefaultValueSql("SYSTIMESTAMP");
                entity.Property(e => e.AssignedAt).HasColumnName("ASSIGNED_AT").HasColumnType("TIMESTAMP");
                entity.Property(e => e.ResolvedAt).HasColumnName("RESOLVED_AT").HasColumnType("TIMESTAMP");
                entity.Property(e => e.IsArchived).HasColumnName("IS_ARCHIVED").HasColumnType("NUMBER(1)").HasDefaultValue(false);
                entity.HasOne(e => e.PlantSection).WithMany(e => e.Issues).HasForeignKey(e => e.SectionID).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Reporter).WithMany(e => e.ReportedIssues).HasForeignKey(e => e.ReportedBy).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Assignee).WithMany(e => e.AssignedIssues).HasForeignKey(e => e.AssignedTo).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(e => e.Status).HasName("IX_ISSUES_STATUS");
                entity.HasIndex(e => e.Severity).HasName("IX_ISSUES_SEVERITY");
                entity.HasIndex(e => e.SectionID).HasName("IX_ISSUES_SECTION_ID");
            });

            modelBuilder.Entity<IssueHistory>(entity =>
            {
                entity.ToTable("ISSUE_HISTORY");
                entity.HasKey(e => e.HistoryID);
                entity.Property(e => e.HistoryID).HasColumnName("HISTORY_ID").HasColumnType("NUMBER(15)");
                entity.Property(e => e.IssueID).HasColumnName("ISSUE_ID").HasColumnType("NUMBER(15)");
                entity.Property(e => e.ModifiedBy).HasColumnName("CHANGED_BY").HasColumnType("NUMBER(10)");
                entity.Property(e => e.OldStatus).HasColumnName("OLD_STATUS").HasColumnType("VARCHAR2(30)");
                entity.Property(e => e.Status).HasColumnName("NEW_STATUS").HasColumnType("VARCHAR2(30)").IsRequired();
                entity.Property(e => e.ChangeDescription).HasColumnName("CHANGE_NOTE").HasColumnType("VARCHAR2(1000)");
                entity.Property(e => e.Timestamp).HasColumnName("CHANGED_AT").HasColumnType("TIMESTAMP").HasDefaultValueSql("SYSTIMESTAMP");
                entity.HasOne(e => e.Issue).WithMany(e => e.Histories).HasForeignKey(e => e.IssueID).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ModifiedByUser).WithMany(e => e.IssueHistories).HasForeignKey(e => e.ModifiedBy).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PlantSection>().HasData(
                new PlantSection { SectionID = 1, SectionName = "Ammonia", SectionCode = "AMM", Description = "Ammonia production section", IsActive = true },
                new PlantSection { SectionID = 2, SectionName = "Urea", SectionCode = "URE", Description = "Urea production section", IsActive = true },
                new PlantSection { SectionID = 3, SectionName = "Power Plant", SectionCode = "PWR", Description = "Captive power generation and distribution", IsActive = true },
                new PlantSection { SectionID = 4, SectionName = "Water Treatment", SectionCode = "WTR", Description = "Water treatment and utility support", IsActive = true },
                new PlantSection { SectionID = 5, SectionName = "Utilities", SectionCode = "UTL", Description = "Shared plant utility services", IsActive = true });

            // ── Seed accounts with known passwords ───────────────────────────
            // admin    → Admin@123
            // reporter → Reporter@123
            // engineer → Engineer@123
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, Username = "admin",    Password = "AQAAAAEAACcQAAAAEGPqyukd8kmF5BeFpK2dPkTxyWTh9CrCQw6UcsnTyBMEZl1mcbB1W8QbRnnN2LetDg==", Role = RoleNames.Admin,    Email = "admin@iffco.local",    FullName = "Plant Manager",        Department = "Operations", IsActive = true, CreatedAt = new DateTime(2026, 6, 1) },
                new User { UserID = 2, Username = "reporter", Password = "AQAAAAEAACcQAAAAEGBrVuqAOnaR2EI60rSH6yC7RBlHyJH7k9tig4f9CCLMoKzdEaox0MX0vgtkvRGqsw==", Role = RoleNames.Reporter, Email = "reporter@iffco.local", FullName = "Plant Reporter",       Department = "Production", IsActive = true, CreatedAt = new DateTime(2026, 6, 1) },
                new User { UserID = 3, Username = "engineer", Password = "AQAAAAEAACcQAAAAEJb1c5MWQKUXk0WIV5At73dnkd4dp9Fsw9RqlfkWqQZ/mLY8hkI5Rb3BN2T8G6NSEQ==", Role = RoleNames.Engineer, Email = "engineer@iffco.local", FullName = "Maintenance Engineer", Department = "Mechanical", IsActive = true, CreatedAt = new DateTime(2026, 6, 1) });
        }
    }
}

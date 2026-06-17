using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestApplication.Model;

namespace TestApplication.Repository
{
    /// <summary>
    /// Data-access operations scoped to the Engineer Dashboard.
    /// All queries are filtered to a single engineer (assigneeId) and exclude archived issues.
    /// </summary>
    public interface IEngineerDashboardRepository
    {
        /// <summary>
        /// Returns a fully-populated <see cref="EngineerDashboardViewModel"/> containing
        /// workload metrics and the filtered, sorted issue list for the given engineer.
        /// </summary>
        Task<EngineerDashboardViewModel> GetDashboardAsync(
            int    assigneeId,
            string filterStatus,
            string filterSeverity,
            string sortBy,
            int    overdueDays = 7);
    }

    public class EngineerDashboardRepository : IEngineerDashboardRepository
    {
        private readonly ApplicationDbContext _db;

        public EngineerDashboardRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<EngineerDashboardViewModel> GetDashboardAsync(
            int    assigneeId,
            string filterStatus,
            string filterSeverity,
            string sortBy,
            int    overdueDays = 7)
        {
            // ── 1. Base query: non-archived issues assigned to this engineer ──
            IQueryable<Issue> baseQuery = _db.Issues
                .Where(i => i.AssignedTo == assigneeId && !i.IsArchived);

            // ── 2. Metric counts (run against unfiltered base) ────────────────
            DateTime overdueThreshold = DateTime.Now.AddDays(-overdueDays);

            List<Issue> allAssigned = await baseQuery
                .AsNoTracking()
                .ToListAsync();

            int totalAssigned  = allAssigned.Count;
            int inProgressCount = allAssigned.Count(i => i.Status == IssueStatuses.InProgress);
            int pendingCount    = allAssigned.Count(i => i.Status == IssueStatuses.Assigned);
            int resolvedCount   = allAssigned.Count(i => i.Status == IssueStatuses.Resolved);
            int overdueCount    = allAssigned.Count(i =>
                i.Status != IssueStatuses.Resolved &&
                i.Status != IssueStatuses.Closed   &&
                i.AssignedAt.HasValue               &&
                i.AssignedAt.Value < overdueThreshold);
            int criticalCount = allAssigned.Count(i => i.Severity == "Critical");
            int highCount     = allAssigned.Count(i => i.Severity == "High");

            // ── 3. Apply optional filters for the issue table ─────────────────
            IQueryable<Issue> filteredQuery = _db.Issues
                .Include(i => i.PlantSection)
                .Where(i => i.AssignedTo == assigneeId && !i.IsArchived);

            if (!string.IsNullOrEmpty(filterStatus))
                filteredQuery = filteredQuery.Where(i => i.Status == filterStatus);

            if (!string.IsNullOrEmpty(filterSeverity))
                filteredQuery = filteredQuery.Where(i => i.Severity == filterSeverity);

            // ── 4. Sorting (C# 7.3 compatible if/else) ───────────────────────
            if (sortBy == "severity")
                filteredQuery = filteredQuery.OrderByDescending(i => i.Severity).ThenByDescending(i => i.ReportedAt);
            else if (sortBy == "status")
                filteredQuery = filteredQuery.OrderBy(i => i.Status).ThenByDescending(i => i.ReportedAt);
            else if (sortBy == "section")
                filteredQuery = filteredQuery.OrderBy(i => i.PlantSection.SectionName).ThenByDescending(i => i.ReportedAt);
            else
                filteredQuery = filteredQuery.OrderByDescending(i => i.ReportedAt);

            List<Issue> issues = await filteredQuery.AsNoTracking().ToListAsync();

            // ── 5. Fetch engineer identity ────────────────────────────────────
            User engineer = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserID == assigneeId);

            string engineerName = engineer != null ? engineer.FullName : "Unknown";
            string department   = engineer != null ? (engineer.Department ?? string.Empty) : string.Empty;

            EngineerDashboardViewModel vm = new EngineerDashboardViewModel();
            vm.EngineerName    = engineerName;
            vm.Department      = department;
            vm.TotalAssigned   = totalAssigned;
            vm.InProgressCount = inProgressCount;
            vm.PendingCount    = pendingCount;
            vm.ResolvedCount   = resolvedCount;
            vm.OverdueCount    = overdueCount;
            vm.OverdueDays     = overdueDays;
            vm.CriticalCount   = criticalCount;
            vm.HighCount       = highCount;
            vm.AssignedIssues  = issues;
            vm.FilterStatus    = filterStatus;
            vm.FilterSeverity  = filterSeverity;
            vm.SortBy          = sortBy;
            return vm;
        }
    }
}

using System;
using System.Collections.Generic;

namespace TestApplication.Model
{
    /// <summary>
    /// ViewModel for the Engineer Dashboard view.
    /// Carries personal workload metrics and the paginated list of issues assigned to the logged-in engineer.
    /// </summary>
    public class EngineerDashboardViewModel
    {
        public EngineerDashboardViewModel()
        {
            AssignedIssues = new List<Issue>();
        }

        // ── Engineer identity ─────────────────────────────────────────────────
        public string EngineerName { get; set; }
        public string Department   { get; set; }

        // ── Workload metric cards ─────────────────────────────────────────────
        /// <summary>Total non-archived issues currently assigned to this engineer.</summary>
        public int TotalAssigned { get; set; }

        /// <summary>Issues with status "In Progress".</summary>
        public int InProgressCount { get; set; }

        /// <summary>Issues that are still Assigned (not yet started).</summary>
        public int PendingCount { get; set; }

        /// <summary>Issues resolved by this engineer.</summary>
        public int ResolvedCount { get; set; }

        /// <summary>
        /// Issues that were Assigned more than <see cref="OverdueDays"/> days ago
        /// and are still not Resolved or Closed.
        /// </summary>
        public int OverdueCount { get; set; }

        /// <summary>SLA threshold in days (configurable; default 7).</summary>
        public int OverdueDays { get; set; } = 7;

        // ── Critical / High severity quick-count ─────────────────────────────
        public int CriticalCount { get; set; }
        public int HighCount      { get; set; }

        // ── Issue list (filtered to this engineer) ────────────────────────────
        public List<Issue> AssignedIssues { get; set; }

        // ── Active filter state (round-trip for the filter bar) ───────────────
        public string FilterStatus   { get; set; }
        public string FilterSeverity { get; set; }
        public string SortBy         { get; set; }
    }
}

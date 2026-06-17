using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApplication.Model;
using TestApplication.Repository;

namespace TestApplication.Controller
{
    /// <summary>
    /// Handles the personalised Engineer Dashboard.
    /// Only users with the "Engineer" or "Assignee" role may access this controller.
    /// </summary>
    [Authorize(Roles = "Engineer,Assignee")]
    public class DashboardController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly IEngineerDashboardRepository _dashboardRepo;
        private readonly ApplicationDbContext         _dbContext;

        public DashboardController(
            IEngineerDashboardRepository dashboardRepo,
            ApplicationDbContext         dbContext)
        {
            _dashboardRepo = dashboardRepo;
            _dbContext     = dbContext;
        }

        // ── GET /Dashboard/Index ─────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index(
            string filterStatus   = null,
            string filterSeverity = null,
            string sortBy         = null)
        {
            int currentUserId = GetCurrentUserId();

            EngineerDashboardViewModel model = await _dashboardRepo.GetDashboardAsync(
                assigneeId    : currentUserId,
                filterStatus  : filterStatus,
                filterSeverity: filterSeverity,
                sortBy        : sortBy);

            return View(model);
        }

        // ── POST /Dashboard/UpdateStatus ─────────────────────────────────────
        /// <summary>
        /// Allows the engineer to update an issue status to "In Progress" or "Resolved"
        /// directly from the dashboard row. A history entry is written in the same transaction.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(long issueId, string newStatus, string changeNote)
        {
            // ── Server-side validation ────────────────────────────────────────
            if (newStatus != IssueStatuses.InProgress && newStatus != IssueStatuses.Resolved)
            {
                TempData["Error"] = "Engineers may only set status to \"In Progress\" or \"Resolved\".";
                return RedirectToAction(nameof(Index));
            }

            if (newStatus == IssueStatuses.Resolved && string.IsNullOrWhiteSpace(changeNote))
            {
                TempData["Error"] = "A change note (resolution summary) is required when marking an issue as Resolved.";
                return RedirectToAction(nameof(Index));
            }

            int currentUserId = GetCurrentUserId();

            Issue issue = await _dbContext.Issues
                .FirstOrDefaultAsync(i =>
                    i.IssueID    == issueId       &&
                    i.AssignedTo == currentUserId  &&
                    !i.IsArchived);

            if (issue == null)
            {
                return NotFound();
            }

            // ── Guard: only allow forward-progression ─────────────────────────
            if (issue.Status == IssueStatuses.Resolved || issue.Status == IssueStatuses.Closed)
            {
                TempData["Error"] = "This issue is already resolved or closed and cannot be updated.";
                return RedirectToAction(nameof(Index));
            }

            string oldStatus = issue.Status;
            issue.Status = newStatus;

            if (newStatus == IssueStatuses.InProgress && issue.AssignedAt == null)
                issue.AssignedAt = DateTime.Now;

            if (newStatus == IssueStatuses.Resolved)
                issue.ResolvedAt = DateTime.Now;

            // ── History log in the same EF change-set (same transaction) ──────
            IssueHistory history = new IssueHistory
            {
                IssueID           = issue.IssueID,
                ModifiedBy        = currentUserId,
                OldStatus         = oldStatus,
                Status            = newStatus,
                ChangeDescription = string.IsNullOrWhiteSpace(changeNote)
                                        ? $"Status changed to \"{newStatus}\" by engineer."
                                        : changeNote.Trim(),
                Timestamp         = DateTime.Now
            };
            _dbContext.IssueHistories.Add(history);

            // Single SaveChangesAsync → Oracle commits both rows atomically.
            await _dbContext.SaveChangesAsync();

            TempData["Message"] = $"Issue #{issueId} has been updated to \"{newStatus}\".";
            return RedirectToAction(nameof(Index));
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private int GetCurrentUserId()
        {
            string value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out int id) ? id : 0;
        }
    }
}

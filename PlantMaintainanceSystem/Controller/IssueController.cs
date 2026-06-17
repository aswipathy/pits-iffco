using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TestApplication.Model;

namespace TestApplication.Controller
{
    [Authorize]
    public class IssueController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly AppSettings _appSettings;

        public IssueController(ApplicationDbContext dbContext, IHostingEnvironment hostingEnvironment, IOptions<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _appSettings = appSettings.Value;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? sectionID, string severity, string status, string sortBy)
        {
            IQueryable<Issue> query = _dbContext.Issues
                .Include(i => i.PlantSection)
                .Include(i => i.Reporter)
                .Include(i => i.Assignee)
                .Where(i => !i.IsArchived);

            int currentUserId = GetCurrentUserId();
            if (User.IsInRole(RoleNames.Reporter))
            {
                query = query.Where(i => i.ReportedBy == currentUserId);
            }
            else if (IsEngineerRole() && !User.IsInRole(RoleNames.Admin))
            {
                query = query.Where(i => i.AssignedTo == currentUserId);
            }

            if (sectionID.HasValue)
            {
                query = query.Where(i => i.SectionID == sectionID.Value);
            }

            if (!string.IsNullOrEmpty(severity))
            {
                query = query.Where(i => i.Severity == severity);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(i => i.Status == status);
            }

            query = ApplySorting(query, sortBy);

            IssueListViewModel model = new IssueListViewModel();
            model.Issues = await query.AsNoTracking().ToListAsync();
            model.PlantSections = await BuildPlantSectionItems(sectionID);
            model.SeverityLevels = BuildSeverityItems(severity);
            model.Statuses = BuildStatusItems(status, true);
            model.SectionID = sectionID;
            model.Severity = severity;
            model.Status = status;
            model.SortBy = sortBy;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            Issue issue = await _dbContext.Issues
                .Include(i => i.PlantSection)
                .Include(i => i.Reporter)
                .Include(i => i.Assignee)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.IssueID == id);

            if (issue == null)
            {
                return NotFound();
            }

            if (!CanViewIssue(issue))
            {
                return Forbid();
            }

            IssueDetailsViewModel model = new IssueDetailsViewModel();
            model.Issue = issue;
            model.Histories = await _dbContext.IssueHistories
                .Include(h => h.ModifiedByUser)
                .Where(h => h.IssueID == id)
                .OrderByDescending(h => h.Timestamp)
                .AsNoTracking()
                .ToListAsync();

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Reporter,Admin")]
        public async Task<IActionResult> Create()
        {
            IssueCreateViewModel model = new IssueCreateViewModel();
            await PopulateCreateLists(model);
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Reporter,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IssueCreateViewModel model)
        {
            await ValidateAttachment(model.Attachment);

            if (!ModelState.IsValid)
            {
                await PopulateCreateLists(model);
                return View(model);
            }

            DateTime now = DateTime.Now;
            Issue issue = new Issue();
            issue.Title = model.Title;
            issue.Description = model.Description;
            issue.EquipmentID = model.EquipmentID;
            issue.LocationTag = model.LocationTag;
            issue.SectionID = model.SectionID;
            issue.IssueType = model.IssueType;
            issue.Severity = model.Severity;
            issue.Status = IssueStatuses.New;
            issue.ReportedBy = GetCurrentUserId();
            issue.DateCreated = now;
            issue.ReportedAt = now;
            issue.IsArchived = false;
            issue.AttachmentPath = await SaveAttachment(model.Attachment);

            _dbContext.Issues.Add(issue);
            await _dbContext.SaveChangesAsync();

            IssueHistory history = BuildHistory(issue.IssueID, null, IssueStatuses.New, "Issue logged in PITS.");
            _dbContext.IssueHistories.Add(history);
            await _dbContext.SaveChangesAsync();

            TempData["Message"] = "Issue has been logged successfully.";
            return RedirectToAction("Details", new { id = issue.IssueID });
        }

        [HttpGet]
        [Authorize(Roles = "Assignee,Engineer,Admin")]
        public async Task<IActionResult> Edit(long id)
        {
            Issue issue = await _dbContext.Issues
                .Include(i => i.PlantSection)
                .Include(i => i.Reporter)
                .Include(i => i.Assignee)
                .FirstOrDefaultAsync(i => i.IssueID == id && !i.IsArchived);

            if (issue == null)
            {
                return NotFound();
            }

            if (!CanEditIssue(issue))
            {
                return Forbid();
            }

            IssueEditViewModel model = new IssueEditViewModel();
            model.IssueID = issue.IssueID;
            model.Title = issue.Title;
            model.CurrentStatus = issue.Status;
            model.CurrentSeverity = issue.Severity;
            model.Status = issue.Status;
            model.Severity = issue.Severity;
            model.AssignedTo = issue.AssignedTo;
            model.ResolutionNotes = issue.ResolutionNotes;
            await PopulateEditLists(model);

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Assignee,Engineer,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IssueEditViewModel model)
        {
            Issue issue = await _dbContext.Issues.FirstOrDefaultAsync(i => i.IssueID == model.IssueID && !i.IsArchived);
            if (issue == null)
            {
                return NotFound();
            }

            if (!CanEditIssue(issue))
            {
                return Forbid();
            }

            ValidateStatusChange(issue, model);

            if (!ModelState.IsValid)
            {
                model.Title = issue.Title;
                model.CurrentStatus = issue.Status;
                model.CurrentSeverity = issue.Severity;
                await PopulateEditLists(model);
                return View(model);
            }

            string oldStatus = issue.Status;
            bool statusChanged = !string.Equals(issue.Status, model.Status, StringComparison.OrdinalIgnoreCase);
            bool assignmentChanged = issue.AssignedTo != model.AssignedTo;

            if (User.IsInRole(RoleNames.Admin))
            {
                issue.AssignedTo = model.AssignedTo;
                issue.Severity = model.Severity;
                if (assignmentChanged && issue.AssignedTo.HasValue && issue.Status == IssueStatuses.New)
                {
                    issue.Status = IssueStatuses.Assigned;
                    issue.AssignedAt = DateTime.Now;
                }
                else
                {
                    issue.Status = model.Status;
                }
            }
            else
            {
                issue.Status = model.Status;
            }

            if (issue.Status == IssueStatuses.Assigned && issue.AssignedAt == null)
            {
                issue.AssignedAt = DateTime.Now;
            }

            if (issue.Status == IssueStatuses.Resolved && issue.ResolvedAt == null)
            {
                issue.ResolvedAt = DateTime.Now;
            }

            issue.ResolutionNotes = model.ResolutionNotes;

            if (statusChanged || assignmentChanged)
            {
                IssueHistory history = BuildHistory(issue.IssueID, oldStatus, issue.Status, model.ChangeDescription);
                _dbContext.IssueHistories.Add(history);
            }

            await _dbContext.SaveChangesAsync();
            TempData["Message"] = "Issue update has been saved.";
            return RedirectToAction("Details", new { id = issue.IssueID });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(long id)
        {
            Issue issue = await _dbContext.Issues.FirstOrDefaultAsync(i => i.IssueID == id);
            if (issue == null)
            {
                return NotFound();
            }

            string oldStatus = issue.Status;
            issue.Status = IssueStatuses.Closed;
            issue.IsArchived = true;

            IssueHistory history = BuildHistory(issue.IssueID, oldStatus, IssueStatuses.Closed, "Issue archived by Admin for audit-preserving closure.");
            _dbContext.IssueHistories.Add(history);
            await _dbContext.SaveChangesAsync();

            TempData["Message"] = "Issue has been archived.";
            return RedirectToAction("Index");
        }

        private IQueryable<Issue> ApplySorting(IQueryable<Issue> query, string sortBy)
        {
            if (sortBy == "severity")
            {
                return query.OrderByDescending(i => i.Severity).ThenByDescending(i => i.ReportedAt);
            }

            if (sortBy == "section")
            {
                return query.OrderBy(i => i.PlantSection.SectionName).ThenByDescending(i => i.ReportedAt);
            }

            if (sortBy == "status")
            {
                return query.OrderBy(i => i.Status).ThenByDescending(i => i.ReportedAt);
            }

            return query.OrderByDescending(i => i.ReportedAt);
        }

        private bool CanViewIssue(Issue issue)
        {
            int currentUserId = GetCurrentUserId();
            if (User.IsInRole(RoleNames.Admin))
            {
                return true;
            }

            if (User.IsInRole(RoleNames.Reporter) && issue.ReportedBy == currentUserId)
            {
                return true;
            }

            return IsEngineerRole() && issue.AssignedTo == currentUserId;
        }

        private bool CanEditIssue(Issue issue)
        {
            if (User.IsInRole(RoleNames.Admin))
            {
                return true;
            }

            return IsEngineerRole() && issue.AssignedTo == GetCurrentUserId();
        }

        private bool IsEngineerRole()
        {
            return User.IsInRole(RoleNames.Assignee) || User.IsInRole(RoleNames.Engineer);
        }

        private int GetCurrentUserId()
        {
            string value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId;
            if (!int.TryParse(value, out userId))
            {
                return 0;
            }

            return userId;
        }

        private IssueHistory BuildHistory(long issueId, string oldStatus, string newStatus, string note)
        {
            IssueHistory history = new IssueHistory();
            history.IssueID = issueId;
            history.ModifiedBy = GetCurrentUserId();
            history.OldStatus = oldStatus;
            history.Status = newStatus;
            history.ChangeDescription = note;
            history.Timestamp = DateTime.Now;
            return history;
        }

        private async Task PopulateCreateLists(IssueCreateViewModel model)
        {
            model.PlantSections = await BuildPlantSectionItems(model.SectionID);
            model.SeverityLevels = BuildSeverityItems(model.Severity);
            model.IssueTypes = BuildIssueTypeItems(model.IssueType);
        }

        private async Task PopulateEditLists(IssueEditViewModel model)
        {
            model.Statuses = BuildStatusItems(model.Status, false);
            model.Severities = BuildSeverityItems(model.Severity);
            model.Assignees = await BuildAssigneeItems(model.AssignedTo);
        }

        private async Task<List<SelectListItem>> BuildPlantSectionItems(int? selected)
        {
            List<SelectListItem> items = await _dbContext.PlantSections
                .Where(s => s.IsActive)
                .OrderBy(s => s.SectionName)
                .Select(s => new SelectListItem { Value = s.SectionID.ToString(), Text = s.SectionName, Selected = selected.HasValue && s.SectionID == selected.Value })
                .ToListAsync();

            items.Insert(0, new SelectListItem { Value = string.Empty, Text = "All plant sections" });
            return items;
        }

        private List<SelectListItem> BuildSeverityItems(string selected)
        {
            return BuildItems(new string[] { "Low", "Medium", "High", "Critical" }, selected, "All severities");
        }

        private List<SelectListItem> BuildIssueTypeItems(string selected)
        {
            return BuildItems(new string[] { "Mechanical", "Electrical", "Instrumentation", "Operational", "Safety" }, selected, "Select issue type");
        }

        private List<SelectListItem> BuildStatusItems(string selected, bool includeAll)
        {
            string first = includeAll ? "All statuses" : "Select status";
            return BuildItems(new string[] { IssueStatuses.New, IssueStatuses.Assigned, IssueStatuses.InProgress, IssueStatuses.Resolved, IssueStatuses.Closed }, selected, first);
        }

        private List<SelectListItem> BuildItems(string[] values, string selected, string firstText)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Value = string.Empty, Text = firstText });

            foreach (string value in values)
            {
                items.Add(new SelectListItem { Value = value, Text = value, Selected = value == selected });
            }

            return items;
        }

        private async Task<List<SelectListItem>> BuildAssigneeItems(int? selected)
        {
            List<SelectListItem> items = await _dbContext.Users
                .Where(u => u.IsActive && (u.Role == RoleNames.Assignee || u.Role == RoleNames.Engineer))
                .OrderBy(u => u.FullName)
                .Select(u => new SelectListItem { Value = u.UserID.ToString(), Text = u.FullName + " (" + u.Department + ")", Selected = selected.HasValue && u.UserID == selected.Value })
                .ToListAsync();

            items.Insert(0, new SelectListItem { Value = string.Empty, Text = "Unassigned" });
            return items;
        }

        private void ValidateStatusChange(Issue issue, IssueEditViewModel model)
        {
            if (!User.IsInRole(RoleNames.Admin))
            {
                if (model.Status != IssueStatuses.InProgress && model.Status != IssueStatuses.Resolved)
                {
                    ModelState.AddModelError("Status", "Assignees can update status only to In Progress or Resolved.");
                }

                if (string.IsNullOrWhiteSpace(model.ResolutionNotes) && model.Status == IssueStatuses.Resolved)
                {
                    ModelState.AddModelError("ResolutionNotes", "Resolution notes are required before marking an issue as Resolved.");
                }
            }

            if (User.IsInRole(RoleNames.Admin) && model.Status == IssueStatuses.Assigned && !model.AssignedTo.HasValue)
            {
                ModelState.AddModelError("AssignedTo", "An assignee is required when status is Assigned.");
            }
        }

        private async Task ValidateAttachment(IFormFile attachment)
        {
            await Task.FromResult(0);
            if (attachment == null || attachment.Length == 0)
            {
                return;
            }

            long maxBytes = _appSettings.MaxFileSizeMB * 1024L * 1024L;
            if (attachment.Length > maxBytes)
            {
                ModelState.AddModelError("Attachment", "Attachment must be " + _appSettings.MaxFileSizeMB + " MB or smaller.");
            }

            string extension = Path.GetExtension(attachment.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".pdf")
            {
                ModelState.AddModelError("Attachment", "Only JPG, PNG, and PDF attachments are allowed.");
            }
        }

        private async Task<string> SaveAttachment(IFormFile attachment)
        {
            if (attachment == null || attachment.Length == 0)
            {
                return null;
            }

            string uploadRoot = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadRoot))
            {
                Directory.CreateDirectory(uploadRoot);
            }

            string extension = Path.GetExtension(attachment.FileName).ToLowerInvariant();
            string storedFileName = Guid.NewGuid().ToString("N") + extension;
            string physicalPath = Path.Combine(uploadRoot, storedFileName);

            using (FileStream stream = new FileStream(physicalPath, FileMode.Create))
            {
                await attachment.CopyToAsync(stream);
            }

            return "/uploads/" + storedFileName;
        }
    }
}

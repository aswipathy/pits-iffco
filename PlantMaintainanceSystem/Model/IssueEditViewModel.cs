using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TestApplication.Model
{
    public class IssueEditViewModel
    {
        public IssueEditViewModel()
        {
            Statuses = new List<SelectListItem>();
            Severities = new List<SelectListItem>();
            Assignees = new List<SelectListItem>();
        }

        public long IssueID { get; set; }
        public string Title { get; set; }
        public string CurrentStatus { get; set; }
        public string CurrentSeverity { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public string Severity { get; set; }
        public int? AssignedTo { get; set; }

        [StringLength(2000)]
        public string ResolutionNotes { get; set; }

        [Required(ErrorMessage = "A change note is required for audit history.")]
        [StringLength(1000)]
        public string ChangeDescription { get; set; }

        public IEnumerable<SelectListItem> Statuses { get; set; }
        public IEnumerable<SelectListItem> Severities { get; set; }
        public IEnumerable<SelectListItem> Assignees { get; set; }
    }
}

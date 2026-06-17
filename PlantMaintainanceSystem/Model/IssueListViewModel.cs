using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TestApplication.Model
{
    public class IssueListViewModel
    {
        public IssueListViewModel()
        {
            Issues = new List<Issue>();
            PlantSections = new List<SelectListItem>();
            SeverityLevels = new List<SelectListItem>();
            Statuses = new List<SelectListItem>();
        }

        public IEnumerable<Issue> Issues { get; set; }
        public IEnumerable<SelectListItem> PlantSections { get; set; }
        public IEnumerable<SelectListItem> SeverityLevels { get; set; }
        public IEnumerable<SelectListItem> Statuses { get; set; }
        public int? SectionID { get; set; }
        public string Severity { get; set; }
        public string Status { get; set; }
        public string SortBy { get; set; }
    }
}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TestApplication.Model
{
    public class IssueCreateViewModel
    {
        public IssueCreateViewModel()
        {
            PlantSections = new List<SelectListItem>();
            SeverityLevels = new List<SelectListItem>();
            IssueTypes = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Equipment ID is required.")]
        [StringLength(100)]
        public string EquipmentID { get; set; }

        [StringLength(150)]
        public string LocationTag { get; set; }

        [Required(ErrorMessage = "Plant section is required.")]
        public int SectionID { get; set; }

        [Required(ErrorMessage = "Issue type is required.")]
        public string IssueType { get; set; }

        [Required(ErrorMessage = "Severity is required.")]
        public string Severity { get; set; }

        public IFormFile Attachment { get; set; }

        public IEnumerable<SelectListItem> PlantSections { get; set; }
        public IEnumerable<SelectListItem> SeverityLevels { get; set; }
        public IEnumerable<SelectListItem> IssueTypes { get; set; }
    }
}

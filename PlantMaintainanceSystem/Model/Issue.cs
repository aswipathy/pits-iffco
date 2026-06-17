using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestApplication.Model
{
    [Table("ISSUES")]
    public class Issue
    {
        public Issue()
        {
            Histories = new HashSet<IssueHistory>();
        }

        [Key]
        [Column("ISSUE_ID")]
        public long IssueID { get; set; }

        [Required]
        [StringLength(200)]
        [Column("TITLE")]
        public string Title { get; set; }

        [Required]
        [Column("DESCRIPTION", TypeName = "CLOB")]
        public string Description { get; set; }

        [Required]
        [StringLength(100)]
        [Column("EQUIPMENT_ID")]
        public string EquipmentID { get; set; }

        [StringLength(150)]
        [Column("LOCATION_TAG")]
        public string LocationTag { get; set; }

        [Required]
        [StringLength(50)]
        [Column("ISSUE_TYPE")]
        public string IssueType { get; set; }

        [Required]
        [StringLength(20)]
        [Column("SEVERITY")]
        public string Severity { get; set; }

        [Required]
        [StringLength(30)]
        [Column("STATUS")]
        public string Status { get; set; }

        [Column("DATE_CREATED")]
        public DateTime DateCreated { get; set; }

        [Column("REPORTED_AT")]
        public DateTime ReportedAt { get; set; }

        [Column("ASSIGNED_AT")]
        public DateTime? AssignedAt { get; set; }

        [Column("RESOLVED_AT")]
        public DateTime? ResolvedAt { get; set; }

        [Column("IS_ARCHIVED")]
        public bool IsArchived { get; set; }

        [Column("SECTION_ID")]
        public int SectionID { get; set; }

        [Column("REPORTED_BY")]
        public int ReportedBy { get; set; }

        [Column("ASSIGNED_TO")]
        public int? AssignedTo { get; set; }

        [StringLength(500)]
        [Column("ATTACHMENT_PATH")]
        public string AttachmentPath { get; set; }

        [Column("RESOLUTION_NOTES", TypeName = "CLOB")]
        public string ResolutionNotes { get; set; }

        [ForeignKey("SectionID")]
        public PlantSection PlantSection { get; set; }

        [ForeignKey("ReportedBy")]
        public User Reporter { get; set; }

        [ForeignKey("AssignedTo")]
        public User Assignee { get; set; }

        public ICollection<IssueHistory> Histories { get; set; }
    }
}

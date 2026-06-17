using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestApplication.Model
{
    [Table("ISSUE_HISTORY")]
    public class IssueHistory
    {
        [Key]
        [Column("HISTORY_ID")]
        public long HistoryID { get; set; }

        [Column("ISSUE_ID")]
        public long IssueID { get; set; }

        [Column("CHANGED_BY")]
        public int ModifiedBy { get; set; }

        [StringLength(30)]
        [Column("OLD_STATUS")]
        public string OldStatus { get; set; }

        [Required]
        [StringLength(30)]
        [Column("NEW_STATUS")]
        public string Status { get; set; }

        [StringLength(1000)]
        [Column("CHANGE_NOTE")]
        public string ChangeDescription { get; set; }

        [Column("CHANGED_AT")]
        public DateTime Timestamp { get; set; }

        [ForeignKey("IssueID")]
        public Issue Issue { get; set; }

        [ForeignKey("ModifiedBy")]
        public User ModifiedByUser { get; set; }
    }
}

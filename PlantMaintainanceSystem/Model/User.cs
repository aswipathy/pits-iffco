using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestApplication.Model
{
    [Table("USERS")]
    public class User
    {
        public User()
        {
            ReportedIssues = new HashSet<Issue>();
            AssignedIssues = new HashSet<Issue>();
            IssueHistories = new HashSet<IssueHistory>();
        }

        [Key]
        [Column("USER_ID")]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        [Column("USERNAME")]
        public string Username { get; set; }

        [Required]
        [StringLength(256)]
        [Column("PASSWORD_HASH")]
        public string Password { get; set; }

        [Required]
        [StringLength(50)]
        [Column("ROLE")]
        public string Role { get; set; }

        [Required]
        [StringLength(200)]
        [Column("EMAIL")]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        [Column("FULL_NAME")]
        public string FullName { get; set; }

        [StringLength(100)]
        [Column("DEPARTMENT")]
        public string Department { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        public ICollection<Issue> ReportedIssues { get; set; }
        public ICollection<Issue> AssignedIssues { get; set; }
        public ICollection<IssueHistory> IssueHistories { get; set; }
    }
}

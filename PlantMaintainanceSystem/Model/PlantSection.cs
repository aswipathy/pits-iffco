using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestApplication.Model
{
    [Table("PLANT_SECTIONS")]
    public class PlantSection
    {
        public PlantSection()
        {
            Issues = new HashSet<Issue>();
        }

        [Key]
        [Column("SECTION_ID")]
        public int SectionID { get; set; }

        [Required]
        [StringLength(150)]
        [Column("SECTION_NAME")]
        public string SectionName { get; set; }

        [StringLength(20)]
        [Column("SECTION_CODE")]
        public string SectionCode { get; set; }

        [StringLength(500)]
        [Column("DESCRIPTION")]
        public string Description { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        public ICollection<Issue> Issues { get; set; }
    }
}

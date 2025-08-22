using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace assessmentonAPI.Models
{
    public class Facility
    {
        [Key]
        public int FacilityId { get; set; }

        [Required, MaxLength(100)]
        public string FacilityName { get; set; } 

        [MaxLength(250)]
        public string Description { get; set; } 

        public bool IsAvailable { get; set; }

        public decimal ExtraCost { get; set; }

        public int PGId { get; set; }
        public PG PG { get; set; }
    }
}

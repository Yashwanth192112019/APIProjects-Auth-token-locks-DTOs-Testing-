using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace assessmentonAPI.Models
{
    public class PG
    {
        [Key]
        public int PGId { get; set; }

        [Required, MaxLength(150)]
        public string PGName { get; set; } 

        [MaxLength(250)]
        public string Address { get; set; }

        public decimal Rent { get; set; }
        public DateTime AvailableFrom { get; set; }

        public int AreaId { get; set; }
        public Area Area { get; set; }

        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
    }
}

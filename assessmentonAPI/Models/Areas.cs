using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.Models
{
    public class Area
    {
        [Key]
        public int AreaId { get; set; }

        [Required]
        public string AreaName { get; set; } 

        public string City { get; set; } 

        public string State { get; set; }

        public string Pincode { get; set; }

        public ICollection<PG> PGs { get; set; } = new List<PG>();
    }
}

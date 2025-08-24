using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.DTO
{
    public class FacilityDto
    {
        public string FacilityName { get; set; }

        public string Description { get; set; }

        public bool IsAvailable { get; set; }

        public decimal ExtraCost { get; set; }

        public int PGId { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.DTO
{
    public class PgDto
    {
        public string PGName { get; set; }

        public string Address { get; set; }

        public decimal Rent { get; set; }

        public int AreaId { get; set; }

    }
}

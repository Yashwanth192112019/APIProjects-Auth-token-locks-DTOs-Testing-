using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.DTO
{
    public class AreaDto
    {
        public string AreaName { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Pincode { get; set; }
    }
}

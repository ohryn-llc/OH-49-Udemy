using System.ComponentModel.DataAnnotations;

namespace RoyalVilla.DTO
{
    public class VillaCreateDTO
    {

        [MaxLength(50)]
        [Required]
        public required string Name { get; set; }

        public string? Details { get; set; } //? means nullable so its optional

        public double Rate { get; set; }

        public int? Sqft { get; set; }//making nullable can help in making it optional

        public int? Occupancy { get; set; }

        public string? ImageUrl { get; set; }
    }
}

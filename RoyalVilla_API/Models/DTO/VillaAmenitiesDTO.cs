using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoyalVilla_API.Models.DTO
{
    public class VillaAmenitiesDTO
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        public string? Details { get; set; } //? means nullable so its optional


        [Required]
        public int VillaId { get; set; }

        public string? VillaName { get; set; }
    }
}

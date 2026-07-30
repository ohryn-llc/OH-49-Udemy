using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace RoyalVilla_API.Models
{
    public class VillaAmenities
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        public string? Details { get; set; } //? means nullable so its optional

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [Required]
        [ForeignKey(nameof(Villa))]
        public int VillaId { get; set; }

        public Villa? Villa     { get; set; }


    }
}

using System.ComponentModel.DataAnnotations;


namespace LostFound.API.DTOs
{
    public class CreateItemRequest
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        public DateOnly DateLost { get; set; }

        [Required]
        [StringLength(100)]
        public string AddressLost { get; set; } = null!;

        public IFormFile? Image { get; set; }

        public string? Description { get; set; }

        [Required]
        public int UserId { get; set; }
    }
}

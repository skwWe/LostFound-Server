namespace LostFound.API.DTOs
{
    public class ItemResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateOnly DateLost { get; set; }  
        public string AddressLost { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string? Description { get; set; }
        public string Status { get; set; } = null!;
        public DateOnly CreatedAt { get; set; }  
        public UserResponse? User { get; set; }
    }

    public class UserResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateOnly? CreatedAt { get; set; }  // Меняем DateTime на DateOnly
        public bool? IsVerified { get; set; }
    }
}
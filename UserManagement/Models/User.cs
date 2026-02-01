namespace UserManagement.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Country { get; set; }
        public string? ImagePath { get; set; }

        public DateTime CreatedDate { get; set; }

    }
}

namespace identity_service.Entities
{
    public class User : Entity<Guid>
    {
        public User(Guid id) : base(id)
        {
        }

        public string Username { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}

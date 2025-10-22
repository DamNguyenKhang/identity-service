namespace identity_service.DTOs.Request
{
    public class UserRequest
    {
        public string Username { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; }
    }
}

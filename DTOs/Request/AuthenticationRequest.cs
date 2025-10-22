namespace identity_service.DTOs.Request
{
    public class AuthenticationRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}

namespace identity_service.DTOs.Request
{
    public interface RefreshTokenRequest
    {
        public Guid UserId { get; set; }
        public string RefreshToken { get; set; }
    }
}

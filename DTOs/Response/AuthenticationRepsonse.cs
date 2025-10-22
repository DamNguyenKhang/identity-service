namespace identity_service.DTOs.Response
{
    public class AuthenticationRepsonse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}

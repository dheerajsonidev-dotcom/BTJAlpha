namespace BTJAlpha.Application.Responses.Identity
{
    public class LoginResponse
    {
        public string Id { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string UserImageURL { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public int loginDeviceId { get; set; }
        public string calcUserId { get; set; }
        public bool IsEnableTwoFactorAuthentication { get; set; }
        public string TwoFactorAuthenticationSecretKey { get; set; }
    }
}

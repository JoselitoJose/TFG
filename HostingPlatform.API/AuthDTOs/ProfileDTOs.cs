namespace HostingPlatform.API.AuthDTOs
{
    public class ProfileResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string S3Prefix { get; set; } = null!;

        public List<string> Groups { get; set; } = new();
    }

    public class UpdateProfileRequest
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}

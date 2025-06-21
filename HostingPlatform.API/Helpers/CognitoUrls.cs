namespace HostingPlatform.API.Helpers
{
    // Helpers/CognitoUrls.cs
    public static class CognitoUrls
    {
        public static string Logout(string clientId, string domain, string redirectUri)
    => $"{domain}/logout?client_id={clientId}&logout_uri={Uri.EscapeDataString(redirectUri)}";
    }

}

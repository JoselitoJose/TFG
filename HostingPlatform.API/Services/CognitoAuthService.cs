// HostingPlatform.API/Services/CognitoAuthService.cs
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Configuration;

namespace HostingPlatform.API.Services
{
    public class CognitoAuthService
    {
        private readonly IAmazonCognitoIdentityProvider _cognitoClient;
        private readonly string _userPoolId;
        private readonly string _clientId;

        public CognitoAuthService(
            IAmazonCognitoIdentityProvider cognitoClient,
            IConfiguration configuration)
        {
            _cognitoClient = cognitoClient;
            var section = configuration.GetRequiredSection("Cognito");
            _userPoolId = section.GetValue<string>("UserPoolId")!;
            _clientId = section.GetValue<string>("AppClientId")!;
        }

        /// <summary> Registra en Cognito y confirma el usuario automáticamente. </summary>
        public async Task SignUpAsync(string username, string email, string password)
        {
            await _cognitoClient.SignUpAsync(new SignUpRequest
            {
                ClientId = _clientId,
                Username = username,
                Password = password,
                UserAttributes = new List<AttributeType>
                {
                    new() { Name = "email", Value = email }
                }
            });

            await _cognitoClient.AdminConfirmSignUpAsync(new AdminConfirmSignUpRequest
            {
                UserPoolId = _userPoolId,
                Username = username
            });
        }

        /// <summary> Autentica en Cognito (ADMIN_NO_SRP_AUTH) y devuelve los tokens. </summary>
        public async Task<AuthenticationResultType> LoginAsync(string userOrEmail, string password)
        {
            var req = new AdminInitiateAuthRequest
            {
                UserPoolId = _userPoolId,
                ClientId = _clientId,
                AuthFlow = AuthFlowType.ADMIN_NO_SRP_AUTH,
                AuthParameters = new Dictionary<string, string>
                {
                    ["USERNAME"] = userOrEmail,
                    ["PASSWORD"] = password
                }
            };

            var res = await _cognitoClient.AdminInitiateAuthAsync(req);
            return res.AuthenticationResult!;
        }

        /// <summary> Refresca tokens usando el RefreshToken. </summary>
        public async Task<AuthenticationResultType> RefreshAsync(string refreshToken)
        {
            var req = new AdminInitiateAuthRequest
            {
                UserPoolId = _userPoolId,
                ClientId = _clientId,
                AuthFlow = AuthFlowType.REFRESH_TOKEN_AUTH,
                AuthParameters = new Dictionary<string, string>
                {
                    ["REFRESH_TOKEN"] = refreshToken
                }
            };

            var res = await _cognitoClient.AdminInitiateAuthAsync(req);
            return res.AuthenticationResult!;
        }
    }
}

// HostingPlatform.API/Services/CognitoAuthService.cs
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Configuration;
using Amazon.CognitoIdentityProvider.Model;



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


        ///   Registra en Cognito y confirma el usuario automáticamente.  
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

        ///  Autentica en Cognito (ADMIN_NO_SRP_AUTH) y devuelve los tokens. 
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

        /// Refresca tokens usando el RefreshToken.  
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

        public async Task<List<string>> GetUserGroupsAsync(string username)
        {
            var req = new AdminListGroupsForUserRequest
            {
                UserPoolId = _userPoolId,
                Username = username
            };
            var resp = await _cognitoClient.AdminListGroupsForUserAsync(req);
            return resp.Groups.Select(g => g.GroupName).ToList();
        }


        // --- Leer atributos de un usuario ---
        public async Task<AdminGetUserResponse> AdminGetUserAsync(string username)
        {
            var req = new AdminGetUserRequest
            {
                UserPoolId = _userPoolId,
                Username = username
            };
            return await _cognitoClient.AdminGetUserAsync(req);
        }

        // --- Actualizar atributos de un usuario ---
        public async Task AdminUpdateUserAttributesAsync(string username, List<AttributeType> attributes)
        {
            var req = new AdminUpdateUserAttributesRequest
            {
                UserPoolId = _userPoolId,
                Username = username,
                UserAttributes = attributes
            };
            await _cognitoClient.AdminUpdateUserAttributesAsync(req);
        }

        public async Task<List<string>> ListUserGroupsAsync(string username)
        {
            var req = new AdminListGroupsForUserRequest
            {
                UserPoolId = _userPoolId,
                Username = username
            };
            var res = await _cognitoClient.AdminListGroupsForUserAsync(req);
            // devuelve solo los nombres de grupo
            return res.Groups.Select(g => g.GroupName).ToList();
        }

       
        public async Task DeleteUserAsync(string username)
        {
            await _cognitoClient.AdminDeleteUserAsync(new AdminDeleteUserRequest
            {
                UserPoolId = _userPoolId,
                Username = username
            });
        }


    }
}


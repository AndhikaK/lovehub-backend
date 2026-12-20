using System.Threading.Tasks;
using lovehub_backend.Common.Exceptions;

namespace lovehub_backend.Features.Authencation;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<string> loginAsync(string email, string password)
    {
        // TODO Find user

        // TODO Validate password

        // TODO Generate access_token
        var accessToken = "";
        return accessToken;
    }

    public async Task<object> registerAsync(
        RegisterRequest payload,
        AccountProvider provider = AccountProvider.Credential
    )
    {
        if (provider == AccountProvider.Credential)
        {
            var account = await _userRepository.findAccountByProviderId(
                payload.email,
                AccountProvider.Credential
            );

            if (account is not null)
            {
                throw new ForbiddenException("User already exist");
            }
            else
            {
                var saveAccount = await _userRepository.createNewUser(
                    provider,
                    payload.email,
                    payload.name
                );

                return saveAccount;
            }
        }
        else
        {
            throw new ForbiddenException("Provider is not allowed");
        }
    }
}

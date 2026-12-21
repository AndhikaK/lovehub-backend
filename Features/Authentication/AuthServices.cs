using System.Threading.Tasks;
using lovehub_backend.Common.Exceptions;
using lovehub_backend.Common.Security;
using Microsoft.Extensions.Logging;

namespace lovehub_backend.Features.Authencation;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly PasswordService _passwordService;
    private readonly ILogger<AuthService> _logger;
    private readonly TokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        PasswordService passwordService,
        ILogger<AuthService> logger,
        TokenService tokenService
    )
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _logger = logger;
        _tokenService = tokenService;
    }

    public async Task<ILoginAsyncResult> loginAsync(string email, string password)
    {
        var account = await _userRepository.findAccountByProviderId(
            email,
            AccountProvider.Credential
        ) ?? throw new UnauthorizedException("Unauthorized");

        var isPasswordValid = _passwordService.VerifyPassword(account.PasswordHash!, password);

        if (!isPasswordValid)
        {
            _logger.LogInformation("Password not match ${user}", new { id = email });
            throw new UnauthorizedException("Unauthorized");
        }

        var accessToken = _tokenService.GenerateAccessToken(
            account.UserId,
            account.ProviderAccountId
        );

        return new ILoginAsyncResult(accessToken, "Bearer");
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
                var hashedPassword = _passwordService.HashPassword(payload.password);

                var saveAccount = await _userRepository.createNewUser(
                    provider,
                    payload.email,
                    payload.name,
                    hashedPassword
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

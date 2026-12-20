using System.Threading.Tasks;
using lovehub_backend.Common.Exceptions;

namespace lovehub_backend.Features.Authencation;

public class AuthService : IAuthService
{
    public async Task<string> loginAsync(string email, string password)
    {
        throw new InternalServerException("something went wrong");
        // TODO Find user

        // TODO Validate password

        // TODO Generate access_token
        var accessToken = "";
        return accessToken;
    }
}

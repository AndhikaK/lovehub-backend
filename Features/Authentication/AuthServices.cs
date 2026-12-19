using System.Threading.Tasks;

namespace lovehub_backend.Features.Authencation;

public class AuthService : IAuthService
{
    public async Task<bool> loginAsync (string email, string password)
    {
        return true;
    }
}

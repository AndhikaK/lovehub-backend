using System.Threading.Tasks;

namespace lovehub_backend.Features.Authencation;

public interface IAuthService
{
    Task<string> loginAsync(string email, string password);

    Task<object> registerAsync(RegisterRequest payload, AccountProvider provider);
}

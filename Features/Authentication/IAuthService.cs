using System.Threading.Tasks;

namespace lovehub_backend.Features.Authencation;

public interface IAuthService
{
    Task<bool> loginAsync(string email, string password);
}

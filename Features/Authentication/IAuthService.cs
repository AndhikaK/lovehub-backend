using System.Threading.Tasks;

namespace lovehub_backend.Features.Authencation;

public record ILoginAsyncResult(string accessToken, string tokenType);

public interface IAuthService
{
    Task<ILoginAsyncResult> loginAsync(string email, string password);

    Task<object> registerAsync(RegisterRequest payload, AccountProvider provider);
}

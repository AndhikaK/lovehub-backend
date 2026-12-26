using System.Threading.Tasks;

namespace lovehub_backend.Features.Authencation;

public record ILoginAsyncResult(string accessToken, string tokenType);

public interface IAuthService
{
    Task<ILoginAsyncResult> LoginAsync(string email, string password);

    Task<object> RegisterAsync(RegisterRequest payload, AccountProvider provider);
}

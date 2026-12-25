using System.ComponentModel.DataAnnotations;

namespace lovehub_backend.Features.Users.Dtos;

public class UpdateCurrentUserRequest
{
    [MinLength(3)]
    public string name { get; set; } = string.Empty;
}

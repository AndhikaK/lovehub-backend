using System.ComponentModel.DataAnnotations;

namespace lovehub_backend.Features.Users.Dtos;

public class ConnectPartnerRequest
{
    [MinLength(8)]
    [MaxLength(8)]
    public string InvitationCode { get; set; } = string.Empty;
}

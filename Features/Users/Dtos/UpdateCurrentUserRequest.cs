using System.ComponentModel.DataAnnotations;

public class UpdateCurrentUserRequest
{
    [MinLength(3)]
    public string name { get; set; } = string.Empty;
}

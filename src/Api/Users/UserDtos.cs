using System.ComponentModel.DataAnnotations;

namespace Api.Users;

public record UserResponse(Guid Id, string Email, string FirstName, string LastName, DateTime CreatedAt);

// Le maximum évite de hacher des chaînes énormes. Attribut sur le paramètre, pas [property:] (MVC lève une exception).
public record CreateUserRequest(string Email, string FirstName, string LastName, [StringLength(128, MinimumLength = 8)] string Password);

public record UpdateUserRequest(string Email, string FirstName, string LastName);
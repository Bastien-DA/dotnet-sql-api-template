using System.ComponentModel.DataAnnotations;

namespace Api.Users;

public record UserResponse(Guid Id, string Email, string FirstName, string LastName, DateTime CreatedAt);

public record CreateUserRequest(string Email, string FirstName, string LastName, [StringLength(128, MinimumLength = 8)] string Password);

public record UpdateUserRequest(string Email, string FirstName, string LastName);
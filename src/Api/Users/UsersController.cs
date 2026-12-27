using Domain.ResultPattern;
using Domain.Users;
using Microsoft.AspNetCore.Mvc;

namespace Api.Users;

[ApiController]
[Route("user")]
public class UsersController(IUserRepository users, IPasswordHasher passwordHasher) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll(CancellationToken ct)
    {
        List<User> models = await users.GetAllUsers(ct);
        return Ok(models.Select(u => u.ToResponse()));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken ct)
    {
        Result<User> user = await users.GetUserById(id, ct);
        return user.IsSuccess ? Ok(user.Value.ToResponse()) : ToProblem(user.Error!);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        Result<User> createdUser = await users.CreateUser(request.ToModel(passwordHasher.Hash(request.Password)), ct);
        if (!createdUser.IsSuccess)
        {
            return ToProblem(createdUser.Error!);
        }

        UserResponse response = createdUser.Value.ToResponse();
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        Result<User> existingUser = await users.GetUserById(id, ct);
        if (!existingUser.IsSuccess)
        {
            return ToProblem(existingUser.Error!);
        }

        User user = existingUser.Value;
        user.Update(request.Email, request.FirstName, request.LastName);

        Result<User> updatedUser = await users.UpdateUser(user, ct);
        return updatedUser.IsSuccess ? Ok(updatedUser.Value.ToResponse()) : ToProblem(updatedUser.Error!);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        Result deleteUser = await users.DeleteUser(id, ct);
        return deleteUser.IsSuccess ? NoContent() : ToProblem(deleteUser.Error!);
    }

    private ObjectResult ToProblem(Error error)
    {
        (int statusCode, string type) = error.Type switch
        {
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "https://tools.ietf.org/html/rfc9110#section-15.5.5"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "https://tools.ietf.org/html/rfc9110#section-15.5.10"),
            _ => (StatusCodes.Status400BadRequest, "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        };

        return Problem(type: type, title: error.Code, detail: error.Description, statusCode: statusCode);
    }
}

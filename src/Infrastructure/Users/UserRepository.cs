using Domain.ResultPattern;
using Domain.Users;
using Infrastructure.Persistence;
using Infrastructure.Users.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Npgsql;

namespace Infrastructure.Users;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task<Result<User>> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        UserEntity? user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        return user is null ? UserErrors.NotFound(id) : user.ToModel();
    }

    public async Task<List<User>> GetAllUsers(CancellationToken cancellationToken)
    {
        List<UserEntity> entities = await dbContext.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.ConvertAll(e => e.ToModel());
    }

    public async Task<Result<User>> CreateUser(User user, CancellationToken cancellationToken)
    {
        EntityEntry<UserEntity> newUser = await dbContext.Users
            .AddAsync(user.ToEntity(), cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return UserErrors.EmailAlreadyUsed(user.Email);
        }

        return newUser.Entity.ToModel();
    }

    public async Task<Result<User>> UpdateUser(User user, CancellationToken cancellationToken)
    {
        UserEntity? entity = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

        if (entity is null)
        {
            return UserErrors.NotFound(user.Id);
        }

        entity.Email = user.Email;
        entity.FirstName = user.FirstName;
        entity.LastName = user.LastName;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return UserErrors.EmailAlreadyUsed(user.Email);
        }

        return entity.ToModel();
    }

    public async Task<Result> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        int rows = await dbContext.Users
            .Where(u => u.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return rows > 0 ? Result.Success() : UserErrors.NotFound(id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}

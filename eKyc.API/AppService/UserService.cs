using eKyc.API.Common;
using eKyc.API.CustomException;
using eKyc.API.DbConfig;
using eKyc.API.DTOs;
using eKyc.API.Entities;
using eKyc.API.Events;
using eKyc.API.Interface;
using eKyc.API.Publisher;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace eKyc.API.AppService
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly RabbitMqPublisher _publisher;
        private readonly ILogger<UserService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        public UserService(AppDbContext db, RabbitMqPublisher publisher, ILogger<UserService> logger, IHttpContextAccessor contextAccessor)
        {
            _db = db;
            _publisher = publisher;
            _logger = logger;
            _contextAccessor = contextAccessor;
        }
        public async Task<Result<string>> CreateUser(UserRequestDto dto)
        {

            if (dto == null)
            {
                //return await Task.FromResult(Result<string>.Failure("User data cannot be null."));
                return Result<string>.Failure("User data cannot be null.");
            }
            Log.Information(
                    "Creating user started with email: {Email}. CorrelationId should be attached automatically.",
                    dto.Email);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                FullName = $"{dto.FirstName} {dto.LastName}"
            };

            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("User created successfully with email: {Email}", dto.Email);

            var correlationId = _contextAccessor.HttpContext?.Items["CorrelationId"]?.ToString();

            await _publisher.Publish(new UserCreatedEvent
            {
                Id = user.Id,
                Name = user.FullName,
                Email = user.Email,
                CorrelationId = correlationId,
                RetryCount = 0,
                CreatedAt = DateTime.UtcNow
            });

            Log.Information("User {UserId} created successfully with email {Email}", user.Id, dto.Email);
            return await Task.FromResult(Result<string>.Success("User created successfully."));

            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "An error occurred while creating user");
            //    return Result<string>.Failure("Internal server error.");
            //}
        }

        public async Task<Result<bool>> IsUserExist(string email)
        {

            if (string.IsNullOrEmpty(email))
            {
                return Result<bool>.Failure("Email cannot be null or empty.");
            }

            var result = await _db.Users.AsNoTracking().AnyAsync(u => u.Email == email);

            if (result)
            {
                //return Result<bool>.Failure("User does not exist.");
                throw new UserAlreadyExistsException(email);
            }
            _logger.LogInformation("User found with email: {Email}", email);
            return Result<bool>.Success(result);

            //catch (Exception ex)
            //{
            //    //_logger.LogError(ex, "An error occurred while retrieving user with {email}", email);
            //    return Result<bool>.Failure("Internal server error.");
            //}
        }
        public async Task<Result<List<UserResponseDto>>> GetAllUser()
        {

            var result = await _db.Users.AsNoTracking().ToListAsync();

            if (result.Count == 0)
            {
                return Result<List<UserResponseDto>>.Failure("User does not exist.");
            }
            var userResponse = result.Select(u => new UserResponseDto(u.Id, u.Email, u.FullName)).OrderBy(u => u.Email).ToList();
            return Result<List<UserResponseDto>>.Success(userResponse);

            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "An error occurred while retrieving users.");
            //    return Result<List<UserResponseDto>>.Failure("Internal server error.");
            //}
        }
    }
}

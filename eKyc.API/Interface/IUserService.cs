using eKyc.API.Common;
using eKyc.API.DTOs;

namespace eKyc.API.Interface
{
    public interface IUserService
    {
        Task<Result<bool>> IsUserExist(string email);
        Task<Result<string>> CreateUser(UserRequestDto dto);
        Task<Result<List<UserResponseDto>>> GetAllUser();
    }
}

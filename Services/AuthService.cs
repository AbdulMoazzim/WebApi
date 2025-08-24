using WebApi.DTOs.Request.UserRequestDto;
using WebApi.DTOs.Response.UserResponseDto;
using WebApi.Repository.AuthRepository;

namespace WebApi.Services.AuthService
{
    public interface IAuthService
    {
        Task<UserResponseDto> Register(UserRequestRegisterDto userDto);
        Task<UserResponseDto> Login(UserRequestLoginDto loginDto);
    }

    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<UserResponseDto> Register(UserRequestRegisterDto userDto)
        {
            var user = await _authRepository.Register(userDto);
            if (user == null) return null;

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = user.Token
            };
        }

        public async Task<UserResponseDto> Login(UserRequestLoginDto loginDto)
        {
            var user = await _authRepository.Login(loginDto);
            if (user == null) return null;

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = user.Token
            };
        }

        
    }
}

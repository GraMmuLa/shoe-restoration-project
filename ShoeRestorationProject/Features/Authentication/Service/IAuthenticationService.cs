using System;
using ShoeRestorationProject.Features.Authentication.DTO;
using ShoeRestorationProject.Features.Jwt.DTO;

namespace ShoeRestorationProject.Features.Authentication.Service;

public interface IAuthenticationService
{
    public Task<JwtResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
    public Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto registerRequestDto);
}

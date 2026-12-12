using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ShoeRestorationProject.Features.Jwt.DTO;

namespace ShoeRestorationProject.Features.Jwt.Service;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;
    private  readonly JsonWebTokenHandler _tokenHandler = new();
    
    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public JwtResponseDto GenerateToken(JwtUserDto user)
    {
        var expiresAt = DateTime.Now.AddMinutes(_options.ExpirationMinutes);
        
        var claims = new List<Claim>
        {
            new(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.NameId, user.Id.ToString()),
            new(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Name, user.Username),
            new(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email, user.Email),
            new(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, user.RoleName)
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expiresAt,
            SigningCredentials = credentials
        };
        
        var token = _tokenHandler.CreateToken(descriptor);
        

        return new JwtResponseDto(token, expiresAt);
    }
}
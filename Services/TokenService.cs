using System;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PipelineLab.Options;

namespace PipelineLab.Services;

public class TokenService
{

    private readonly IOptions<JwtOptions> _options;

    public TokenService(IOptions<JwtOptions> options)  =>  _options = options ;

    public string CreateToken(string userId, string username, string role, bool canApprove)
    {
        var claims = new List<Claim>
        {
            new("sub", userId),
            new("name", username),
            new("role", role)
        };

        
        if (canApprove) 
            claims.Add(new Claim("permission", "approve"));

        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Value.Key));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject            = new ClaimsIdentity(claims),
            Issuer             = _options.Value.Issuer,                               // → "iss"
            Audience           = _options.Value.Audience,                             // → "aud"
            Expires            = DateTime.UtcNow.AddMinutes(_options.Value.ExpiryMinutes),   // → "exp"
            SigningCredentials = credentials
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
    

   
}

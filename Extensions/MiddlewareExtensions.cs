using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PipelineLab.Options;

namespace PipelineLab.Extensions;

public static class MiddlewareExtensions
{
    

    public static IServiceCollection AddApiKeyAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ApiKeyOptions>()
            .Bind(configuration.GetSection(ApiKeyOptions.SectionName))
            .Validate( o => !string.IsNullOrWhiteSpace(o.Key), "ApiKey: key is not configured.")
            .ValidateOnStart();

        return services;
    }


    public static IServiceCollection AddJwtAuth( this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate( o => o.Key.ToCharArray().Length >= 32 , "Jwt:Key must be atleast 32 chars.")
            .Validate( o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience),
                    "Jwt:Issuer and Jwt:Audience are required.")
            .ValidateOnStart();


        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                    ?? throw new InvalidOperationException("Jwt secret is missing.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer( o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                        ClockSkew = TimeSpan.Zero,
                        NameClaimType = "name",
                        RoleClaimType = "role",
                    };
                    o.MapInboundClaims = false;
                });

        services.AddAuthorization( o => 
        
            o.AddPolicy("CanApprove", p => p.RequireClaim("permission", "approve")));

        return services;
    }

    public static IServiceCollection AddOrderStats(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OrderStatsOptions>()
            .Bind(configuration.GetSection(OrderStatsOptions.SectionName))
            .Validate( o => o.IntervalSeconds >= 5, "OrderStats: IntervalSeconds must be greater than or equal to 5.")
            .ValidateOnStart();

        return services;
    }



}

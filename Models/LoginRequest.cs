namespace PipelineLab.Models;

public record LoginRequest(string Username, string Password );

public record UpdateRoleRequest(string Role);

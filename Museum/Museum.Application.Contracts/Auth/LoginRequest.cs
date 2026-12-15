using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Contracts.Auth;

public record LoginRequest(
    [property: Required] string Username,
    [property: Required] string Password);
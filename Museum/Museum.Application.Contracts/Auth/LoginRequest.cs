using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Contracts.Auth;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);
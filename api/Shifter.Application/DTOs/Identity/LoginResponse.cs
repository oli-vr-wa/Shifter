
namespace Shifter.Application.DTOs.Identity;

public enum LoginOutcome
{
    InvalidCredentials,
    LockedOut,
    EmailNotConfirmed,
    MfaRequired,
}

public record LoginResult(
    LoginOutcome Outcome,
    string? MfaToken = null,
    bool SetupRequired = false,
    string? ManualEntryKey = null,
    string? QrCodeUri = null);

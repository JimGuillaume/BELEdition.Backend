using Api.Common;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Features.Users.Commands.ChangePassword;
using Application.Features.Users.Commands.LoginUser;
using Application.Features.Users.Commands.RegisterUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IDispatcher dispatcher) : ControllerBase
{
    public sealed record ItsmeLoginRequest(string Code);
    public sealed record TokenResponse(string Token);

    [HttpPost("itsme")]
    [AllowAnonymous]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status423Locked)]
    public async Task<IActionResult> LoginWithItsme(ItsmeLoginRequest body, CancellationToken ct)
    {
        var result = await dispatcher.Send(new LoginWithItsmeCommand(body.Code), ct);

        return result.Status switch
        {
            LoginStatus.Ok => Ok(new TokenResponse(result.Token!)),
            LoginStatus.NonLie => Problem(result.Erreur, statusCode: StatusCodes.Status404NotFound),
            LoginStatus.Suspendu => Problem(result.Erreur, statusCode: StatusCodes.Status403Forbidden),
            LoginStatus.Verrouille => Problem(result.Erreur, statusCode: StatusCodes.Status423Locked),
            _ => Unauthorized(),
        };
    }

    // Quick check that the token is accepted
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        Id = User.FindFirstValue("sub"),
        Email = User.FindFirstValue("email"),
        Permissions = User.FindAll("permission").Select(c => c.Value).ToArray(),
    });

    public sealed record RegisterRequest(string Nom, string Prenom, string Email, string MotDePasse);
    public sealed record LoginRequest(string Email, string MotDePasse);

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest b, CancellationToken ct)
    {
        var r = await dispatcher.Send(new RegisterUserCommand(b.Nom, b.Prenom, b.Email, b.MotDePasse), ct);
        return r.Status switch
        {
            RegisterStatus.Ok => Created($"/api/users/{r.User!.Id}", r.User),
            RegisterStatus.EmailPris => Problem(r.Erreur, statusCode: 409),
            _ => Problem(r.Erreur, statusCode: 400),
        };
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest b, CancellationToken ct)
    {
        var r = await dispatcher.Send(new LoginUserCommand(b.Email, b.MotDePasse), ct);
        return r.Status switch
        {
            LoginStatus.Ok => Ok(new TokenResponse(r.Token!)),
            LoginStatus.Suspendu => Problem(r.Erreur, statusCode: 403),
            LoginStatus.Verrouille => Problem(r.Erreur, statusCode: 423),
            _ => Problem(r.Erreur, statusCode: 401),
        };
    }
    public sealed record ChangePasswordRequest(string MotDePasseActuel, string NouveauMotDePasse);

    // Change le mot de passe de l'utilisateur connecté et renvoie un nouveau JWT.
    // Tous les autres JWT de cet utilisateur sont révoqués (nouveau SecurityStamp).
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status423Locked)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest b, CancellationToken ct)
    {
        var id = User.FindFirstValue("sub");
        if (id is null) return Unauthorized();

        var r = await dispatcher.Send(new ChangePasswordCommand(id, b.MotDePasseActuel, b.NouveauMotDePasse), ct);
        return r.Status switch
        {
            ChangePasswordStatus.Ok => Ok(new TokenResponse(r.Token!)),
            ChangePasswordStatus.MauvaisMotDePasse => FieldError(nameof(b.MotDePasseActuel), r.Erreur!),
            ChangePasswordStatus.Invalide => FieldError(nameof(b.NouveauMotDePasse), r.Erreur!),
            ChangePasswordStatus.PasDeMotDePasse => Problem(r.Erreur, statusCode: StatusCodes.Status400BadRequest),
            ChangePasswordStatus.Verrouille => Problem(r.Erreur, statusCode: StatusCodes.Status423Locked),
            _ => Unauthorized(),
        };
    }

    private IActionResult FieldError(string champ, string message)
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError(champ, message);
        return ValidationProblem(modelState);
    }

    // Navigation directe du navigateur (pas axios) vers https://localhost:7443/api/auth/eid
    [HttpGet("eid")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginWithEid(
        [FromServices] IEidCertificateReader reader, [FromServices] CodeEchangeStore codes,
        [FromServices] IConfiguration cfg, CancellationToken ct)
    {
        var front = cfg["Eid:FrontUrl"];
        if (HttpContext.Connection.LocalPort != cfg.GetValue<int>("Eid:Port")) return NotFound();

        var id = reader.Lire(HttpContext.Connection.ClientCertificate);
        if (id is null) return Redirect($"{front}/connexion/eid?erreur=certificat");

        var r = await dispatcher.Send(new LoginWithEidCommand(id.NumeroNational), ct);
        return r.Status == LoginStatus.Ok
            ? Redirect($"{front}/connexion/eid?code={codes.Creer(r.Token!)}")
            : Redirect($"{front}/connexion/eid?erreur={r.Status}");
    }

    public sealed record EchangeRequest(string Code);

    [HttpPost("echange")]
    [AllowAnonymous]
    public IActionResult Echange(EchangeRequest b, [FromServices] CodeEchangeStore codes) =>
        codes.Consommer(b.Code) is { } token ? Ok(new TokenResponse(token)) : Unauthorized();
}

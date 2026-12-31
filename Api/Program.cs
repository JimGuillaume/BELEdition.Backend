using Api.Common;
using Application;
using Application.Common.Interfaces;
using Application.Common.Security;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Persistence;
using Persistence.Seeds;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Le port e-ID demande un certificat client ; la vraie validation se fait dans EidCertificateReader
builder.WebHost.ConfigureKestrel(k => k.ConfigureHttpsDefaults(h => h.AllowAnyClientCertificate()));

// Config locale ignorée par git (modèle : appsettings.Local.example.json)
builder.Configuration
    .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.Local.json", optional: true, reloadOnChange: true);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPersistence(builder.Configuration);

//// Program.cs, after AddInfrastructure — the last registration wins
//if (builder.Environment.IsDevelopment())
//    builder.Services.AddScoped<IItsmeClient, FakeItsmeClient>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("Section Jwt manquante.");
if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("Jwt:Key doit faire au moins 32 octets (user-secrets).");

// ModeDev ne vérifie pas le certificat : n'importe qui pourrait s'inscrire sous une fausse identité
if (builder.Configuration.GetValue("Eid:ModeDev", false) && !builder.Environment.IsDevelopment())
    throw new InvalidOperationException("Eid:ModeDev est réservé au développement.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // keep "sub"/"email" as-is instead of the long Microsoft claim URIs
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "sub",
            RoleClaimType = "role",
        };
        o.Events = new JwtBearerEvents
        {
            OnTokenValidated = SecurityStampValidation.OnTokenValidated,
        };
    });

builder.Services.AddAuthorization(o =>
{
    foreach (var p in Permissions.All)
        o.AddPolicy(p, pol => pol.RequireClaim("permission", p));

    // every endpoint requires login unless marked [AllowAnonymous]
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

// Utilisateur connecté, pour les contrôles d'accès de la couche Application (ControleAcces)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUtilisateurCourant, UtilisateurCourant>();

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<Api.Common.CodeEchangeStore>();
builder.Services.AddSingleton<Api.Common.InscriptionEidStore>();

builder.Services.AddOpenApi(o =>
{
    o.AddDocumentTransformer((document, context, ct) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
        };
        document.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            }
        ];
        return Task.CompletedTask;
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<AccesRefuseExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.Services.MigrateDatabase();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    //TODO: a enlever pour deploiment
    await app.Services.SeedDevelopmentDataAsync();

    //app.MapOpenApi();
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "BELEdition API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

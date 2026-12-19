using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PetMatchApi.Dtos;
using PetMatchApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Scalar / OpenAPI ---
// AddDocumentTransformer agrega el botón de "Authorize" con Bearer en Scalar.
// Ya está resuelto, no necesitan tocar esto.
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<PetMatchApi.Services.BearerSecuritySchemeTransformer>();
});

// --- Autenticación JWT ---
// Esto ya está configurado. El token que genera JwtService.GenerarToken()
// se valida automáticamente en cualquier endpoint que tenga RequireAuthorization().
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta Jwt:Key en appsettings.json");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// --- Servicios propios (ya registrados, no hay que tocar esto) ---
builder.Services.AddSingleton<FirestoreService>();
builder.Services.AddSingleton<JwtService>();

var app = builder.Build();

// --- Scalar UI ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

// =====================================================================
// A PARTIR DE AQUÍ ES LO QUE USTEDES TIENEN QUE COMPLETAR.
// Los endpoints ya están creados con la ruta y el DTO correctos,
// solo les falta la lógica adentro (marcada con TODO).
// =====================================================================

// POST /api/auth/register
app.MapPost("/api/auth/register", async (RegistroDto dto, FirestoreService firestore) =>
{
    // TODO 1: Validar que el Email no exista ya en la colección "usuarios" de Firestore.
    //         Si ya existe, devolver Results.Conflict() (409).

    // TODO 2: Generar el hash del Password (nunca guardarlo en texto plano).
    //         Pueden usar BCrypt.Net-Next (ya incluido en el .csproj).

    // TODO 3: Guardar el usuario en Firestore usando Dictionary<string, object>,
    //         igual que lo hicimos en clase con DevTrack/NoteBook.

    // TODO 4: Si todo salió bien, devolver Results.Created() con el id del documento.

    return Results.Problem("Endpoint de registro sin implementar", statusCode: 501);
});

// POST /api/auth/login
app.MapPost("/api/auth/login", async (LoginDto dto, FirestoreService firestore, JwtService jwt) =>
{
    // TODO 1: Buscar el usuario en Firestore por Email.
    //         Si no existe, devolver Results.Unauthorized() (401).

    // TODO 2: Verificar el Password contra el hash guardado (BCrypt.Verify).
    //         Si no coincide, devolver Results.Unauthorized() (401).

    // TODO 3: Verificar que el TipoUsuario enviado coincida con el guardado.
    //         Si no coincide, devolver Results.Json(new { mensaje = "..." }, statusCode: 403).

    // TODO 4: Si todo es correcto, generar el token con jwt.GenerarToken(id, email)
    //         y devolverlo con Results.Ok(new { token = ... }).

    return Results.Problem("Endpoint de login sin implementar", statusCode: 501);
});

app.Run();

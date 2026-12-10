using System.Reflection;
using API.Infrastructure;
using API.Security;
using API.Services;
using DataAccess;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Configuración validada al iniciar: si falta un secreto, la API no arranca.
// ---------------------------------------------------------------------------
builder.Services.AddOptions<ApiKeyOptions>()
    .Bind(builder.Configuration.GetSection(ApiKeyOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// ---------------------------------------------------------------------------
// Servicios
// ---------------------------------------------------------------------------
builder.Services.AddDataAccess(builder.Configuration.GetConnectionString("RegionesComunas"));
builder.Services.AddScoped<IRegionService, RegionService>();
builder.Services.AddScoped<IComunaService, ComunaService>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Regiones y Comunas API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));

    // Botón "Authorize" de Swagger UI para enviar el header X-API-Key.
    var apiKeyScheme = new OpenApiSecurityScheme
    {
        Name = ApiKeyOptions.HeaderName,
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "API Key requerida en todas las operaciones.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" }
    };
    options.AddSecurityDefinition("ApiKey", apiKeyScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [apiKeyScheme] = Array.Empty<string>() });
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Pipeline (el orden importa)
// ---------------------------------------------------------------------------
app.UseExceptionHandler();      // Primero: captura excepciones de todo lo que sigue.
app.UseStatusCodePages();       // Cuerpo ProblemDetails para 404/405/415 sin cuerpo (p. ej. ruta inexistente).

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// Swagger solo en desarrollo. Va antes de la API Key para que la UI cargue sin
// header; las operaciones invocadas desde la UI sí lo exigen.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ApiKeyMiddleware>();

app.MapControllers();

app.Run();

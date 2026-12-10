using System.Globalization;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Configuración validada al iniciar: si falta la API Key o la URL, no arranca.
// ---------------------------------------------------------------------------
builder.Services.AddOptions<ApiOptions>()
    .Bind(builder.Configuration.GetSection(ApiOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// ---------------------------------------------------------------------------
// Cliente HTTP tipado administrado por IHttpClientFactory. Toda la
// comunicación con la API pasa por aquí: URL base, API Key, JSON y timeout.
// ---------------------------------------------------------------------------
builder.Services.AddHttpClient<IRegionesApiClient, RegionesApiClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<ApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSegundos);
    client.DefaultRequestHeaders.Add(ApiOptions.ApiKeyHeader, options.ApiKey);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.Services.AddControllersWithViews(options =>
{
    // Antiforgery en TODOS los POST/PUT/DELETE, sin depender de recordar el atributo en cada acción.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Mensajes de model binding en español (p. ej., texto o decimales en un campo entero).
    var mensajes = options.ModelBindingMessageProvider;
    mensajes.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
    mensajes.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    mensajes.SetValueMustNotBeNullAccessor(valor => $"El valor '{valor}' no es válido.");
    mensajes.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
    mensajes.SetMissingBindRequiredValueAccessor(campo => $"Falta un valor para {campo}.");
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Pipeline
// ---------------------------------------------------------------------------
// Manejador global de excepciones en todos los ambientes: registra el error
// (ILogger) y muestra una página amigable sin detalles internos.
app.UseExceptionHandler("/error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// Cultura invariante para el model binding: los input type="number" envían
// siempre punto decimal. La presentación usa formato chileno (Models/Formato.cs).
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture),
    SupportedCultures = new[] { CultureInfo.InvariantCulture },
    SupportedUICultures = new[] { CultureInfo.InvariantCulture },
    RequestCultureProviders = new List<IRequestCultureProvider>()
});

app.UseStaticFiles();
app.UseRouting();

app.MapControllers();

app.Run();

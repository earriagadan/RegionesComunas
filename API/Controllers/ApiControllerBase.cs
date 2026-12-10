using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Base de los controllers: respuestas solo JSON y traducción única de
/// <see cref="Resultado{T}"/> a códigos HTTP (los errores como ProblemDetails, RFC 7807).
/// </summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> ToActionResult<T>(Resultado<T> resultado) => resultado.Estado switch
    {
        EstadoResultado.Exito => Ok(resultado.Valor),
        EstadoResultado.NoEncontrado => Problem(statusCode: StatusCodes.Status404NotFound, detail: resultado.Mensaje),
        EstadoResultado.DatosInvalidos => Problem(statusCode: StatusCodes.Status400BadRequest, detail: resultado.Mensaje),
        _ => throw new InvalidOperationException($"Estado no contemplado: {resultado.Estado}.")
    };
}

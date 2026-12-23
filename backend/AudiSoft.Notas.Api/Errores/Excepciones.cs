namespace AudiSoft.Notas.Api.Errores;

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public class NoEncontradoException(string mensaje) : Exception(mensaje);

/// <summary>La operación choca con el estado actual de los datos (HTTP 409).</summary>
public class ConflictoException(string mensaje) : Exception(mensaje);

/// <summary>Los datos enviados incumplen una regla de negocio (HTTP 400).</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);

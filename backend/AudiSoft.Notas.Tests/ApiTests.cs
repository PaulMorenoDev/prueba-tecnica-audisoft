using System.Net;
using System.Net.Http.Json;
using AudiSoft.Notas.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace AudiSoft.Notas.Tests;

/// <summary>Cada prueba usa su propia base de datos vacía.</summary>
public sealed class ApiTests : IDisposable
{
    private readonly ApiFactory _fabrica = new();
    private readonly HttpClient _api;

    public ApiTests() => _api = _fabrica.CreateClient();

    public void Dispose() => _fabrica.Dispose();

    [Theory]
    [InlineData("estudiantes")]
    [InlineData("profesores")]
    public async Task Persona_CicloCrudCompleto(string recurso)
    {
        var respuesta = await _api.PostAsJsonAsync($"/api/{recurso}", new { nombre = "  Ana Peña  " });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await LeerAsync<OpcionDto>(respuesta);
        Assert.Equal("Ana Peña", creado.Nombre);

        respuesta = await _api.PutAsJsonAsync($"/api/{recurso}/{creado.Id}", new { nombre = "Ana María Peña" });
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var consultado = await _api.GetFromJsonAsync<OpcionDto>($"/api/{recurso}/{creado.Id}");
        Assert.Equal("Ana María Peña", consultado!.Nombre);

        respuesta = await _api.DeleteAsync($"/api/{recurso}/{creado.Id}");
        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        respuesta = await _api.GetAsync($"/api/{recurso}/{creado.Id}");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Al")]
    [InlineData(null)]
    public async Task Estudiante_NombreNoValido_Devuelve400(string? nombre)
    {
        var respuesta = await _api.PostAsJsonAsync("/api/estudiantes", new { nombre });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await LeerAsync<ValidationProblemDetails>(respuesta);
        Assert.Contains("Nombre", problema.Errors.Keys);
    }

    [Fact]
    public async Task Listado_PaginaBuscaYOrdena()
    {
        for (var i = 1; i <= 12; i++)
        {
            await CrearPersonaAsync("estudiantes", $"Estudiante {i:00}");
        }

        var pagina = await ListarAsync<EstudianteDto>(
            "/api/estudiantes?pagina=2&tamanoPagina=5&ordenarPor=nombre&descendente=true");
        Assert.Equal(12, pagina.Total);
        Assert.Equal(3, pagina.TotalPaginas);
        Assert.Equal(["Estudiante 07", "Estudiante 06", "Estudiante 05", "Estudiante 04", "Estudiante 03"],
            pagina.Elementos.Select(e => e.Nombre));

        var busqueda = await ListarAsync<EstudianteDto>("/api/estudiantes?buscar=11");
        Assert.Equal("Estudiante 11", Assert.Single(busqueda.Elementos).Nombre);
    }

    [Theory]
    [InlineData("pagina=0")]
    [InlineData("tamanoPagina=0")]
    [InlineData("tamanoPagina=101")]
    public async Task Listado_ParametrosFueraDeRango_Devuelve400(string consulta)
    {
        var respuesta = await _api.GetAsync($"/api/notas?{consulta}");
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Nota_CicloCrudCompleto()
    {
        var (profesor, estudiante) = await CrearRelacionesAsync();

        var respuesta = await CrearNotaAsync(profesor, estudiante, 4.25m);
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var nota = await LeerAsync<NotaDto>(respuesta);
        Assert.Equal(("Profesor Uno", "Estudiante Uno", 4.25m), (nota.NombreProfesor, nota.NombreEstudiante, nota.Valor));

        respuesta = await _api.PutAsJsonAsync($"/api/notas/{nota.Id}",
            new { nombre = "Parcial 2", idProfesor = profesor, idEstudiante = estudiante, valor = 3.1m });
        var actualizada = await LeerAsync<NotaDto>(respuesta);
        Assert.Equal(("Parcial 2", 3.1m), (actualizada.Nombre, actualizada.Valor));

        Assert.Equal(HttpStatusCode.NoContent, (await _api.DeleteAsync($"/api/notas/{nota.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _api.GetAsync($"/api/notas/{nota.Id}")).StatusCode);
    }

    [Theory]
    [InlineData(-0.1, HttpStatusCode.BadRequest)]
    [InlineData(0, HttpStatusCode.Created)]
    [InlineData(5, HttpStatusCode.Created)]
    [InlineData(5.1, HttpStatusCode.BadRequest)]
    [InlineData(3.456, HttpStatusCode.BadRequest)]
    public async Task Nota_ValidaElValor(double valor, HttpStatusCode esperado)
    {
        var (profesor, estudiante) = await CrearRelacionesAsync();
        var respuesta = await CrearNotaAsync(profesor, estudiante, (decimal)valor);
        Assert.Equal(esperado, respuesta.StatusCode);
    }

    [Fact]
    public async Task Nota_ConProfesorOEstudianteInexistente_Devuelve400()
    {
        var (profesor, estudiante) = await CrearRelacionesAsync();

        var sinProfesor = await CrearNotaAsync(999, estudiante, 4);
        Assert.Equal(HttpStatusCode.BadRequest, sinProfesor.StatusCode);
        Assert.Equal("El profesor seleccionado no existe.", (await LeerAsync<ProblemDetails>(sinProfesor)).Detail);

        var sinEstudiante = await CrearNotaAsync(profesor, 999, 4);
        Assert.Equal(HttpStatusCode.BadRequest, sinEstudiante.StatusCode);
        Assert.Equal("El estudiante seleccionado no existe.", (await LeerAsync<ProblemDetails>(sinEstudiante)).Detail);
    }

    [Fact]
    public async Task Persona_ConNotas_NoSePuedeEliminar()
    {
        var (profesor, estudiante) = await CrearRelacionesAsync();
        await CrearNotaAsync(profesor, estudiante, 4);

        foreach (var ruta in new[] { $"/api/profesores/{profesor}", $"/api/estudiantes/{estudiante}" })
        {
            var respuesta = await _api.DeleteAsync(ruta);
            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Contains("1 nota registrada", (await LeerAsync<ProblemDetails>(respuesta)).Detail);
            Assert.Equal(HttpStatusCode.OK, (await _api.GetAsync(ruta)).StatusCode);
        }
    }

    [Fact]
    public async Task Notas_FiltraPorEstudianteYProfesor()
    {
        var (profesor, estudiante) = await CrearRelacionesAsync();
        var otroEstudiante = await CrearPersonaAsync("estudiantes", "Estudiante Dos");
        var otroProfesor = await CrearPersonaAsync("profesores", "Profesor Dos");
        await CrearNotaAsync(profesor, estudiante, 4);
        await CrearNotaAsync(otroProfesor, estudiante, 3);
        await CrearNotaAsync(profesor, otroEstudiante, 2);

        Assert.Equal(2, (await ListarAsync<NotaDto>($"/api/notas?idEstudiante={estudiante}")).Total);
        Assert.Equal(2, (await ListarAsync<NotaDto>($"/api/notas?idProfesor={profesor}")).Total);
        var ambos = await ListarAsync<NotaDto>($"/api/notas?idEstudiante={estudiante}&idProfesor={profesor}");
        Assert.Equal(4, Assert.Single(ambos.Elementos).Valor);
    }

    [Fact]
    public async Task Resumen_CalculaPromediosYAprobadas()
    {
        var vacio = await _api.GetFromJsonAsync<ResumenDto>("/api/resumen");
        Assert.Null(vacio!.PromedioGeneral);

        var (profesor, estudiante) = await CrearRelacionesAsync();
        await CrearNotaAsync(profesor, estudiante, 2.9m);
        await CrearNotaAsync(profesor, estudiante, 3.0m);
        await CrearNotaAsync(profesor, estudiante, 4.0m);

        var resumen = await _api.GetFromJsonAsync<ResumenDto>("/api/resumen");
        Assert.Equal((3.3m, 2, 1), (resumen!.PromedioGeneral, resumen.NotasAprobadas, resumen.NotasReprobadas));
        Assert.Equal(3.3m, Assert.Single(resumen.MejoresEstudiantes).Promedio);
    }

    private async Task<(int Profesor, int Estudiante)> CrearRelacionesAsync() =>
        (await CrearPersonaAsync("profesores", "Profesor Uno"),
         await CrearPersonaAsync("estudiantes", "Estudiante Uno"));

    private async Task<int> CrearPersonaAsync(string recurso, string nombre) =>
        (await LeerAsync<OpcionDto>(await _api.PostAsJsonAsync($"/api/{recurso}", new { nombre }))).Id;

    private Task<HttpResponseMessage> CrearNotaAsync(int idProfesor, int idEstudiante, decimal valor) =>
        _api.PostAsJsonAsync("/api/notas", new { nombre = "Parcial 1", idProfesor, idEstudiante, valor });

    private async Task<ResultadoPaginado<T>> ListarAsync<T>(string ruta) =>
        (await _api.GetFromJsonAsync<ResultadoPaginado<T>>(ruta))!;

    private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta) =>
        (await respuesta.Content.ReadFromJsonAsync<T>())!;
}

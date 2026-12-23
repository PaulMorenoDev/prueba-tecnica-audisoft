using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Data;

/// <summary>Carga datos ficticios cuando la base está vacía, para ver la paginación desde el inicio.</summary>
public static class DatosEjemplo
{
    private static readonly string[] Estudiantes =
    [
        "Valentina Gómez Ríos", "Santiago Pérez Muñoz", "Mariana López Díaz", "Andrés Ramírez Peña",
        "Camila Torres Vélez", "Julián Martínez Soto", "Laura Sánchez Patiño", "Nicolás Hernández Gil",
        "Daniela Castro Mejía", "Sebastián Vargas León", "Isabella Rojas Cárdenas", "Felipe Moreno Acuña",
        "Gabriela Ortiz Beltrán", "Tomás Jiménez Rincón", "Sofía Álvarez Nieto", "Mateo Ruiz Cortés",
        "Paula Medina Ospina", "Esteban Suárez Páez", "Natalia Romero Ibáñez", "Samuel Guerrero Lara",
        "Juliana Navarro Quintero", "Emilio Cáceres Duarte", "Verónica Salazar Pinzón", "Martín Bermúdez Franco"
    ];

    private static readonly (string Nombre, string Asignatura)[] Profesores =
    [
        ("Carlos Alberto Méndez", "Cálculo"), ("Lucía Fernández Arango", "Física"),
        ("Hernán Darío Quiñones", "Programación"), ("Beatriz Elena Zúñiga", "Estadística"),
        ("Óscar Iván Restrepo", "Bases de datos"), ("Adriana Marcela Peñuela", "Inglés")
    ];

    private static readonly string[] Evaluaciones = ["Parcial 1", "Parcial 2", "Proyecto final"];

    public static async Task CargarAsync(NotasDbContext contexto)
    {
        if (await contexto.Estudiantes.AnyAsync() || await contexto.Profesores.AnyAsync())
        {
            return;
        }

        var estudiantes = Estudiantes.Select(nombre => new Estudiante { Nombre = nombre }).ToList();
        var profesores = Profesores.Select(p => new Profesor { Nombre = p.Nombre }).ToList();
        contexto.AddRange(estudiantes);
        contexto.AddRange(profesores);

        // Semilla fija: los datos son siempre los mismos.
        var aleatorio = new Random(2026);
        for (var i = 0; i < estudiantes.Count; i++)
        {
            for (var j = 0; j < Evaluaciones.Length; j++)
            {
                var indice = (i + j) % profesores.Count;
                contexto.Notas.Add(new Nota
                {
                    Nombre = $"{Evaluaciones[j]} - {Profesores[indice].Asignatura}",
                    Estudiante = estudiantes[i],
                    Profesor = profesores[indice],
                    Valor = aleatorio.Next(20, 51) / 10m
                });
            }
        }

        await contexto.SaveChangesAsync();
    }
}

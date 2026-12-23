-- Datos ficticios de ejemplo. Solo se cargan si las tablas están vacías.
-- Ejecutar después de 01_CrearBaseDatos.sql.
USE AudiSoftNotasDB;
GO

SET XACT_ABORT ON;

IF NOT EXISTS (SELECT 1 FROM Estudiante) AND NOT EXISTS (SELECT 1 FROM Profesor)
BEGIN
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT Estudiante ON;
    INSERT INTO Estudiante (id, nombre) VALUES
        (1, N'Valentina Gómez Ríos'),
        (2, N'Santiago Pérez Muñoz'),
        (3, N'Mariana López Díaz'),
        (4, N'Andrés Ramírez Peña'),
        (5, N'Camila Torres Vélez'),
        (6, N'Julián Martínez Soto'),
        (7, N'Laura Sánchez Patiño'),
        (8, N'Nicolás Hernández Gil'),
        (9, N'Daniela Castro Mejía'),
        (10, N'Sebastián Vargas León'),
        (11, N'Isabella Rojas Cárdenas'),
        (12, N'Felipe Moreno Acuña'),
        (13, N'Gabriela Ortiz Beltrán'),
        (14, N'Tomás Jiménez Rincón'),
        (15, N'Sofía Álvarez Nieto'),
        (16, N'Mateo Ruiz Cortés'),
        (17, N'Paula Medina Ospina'),
        (18, N'Esteban Suárez Páez'),
        (19, N'Natalia Romero Ibáñez'),
        (20, N'Samuel Guerrero Lara'),
        (21, N'Juliana Navarro Quintero'),
        (22, N'Emilio Cáceres Duarte'),
        (23, N'Verónica Salazar Pinzón'),
        (24, N'Martín Bermúdez Franco');
    SET IDENTITY_INSERT Estudiante OFF;

    SET IDENTITY_INSERT Profesor ON;
    INSERT INTO Profesor (id, nombre) VALUES
        (1, N'Carlos Alberto Méndez'),
        (2, N'Lucía Fernández Arango'),
        (3, N'Hernán Darío Quiñones'),
        (4, N'Beatriz Elena Zúñiga'),
        (5, N'Óscar Iván Restrepo'),
        (6, N'Adriana Marcela Peñuela');
    SET IDENTITY_INSERT Profesor OFF;

    SET IDENTITY_INSERT Nota ON;
    INSERT INTO Nota (id, nombre, idProfesor, idEstudiante, valor) VALUES
        (1, N'Parcial 1 - Cálculo', 1, 1, 2.40),
        (2, N'Parcial 2 - Física', 2, 1, 2.80),
        (3, N'Proyecto final - Programación', 3, 1, 4.80),
        (4, N'Parcial 1 - Física', 2, 2, 5.00),
        (5, N'Parcial 2 - Programación', 3, 2, 4.80),
        (6, N'Proyecto final - Estadística', 4, 2, 2.20),
        (7, N'Parcial 1 - Programación', 3, 3, 4.00),
        (8, N'Parcial 2 - Estadística', 4, 3, 4.60),
        (9, N'Proyecto final - Bases de datos', 5, 3, 3.90),
        (10, N'Parcial 1 - Estadística', 4, 4, 3.10),
        (11, N'Parcial 2 - Bases de datos', 5, 4, 4.80),
        (12, N'Proyecto final - Inglés', 6, 4, 2.60),
        (13, N'Parcial 1 - Bases de datos', 5, 5, 3.20),
        (14, N'Parcial 2 - Inglés', 6, 5, 3.50),
        (15, N'Proyecto final - Cálculo', 1, 5, 2.30),
        (16, N'Parcial 1 - Inglés', 6, 6, 2.90),
        (17, N'Parcial 2 - Cálculo', 1, 6, 3.50),
        (18, N'Proyecto final - Física', 2, 6, 2.30),
        (19, N'Parcial 1 - Cálculo', 1, 7, 3.60),
        (20, N'Parcial 2 - Física', 2, 7, 4.40),
        (21, N'Proyecto final - Programación', 3, 7, 2.00),
        (22, N'Parcial 1 - Física', 2, 8, 4.70),
        (23, N'Parcial 2 - Programación', 3, 8, 3.20),
        (24, N'Proyecto final - Estadística', 4, 8, 4.50),
        (25, N'Parcial 1 - Programación', 3, 9, 2.80),
        (26, N'Parcial 2 - Estadística', 4, 9, 3.90),
        (27, N'Proyecto final - Bases de datos', 5, 9, 4.50),
        (28, N'Parcial 1 - Estadística', 4, 10, 2.00),
        (29, N'Parcial 2 - Bases de datos', 5, 10, 2.40),
        (30, N'Proyecto final - Inglés', 6, 10, 4.20),
        (31, N'Parcial 1 - Bases de datos', 5, 11, 2.40),
        (32, N'Parcial 2 - Inglés', 6, 11, 2.30),
        (33, N'Proyecto final - Cálculo', 1, 11, 2.00),
        (34, N'Parcial 1 - Inglés', 6, 12, 4.40),
        (35, N'Parcial 2 - Cálculo', 1, 12, 2.20),
        (36, N'Proyecto final - Física', 2, 12, 3.70),
        (37, N'Parcial 1 - Cálculo', 1, 13, 2.80),
        (38, N'Parcial 2 - Física', 2, 13, 2.30),
        (39, N'Proyecto final - Programación', 3, 13, 2.90),
        (40, N'Parcial 1 - Física', 2, 14, 3.00),
        (41, N'Parcial 2 - Programación', 3, 14, 4.60),
        (42, N'Proyecto final - Estadística', 4, 14, 3.80),
        (43, N'Parcial 1 - Programación', 3, 15, 2.80),
        (44, N'Parcial 2 - Estadística', 4, 15, 3.60),
        (45, N'Proyecto final - Bases de datos', 5, 15, 2.20),
        (46, N'Parcial 1 - Estadística', 4, 16, 5.00),
        (47, N'Parcial 2 - Bases de datos', 5, 16, 3.90),
        (48, N'Proyecto final - Inglés', 6, 16, 2.60),
        (49, N'Parcial 1 - Bases de datos', 5, 17, 2.20),
        (50, N'Parcial 2 - Inglés', 6, 17, 5.00),
        (51, N'Proyecto final - Cálculo', 1, 17, 4.40),
        (52, N'Parcial 1 - Inglés', 6, 18, 4.50),
        (53, N'Parcial 2 - Cálculo', 1, 18, 2.00),
        (54, N'Proyecto final - Física', 2, 18, 2.70),
        (55, N'Parcial 1 - Cálculo', 1, 19, 4.60),
        (56, N'Parcial 2 - Física', 2, 19, 2.80),
        (57, N'Proyecto final - Programación', 3, 19, 4.70),
        (58, N'Parcial 1 - Física', 2, 20, 2.30),
        (59, N'Parcial 2 - Programación', 3, 20, 4.20),
        (60, N'Proyecto final - Estadística', 4, 20, 2.90),
        (61, N'Parcial 1 - Programación', 3, 21, 2.70),
        (62, N'Parcial 2 - Estadística', 4, 21, 4.00),
        (63, N'Proyecto final - Bases de datos', 5, 21, 4.10),
        (64, N'Parcial 1 - Estadística', 4, 22, 4.70),
        (65, N'Parcial 2 - Bases de datos', 5, 22, 2.60),
        (66, N'Proyecto final - Inglés', 6, 22, 4.40),
        (67, N'Parcial 1 - Bases de datos', 5, 23, 2.60),
        (68, N'Parcial 2 - Inglés', 6, 23, 3.90),
        (69, N'Proyecto final - Cálculo', 1, 23, 3.30),
        (70, N'Parcial 1 - Inglés', 6, 24, 3.70),
        (71, N'Parcial 2 - Cálculo', 1, 24, 2.10),
        (72, N'Proyecto final - Física', 2, 24, 3.20);
    SET IDENTITY_INSERT Nota OFF;

    COMMIT;
END;
GO

CREATE TABLE TBL_Usuario (
    IdUsuario CHAR(36) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT null,
    contrasena VARCHAR(100) NOT null,
   	Habilitado TINYINT(1) NOT NULL
);


CREATE TABLE TBL_Rol (
    IdRol CHAR(36) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
   	Habilitado TINYINT(1) NOT NULL
);

CREATE TABLE TBL_UsuarioRol (
    IdUsuario CHAR(36) NOT NULL,
    IdRol CHAR(36) NOT NULL,
    Habilitado TINYINT(1) NOT NULL,
    PRIMARY KEY (IdUsuario, IdRol),
    FOREIGN KEY (IdUsuario) REFERENCES TBL_Usuario(IdUsuario) ON DELETE CASCADE,
    FOREIGN KEY (IdRol) REFERENCES TBL_Rol(IdRol) ON DELETE CASCADE
);

CREATE TABLE TBL_Materia (
	IdMateria CHAR(36) PRIMARY KEY,
	IdProfesor CHAR(36) NOT null,
	Creditos INT CHECK (creditos BETWEEN 1 AND 9),
    Nombre VARCHAR(25) NOT NULL,
    Habilitado TINYINT(1) NOT NULL,
    FOREIGN KEY (IdProfesor) REFERENCES TBL_Usuario(IdUsuario) ON DELETE CASCADE
);



CREATE TABLE TBL_EstudiantesMaterias (
    IdEstudiante CHAR(36) NOT NULL,
    IdMateria CHAR(36) NOT NULL,
    Habilitado TINYINT(1) NOT NULL,
    PRIMARY KEY (IdEstudiante, IdMateria),
    FOREIGN KEY (IdEstudiante) REFERENCES TBL_Usuario(IdUsuario) ON DELETE CASCADE,
    FOREIGN KEY (IdMateria) REFERENCES TBL_Materia(IdMateria) ON DELETE CASCADE
);

INSERT INTO tbl_usuario (IdUsuario, nombre, email, contrasena, Habilitado)
VALUES
    ('b2c3d4e5-f6a7-4589-bcde-2345678901fa', 'profesor1', 'profesor1@gmail.com', '12345', 1),
    ('c3d4e5f6-a7b8-4489-cdef-3456789012cb', 'profesor2', 'profesor2@gmail.com', '12345', 1),
    ('d4e5f6a7-b8c9-4389-def0-4567890123dc', 'profesor3', 'profesor3@gmail.com', '12345', 1),
    ('e5f6a7b8-c9d0-4289-ef01-5678901234ed', 'profesor4', 'profesor4@gmail.com', '12345', 1),
    ('f6a7b8c9-d0e1-4189-f012-6789012345fe', 'profesor5', 'profesor5@gmail.com', '12345', 1);

INSERT INTO tbl_rol (IdRol, nombre, Habilitado)
VALUES
    ('a1b2c3d4-e5f6-4789-abcd-1234567890ef', 'Estudiante', 1),
    ('b2c3d4e5-f6a7-4589-bcde-2345678901fa', 'Profesor', 1);
    
INSERT INTO tbl_usuariorol (IdUsuario, IdRol, Habilitado)
values
	('b2c3d4e5-f6a7-4589-bcde-2345678901fa', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 1),
	('c3d4e5f6-a7b8-4489-cdef-3456789012cb', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 1),
	('d4e5f6a7-b8c9-4389-def0-4567890123dc', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 1),
	('e5f6a7b8-c9d0-4289-ef01-5678901234ed', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 1),
	('f6a7b8c9-d0e1-4189-f012-6789012345fe', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 1);

INSERT INTO tbl_materia (IdMateria, IdProfesor, Creditos, Nombre, Habilitado)
VALUES
    ('a1b2c3d4-e5f6-4789-abcd-1234567890ef', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 3, 'Matemáticas', 1),
    ('b2c3d4e5-f6a7-4589-bcde-2345678901fa', 'b2c3d4e5-f6a7-4589-bcde-2345678901fa', 3, 'Física', 1),
    ('c3d4e5f6-a7b8-4489-cdef-3456789012cb', 'c3d4e5f6-a7b8-4489-cdef-3456789012cb', 3, 'Historia', 1),
    ('d4e5f6a7-b8c9-4389-def0-4567890123dc', 'c3d4e5f6-a7b8-4489-cdef-3456789012cb', 3, 'Geografía', 1),
    ('e5f6a7b8-c9d0-4289-ef01-5678901234ed', 'd4e5f6a7-b8c9-4389-def0-4567890123dc', 3, 'Biología', 1),
    ('f6a7b8c9-d0e1-4189-f012-6789012345fe', 'd4e5f6a7-b8c9-4389-def0-4567890123dc', 3, 'Química', 1),
    ('a7b8c9d0-e1f2-4989-f012-6789012345fe', 'e5f6a7b8-c9d0-4289-ef01-5678901234ed', 3, 'Literatura', 1),
    ('b8c9d0e1-f2a3-4889-ef01-6789012345fe', 'e5f6a7b8-c9d0-4289-ef01-5678901234ed', 3, 'Filosofía', 1),
    ('c9d0e1f2-a3b4-4789-ef01-6789012345fe', 'f6a7b8c9-d0e1-4189-f012-6789012345fe', 3, 'Educación Física', 1),
    ('d0e1f2a3-b4c5-4689-ef01-6789012345fe', 'f6a7b8c9-d0e1-4189-f012-6789012345fe', 3, 'Arte', 1);
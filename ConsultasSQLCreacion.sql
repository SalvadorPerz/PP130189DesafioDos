-- Tabla Instructor
CREATE TABLE Instructor (
    IdInstructor INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Especialidad VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL
);

-- Tabla Curso
CREATE TABLE Curso (
    IdCurso INT PRIMARY KEY IDENTITY(1,1),
    Titulo VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(300),
    Nivel VARCHAR(50) NOT NULL,
    IdInstructor INT NOT NULL,
    CONSTRAINT FK_Curso_Instructor FOREIGN KEY (IdInstructor) REFERENCES Instructor(IdInstructor)
);

-- Tabla Estudiante
CREATE TABLE Estudiante (
    IdEstudiante INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    FechaNacimiento DATE NOT NULL
);

-- Tabla Inscripcion
CREATE TABLE Inscripcion (
    IdInscripcion INT PRIMARY KEY IDENTITY(1,1),
    FechaInscripcion DATE NOT NULL,
    IdEstudiante INT NOT NULL,
    IdCurso INT NOT NULL,
    CONSTRAINT FK_Inscripcion_Estudiante FOREIGN KEY (IdEstudiante) REFERENCES Estudiante(IdEstudiante),
    CONSTRAINT FK_Inscripcion_Curso FOREIGN KEY (IdCurso) REFERENCES Curso(IdCurso)
);
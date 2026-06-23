class Profesor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public List<Curso> Cursos { get; set; } = new();
}

class Curso
{
    public int Id { get; set; }
    public string NombreCurso { get; set; } = "";
    public int ProfesorId { get; set; }
    public Profesor? Profesor { get; set; }
    public List<CursoEstudiante> CursoEstudiantes { get; set; } = new();
    public List<Leccion> Lecciones { get; set; } = new();
}

class CursoEstudiante
{
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
}

class Estudiante
{
    public int Id { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public List<CursoEstudiante> CursoEstudiantes { get; set; } = new();
    public List<Calificacion> Calificaciones { get; set; } = new();
}

class Leccion
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public DateTime Fecha { get; set; }
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public List<Calificacion> Calificaciones { get; set; } = new();
}

class Calificacion
{
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    public int LeccionId { get; set; }
    public Leccion? Leccion { get; set; }
    public double Nota { get; set; }
}
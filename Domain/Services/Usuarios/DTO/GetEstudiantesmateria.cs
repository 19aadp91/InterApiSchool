namespace Domain.Services.Usuarios.DTO
{
    public class GetEstudiantesmateria
    {
        public Guid IdMateria { get; set; }
        public string NombreProfesor { get; set; } = null!;
        public int Creditos { get; set; }
        public string Nombre { get; set; } = null!;
        public bool Habilitado { get; set; }
        public List<string> Compañeros { get; set; } = [];

    }
}

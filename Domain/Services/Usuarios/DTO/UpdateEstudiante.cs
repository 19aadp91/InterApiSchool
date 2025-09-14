namespace Domain.Services.Usuarios.DTO
{
    public class UpdateEstudiante
    {
        public string Nombre { get; set; } = null!;

        public string? Contrasena { get; set; } = null!;

        public List<Guid> Materias { get; set; } = [];
    }
}

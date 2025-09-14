namespace Domain.Services.Usuarios.DTO
{
    public class GetEstudiante
    {
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool Habilitado { get; set; }
        public List<GetEstudiantesmateria> Materias { get; set; } = [];
    }
}

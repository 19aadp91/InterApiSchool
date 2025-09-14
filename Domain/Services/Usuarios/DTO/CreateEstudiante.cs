namespace Domain.Services.Usuarios.DTO
{
    public class CreateEstudiante
    {
        public string Nombre { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Contrasena { get; set; } = null!;
    }
}

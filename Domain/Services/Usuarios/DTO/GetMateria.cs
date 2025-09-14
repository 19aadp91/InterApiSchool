using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Usuarios.DTO
{
    public class GetMateria
    {
        public Guid IdMateria { get; set; }

        public int Creditos { get; set; }

        public string Nombre { get; set; } = null!;

        public string NombreProfesor { get; set; } = null!;
    }
}

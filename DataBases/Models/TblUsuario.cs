using System;
using System.Collections.Generic;

namespace DataBases.Models;

public partial class TblUsuario
{
    public Guid IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public bool Habilitado { get; set; }

    public virtual ICollection<TblEstudiantesmateria> TblEstudiantesmateria { get; set; } = [];

    public virtual ICollection<TblMateria> TblMateria { get; set; } = [];

    public virtual ICollection<TblUsuariorol> TblUsuariorols { get; set; } = [];
}

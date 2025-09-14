using System;
using System.Collections.Generic;

namespace DataBases.Models;

public partial class TblEstudiantesmateria
{
    public Guid IdEstudiante { get; set; }

    public Guid IdMateria { get; set; }

    public bool Habilitado { get; set; }

    public virtual TblUsuario IdEstudianteNavigation { get; set; } = null!;

    public virtual TblMateria IdMateriaNavigation { get; set; } = null!;
}

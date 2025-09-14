using System;
using System.Collections.Generic;

namespace DataBases.Models;

public partial class TblRol
{
    public Guid IdRol { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Habilitado { get; set; }

    public virtual ICollection<TblUsuariorol> TblUsuariorols { get; set; } = new List<TblUsuariorol>();
}

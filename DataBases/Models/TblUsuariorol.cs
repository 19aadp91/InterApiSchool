using System;
using System.Collections.Generic;

namespace DataBases.Models;

public partial class TblUsuariorol
{
    public Guid IdUsuario { get; set; }

    public Guid IdRol { get; set; }

    public bool Habilitado { get; set; }

    public virtual TblRol IdRolNavigation { get; set; } = null!;

    public virtual TblUsuario IdUsuarioNavigation { get; set; } = null!;
}

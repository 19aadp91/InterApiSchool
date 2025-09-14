namespace DataBases.Models;

public partial class TblMateria
{
    public Guid IdMateria { get; set; }

    public Guid IdProfesor { get; set; }

    public int Creditos { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Habilitado { get; set; }

    public virtual TblUsuario IdProfesorNavigation { get; set; } = null!;

    public virtual ICollection<TblEstudiantesmateria> TblEstudiantesmateria { get; set; } = new List<TblEstudiantesmateria>();
}

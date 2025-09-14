using Domain.Services.Usuarios.DTO;
using Infrastructure.Models;

namespace Domain.Services.Usuarios.BusinessLogic
{
    public interface IUsuariosServices
    {
        Task<Response<GetEstudiante>> GetEstudiante();
        Task<Response<List<GetEstudiante>>> GetEstudiantes();
        Task<Response<string>> DeleteEstudiante();
        Task<Response<string>> CreateEstudiante(CreateEstudiante create);
        Task<Response<string>> UpdateEstudiante(UpdateEstudiante update);
        Task<Response<List<GetMateria>>> GetMateria();
    }
}

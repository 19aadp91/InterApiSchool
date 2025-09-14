using Domain.Services.Usuarios.BusinessLogic;
using Domain.Services.Usuarios.DTO;
using Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController(IUsuariosServices usuariosServices) : ControllerBase
    {
        private readonly IUsuariosServices _usuariosServices = usuariosServices;

        [HttpPost]
        public async Task<ActionResult<Response<string>>> Create([FromBody] CreateEstudiante create) => Ok(await _usuariosServices.CreateEstudiante(create));

        [HttpGet("estudiante")]
        public async Task<ActionResult<Response<GetEstudiante>>> GetEstudiante() => Ok(await _usuariosServices.GetEstudiante());

        [HttpGet("estudiantes")]
        public async Task<ActionResult<Response<List<GetEstudiante>>>> GetEstudiantes() => Ok(await _usuariosServices.GetEstudiantes());

        [HttpGet("Materia")]
        public async Task<ActionResult<Response<List<GetMateria>>>> GetMateria() => Ok(await _usuariosServices.GetMateria());

        [HttpPut]
        public async Task<ActionResult<Response<string>>> UpdateEstudiante([FromBody] UpdateEstudiante update) => Ok(await _usuariosServices.UpdateEstudiante(update));

        [HttpDelete]
        public async Task<ActionResult<Response<string>>> DeleteEstudiante() => Ok(await _usuariosServices.DeleteEstudiante());
    }
}

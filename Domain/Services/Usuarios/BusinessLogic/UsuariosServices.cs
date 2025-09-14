using DataBases.Models;
using Domain.Services.Loguin.DTO;
using Domain.Services.Usuarios.DTO;
using Infrastructure.Models;
using Infrastructure.Utils.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Domain.Services.Usuarios.BusinessLogic
{
    public class UsuariosServices(IUnitOfWork<SchooldbContext> unitOfWork, IHttpContextAccessor contextAccessor) : IUsuariosServices
    {
        private readonly IUnitOfWork<SchooldbContext> _unitOfWork = unitOfWork;
        private readonly IHttpContextAccessor _contextAccessor = contextAccessor;

        public async Task<Response<GetEstudiante>> GetEstudiante()
        {
            try
            {
                var email = GetEmailToken();

                var item = (await _unitOfWork.Repository<TblUsuario>().GetAsync(x=> x.Email == email && x.Habilitado, 
                    includeProperties: "TblEstudiantesmateria.IdMateriaNavigation,TblUsuariorols.IdRolNavigation")).FirstOrDefault();

                if(item == null) return new() { Errors = [new() { Message = "El usuario no existe" }] };

                if (!item.TblUsuariorols.Select(x => x.IdRolNavigation.Nombre).Contains("Estudiante")) return new() { Errors = [new() { Message = "No estas registrado como estudiante" }] };

                var companeros = await _unitOfWork.Repository<TblEstudiantesmateria>().GetAsync(x=> item.TblEstudiantesmateria.Select(y => y.IdMateria).Contains(x.IdMateria), includeProperties : "IdEstudianteNavigation");

                var profesor = await _unitOfWork.Repository<TblMateria>().GetAsync(x => item.TblEstudiantesmateria.Select(y => y.IdMateria).Contains(x.IdMateria), includeProperties: "IdProfesorNavigation");

                return new()
                {
                    Body = new()
                    {
                        Email = item.Email,
                        Nombre = item.Nombre,
                        Habilitado = item.Habilitado,
                        Materias = item.TblEstudiantesmateria.Select(x => x.IdMateriaNavigation).Select(x =>
                        {
                            return new GetEstudiantesmateria()
                            {
                                Nombre = x.Nombre,
                                Habilitado = x.Habilitado,
                                Creditos = x.Creditos,
                                IdMateria = x.IdMateria,
                                NombreProfesor = profesor.Where(y=> y.IdMateria == x.IdMateria).First().IdProfesorNavigation.Nombre,
                                Compañeros = companeros.Where(y => y.IdMateria == x.IdMateria).Select(y=> y.IdEstudianteNavigation.Nombre).ToList()

                            };
                        }).ToList()
                    }
                };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }

        public async Task<Response<List<GetMateria>>> GetMateria()
        {
            try
            {
                var item = (await _unitOfWork.Repository<TblMateria>().GetAsync(x => x.Habilitado, includeProperties : "IdProfesorNavigation")).ToList();

                return new()
                {
                    Body = item.Select(x =>
                    {
                        return new GetMateria()
                        {
                            Creditos = x.Creditos,
                            IdMateria = x.IdMateria,
                            Nombre = x.Nombre,
                            NombreProfesor = x.IdProfesorNavigation.Nombre
                        };
                    }).ToList()
                };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }

        public async Task<Response<List<GetEstudiante>>> GetEstudiantes()
        {
            try
            {
                var item = (await _unitOfWork.Repository<TblUsuario>().GetAsync(x=> x.TblUsuariorols.Any(y => y.IdRolNavigation.Nombre == "Estudiante") && x.Habilitado,
                    includeProperties: "TblEstudiantesmateria.IdMateriaNavigation.IdProfesorNavigation,TblUsuariorols.IdRolNavigation")).ToList();

                return new()
                {
                    Body = item.Select(y=>
                    {
                        return new GetEstudiante()
                        {
                            Email = y.Email,
                            Nombre = y.Nombre,
                            Habilitado = y.Habilitado,
                            Materias = y.TblEstudiantesmateria.Select(x => x.IdMateriaNavigation).Select(x =>
                            {
                                return new GetEstudiantesmateria()
                                {
                                    Nombre = x.Nombre,
                                    Habilitado = x.Habilitado,
                                    Creditos = x.Creditos,
                                    IdMateria = x.IdMateria,
                                    NombreProfesor = x.IdProfesorNavigation.Nombre,
                                    Compañeros = []

                                };
                            }).ToList()
                        };
                    }).ToList(),
                };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }

        public async Task<Response<string>> DeleteEstudiante()
        {
            try
            {
                var email = GetEmailToken();

                var item = (await _unitOfWork.Repository<TblUsuario>().GetAsync(x => x.Email == email && x.Habilitado)).FirstOrDefault();

                if (item == null) return new() { Errors = [new() { Message = "El usuario no existe" }] };

                item.Habilitado = false;

                _unitOfWork.Repository<TblUsuario>().Update(item);

                await _unitOfWork.SaveAsync();

                return new() { Body = "Eliminado" };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }

        public async Task<Response<string>> CreateEstudiante(CreateEstudiante create)
        {
            try
            {
                var item = (await _unitOfWork.Repository<TblUsuario>().GetAsync(x => x.Email == create.Email)).FirstOrDefault();

                if (item != null) return new() { Errors = [new() { Message = "Ya existe un usuario con este email" }] };

                var id = Guid.NewGuid();

                await _unitOfWork.Repository<TblUsuario>().InsertAsync(new()
                {
                    Email = create.Email,
                    Contrasena = create.Contrasena,
                    Nombre = create.Nombre,
                    Habilitado = true,
                    IdUsuario = id
                });

                await _unitOfWork.SaveAsync();

                var rol = (await _unitOfWork.Repository<TblRol>().GetAsync(x => x.Nombre == "Estudiante")).First();

                await _unitOfWork.Repository<TblUsuariorol>().InsertAsync(new() { Habilitado = true,IdRol = rol.IdRol, IdUsuario = id});

                await _unitOfWork.SaveAsync();

                return new()
                {
                    Body = "Usuario creado"
                };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }

        public async Task<Response<string>> UpdateEstudiante(UpdateEstudiante update)
        {
            try
            {
                var email = GetEmailToken();

                var item = (await _unitOfWork.Repository<TblUsuario>().GetAsync(x => x.Email == email && x.Habilitado,
                includeProperties : "TblEstudiantesmateria")).FirstOrDefault();

                if (item == null) return new() { Errors = [new() { Message = "El usuario no existe" }] };

                update.Materias = update.Materias.Distinct().ToList();

                if (update.Materias.Count > 3) return new() { Errors = [new() { Message = "Solo se puede seleccionar 3 materias" }] };

                var materias = await _unitOfWork.Repository<TblMateria>().GetAsync(x=> update.Materias.Contains(x.IdMateria));

                if(materias.GroupBy(m => m.IdProfesor).Any(g => g.Count() > 1)) return new() { Errors = [new() { Message = "No puedes tener más de 2 clase con el mismo profesor" }] };

                _unitOfWork.Repository<TblEstudiantesmateria>().DeleteRange(item.TblEstudiantesmateria);

                await _unitOfWork.SaveAsync();

                await _unitOfWork.Repository<TblEstudiantesmateria>().AddRangeAsync(update.Materias.Select(x => { return new TblEstudiantesmateria() { IdEstudiante = item.IdUsuario, IdMateria = x, Habilitado = true }; }));

                await _unitOfWork.SaveAsync();

                _unitOfWork.Repository<TblUsuario>().Update(new()
                {
                    Email = email!,
                    Contrasena = update.Contrasena ?? item.Contrasena,
                    Nombre = update.Nombre,
                    Habilitado = true,
                    IdUsuario = item.IdUsuario
                });

                await _unitOfWork.SaveAsync();

                return new()
                {
                    Body = "Estudiante Actualizado"
                };
            }
            catch
            {
                return new() { Errors = [new() { Message = "ha ocurrido un error procesando la solicitud" }] };
            }
        }



        private string? GetEmailToken()
        {
            string token = _contextAccessor.HttpContext.Request.Headers["AuthorizationAPI"]!;

            var key = Encoding.ASCII.GetBytes("wuhihvwhvqjqjo9r89nlgmnldlofwqsfgtrhnvb3456823fthmglkrnkjbvdksbjhbfjbvprobprjb");

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };

            new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out var rawValidatedToken);

            var jwt = (JwtSecurityToken)rawValidatedToken;

            return jwt.Claims.Where(x => x.Type == "email").Select(x => x.Value).First();

        }
    }
}

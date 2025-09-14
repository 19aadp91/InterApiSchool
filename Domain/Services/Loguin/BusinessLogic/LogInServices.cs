using DataBases.Models;
using Domain.Services.Loguin.DTO;
using Infrastructure.Models;
using Infrastructure.Utils.UnitOfWork;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Domain.Services.Loguin.BusinessLogic
{
    public class LogInServices(IUnitOfWork<SchooldbContext> unitOfWork) : ILogInServices
    {
        private readonly IUnitOfWork<SchooldbContext> _unitOfWork = unitOfWork;

        public async Task<Response<Token>> GenerateTokenAsync(UserCredential userCredential)
        {
            try
            {
                var user = await GetUserInfo(userCredential);

                if (user == null) return new() { Errors = [new() { Message = "El usuario no existe o no tiene privilegios asociados o la contraseña es incorrecta" }] };

                return new() { Body = CreateToken(user!) };
            }
            catch
            {
                return new() { Errors = new List<Error>() { new() { Message = "ha ocurrido un error procesando la solicitud" } } };
            }
        }

        private async Task<TblUsuario?> GetUserInfo(UserCredential userCredential)
        {
            var user = (await _unitOfWork.Repository<TblUsuario>().GetAsync(user =>
            user.Email == userCredential.Email && user.Habilitado && user.Contrasena == userCredential.Password &&
                user.TblUsuariorols.Any(
                    userRoles => userRoles.IdRolNavigation.Habilitado),
                    includeProperties: "TblUsuariorols.IdRolNavigation"
                )).FirstOrDefault();

            return user!;
        }

        private static Token CreateToken(TblUsuario User)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyBytes = Encoding.ASCII.GetBytes("wuhihvwhvqjqjo9r89nlgmnldlofwqsfgtrhnvb3456823fthmglkrnkjbvdksbjhbfjbvprobprjb");

            var roles = User.TblUsuariorols.Select(
                x => x.IdRolNavigation.Nombre
                ).Distinct().Select(x => new Claim(ClaimTypes.Role, x)).ToList();

            List<Claim> claims =
            [
                .. roles,
                new Claim(ClaimTypes.Email, User.Email),
                new Claim(ClaimTypes.Name, $"{User.Nombre}"),
            ];

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(120),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature),
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new() { AccessToken = tokenHandler.WriteToken(token) };
        }
    }
}

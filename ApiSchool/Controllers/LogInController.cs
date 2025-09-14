using Domain.Services.Loguin.BusinessLogic;
using Domain.Services.Loguin.DTO;
using Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogInController(ILogInServices logInServices) : ControllerBase
    {
        private readonly ILogInServices _logInServices = logInServices;

        [HttpPost]
        public async Task<ActionResult<Response<Token>>> GenerateTokenAsync(UserCredential userCredential) => Ok(await _logInServices.GenerateTokenAsync(userCredential));
    }
}

using Domain.Services.Loguin.DTO;
using Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Loguin.BusinessLogic
{
    public interface ILogInServices
    {
        Task<Response<Token>> GenerateTokenAsync(UserCredential userCredential);
    }
}

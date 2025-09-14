using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Loguin.DTO
{
    public class UserCredential
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}

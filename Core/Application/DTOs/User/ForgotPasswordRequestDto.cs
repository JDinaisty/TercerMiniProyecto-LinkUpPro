using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.User
{
    public class ForgotPasswordRequestDto
    {
        public required string UserName { get; set; }
        public required string origin { get; set; }
    }
}

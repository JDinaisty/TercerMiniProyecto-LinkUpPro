using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class LoginVM
    {

        public required string Username { get; set; }
        public required string Password { get; set; }
        public bool keepSecionActive { get; set; }
    }
}


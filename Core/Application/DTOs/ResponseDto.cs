using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class ResponseDto
    {
        public required bool HasError { get; set; }
        public string Error { get; set; }
    }
}

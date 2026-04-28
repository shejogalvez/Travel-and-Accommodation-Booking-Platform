using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Dto
{
    public class JwtTokenResponse
    {
        public required string AccessToken { get; set; }
    }
}
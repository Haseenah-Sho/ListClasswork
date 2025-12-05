using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Dto
{
    public class UserDto
    {
        public int Id{ get; set; }
        public string CreatedBy{ get; set; } = default!;
        public DateTime DateCreated { get; set; }
        public bool IsDeleted { get; set; }
        public string Email{ get; set; } = default!;
        public string Password{ get; set; } = default!;
        public string Role{ get; set; } = default!;
    }

    // public class LoginRequest
    // {
    //     public string Email{ get; set; } = default!;
    //     public string Password{ get; set; } = default!;

    //     public LoginRequest(string email, string password)
    //     {
    //         Email = email;
    //         Password = password;
    //     }
    // }

    public record LoginRequest(string Email, string Password);

    // public class LoginResponse
    // {
    //     public int Id{ get; set; }
    //     public string Email{ get; set; } = default!;
    //     public string Role{ get; set; } = default!;
    // }

    public record LoginResponse(int Id,string Email, string Role);
}
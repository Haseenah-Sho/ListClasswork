using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Models.Entities
{
    public class User: BaseEntity
    {
        public string Email{ get; set; } = default!;
        public string Password{ get; set; } = default!;
        public string Role{ get; set; } = default!;

        public User(string email,string password,string role, string createdBy) : base(createdBy)
        {
            Email = email;
            Password = password;
            Role = role;
            
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Models.Entities
{
    public class Guardian : BaseEntity
    {
        public string Name{ get; set; } = default!;
        public string Email{ get; set; } = default!;

        public Guardian(string name, string email, string createdBy) : base(createdBy)
        {
            Name = name;
            Email = email;
        }
    }
}
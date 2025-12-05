using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Models.Entities
{
    public class Student : BaseEntity
    {
        public int GuardianId{ get; set; }
        public string Name{ get; set; } = default!;
        public string Basic{ get; set; } = default!;

        public Student(int guardianId,string name,string basic, string createdBy) : base(createdBy)
        {
            GuardianId = guardianId;
            Name = name;
            Basic = basic;
            
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Dto
{
    public class StudentDto
    {
        public int Id{ get; set; }
        public string CreatedBy{ get; set; } = default!;
        public DateTime DateCreated { get; set; }
        public bool IsDeleted { get; set; }
         public int GuardianId{ get; set; }
        public string Name{ get; set; } = default!;
        public string Basic{ get; set; } = default!;
    }

    public record RegisterStudentRequest(string Name, string Basic);
    public record RegisterStudentResponse(int Id, string Name,string GuardianName, string Basic);
}
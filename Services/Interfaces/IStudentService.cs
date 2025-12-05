using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Dto;

namespace Abc.Services.Interfaces
{
    public interface IStudentService
    {
        RegisterStudentResponse? RegisterStudent(RegisterStudentRequest request);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;

namespace Abc.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);
    }
}
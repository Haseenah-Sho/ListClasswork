using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;

namespace Abc.Repositories.Interfaces
{
    public interface IGuardianRepository
    {
        void Add(Guardian guardian);
        Guardian? GetGuardian(string email);
    }
}